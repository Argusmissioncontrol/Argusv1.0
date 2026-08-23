using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Judgement;

namespace Argus.Core.Cognition.Communication;

/// <summary>
/// Operation COMMUNICATION:
///
/// Produces deterministic expression for accepted autonomous Judgement.
///
/// This layer receives meaning that ARGUS Cognition has already established.
///
/// It does not:
///
/// - inspect telemetry;
/// - infer why ARGUS cared;
/// - decide whether communication is appropriate;
/// - change Judgement;
/// - perform speech synthesis;
/// - grant operational authority.
///
/// Judgement owns whether ARGUS should communicate.
///
/// AttentionReason preserves why the concern became significant.
///
/// Expression owns only wording for that established meaning.
/// </summary>
public sealed class AutonomousJudgementExpression
{
    public string? Express(
        AutonomousJudgementContext context,
        JudgementResult judgement)
    {
        ArgumentNullException.ThrowIfNull(
            context);

        ArgumentNullException.ThrowIfNull(
            judgement);


        if (!judgement.ShouldCommunicate)
        {
            return null;
        }


        return context.AttentionReason switch
        {
            AutonomousAttentionReason.LowFuel =>
                "Fuel is low.",

            AutonomousAttentionReason.WorseningLowFuelHeatDamage =>
                "Fuel is low, and we're taking heat damage.",

            AutonomousAttentionReason.OverHeatingStarted =>
                "We're overheating.",

            AutonomousAttentionReason.SustainedOverHeating =>
                "We're still overheating.",

            AutonomousAttentionReason.PersistentOverHeating =>
                "Overheating is persisting.",

            AutonomousAttentionReason.OverHeatingCausingDamage =>
                "We're taking heat damage.",

            AutonomousAttentionReason.CanopyBreached =>
                "Canopy breach.",

            AutonomousAttentionReason.ActiveInterdiction =>
                "We're being interdicted.",

            AutonomousAttentionReason.InterestingBiologicalSignalCount =>
                "That's a decent biological signal count.",

            AutonomousAttentionReason.StrongBiologicalSignalCount =>
                "That's a strong biological signal count.",

            AutonomousAttentionReason.NoteworthyBiologicalSignalCount =>
                "That's an unusually high biological signal count.",

            AutonomousAttentionReason.BiologicalSurveyOnlyNoteworthyHit =>
                "Looks like that was the biological highlight of the system.",

            AutonomousAttentionReason.BiologicalSurveyMultipleNoteworthyBodies =>
                "That turned into a solid biological spread.",

            AutonomousAttentionReason.ConfirmedNoteworthyValueSpecies =>
                "That's a good find.",

            AutonomousAttentionReason.ConfirmedHighValueSpecies =>
                "Bingo. That's one of the valuable ones.",

            AutonomousAttentionReason.DssEfficiencyStreakEstablished =>
                "Three for three. You're on a roll.",

            AutonomousAttentionReason.DssEfficiencyStreakBroken =>
                "Ah, there it is. The streak was getting dangerous.",

            AutonomousAttentionReason.NotableStellarPhenomenonOpportunity =>
                "Notable stellar phenomenon. That's worth a look.",

            AutonomousAttentionReason.NonHumanSignalHazard =>
                "Nonhuman signal. I'd treat that one with caution.",
            // Sparse biological richness is deliberately understood but has
            // no autonomous phrase yet.
            //
            // It remains Routine under current Judgement tuning. Occasional
            // dry commentary requires a future accepted restraint /
            // habituation scenario rather than automatic sparse-body chatter.

            _ =>
                null
        };
    }
}
