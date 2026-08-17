using Argus.Core;

namespace Argus.Core.Tests;


public sealed class StellarRelationshipKnowledgeHardeningTests
{
    private const long SystemA =
        100;

    private const long SystemB =
        200;


    [Fact]
    public void ResolveNearestStellarAncestor_DoesNotBorrowStarFromDifferentSystem()
    {
        var knowledge =
            new StellarRelationshipKnowledge();


        knowledge.Observe(
            new[]
            {
                Planet(
                    systemAddress:
                        SystemA,
                    bodyId:
                        10,
                    parents:
                        """
                        [
                            {"Star":2},
                            {"Null":0}
                        ]
                        """),

                Star(
                    systemAddress:
                        SystemB,
                    bodyId:
                        2,
                    starType:
                        "K",
                    luminosity:
                        "Va")
            });


        Assert.Null(
            knowledge.ResolveNearestStellarAncestor(
                SystemA,
                10));
    }


    [Fact]
    public void FindStar_SameBodyIdInDifferentSystems_RetainsIndependentTruth()
    {
        var knowledge =
            new StellarRelationshipKnowledge();


        knowledge.Observe(
            new[]
            {
                Star(
                    systemAddress:
                        SystemA,
                    bodyId:
                        2,
                    starType:
                        "K",
                    luminosity:
                        "Va"),

                Star(
                    systemAddress:
                        SystemB,
                    bodyId:
                        2,
                    starType:
                        "M",
                    luminosity:
                        "VI")
            });


        StellarBodyFact? starA =
            knowledge.FindStar(
                SystemA,
                2);

        StellarBodyFact? starB =
            knowledge.FindStar(
                SystemB,
                2);


        Assert.NotNull(
            starA);

        Assert.NotNull(
            starB);

        Assert.Equal(
            "K",
            starA!.StarType);

        Assert.Equal(
            "Va",
            starA.Luminosity);

        Assert.Equal(
            "M",
            starB!.StarType);

        Assert.Equal(
            "VI",
            starB.Luminosity);
    }


    [Fact]
    public void ReferencedStarObservedLater_ChangesResolutionFromUnknownToKnown()
    {
        var knowledge =
            new StellarRelationshipKnowledge();


        knowledge.Observe(
            new[]
            {
                Planet(
                    systemAddress:
                        SystemA,
                    bodyId:
                        10,
                    parents:
                        """
                        [
                            {"Star":2},
                            {"Null":0}
                        ]
                        """)
            });


        Assert.Null(
            knowledge.ResolveNearestStellarAncestor(
                SystemA,
                10));


        knowledge.Observe(
            new[]
            {
                Star(
                    systemAddress:
                        SystemA,
                    bodyId:
                        2,
                    starType:
                        "K",
                    luminosity:
                        "Va")
            });


        StellarRelationshipResolution? result =
            knowledge.ResolveNearestStellarAncestor(
                SystemA,
                10);


        Assert.NotNull(
            result);

        Assert.Equal(
            2,
            result!.StellarAncestor.BodyId);

        Assert.Equal(
            "K",
            result.Star.StarType);

        Assert.Equal(
            "Va",
            result.Star.Luminosity);
    }


    [Fact]
    public void MissingImmediatePlanetObservedLater_ResolvesWithoutChangingExplicitStar()
    {
        var knowledge =
            new StellarRelationshipKnowledge();


        knowledge.Observe(
            new[]
            {
                Planet(
                    systemAddress:
                        SystemA,
                    bodyId:
                        11,
                    parents:
                        """
                        [
                            {"Planet":10},
                            {"Star":2},
                            {"Null":0}
                        ]
                        """),

                Star(
                    systemAddress:
                        SystemA,
                    bodyId:
                        2,
                    starType:
                        "K",
                    luminosity:
                        "Va")
            });


        StellarRelationshipResolution? before =
            knowledge.ResolveNearestStellarAncestor(
                SystemA,
                11);


        Assert.NotNull(
            before);

        Assert.Equal(
            2,
            before!.StellarAncestor.BodyId);

        Assert.Null(
            before.ImmediatePlanetaryParent);


        knowledge.Observe(
            new[]
            {
                Planet(
                    systemAddress:
                        SystemA,
                    bodyId:
                        10,
                    parents:
                        """
                        [
                            {"Star":2},
                            {"Null":0}
                        ]
                        """,
                    semiMajorAxis:
                        149597870700.0)
            });


        StellarRelationshipResolution? after =
            knowledge.ResolveNearestStellarAncestor(
                SystemA,
                11);


        Assert.NotNull(
            after);

        Assert.Equal(
            2,
            after!.StellarAncestor.BodyId);

        Assert.NotNull(
            after.ImmediatePlanetaryParent);

        Assert.Equal(
            10,
            after.ImmediatePlanetaryParent!.BodyId);

        Assert.Equal(
            149597870700.0,
            after.ImmediatePlanetaryParent.SemiMajorAxis);
    }


    [Fact]
    public void Observe_ExactReplay_IsIdempotent()
    {
        var knowledge =
            new StellarRelationshipKnowledge();


        string body =
            Planet(
                systemAddress:
                    SystemA,
                bodyId:
                    10,
                parents:
                    """
                    [
                        {"Star":2},
                        {"Null":0}
                    ]
                    """);

        string star =
            Star(
                systemAddress:
                    SystemA,
                bodyId:
                    2,
                starType:
                    "K",
                luminosity:
                    "Va");


        knowledge.Observe(
            new[]
            {
                body,
                star,
                body,
                star,
                body,
                star
            });


        Assert.Single(
            knowledge.Relationships);

        Assert.Single(
            knowledge.Stars);


        StellarRelationshipResolution? result =
            knowledge.ResolveNearestStellarAncestor(
                SystemA,
                10);


        Assert.NotNull(
            result);

        Assert.Equal(
            2,
            result!.StellarAncestor.BodyId);
    }


    private static string Planet(
        long systemAddress,
        int bodyId,
        string parents,
        double semiMajorAxis =
            1000000.0)
    {
        return
            $$"""
            {
                "timestamp":"2026-08-17T20:00:00Z",
                "event":"Scan",
                "BodyName":"Test Body {{bodyId}}",
                "BodyID":{{bodyId}},
                "SystemAddress":{{systemAddress}},
                "PlanetClass":"Rocky body",
                "SemiMajorAxis":{{semiMajorAxis}},
                "Parents":{{parents}}
            }
            """;
    }


    private static string Star(
        long systemAddress,
        int bodyId,
        string starType,
        string luminosity)
    {
        return
            $$"""
            {
                "timestamp":"2026-08-17T20:00:00Z",
                "event":"Scan",
                "BodyName":"Test Star {{bodyId}}",
                "BodyID":{{bodyId}},
                "SystemAddress":{{systemAddress}},
                "StarType":"{{starType}}",
                "Luminosity":"{{luminosity}}"
            }
            """;
    }
}