using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;
using Argus.Core.Cognition.Understanding;

namespace Argus.Core.Cognition.Judgement;

// -----------------------------------------------------------------------------
// Operation COGNITION
//
// FM-028.
//
// Converts fresh body-level biological survey Understanding into autonomous
// Judgement input.
//
// This allows ARGUS to evaluate an interesting biological body when that body
// is discovered rather than requiring FSSAllBodiesFound first.
//
// This resolver does not:
//
// - inspect raw telemetry;
// - establish biological Knowledge;
// - decide whether evidence is fresh;
// - infer rarity or value;
// - recommend visiting the body;
// - perform final Judgement;
// - apply session-level curiosity restraint;
// - generate dialogue.
//
// BiologicalSurveyUpdateResolver owns semantic freshness.
//
// BiologicalCuriosityClassifier owns shared richness grading.
//
// JudgementEngine owns the behavioural decision.
// -----------------------------------------------------------------------------

public sealed class BiologicalSurveyUpdateJudgementContextResolver
{
    public AutonomousJudgementContext? Resolve(
        BiologicalSurveyUpdateUnderstanding understanding,
        CommanderAvailability availability)
    {
        ArgumentNullException.ThrowIfNull(
            understanding);


        // FM-028 currently concerns fresh FSS biological-signal discovery.
        //
        // DSS genus confirmation is meaningful Understanding too, but no
        // accepted scenario currently grants it autonomous curiosity here.

        if (
            understanding.Kind !=
                BiologicalSurveyUpdateKind.BiologicalSignalsObserved ||
            !understanding.BiologicalSignalCount.HasValue ||
            understanding.BiologicalSignalCount.Value < 1)
        {
            return null;
        }


        (
            AutonomousAttentionReason reason,
            AutonomousAttentionSignificance significance) =
                BiologicalCuriosityClassifier.Classify(
                    understanding.BiologicalSignalCount.Value);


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
