using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;


public sealed class StratumCucumisisOccurrenceRulesTests
{
    private const long TestSystemAddress =
        990000000011;


    [Fact]
    public void Cucumisis_CarriesSourcedSagittariusCarinaRegionalSupport()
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
                1,
                4,
                21
            },
            path.GalacticRegionIds);


        Assert.Empty(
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
            190.0,
            temperature.Minimum);

        Assert.False(
            temperature.MinimumInclusive);

        Assert.Null(
            temperature.Maximum);


        Assert.Equal(
            ExobiologyOccurrenceCoverage.Partial,
            rule.Coverage);
    }


    [Theory]
    [InlineData(1, "Galactic Centre")]
    [InlineData(4, "Odin's Hold")]
    [InlineData(21, "Sagittarius-Carina Arm")]
    public void Cucumisis_RepresentedRegions_AreEligible(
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
    public void Cucumisis_OtherKnownRegion_IsUnsupportedNotDisproven()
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
    public void Cucumisis_MissingRegionKnowledge_IsExplicitlyIndeterminate()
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
                    "Stratum Cucumisis");
    }


    private static ExobiologyOccurrenceMatch Match(
        GalacticRegion? region)
    {
        BodyEnvironmentFacts body =
            new BodyEnvironmentFacts(
                Key:
                    new BodyEnvironmentKey(
                        TestSystemAddress,
                        17),
                BodyName:
                    "CODEX-03 Stratum Cucumisis synthetic body",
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
                    192.0,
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
                        "2026-08-18T21:10:00Z"));


        var context =
            new ExobiologyOccurrenceContext(
                Body:
                    body,
                GalacticRegion:
                    region);


        return Assert.Single(
            ExobiologyOccurrenceCatalogue.Evaluate(
                context,
                ExobiologyGenus.Stratum),
            match =>
                match.Rule.SpeciesName ==
                    "Stratum Cucumisis");
    }
}