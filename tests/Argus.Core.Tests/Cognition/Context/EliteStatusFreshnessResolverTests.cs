using Argus.Core.Cognition.Context;
using Argus.Core.Cognition.Perception;

namespace Argus.Core.Tests.Cognition.Context;

public sealed class EliteStatusFreshnessResolverTests
{
    private static readonly TimeSpan Lease =
        TimeSpan.FromSeconds(
            10);

    private static readonly DateTimeOffset Now =
        DateTimeOffset.Parse(
            "2026-08-15T18:00:00Z");


    [Fact]
    public void Resolve_NoSnapshot_IsNotFresh()
    {
        var resolver =
            new EliteStatusFreshnessResolver(
                Lease);


        EliteStatusFreshnessContext result =
            resolver.Resolve(
                status:
                    null,
                nowUtc:
                    Now);


        Assert.False(
            result.HasSnapshot);

        Assert.False(
            result.IsFresh);

        Assert.False(
            result.IsStale);

        Assert.Null(
            result.Age);
    }


    [Fact]
    public void Resolve_RecentSnapshot_IsFresh()
    {
        var resolver =
            new EliteStatusFreshnessResolver(
                Lease);


        EliteStatusFreshnessContext result =
            resolver.Resolve(
                StatusAt(
                    Now.AddSeconds(-4)),
                Now);


        Assert.True(
            result.HasSnapshot);

        Assert.True(
            result.IsFresh);

        Assert.False(
            result.IsStale);

        Assert.Equal(
            TimeSpan.FromSeconds(4),
            result.Age);
    }


    [Fact]
    public void Resolve_SnapshotAtLeaseBoundary_IsFresh()
    {
        var resolver =
            new EliteStatusFreshnessResolver(
                Lease);


        EliteStatusFreshnessContext result =
            resolver.Resolve(
                StatusAt(
                    Now - Lease),
                Now);


        Assert.True(
            result.IsFresh);

        Assert.Equal(
            Lease,
            result.Age);
    }


    [Fact]
    public void Resolve_OlderThanLease_IsStale()
    {
        var resolver =
            new EliteStatusFreshnessResolver(
                Lease);


        EliteStatusFreshnessContext result =
            resolver.Resolve(
                StatusAt(
                    Now.AddSeconds(-11)),
                Now);


        Assert.True(
            result.HasSnapshot);

        Assert.False(
            result.IsFresh);

        Assert.True(
            result.IsStale);

        Assert.Equal(
            TimeSpan.FromSeconds(11),
            result.Age);
    }


    [Fact]
    public void Resolve_MissingTimestamp_DoesNotInventFreshnessOrStaleness()
    {
        var resolver =
            new EliteStatusFreshnessResolver(
                Lease);


        EliteStatusFreshnessContext result =
            resolver.Resolve(
                StatusAt(
                    DateTimeOffset.MinValue),
                Now);


        Assert.True(
            result.HasSnapshot);

        Assert.False(
            result.IsFresh);

        Assert.False(
            result.IsStale);

        Assert.Null(
            result.Age);
    }


    [Fact]
    public void Resolve_FutureTimestamp_DoesNotInventFreshnessOrStaleness()
    {
        var resolver =
            new EliteStatusFreshnessResolver(
                Lease);


        EliteStatusFreshnessContext result =
            resolver.Resolve(
                StatusAt(
                    Now.AddSeconds(1)),
                Now);


        Assert.True(
            result.HasSnapshot);

        Assert.False(
            result.IsFresh);

        Assert.False(
            result.IsStale);

        Assert.Null(
            result.Age);
    }


    private static EliteStatus StatusAt(
        DateTimeOffset timestamp)
    {
        return new EliteStatus(
            Timestamp:
                timestamp,

            SelectedWeapon:
                null,

            SelectedWeaponLocalised:
                null);
    }
}
