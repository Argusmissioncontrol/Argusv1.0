namespace Argus.Core.Cognition.Context;

// -----------------------------------------------------------------------------
// Operation COGNITION
//
// Tracks one uninterrupted overheating episode and resolves its temporal
// context.
//
// Time is supplied by the caller.
//
// The resolver deliberately does not read DateTime.Now or
// DateTimeOffset.UtcNow internally. This keeps temporal understanding
// deterministic and testable.
//
// Cooling ends the episode and resets all temporal escalation state.
//
// Remaining overheated after the configured duration establishes a
// "sustained" contextual fact. It does NOT by itself establish increased
// danger or require communication. Those decisions belong to Judgement.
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
        if (!overHeatingActive)
        {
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
            _episodeStartedAt =
                now;

            _sustainedRecognized =
                false;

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