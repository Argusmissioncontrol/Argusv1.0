using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;

public sealed class StratumOccurrenceRulesTests
{
    [Fact]
    public void CatalogueOwnsAllEightKnownStratumSpecies()
    {
        ExobiologyOccurrenceRule[] rules =
            Rules();


        Assert.Equal(
            8,
            rules.Length);


        Assert.Equal(
            new[]
            {
                "Stratum Excutitus",
                "Stratum Paleas",
                "Stratum Laminamus",
                "Stratum Araneamus",
                "Stratum Limaxus",
                "Stratum Cucumisis",
                "Stratum Tectonicas",
                "Stratum Frigus"
            },
            rules.Select(
                    rule =>
                        rule.SpeciesName)
                .ToArray());
    }


    [Fact]
    public void PlanetA_StratumSupportRemainsPaleasAndLaminamus()
    {
        string[] supported =
            Supported(
                    ExobiologyOccurrenceCatalogue.Evaluate(
                        PlanetA(),
                        ExobiologyGenus.Stratum))
                .Select(
                    match =>
                        match.Rule.SpeciesName)
                .OrderBy(
                    name =>
                        name,
                    StringComparer.Ordinal)
                .ToArray();


        Assert.Equal(
            new[]
            {
                "Stratum Laminamus",
                "Stratum Paleas"
            },
            supported);
    }


    [Fact]
    public void Paleas_SupportsRepresentedWaterAlternative()
    {
        BodyEnvironmentFacts body =
            PlanetA() with
            {
                Atmosphere =
                    "thin water atmosphere",
                AtmosphereType =
                    "Water",
                SurfaceTemperature =
                    170.0
            };


        ExobiologyOccurrenceMatch paleas =
            Assert.Single(
                Supported(
                    ExobiologyOccurrenceCatalogue.Evaluate(
                        body,
                        ExobiologyGenus.Stratum)));


        Assert.Equal(
            "Stratum Paleas",
            paleas.Rule.SpeciesName);

        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            paleas.Status);
    }


    [Fact]
    public void CarbonDioxideLowBand_SupportsPaleasExcutitusAndLimaxus()
    {
        BodyEnvironmentFacts body =
            PlanetA() with
            {
                Atmosphere =
                    "thin carbon dioxide atmosphere",
                AtmosphereType =
                    "CarbonDioxide",
                SurfaceTemperature =
                    180.0
            };


        string[] supported =
            Supported(
                    ExobiologyOccurrenceCatalogue.Evaluate(
                        body,
                        ExobiologyGenus.Stratum))
                .Select(
                    match =>
                        match.Rule.SpeciesName)
                .OrderBy(
                    name =>
                        name,
                    StringComparer.Ordinal)
                .ToArray();


        Assert.Equal(
            new[]
            {
                "Stratum Excutitus",
                "Stratum Limaxus",
                "Stratum Paleas"
            },
            supported);
    }


    [Fact]
    public void Tectonicas_SupportsRepresentedHighMetalContentAmmoniaPath()
    {
        BodyEnvironmentFacts body =
            PlanetA() with
            {
                PlanetClass =
                    "High metal content body",
                SurfaceTemperature =
                    170.0
            };


        ExobiologyOccurrenceMatch tectonicas =
            Assert.Single(
                Supported(
                    ExobiologyOccurrenceCatalogue.Evaluate(
                        body,
                        ExobiologyGenus.Stratum)));


        Assert.Equal(
            "Stratum Tectonicas",
            tectonicas.Rule.SpeciesName);

        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            tectonicas.Status);
    }


    [Fact]
    public void StratumCoverage_RemainsExplicitlyPartial()
    {
        ExobiologyOccurrenceRule[] rules =
            Rules();


        Assert.All(
            rules,
            rule =>
                Assert.Equal(
                    ExobiologyOccurrenceCoverage.Partial,
                    rule.Coverage));


        Assert.False(
            ExobiologyOccurrenceCatalogue.IsGenusCoverageComplete(
                ExobiologyGenus.Stratum));
    }


    [Fact]
    public void EveryStratumRule_JoinsTrustedValueCatalogue()
    {
        foreach (
            ExobiologyOccurrenceRule rule in
            Rules())
        {
            ExobiologyValueEntry value =
                Assert.IsType<ExobiologyValueEntry>(
                    ExobiologyValueCatalogue.Find(
                        rule.SpeciesId));


            Assert.Equal(
                rule.SpeciesName,
                value.SpeciesName);
        }
    }


    private static ExobiologyOccurrenceRule[] Rules()
    {
        return ExobiologyOccurrenceCatalogue.All
            .Where(
                rule =>
                    rule.Genus ==
                    ExobiologyGenus.Stratum)
            .OrderBy(
                rule =>
                    rule.SpeciesId,
                StringComparer.Ordinal)
            .ToArray();
    }


    private static ExobiologyOccurrenceMatch[] Supported(
        IEnumerable<ExobiologyOccurrenceMatch> matches)
    {
        return matches
            .Where(
                match =>
                    match.Status ==
                        ExobiologyOccurrenceMatchStatus.Eligible ||
                    (
                        match.Status ==
                            ExobiologyOccurrenceMatchStatus.Indeterminate &&
                        match.MissingFacts.Count > 0
                    ))
            .ToArray();
    }


    private static BodyEnvironmentFacts PlanetA()
    {
        return new BodyEnvironmentFacts(
            Key:
                new BodyEnvironmentKey(
                    84256101090,
                    28),
            BodyName:
                "Wregoe LY-H c26-0 4 c",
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
                166.831711,
            SurfaceGravity:
                1.279993,
            SurfacePressure:
                105.508911,
            Landable:
                true,
            MassEM:
                0.003897,
            Radius:
                1101564.25,
            LatestObservedAtUtc:
                DateTimeOffset.Parse(
                    "2026-08-11T20:00:00Z"));
    }
}
