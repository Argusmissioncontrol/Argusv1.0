namespace Argus.Core.Cognition.Understanding;

// -----------------------------------------------------------------------------
// FM-033.
//
// Semantic result of an Elite Dangerous DSS mapping action.
//
// Frontier evidence remains preserved as probes used / efficiency target.
//
// ARGUS owns the deterministic interpretation.
//
// This is NOT:
// - biological opportunity;
// - Commander location;
// - sale/value truth;
// - Judgement;
// - dialogue.
// -----------------------------------------------------------------------------

public enum DssMappingPerformanceResult
{
    Unknown,

    NotApplicable,

    Achieved,

    Missed
}
