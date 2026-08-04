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
// - how long the current uninterrupted overheating episode has lasted;
// - whether that duration has crossed ARGUS's configured sustained threshold;
// - whether that threshold was crossed during this resolution.
//
// The threshold is an ARGUS contextual threshold.
// It is NOT an Elite Dangerous danger level.
//
// This type does not decide whether ARGUS should communicate,
// interrupt, recommend mitigation, or perform an action.
// -----------------------------------------------------------------------------

public sealed record ThermalConditionContext(
    bool OverHeating,
    TimeSpan Duration,
    bool IsSustained,
    bool BecameSustained);