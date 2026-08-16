using Argus.Core;
using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;
using Argus.Core.Cognition.Guidance;
using Argus.Core.Cognition.Information;
using Argus.Core.Memory;


namespace Argus.Core.Tests.Cognition.Guidance;


public sealed class KnownRouteGuidanceProgressionTests
{
    private static readonly DateTimeOffset StartedAt =
        DateTimeOffset.Parse(
            "2026-08-16T21:00:00Z");


    [Fact]
    public void ArrivalResolver_ValidFsdJump_ProducesAuthoritativeSystemArrival()
    {
        Observation observation =
            FsdJump(
                systemAddress:
                    200,
                systemName:
                    "Waypoint");


        KnownRouteGuidanceArrival? arrival =
            new KnownRouteGuidanceArrivalResolver()
                .Resolve(
                    observation);


        Assert.NotNull(
            arrival);

        Assert.Equal(
            200,
            arrival!.SystemAddress);

        Assert.Equal(
            "Waypoint",
            arrival.SystemName);

        Assert.Equal(
            StartedAt,
            arrival.ObservedAtUtc);

        Assert.Same(
            observation,
            arrival.Evidence);
    }


    [Fact]
    public void ArrivalResolver_NonFsdJump_IsIgnored()
    {
        var observation =
            new Observation(
                EventName:
                    "Location",
                Timestamp:
                    StartedAt,
                RawData:
                    """
                    {
                        "timestamp":"2026-08-16T21:00:00Z",
                        "event":"Location",
                        "StarSystem":"Waypoint",
                        "SystemAddress":200
                    }
                    """);


        KnownRouteGuidanceArrival? arrival =
            new KnownRouteGuidanceArrivalResolver()
                .Resolve(
                    observation);


        Assert.Null(
            arrival);
    }


    [Fact]
    public void ArrivalResolver_FsdJumpWithoutSystemAddress_RemainsUnknown()
    {
        var observation =
            new Observation(
                EventName:
                    "FSDJump",
                Timestamp:
                    StartedAt,
                RawData:
                    """
                    {
                        "timestamp":"2026-08-16T21:00:00Z",
                        "event":"FSDJump",
                        "StarSystem":"Unknown Address"
                    }
                    """);


        KnownRouteGuidanceArrival? arrival =
            new KnownRouteGuidanceArrivalResolver()
                .Resolve(
                    observation);


        Assert.Null(
            arrival);
    }


    [Fact]
    public void ArrivalResolver_MalformedRawData_RemainsUnknown()
    {
        var observation =
            new Observation(
                EventName:
                    "FSDJump",
                Timestamp:
                    StartedAt,
                RawData:
                    "{ this is not valid json");


        KnownRouteGuidanceArrival? arrival =
            new KnownRouteGuidanceArrivalResolver()
                .Resolve(
                    observation);


        Assert.Null(
            arrival);
    }


    [Fact]
    public void Advance_ExpectedWaypoint_AdvancesToNextLeg()
    {
        KnownRouteGuidanceProcedure procedure =
            StartedProcedure();


        KnownRouteGuidanceAdvanceResult result =
            procedure.Advance(
                Arrival(
                    systemAddress:
                        200,
                    minute:
                        1));


        Assert.Equal(
            KnownRouteGuidanceAdvanceKind.Advanced,
            result.Kind);

        Assert.True(
            procedure.IsActive);

        Assert.Equal(
            1,
            procedure.NextLegIndex);

        Assert.Equal(
            100,
            procedure.NextWaypointSystemAddress);

        Assert.Equal(
            200,
            result.ObservedSystemAddress);

        Assert.Equal(
            200,
            result.ExpectedSystemAddress);
    }


    [Fact]
    public void Advance_FinalExpectedWaypoint_CompletesProcedure()
    {
        KnownRouteGuidanceProcedure procedure =
            StartedProcedure();

        _ =
            procedure.Advance(
                Arrival(
                    systemAddress:
                        200,
                    minute:
                        1));


        KnownRouteGuidanceAdvanceResult result =
            procedure.Advance(
                Arrival(
                    systemAddress:
                        100,
                    minute:
                        2));


        Assert.Equal(
            KnownRouteGuidanceAdvanceKind.Completed,
            result.Kind);

        Assert.False(
            procedure.IsActive);

        Assert.Equal(
            2,
            procedure.NextLegIndex);

        Assert.Null(
            procedure.NextWaypointSystemAddress);

        Assert.Equal(
            100,
            procedure.FinalTargetSystemAddress);
    }


    [Fact]
    public void Advance_UnexpectedSystem_FailsClosedWithoutAdvancingRoute()
    {
        KnownRouteGuidanceProcedure procedure =
            StartedProcedure();


        KnownRouteGuidanceAdvanceResult result =
            procedure.Advance(
                Arrival(
                    systemAddress:
                        999,
                    minute:
                        1));


        Assert.Equal(
            KnownRouteGuidanceAdvanceKind.Deviated,
            result.Kind);

        Assert.False(
            procedure.IsActive);

        Assert.Equal(
            0,
            procedure.NextLegIndex);

        Assert.Equal(
            200,
            result.ExpectedSystemAddress);

        Assert.Equal(
            999,
            result.ObservedSystemAddress);

        Assert.Equal(
            100,
            procedure.FinalTargetSystemAddress);
    }


    [Fact]
    public void Advance_DirectArrivalAtFinalTarget_CompletesWithoutInventingIntermediateArrival()
    {
        KnownRouteGuidanceProcedure procedure =
            StartedProcedure();


        KnownRouteGuidanceAdvanceResult result =
            procedure.Advance(
                Arrival(
                    systemAddress:
                        100,
                    minute:
                        1));


        Assert.Equal(
            KnownRouteGuidanceAdvanceKind.Completed,
            result.Kind);

        Assert.False(
            procedure.IsActive);

        Assert.Equal(
            2,
            procedure.NextLegIndex);

        Assert.Null(
            procedure.NextWaypointSystemAddress);

        Assert.Equal(
            100,
            result.ObservedSystemAddress);
    }


    [Fact]
    public void Advance_DuplicateAcceptedArrival_IsIgnoredRatherThanTreatedAsDeviation()
    {
        KnownRouteGuidanceProcedure procedure =
            StartedProcedure();

        KnownRouteGuidanceArrival firstArrival =
            Arrival(
                systemAddress:
                    200,
                minute:
                    1);


        KnownRouteGuidanceAdvanceResult first =
            procedure.Advance(
                firstArrival);

        KnownRouteGuidanceAdvanceResult repeated =
            procedure.Advance(
                firstArrival);


        Assert.Equal(
            KnownRouteGuidanceAdvanceKind.Advanced,
            first.Kind);

        Assert.Equal(
            KnownRouteGuidanceAdvanceKind.Duplicate,
            repeated.Kind);

        Assert.True(
            procedure.IsActive);

        Assert.Equal(
            1,
            procedure.NextLegIndex);

        Assert.Equal(
            100,
            procedure.NextWaypointSystemAddress);
    }


    [Fact]
    public void Advance_InactiveProcedure_IgnoresArrival()
    {
        var procedure =
            new KnownRouteGuidanceProcedure();


        KnownRouteGuidanceAdvanceResult result =
            procedure.Advance(
                Arrival(
                    systemAddress:
                        200,
                    minute:
                        1));


        Assert.Equal(
            KnownRouteGuidanceAdvanceKind.IgnoredInactive,
            result.Kind);

        Assert.False(
            procedure.IsActive);

        Assert.Equal(
            0,
            procedure.NextLegIndex);
    }


    private static KnownRouteGuidanceProcedure
        StartedProcedure()
    {
        KnownRouteGuidanceTarget target =
            Target();

        HistoricalTraversalFact originalFirst =
            Evidence(
                from:
                    100,
                to:
                    200,
                distance:
                    11.0,
                minute:
                    -2);

        HistoricalTraversalFact originalSecond =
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
                    originalSecond),

            new HistoricalBacktrackLeg(
                FromSystemAddress:
                    200,
                ToSystemAddress:
                    100,
                JumpDistanceLy:
                    11.0,
                HistoricalEvidence:
                    originalFirst)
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


    private static KnownRouteGuidanceArrival Arrival(
        long systemAddress,
        int minute)
    {
        return new KnownRouteGuidanceArrival(
            SystemAddress:
                systemAddress,
            SystemName:
                $"System {systemAddress}",
            ObservedAtUtc:
                StartedAt.AddMinutes(
                    minute),
            Evidence:
                FsdJump(
                    systemAddress,
                    $"System {systemAddress}",
                    minute));
    }


    private static Observation FsdJump(
        long systemAddress,
        string systemName,
        int minute =
            0)
    {
        DateTimeOffset timestamp =
            StartedAt.AddMinutes(
                minute);


        return new Observation(
            EventName:
                "FSDJump",
            Timestamp:
                timestamp,
            RawData:
                $$"""
                {
                    "timestamp":"{{timestamp:O}}",
                    "event":"FSDJump",
                    "StarSystem":"{{systemName}}",
                    "SystemAddress":{{systemAddress}}
                }
                """);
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