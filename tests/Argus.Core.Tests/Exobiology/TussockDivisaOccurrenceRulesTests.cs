using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;


public sealed class TussockDivisaOccurrenceRulesTests
{
    private const long TestSystemAddress =
        990000000012;


    [Fact]
    public void Divisa_CarriesSourcedGalacticCentreExclusion()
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
    [InlineData(3, "Ryker's Hope")]
    [InlineData(30, "Perseus Arm")]
    public void Divisa_RepresentedPerseusRegions_RemainEligible(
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
    public void Divisa_GalacticCentre_IsUnsupportedNotDisproven()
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
    public void Divisa_OtherKnownRegion_IsUnsupportedNotDisproven()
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
    public void Divisa_MissingRegionKnowledge_IsExplicitlyIndeterminate()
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
                    "Tussock Divisa");
    }


    private static ExobiologyOccurrenceMatch Match(
        GalacticRegion? region)
    {
        BodyEnvironmentFacts body =
            new BodyEnvironmentFacts(
                Key:
                    new BodyEnvironmentKey(
                        TestSystemAddress,
                        18),
                BodyName:
                    "CODEX-03 Tussock Divisa synthetic body",
                PlanetClass:
                    "Rocky body",
                Atmosphere:
                    "thin ammonia atmosphere",
                AtmosphereType:
                    "Ammonia",
                AtmosphereComposition:
                    new[]
                    {
                        new AtmosphericConstituent(
                            "Ammonia",
                            100.0)
                    },
                Volcanism:
                    string.Empty,
                SurfaceTemperature:
                    170.0,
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
                        "2026-08-18T21:20:00Z"));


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
                    "Tussock Divisa");
    }
}