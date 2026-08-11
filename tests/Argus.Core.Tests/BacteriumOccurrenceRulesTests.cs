using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;

public sealed class BacteriumOccurrenceRulesTests
{
    [Fact]
    public void CatalogueOwnsAllThirteenKnownBacteriumSpecies()
    {
        ExobiologyOccurrenceRule[] rules =
            ExobiologyOccurrenceCatalogue.All
                .Where(
                    rule =>
                        rule.Genus ==
                        ExobiologyGenus.Bacterium)
                .OrderBy(
                    rule =>
                        rule.SpeciesId,
                    StringComparer.Ordinal)
                .ToArray();


        Assert.Equal(
            13,
            rules.Length);


        Assert.Equal(
            new[]
            {
                "Bacterium Aurasus",
                "Bacterium Nebulus",
                "Bacterium Scopulum",
                "Bacterium Acies",
                "Bacterium Vesicula",
                "Bacterium Alcyoneum",
                "Bacterium Tela",
                "Bacterium Informem",
                "Bacterium Volu",
                "Bacterium Bullaris",
                "Bacterium Omentum",
                "Bacterium Cerbrus",
                "Bacterium Verrata"
            },
            rules.Select(
                    rule =>
                        rule.SpeciesName)
                .ToArray());
    }


    [Fact]
    public void PlanetA_BacteriumSupportNarrowsToAlcyoneum()
    {
        IReadOnlyList<ExobiologyOccurrenceMatch> matches =
            ExobiologyOccurrenceCatalogue.Evaluate(
                PlanetA(),
                ExobiologyGenus.Bacterium);


        Assert.Equal(
            13,
            matches.Count);


        ExobiologyOccurrenceMatch[] supported =
            matches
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


        ExobiologyOccurrenceMatch alcyoneum =
            Assert.Single(
                supported);


        Assert.Equal(
            "Bacterium Alcyoneum",
            alcyoneum.Rule.SpeciesName);

        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            alcyoneum.Status);
    }


    [Fact]
    public void BacteriumCoverage_RemainsExplicitlyPartial()
    {
        ExobiologyOccurrenceRule[] rules =
            ExobiologyOccurrenceCatalogue.All
                .Where(
                    rule =>
                        rule.Genus ==
                        ExobiologyGenus.Bacterium)
                .ToArray();


        Assert.Equal(
            13,
            rules.Length);


        Assert.All(
            rules,
            rule =>
                Assert.Equal(
                    ExobiologyOccurrenceCoverage.Partial,
                    rule.Coverage));


        Assert.False(
            ExobiologyOccurrenceCatalogue.IsGenusCoverageComplete(
                ExobiologyGenus.Bacterium));
    }


    [Fact]
    public void EveryBacteriumRule_JoinsTrustedValueCatalogue()
    {
        foreach (
            ExobiologyOccurrenceRule rule in
            ExobiologyOccurrenceCatalogue.All.Where(
                rule =>
                    rule.Genus ==
                    ExobiologyGenus.Bacterium))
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


    [Fact]
    public void PlanetA_TelaKnownMismatch_IsNotSupportedCandidateEvidence()
    {
        ExobiologyOccurrenceMatch tela =
            Assert.Single(
                ExobiologyOccurrenceCatalogue.Evaluate(
                    PlanetA(),
                    ExobiologyGenus.Bacterium),
                match =>
                    match.Rule.SpeciesName ==
                    "Bacterium Tela");


        // Planet A has authoritative Volcanism="".
        //
        // Tela's represented occurrence path therefore definitely does not
        // match.
        //
        // Because the rule remains Partial, ARGUS still does NOT conclude
        // Tela is impossible. The result is Indeterminate with no missing
        // Frontier facts: unsupported, but not disproven.

        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            tela.Status);

        Assert.Empty(
            tela.MissingFacts);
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
