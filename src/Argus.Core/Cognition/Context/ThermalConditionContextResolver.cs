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
// DateTimeOffset.UtcNow internally.
//
// A factual cooling observation ends the thermal episode and resets all
// temporal significance state.
//
// A missing Status snapshot is different.
//
// null means current thermal status is unknown:
//
// - it does not prove cooling;
// - it does not re-arm already-recognised significance;
// - it breaks proof of uninterrupted temporal continuity.
//
// When positive overheating evidence returns after an unknown interval,
// duration restarts from zero.
//
// Previously recognised significance remains recognised until factual cooling.
//
// Sustained and persistent thresholds describe elapsed unresolved context.
//
// They do NOT independently establish danger, emergency, communication,
// mitigation, or operational authority.
// -----------------------------------------------------------------------------

public sealed class ThermalConditionContextResolver
{
    private readonly TimeSpan _sustainedThreshold;

    private readonly TimeSpan? _persistentThreshold;

    private DateTimeOffset? _episodeStartedAt;

    private bool _sustainedRecognized;

    private bool _persistentRecognized;

    public ThermalConditionContextResolver(
        TimeSpan sustainedThreshold,
        TimeSpan? persistentThreshold = null)
    {
        if (sustainedThreshold <= TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(
                nameof(sustainedThreshold),
                "Sustained overheating threshold must be greater than zero.");
        }

        if (persistentThreshold is not null)
        {
            if (persistentThreshold <= TimeSpan.Zero)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(persistentThreshold),
                    "Persistent overheating threshold must be greater than zero.");
            }

            if (persistentThreshold <= sustainedThreshold)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(persistentThreshold),
                    "Persistent overheating threshold must be greater than the sustained threshold.");
            }
        }

        _sustainedThreshold =
            sustainedThreshold;

        _persistentThreshold =
            persistentThreshold;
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
            // Sensor absence does not prove recovery.
            //
            // We can no longer prove that the condition remained continuously
            // active, so the duration clock must be broken.
            //
            // Recognition flags remain preserved until factual cooling.
            _episodeStartedAt =
                null;

            return null;
        }

        if (overHeatingActive == false)
        {
            _episodeStartedAt =
                null;

            _sustainedRecognized =
                false;

            _persistentRecognized =
                false;

            return new ThermalConditionContext(
                OverHeating: false,
                Duration: TimeSpan.Zero,
                IsSustained: false,
                BecameSustained: false,
                IsPersistent: false,
                BecamePersistent: false);
        }

        if (_episodeStartedAt is null)
        {
            // Either a genuinely new episode or the first positive reading
            // after an unknown interval.
            //
            // Only factual cooling may clear recognition flags.
            _episodeStartedAt =
                now;

            return new ThermalConditionContext(
                OverHeating: true,
                Duration: TimeSpan.Zero,
                IsSustained: false,
                BecameSustained: false,
                IsPersistent: false,
                BecamePersistent: false);
        }

        TimeSpan duration =
            now - _episodeStartedAt.Value;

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

        bool isPersistent =
            _persistentThreshold is not null &&
            duration >= _persistentThreshold.Value;

        bool becamePersistent =
            isPersistent &&
            !_persistentRecognized;

        if (becamePersistent)
        {
            _persistentRecognized =
                true;
        }

        return new ThermalConditionContext(
            OverHeating: true,
            Duration: duration,
            IsSustained: isSustained,
            BecameSustained: becameSustained,
            IsPersistent: isPersistent,
            BecamePersistent: becamePersistent);
    }
}