using Argus.Core;

namespace Argus.Core.Tests.Cognition.Information;

/// <summary>
/// BSR-04 factual closest-candidate contract.
///
/// "Closest" here means straight-line Euclidean distance between star-system
/// positions expressed by Frontier StarPos coordinates.
///
/// It does not mean:
///
/// - fewest jumps;
/// - shortest route;
/// - ship-range reachability;
/// - fuel cost;
/// - body-surface distance;
/// - best biological opportunity;
/// - navigation authority.
/// </summary>
public sealed class BiologicalSweepClosestCandidateResolverTests
{
    [Fact]
    public void Resolve_ChoosesNearestRetainedCandidateSystemOnly()
    {
        var positions =
            new SystemPositionKnowledge();

        positions.Observe(
            new[]
            {
                Position(
                    1,
                    "Current",
                    0,
                    0,
                    0),

                Position(
                    2,
                    "Near",
                    3,
                    4,
                    0),

                Position(
                    3,
                    "Far",
                    30,
                    40,
                    0),

                Position(
                    4,
                    "Not In Sweep",
                    1,
                    0,
                    0)
            });


        var resolver =
            new BiologicalSweepClosestCandidateResolver();


        BiologicalSweepClosestCandidateResolution result =
            resolver.Resolve(
                currentSystemAddress:
                    1,
                candidateBodyKeys:
                    new[]
                    {
                        new BodyBiologyKey(
                            SystemAddress:
                                2,
                            BodyId:
                                5),

                        new BodyBiologyKey(
                            SystemAddress:
                                3,
                            BodyId:
                                6)
                    },
                positions:
                    positions);


        Assert.True(
            result.IsAvailable);

        Assert.True(
            result.IsComplete);

        Assert.Equal(
            5.0,
            RequireDistance(result),
            precision:
                10);

        BiologicalSweepClosestCandidateBody body =
            Assert.Single(
                result.Bodies);

        Assert.Equal(
            new BodyBiologyKey(
                SystemAddress:
                    2,
                BodyId:
                    5),
            body.BodyKey);

        Assert.Equal(
            5.0,
            body.DistanceLy,
            precision:
                10);
    }


    [Fact]
    public void Resolve_CandidateInCurrentSystem_IsZeroLightYearsAway()
    {
        var positions =
            new SystemPositionKnowledge();

        positions.Observe(
            new[]
            {
                Position(
                    42,
                    "Current And Candidate",
                    177.28125,
                    935.375,
                    220.28125)
            });


        var resolver =
            new BiologicalSweepClosestCandidateResolver();


        BiologicalSweepClosestCandidateResolution result =
            resolver.Resolve(
                currentSystemAddress:
                    42,
                candidateBodyKeys:
                    new[]
                    {
                        new BodyBiologyKey(
                            SystemAddress:
                                42,
                            BodyId:
                                5)
                    },
                positions:
                    positions);


        Assert.True(
            result.IsAvailable);

        Assert.True(
            result.IsComplete);

        Assert.Equal(
            0.0,
            RequireDistance(result),
            precision:
                10);

        Assert.Single(
            result.Bodies);
    }


    [Fact]
    public void Resolve_MultipleBodiesInSameNearestSystem_RemainTie()
    {
        var positions =
            new SystemPositionKnowledge();

        positions.Observe(
            new[]
            {
                Position(
                    1,
                    "Current",
                    0,
                    0,
                    0),

                Position(
                    2,
                    "Candidate System",
                    10,
                    0,
                    0)
            });


        var resolver =
            new BiologicalSweepClosestCandidateResolver();


        BiologicalSweepClosestCandidateResolution result =
            resolver.Resolve(
                currentSystemAddress:
                    1,
                candidateBodyKeys:
                    new[]
                    {
                        new BodyBiologyKey(
                            SystemAddress:
                                2,
                            BodyId:
                                7),

                        new BodyBiologyKey(
                            SystemAddress:
                                2,
                            BodyId:
                                8)
                    },
                positions:
                    positions);


        Assert.True(
            result.IsAvailable);

        Assert.True(
            result.IsComplete);

        Assert.Equal(
            10.0,
            RequireDistance(result),
            precision:
                10);

        Assert.Equal(
            2,
            result.Bodies.Count);

        Assert.Contains(
            result.Bodies,
            x =>
                x.BodyKey ==
                new BodyBiologyKey(
                    SystemAddress:
                        2,
                    BodyId:
                        7));

        Assert.Contains(
            result.Bodies,
            x =>
                x.BodyKey ==
                new BodyBiologyKey(
                    SystemAddress:
                        2,
                    BodyId:
                        8));
    }


    [Fact]
    public void Resolve_EqualDistancesAcrossDifferentSystems_RemainTie()
    {
        var positions =
            new SystemPositionKnowledge();

        positions.Observe(
            new[]
            {
                Position(
                    1,
                    "Current",
                    0,
                    0,
                    0),

                Position(
                    2,
                    "East",
                    5,
                    0,
                    0),

                Position(
                    3,
                    "West",
                    -5,
                    0,
                    0)
            });


        var resolver =
            new BiologicalSweepClosestCandidateResolver();


        BiologicalSweepClosestCandidateResolution result =
            resolver.Resolve(
                currentSystemAddress:
                    1,
                candidateBodyKeys:
                    new[]
                    {
                        new BodyBiologyKey(
                            SystemAddress:
                                2,
                            BodyId:
                                1),

                        new BodyBiologyKey(
                            SystemAddress:
                                3,
                            BodyId:
                                2)
                    },
                positions:
                    positions);


        Assert.True(
            result.IsAvailable);

        Assert.True(
            result.IsComplete);

        Assert.Equal(
            5.0,
            RequireDistance(result),
            precision:
                10);

        Assert.Equal(
            2,
            result.Bodies.Count);
    }


    [Fact]
    public void Resolve_MissingCandidateCoordinates_MakesComparisonIncomplete()
    {
        var positions =
            new SystemPositionKnowledge();

        positions.Observe(
            new[]
            {
                Position(
                    1,
                    "Current",
                    0,
                    0,
                    0),

                Position(
                    2,
                    "Known Candidate",
                    8,
                    0,
                    0)
            });


        var resolver =
            new BiologicalSweepClosestCandidateResolver();


        BiologicalSweepClosestCandidateResolution result =
            resolver.Resolve(
                currentSystemAddress:
                    1,
                candidateBodyKeys:
                    new[]
                    {
                        new BodyBiologyKey(
                            SystemAddress:
                                2,
                            BodyId:
                                10),

                        new BodyBiologyKey(
                            SystemAddress:
                                999,
                            BodyId:
                                11)
                    },
                positions:
                    positions);


        Assert.True(
            result.IsAvailable);

        Assert.False(
            result.IsComplete);

        Assert.Equal(
            8.0,
            RequireDistance(result),
            precision:
                10);

        BiologicalSweepClosestCandidateBody body =
            Assert.Single(
                result.Bodies);

        Assert.Equal(
            2,
            body.BodyKey.SystemAddress);
    }


    [Fact]
    public void Resolve_AllCandidateCoordinatesUnknown_IsUnavailableAndIncomplete()
    {
        var positions =
            new SystemPositionKnowledge();

        positions.Observe(
            new[]
            {
                Position(
                    1,
                    "Current",
                    0,
                    0,
                    0)
            });


        var resolver =
            new BiologicalSweepClosestCandidateResolver();


        BiologicalSweepClosestCandidateResolution result =
            resolver.Resolve(
                currentSystemAddress:
                    1,
                candidateBodyKeys:
                    new[]
                    {
                        new BodyBiologyKey(
                            SystemAddress:
                                100,
                            BodyId:
                                1),

                        new BodyBiologyKey(
                            SystemAddress:
                                200,
                            BodyId:
                                2)
                    },
                positions:
                    positions);


        Assert.False(
            result.IsAvailable);

        Assert.False(
            result.IsComplete);

        Assert.Null(
            result.DistanceLy);

        Assert.Empty(
            result.Bodies);
    }


    [Fact]
    public void Resolve_CurrentSystemPositionUnknown_IsUnavailableAndIncomplete()
    {
        var positions =
            new SystemPositionKnowledge();

        positions.Observe(
            new[]
            {
                Position(
                    2,
                    "Candidate",
                    1,
                    2,
                    3)
            });


        var resolver =
            new BiologicalSweepClosestCandidateResolver();


        BiologicalSweepClosestCandidateResolution result =
            resolver.Resolve(
                currentSystemAddress:
                    1,
                candidateBodyKeys:
                    new[]
                    {
                        new BodyBiologyKey(
                            SystemAddress:
                                2,
                            BodyId:
                                5)
                    },
                positions:
                    positions);


        Assert.False(
            result.IsAvailable);

        Assert.False(
            result.IsComplete);

        Assert.Null(
            result.DistanceLy);

        Assert.Empty(
            result.Bodies);
    }


    [Fact]
    public void Resolve_NoCandidates_IsUnavailableButComplete()
    {
        var positions =
            new SystemPositionKnowledge();

        positions.Observe(
            new[]
            {
                Position(
                    1,
                    "Current",
                    0,
                    0,
                    0)
            });


        var resolver =
            new BiologicalSweepClosestCandidateResolver();


        BiologicalSweepClosestCandidateResolution result =
            resolver.Resolve(
                currentSystemAddress:
                    1,
                candidateBodyKeys:
                    Array.Empty<BodyBiologyKey>(),
                positions:
                    positions);


        Assert.False(
            result.IsAvailable);

        Assert.True(
            result.IsComplete);

        Assert.Null(
            result.DistanceLy);

        Assert.Empty(
            result.Bodies);
    }


    [Fact]
    public void Resolve_DuplicateCandidateIdentity_DoesNotCreateDuplicateTie()
    {
        var positions =
            new SystemPositionKnowledge();

        positions.Observe(
            new[]
            {
                Position(
                    1,
                    "Current",
                    0,
                    0,
                    0),

                Position(
                    2,
                    "Candidate",
                    6,
                    8,
                    0)
            });


        BodyBiologyKey candidate =
            new(
                SystemAddress:
                    2,
                BodyId:
                    9);


        var resolver =
            new BiologicalSweepClosestCandidateResolver();


        BiologicalSweepClosestCandidateResolution result =
            resolver.Resolve(
                currentSystemAddress:
                    1,
                candidateBodyKeys:
                    new[]
                    {
                        candidate,
                        candidate
                    },
                positions:
                    positions);


        Assert.True(
            result.IsAvailable);

        Assert.True(
            result.IsComplete);

        Assert.Single(
            result.Bodies);

        Assert.Equal(
            10.0,
            RequireDistance(result),
            precision:
                10);
    }


    private static double RequireDistance(
        BiologicalSweepClosestCandidateResolution result)
    {
        Assert.True(
            result.DistanceLy.HasValue);

        return
            result.DistanceLy.GetValueOrDefault();
    }

    private static string Position(
        long systemAddress,
        string systemName,
        double x,
        double y,
        double z)
    {
        return
            $$"""
            {
                "timestamp":"2026-08-16T12:00:00Z",
                "event":"Location",
                "StarSystem":"{{systemName}}",
                "SystemAddress":{{systemAddress}},
                "StarPos":[{{x}},{{y}},{{z}}]
            }
            """;
    }
}