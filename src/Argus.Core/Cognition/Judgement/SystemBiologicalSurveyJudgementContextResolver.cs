using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;
using Argus.Core.Cognition.Understanding;

namespace Argus.Core.Cognition.Judgement;

// -----------------------------------------------------------------------------
// Operation COGNITION
//
// Converts completed-system biological Understanding into validated autonomous
// Judgement input.
//
// This resolver determines the strongest known single body's biological signal
// count in the completed system.
//
// It does not:
//
// - read raw journal telemetry;
// - alter Knowledge;
// - sum unrelated body counts into one fictional body;
// - infer Commander intent;
// - infer biological value or rarity;
// - recommend landing or investigation;
// - decide whether ARGUS finally communicates;
// - generate dialogue.
//
// Shared biological richness grading belongs to
// BiologicalCuriosityClassifier so body-level discovery and completed-system
// Understanding cannot drift into different behavioural definitions.
//
// A completed system with no known biological signal count remains a routine
// SystemSurveyCompleted circumstance.
//
// Final behaviour remains JudgementEngine's responsibility.
// -----------------------------------------------------------------------------

public sealed class SystemBiologicalSurveyJudgementContextResolver
{
    public AutonomousJudgementContext Resolve(
        SystemBiologicalSurveyUnderstanding understanding,
        CommanderAvailability availability)
    {
        ArgumentNullException.ThrowIfNull(
            understanding);


        int highestKnownBiologicalSignalCount =
            understanding
                .BiologicalBodies
                .Where(
                    body =>
                        body.BiologicalSignalCount.HasValue)
                .Select(
                    body =>
                        body.BiologicalSignalCount!.Value)
                .DefaultIfEmpty(
                    0)
                .Max();


        if (highestKnownBiologicalSignalCount < 1)
        {
            return new AutonomousJudgementContext(
                Attention:
                    AttentionTarget.Environment,
                AttentionReason:
                    AutonomousAttentionReason.SystemSurveyCompleted,
                Availability:
                    availability,
                Significance:
                    AutonomousAttentionSignificance.Routine);
        }


        (
            AutonomousAttentionReason reason,
            AutonomousAttentionSignificance significance) =
                BiologicalCuriosityClassifier.Classify(
                    highestKnownBiologicalSignalCount);


        return new AutonomousJudgementContext(
            Attention:
                AttentionTarget.Environment,
            AttentionReason:
                reason,
            Availability:
                availability,
            Significance:
                significance);
    }
}
