namespace Argus.Core.Cognition.Context;

// -----------------------------------------------------------------------------
// Operation COGNITION
//
// Tracks one uninterrupted, positively observed overheating interval and
// resolves its temporal context.
//
// Time is supplied by the caller.
//
// The resolver deliberately does not read DateTime.Now or
// DateTimeOffset.UtcNow internally. This keeps temporal understanding
// deterministic and testable.
//
// A factual cooling observation ends the thermal episode and resets all
// temporal significance state.
//
// A missing Status snapshot is different.
//
// null means that the current condition is unknown:
//
// - it does not prove cooling;
// - it does not reset already-recognised significance;
// - it breaks proof of uninterrupted temporal continuity.
//
// When positive overheating evidence returns after an unknown interval,
// duration therefore restarts from zero while already-recognised sustained
// significance remains preserved.
//
// Remaining positively observed as overheated for the configured duration
// establishes a "sustained" contextual fact.
//
// It does NOT by itself establish increased danger or require communication.
// Those decisions belong to Judgement.
// -----------------------------------------------------------------------------

public sealed class ThermalConditionContextResolver
{
    private readonly TimeSpan _sustainedThreshold;

    private DateTimeOffset? _episodeStartedAt;

    private bool _sustainedRecognized;

    public ThermalConditionContextResolver(
        TimeSpan sustainedThreshold)
    {
        if (sustainedThreshold <= TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(
                nameof(sustainedThreshold),
                "Sustained overheating threshold must be greater than zero.");
        }

        _sustainedThreshold =
            sustainedThreshold;
    }

    public ThermalConditionContext Resolve(
        bool overHeatingActive,
        DateTimeOffset now)
    {
        return Resolve(
            (bool?)overHeatingActive,
            now)!;
    }

    public ThermalConditionContext? Resolve(
        bool? overHeatingActive,
        DateTimeOffset now)
    {
        if (overHeatingActive is null)
        {
            // We no longer have evidence that the condition remained
            // continuously active.
            //
            // Break the duration clock, but preserve whether sustained
            // significance had already been recognised. Sensor absence is
            // not factual recovery.
            _episodeStartedAt =
                null;

            return null;
        }

        if (overHeatingActive == false)
        {
            // Unlike an unavailable reading, this is positive factual
            // evidence that overheating has cleared.
            _episodeStartedAt =
                null;

            _sustainedRecognized =
                false;

            return new ThermalConditionContext(
                OverHeating: false,
                Duration: TimeSpan.Zero,
                IsSustained: false,
                BecameSustained: false);
        }

        if (_episodeStartedAt is null)
        {
            // This may be either the beginning of a new factual episode or
            // the first positive reading after an unknown interval.
            //
            // Do not clear _sustainedRecognized here. Only factual cooling
            // earns that reset.
            _episodeStartedAt =
                now;

            return new ThermalConditionContext(
                OverHeating: true,
                Duration: TimeSpan.Zero,
                IsSustained: false,
                BecameSustained: false);
        }

        TimeSpan duration =
            now - _episodeStartedAt.Value;

        // Defensive protection against a caller supplying an earlier time.
        // Temporal Context must never report a negative episode duration.
        if (duration < TimeSpan.Zero)
        {
            duration =
                TimeSpan.Zero;
        }

        bool isSustained =
            duration >= _sustainedThreshold;

        bool becameSustained =
            isSustained &&
            !_sustainedRecognized;

        if (becameSustained)
        {
            _sustainedRecognized =
                true;
        }

        return new ThermalConditionContext(
            OverHeating: true,
            Duration: duration,
            IsSustained: isSustained,
            BecameSustained: becameSustained);
    }
}