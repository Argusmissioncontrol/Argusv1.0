using Argus.Core.Cognition.Context;
using Argus.Core.Cognition.Understanding;
using Xunit;

namespace Argus.Core.Tests.Cognition.Context;

public sealed class DssEfficiencyStreakContextResolverTests
{
    [Fact]
    public void ThirdConsecutiveAchievement_EstablishesStreakOnce()
    {
        var resolver =
            new DssEfficiencyStreakContextResolver();


        DssEfficiencyStreakContext first =
            resolver.Resolve(
                Performance(
                    DssMappingPerformanceResult.Achieved));

        DssEfficiencyStreakContext second =
            resolver.Resolve(
                Performance(
                    DssMappingPerformanceResult.Achieved));

        DssEfficiencyStreakContext third =
            resolver.Resolve(
                Performance(
                    DssMappingPerformanceResult.Achieved));

        DssEfficiencyStreakContext fourth =
            resolver.Resolve(
                Performance(
                    DssMappingPerformanceResult.Achieved));


        Assert.Equal(
            DssEfficiencyStreakMeaning.Routine,
            first.Meaning);

        Assert.Equal(
            DssEfficiencyStreakMeaning.Routine,
            second.Meaning);

        Assert.Equal(
            DssEfficiencyStreakMeaning.StreakEstablished,
            third.Meaning);

        Assert.Equal(
            3,
            third.ConsecutiveAchievements);

        Assert.Equal(
            DssEfficiencyStreakMeaning.Routine,
            fourth.Meaning);

        Assert.Equal(
            4,
            fourth.ConsecutiveAchievements);
    }


    [Fact]
    public void FiveAchievementsThenMiss_BreaksEstablishedFiveMapStreak()
    {
        var resolver =
            new DssEfficiencyStreakContextResolver();


        for (int i = 0; i < 5; i++)
        {
            _ =
                resolver.Resolve(
                    Performance(
                        DssMappingPerformanceResult.Achieved));
        }


        DssEfficiencyStreakContext broken =
            resolver.Resolve(
                Performance(
                    DssMappingPerformanceResult.Missed));


        Assert.Equal(
            DssEfficiencyStreakMeaning.StreakBroken,
            broken.Meaning);

        Assert.Equal(
            5,
            broken.PreviousStreakLength);

        Assert.Equal(
            0,
            broken.ConsecutiveAchievements);
    }


    [Fact]
    public void MissBeforeThree_IsRoutineAndResetsProgress()
    {
        var resolver =
            new DssEfficiencyStreakContextResolver();


        _ =
            resolver.Resolve(
                Performance(
                    DssMappingPerformanceResult.Achieved));

        _ =
            resolver.Resolve(
                Performance(
                    DssMappingPerformanceResult.Achieved));


        DssEfficiencyStreakContext missed =
            resolver.Resolve(
                Performance(
                    DssMappingPerformanceResult.Missed));


        Assert.Equal(
            DssEfficiencyStreakMeaning.Routine,
            missed.Meaning);

        Assert.Equal(
            0,
            missed.ConsecutiveAchievements);

        Assert.Null(
            missed.PreviousStreakLength);
    }


    [Fact]
    public void NotApplicable_IsNeutralAndDoesNotBreakDevelopingStreak()
    {
        var resolver =
            new DssEfficiencyStreakContextResolver();


        _ =
            resolver.Resolve(
                Performance(
                    DssMappingPerformanceResult.Achieved));

        _ =
            resolver.Resolve(
                Performance(
                    DssMappingPerformanceResult.Achieved));


        DssEfficiencyStreakContext neutral =
            resolver.Resolve(
                Performance(
                    DssMappingPerformanceResult.NotApplicable));


        DssEfficiencyStreakContext third =
            resolver.Resolve(
                Performance(
                    DssMappingPerformanceResult.Achieved));


        Assert.Equal(
            DssEfficiencyStreakMeaning.Neutral,
            neutral.Meaning);

        Assert.Equal(
            2,
            neutral.ConsecutiveAchievements);

        Assert.Equal(
            DssEfficiencyStreakMeaning.StreakEstablished,
            third.Meaning);
    }


    private static DssMappingPerformanceUnderstanding Performance(
        DssMappingPerformanceResult result)
    {
        return new DssMappingPerformanceUnderstanding(
            BodyName:
                "ARGUS Test",
            SystemAddress:
                123456789,
            BodyId:
                4,
            ProbesUsed:
                result ==
                    DssMappingPerformanceResult.NotApplicable
                    ? 2
                    : 3,
            EfficiencyTarget:
                result ==
                    DssMappingPerformanceResult.NotApplicable
                    ? 0
                    : 4,
            Margin:
                result ==
                    DssMappingPerformanceResult.Achieved
                    ? 1
                    : result ==
                        DssMappingPerformanceResult.Missed
                        ? -1
                        : null,
            Result:
                result,
            ObservedAtUtc:
                DateTimeOffset.Parse(
                    "2026-08-12T17:19:42Z"));
    }
}
