using Argus.Core;
using Argus.Core.Cognition.Information;
using Xunit;


namespace Argus.Core.Tests.Cognition.Information;


public sealed class HistoricalBacktrackResolverTests
{
    private static readonly DateTimeOffset T0 =
        new(
            2026,
            8,
            16,
            12,
            0,
            0,
            TimeSpan.Zero);


    [Fact]
    public void Resolve_RecentContiguousJourney_ReturnsReverseBacktrackToTarget()
    {
        var resolver =
            new HistoricalBacktrackResolver();

        HistoricalTraversalFact[] traversals =
        [
            Traversal(
                from: 100,
                to: 200,
                distanceLy: 10.0,
                minute: 1),

            Traversal(
                from: 200,
                to: 300,
                distanceLy: 11.0,
                minute: 2),

            Traversal(
                from: 300,
                to: 400,
                distanceLy: 12.0,
                minute: 3),

            Traversal(
                from: 400,
                to: 500,
                distanceLy: 13.0,
                minute: 4)
        ];


        HistoricalBacktrackResolution result =
            resolver.Resolve(
                currentSystemAddress: 500,
                targetSystemAddress: 300,
                traversals,
                Capability(
                    reportedMaxJumpRangeLy:
                        20.0));


        Assert.True(
            result.IsKnownRoute);

        Assert.Equal(
            HistoricalBacktrackStopReason.None,
            result.StopReason);

        Assert.Equal(
            2,
            result.Legs.Count);


        Assert.Equal(
            500,
            result.Legs[0].FromSystemAddress);

        Assert.Equal(
            400,
            result.Legs[0].ToSystemAddress);


        Assert.Equal(
            400,
            result.Legs[1].FromSystemAddress);

        Assert.Equal(
            300,
            result.Legs[1].ToSystemAddress);
    }


    [Fact]
    public void Resolve_BacktrackLegPreservesOriginalObservedDirection()
    {
        var resolver =
            new HistoricalBacktrackResolver();

        HistoricalTraversalFact evidence =
            Traversal(
                from: 400,
                to: 500,
                distanceLy: 13.0,
                minute: 1);


        HistoricalBacktrackResolution result =
            resolver.Resolve(
                currentSystemAddress: 500,
                targetSystemAddress: 400,
                new[]
                {
                    evidence
                },
                Capability(
                    reportedMaxJumpRangeLy:
                        20.0));


        HistoricalBacktrackLeg leg =
            Assert.Single(
                result.Legs);


        Assert.Equal(
            500,
            leg.FromSystemAddress);

        Assert.Equal(
            400,
            leg.ToSystemAddress);


        Assert.Same(
            evidence,
            leg.HistoricalEvidence);

        Assert.Equal(
            400,
            leg.HistoricalEvidence.FromSystemAddress);

        Assert.Equal(
            500,
            leg.HistoricalEvidence.ToSystemAddress);
    }


    [Fact]
    public void Resolve_TargetIsCurrentSystem_IsKnownWithoutTravelOrCapability()
    {
        var resolver =
            new HistoricalBacktrackResolver();


        HistoricalBacktrackResolution result =
            resolver.Resolve(
                currentSystemAddress: 500,
                targetSystemAddress: 500,
                Array.Empty<HistoricalTraversalFact>(),
                currentCapability: null);


        Assert.True(
            result.IsKnownRoute);

        Assert.Empty(
            result.Legs);

        Assert.Equal(
            HistoricalBacktrackStopReason.None,
            result.StopReason);
    }


    [Fact]
    public void Resolve_MissingCurrentSystem_DoesNotClaimRoute()
    {
        var resolver =
            new HistoricalBacktrackResolver();


        HistoricalBacktrackResolution result =
            resolver.Resolve(
                currentSystemAddress: null,
                targetSystemAddress: 100,
                Array.Empty<HistoricalTraversalFact>(),
                Capability(
                    reportedMaxJumpRangeLy:
                        20.0));


        Assert.False(
            result.IsKnownRoute);

        Assert.Empty(
            result.Legs);

        Assert.Equal(
            HistoricalBacktrackStopReason.CurrentSystemUnknown,
            result.StopReason);
    }


    [Fact]
    public void Resolve_MissingCurrentCapability_DoesNotClaimTravelRoute()
    {
        var resolver =
            new HistoricalBacktrackResolver();

        HistoricalTraversalFact[] traversals =
        [
            Traversal(
                from: 100,
                to: 200,
                distanceLy: 10.0,
                minute: 1)
        ];


        HistoricalBacktrackResolution result =
            resolver.Resolve(
                currentSystemAddress: 200,
                targetSystemAddress: 100,
                traversals,
                currentCapability: null);


        Assert.False(
            result.IsKnownRoute);

        Assert.Empty(
            result.Legs);

        Assert.Equal(
            HistoricalBacktrackStopReason.CurrentCapabilityUnknown,
            result.StopReason);
    }


    [Fact]
    public void Resolve_DistanceExactlyAtReportedMaximum_IsRatedSupported()
    {
        var resolver =
            new HistoricalBacktrackResolver();

        HistoricalTraversalFact[] traversals =
        [
            Traversal(
                from: 100,
                to: 200,
                distanceLy: 42.5,
                minute: 1)
        ];


        HistoricalBacktrackResolution result =
            resolver.Resolve(
                currentSystemAddress: 200,
                targetSystemAddress: 100,
                traversals,
                Capability(
                    reportedMaxJumpRangeLy:
                        42.5));


        Assert.True(
            result.IsKnownRoute);

        HistoricalBacktrackLeg leg =
            Assert.Single(
                result.Legs);

        Assert.Equal(
            42.5,
            leg.JumpDistanceLy);
    }


    [Fact]
    public void Resolve_HistoricalBoostedLegBeyondOrdinaryRating_BlocksRoute()
    {
        var resolver =
            new HistoricalBacktrackResolver();

        HistoricalTraversalFact boosted =
            Traversal(
                from: 100,
                to: 200,
                distanceLy: 156.417,
                minute: 1,
                reportedBoostUsed: 4.0);


        HistoricalBacktrackResolution result =
            resolver.Resolve(
                currentSystemAddress: 200,
                targetSystemAddress: 100,
                new[]
                {
                    boosted
                },
                Capability(
                    reportedMaxJumpRangeLy:
                        42.519173));


        Assert.False(
            result.IsKnownRoute);

        Assert.Empty(
            result.Legs);

        Assert.Equal(
            HistoricalBacktrackStopReason.BeyondReportedOrdinaryRange,
            result.StopReason);


        Assert.Equal(
            4.0,
            boosted.ReportedBoostUsed);

        Assert.Equal(
            156.417,
            boosted.JumpDistanceLy);
    }


    [Fact]
    public void Resolve_UnsupportedOlderLeg_ReturnsOnlySupportedBacktrackPrefix()
    {
        var resolver =
            new HistoricalBacktrackResolver();

        HistoricalTraversalFact[] traversals =
        [
            Traversal(
                from: 100,
                to: 200,
                distanceLy: 60.0,
                minute: 1,
                reportedBoostUsed: 4.0),

            Traversal(
                from: 200,
                to: 300,
                distanceLy: 10.0,
                minute: 2),

            Traversal(
                from: 300,
                to: 400,
                distanceLy: 11.0,
                minute: 3)
        ];


        HistoricalBacktrackResolution result =
            resolver.Resolve(
                currentSystemAddress: 400,
                targetSystemAddress: 100,
                traversals,
                Capability(
                    reportedMaxJumpRangeLy:
                        42.0));


        Assert.False(
            result.IsKnownRoute);

        Assert.Equal(
            HistoricalBacktrackStopReason.BeyondReportedOrdinaryRange,
            result.StopReason);

        Assert.Equal(
            2,
            result.Legs.Count);


        Assert.Equal(
            400,
            result.Legs[0].FromSystemAddress);

        Assert.Equal(
            300,
            result.Legs[0].ToSystemAddress);


        Assert.Equal(
            300,
            result.Legs[1].FromSystemAddress);

        Assert.Equal(
            200,
            result.Legs[1].ToSystemAddress);
    }


    [Fact]
    public void Resolve_SequenceBreak_DoesNotSearchOlderGraphForConvenientStitch()
    {
        var resolver =
            new HistoricalBacktrackResolver();

        HistoricalTraversalFact[] traversals =
        [
            Traversal(
                from: 100,
                to: 200,
                distanceLy: 10.0,
                minute: 1),

            Traversal(
                from: 800,
                to: 900,
                distanceLy: 10.0,
                minute: 2),

            Traversal(
                from: 200,
                to: 300,
                distanceLy: 10.0,
                minute: 3)
        ];


        HistoricalBacktrackResolution result =
            resolver.Resolve(
                currentSystemAddress: 300,
                targetSystemAddress: 100,
                traversals,
                Capability(
                    reportedMaxJumpRangeLy:
                        20.0));


        Assert.False(
            result.IsKnownRoute);

        Assert.Equal(
            HistoricalBacktrackStopReason.HistoricalSequenceBreak,
            result.StopReason);


        HistoricalBacktrackLeg leg =
            Assert.Single(
                result.Legs);

        Assert.Equal(
            300,
            leg.FromSystemAddress);

        Assert.Equal(
            200,
            leg.ToSystemAddress);
    }


    [Fact]
    public void Resolve_LastTraversalNotAtCurrentSystem_DoesNotReachBackToOlderArrival()
    {
        var resolver =
            new HistoricalBacktrackResolver();

        HistoricalTraversalFact[] traversals =
        [
            Traversal(
                from: 100,
                to: 200,
                distanceLy: 10.0,
                minute: 1),

            Traversal(
                from: 200,
                to: 300,
                distanceLy: 10.0,
                minute: 2),

            Traversal(
                from: 300,
                to: 400,
                distanceLy: 10.0,
                minute: 3)
        ];


        HistoricalBacktrackResolution result =
            resolver.Resolve(
                currentSystemAddress: 300,
                targetSystemAddress: 100,
                traversals,
                Capability(
                    reportedMaxJumpRangeLy:
                        20.0));


        Assert.False(
            result.IsKnownRoute);

        Assert.Empty(
            result.Legs);

        Assert.Equal(
            HistoricalBacktrackStopReason.NoRecentHistoricalArrival,
            result.StopReason);
    }


    [Fact]
    public void Resolve_TargetBeyondBeginningOfRetainedSequence_DoesNotInventOlderRoute()
    {
        var resolver =
            new HistoricalBacktrackResolver();

        HistoricalTraversalFact[] traversals =
        [
            Traversal(
                from: 100,
                to: 200,
                distanceLy: 10.0,
                minute: 1),

            Traversal(
                from: 200,
                to: 300,
                distanceLy: 10.0,
                minute: 2)
        ];


        HistoricalBacktrackResolution result =
            resolver.Resolve(
                currentSystemAddress: 300,
                targetSystemAddress: 999,
                traversals,
                Capability(
                    reportedMaxJumpRangeLy:
                        20.0));


        Assert.False(
            result.IsKnownRoute);

        Assert.Equal(
            HistoricalBacktrackStopReason.HistoricalSequenceEnded,
            result.StopReason);

        Assert.Equal(
            2,
            result.Legs.Count);
    }


    [Fact]
    public void Resolve_DoesNotMutateHistoricalTraversalInput()
    {
        var resolver =
            new HistoricalBacktrackResolver();

        HistoricalTraversalFact first =
            Traversal(
                from: 100,
                to: 200,
                distanceLy: 10.0,
                minute: 1);

        HistoricalTraversalFact second =
            Traversal(
                from: 200,
                to: 300,
                distanceLy: 11.0,
                minute: 2);

        HistoricalTraversalFact[] traversals =
        [
            first,
            second
        ];


        _ =
            resolver.Resolve(
                currentSystemAddress: 300,
                targetSystemAddress: 100,
                traversals,
                Capability(
                    reportedMaxJumpRangeLy:
                        20.0));


        Assert.Equal(
            2,
            traversals.Length);

        Assert.Same(
            first,
            traversals[0]);

        Assert.Same(
            second,
            traversals[1]);

        Assert.Equal(
            100,
            traversals[0].FromSystemAddress);

        Assert.Equal(
            300,
            traversals[1].ToSystemAddress);
    }


    private static HistoricalTraversalFact Traversal(
        long from,
        long to,
        double distanceLy,
        int minute,
        double? reportedBoostUsed = null)
    {
        return new HistoricalTraversalFact(
            FromSystemAddress:
                from,
            ToSystemAddress:
                to,
            JumpDistanceLy:
                distanceLy,
            Taxi:
                false,
            Multicrew:
                false,
            ReportedBoostUsed:
                reportedBoostUsed,
            ObservedAtUtc:
                T0.AddMinutes(
                    minute));
    }


    private static ShipJumpCapabilityFact Capability(
        double reportedMaxJumpRangeLy)
    {
        return new ShipJumpCapabilityFact(
            ShipId:
                8,
            ShipType:
                "mandalay",
            ReportedMaxJumpRangeLy:
                reportedMaxJumpRangeLy,
            ObservedAtUtc:
                T0,
            ChangedAtUtc:
                T0);
    }
}