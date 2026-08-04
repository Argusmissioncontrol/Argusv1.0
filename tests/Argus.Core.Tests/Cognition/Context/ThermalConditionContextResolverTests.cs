using Argus.Core.Cognition.Context;

namespace Argus.Core.Tests.Cognition;

public sealed class ThermalConditionContextResolverTests
{
    private static readonly TimeSpan SustainedThreshold =
        TimeSpan.FromSeconds(10);

    private static readonly DateTimeOffset StartTime =
        DateTimeOffset.Parse(
            "2026-08-04T21:00:00Z");

    [Fact]
    public void OverHeating_WhenConditionBegins_StartsThermalEpisode()
    {
        var resolver =
            new ThermalConditionContextResolver(
                SustainedThreshold);

        ThermalConditionContext result =
            resolver.Resolve(
                overHeatingActive: true,
                now: StartTime);

        Assert.True(
            result.OverHeating);

        Assert.Equal(
            TimeSpan.Zero,
            result.Duration);

        Assert.False(
            result.IsSustained);

        Assert.False(
            result.BecameSustained);
    }

    [Fact]
    public void OverHeating_BeforeThreshold_IsNotYetSustained()
    {
        var resolver =
            new ThermalConditionContextResolver(
                SustainedThreshold);

        resolver.Resolve(
            overHeatingActive: true,
            now: StartTime);

        ThermalConditionContext result =
            resolver.Resolve(
                overHeatingActive: true,
                now:
                    StartTime.AddSeconds(9));

        Assert.True(
            result.OverHeating);

        Assert.Equal(
            TimeSpan.FromSeconds(9),
            result.Duration);

        Assert.False(
            result.IsSustained);

        Assert.False(
            result.BecameSustained);
    }

    [Fact]
    public void OverHeating_WhenThresholdIsReached_BecomesSustained()
    {
        var resolver =
            new ThermalConditionContextResolver(
                SustainedThreshold);

        resolver.Resolve(
            overHeatingActive: true,
            now: StartTime);

        ThermalConditionContext result =
            resolver.Resolve(
                overHeatingActive: true,
                now:
                    StartTime.AddSeconds(10));

        Assert.True(
            result.OverHeating);

        Assert.Equal(
            TimeSpan.FromSeconds(10),
            result.Duration);

        Assert.True(
            result.IsSustained);

        Assert.True(
            result.BecameSustained);
    }

    [Fact]
    public void SustainedOverHeating_AfterThreshold_DoesNotBecomeSustainedAgain()
    {
        var resolver =
            new ThermalConditionContextResolver(
                SustainedThreshold);

        resolver.Resolve(
            overHeatingActive: true,
            now: StartTime);

        ThermalConditionContext firstSustained =
            resolver.Resolve(
                overHeatingActive: true,
                now:
                    StartTime.AddSeconds(10));

        ThermalConditionContext later =
            resolver.Resolve(
                overHeatingActive: true,
                now:
                    StartTime.AddSeconds(20));

        Assert.True(
            firstSustained.BecameSustained);

        Assert.True(
            later.IsSustained);

        Assert.False(
            later.BecameSustained);
    }

    [Fact]
    public void Cooling_EndsAndResetsThermalEpisode()
    {
        var resolver =
            new ThermalConditionContextResolver(
                SustainedThreshold);

        resolver.Resolve(
            overHeatingActive: true,
            now: StartTime);

        resolver.Resolve(
            overHeatingActive: true,
            now:
                StartTime.AddSeconds(10));

        ThermalConditionContext cooled =
            resolver.Resolve(
                overHeatingActive: false,
                now:
                    StartTime.AddSeconds(12));

        Assert.False(
            cooled.OverHeating);

        Assert.Equal(
            TimeSpan.Zero,
            cooled.Duration);

        Assert.False(
            cooled.IsSustained);

        Assert.False(
            cooled.BecameSustained);
    }

    [Fact]
    public void OverHeatingAfterCooling_CanBecomeSustainedAgain()
    {
        var resolver =
            new ThermalConditionContextResolver(
                SustainedThreshold);

        resolver.Resolve(
            overHeatingActive: true,
            now: StartTime);

        resolver.Resolve(
            overHeatingActive: true,
            now:
                StartTime.AddSeconds(10));

        resolver.Resolve(
            overHeatingActive: false,
            now:
                StartTime.AddSeconds(12));

        DateTimeOffset secondEpisodeStart =
            StartTime.AddSeconds(30);

        ThermalConditionContext restarted =
            resolver.Resolve(
                overHeatingActive: true,
                now:
                    secondEpisodeStart);

        ThermalConditionContext sustainedAgain =
            resolver.Resolve(
                overHeatingActive: true,
                now:
                    secondEpisodeStart.AddSeconds(10));

        Assert.Equal(
            TimeSpan.Zero,
            restarted.Duration);

        Assert.False(
            restarted.IsSustained);

        Assert.True(
            sustainedAgain.IsSustained);

        Assert.True(
            sustainedAgain.BecameSustained);
    }
}