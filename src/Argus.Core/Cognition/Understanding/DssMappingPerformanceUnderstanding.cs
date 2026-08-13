namespace Argus.Core.Cognition.Understanding;

// -----------------------------------------------------------------------------
// FM-033.
//
// ARGUS-owned semantic Understanding of one SAAScanComplete.
//
// Nullable identity fields preserve partial Frontier evidence without invention.
//
// Margin is meaningful only when a positive efficiency target exists:
//
//     EfficiencyTarget - ProbesUsed
//
// positive -> probes to spare
// zero     -> exactly on target
// negative -> target exceeded
// -----------------------------------------------------------------------------

public sealed record DssMappingPerformanceUnderstanding(
    string? BodyName,
    long? SystemAddress,
    int? BodyId,
    int? ProbesUsed,
    int? EfficiencyTarget,
    int? Margin,
    DssMappingPerformanceResult Result,
    DateTimeOffset ObservedAtUtc);
