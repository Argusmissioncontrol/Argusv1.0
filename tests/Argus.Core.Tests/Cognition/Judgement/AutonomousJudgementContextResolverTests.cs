using Argus.Core;
using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;
using Argus.Core.Cognition.Judgement;
using Argus.Core.Cognition.Understanding;

namespace Argus.Core.Tests.Cognition;

public sealed class AutonomousJudgementContextResolverTests
{
    [Fact]
    public void ExistingSafetyAttention_WinsOverNoteworthyBiology()
    {
        var resolver =
            new AutonomousJudgementContextResolver();


        AutonomousJudgementContext result =
            Assert.IsType<AutonomousJudgementContext>(
                resolver.Resolve(
                    new AutonomousAttentionResolution(
                        Attention:
                            AttentionTarget.Safety,
                        Reason:
                            AutonomousAttentionReason.LowFuel),
                    new[]
                    {
                        SurveyWithSignalCount(
                            12)
                    },
                    CommanderAvailability.Available));


        Assert.Equal(
            AttentionTarget.Safety,
            result.Attention);

        Assert.Equal(
            AutonomousAttentionReason.LowFuel,
            result.AttentionReason);

        Assert.Equal(
            AutonomousAttentionSignificance.Noteworthy,
            result.Significance);
    }


    [Fact]
    public void ExistingShipConditionAttention_WinsOverNoteworthyBiology()
    {
        var resolver =
            new AutonomousJudgementContextResolver();


        AutonomousJudgementContext result =
            Assert.IsType<AutonomousJudgementContext>(
                resolver.Resolve(
                    new AutonomousAttentionResolution(
                        Attention:
                            AttentionTarget.ShipCondition,
                        Reason:
                            AutonomousAttentionReason.OverHeatingStarted),
                    new[]
                    {
                        SurveyWithSignalCount(
                            12)
                    },
                    CommanderAvailability.Available));


        Assert.Equal(
            AttentionTarget.ShipCondition,
            result.Attention);

        Assert.Equal(
            AutonomousAttentionReason.OverHeatingStarted,
            result.AttentionReason);
    }


    [Fact]
    public void NoExistingAttention_SparseBiologyBecomesRoutineEnvironmentContext()
    {
        var resolver =
            new AutonomousJudgementContextResolver();


        AutonomousJudgementContext result =
            Assert.IsType<AutonomousJudgementContext>(
                resolver.Resolve(
                    AutonomousAttentionResolution.None,
                    new[]
                    {
                        SurveyWithSignalCount(
                            2)
                    },
                    CommanderAvailability.Available));


        Assert.Equal(
            AttentionTarget.Environment,
            result.Attention);

        Assert.Equal(
            AutonomousAttentionReason.SparseBiologicalSignalCount,
            result.AttentionReason);

        Assert.Equal(
            AutonomousAttentionSignificance.Routine,
            result.Significance);
    }


    [Fact]
    public void NoExistingAttention_InterestingBiologyBecomesNoteworthyEnvironmentContext()
    {
        var resolver =
            new AutonomousJudgementContextResolver();


        AutonomousJudgementContext result =
            Assert.IsType<AutonomousJudgementContext>(
                resolver.Resolve(
                    AutonomousAttentionResolution.None,
                    new[]
                    {
                        SurveyWithSignalCount(
                            3)
                    },
                    CommanderAvailability.Available));


        Assert.Equal(
            AttentionTarget.Environment,
            result.Attention);

        Assert.Equal(
            AutonomousAttentionReason.InterestingBiologicalSignalCount,
            result.AttentionReason);

        Assert.Equal(
            AutonomousAttentionSignificance.Noteworthy,
            result.Significance);
    }


    [Fact]
    public void NoExistingAttention_NoteworthyBiologyBecomesNoteworthyEnvironmentContext()
    {
        var resolver =
            new AutonomousJudgementContextResolver();


        AutonomousJudgementContext result =
            Assert.IsType<AutonomousJudgementContext>(
                resolver.Resolve(
                    AutonomousAttentionResolution.None,
                    new[]
                    {
                        SurveyWithSignalCount(
                            12)
                    },
                    CommanderAvailability.Available));


        Assert.Equal(
            AttentionTarget.Environment,
            result.Attention);

        Assert.Equal(
            AutonomousAttentionReason.NoteworthyBiologicalSignalCount,
            result.AttentionReason);

        Assert.Equal(
            AutonomousAttentionSignificance.Noteworthy,
            result.Significance);
    }


    [Fact]
    public void NoAutonomousCandidates_ReturnsNoJudgementContext()
    {
        var resolver =
            new AutonomousJudgementContextResolver();


        AutonomousJudgementContext? result =
            resolver.Resolve(
                AutonomousAttentionResolution.None,
                Array.Empty<
                    SystemBiologicalSurveyUnderstanding>(),
                CommanderAvailability.Available);


        Assert.Null(
            result);
    }


    [Fact]
    public void MultipleBiologicalCompletionsWithoutExistingAttention_FailsTowardRestraint()
    {
        var resolver =
            new AutonomousJudgementContextResolver();


        AutonomousJudgementContext? result =
            resolver.Resolve(
                AutonomousAttentionResolution.None,
                new[]
                {
                    SurveyWithSignalCount(
                        12,
                        123456789),

                    SurveyWithSignalCount(
                        12,
                        987654321)
                },
                CommanderAvailability.Available);


        Assert.Null(
            result);
    }


    private static SystemBiologicalSurveyUnderstanding
        SurveyWithSignalCount(
            int biologicalSignalCount,
            long systemAddress =
                123456789)
    {
        return new SystemBiologicalSurveyUnderstanding(
            SystemAddress:
                systemAddress,
            SystemName:
                $"ARGUS Test System {systemAddress}",
            BodyCount:
                8,
            BiologicalBodies:
                new[]
                {
                    new SystemBiologicalBodyUnderstanding(
                        BodyKey:
                            new BodyBiologyKey(
                                systemAddress,
                                4),
                        BodyName:
                            $"ARGUS Test System {systemAddress} 4",
                        BiologicalSignalCount:
                            biologicalSignalCount,
                        SurveyedGenuses:
                            Array.Empty<
                                SurveyedBiologicalGenus>())
                });
    }
}