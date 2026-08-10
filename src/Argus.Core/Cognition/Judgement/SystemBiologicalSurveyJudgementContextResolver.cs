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
// This resolver owns a deliberately bounded piece of domain significance:
//
//     How biologically rich is the strongest known single body in the completed
//     system, and is that richness sufficient to become eligible for ordinary
//     communication?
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
// The final behavioural decision remains JudgementEngine's responsibility.
//
// Current ARGUS behavioural tuning:
//
//     no known count  -> routine system completion
//     1 - 2           -> sparse, but still Routine
//     3 - 5           -> interesting, Noteworthy
//     6 - 11          -> strong, Noteworthy
//     12+             -> noteworthy high count, Noteworthy
//
// These boundaries are behavioural tuning.
//
// They are NOT canonical Elite Dangerous biological classifications, value
// boundaries, rarity claims, theoretical maxima, or strategic recommendations.
//
// Generic autonomous significance remains deliberately binary:
//
//     Routine
//     Noteworthy
//
// Domain-specific richness is preserved by AttentionReason rather than forcing
// biological grading into every autonomous cognition domain.
// -----------------------------------------------------------------------------

public sealed class SystemBiologicalSurveyJudgementContextResolver
{
    private const int InterestingBiologicalSignalCount =
        3;

    private const int StrongBiologicalSignalCount =
        6;

    private const int NoteworthyBiologicalSignalCount =
        12;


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


        AutonomousAttentionReason reason =
            highestKnownBiologicalSignalCount >=
                NoteworthyBiologicalSignalCount
                ? AutonomousAttentionReason.NoteworthyBiologicalSignalCount

                : highestKnownBiologicalSignalCount >=
                    StrongBiologicalSignalCount
                    ? AutonomousAttentionReason.StrongBiologicalSignalCount

                    : highestKnownBiologicalSignalCount >=
                        InterestingBiologicalSignalCount
                        ? AutonomousAttentionReason.InterestingBiologicalSignalCount

                        : highestKnownBiologicalSignalCount >= 1
                            ? AutonomousAttentionReason.SparseBiologicalSignalCount

                            : AutonomousAttentionReason.SystemSurveyCompleted;


        AutonomousAttentionSignificance significance =
            highestKnownBiologicalSignalCount >=
                InterestingBiologicalSignalCount
                ? AutonomousAttentionSignificance.Noteworthy
                : AutonomousAttentionSignificance.Routine;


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