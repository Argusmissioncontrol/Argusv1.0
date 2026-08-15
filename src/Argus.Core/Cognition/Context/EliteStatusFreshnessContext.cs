namespace Argus.Core.Cognition.Context;

/// <summary>
/// Contextual freshness of one Elite Dangerous Status.json snapshot.
///
/// This does not change or reinterpret the telemetry carried by EliteStatus.
///
/// HasSnapshot answers whether ARGUS possesses a parsed Status snapshot.
///
/// IsFresh answers whether that snapshot is recent enough, relative to a
/// caller-supplied current time, to be used as verified-recent evidence.
///
/// A retained stale snapshot remains historical / last-known evidence.
/// It must not silently become verified-current truth.
/// </summary>
public sealed record EliteStatusFreshnessContext(
    bool HasSnapshot,
    bool IsFresh,
    TimeSpan? Age)
{
    public bool IsStale =>
        HasSnapshot &&
        Age.HasValue &&
        !IsFresh;
}
