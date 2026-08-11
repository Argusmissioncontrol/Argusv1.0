using Argus.Core;
using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;
using Argus.Core.Cognition.Judgement;
using Argus.Core.Cognition.Understanding;

namespace Argus.Core.Tests.Cognition;

// -----------------------------------------------------------------------------
// Operation COGNITION
//
// FM-028.
//
// A fresh noteworthy body-level biological survey Understanding must be able
// to enter autonomous Judgement when the system survey is still incomplete.
//
// This test deliberately does not construct completed-system Understanding.
// FSSAllBodiesFound must not be required for timely body-level curiosity.
// -----------------------------------------------------------------------------

public sealed class BiologicalSurveyUpdateJudgementContextResolverTests
{
    [Fact]
    public void Resolve_FreshInterestingBodyBeforeSystemCompletion_CanEnterJudgement()
    {
        var understanding =
            new BiologicalSurveyUpdateUnderstanding(
                Kind:
                    BiologicalSurveyUpdateKind.BiologicalSignalsObserved,
                BodyKey:
                    new BodyBiologyKey(
                        123456789,
                        4),
                BodyName:
                    "ARGUS Test System 4",
                BiologicalSignalCount:
                    4,
                SurveyedGenuses:
                    Array.Empty<
                        SurveyedBiologicalGenus>());


        var resolver =
            new BiologicalSurveyUpdateJudgementContextResolver();


        AutonomousJudgementContext context =
            Assert.IsType<AutonomousJudgementContext>(
                resolver.Resolve(
                    understanding,
                    CommanderAvailability.Available));


        Assert.Equal(
            AttentionTarget.Environment,
            context.Attention);

        Assert.Equal(
            AutonomousAttentionReason
                .InterestingBiologicalSignalCount,
            context.AttentionReason);

        Assert.Equal(
            AutonomousAttentionSignificance.Noteworthy,
            context.Significance);


        JudgementResult judgement =
            new JudgementEngine()
                .Evaluate(
                    context);


        Assert.Equal(
            JudgementOutcome.Communicate,
            judgement.Outcome);

        Assert.Equal(
            BehaviourMode.Crewmate,
            judgement.Behaviour);

        Assert.True(
            judgement.ShouldCommunicate);

        Assert.False(
            judgement.RequiresImmediateAttention);
    }
}
