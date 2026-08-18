using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;


public sealed class TussockVirgamOccurrenceRulesTests
{
    private const long TestSystemAddress =
        990000000014;


    [Fact]
    public void Virgam_CarriesSeparateSourcedHmcWaterPath()
    {
        ExobiologyOccurrenceRule rule =
            Rule();


        IReadOnlyList<ExobiologyOccurrenceConditionSet> paths =
            Assert.IsAssignableFrom<
                IReadOnlyList<ExobiologyOccurrenceConditionSet>>(
                    rule.ConditionSets);


        Assert.Equal(
            2,
            paths.Count);


        ExobiologyOccurrenceConditionSet rocky =
            Assert.Single(
                paths,
                path =>
                    path.PlanetClasses.Contains(
                        "Rocky body"));


        Assert.Equal(
            new[]
            {
                "Water",
                "WaterRich"
            },
            rocky.AtmosphereTypes);


        ExobiologyNumericConstraint rockyGravity =
            Assert.IsType<ExobiologyNumericConstraint>(
                rocky.SurfaceGravityG);

        Assert.Equal(
            0.27,
            rockyGravity.Maximum);

        Assert.False(
            rockyGravity.MaximumInclusive);


        ExobiologyOccurrenceConditionSet hmc =
            Assert.Single(
                paths,
                path =>
                    path.PlanetClasses.Contains(
                        "High metal content body"));


        Assert.Equal(
            new[]
            {
                "Water"
            },
            hmc.AtmosphereTypes);


        ExobiologyNumericConstraint hmcGravity =
            Assert.IsType<ExobiologyNumericConstraint>(
                hmc.SurfaceGravityG);

        Assert.Equal(
            0.27,
            hmcGravity.Maximum);

        Assert.False(
            hmcGravity.MaximumInclusive);


        Assert.Equal(
            "Deep Space Network + Canonn Research",
            hmc.ProvenanceSource);

        Assert.Equal(
            "DSN researched 2026-08-12; Canonn data 30 Sep 3311",
            hmc.ProvenanceVersionOrDate);


        Assert.Equal(
            ExobiologyOccurrenceCoverage.Partial,
            rule.Coverage);
    }


    [Fact]
    public void Virgam_HmcWaterBelowConservativeGravity_IsEligible()
    {
        ExobiologyOccurrenceMatch result =
            Match(
                planetClass:
                    "High metal content body",
                atmosphereType:
                    "Water",
                gravityG:
                    0.20);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            result.Status);

        Assert.Empty(
            result.MissingFacts);
    }


    [Fact]
    public void Virgam_HmcWaterRich_RemainsUnsupportedNotDisproven()
    {
        ExobiologyOccurrenceMatch result =
            Match(
                planetClass:
                    "High metal content body",
                atmosphereType:
                    "WaterRich",
                gravityG:
                    0.20);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            result.Status);

        Assert.Empty(
            result.MissingFacts);
    }


    [Fact]
    public void Virgam_RockyWater_RemainsEligible()
    {
        ExobiologyOccurrenceMatch result =
            Match(
                planetClass:
                    "Rocky body",
                atmosphereType:
                    "Water",
                gravityG:
                    0.20);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            result.Status);

        Assert.Empty(
            result.MissingFacts);
    }


    [Fact]
    public void Virgam_HmcWater_AtPointTwoSevenG_IsUnsupportedNotDisproven()
    {
        ExobiologyOccurrenceMatch result =
            Match(
                planetClass:
                    "High metal content body",
                atmosphereType:
                    "Water",
                gravityG:
                    0.27);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            result.Status);

        Assert.Empty(
            result.MissingFacts);
    }


    [Fact]
    public void Virgam_HmcWater_AboveConservativeGravity_RemainsUnsupportedNotDisproven()
    {
        ExobiologyOccurrenceMatch result =
            Match(
                planetClass:
                    "High metal content body",
                atmosphereType:
                    "Water",
                gravityG:
                    0.28);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            result.Status);

        Assert.Empty(
            result.MissingFacts);
    }


    private static ExobiologyOccurrenceRule Rule()
    {
        return Assert.Single(
            ExobiologyOccurrenceCatalogue.All,
            rule =>
                rule.SpeciesName ==
                    "Tussock Virgam");
    }


    private static ExobiologyOccurrenceMatch Match(
        string planetClass,
        string atmosphereType,
        double gravityG)
    {
        BodyEnvironmentFacts body =
            new BodyEnvironmentFacts(
                Key:
                    new BodyEnvironmentKey(
                        TestSystemAddress,
                        20),
                BodyName:
                    "CODEX-03 Tussock Virgam synthetic body",
                PlanetClass:
                    planetClass,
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
                    160.0,
                SurfaceGravity:
                    9.80665 * gravityG,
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
                        "2026-08-18T21:40:00Z"));


        return Assert.Single(
            ExobiologyOccurrenceCatalogue.Evaluate(
                body,
                ExobiologyGenus.Tussock),
            match =>
                match.Rule.SpeciesName ==
                    "Tussock Virgam");
    }
}