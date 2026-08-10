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
//     Why did that attention become significant?
//
// This is semantic cognition.
//
// It is not dialogue, presentation, telemetry, or final Judgement.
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

    SystemSurveyCompleted,

    NoteworthyBiologicalSignalCount
}