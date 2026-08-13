using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;
using Argus.Core.Cognition.Judgement;
using Xunit;

namespace Argus.Core.Tests.Cognition.Judgement;

public sealed class DssEfficiencyJudgementContextResolverTests
{
    [Fact]
    public void RoutineDssResult_DoesNotClaimAutonomousAttention()
    {
        AutonomousJudgementContext? result =
            new DssEfficiencyJudgementContextResolver()
                .Resolve(
                    new DssEfficiencyStreakContext(
                        Meaning:
                            DssEfficiencyStreakMeaning.Routine,
                        ConsecutiveAchievements:
                            1,
                        PreviousStreakLength:
                            null),
                    CommanderAvailability.Available);


        Assert.Null(
            result);
    }


    [Fact]
    public void EstablishedThreeMapStreak_BecomesNoteworthyEnvironmentContext()
    {
        AutonomousJudgementContext result =
            Assert.IsType<AutonomousJudgementContext>(
                new DssEfficiencyJudgementContextResolver()
                    .Resolve(
                        new DssEfficiencyStreakContext(
                            Meaning:
                                DssEfficiencyStreakMeaning
                                    .StreakEstablished,
                            ConsecutiveAchievements:
                                3,
                            PreviousStreakLength:
                                null),
                        CommanderAvailability.Available));


        Assert.Equal(
            AttentionTarget.Environment,
            result.Attention);

        Assert.Equal(
            AutonomousAttentionReason
                .DssEfficiencyStreakEstablished,
            result.AttentionReason);

        Assert.Equal(
            AutonomousAttentionSignificance.Noteworthy,
            result.Significance);
    }


    [Fact]
    public void BrokenEstablishedStreak_BecomesDistinctNoteworthyMeaning()
    {
        AutonomousJudgementContext result =
            Assert.IsType<AutonomousJudgementContext>(
                new DssEfficiencyJudgementContextResolver()
                    .Resolve(
                        new DssEfficiencyStreakContext(
                            Meaning:
                                DssEfficiencyStreakMeaning
                                    .StreakBroken,
                            ConsecutiveAchievements:
                                0,
                            PreviousStreakLength:
                                5),
                        CommanderAvailability.Available));


        Assert.Equal(
            AutonomousAttentionReason
                .DssEfficiencyStreakBroken,
            result.AttentionReason);

        Assert.Equal(
            AutonomousAttentionSignificance.Noteworthy,
            result.Significance);
    }
}
