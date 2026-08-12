using Argus.Core;

namespace Argus.Core.Tests;

public sealed class ExobiologyOccurrenceCatalogueTests
{
    [Fact]
    public void PlanetA_ReturnsExpectedEligibleOccurrenceCandidates()
    {
        IReadOnlyList<ExobiologyOccurrenceMatch> results =
            ExobiologyOccurrenceCatalogue.Evaluate(
                PlanetA());


        string[] eligible =
            results
                .Where(
                    result =>
                        result.Status ==
                        ExobiologyOccurrenceMatchStatus.Eligible)
                .Select(
                    result =>
                        result.Rule.SpeciesName)
                .ToArray();


        Assert.Equal(
            new[]
            {
                "Bacterium Alcyoneum",
                "Fungoida Setisis",
                "Osseus Spiralis",
                "Stratum Paleas",
                "Stratum Laminamus",
                "Tussock Catena",
                "Tussock Cultro",
                "Tussock Divisa"
            },
            eligible);
    }


    [Fact]
    public void KnownAtmosphereMismatch_InPartialKnowledgeRemainsIndeterminate()
    {
        BodyEnvironmentFacts body =
            PlanetA() with
            {
                Atmosphere =
                    "thin hydrogen atmosphere",
                AtmosphereType =
                    "Hydrogen"
            };


        IReadOnlyList<ExobiologyOccurrenceMatch> results =
            ExobiologyOccurrenceCatalogue.Evaluate(
                body);


        Assert.All(
            results,
            result =>
                Assert.Equal(
                    ExobiologyOccurrenceMatchStatus.Indeterminate,
                    result.Status));
    }


    [Fact]
    public void MissingRequiredTemperature_LeavesTemperatureDependentSpeciesIndeterminate()
    {
        BodyEnvironmentFacts body =
            PlanetA() with
            {
                SurfaceTemperature =
                    null
            };


        IReadOnlyList<ExobiologyOccurrenceMatch> results =
            ExobiologyOccurrenceCatalogue.Evaluate(
                body);


        ExobiologyOccurrenceMatch paleas =
            Assert.Single(
                results,
                result =>
                    result.Rule.SpeciesName ==
                    "Stratum Paleas");


        ExobiologyOccurrenceMatch laminamus =
            Assert.Single(
                results,
                result =>
                    result.Rule.SpeciesName ==
                    "Stratum Laminamus");


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            paleas.Status);

        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            laminamus.Status);

        Assert.Contains(
            nameof(
                BodyEnvironmentFacts.SurfaceTemperature),
            paleas.MissingFacts);
    }


    [Fact]
    public void KnownTemperatureAtBoundary_InPartialKnowledgeRemainsIndeterminate()
    {
        BodyEnvironmentFacts body =
            PlanetA() with
            {
                SurfaceTemperature =
                    165.0
            };


        IReadOnlyList<ExobiologyOccurrenceMatch> results =
            ExobiologyOccurrenceCatalogue.Evaluate(
                body,
                ExobiologyGenus.Stratum);


        ExobiologyOccurrenceMatch paleas =
            Assert.Single(
                results,
                result =>
                    result.Rule.SpeciesName ==
                    "Stratum Paleas");


        ExobiologyOccurrenceMatch laminamus =
            Assert.Single(
                results,
                result =>
                    result.Rule.SpeciesName ==
                    "Stratum Laminamus");


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            paleas.Status);

        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            laminamus.Status);
    }


    [Fact]
    public void KnownGravityAboveRuleLimit_InPartialKnowledgeRemainsIndeterminate()
    {
        BodyEnvironmentFacts body =
            PlanetA() with
            {
                SurfaceGravity =
                    3.0
            };


        IReadOnlyList<ExobiologyOccurrenceMatch> results =
            ExobiologyOccurrenceCatalogue.Evaluate(
                body);


        string[] indeterminate =
            results
                .Where(
                    result =>
                        result.Status ==
                        ExobiologyOccurrenceMatchStatus.Indeterminate)
                .Select(
                    result =>
                        result.Rule.SpeciesName)
                .ToArray();


        Assert.Contains(
            "Fungoida Setisis",
            indeterminate);

        Assert.Contains(
            "Osseus Spiralis",
            indeterminate);

        Assert.Contains(
            "Tussock Catena",
            indeterminate);

        Assert.Contains(
            "Tussock Cultro",
            indeterminate);

        Assert.Contains(
            "Tussock Divisa",
            indeterminate);
    }


    [Fact]
    public void GenusFilter_ReturnsOnlyRequestedGenus()
    {
        IReadOnlyList<ExobiologyOccurrenceMatch> results =
            ExobiologyOccurrenceCatalogue.Evaluate(
                PlanetA(),
                ExobiologyGenus.Tussock);


        Assert.Equal(
            15,
            results.Count);


        Assert.All(
            results,
            result =>
                Assert.Equal(
                    ExobiologyGenus.Tussock,
                    result.Rule.Genus));


        string[] eligible =
            results
                .Where(
                    result =>
                        result.Status ==
                        ExobiologyOccurrenceMatchStatus.Eligible)
                .Select(
                    result =>
                        result.Rule.SpeciesName)
                .OrderBy(
                    name =>
                        name,
                    StringComparer.Ordinal)
                .ToArray();


        Assert.Equal(
            new[]
            {
                "Tussock Catena",
                "Tussock Cultro",
                "Tussock Divisa"
            },
            eligible);
    }


    [Fact]
    public void BacteriumAlcyoneum_UsesExplicitConditionSetAndPreservesPlanetAMatch()
    {
        ExobiologyOccurrenceMatch result =
            Assert.Single(
                ExobiologyOccurrenceCatalogue.Evaluate(
                    PlanetA(),
                    ExobiologyGenus.Bacterium),
                match =>
                    match.Rule.SpeciesName ==
                    "Bacterium Alcyoneum");


        Assert.Equal(
            "Bacterium Alcyoneum",
            result.Rule.SpeciesName);


        IReadOnlyList<ExobiologyOccurrenceConditionSet> conditionSets =
            Assert.IsAssignableFrom<IReadOnlyList<ExobiologyOccurrenceConditionSet>>(
                result.Rule.ConditionSets);


        ExobiologyOccurrenceConditionSet condition =
            Assert.Single(
                conditionSets);


        Assert.Equal(
            new[]
            {
                "Ammonia"
            },
            condition.AtmosphereTypes);


        Assert.Equal(
            new[]
            {
                "Rocky body",
                "High metal content body"
            },
            condition.PlanetClasses);


        Assert.Equal(
            ExobiologyOccurrenceCoverage.Partial,
            result.Rule.Coverage);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            result.Status);
    }


    [Fact]
    public void InitialOccurrenceSlice_IsExplicitlyPartialKnowledge()
    {
        Assert.All(
            ExobiologyOccurrenceCatalogue.All,
            rule =>
                Assert.Equal(
                    ExobiologyOccurrenceCoverage.Partial,
                    rule.Coverage));
    }


    [Fact]
    public void EveryOccurrenceRule_MapsToSameNamedValueCatalogueEntry()
    {
        foreach (ExobiologyOccurrenceRule rule in
                 ExobiologyOccurrenceCatalogue.All)
        {
            ExobiologyValueEntry valueEntry =
                Assert.IsType<ExobiologyValueEntry>(
                    ExobiologyValueCatalogue.Find(
                        rule.SpeciesId));


            Assert.Equal(
                rule.SpeciesName,
                valueEntry.SpeciesName);
        }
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
