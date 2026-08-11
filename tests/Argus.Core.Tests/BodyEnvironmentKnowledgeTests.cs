using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;

/// <summary>
/// Protect authoritative planetary environmental World Knowledge.
///
/// Scan facts remain separate from:
///
/// - Commander State;
/// - biological presence;
/// - biological prediction;
/// - Judgement.
/// </summary>
public sealed class BodyEnvironmentKnowledgeTests
{
    [Fact]
    public void Observe_PlanetScan_RecordsPlanetAEnvironmentalFacts()
    {
        var knowledge =
            new BodyEnvironmentKnowledge();


        knowledge.Observe(
            new[]
            {
                """
                {
                    "timestamp":"2026-08-11T20:00:00Z",
                    "event":"Scan",
                    "ScanType":"Detailed",
                    "BodyName":"Wregoe LY-H c26-0 4 c",
                    "BodyID":28,
                    "SystemAddress":84256101090,
                    "PlanetClass":"Rocky body",
                    "Atmosphere":"thin ammonia atmosphere",
                    "AtmosphereType":"Ammonia",
                    "AtmosphereComposition":[
                        {
                            "Name":"Ammonia",
                            "Percent":100.0
                        }
                    ],
                    "Volcanism":"",
                    "MassEM":0.003897,
                    "Radius":1101564.25,
                    "SurfaceGravity":1.279993,
                    "SurfaceTemperature":166.831711,
                    "SurfacePressure":105.508911,
                    "Landable":true
                }
                """
            });


        BodyEnvironmentFacts? body =
            knowledge.Find(
                84256101090,
                28);


        Assert.NotNull(
            body);

        Assert.Equal(
            "Wregoe LY-H c26-0 4 c",
            body.BodyName);

        Assert.Equal(
            "Rocky body",
            body.PlanetClass);

        Assert.Equal(
            "thin ammonia atmosphere",
            body.Atmosphere);

        Assert.Equal(
            "Ammonia",
            body.AtmosphereType);

        Assert.True(
            body.HasAtmosphereCompositionEvidence);

        AtmosphericConstituent constituent =
            Assert.Single(
                body.AtmosphereComposition!);

        Assert.Equal(
            "Ammonia",
            constituent.Name);

        Assert.Equal(
            100.0,
            constituent.Percent);

        // Frontier explicitly supplied an empty Volcanism string.
        //
        // Empty is therefore preserved rather than converted to Unknown.

        Assert.Equal(
            string.Empty,
            body.Volcanism);

        Assert.Equal(
            166.831711,
            body.SurfaceTemperature);

        Assert.Equal(
            1.279993,
            body.SurfaceGravity);

        Assert.Equal(
            105.508911,
            body.SurfacePressure);

        Assert.True(
            body.Landable);

        Assert.Equal(
            0.003897,
            body.MassEM);

        Assert.Equal(
            1101564.25,
            body.Radius);
    }


    [Fact]
    public void Observe_StarScan_DoesNotCreatePlanetEnvironment()
    {
        var knowledge =
            new BodyEnvironmentKnowledge();


        knowledge.Observe(
            new[]
            {
                """
                {
                    "timestamp":"2026-08-11T20:00:00Z",
                    "event":"Scan",
                    "BodyName":"Test Star",
                    "BodyID":0,
                    "SystemAddress":123456789,
                    "StarType":"K",
                    "SurfaceTemperature":4300.0,
                    "Radius":500000000.0
                }
                """
            });


        Assert.Empty(
            knowledge.Bodies);
    }


    [Fact]
    public void Observe_OlderReplayCannotDowngradeNewerFactButMayFillMissingFact()
    {
        var knowledge =
            new BodyEnvironmentKnowledge();


        knowledge.Observe(
            new[]
            {
                """
                {
                    "timestamp":"2026-08-11T20:10:00Z",
                    "event":"Scan",
                    "BodyName":"Fresh World",
                    "BodyID":4,
                    "SystemAddress":1000,
                    "PlanetClass":"Rocky body",
                    "SurfaceTemperature":166.0
                }
                """
            });


        // Older replay contains a conflicting temperature but also an
        // atmosphere fact the newer partial snapshot never supplied.
        //
        // Temperature must remain newer truth.
        //
        // The previously unknown atmosphere may still be established.

        knowledge.Observe(
            new[]
            {
                """
                {
                    "timestamp":"2026-08-11T20:00:00Z",
                    "event":"Scan",
                    "BodyName":"Fresh World",
                    "BodyID":4,
                    "SystemAddress":1000,
                    "PlanetClass":"Rocky body",
                    "AtmosphereType":"Ammonia",
                    "SurfaceTemperature":100.0
                }
                """
            });


        BodyEnvironmentFacts? body =
            knowledge.Find(
                1000,
                4);


        Assert.NotNull(
            body);

        Assert.Equal(
            166.0,
            body.SurfaceTemperature);

        Assert.Equal(
            "Ammonia",
            body.AtmosphereType);
    }


    [Fact]
    public void Observe_RepeatedPlanetScan_IsIdempotent()
    {
        const string evidence =
            """
            {
                "timestamp":"2026-08-11T20:00:00Z",
                "event":"Scan",
                "BodyName":"Replay World",
                "BodyID":9,
                "SystemAddress":2000,
                "PlanetClass":"Icy body",
                "SurfaceTemperature":90.0,
                "Landable":true
            }
            """;


        var knowledge =
            new BodyEnvironmentKnowledge();


        knowledge.Observe(
            new[]
            {
                evidence,
                evidence,
                evidence
            });


        Assert.Single(
            knowledge.Bodies);


        BodyEnvironmentFacts? body =
            knowledge.Find(
                2000,
                9);


        Assert.NotNull(
            body);

        Assert.Equal(
            90.0,
            body.SurfaceTemperature);
    }


    [Fact]
    public void CommanderBriefingService_PlanetEnvironmentDoesNotBecomeCommanderState()
    {
        var service =
            new CommanderBriefingService();


        service.Build(
            new[]
            {
                """
                {
                    "timestamp":"2026-08-11T20:00:00Z",
                    "event":"Scan",
                    "BodyName":"Remote World",
                    "BodyID":12,
                    "SystemAddress":3000,
                    "PlanetClass":"Rocky body",
                    "AtmosphereType":"Ammonia",
                    "SurfaceTemperature":170.0,
                    "Landable":true
                }
                """
            });


        BodyEnvironmentFacts? body =
            service.BodyEnvironment.Find(
                3000,
                12);


        Assert.NotNull(
            body);

        Assert.Equal(
            "Ammonia",
            body.AtmosphereType);


        // Scanning a remote body does not establish that the Commander is
        // physically located on that body.

        Assert.Null(
            service.State.CurrentBodyId);

        Assert.Null(
            service.State.CurrentSystemAddress);
    }


    [Fact]
    public void RecoverBodyEnvironment_WorldKnowledgeSurvivesLaterCommanderDeath()
    {
        var service =
            new CommanderBriefingService();


        service.RecoverBodyEnvironment(
            new[]
            {
                """
                {
                    "timestamp":"2026-08-11T20:00:00Z",
                    "event":"Scan",
                    "BodyName":"Persistent World",
                    "BodyID":15,
                    "SystemAddress":4000,
                    "PlanetClass":"Rocky body",
                    "AtmosphereType":"CarbonDioxide",
                    "SurfaceTemperature":165.052689,
                    "SurfaceGravity":1.332191
                }
                """
            });


        service.Build(
            new[]
            {
                """
                {
                    "timestamp":"2026-08-11T21:00:00Z",
                    "event":"Died"
                }
                """,
                """
                {
                    "timestamp":"2026-08-11T21:01:00Z",
                    "event":"LoadGame"
                }
                """
            });


        BodyEnvironmentFacts? body =
            service.BodyEnvironment.Find(
                4000,
                15);


        Assert.NotNull(
            body);

        Assert.Equal(
            "Rocky body",
            body.PlanetClass);

        Assert.Equal(
            "CarbonDioxide",
            body.AtmosphereType);

        Assert.Equal(
            165.052689,
            body.SurfaceTemperature);
    }
}
