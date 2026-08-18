using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;


public sealed class OsseusPerseusExclusionRulesTests
{
    private const long TestSystemAddress =
        990000000007;


    [Fact]
    public void FractusAndPellebantus_CarrySourcedPerseusExclusionWithoutInventedTemperature()
    {
        foreach (
            string speciesName in
            new[]
            {
                "Osseus Fractus",
                "Osseus Pellebantus"
            })
        {
            ExobiologyOccurrenceRule rule =
                Rule(
                    speciesName);


            IReadOnlyList<ExobiologyOccurrenceConditionSet> paths =
                Assert.IsAssignableFrom<
                    IReadOnlyList<ExobiologyOccurrenceConditionSet>>(
                        rule.ConditionSets);


            ExobiologyOccurrenceConditionSet path =
                Assert.Single(
                    paths);


            Assert.Equal(
                new[]
                {
                    30
                },
                path.ExcludedGalacticRegionIds);


            Assert.Equal(
                "Deep Space Network + Canonn Research",
                path.ProvenanceSource);

            Assert.Equal(
                "DSN researched 2026-08-12; Canonn data 30 Sep 3311",
                path.ProvenanceVersionOrDate);


            // Fractus and Pellebantus are explicit temperature-source
            // canaries.
            //
            // The exclusion refinement must not manufacture one of the
            // conflicting DSN temperature bands.

            Assert.Null(
                path.SurfaceTemperatureK);


            Assert.Equal(
                "Deep Space Network",
                rule.Source);

            Assert.Equal(
                ExobiologyOccurrenceCoverage.Partial,
                rule.Coverage);
        }
    }


    [Fact]
    public void Fractus_PerseusArm_IsUnsupportedNotDisproven()
    {
        ExobiologyOccurrenceMatch result =
            Match(
                "Osseus Fractus",
                Region(
                    30,
                    "Perseus Arm"));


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
    public void Fractus_OdinsHold_RemainsEligible()
    {
        ExobiologyOccurrenceMatch result =
            Match(
                "Osseus Fractus",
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
    public void Pellebantus_PerseusArm_IsUnsupportedNotDisproven()
    {
        ExobiologyOccurrenceMatch result =
            Match(
                "Osseus Pellebantus",
                Region(
                    30,
                    "Perseus Arm"));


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
    public void Pellebantus_EmpyreanStraits_RemainsEligible()
    {
        ExobiologyOccurrenceMatch result =
            Match(
                "Osseus Pellebantus",
                Region(
                    2,
                    "Empyrean Straits"));


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            result.Status);

        Assert.Empty(
            result.MissingFacts);
    }


    [Fact]
    public void FractusAndPellebantus_MissingRegionKnowledge_RemainsExplicitlyIndeterminate()
    {
        foreach (
            string speciesName in
            new[]
            {
                "Osseus Fractus",
                "Osseus Pellebantus"
            })
        {
            ExobiologyOccurrenceMatch result =
                Match(
                    speciesName,
                    region:
                        null);


            Assert.Equal(
                ExobiologyOccurrenceMatchStatus.Indeterminate,
                result.Status);

            Assert.Contains(
                "GalacticRegion",
                result.MissingFacts);
        }
    }


    private static ExobiologyOccurrenceRule Rule(
        string speciesName)
    {
        return Assert.Single(
            ExobiologyOccurrenceCatalogue.All,
            rule =>
                rule.SpeciesName ==
                    speciesName);
    }


    private static ExobiologyOccurrenceMatch Match(
        string speciesName,
        GalacticRegion? region)
    {
        BodyEnvironmentFacts body =
            Body();


        var context =
            new ExobiologyOccurrenceContext(
                Body:
                    body,
                GalacticRegion:
                    region);


        return Assert.Single(
            ExobiologyOccurrenceCatalogue.Evaluate(
                context,
                ExobiologyGenus.Osseus),
            match =>
                match.Rule.SpeciesName ==
                    speciesName);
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


    private static BodyEnvironmentFacts Body()
    {
        return new BodyEnvironmentFacts(
            Key:
                new BodyEnvironmentKey(
                    TestSystemAddress,
                    13),
            BodyName:
                "CODEX-03 Osseus exclusion synthetic body",
            PlanetClass:
                "Rocky body",
            Atmosphere:
                "thin carbon dioxide atmosphere",
            AtmosphereType:
                "CarbonDioxide",
            AtmosphereComposition:
                new[]
                {
                    new AtmosphericConstituent(
                        "CarbonDioxide",
                        100.0)
                },
            Volcanism:
                string.Empty,
            SurfaceTemperature:
                185.0,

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
                    "2026-08-18T20:45:00Z"));
    }
}