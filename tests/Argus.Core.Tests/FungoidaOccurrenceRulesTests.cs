using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;

public sealed class FungoidaOccurrenceRulesTests
{
    [Fact]
    public void CatalogueOwnsAllFourKnownFungoidaSpecies()
    {
        ExobiologyOccurrenceRule[] rules =
            Rules();


        Assert.Equal(
            4,
            rules.Length);


        Assert.Equal(
            new[]
            {
                "Fungoida Setisis",
                "Fungoida Stabitis",
                "Fungoida Bullarum",
                "Fungoida Gelata"
            },
            rules.Select(
                    rule =>
                        rule.SpeciesName)
                .ToArray());
    }


    [Fact]
    public void PlanetA_FungoidaSupportNarrowsToSetisis()
    {
        IReadOnlyList<ExobiologyOccurrenceMatch> matches =
            ExobiologyOccurrenceCatalogue.Evaluate(
                PlanetA(),
                ExobiologyGenus.Fungoida);


        Assert.Equal(
            4,
            matches.Count);


        ExobiologyOccurrenceMatch[] supported =
            Supported(
                matches);


        ExobiologyOccurrenceMatch setisis =
            Assert.Single(
                supported);


        Assert.Equal(
            "Fungoida Setisis",
            setisis.Rule.SpeciesName);

        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            setisis.Status);
    }


    [Fact]
    public void CarbonDioxideInsideWindow_SupportsGelataAndStabitis()
    {
        IReadOnlyList<ExobiologyOccurrenceMatch> matches =
            ExobiologyOccurrenceCatalogue.Evaluate(
                Body(
                    atmosphereType:
                        "CarbonDioxide",
                    temperatureK:
                        185.0),
                ExobiologyGenus.Fungoida);


        string[] supported =
            Supported(
                    matches)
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
                "Fungoida Gelata",
                "Fungoida Stabitis"
            },
            supported);
    }


    [Fact]
    public void CarbonDioxideOutsideWindow_IsUnsupportedButNotDisproven()
    {
        IReadOnlyList<ExobiologyOccurrenceMatch> matches =
            ExobiologyOccurrenceCatalogue.Evaluate(
                Body(
                    atmosphereType:
                        "CarbonDioxide",
                    temperatureK:
                        170.0),
                ExobiologyGenus.Fungoida);


        ExobiologyOccurrenceMatch[] carbonDioxideSpecies =
            matches
                .Where(
                    match =>
                        match.Rule.SpeciesName ==
                            "Fungoida Gelata" ||
                        match.Rule.SpeciesName ==
                            "Fungoida Stabitis")
                .ToArray();


        Assert.Equal(
            2,
            carbonDioxideSpecies.Length);


        Assert.All(
            carbonDioxideSpecies,
            match =>
            {
                Assert.Equal(
                    ExobiologyOccurrenceMatchStatus.Indeterminate,
                    match.Status);

                Assert.Empty(
                    match.MissingFacts);
            });


        Assert.Empty(
            Supported(
                carbonDioxideSpecies));
    }


    [Fact]
    public void FungoidaCoverage_RemainsExplicitlyPartial()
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
                ExobiologyGenus.Fungoida));
    }


    [Fact]
    public void EveryFungoidaRule_JoinsTrustedValueCatalogue()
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
                    ExobiologyGenus.Fungoida)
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
        return Body(
            atmosphereType:
                "Ammonia",
            temperatureK:
                166.831711);
    }


    private static BodyEnvironmentFacts Body(
        string atmosphereType,
        double temperatureK)
    {
        return new BodyEnvironmentFacts(
            Key:
                new BodyEnvironmentKey(
                    84256101090,
                    28),
            BodyName:
                "Synthetic Fungoida test body",
            PlanetClass:
                "Rocky body",
            Atmosphere:
                $"thin {atmosphereType} atmosphere",
            AtmosphereType:
                atmosphereType,
            AtmosphereComposition:
                null,
            Volcanism:
                string.Empty,
            SurfaceTemperature:
                temperatureK,

            // Frontier journal units: metres per second squared.
            // Roughly 0.13 g, below the represented 0.27 g maximum.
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
