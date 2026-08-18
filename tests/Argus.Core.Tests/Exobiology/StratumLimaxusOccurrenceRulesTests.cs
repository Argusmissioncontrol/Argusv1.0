using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;


public sealed class StratumLimaxusOccurrenceRulesTests
{
    private const long TestSystemAddress =
        990000000010;


    [Fact]
    public void Limaxus_CarriesSourcedScutumCentaurusSupportAndExclusions()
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
                9,
                26
            },
            path.GalacticRegionIds);


        Assert.Equal(
            new[]
            {
                1,
                4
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
            165.0,
            temperature.Minimum);

        Assert.Equal(
            190.0,
            temperature.Maximum);


        Assert.Equal(
            ExobiologyOccurrenceCoverage.Partial,
            rule.Coverage);
    }


    [Theory]
    [InlineData(9, "Inner Scutum-Centaurus Arm")]
    [InlineData(26, "Outer Scutum-Centaurus Arm")]
    public void Limaxus_RepresentedScutumCentaurusRegions_AreEligible(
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
    public void Limaxus_GalacticCentre_IsUnsupportedNotDisproven()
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
    public void Limaxus_OdinsHold_IsUnsupportedNotDisproven()
    {
        ExobiologyOccurrenceMatch result =
            Match(
                new GalacticRegion(
                    TestSystemAddress,
                    4,
                    "Odin's Hold"));


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            result.Status);

        Assert.Empty(
            result.MissingFacts);
    }


    [Fact]
    public void Limaxus_OtherKnownRegion_IsUnsupportedNotDisproven()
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
    public void Limaxus_MissingRegionKnowledge_IsExplicitlyIndeterminate()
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
                    "Stratum Limaxus");
    }


    private static ExobiologyOccurrenceMatch Match(
        GalacticRegion? region)
    {
        BodyEnvironmentFacts body =
            new BodyEnvironmentFacts(
                Key:
                    new BodyEnvironmentKey(
                        TestSystemAddress,
                        16),
                BodyName:
                    "CODEX-03 Stratum Limaxus synthetic body",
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
                    180.0,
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
                        "2026-08-18T21:00:00Z"));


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
                    "Stratum Limaxus");
    }
}