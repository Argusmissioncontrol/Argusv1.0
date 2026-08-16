using Argus.Core;
using Argus.Core.Cognition.Context;
using Argus.Core.Cognition.Guidance;
using Argus.Core.Cognition.Information;
using Argus.Core.Memory;


namespace Argus.Core.Tests.Cognition.Guidance;


public sealed class KnownRouteGuidanceProcedureTests
{
    private static readonly DateTimeOffset ObservedAt =
        DateTimeOffset.Parse(
            "2026-08-16T20:00:00Z");


    [Fact]
    public void TryStart_EstablishedRoute_CreatesActiveGuidanceProcedure()
    {
        KnownRouteGuidanceRouteResolution route =
            EstablishedRoute();


        var procedure =
            new KnownRouteGuidanceProcedure();


        bool started =
            procedure.TryStart(
                route);


        Assert.True(
            started);

        Assert.True(
            procedure.IsActive);

        Assert.Same(
            route.Target,
            procedure.Target);

        Assert.Equal(
            0,
            procedure.NextLegIndex);

        Assert.Equal(
            200,
            procedure.NextWaypointSystemAddress);

        Assert.Equal(
            100,
            procedure.FinalTargetSystemAddress);
    }


    [Fact]
    public void TryStart_CopiesEstablishedLegSequence()
    {
        KnownRouteGuidanceRouteResolution route =
            EstablishedRoute();


        var procedure =
            new KnownRouteGuidanceProcedure();


        Assert.True(
            procedure.TryStart(
                route));


        Assert.Collection(
            procedure.Legs,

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
    public void TryStart_UnestablishedRoute_DoesNotCreateProcedure()
    {
        KnownRouteGuidanceTarget target =
            Target(
                100,
                "Home");

        var unavailable =
            new KnownRouteGuidanceRouteResolution(
                IsEstablished:
                    false,
                Target:
                    target,
                HistoricalBacktrack:
                    new HistoricalBacktrackResolution(
                        IsKnownRoute:
                            false,
                        StopReason:
                            HistoricalBacktrackStopReason
                                .BeyondReportedOrdinaryRange,
                        Legs:
                            Array.Empty<HistoricalBacktrackLeg>()));


        var procedure =
            new KnownRouteGuidanceProcedure();


        bool started =
            procedure.TryStart(
                unavailable);


        Assert.False(
            started);

        Assert.False(
            procedure.IsActive);

        Assert.Null(
            procedure.Target);

        Assert.Null(
            procedure.NextWaypointSystemAddress);

        Assert.Null(
            procedure.FinalTargetSystemAddress);

        Assert.Empty(
            procedure.Legs);
    }


    [Fact]
    public void TryStart_MissingBacktrack_DoesNotCreateProcedure()
    {
        var unavailable =
            new KnownRouteGuidanceRouteResolution(
                IsEstablished:
                    false,
                Target:
                    Target(
                        100,
                        "Home"),
                HistoricalBacktrack:
                    null);


        var procedure =
            new KnownRouteGuidanceProcedure();


        Assert.False(
            procedure.TryStart(
                unavailable));

        Assert.False(
            procedure.IsActive);
    }


    [Fact]
    public void TryStart_TargetAlreadyCurrentSystem_RemainsCompleteWithoutActiveProcedure()
    {
        KnownRouteGuidanceTarget target =
            Target(
                300,
                "Already Here");

        var route =
            new KnownRouteGuidanceRouteResolution(
                IsEstablished:
                    true,
                Target:
                    target,
                HistoricalBacktrack:
                    new HistoricalBacktrackResolution(
                        IsKnownRoute:
                            true,
                        StopReason:
                            HistoricalBacktrackStopReason.None,
                        Legs:
                            Array.Empty<HistoricalBacktrackLeg>()));


        var procedure =
            new KnownRouteGuidanceProcedure();


        bool started =
            procedure.TryStart(
                route);


        Assert.False(
            started);

        Assert.False(
            procedure.IsActive);

        Assert.Same(
            target,
            procedure.Target);

        Assert.Equal(
            300,
            procedure.FinalTargetSystemAddress);

        Assert.Null(
            procedure.NextWaypointSystemAddress);

        Assert.Empty(
            procedure.Legs);
    }


    [Fact]
    public void TryStart_DoesNotMutateRouteOrHistoricalEvidence()
    {
        KnownRouteGuidanceRouteResolution route =
            EstablishedRoute();

        HistoricalBacktrackLeg first =
            route.HistoricalBacktrack!.Legs[0];

        HistoricalTraversalFact evidence =
            first.HistoricalEvidence;


        var procedure =
            new KnownRouteGuidanceProcedure();


        Assert.True(
            procedure.TryStart(
                route));


        Assert.Equal(
            300,
            first.FromSystemAddress);

        Assert.Equal(
            200,
            first.ToSystemAddress);

        Assert.Equal(
            200,
            evidence.FromSystemAddress);

        Assert.Equal(
            300,
            evidence.ToSystemAddress);

        Assert.Same(
            evidence,
            procedure.Legs[0].HistoricalEvidence);
    }


    [Fact]
    public void NewProcedure_StartsInactive()
    {
        var procedure =
            new KnownRouteGuidanceProcedure();


        Assert.False(
            procedure.IsActive);

        Assert.Null(
            procedure.Target);

        Assert.Null(
            procedure.NextWaypointSystemAddress);

        Assert.Null(
            procedure.FinalTargetSystemAddress);

        Assert.Equal(
            0,
            procedure.NextLegIndex);

        Assert.Empty(
            procedure.Legs);
    }


    private static KnownRouteGuidanceRouteResolution
        EstablishedRoute()
    {
        KnownRouteGuidanceTarget target =
            Target(
                100,
                "Home");

        HistoricalTraversalFact oldFirst =
            Evidence(
                from:
                    100,
                to:
                    200,
                distance:
                    11.0,
                minute:
                    1);

        HistoricalTraversalFact oldSecond =
            Evidence(
                from:
                    200,
                to:
                    300,
                distance:
                    12.0,
                minute:
                    2);

        HistoricalBacktrackLeg[] legs =
        [
            new HistoricalBacktrackLeg(
                FromSystemAddress:
                    300,
                ToSystemAddress:
                    200,
                JumpDistanceLy:
                    12.0,
                HistoricalEvidence:
                    oldSecond),

            new HistoricalBacktrackLeg(
                FromSystemAddress:
                    200,
                ToSystemAddress:
                    100,
                JumpDistanceLy:
                    11.0,
                HistoricalEvidence:
                    oldFirst)
        ];


        return new KnownRouteGuidanceRouteResolution(
            IsEstablished:
                true,
            Target:
                target,
            HistoricalBacktrack:
                new HistoricalBacktrackResolution(
                    IsKnownRoute:
                        true,
                    StopReason:
                        HistoricalBacktrackStopReason.None,
                    Legs:
                        legs));
    }


    private static KnownRouteGuidanceTarget Target(
        long systemAddress,
        string systemName)
    {
        var evidence =
            new ReturnLocationOpenLoop(
                SystemAddress:
                    systemAddress,
                BodyId:
                    null,
                SystemName:
                    systemName,
                CreatedAtUtc:
                    ObservedAt,
                ArmedAtUtc:
                    ObservedAt.AddMinutes(1),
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


    private static HistoricalTraversalFact Evidence(
        long from,
        long to,
        double distance,
        int minute)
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
                null,
            ObservedAtUtc:
                ObservedAt.AddMinutes(
                    minute));
    }
}