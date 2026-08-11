using Argus.Core;
using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;
using Argus.Core.Cognition.Judgement;
using Argus.Core.Cognition.Understanding;

namespace Argus.Core.Tests.Cognition;

// -----------------------------------------------------------------------------
// FM-030.
//
// Proves the short-lived survey-arc meaning:
//
// - only one noteworthy biological hit survived the completed picture;
// - several noteworthy bodies ultimately shaped the system;
// - unspoken observations do not become shared acknowledged context;
// - completion without an earlier acknowledgement has no arc;
// - completion consumes the arc;
// - same-batch body discovery + completion does not leave stale state.
// -----------------------------------------------------------------------------

public sealed class BiologicalSurveyArcResolverTests
{
    [Fact]
    public void Completion_AfterAcknowledgedInterestingBodyAndOnlySparseElsewhere_ResolvesOnlyNoteworthyHit()
    {
        var resolver =
            new BiologicalSurveyArcResolver();


        resolver.RecordAcknowledgement(
            new[]
            {
                BodyUpdate(
                    123456789,
                    4,
                    4)
            },
            Array.Empty<
                SystemBiologicalSurveyUnderstanding>(),
            InterestingContext(),
            Communicate());


        AutonomousJudgementContext result =
            Assert.IsType<AutonomousJudgementContext>(
                resolver.ResolveCompletion(
                    new[]
                    {
                        Survey(
                            123456789,
                            (4, 4),
                            (5, 2))
                    },
                    CommanderAvailability.Available));


        Assert.Equal(
            AutonomousAttentionReason
                .BiologicalSurveyOnlyNoteworthyHit,
            result.AttentionReason);

        Assert.Equal(
            AutonomousAttentionSignificance.Noteworthy,
            result.Significance);
    }


    [Fact]
    public void Completion_AfterAcknowledgedBodyWithAnotherNoteworthyBody_ResolvesMultipleNoteworthyBodies()
    {
        var resolver =
            new BiologicalSurveyArcResolver();


        resolver.RecordAcknowledgement(
            new[]
            {
                BodyUpdate(
                    123456789,
                    4,
                    4)
            },
            Array.Empty<
                SystemBiologicalSurveyUnderstanding>(),
            InterestingContext(),
            Communicate());


        AutonomousJudgementContext result =
            Assert.IsType<AutonomousJudgementContext>(
                resolver.ResolveCompletion(
                    new[]
                    {
                        Survey(
                            123456789,
                            (4, 4),
                            (5, 5),
                            (6, 1))
                    },
                    CommanderAvailability.Available));


        Assert.Equal(
            AutonomousAttentionReason
                .BiologicalSurveyMultipleNoteworthyBodies,
            result.AttentionReason);
    }


    [Fact]
    public void Completion_WithoutEarlierAcknowledgement_HasNoSurveyArcMeaning()
    {
        var resolver =
            new BiologicalSurveyArcResolver();


        Assert.Null(
            resolver.ResolveCompletion(
                new[]
                {
                    Survey(
                        123456789,
                        (4, 4))
                },
                CommanderAvailability.Available));
    }


    [Fact]
    public void SilentBodyObservation_DoesNotBecomeSharedAcknowledgedSurveyArc()
    {
        var resolver =
            new BiologicalSurveyArcResolver();


        resolver.RecordAcknowledgement(
            new[]
            {
                BodyUpdate(
                    123456789,
                    4,
                    4)
            },
            Array.Empty<
                SystemBiologicalSurveyUnderstanding>(),
            InterestingContext(),
            Observe());


        Assert.Null(
            resolver.ResolveCompletion(
                new[]
                {
                    Survey(
                        123456789,
                        (4, 4),
                        (5, 2))
                },
                CommanderAvailability.Available));
    }


    [Fact]
    public void Completion_ConsumesSurveyArcState()
    {
        var resolver =
            new BiologicalSurveyArcResolver();

        SystemBiologicalSurveyUnderstanding survey =
            Survey(
                123456789,
                (4, 4),
                (5, 2));


        resolver.RecordAcknowledgement(
            new[]
            {
                BodyUpdate(
                    123456789,
                    4,
                    4)
            },
            Array.Empty<
                SystemBiologicalSurveyUnderstanding>(),
            InterestingContext(),
            Communicate());


        Assert.NotNull(
            resolver.ResolveCompletion(
                new[]
                {
                    survey
                },
                CommanderAvailability.Available));


        Assert.Null(
            resolver.ResolveCompletion(
                new[]
                {
                    survey
                },
                CommanderAvailability.Available));
    }


    [Fact]
    public void BodyAcknowledgedInSameBatchAsCompletion_DoesNotLeaveUnfinishableArc()
    {
        var resolver =
            new BiologicalSurveyArcResolver();

        SystemBiologicalSurveyUnderstanding completion =
            Survey(
                123456789,
                (4, 4));


        resolver.RecordAcknowledgement(
            new[]
            {
                BodyUpdate(
                    123456789,
                    4,
                    4)
            },
            new[]
            {
                completion
            },
            InterestingContext(),
            Communicate());


        Assert.Null(
            resolver.ResolveCompletion(
                new[]
                {
                    completion
                },
                CommanderAvailability.Available));
    }


    private static BiologicalSurveyUpdateUnderstanding
        BodyUpdate(
            long systemAddress,
            int bodyId,
            int signalCount)
    {
        return new BiologicalSurveyUpdateUnderstanding(
            Kind:
                BiologicalSurveyUpdateKind
                    .BiologicalSignalsObserved,
            BodyKey:
                new BodyBiologyKey(
                    systemAddress,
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
            long systemAddress,
            params (int BodyId, int SignalCount)[] bodies)
    {
        return new SystemBiologicalSurveyUnderstanding(
            SystemAddress:
                systemAddress,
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
                                        systemAddress,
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


    private static JudgementResult
        Observe()
    {
        return new JudgementResult(
            Outcome:
                JudgementOutcome.Observe,
            Behaviour:
                BehaviourMode.Observer,
            ShouldCommunicate:
                false,
            RequiresImmediateAttention:
                false);
    }
}
