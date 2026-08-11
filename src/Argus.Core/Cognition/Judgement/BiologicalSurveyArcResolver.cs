using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;
using Argus.Core.Cognition.Understanding;

namespace Argus.Core.Cognition.Judgement;

// -----------------------------------------------------------------------------
// Operation COGNITION
//
// FM-030.
//
// Owns the smallest process-local behavioural context required to understand a
// completed biological survey in relation to what ARGUS actually acknowledged
// while that same system survey was developing.
//
// This is shared-experience context.
//
// It is NOT:
//
// - authoritative World Knowledge;
// - durable Commander Memory;
// - a chronological announcement history;
// - a telemetry reader;
// - a cooldown;
// - a speech queue;
// - Mission Control state.
//
// The only retained fact is:
//
//     Which noteworthy body-level biological discoveries did ARGUS actually
//     acknowledge to the Commander in this system before FSS completion?
//
// System completion consumes this short-lived arc state.
//
// The completed SystemBiologicalSurveyUnderstanding supplies the final world
// picture.
//
// BiologicalCuriosityClassifier supplies existing behavioural richness grading.
//
// JudgementEngine still decides whether the resolved closing meaning deserves
// communication.
// -----------------------------------------------------------------------------

public sealed class BiologicalSurveyArcResolver
{
    private readonly Dictionary<
        long,
        HashSet<BodyBiologyKey>>
        _acknowledgedBodiesBySystem =
            new();


    public void RecordAcknowledgement(
        IReadOnlyList<BiologicalSurveyUpdateUnderstanding>
            biologicalSurveyUpdates,
        IReadOnlyList<SystemBiologicalSurveyUnderstanding>
            systemBiologicalSurveyUpdates,
        AutonomousJudgementContext context,
        JudgementResult finalJudgement)
    {
        ArgumentNullException.ThrowIfNull(
            biologicalSurveyUpdates);

        ArgumentNullException.ThrowIfNull(
            systemBiologicalSurveyUpdates);

        ArgumentNullException.ThrowIfNull(
            context);

        ArgumentNullException.ThrowIfNull(
            finalJudgement);


        // Only an actual semantic communication acknowledgement counts.
        //
        // Observe / Defer do not create shared spoken history.

        if (
            finalJudgement.Outcome !=
                JudgementOutcome.Communicate ||
            !finalJudgement.ShouldCommunicate)
        {
            return;
        }


        if (
            context.Attention !=
            AttentionTarget.Environment ||
            !IsBiologicalCuriosityReason(
                context.AttentionReason))
        {
            return;
        }


        BiologicalSurveyUpdateUnderstanding? matchedUpdate =
            null;

        int matchCount =
            0;


        foreach (
            BiologicalSurveyUpdateUnderstanding update
            in biologicalSurveyUpdates)
        {
            if (
                update.Kind !=
                    BiologicalSurveyUpdateKind
                        .BiologicalSignalsObserved ||
                !update.BiologicalSignalCount.HasValue ||
                update.BiologicalSignalCount.Value < 1)
            {
                continue;
            }


            (
                AutonomousAttentionReason reason,
                AutonomousAttentionSignificance _) =
                    BiologicalCuriosityClassifier.Classify(
                        update.BiologicalSignalCount.Value);


            if (
                reason !=
                context.AttentionReason)
            {
                continue;
            }


            matchedUpdate =
                update;

            matchCount++;
        }


        // Ambiguous batching does not manufacture shared-history identity.

        if (
            matchCount != 1 ||
            matchedUpdate is null)
        {
            return;
        }


        long systemAddress =
            matchedUpdate.BodyKey.SystemAddress;


        // If system completion arrived in this exact cognition batch, the
        // immediate body reaction already owns the moment.
        //
        // Do not retain an arc that can never receive another semantic
        // completion event, and do not manufacture two near-simultaneous
        // comments from one batch.

        if (
            systemBiologicalSurveyUpdates.Any(
                update =>
                    update.SystemAddress ==
                    systemAddress))
        {
            return;
        }


        if (!_acknowledgedBodiesBySystem.TryGetValue(
                systemAddress,
                out HashSet<BodyBiologyKey>? acknowledgedBodies))
        {
            acknowledgedBodies =
                new HashSet<BodyBiologyKey>();

            _acknowledgedBodiesBySystem[
                systemAddress] =
                    acknowledgedBodies;
        }


        acknowledgedBodies.Add(
            matchedUpdate.BodyKey);
    }


    public AutonomousJudgementContext? ResolveCompletion(
        IReadOnlyList<SystemBiologicalSurveyUnderstanding>
            systemBiologicalSurveyUpdates,
        CommanderAvailability availability)
    {
        ArgumentNullException.ThrowIfNull(
            systemBiologicalSurveyUpdates);


        if (
            systemBiologicalSurveyUpdates.Count ==
            0)
        {
            return null;
        }


        // Existing cognition already fails toward restraint when more than one
        // system completion arrives in the same batch.
        //
        // Clear any matching short-lived arcs so stale behavioural state cannot
        // leak into a later unrelated completion.

        if (
            systemBiologicalSurveyUpdates.Count >
            1)
        {
            foreach (
                SystemBiologicalSurveyUnderstanding update
                in systemBiologicalSurveyUpdates)
            {
                _acknowledgedBodiesBySystem.Remove(
                    update.SystemAddress);
            }


            return null;
        }


        SystemBiologicalSurveyUnderstanding completion =
            systemBiologicalSurveyUpdates[0];


        // Completion closes this process-local survey arc whether or not the
        // closing picture ultimately deserves communication.

        if (!_acknowledgedBodiesBySystem.Remove(
                completion.SystemAddress,
                out HashSet<BodyBiologyKey>? acknowledgedBodies) ||
            acknowledgedBodies.Count == 0)
        {
            return null;
        }


        var noteworthyBodies =
            new List<SystemBiologicalBodyUnderstanding>();


        foreach (
            SystemBiologicalBodyUnderstanding body
            in completion.BiologicalBodies)
        {
            if (
                !body.BiologicalSignalCount.HasValue ||
                body.BiologicalSignalCount.Value < 1)
            {
                continue;
            }


            (
                AutonomousAttentionReason _,
                AutonomousAttentionSignificance significance) =
                    BiologicalCuriosityClassifier.Classify(
                        body.BiologicalSignalCount.Value);


            if (
                significance ==
                AutonomousAttentionSignificance.Noteworthy)
            {
                noteworthyBodies.Add(
                    body);
            }
        }


        // FM-030 begins only from a survey in which the completed world picture
        // still contains at least one noteworthy body ARGUS actually
        // acknowledged while the survey was developing.

        bool containsAcknowledgedNoteworthyBody =
            noteworthyBodies.Any(
                body =>
                    acknowledgedBodies.Contains(
                        body.BodyKey));


        if (!containsAcknowledgedNoteworthyBody)
        {
            return null;
        }


        AutonomousAttentionReason reason =
            noteworthyBodies.Count == 1
                ? AutonomousAttentionReason
                    .BiologicalSurveyOnlyNoteworthyHit

                : AutonomousAttentionReason
                    .BiologicalSurveyMultipleNoteworthyBodies;


        return new AutonomousJudgementContext(
            Attention:
                AttentionTarget.Environment,
            AttentionReason:
                reason,
            Availability:
                availability,
            Significance:
                AutonomousAttentionSignificance.Noteworthy);
    }


    private static bool IsBiologicalCuriosityReason(
        AutonomousAttentionReason reason)
    {
        return reason is
            AutonomousAttentionReason
                .InterestingBiologicalSignalCount
            or AutonomousAttentionReason
                .StrongBiologicalSignalCount
            or AutonomousAttentionReason
                .NoteworthyBiologicalSignalCount;
    }
}
