using Argus.Core;
using Argus.Core.Cognition.Context;
using Argus.Core.Cognition.Guidance;
using Argus.Core.Cognition.Information;
using Argus.Core.Memory;


namespace Argus.Core.Tests.Cognition.Guidance;


public sealed class KnownRouteGuidanceRouteResolverTests
{
    private static readonly DateTimeOffset StartedAt =
        DateTimeOffset.Parse(
            "2026-08-16T18:00:00Z");


    [Fact]
    public void Resolve_KnownHistoricalBacktrack_EstablishesRouteToResolvedTarget()
    {
        KnownRouteGuidanceTarget target =
            Target(
                systemAddress:
                    100,
                bodyId:
                    null,
                systemName:
                    "Home");

        HistoricalTraversalFact[] history =
        [
            Traversal(
                from:
                    100,
                to:
                    200,
                distance:
                    10.0,
                minute:
                    1),

            Traversal(
                from:
                    200,
                to:
                    300,
                distance:
                    11.0,
                minute:
                    2)
        ];


        KnownRouteGuidanceRouteResolution result =
            new KnownRouteGuidanceRouteResolver()
                .Resolve(
                    target,
                    State(
                        systemAddress:
                            300),
                    history,
                    Capability(
                        range:
                            20.0));


        Assert.True(
            result.IsEstablished);

        Assert.Same(
            target,
            result.Target);

        Assert.NotNull(
            result.HistoricalBacktrack);

        Assert.True(
            result.HistoricalBacktrack!.IsKnownRoute);

        Assert.Equal(
            HistoricalBacktrackStopReason.None,
            result.HistoricalBacktrack.StopReason);

        Assert.Collection(
            result.HistoricalBacktrack.Legs,

            first =>
            {
                Assert.Equal(
                    300,
                    first.FromSystemAddress);

                Assert.Equal(
                    200,
                    first.ToSystemAddress);
            },

            second =>
            {
                Assert.Equal(
                    200,
                    second.FromSystemAddress);

                Assert.Equal(
                    100,
                    second.ToSystemAddress);
            });
    }


    [Fact]
    public void Resolve_MissingTarget_DoesNotInventRoute()
    {
        KnownRouteGuidanceRouteResolution result =
            new KnownRouteGuidanceRouteResolver()
                .Resolve(
                    target:
                        null,
                    State(
                        systemAddress:
                            300),
                    traversals:
                        Array.Empty<HistoricalTraversalFact>(),
                    currentCapability:
                        Capability(
                            range:
                                20.0));


        Assert.False(
            result.IsEstablished);

        Assert.Null(
            result.Target);

        Assert.Null(
            result.HistoricalBacktrack);
    }


    [Fact]
    public void Resolve_TargetAlreadyCurrentSystem_EstablishesZeroLegRouteWithoutCapability()
    {
        KnownRouteGuidanceTarget target =
            Target(
                systemAddress:
                    300,
                bodyId:
                    null,
                systemName:
                    "Already Here");


        KnownRouteGuidanceRouteResolution result =
            new KnownRouteGuidanceRouteResolver()
                .Resolve(
                    target,
                    State(
                        systemAddress:
                            300),
                    traversals:
                        Array.Empty<HistoricalTraversalFact>(),
                    currentCapability:
                        null);


        Assert.True(
            result.IsEstablished);

        Assert.Same(
            target,
            result.Target);

        Assert.NotNull(
            result.HistoricalBacktrack);

        Assert.True(
            result.HistoricalBacktrack!.IsKnownRoute);

        Assert.Empty(
            result.HistoricalBacktrack.Legs);
    }


    [Fact]
    public void Resolve_MissingCurrentCapability_PreservesBacktrackFailureTruth()
    {
        KnownRouteGuidanceTarget target =
            Target(
                systemAddress:
                    100,
                bodyId:
                    null,
                systemName:
                    "Home");


        KnownRouteGuidanceRouteResolution result =
            new KnownRouteGuidanceRouteResolver()
                .Resolve(
                    target,
                    State(
                        systemAddress:
                            200),
                    new[]
                    {
                        Traversal(
                            from:
                                100,
                            to:
                                200,
                            distance:
                                10.0,
                            minute:
                                1)
                    },
                    currentCapability:
                        null);


        Assert.False(
            result.IsEstablished);

        Assert.Same(
            target,
            result.Target);

        Assert.NotNull(
            result.HistoricalBacktrack);

        Assert.Equal(
            HistoricalBacktrackStopReason.CurrentCapabilityUnknown,
            result.HistoricalBacktrack!.StopReason);

        Assert.Empty(
            result.HistoricalBacktrack.Legs);
    }


    [Fact]
    public void Resolve_BeyondOrdinaryRating_PreservesSupportedPrefixAndStopReason()
    {
        KnownRouteGuidanceTarget target =
            Target(
                systemAddress:
                    100,
                bodyId:
                    null,
                systemName:
                    "Beyond Boost Boundary");

        HistoricalTraversalFact boostedBoundary =
            Traversal(
                from:
                    100,
                to:
                    200,
                distance:
                    156.417,
                minute:
                    1,
                boostUsed:
                    4.0);

        HistoricalTraversalFact ordinary =
            Traversal(
                from:
                    200,
                to:
                    300,
                distance:
                    20.0,
                minute:
                    2);


        KnownRouteGuidanceRouteResolution result =
            new KnownRouteGuidanceRouteResolver()
                .Resolve(
                    target,
                    State(
                        systemAddress:
                            300),
                    new[]
                    {
                        boostedBoundary,
                        ordinary
                    },
                    Capability(
                        range:
                            42.519173));


        Assert.False(
            result.IsEstablished);

        Assert.NotNull(
            result.HistoricalBacktrack);

        Assert.Equal(
            HistoricalBacktrackStopReason.BeyondReportedOrdinaryRange,
            result.HistoricalBacktrack!.StopReason);

        HistoricalBacktrackLeg safe =
            Assert.Single(
                result.HistoricalBacktrack.Legs);

        Assert.Equal(
            300,
            safe.FromSystemAddress);

        Assert.Equal(
            200,
            safe.ToSystemAddress);

        Assert.Same(
            ordinary,
            safe.HistoricalEvidence);

        Assert.Equal(
            4.0,
            boostedBoundary.ReportedBoostUsed);
    }


    [Fact]
    public void Resolve_HistoricalSequenceBreak_IsNotRepairedByGuidanceLayer()
    {
        KnownRouteGuidanceTarget target =
            Target(
                systemAddress:
                    100,
                bodyId:
                    null,
                systemName:
                    "Old Target");

        HistoricalTraversalFact[] history =
        [
            Traversal(
                from:
                    100,
                to:
                    200,
                distance:
                    10.0,
                minute:
                    1),

            Traversal(
                from:
                    800,
                to:
                    900,
                distance:
                    9.0,
                minute:
                    2),

            Traversal(
                from:
                    200,
                to:
                    300,
                distance:
                    11.0,
                minute:
                    3)
        ];


        KnownRouteGuidanceRouteResolution result =
            new KnownRouteGuidanceRouteResolver()
                .Resolve(
                    target,
                    State(
                        systemAddress:
                            300),
                    history,
                    Capability(
                        range:
                            20.0));


        Assert.False(
            result.IsEstablished);

        Assert.NotNull(
            result.HistoricalBacktrack);

        Assert.Equal(
            HistoricalBacktrackStopReason.HistoricalSequenceBreak,
            result.HistoricalBacktrack!.StopReason);

        HistoricalBacktrackLeg supported =
            Assert.Single(
                result.HistoricalBacktrack.Legs);

        Assert.Equal(
            300,
            supported.FromSystemAddress);

        Assert.Equal(
            200,
            supported.ToSystemAddress);
    }


    [Fact]
    public void Resolve_BodyScopedReturnTarget_UsesStableSystemIdentityForRoute()
    {
        KnownRouteGuidanceTarget target =
            Target(
                systemAddress:
                    100,
                bodyId:
                    7,
                systemName:
                    "Home A 7");


        KnownRouteGuidanceRouteResolution result =
            new KnownRouteGuidanceRouteResolver()
                .Resolve(
                    target,
                    State(
                        systemAddress:
                            200),
                    new[]
                    {
                        Traversal(
                            from:
                                100,
                            to:
                                200,
                            distance:
                                12.0,
                            minute:
                                1)
                    },
                    Capability(
                        range:
                            20.0));


        Assert.True(
            result.IsEstablished);

        Assert.Equal(
            7,
            result.Target!.BodyId);

        HistoricalBacktrackLeg leg =
            Assert.Single(
                result.HistoricalBacktrack!.Legs);

        Assert.Equal(
            100,
            leg.ToSystemAddress);
    }


    [Fact]
    public void Resolve_DoesNotMutateTargetOrHistoricalEvidence()
    {
        KnownRouteGuidanceTarget target =
            Target(
                systemAddress:
                    100,
                bodyId:
                    null,
                systemName:
                    "Home");

        HistoricalTraversalFact evidence =
            Traversal(
                from:
                    100,
                to:
                    200,
                distance:
                    12.0,
                minute:
                    1);

        HistoricalTraversalFact[] history =
        [
            evidence
        ];


        _ =
            new KnownRouteGuidanceRouteResolver()
                .Resolve(
                    target,
                    State(
                        systemAddress:
                            200),
                    history,
                    Capability(
                        range:
                            20.0));


        Assert.Equal(
            100,
            target.SystemAddress);

        Assert.Equal(
            "Home",
            target.SystemName);

        Assert.Single(
            history);

        Assert.Same(
            evidence,
            history[0]);

        Assert.Equal(
            100,
            evidence.FromSystemAddress);

        Assert.Equal(
            200,
            evidence.ToSystemAddress);
    }


    private static KnownRouteGuidanceTarget Target(
        long systemAddress,
        int? bodyId,
        string systemName)
    {
        var evidence =
            new ReturnLocationOpenLoop(
                SystemAddress:
                    systemAddress,
                BodyId:
                    bodyId,
                SystemName:
                    systemName,
                CreatedAtUtc:
                    StartedAt,
                ArmedAtUtc:
                    StartedAt.AddMinutes(1),
                ResolvedAtUtc:
                    null);


        return new KnownRouteGuidanceTarget(
            SystemAddress:
                evidence.SystemAddress,
            BodyId:
                evidence.BodyId,
            SystemName:
                evidence.SystemName,
            ReturnLocationEvidence:
                evidence);
    }


    private static CommanderState State(
        long systemAddress)
    {
        return new CommanderState
        {
            CurrentSystemAddress =
                systemAddress,

            CurrentSystem =
                $"System {systemAddress}"
        };
    }


    private static ShipJumpCapabilityFact Capability(
        double range)
    {
        return new ShipJumpCapabilityFact(
            ShipId:
                8,
            ShipType:
                "testship",
            ReportedMaxJumpRangeLy:
                range,
            ObservedAtUtc:
                StartedAt,
            ChangedAtUtc:
                StartedAt);
    }


    private static HistoricalTraversalFact Traversal(
        long from,
        long to,
        double distance,
        int minute,
        double? boostUsed =
            null)
    {
        return new HistoricalTraversalFact(
            FromSystemAddress:
                from,
            ToSystemAddress:
                to,
            JumpDistanceLy:
                distance,
            Taxi:
                false,
            Multicrew:
                false,
            ReportedBoostUsed:
                boostUsed,
            ObservedAtUtc:
                StartedAt.AddMinutes(
                    minute));
    }
}