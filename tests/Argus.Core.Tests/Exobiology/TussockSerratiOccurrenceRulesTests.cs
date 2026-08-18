using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;


public sealed class TussockSerratiOccurrenceRulesTests
{
    private const long TestSystemAddress =
        990000000013;


    [Fact]
    public void Serrati_CarriesSourcedRegionalSupport()
    {
        ExobiologyOccurrenceRule rule =
            Rule();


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
                21,
                3,
                30
            },
            path.GalacticRegionIds);


        Assert.Equal(
            new[]
            {
                1
            },
            path.ExcludedGalacticRegionIds);


        Assert.Equal(
            "Deep Space Network + Canonn Research",
            path.ProvenanceSource);

        Assert.Equal(
            "DSN researched 2026-08-12; Canonn data 30 Sep 3311",
            path.ProvenanceVersionOrDate);


        ExobiologyNumericConstraint temperature =
            Assert.IsType<ExobiologyNumericConstraint>(
                path.SurfaceTemperatureK);

        Assert.Equal(
            170.0,
            temperature.Minimum);

        Assert.Equal(
            175.0,
            temperature.Maximum);


        ExobiologyNumericConstraint gravity =
            Assert.IsType<ExobiologyNumericConstraint>(
                path.SurfaceGravityG);

        Assert.Equal(
            0.27,
            gravity.Maximum);

        Assert.False(
            gravity.MaximumInclusive);


        Assert.Equal(
            ExobiologyOccurrenceCoverage.Partial,
            rule.Coverage);
    }


    [Theory]
    [InlineData(21, "Sagittarius-Carina Arm")]
    [InlineData(3, "Ryker's Hope")]
    [InlineData(30, "Perseus Arm")]
    public void Serrati_RepresentedRegions_AreEligible(
        int regionId,
        string regionName)
    {
        ExobiologyOccurrenceMatch result =
            Match(
                new GalacticRegion(
                    TestSystemAddress,
                    regionId,
                    regionName));


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            result.Status);

        Assert.Empty(
            result.MissingFacts);
    }


    [Fact]
    public void Serrati_GalacticCentre_IsUnsupportedNotDisproven()
    {
        ExobiologyOccurrenceMatch result =
            Match(
                new GalacticRegion(
                    TestSystemAddress,
                    1,
                    "Galactic Centre"));


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            result.Status);

        Assert.Empty(
            result.MissingFacts);
    }


    [Fact]
    public void Serrati_OtherKnownRegion_IsUnsupportedNotDisproven()
    {
        ExobiologyOccurrenceMatch result =
            Match(
                new GalacticRegion(
                    TestSystemAddress,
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
    public void Serrati_MissingRegionKnowledge_IsExplicitlyIndeterminate()
    {
        ExobiologyOccurrenceMatch result =
            Match(
                region:
                    null);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            result.Status);

        Assert.Contains(
            "GalacticRegion",
            result.MissingFacts);
    }


    private static ExobiologyOccurrenceRule Rule()
    {
        return Assert.Single(
            ExobiologyOccurrenceCatalogue.All,
            rule =>
                rule.SpeciesName ==
                    "Tussock Serrati");
    }


    private static ExobiologyOccurrenceMatch Match(
        GalacticRegion? region)
    {
        BodyEnvironmentFacts body =
            new BodyEnvironmentFacts(
                Key:
                    new BodyEnvironmentKey(
                        TestSystemAddress,
                        19),
                BodyName:
                    "CODEX-03 Tussock Serrati synthetic body",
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
                    172.0,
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
                        "2026-08-18T21:30:00Z"));


        var context =
            new ExobiologyOccurrenceContext(
                Body:
                    body,
                GalacticRegion:
                    region);


        return Assert.Single(
            ExobiologyOccurrenceCatalogue.Evaluate(
                context,
                ExobiologyGenus.Tussock),
            match =>
                match.Rule.SpeciesName ==
                    "Tussock Serrati");
    }
}