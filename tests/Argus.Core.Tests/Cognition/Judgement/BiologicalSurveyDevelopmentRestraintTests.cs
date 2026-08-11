using Argus.Core;
using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;
using Argus.Core.Cognition.Judgement;
using Argus.Core.Cognition.Understanding;

namespace Argus.Core.Tests.Cognition;

// -----------------------------------------------------------------------------
// Operation COGNITION
//
// FM-029.
//
// Proves that the new FM-028 body-level FSS path participates in the existing
// biological-curiosity restraint correctly while a survey develops.
//
// The Commander should experience ARGUS as following the survey:
//
// - first meaningful body may be acknowledged;
// - another body in the same curiosity band is new World Knowledge but not new
//   conversational meaning;
// - materially stronger body-level Understanding may earn renewed curiosity;
// - stronger curiosity while the Commander is Limited is deferred rather than
//   lost or narrated immediately.
//
// Different BodyID, body name and raw signal count do not automatically create
// new conversational novelty.
//
// No completed-system Understanding is used by these tests.
// -----------------------------------------------------------------------------

public sealed class BiologicalSurveyDevelopmentRestraintTests
{
    private readonly AutonomousJudgementContextResolver
        _contextResolver =
            new();

    private readonly JudgementEngine
        _judgementEngine =
            new();


    [Fact]
    public void DevelopingSurvey_SameBandLaterBodyIsSilent_StrongerBodyCommunicates()
    {
        var restraint =
            new BiologicalCuriosityRestraint();


        // Body A:
        // 4 signals -> Interesting -> first meaningful acknowledgement.

        JudgementResult first =
            EvaluateBody(
                restraint,
                bodyId: 11,
                bodyName: "ARGUS Test A",
                biologicalSignalCount: 4,
                CommanderAvailability.Available);


        Assert.Equal(
            JudgementOutcome.Communicate,
            first.Outcome);

        Assert.True(
            first.ShouldCommunicate);


        // Body B:
        // Different body, different raw count, but still Interesting.
        //
        // New World Knowledge.
        // Same conversational meaning.
        // Stay quiet.

        JudgementResult comparable =
            EvaluateBody(
                restraint,
                bodyId: 12,
                bodyName: "ARGUS Test B",
                biologicalSignalCount: 5,
                CommanderAvailability.Available);


        Assert.Equal(
            JudgementOutcome.Observe,
            comparable.Outcome);

        Assert.Equal(
            BehaviourMode.Observer,
            comparable.Behaviour);

        Assert.False(
            comparable.ShouldCommunicate);


        // Body C:
        // 6 signals -> Strong.
        //
        // This materially changes the developing picture.

        JudgementResult stronger =
            EvaluateBody(
                restraint,
                bodyId: 13,
                bodyName: "ARGUS Test C",
                biologicalSignalCount: 6,
                CommanderAvailability.Available);


        Assert.Equal(
            JudgementOutcome.Communicate,
            stronger.Outcome);

        Assert.Equal(
            BehaviourMode.Crewmate,
            stronger.Behaviour);

        Assert.True(
            stronger.ShouldCommunicate);
    }


    [Fact]
    public void DevelopingSurvey_SparseLaterBodyDoesNotCreateNarration()
    {
        var restraint =
            new BiologicalCuriosityRestraint();


        // Establish previously acknowledged Interesting curiosity.

        _ =
            EvaluateBody(
                restraint,
                bodyId: 21,
                bodyName: "ARGUS Test D",
                biologicalSignalCount: 4,
                CommanderAvailability.Available);


        // A later sparse biological body remains valid World Knowledge,
        // but does not strengthen the noteworthy conversational picture.

        JudgementResult sparse =
            EvaluateBody(
                restraint,
                bodyId: 22,
                bodyName: "ARGUS Test E",
                biologicalSignalCount: 2,
                CommanderAvailability.Available);


        Assert.Equal(
            JudgementOutcome.Observe,
            sparse.Outcome);

        Assert.Equal(
            BehaviourMode.Observer,
            sparse.Behaviour);

        Assert.False(
            sparse.ShouldCommunicate);
    }


    [Fact]
    public void DevelopingSurvey_StrongerBodyWhileLimited_DefersAndCanBeReconsidered()
    {
        var restraint =
            new BiologicalCuriosityRestraint();


        // Earlier Interesting curiosity has already been acknowledged.

        _ =
            EvaluateBody(
                restraint,
                bodyId: 31,
                bodyName: "ARGUS Test F",
                biologicalSignalCount: 4,
                CommanderAvailability.Available);


        // A later Strong body genuinely escalates the survey,
        // but the Commander is currently Limited.

        JudgementResult deferred =
            EvaluateBody(
                restraint,
                bodyId: 32,
                bodyName: "ARGUS Test G",
                biologicalSignalCount: 7,
                CommanderAvailability.Limited);


        Assert.Equal(
            JudgementOutcome.Defer,
            deferred.Outcome);

        Assert.False(
            deferred.ShouldCommunicate);


        // Later suitable availability may reconsider the strongest still
        // unacknowledged biological curiosity candidate.

        AutonomousJudgementContext reconsideredContext =
            Assert.IsType<AutonomousJudgementContext>(
                restraint.ResolvePending(
                    CommanderAvailability.Available));


        Assert.Equal(
            AutonomousAttentionReason
                .StrongBiologicalSignalCount,
            reconsideredContext.AttentionReason);


        JudgementResult provisional =
            _judgementEngine.Evaluate(
                reconsideredContext);


        JudgementResult reconsidered =
            restraint.Apply(
                reconsideredContext,
                provisional);


        Assert.Equal(
            JudgementOutcome.Communicate,
            reconsidered.Outcome);

        Assert.True(
            reconsidered.ShouldCommunicate);


        Assert.Null(
            restraint.ResolvePending(
                CommanderAvailability.Available));
    }


    private JudgementResult EvaluateBody(
        BiologicalCuriosityRestraint restraint,
        int bodyId,
        string bodyName,
        int biologicalSignalCount,
        CommanderAvailability availability)
    {
        var understanding =
            new BiologicalSurveyUpdateUnderstanding(
                Kind:
                    BiologicalSurveyUpdateKind
                        .BiologicalSignalsObserved,
                BodyKey:
                    new BodyBiologyKey(
                        123456789,
                        bodyId),
                BodyName:
                    bodyName,
                BiologicalSignalCount:
                    biologicalSignalCount,
                SurveyedGenuses:
                    Array.Empty<
                        SurveyedBiologicalGenus>());


        AutonomousJudgementContext context =
            Assert.IsType<AutonomousJudgementContext>(
                _contextResolver.Resolve(
                    AutonomousAttentionResolution.None,
                    new[]
                    {
                        understanding
                    },
                    Array.Empty<
                        SystemBiologicalSurveyUnderstanding>(),
                    availability,
                    pendingBiologicalCuriosity:
                        null));


        JudgementResult provisional =
            _judgementEngine.Evaluate(
                context);


        return restraint.Apply(
            context,
            provisional);
    }
}
