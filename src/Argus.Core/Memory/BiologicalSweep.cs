namespace Argus.Core.Memory;

/// <summary>
/// One active Commander-requested biological sweep.
///
/// This is operational Memory.
///
/// It does not contain biological World Knowledge, candidate bodies,
/// signal counts, route data or ship capability.
///
/// Presence of this record means the sweep is active.
///
/// StartedAtUtc defines when this particular sweep began.
/// </summary>
public sealed record BiologicalSweep(
    DateTimeOffset StartedAtUtc);
