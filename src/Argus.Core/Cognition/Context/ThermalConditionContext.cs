namespace Argus.Core.Cognition.Context;

// -----------------------------------------------------------------------------
// Operation COGNITION
//
// Describes ARGUS's temporal understanding of the current ship thermal
// condition.
//
// This is Context, not Judgement.
//
// It records:
// - whether overheating is currently active;
// - how long the current uninterrupted positively observed interval has lasted;
// - whether that interval has crossed the sustained threshold;
// - whether sustained significance became newly true on this resolution;
// - whether that interval has crossed the persistent threshold;
// - whether persistent significance became newly true on this resolution.
//
// Both thresholds are ARGUS contextual thresholds.
//
// They are NOT Elite Dangerous heat percentages, damage thresholds, emergency
// levels, or authority to perform mitigation.
//
// This type does not decide whether ARGUS should communicate, interrupt,
// recommend mitigation, or perform an action.
// -----------------------------------------------------------------------------

public sealed record ThermalConditionContext(
    bool OverHeating,
    TimeSpan Duration,
    bool IsSustained,
    bool BecameSustained,
    bool IsPersistent = false,
    bool BecamePersistent = false);