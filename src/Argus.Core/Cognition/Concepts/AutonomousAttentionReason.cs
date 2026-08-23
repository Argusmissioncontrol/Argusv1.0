namespace Argus.Core.Cognition.Concepts;

// -----------------------------------------------------------------------------
// Operation COGNITION
//
// Preserves why autonomous cognitive attention was claimed.
//
// AttentionTarget answers:
//
//     What currently owns ARGUS's attention?
//
// AutonomousAttentionReason answers:
//
//     Why did that attention arise?
//
// This is semantic cognition.
//
// It is not dialogue, presentation, telemetry, or final Judgement.
//
// Biological richness reasons preserve bounded ARGUS-owned interpretation of
// already-understood biological signal counts.
//
// Biological value reasons preserve bounded ARGUS-owned interpretation of
// exact Frontier-confirmed species identity joined to trusted specialist
// catalogue value.
//
// Neither establishes rarity, realized sale payout, First Logged status,
// Commander intent or strategic authority.
// -----------------------------------------------------------------------------

public enum AutonomousAttentionReason
{
    None,

    CommanderObservation,

    LowFuel,

    WorseningLowFuelHeatDamage,

    OverHeatingStarted,

    SustainedOverHeating,

    PersistentOverHeating,

    OverHeatingCausingDamage,

    CanopyBreached,

    ActiveInterdiction,

    SystemSurveyCompleted,

    SparseBiologicalSignalCount,

    InterestingBiologicalSignalCount,

    StrongBiologicalSignalCount,

    NoteworthyBiologicalSignalCount,

    BiologicalSurveyOnlyNoteworthyHit,

    BiologicalSurveyMultipleNoteworthyBodies,

    ConfirmedNoteworthyValueSpecies,

    ConfirmedHighValueSpecies,

    DssEfficiencyStreakEstablished,

    DssEfficiencyStreakBroken,

    NotableStellarPhenomenonOpportunity,

    NonHumanSignalHazard
}

