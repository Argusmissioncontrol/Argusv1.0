using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;


public sealed class TussockCapillumOccurrenceRulesTests
{
    private const long TestSystemAddress =
        990000000015;


    [Fact]
    public void Capillum_CarriesSeparateSourcedRockyIcePath()
    {
        ExobiologyOccurrenceRule rule =
            Rule();


        IReadOnlyList<ExobiologyOccurrenceConditionSet> paths =
            Assert.IsAssignableFrom<
                IReadOnlyList<ExobiologyOccurrenceConditionSet>>(
                    rule.ConditionSets);


        Assert.Equal(
            3,
            paths.Count);


        ExobiologyOccurrenceConditionSet rockyArgon =
            Assert.Single(
                paths,
                path =>
                    path.PlanetClasses.Contains(
                        "Rocky body") &&
                    path.AtmosphereTypes.Contains(
                        "Argon"));


        Assert.Equal(
            new[]
            {
                "Argon",
                "ArgonRich"
            },
            rockyArgon.AtmosphereTypes);


        ExobiologyNumericConstraint rockyArgonGravity =
            Assert.IsType<ExobiologyNumericConstraint>(
                rockyArgon.SurfaceGravityG);

        Assert.Equal(
            0.27,
            rockyArgonGravity.Maximum);

        Assert.False(
            rockyArgonGravity.MaximumInclusive);

        Assert.Equal(
            "Deep Space Network",
            rockyArgon.ProvenanceSource);


        ExobiologyOccurrenceConditionSet rockyMethane =
            Assert.Single(
                paths,
                path =>
                    path.PlanetClasses.Contains(
                        "Rocky body") &&
                    path.AtmosphereTypes.Contains(
                        "Methane"));


        Assert.Equal(
            new[]
            {
                "Methane",
                "MethaneRich"
            },
            rockyMethane.AtmosphereTypes);


        ExobiologyNumericConstraint rockyMethaneGravity =
            Assert.IsType<ExobiologyNumericConstraint>(
                rockyMethane.SurfaceGravityG);

        Assert.Equal(
            0.27,
            rockyMethaneGravity.Maximum);

        Assert.False(
            rockyMethaneGravity.MaximumInclusive);

        Assert.Equal(
            "Deep Space Network",
            rockyMethane.ProvenanceSource);


        ExobiologyOccurrenceConditionSet rockyIce =
            Assert.Single(
                paths,
                path =>
                    path.PlanetClasses.Contains(
                        "Rocky ice body"));


        Assert.Equal(
            new[]
            {
                "Argon",
                "Methane"
            },
            rockyIce.AtmosphereTypes);


        Assert.Equal(
            new[]
            {
                "Rocky ice body"
            },
            rockyIce.PlanetClasses);


        // Gravity is deliberately NOT encoded on the new empirical path.
        //
        // Canonn records Capillum near ~0.28 g while DSN's represented
        // Tussock ceiling is 0.27 g. Neither number is promoted here into
        // a universal replacement boundary.

        Assert.Null(
            rockyIce.SurfaceGravityG);


        Assert.Equal(
            "Canonn Research",
            rockyIce.ProvenanceSource);

        Assert.Equal(
            "data through 30 Sep 3311",
            rockyIce.ProvenanceVersionOrDate);

        Assert.Contains(
            "gravity",
            rockyIce.ProvenanceNotes,
            StringComparison.OrdinalIgnoreCase);

        Assert.Contains(
            "0.28",
            rockyIce.ProvenanceNotes,
            StringComparison.OrdinalIgnoreCase);


        Assert.Equal(
            ExobiologyOccurrenceCoverage.Partial,
            rule.Coverage);
    }


    [Theory]
    [InlineData("Argon", 0.20)]
    [InlineData("Methane", 0.28)]
    public void Capillum_RockyIceRecordedAtmospheres_AreSupported(
        string atmosphereType,
        double gravityG)
    {
        ExobiologyOccurrenceMatch result =
            Match(
                planetClass:
                    "Rocky ice body",
                atmosphereType:
                    atmosphereType,
                gravityG:
                    gravityG);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            result.Status);

        Assert.Empty(
            result.MissingFacts);
    }


    [Fact]
    public void Capillum_RockyIceArgonRich_RemainsUnsupportedNotDisproven()
    {
        ExobiologyOccurrenceMatch result =
            Match(
                planetClass:
                    "Rocky ice body",
                atmosphereType:
                    "ArgonRich",
                gravityG:
                    0.20);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            result.Status);

        Assert.Empty(
            result.MissingFacts);
    }


    [Fact]
    public void Capillum_RockyArgonRich_RemainsEligible()
    {
        ExobiologyOccurrenceMatch result =
            Match(
                planetClass:
                    "Rocky body",
                atmosphereType:
                    "ArgonRich",
                gravityG:
                    0.20);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            result.Status);

        Assert.Empty(
            result.MissingFacts);
    }


    [Fact]
    public void Capillum_RockyArgon_AtPointTwoSevenG_RemainsUnsupportedNotDisproven()
    {
        ExobiologyOccurrenceMatch result =
            Match(
                planetClass:
                    "Rocky body",
                atmosphereType:
                    "Argon",
                gravityG:
                    0.27);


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
                    "Tussock Capillum");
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
                        21),
                BodyName:
                    "CODEX-03 Tussock Capillum synthetic body",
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
                    100.0,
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
                        "2026-08-18T21:50:00Z"));


        return Assert.Single(
            ExobiologyOccurrenceCatalogue.Evaluate(
                body,
                ExobiologyGenus.Tussock),
            match =>
                match.Rule.SpeciesName ==
                    "Tussock Capillum");
    }
}