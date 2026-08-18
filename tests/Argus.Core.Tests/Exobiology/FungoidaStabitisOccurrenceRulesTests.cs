using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;


public sealed class FungoidaStabitisOccurrenceRulesTests
{
    private const long TestSystemAddress =
        990000000006;


    [Fact]
    public void Stabitis_RetainsBothDsnPathsWithSourcedPositiveRegionSupport()
    {
        ExobiologyOccurrenceRule rule =
            StabitisRule();


        IReadOnlyList<ExobiologyOccurrenceConditionSet> paths =
            Assert.IsAssignableFrom<
                IReadOnlyList<ExobiologyOccurrenceConditionSet>>(
                    rule.ConditionSets);


        Assert.Equal(
            2,
            paths.Count);


        Assert.All(
            paths,
            path =>
            {
                Assert.Equal(
                    new[]
                    {
                        1,
                        4,
                        16
                    },
                    path.GalacticRegionIds);

                Assert.Equal(
                    "Deep Space Network + Canonn Research",
                    path.ProvenanceSource);

                Assert.Equal(
                    "DSN researched 2026-08-12; Canonn data 30 Sep 3311",
                    path.ProvenanceVersionOrDate);


                ExobiologyNumericConstraint gravity =
                    Assert.IsType<ExobiologyNumericConstraint>(
                        path.SurfaceGravityG);

                Assert.Equal(
                    0.27,
                    gravity.Maximum);
            });


        ExobiologyOccurrenceConditionSet water =
            Assert.Single(
                paths,
                path =>
                    path.AtmosphereTypes.SequenceEqual(
                        new[]
                        {
                            "Water",
                            "WaterRich"
                        }));

        Assert.Null(
            water.SurfaceTemperatureK);


        ExobiologyOccurrenceConditionSet carbonDioxide =
            Assert.Single(
                paths,
                path =>
                    path.AtmosphereTypes.SequenceEqual(
                        new[]
                        {
                            "CarbonDioxide",
                            "CarbonDioxideRich"
                        }));


        ExobiologyNumericConstraint temperature =
            Assert.IsType<ExobiologyNumericConstraint>(
                carbonDioxide.SurfaceTemperatureK);

        Assert.Equal(
            180.0,
            temperature.Minimum);

        Assert.Equal(
            195.0,
            temperature.Maximum);


        Assert.Equal(
            ExobiologyOccurrenceCoverage.Partial,
            rule.Coverage);

        Assert.Equal(
            "Deep Space Network",
            rule.Source);
    }


    [Fact]
    public void Stabitis_OrionCygnusWaterPath_IsEligible()
    {
        ExobiologyOccurrenceMatch result =
            StabitisMatch(
                Body(
                    atmosphereType:
                        "Water",
                    temperatureK:
                        170.0),
                Region(
                    16,
                    "Orion-Cygnus Arm"));


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            result.Status);

        Assert.Empty(
            result.MissingFacts);
    }


    [Fact]
    public void Stabitis_OdinsHoldCarbonDioxidePath_IsEligible()
    {
        ExobiologyOccurrenceMatch result =
            StabitisMatch(
                Body(
                    atmosphereType:
                        "CarbonDioxide",
                    temperatureK:
                        185.0),
                Region(
                    4,
                    "Odin's Hold"));


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            result.Status);

        Assert.Empty(
            result.MissingFacts);
    }


    [Fact]
    public void Stabitis_GalacticCentreWaterRichPath_IsEligible()
    {
        ExobiologyOccurrenceMatch result =
            StabitisMatch(
                Body(
                    atmosphereType:
                        "WaterRich",
                    temperatureK:
                        170.0),
                Region(
                    1,
                    "Galactic Centre"));


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            result.Status);

        Assert.Empty(
            result.MissingFacts);
    }


    [Fact]
    public void Stabitis_KnownInnerOrionSpur_IsUnsupportedNotDisproven()
    {
        ExobiologyOccurrenceMatch result =
            StabitisMatch(
                Body(
                    atmosphereType:
                        "Water",
                    temperatureK:
                        170.0),
                Region(
                    18,
                    "Inner Orion Spur"));


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            result.Status);

        Assert.Empty(
            result.MissingFacts);

        Assert.Equal(
            ExobiologyOccurrenceCoverage.Partial,
            result.Rule.Coverage);
    }


    [Fact]
    public void Stabitis_MissingRegionKnowledge_IsExplicitlyIndeterminate()
    {
        ExobiologyOccurrenceMatch result =
            StabitisMatch(
                Body(
                    atmosphereType:
                        "Water",
                    temperatureK:
                        170.0),
                region:
                    null);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            result.Status);

        Assert.Contains(
            "GalacticRegion",
            result.MissingFacts);
    }


    private static ExobiologyOccurrenceRule StabitisRule()
    {
        return Assert.Single(
            ExobiologyOccurrenceCatalogue.All,
            rule =>
                rule.SpeciesName ==
                    "Fungoida Stabitis");
    }


    private static ExobiologyOccurrenceMatch StabitisMatch(
        BodyEnvironmentFacts body,
        GalacticRegion? region)
    {
        var context =
            new ExobiologyOccurrenceContext(
                Body:
                    body,
                GalacticRegion:
                    region);


        return Assert.Single(
            ExobiologyOccurrenceCatalogue.Evaluate(
                context,
                ExobiologyGenus.Fungoida),
            match =>
                match.Rule.SpeciesName ==
                    "Fungoida Stabitis");
    }


    private static GalacticRegion Region(
        int regionId,
        string regionName)
    {
        return new GalacticRegion(
            SystemAddress:
                TestSystemAddress,
            RegionId:
                regionId,
            RegionName:
                regionName);
    }


    private static BodyEnvironmentFacts Body(
        string atmosphereType,
        double temperatureK)
    {
        return new BodyEnvironmentFacts(
            Key:
                new BodyEnvironmentKey(
                    TestSystemAddress,
                    12),
            BodyName:
                "CODEX-03 Stabitis synthetic body",
            PlanetClass:
                "Rocky body",
            Atmosphere:
                $"thin {atmosphereType} atmosphere",
            AtmosphereType:
                atmosphereType,
            AtmosphereComposition:
                new[]
                {
                    new AtmosphericConstituent(
                        atmosphereType,
                        100.0)
                },
            Volcanism:
                string.Empty,
            SurfaceTemperature:
                temperatureK,

            // About 0.20 g.
            SurfaceGravity:
                9.80665 * 0.20,

            SurfacePressure:
                100.0,
            Landable:
                true,
            MassEM:
                0.05,
            Radius:
                1800000.0,
            LatestObservedAtUtc:
                DateTimeOffset.Parse(
                    "2026-08-18T18:15:00Z"));
    }
}