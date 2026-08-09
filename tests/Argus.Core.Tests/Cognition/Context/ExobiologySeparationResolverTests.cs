using Argus.Core;
using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;
using Argus.Core.Cognition.Perception;
using Xunit;

namespace Argus.Core.Tests.Cognition.Context;

public sealed class ExobiologySeparationResolverTests
{
    private static readonly DateTimeOffset Start =
        DateTimeOffset.Parse(
            "2026-08-09T12:00:00Z");


    [Fact]
    public void SurfaceDistance_QuarterCircumference_IsDeterministic()
    {
        double distance =
            PlanetarySurfaceDistance.Calculate(
                latitudeA: 0.0,
                longitudeA: 0.0,
                latitudeB: 0.0,
                longitudeB: 90.0,
                bodyRadius: 1000.0);


        Assert.Equal(
            Math.PI *
            500.0,
            distance,
            precision: 8);
    }


    [Fact]
    public void FreshFirstSample_CreatesLiveAnchor()
    {
        var resolver =
            new ExobiologySeparationResolver();


        ExobiologySeparationContext result =
            resolver.Resolve(
                new[]
                {
                    Scan(
                        "Log",
                        Start)
                },
                State(
                    ExobiologyGenus.Bacterium,
                    completed: 1),
                previousStatus: null,
                currentStatus:
                    Status(
                        Start,
                        longitude: 0.0));


        Assert.True(
            result.IsAvailable);

        Assert.True(
            result.TrackingStarted);

        Assert.Equal(
            500,
            result.RequiredDistanceMeters);

        Assert.Equal(
            0.0,
            result.SeparationDistanceMeters);

        Assert.False(
            result.RequiredSeparationReached);
    }


    [Fact]
    public void MovementBelowRequirement_IsNotReady()
    {
        var resolver =
            StartedBacteriumResolver();


        ExobiologySeparationContext result =
            resolver.Resolve(
                Array.Empty<Observation>(),
                State(
                    ExobiologyGenus.Bacterium,
                    completed: 1),
                previousStatus: null,
                currentStatus:
                    Status(
                        Start.AddSeconds(10),
                        longitude: 20.0));


        Assert.True(
            result.IsAvailable);

        Assert.True(
            result.SeparationDistanceMeters <
            500.0);

        Assert.False(
            result.RequiredSeparationReached);

        Assert.False(
            result.BecameReady);
    }


    [Fact]
    public void CrossingRequirement_BecomesReadyExactlyOnce()
    {
        var resolver =
            StartedBacteriumResolver();


        ExobiologySeparationContext first =
            resolver.Resolve(
                Array.Empty<Observation>(),
                State(
                    ExobiologyGenus.Bacterium,
                    completed: 1),
                previousStatus: null,
                currentStatus:
                    Status(
                        Start.AddSeconds(10),
                        longitude: 30.0));


        ExobiologySeparationContext second =
            resolver.Resolve(
                Array.Empty<Observation>(),
                State(
                    ExobiologyGenus.Bacterium,
                    completed: 1),
                previousStatus: null,
                currentStatus:
                    Status(
                        Start.AddSeconds(12),
                        longitude: 31.0));


        Assert.True(
            first.RequiredSeparationReached);

        Assert.True(
            first.BecameReady);

        Assert.True(
            second.RequiredSeparationReached);

        Assert.False(
            second.BecameReady);
    }


    [Fact]
    public void SecondAcceptedSample_ReplacesPreviousAnchor()
    {
        var resolver =
            StartedBacteriumResolver();


        ExobiologySeparationContext secondSample =
            resolver.Resolve(
                new[]
                {
                    Scan(
                        "Sample",
                        Start.AddSeconds(20))
                },
                State(
                    ExobiologyGenus.Bacterium,
                    completed: 2),
                previousStatus:
                    Status(
                        Start.AddSeconds(18),
                        longitude: 29.0),
                currentStatus:
                    Status(
                        Start.AddSeconds(20),
                        longitude: 30.0));


        ExobiologySeparationContext afterMoving =
            resolver.Resolve(
                Array.Empty<Observation>(),
                State(
                    ExobiologyGenus.Bacterium,
                    completed: 2),
                previousStatus: null,
                currentStatus:
                    Status(
                        Start.AddSeconds(30),
                        longitude: 40.0));


        Assert.True(
            secondSample.TrackingStarted);

        Assert.Equal(
            2,
            secondSample.CompletedSamples);

        Assert.True(
            afterMoving.IsAvailable);

        Assert.True(
            afterMoving.SeparationDistanceMeters <
            500.0);

        Assert.False(
            afterMoving.RequiredSeparationReached);
    }


    [Fact]
    public void Analyse_ClearsSeparationContext()
    {
        var resolver =
            StartedBacteriumResolver();


        ExobiologySeparationContext result =
            resolver.Resolve(
                new[]
                {
                    Scan(
                        "Analyse",
                        Start.AddSeconds(20))
                },
                State(
                    ExobiologyGenus.Bacterium,
                    completed: 3),
                previousStatus: null,
                currentStatus:
                    Status(
                        Start.AddSeconds(20),
                        longitude: 30.0));


        Assert.False(
            result.IsAvailable);

        Assert.Null(
            result.SeparationDistanceMeters);
    }


    [Fact]
    public void MissingStatus_MakesDistanceUnknownWithoutDestroyingAnchor()
    {
        var resolver =
            StartedBacteriumResolver();


        ExobiologySeparationContext missing =
            resolver.Resolve(
                Array.Empty<Observation>(),
                State(
                    ExobiologyGenus.Bacterium,
                    completed: 1),
                previousStatus: null,
                currentStatus: null);


        ExobiologySeparationContext resumed =
            resolver.Resolve(
                Array.Empty<Observation>(),
                State(
                    ExobiologyGenus.Bacterium,
                    completed: 1),
                previousStatus: null,
                currentStatus:
                    Status(
                        Start.AddSeconds(20),
                        longitude: 30.0));


        Assert.False(
            missing.IsAvailable);

        Assert.True(
            resumed.IsAvailable);

        Assert.True(
            resumed.RequiredSeparationReached);
    }


    [Fact]
    public void DifferentBody_CannotBeComparedWithSampleAnchor()
    {
        var resolver =
            StartedBacteriumResolver();


        ExobiologySeparationContext result =
            resolver.Resolve(
                Array.Empty<Observation>(),
                State(
                    ExobiologyGenus.Bacterium,
                    completed: 1),
                previousStatus: null,
                currentStatus:
                    Status(
                        Start.AddSeconds(20),
                        longitude: 30.0,
                        bodyName: "Other Body"));


        Assert.False(
            result.IsAvailable);

        Assert.Null(
            result.SeparationDistanceMeters);
    }


    [Fact]
    public void RememberedProgressWithoutFreshScan_DoesNotInventCoordinateAnchor()
    {
        var resolver =
            new ExobiologySeparationResolver();


        ExobiologySeparationContext result =
            resolver.Resolve(
                Array.Empty<Observation>(),
                State(
                    ExobiologyGenus.Bacterium,
                    completed: 1),
                previousStatus: null,
                currentStatus:
                    Status(
                        Start,
                        longitude: 30.0));


        Assert.False(
            result.IsAvailable);

        Assert.Null(
            result.SeparationDistanceMeters);
    }


    [Fact]
    public void RadicoidaIdentity_DoesNotInventUnverifiedDistance()
    {
        var resolver =
            new ExobiologySeparationResolver();


        ExobiologySeparationContext result =
            resolver.Resolve(
                new[]
                {
                    Scan(
                        "Log",
                        Start)
                },
                State(
                    ExobiologyGenus.Radicoida,
                    completed: 1),
                previousStatus: null,
                currentStatus:
                    Status(
                        Start,
                        longitude: 0.0));


        Assert.False(
            result.IsAvailable);

        Assert.Null(
            result.RequiredDistanceMeters);
    }


    private static ExobiologySeparationResolver StartedBacteriumResolver()
    {
        var resolver =
            new ExobiologySeparationResolver();


        resolver.Resolve(
            new[]
            {
                Scan(
                    "Log",
                    Start)
            },
            State(
                ExobiologyGenus.Bacterium,
                completed: 1),
            previousStatus: null,
            currentStatus:
                Status(
                    Start,
                    longitude: 0.0));


        return resolver;
    }


    private static CommanderState State(
        ExobiologyGenus genus,
        int completed)
    {
        var state =
            new CommanderState();


        state.SetGenusType(
            genus);

        state.SetSampleProgress(
            new ExobiologySampleProgress(
                Completed:
                    completed,
                Required:
                    3));


        return state;
    }


    private static Observation Scan(
        string scanType,
        DateTimeOffset timestamp)
    {
        return new Observation(
            EventName:
                "ScanOrganic",
            Timestamp:
                timestamp,
            RawData:
                $$"""
                {
                    "timestamp":"{{timestamp:O}}",
                    "event":"ScanOrganic",
                    "ScanType":"{{scanType}}"
                }
                """);
    }


    private static EliteStatus Status(
        DateTimeOffset timestamp,
        double longitude,
        string bodyName = "Test Body")
    {
        return new EliteStatus(
            Timestamp:
                timestamp,
            SelectedWeapon:
                "$humanoid_sampletool_name;",
            SelectedWeaponLocalised:
                "Genetic Sampler",
            Flags:
                1L << 21,
            Latitude:
                0.0,
            Longitude:
                longitude,
            PlanetRadius:
                1000.0,
            BodyName:
                bodyName);
    }
}