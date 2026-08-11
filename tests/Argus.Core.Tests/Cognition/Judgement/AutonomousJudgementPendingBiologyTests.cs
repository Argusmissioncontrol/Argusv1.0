using Argus.Core;
using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;
using Argus.Core.Cognition.Judgement;
using Argus.Core.Cognition.Understanding;

namespace Argus.Core.Tests.Cognition;

// -----------------------------------------------------------------------------
// Operation COGNITION
//
// Protects the FM-026 reconsideration seam.
//
// Retained biological curiosity is a candidate for autonomous attention.
//
// It must not:
//
// - displace current Safety / ShipCondition attention;
// - displace fresh biological Understanding;
// - communicate while Commander availability remains unsuitable;
// - require a new journal event merely to be reconsidered later.
// -----------------------------------------------------------------------------

public sealed class AutonomousJudgementPendingBiologyTests
{
    [Fact]
    public void NoCurrentCandidate_AvailableCommander_ReconsidersPendingBiology()
    {
        var resolver =
            new AutonomousJudgementContextResolver();


        AutonomousJudgementContext pending =
            PendingInteresting();


        AutonomousJudgementContext result =
            Assert.IsType<AutonomousJudgementContext>(
                resolver.Resolve(
                    AutonomousAttentionResolution.None,
                    Array.Empty<
                        SystemBiologicalSurveyUnderstanding>(),
                    CommanderAvailability.Available,
                    pending));


        Assert.Equal(
            AttentionTarget.Environment,
            result.Attention);

        Assert.Equal(
            AutonomousAttentionReason
                .InterestingBiologicalSignalCount,
            result.AttentionReason);

        Assert.Equal(
            CommanderAvailability.Available,
            result.Availability);
    }


    [Fact]
    public void LimitedCommander_DoesNotReconsiderPendingBiology()
    {
        var resolver =
            new AutonomousJudgementContextResolver();


        AutonomousJudgementContext? result =
            resolver.Resolve(
                AutonomousAttentionResolution.None,
                Array.Empty<
                    SystemBiologicalSurveyUnderstanding>(),
                CommanderAvailability.Limited,
                PendingInteresting());


        Assert.Null(
            result);
    }


    [Fact]
    public void ExistingSafetyAttention_WinsOverPendingBiology()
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
                    Array.Empty<
                        SystemBiologicalSurveyUnderstanding>(),
                    CommanderAvailability.Available,
                    PendingInteresting()));


        Assert.Equal(
            AttentionTarget.Safety,
            result.Attention);

        Assert.Equal(
            AutonomousAttentionReason.LowFuel,
            result.AttentionReason);
    }


    [Fact]
    public void FreshBiologicalUnderstanding_WinsOverPendingBiology()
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
                            6)
                    },
                    CommanderAvailability.Available,
                    PendingInteresting()));


        Assert.Equal(
            AutonomousAttentionReason
                .StrongBiologicalSignalCount,
            result.AttentionReason);
    }


    private static AutonomousJudgementContext
        PendingInteresting()
    {
        return new AutonomousJudgementContext(
            Attention:
                AttentionTarget.Environment,
            AttentionReason:
                AutonomousAttentionReason
                    .InterestingBiologicalSignalCount,
            Availability:
                CommanderAvailability.Limited,
            Significance:
                AutonomousAttentionSignificance.Noteworthy);
    }


    private static SystemBiologicalSurveyUnderstanding
        SurveyWithSignalCount(
            int biologicalSignalCount)
    {
        const long systemAddress =
            123456789;


        return new SystemBiologicalSurveyUnderstanding(
            SystemAddress:
                systemAddress,
            SystemName:
                "ARGUS Test System",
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
                            "ARGUS Test System 4",
                        BiologicalSignalCount:
                            biologicalSignalCount,
                        SurveyedGenuses:
                            Array.Empty<
                                SurveyedBiologicalGenus>())
                });
    }
}