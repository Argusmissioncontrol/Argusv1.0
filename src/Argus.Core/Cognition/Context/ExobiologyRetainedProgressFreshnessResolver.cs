using Argus.Core.Cognition.Concepts;

namespace Argus.Core.Cognition.Context;

/// <summary>
/// Tracks process-local freshness of unfinished exobiology sample progress.
///
/// Frontier ScanOrganic evidence establishes freshness.
///
/// Elapsed time may make retained progress presentation/context dormant,
/// but elapsed time never changes authoritative sample State or Knowledge.
///
/// Time is supplied by the caller so this resolver remains deterministic and
/// testable.
///
/// Historical or repeated older ScanOrganic observations cannot move the
/// freshness anchor forward.
/// </summary>
public sealed class ExobiologyRetainedProgressFreshnessResolver
{
    private DateTimeOffset? _lastFreshOrganicScanAtUtc;


    public ExobiologyRetainedProgressFreshnessResolver(
        TimeSpan leaseDuration)
    {
        if (leaseDuration <= TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(
                nameof(leaseDuration));
        }


        LeaseDuration =
            leaseDuration;
    }


    public TimeSpan LeaseDuration { get; }


    public ExobiologyRetainedProgressFreshnessContext Resolve(
        bool hasUnfinishedProgress,
        IReadOnlyList<Observation> observations,
        DateTimeOffset nowUtc)
    {
        ArgumentNullException.ThrowIfNull(
            observations);


        // No authoritative unfinished progress means there is no retained
        // process whose freshness can matter.
        //
        // This is also the reset path used after authoritative invalidation
        // such as completed sampling or SECOND CHANCE death handling.

        if (!hasUnfinishedProgress)
        {
            _lastFreshOrganicScanAtUtc =
                null;


            return new ExobiologyRetainedProgressFreshnessContext(
                HasRetainedProgress:
                    false,

                IsFresh:
                    false,

                Age:
                    null);
        }


        foreach (
            Observation observation
            in observations)
        {
            if (
                !string.Equals(
                    observation.EventName,
                    "ScanOrganic",
                    StringComparison.Ordinal))
            {
                continue;
            }


            if (
                !_lastFreshOrganicScanAtUtc.HasValue ||
                observation.Timestamp >
                    _lastFreshOrganicScanAtUtc.Value)
            {
                _lastFreshOrganicScanAtUtc =
                    observation.Timestamp;
            }
        }


        // Remembered State / Knowledge alone does not prove a fresh physical
        // cartridge/process in this ARGUS process.
        //
        // This is deliberately dormant rather than Unknown:
        // ARGUS knows the unfinished progress, but lacks recent confirmation.

        if (!_lastFreshOrganicScanAtUtc.HasValue)
        {
            return new ExobiologyRetainedProgressFreshnessContext(
                HasRetainedProgress:
                    true,

                IsFresh:
                    false,

                Age:
                    null);
        }


        TimeSpan age =
            nowUtc -
            _lastFreshOrganicScanAtUtc.Value;


        // Small clock skew must not create a negative-age semantic state.

        if (age < TimeSpan.Zero)
        {
            age =
                TimeSpan.Zero;
        }


        bool isFresh =
            age <=
            LeaseDuration;


        return new ExobiologyRetainedProgressFreshnessContext(
            HasRetainedProgress:
                true,

            IsFresh:
                isFresh,

            Age:
                age);
    }
}
