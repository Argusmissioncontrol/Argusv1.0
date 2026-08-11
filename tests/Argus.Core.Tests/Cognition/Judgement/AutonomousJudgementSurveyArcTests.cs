using Argus.Core;
using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;
using Argus.Core.Cognition.Judgement;
using Argus.Core.Cognition.Understanding;

namespace Argus.Core.Tests.Cognition;

// -----------------------------------------------------------------------------
// FM-030 integration at central autonomous arbitration.
//
// Survey-arc closing meaning is Core-owned.
//
// Safety still wins.
// -----------------------------------------------------------------------------

public sealed class AutonomousJudgementSurveyArcTests
{
    [Fact]
    public void CompletedSurveyArc_WhenAvailable_ReachesGenericJudgementAsDistinctMeaning()
    {
        var resolver =
            new AutonomousJudgementContextResolver();


        resolver.RecordBiologicalSurveyAcknowledgement(
            new[]
            {
                BodyUpdate(
                    4,
                    4)
            },
            Array.Empty<
                SystemBiologicalSurveyUnderstanding>(),
            InterestingContext(),
            Communicate());


        AutonomousJudgementContext context =
            Assert.IsType<AutonomousJudgementContext>(
                resolver.Resolve(
                    AutonomousAttentionResolution.None,
                    Array.Empty<
                        BiologicalSurveyUpdateUnderstanding>(),
                    new[]
                    {
                        Survey(
                            (4, 4),
                            (5, 2))
                    },
                    CommanderAvailability.Available,
                    pendingBiologicalCuriosity:
                        null));


        Assert.Equal(
            AutonomousAttentionReason
                .BiologicalSurveyOnlyNoteworthyHit,
            context.AttentionReason);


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
    }


    [Fact]
    public void SafetyAttention_WinsWhenSurveyArcCompletesSameCycle()
    {
        var resolver =
            new AutonomousJudgementContextResolver();


        resolver.RecordBiologicalSurveyAcknowledgement(
            new[]
            {
                BodyUpdate(
                    4,
                    4)
            },
            Array.Empty<
                SystemBiologicalSurveyUnderstanding>(),
            InterestingContext(),
            Communicate());


        AutonomousJudgementContext context =
            Assert.IsType<AutonomousJudgementContext>(
                resolver.Resolve(
                    new AutonomousAttentionResolution(
                        Attention:
                            AttentionTarget.Safety,
                        Reason:
                            AutonomousAttentionReason.LowFuel),
                    Array.Empty<
                        BiologicalSurveyUpdateUnderstanding>(),
                    new[]
                    {
                        Survey(
                            (4, 4),
                            (5, 2))
                    },
                    CommanderAvailability.Available,
                    pendingBiologicalCuriosity:
                        null));


        Assert.Equal(
            AttentionTarget.Safety,
            context.Attention);

        Assert.Equal(
            AutonomousAttentionReason.LowFuel,
            context.AttentionReason);
    }


    private static BiologicalSurveyUpdateUnderstanding
        BodyUpdate(
            int bodyId,
            int signalCount)
    {
        return new BiologicalSurveyUpdateUnderstanding(
            Kind:
                BiologicalSurveyUpdateKind
                    .BiologicalSignalsObserved,
            BodyKey:
                new BodyBiologyKey(
                    123456789,
                    bodyId),
            BodyName:
                $"ARGUS Test {bodyId}",
            BiologicalSignalCount:
                signalCount,
            SurveyedGenuses:
                Array.Empty<
                    SurveyedBiologicalGenus>());
    }


    private static SystemBiologicalSurveyUnderstanding
        Survey(
            params (int BodyId, int SignalCount)[] bodies)
    {
        return new SystemBiologicalSurveyUnderstanding(
            SystemAddress:
                123456789,
            SystemName:
                "ARGUS Test System",
            BodyCount:
                8,
            BiologicalBodies:
                bodies
                    .Select(
                        body =>
                            new SystemBiologicalBodyUnderstanding(
                                BodyKey:
                                    new BodyBiologyKey(
                                        123456789,
                                        body.BodyId),
                                BodyName:
                                    $"ARGUS Test {body.BodyId}",
                                BiologicalSignalCount:
                                    body.SignalCount,
                                SurveyedGenuses:
                                    Array.Empty<
                                        SurveyedBiologicalGenus>()))
                    .ToList());
    }


    private static AutonomousJudgementContext
        InterestingContext()
    {
        return new AutonomousJudgementContext(
            Attention:
                AttentionTarget.Environment,
            AttentionReason:
                AutonomousAttentionReason
                    .InterestingBiologicalSignalCount,
            Availability:
                CommanderAvailability.Available,
            Significance:
                AutonomousAttentionSignificance.Noteworthy);
    }


    private static JudgementResult
        Communicate()
    {
        return new JudgementResult(
            Outcome:
                JudgementOutcome.Communicate,
            Behaviour:
                BehaviourMode.Crewmate,
            ShouldCommunicate:
                true,
            RequiresImmediateAttention:
                false);
    }
}
