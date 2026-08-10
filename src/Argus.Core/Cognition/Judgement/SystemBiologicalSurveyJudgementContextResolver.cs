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
// This resolver owns a deliberately small piece of domain significance:
//
//     Is the understood completed-system biology routine,
//     or noteworthy enough to become eligible for ordinary communication?
//
// It does not:
//
// - read raw journal telemetry;
// - alter Knowledge;
// - infer Commander intent;
// - recommend landing or investigation;
// - decide whether ARGUS finally communicates;
// - generate dialogue.
//
// The final behavioural decision remains JudgementEngine's responsibility.
//
// Current biological richness threshold:
//
// A Frontier-reported FSS biological signal count of 12 or more on any single
// body is treated as Noteworthy.
//
// This is ARGUS behavioural tuning.
//
// It is NOT a claim that 12 is a canonical Elite Dangerous maximum,
// value boundary, rarity classification, or strategic recommendation.
// -----------------------------------------------------------------------------

public sealed class SystemBiologicalSurveyJudgementContextResolver
{
    private const int NoteworthyBiologicalSignalCount =
        12;


    public AutonomousJudgementContext Resolve(
        SystemBiologicalSurveyUnderstanding understanding,
        CommanderAvailability availability)
    {
        ArgumentNullException.ThrowIfNull(
            understanding);


        bool noteworthyBiologicalRichness =
            understanding
                .BiologicalBodies
                .Any(
                    body =>
                        body.BiologicalSignalCount.HasValue &&
                        body.BiologicalSignalCount.Value >=
                            NoteworthyBiologicalSignalCount);


        AutonomousAttentionSignificance significance =
            noteworthyBiologicalRichness
                ? AutonomousAttentionSignificance.Noteworthy
                : AutonomousAttentionSignificance.Routine;


        AutonomousAttentionReason reason =
            noteworthyBiologicalRichness
                ? AutonomousAttentionReason.NoteworthyBiologicalSignalCount
                : AutonomousAttentionReason.SystemSurveyCompleted;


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