using Argus.Core;

namespace Argus.Core.Tests;

public sealed class StellarRelationshipKnowledgeTests
{
    private const long SystemAddress =
        42;


    [Fact]
    public void DirectPlanetStarParent_ResolvesReferencedStar()
    {
        var knowledge =
            new StellarRelationshipKnowledge();


        knowledge.Observe(
            new[]
            {
                Planet(
                    bodyId: 10,
                    parents:
                        """
                        [
                            {"Star":2},
                            {"Null":0}
                        ]
                        """,
                    semiMajorAxis:
                        101604396104.812622),

                Star(
                    bodyId: 2,
                    starType: "M",
                    luminosity: "VI")
            });


        StellarRelationshipResolution? result =
            knowledge.ResolveNearestStellarAncestor(
                SystemAddress,
                10);


        Assert.NotNull(
            result);

        Assert.Equal(
            2,
            result!.StellarAncestor.BodyId);

        Assert.Equal(
            "M",
            result.Star.StarType);

        Assert.Equal(
            "VI",
            result.Star.Luminosity);

        Assert.Null(
            result.ImmediatePlanetaryParent);
    }


    [Fact]
    public void MoonThroughPlanet_ResolvesStarAndImmediatePlanet()
    {
        var knowledge =
            new StellarRelationshipKnowledge();


        knowledge.Observe(
            new[]
            {
                Planet(
                    bodyId: 11,
                    parents:
                        """
                        [
                            {"Planet":10},
                            {"Star":2},
                            {"Null":0}
                        ]
                        """,
                    semiMajorAxis:
                        1000000.0),

                Planet(
                    bodyId: 10,
                    parents:
                        """
                        [
                            {"Star":2},
                            {"Null":0}
                        ]
                        """,
                    semiMajorAxis:
                        149597870700.0),

                Star(
                    bodyId: 2,
                    starType: "K",
                    luminosity: "Va")
            });


        StellarRelationshipResolution? result =
            knowledge.ResolveNearestStellarAncestor(
                SystemAddress,
                11);


        Assert.NotNull(
            result);

        Assert.Equal(
            2,
            result!.StellarAncestor.BodyId);

        Assert.Equal(
            "K",
            result.Star.StarType);

        Assert.NotNull(
            result.ImmediatePlanetaryParent);

        Assert.Equal(
            10,
            result.ImmediatePlanetaryParent!.BodyId);

        Assert.Equal(
            149597870700.0,
            result.ImmediatePlanetaryParent.SemiMajorAxis);
    }


    [Fact]
    public void MultipleStellarAncestors_UsesFirstExplicitStarInFrontierOrder()
    {
        var knowledge =
            new StellarRelationshipKnowledge();


        knowledge.Observe(
            new[]
            {
                Planet(
                    bodyId: 20,
                    parents:
                        """
                        [
                            {"Star":19},
                            {"Star":2},
                            {"Null":0}
                        ]
                        """,
                    semiMajorAxis:
                        5000000.0),

                Star(
                    bodyId: 19,
                    starType: "TTS",
                    luminosity: "V"),

                Star(
                    bodyId: 2,
                    starType: "M",
                    luminosity: "VI")
            });


        StellarRelationshipResolution? result =
            knowledge.ResolveNearestStellarAncestor(
                SystemAddress,
                20);


        Assert.NotNull(
            result);

        Assert.Equal(
            19,
            result!.StellarAncestor.BodyId);

        Assert.Equal(
            "TTS",
            result.Star.StarType);
    }


    [Fact]
    public void ReferencedStarWithoutKnownScan_RemainsUnknown()
    {
        var knowledge =
            new StellarRelationshipKnowledge();


        knowledge.Observe(
            new[]
            {
                Planet(
                    bodyId: 10,
                    parents:
                        """
                        [
                            {"Star":2},
                            {"Null":0}
                        ]
                        """,
                    semiMajorAxis:
                        1000000.0)
            });


        Assert.Null(
            knowledge.ResolveNearestStellarAncestor(
                SystemAddress,
                10));
    }


    [Fact]
    public void ParentChainWithoutExplicitStar_RemainsUnknown()
    {
        var knowledge =
            new StellarRelationshipKnowledge();


        knowledge.Observe(
            new[]
            {
                Planet(
                    bodyId: 11,
                    parents:
                        """
                        [
                            {"Planet":10},
                            {"Null":0}
                        ]
                        """,
                    semiMajorAxis:
                        1000000.0)
            });


        Assert.Null(
            knowledge.ResolveNearestStellarAncestor(
                SystemAddress,
                11));
    }


    [Fact]
    public void MissingImmediatePlanet_DoesNotInventPlanetButMayResolveExplicitStar()
    {
        var knowledge =
            new StellarRelationshipKnowledge();


        knowledge.Observe(
            new[]
            {
                Planet(
                    bodyId: 11,
                    parents:
                        """
                        [
                            {"Planet":10},
                            {"Star":2},
                            {"Null":0}
                        ]
                        """,
                    semiMajorAxis:
                        1000000.0),

                Star(
                    bodyId: 2,
                    starType: "K",
                    luminosity: "Va")
            });


        StellarRelationshipResolution? result =
            knowledge.ResolveNearestStellarAncestor(
                SystemAddress,
                11);


        Assert.NotNull(
            result);

        Assert.Equal(
            2,
            result!.StellarAncestor.BodyId);

        Assert.Null(
            result.ImmediatePlanetaryParent);
    }


    [Fact]
    public void OlderReplayCannotReplaceNewerKnownStarFact()
    {
        var knowledge =
            new StellarRelationshipKnowledge();


        knowledge.Observe(
            new[]
            {
                """
                {
                    "timestamp":"2026-08-17T22:00:00Z",
                    "event":"Scan",
                    "BodyName":"New Star Truth",
                    "BodyID":2,
                    "SystemAddress":42,
                    "StarType":"K",
                    "Luminosity":"Va"
                }
                """,

                """
                {
                    "timestamp":"2026-08-17T21:00:00Z",
                    "event":"Scan",
                    "BodyName":"Old Star Truth",
                    "BodyID":2,
                    "SystemAddress":42,
                    "StarType":"M",
                    "Luminosity":"VI"
                }
                """
            });


        StellarBodyFact? star =
            knowledge.FindStar(
                SystemAddress,
                2);


        Assert.NotNull(
            star);

        Assert.Equal(
            "New Star Truth",
            star!.BodyName);

        Assert.Equal(
            "K",
            star.StarType);

        Assert.Equal(
            "Va",
            star.Luminosity);
    }


    private static string Planet(
        int bodyId,
        string parents,
        double semiMajorAxis)
    {
        return
            $$"""
            {
                "timestamp":"2026-08-17T20:00:00Z",
                "event":"Scan",
                "BodyName":"Test Body {{bodyId}}",
                "BodyID":{{bodyId}},
                "SystemAddress":{{SystemAddress}},
                "PlanetClass":"Rocky body",
                "SemiMajorAxis":{{semiMajorAxis}},
                "Parents":{{parents}}
            }
            """;
    }


    private static string Star(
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
                "SystemAddress":{{SystemAddress}},
                "StarType":"{{starType}}",
                "Luminosity":"{{luminosity}}"
            }
            """;
    }
}