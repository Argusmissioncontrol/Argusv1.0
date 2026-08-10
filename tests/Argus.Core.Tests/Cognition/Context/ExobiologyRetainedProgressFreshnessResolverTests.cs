using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;

namespace Argus.Core.Tests.Cognition.Context;

public sealed class ExobiologyRetainedProgressFreshnessResolverTests
{
    private static readonly TimeSpan Lease =
        TimeSpan.FromMinutes(
            10);


    [Fact]
    public void Resolve_RememberedProgressWithoutProcessLocalScan_IsDormant()
    {
        var resolver =
            new ExobiologyRetainedProgressFreshnessResolver(
                Lease);


        ExobiologyRetainedProgressFreshnessContext result =
            resolver.Resolve(
                hasUnfinishedProgress:
                    true,

                observations:
                    [],

                nowUtc:
                    At("2026-08-10T08:00:00Z"));


        Assert.True(
            result.HasRetainedProgress);

        Assert.False(
            result.IsFresh);

        Assert.True(
            result.IsDormant);

        Assert.Null(
            result.Age);
    }


    [Fact]
    public void Resolve_FreshScanOrganic_StartsFreshnessLease()
    {
        var resolver =
            new ExobiologyRetainedProgressFreshnessResolver(
                Lease);


        DateTimeOffset observedAt =
            At("2026-08-10T08:00:00Z");


        ExobiologyRetainedProgressFreshnessContext result =
            resolver.Resolve(
                hasUnfinishedProgress:
                    true,

                observations:
                    [
                        OrganicScan(
                            observedAt)
                    ],

                nowUtc:
                    observedAt);


        Assert.True(
            result.HasRetainedProgress);

        Assert.True(
            result.IsFresh);

        Assert.False(
            result.IsDormant);

        Assert.Equal(
            TimeSpan.Zero,
            result.Age);
    }


    [Fact]
    public void Resolve_WithoutAnotherScan_RemainsFreshBeforeLeaseExpires()
    {
        var resolver =
            new ExobiologyRetainedProgressFreshnessResolver(
                Lease);


        DateTimeOffset observedAt =
            At("2026-08-10T08:00:00Z");


        resolver.Resolve(
            hasUnfinishedProgress:
                true,

            observations:
                [
                    OrganicScan(
                        observedAt)
                ],

            nowUtc:
                observedAt);


        ExobiologyRetainedProgressFreshnessContext result =
            resolver.Resolve(
                hasUnfinishedProgress:
                    true,

                observations:
                    [],

                nowUtc:
                    observedAt +
                    TimeSpan.FromMinutes(
                        9));


        Assert.True(
            result.IsFresh);

        Assert.False(
            result.IsDormant);

        Assert.Equal(
            TimeSpan.FromMinutes(
                9),
            result.Age);
    }


    [Fact]
    public void Resolve_AfterLeaseExpires_BecomesDormant()
    {
        var resolver =
            new ExobiologyRetainedProgressFreshnessResolver(
                Lease);


        DateTimeOffset observedAt =
            At("2026-08-10T08:00:00Z");


        resolver.Resolve(
            hasUnfinishedProgress:
                true,

            observations:
                [
                    OrganicScan(
                        observedAt)
                ],

            nowUtc:
                observedAt);


        ExobiologyRetainedProgressFreshnessContext result =
            resolver.Resolve(
                hasUnfinishedProgress:
                    true,

                observations:
                    [],

                nowUtc:
                    observedAt +
                    TimeSpan.FromMinutes(
                        11));


        Assert.True(
            result.HasRetainedProgress);

        Assert.False(
            result.IsFresh);

        Assert.True(
            result.IsDormant);

        Assert.Equal(
            TimeSpan.FromMinutes(
                11),
            result.Age);
    }


    [Fact]
    public void Resolve_LaterFreshScan_ReactivatesDormantProgress()
    {
        var resolver =
            new ExobiologyRetainedProgressFreshnessResolver(
                Lease);


        DateTimeOffset firstScan =
            At("2026-08-10T08:00:00Z");


        resolver.Resolve(
            hasUnfinishedProgress:
                true,

            observations:
                [
                    OrganicScan(
                        firstScan)
                ],

            nowUtc:
                firstScan);


        resolver.Resolve(
            hasUnfinishedProgress:
                true,

            observations:
                [],

            nowUtc:
                firstScan +
                TimeSpan.FromMinutes(
                    11));


        DateTimeOffset resumedScan =
            firstScan +
            TimeSpan.FromMinutes(
                20);


        ExobiologyRetainedProgressFreshnessContext result =
            resolver.Resolve(
                hasUnfinishedProgress:
                    true,

                observations:
                    [
                        OrganicScan(
                            resumedScan)
                    ],

                nowUtc:
                    resumedScan);


        Assert.True(
            result.IsFresh);

        Assert.False(
            result.IsDormant);

        Assert.Equal(
            TimeSpan.Zero,
            result.Age);
    }


    [Fact]
    public void Resolve_ReplayedOlderScan_DoesNotRearmExpiredLease()
    {
        var resolver =
            new ExobiologyRetainedProgressFreshnessResolver(
                Lease);


        DateTimeOffset firstScan =
            At("2026-08-10T08:00:00Z");


        resolver.Resolve(
            hasUnfinishedProgress:
                true,

            observations:
                [
                    OrganicScan(
                        firstScan)
                ],

            nowUtc:
                firstScan);


        DateTimeOffset later =
            firstScan +
            TimeSpan.FromMinutes(
                20);


        ExobiologyRetainedProgressFreshnessContext result =
            resolver.Resolve(
                hasUnfinishedProgress:
                    true,

                observations:
                    [
                        OrganicScan(
                            firstScan)
                    ],

                nowUtc:
                    later);


        Assert.False(
            result.IsFresh);

        Assert.True(
            result.IsDormant);

        Assert.Equal(
            TimeSpan.FromMinutes(
                20),
            result.Age);
    }


    [Fact]
    public void Resolve_NoUnfinishedProgress_ResetsPreviousFreshness()
    {
        var resolver =
            new ExobiologyRetainedProgressFreshnessResolver(
                Lease);


        DateTimeOffset firstScan =
            At("2026-08-10T08:00:00Z");


        resolver.Resolve(
            hasUnfinishedProgress:
                true,

            observations:
                [
                    OrganicScan(
                        firstScan)
                ],

            nowUtc:
                firstScan);


        ExobiologyRetainedProgressFreshnessContext cleared =
            resolver.Resolve(
                hasUnfinishedProgress:
                    false,

                observations:
                    [],

                nowUtc:
                    firstScan +
                    TimeSpan.FromMinutes(
                        1));


        Assert.False(
            cleared.HasRetainedProgress);

        Assert.False(
            cleared.IsFresh);

        Assert.False(
            cleared.IsDormant);


        ExobiologyRetainedProgressFreshnessContext rememberedAgain =
            resolver.Resolve(
                hasUnfinishedProgress:
                    true,

                observations:
                    [],

                nowUtc:
                    firstScan +
                    TimeSpan.FromMinutes(
                        2));


        Assert.True(
            rememberedAgain.HasRetainedProgress);

        Assert.False(
            rememberedAgain.IsFresh);

        Assert.True(
            rememberedAgain.IsDormant);
    }


    [Fact]
    public void Resolve_FutureTimestamp_ClampsAgeToZero()
    {
        var resolver =
            new ExobiologyRetainedProgressFreshnessResolver(
                Lease);


        DateTimeOffset now =
            At("2026-08-10T08:00:00Z");


        ExobiologyRetainedProgressFreshnessContext result =
            resolver.Resolve(
                hasUnfinishedProgress:
                    true,

                observations:
                    [
                        OrganicScan(
                            now +
                            TimeSpan.FromSeconds(
                                2))
                    ],

                nowUtc:
                    now);


        Assert.True(
            result.IsFresh);

        Assert.Equal(
            TimeSpan.Zero,
            result.Age);
    }


    private static Observation OrganicScan(
        DateTimeOffset timestamp)
    {
        return new Observation(
            EventName:
                "ScanOrganic",

            Timestamp:
                timestamp,

            RawData:
                """
                {
                    "event":"ScanOrganic",
                    "ScanType":"Sample"
                }
                """);
    }


    private static DateTimeOffset At(
        string timestamp)
    {
        return DateTimeOffset.Parse(
            timestamp);
    }
}
