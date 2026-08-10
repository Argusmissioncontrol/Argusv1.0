namespace Argus.Core.Cognition.Context;

/// <summary>
/// Contextual freshness of authoritative unfinished exobiology sample progress.
///
/// This does not own or change the Commander's Genetic Sampler state.
///
/// HasRetainedProgress answers whether authoritative State / Knowledge still
/// contains unfinished progress.
///
/// IsFresh answers whether that retained progress has been reconfirmed by a
/// sufficiently recent process-local ScanOrganic observation.
///
/// Dormancy therefore means:
///
/// ARGUS still remembers unfinished progress,
/// but that physical sampling process has not been recently reconfirmed.
///
/// Dormancy must never be interpreted as proof that the sampler is empty.
/// </summary>
public sealed record ExobiologyRetainedProgressFreshnessContext(
    bool HasRetainedProgress,
    bool IsFresh,
    TimeSpan? Age)
{
    public bool IsDormant =>
        HasRetainedProgress &&
        !IsFresh;
}
