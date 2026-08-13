using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;
using Argus.Core.Cognition.Judgement;
using Argus.Core.Cognition.Understanding;
using Xunit;

namespace Argus.Core.Tests.Cognition.Judgement;

public sealed class DssEfficiencyAutonomousArbitrationTests
{
    [Fact]
    public void EstablishedDssStreak_WhenAvailable_ReachesGenericJudgement()
    {
        AutonomousJudgementContext context =
            Assert.IsType<AutonomousJudgementContext>(
                new AutonomousJudgementContextResolver()
                    .Resolve(
                        establishedAttention:
                            AutonomousAttentionResolution.None,
                        confirmedSpeciesValue:
                            null,
                        biologicalSurveyUpdates:
                            Array.Empty<
                                BiologicalSurveyUpdateUnderstanding>(),
                        systemBiologicalSurveyUpdates:
                            Array.Empty<
                                SystemBiologicalSurveyUnderstanding>(),
                        dssEfficiencyUpdates:
                            new[]
                            {
                                Established()
                            },
                        availability:
                            CommanderAvailability.Available,
                        pendingBiologicalCuriosity:
                            null));


        JudgementResult judgement =
            new JudgementEngine()
                .Evaluate(
                    context);


        Assert.Equal(
            AutonomousAttentionReason
                .DssEfficiencyStreakEstablished,
            context.AttentionReason);

        Assert.Equal(
            JudgementOutcome.Communicate,
            judgement.Outcome);

        Assert.True(
            judgement.ShouldCommunicate);
    }


    [Fact]
    public void ExistingSafetyAttention_WinsOverDssStreak()
    {
        AutonomousJudgementContext context =
            Assert.IsType<AutonomousJudgementContext>(
                new AutonomousJudgementContextResolver()
                    .Resolve(
                        establishedAttention:
                            new AutonomousAttentionResolution(
                                Attention:
                                    AttentionTarget.Safety,
                                Reason:
                                    AutonomousAttentionReason.LowFuel),
                        confirmedSpeciesValue:
                            null,
                        biologicalSurveyUpdates:
                            Array.Empty<
                                BiologicalSurveyUpdateUnderstanding>(),
                        systemBiologicalSurveyUpdates:
                            Array.Empty<
                                SystemBiologicalSurveyUnderstanding>(),
                        dssEfficiencyUpdates:
                            new[]
                            {
                                Established()
                            },
                        availability:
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


    [Fact]
    public void FreshBiologicalMeaning_WinsOverDssStreak()
    {
        AutonomousJudgementContext context =
            Assert.IsType<AutonomousJudgementContext>(
                new AutonomousJudgementContextResolver()
                    .Resolve(
                        establishedAttention:
                            AutonomousAttentionResolution.None,
                        confirmedSpeciesValue:
                            null,
                        biologicalSurveyUpdates:
                            new[]
                            {
                                new BiologicalSurveyUpdateUnderstanding(
                                    Kind:
                                        BiologicalSurveyUpdateKind
                                            .BiologicalSignalsObserved,
                                    BodyKey:
                                        new BodyBiologyKey(
                                            123456789,
                                            4),
                                    BodyName:
                                        "ARGUS Test 4",
                                    BiologicalSignalCount:
                                        6,
                                    SurveyedGenuses:
                                        Array.Empty<
                                            SurveyedBiologicalGenus>())
                            },
                        systemBiologicalSurveyUpdates:
                            Array.Empty<
                                SystemBiologicalSurveyUnderstanding>(),
                        dssEfficiencyUpdates:
                            new[]
                            {
                                Established()
                            },
                        availability:
                            CommanderAvailability.Available,
                        pendingBiologicalCuriosity:
                            null));


        Assert.Equal(
            AutonomousAttentionReason
                .StrongBiologicalSignalCount,
            context.AttentionReason);
    }


    [Fact]
    public void FreshDssStreak_WinsOverOlderPendingBiologicalCuriosity()
    {
        var pending =
            new AutonomousJudgementContext(
                Attention:
                    AttentionTarget.Environment,
                AttentionReason:
                    AutonomousAttentionReason
                        .InterestingBiologicalSignalCount,
                Availability:
                    CommanderAvailability.Limited,
                Significance:
                    AutonomousAttentionSignificance.Noteworthy);


        AutonomousJudgementContext context =
            Assert.IsType<AutonomousJudgementContext>(
                new AutonomousJudgementContextResolver()
                    .Resolve(
                        establishedAttention:
                            AutonomousAttentionResolution.None,
                        confirmedSpeciesValue:
                            null,
                        biologicalSurveyUpdates:
                            Array.Empty<
                                BiologicalSurveyUpdateUnderstanding>(),
                        systemBiologicalSurveyUpdates:
                            Array.Empty<
                                SystemBiologicalSurveyUnderstanding>(),
                        dssEfficiencyUpdates:
                            new[]
                            {
                                Established()
                            },
                        availability:
                            CommanderAvailability.Available,
                        pendingBiologicalCuriosity:
                            pending));


        Assert.Equal(
            AutonomousAttentionReason
                .DssEfficiencyStreakEstablished,
            context.AttentionReason);
    }


    [Fact]
    public void MultipleNoteworthyDssTransitionsInOneBatch_FailTowardRestraint()
    {
        var resolver =
            new DssEfficiencyJudgementContextResolver();


        AutonomousJudgementContext? result =
            resolver.Resolve(
                new[]
                {
                    Established(),

                    new DssEfficiencyStreakContext(
                        Meaning:
                            DssEfficiencyStreakMeaning.StreakBroken,
                        ConsecutiveAchievements:
                            0,
                        PreviousStreakLength:
                            5)
                },
                CommanderAvailability.Available);


        Assert.Null(
            result);
    }


    private static DssEfficiencyStreakContext Established()
    {
        return new DssEfficiencyStreakContext(
            Meaning:
                DssEfficiencyStreakMeaning.StreakEstablished,
            ConsecutiveAchievements:
                3,
            PreviousStreakLength:
                null);
    }
}
