using Argus.Core;
using Argus.Core.Cognition.Context;
using Argus.Core.Cognition.Guidance;
using Argus.Core.Cognition.Information;
using Argus.Core.Cognition.Concepts;
using Argus.Core.Memory;


namespace Argus.Core.Tests.Cognition.Guidance;


public sealed class KnownRouteGuidanceWaypointResolverTests
{
    private static readonly DateTimeOffset StartedAt =
        DateTimeOffset.Parse(
            "2026-08-16T22:00:00Z");


    [Fact]
    public void Resolve_ActiveProcedure_ReturnsAuthoritativeNextWaypointName()
    {
        KnownRouteGuidanceProcedure procedure =
            StartedProcedure();

        SystemPositionKnowledge positions =
            Positions(
                (200, "Waypoint Alpha"),
                (100, "Home"));


        KnownRouteGuidanceWaypoint? result =
            new KnownRouteGuidanceWaypointResolver()
                .Resolve(
                    procedure,
                    positions);


        Assert.NotNull(
            result);

        Assert.Equal(
            200,
            result!.SystemAddress);

        Assert.Equal(
            "Waypoint Alpha",
            result.SystemName);

        Assert.Equal(
            0,
            result.LegIndex);

        Assert.Equal(
            2,
            result.LegCount);

        Assert.False(
            result.IsFinalTarget);
    }


    [Fact]
    public void Resolve_AfterArrival_ReturnsNextEstablishedWaypoint()
    {
        KnownRouteGuidanceProcedure procedure =
            StartedProcedure();

        SystemPositionKnowledge positions =
            Positions(
                (200, "Waypoint Alpha"),
                (100, "Home"));


        _ =
            procedure.Advance(
                Arrival(
                    systemAddress:
                        200,
                    minute:
                        1));


        KnownRouteGuidanceWaypoint? result =
            new KnownRouteGuidanceWaypointResolver()
                .Resolve(
                    procedure,
                    positions);


        Assert.NotNull(
            result);

        Assert.Equal(
            100,
            result!.SystemAddress);

        Assert.Equal(
            "Home",
            result.SystemName);

        Assert.Equal(
            1,
            result.LegIndex);

        Assert.Equal(
            2,
            result.LegCount);

        Assert.True(
            result.IsFinalTarget);
    }


    [Fact]
    public void Resolve_CompletedProcedure_ReturnsNoWaypoint()
    {
        KnownRouteGuidanceProcedure procedure =
            StartedProcedure();

        SystemPositionKnowledge positions =
            Positions(
                (200, "Waypoint Alpha"),
                (100, "Home"));


        _ =
            procedure.Advance(
                Arrival(
                    systemAddress:
                        100,
                    minute:
                        1));


        KnownRouteGuidanceWaypoint? result =
            new KnownRouteGuidanceWaypointResolver()
                .Resolve(
                    procedure,
                    positions);


        Assert.Null(
            result);
    }


    [Fact]
    public void Resolve_InactiveProcedure_ReturnsNoWaypoint()
    {
        var procedure =
            new KnownRouteGuidanceProcedure();

        SystemPositionKnowledge positions =
            Positions(
                (200, "Waypoint Alpha"));


        KnownRouteGuidanceWaypoint? result =
            new KnownRouteGuidanceWaypointResolver()
                .Resolve(
                    procedure,
                    positions);


        Assert.Null(
            result);
    }


    [Fact]
    public void Resolve_UnknownWaypointName_FailsClosed()
    {
        KnownRouteGuidanceProcedure procedure =
            StartedProcedure();

        var positions =
            new SystemPositionKnowledge();


        KnownRouteGuidanceWaypoint? result =
            new KnownRouteGuidanceWaypointResolver()
                .Resolve(
                    procedure,
                    positions);


        Assert.Null(
            result);

        Assert.True(
            procedure.IsActive);

        Assert.Equal(
            200,
            procedure.NextWaypointSystemAddress);
    }


    [Fact]
    public void Resolve_DoesNotMutateProcedureOrWorldKnowledge()
    {
        KnownRouteGuidanceProcedure procedure =
            StartedProcedure();

        SystemPositionKnowledge positions =
            Positions(
                (200, "Waypoint Alpha"),
                (100, "Home"));

        int originalPositionCount =
            positions.Systems.Count;


        KnownRouteGuidanceWaypoint? result =
            new KnownRouteGuidanceWaypointResolver()
                .Resolve(
                    procedure,
                    positions);


        Assert.NotNull(
            result);

        Assert.True(
            procedure.IsActive);

        Assert.Equal(
            0,
            procedure.NextLegIndex);

        Assert.Equal(
            200,
            procedure.NextWaypointSystemAddress);

        Assert.Equal(
            originalPositionCount,
            positions.Systems.Count);
    }


    private static KnownRouteGuidanceProcedure
        StartedProcedure()
    {
        KnownRouteGuidanceTarget target =
            Target();

        HistoricalTraversalFact firstEvidence =
            Evidence(
                from:
                    100,
                to:
                    200,
                distance:
                    11.0,
                minute:
                    -2);

        HistoricalTraversalFact secondEvidence =
            Evidence(
                from:
                    200,
                to:
                    300,
                distance:
                    12.0,
                minute:
                    -1);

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
                    secondEvidence),

            new HistoricalBacktrackLeg(
                FromSystemAddress:
                    200,
                ToSystemAddress:
                    100,
                JumpDistanceLy:
                    11.0,
                HistoricalEvidence:
                    firstEvidence)
        ];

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
                            legs));

        var procedure =
            new KnownRouteGuidanceProcedure();


        Assert.True(
            procedure.TryStart(
                route));


        return procedure;
    }


    private static KnownRouteGuidanceTarget Target()
    {
        var evidence =
            new ReturnLocationOpenLoop(
                SystemAddress:
                    100,
                BodyId:
                    null,
                SystemName:
                    "Home",
                CreatedAtUtc:
                    StartedAt.AddHours(-1),
                ArmedAtUtc:
                    StartedAt.AddMinutes(-30),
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


    private static SystemPositionKnowledge Positions(
        params (long Address, string Name)[] systems)
    {
        var positions =
            new SystemPositionKnowledge();


        foreach (
            (long address, string name)
            in systems
        )
        {
            positions.Observe(
                new[]
                {
                    $$"""
                    {
                        "timestamp":"2026-08-16T22:00:00Z",
                        "event":"FSDJump",
                        "StarSystem":"{{name}}",
                        "SystemAddress":{{address}},
                        "StarPos":[1.0,2.0,3.0]
                    }
                    """
                });
        }


        return positions;
    }


    private static KnownRouteGuidanceArrival Arrival(
        long systemAddress,
        int minute)
    {
        DateTimeOffset timestamp =
            StartedAt.AddMinutes(
                minute);

        var evidence =
            new Observation(
                EventName:
                    "FSDJump",
                Timestamp:
                    timestamp,
                RawData:
                    $$"""
                    {
                        "timestamp":"{{timestamp:O}}",
                        "event":"FSDJump",
                        "StarSystem":"System {{systemAddress}}",
                        "SystemAddress":{{systemAddress}}
                    }
                    """);


        return new KnownRouteGuidanceArrival(
            SystemAddress:
                systemAddress,
            SystemName:
                $"System {systemAddress}",
            ObservedAtUtc:
                timestamp,
            Evidence:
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
                StartedAt.AddMinutes(
                    minute));
    }
}