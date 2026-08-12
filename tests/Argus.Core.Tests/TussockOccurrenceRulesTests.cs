using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;

public sealed class TussockOccurrenceRulesTests
{
    [Fact]
    public void CatalogueOwnsAllFifteenKnownTussockSpecies()
    {
        ExobiologyOccurrenceRule[] rules =
            Rules();


        Assert.Equal(
            15,
            rules.Length);


        Assert.Equal(
            new[]
            {
                "Tussock Pennata",
                "Tussock Ventusa",
                "Tussock Ignis",
                "Tussock Cultro",
                "Tussock Catena",
                "Tussock Pennatis",
                "Tussock Serrati",
                "Tussock Albata",
                "Tussock Propagito",
                "Tussock Divisa",
                "Tussock Caputus",
                "Tussock Triticum",
                "Tussock Stigmasis",
                "Tussock Virgam",
                "Tussock Capillum"
            },
            rules.Select(
                    rule =>
                        rule.SpeciesName)
                .ToArray());
    }


    [Fact]
    public void PlanetA_TussockSupportRemainsCatenaCultroAndDivisa()
    {
        string[] supported =
            Supported(
                    ExobiologyOccurrenceCatalogue.Evaluate(
                        PlanetA(),
                        ExobiologyGenus.Tussock))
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
                "Tussock Catena",
                "Tussock Cultro",
                "Tussock Divisa"
            },
            supported);
    }


    [Fact]
    public void CarbonDioxideMidBand_SupportsPennatisPropagitoAndSerrati()
    {
        BodyEnvironmentFacts body =
            PlanetA() with
            {
                Atmosphere =
                    "thin carbon dioxide atmosphere",
                AtmosphereType =
                    "CarbonDioxide",
                SurfaceTemperature =
                    172.0
            };


        string[] supported =
            Supported(
                    ExobiologyOccurrenceCatalogue.Evaluate(
                        body,
                        ExobiologyGenus.Tussock))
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
                "Tussock Pennatis",
                "Tussock Propagito",
                "Tussock Serrati"
            },
            supported);
    }


    [Fact]
    public void Capillum_UsesAlternativeArgonAndMethanePaths()
    {
        ExobiologyOccurrenceMatch argon =
            Match(
                PlanetA() with
                {
                    Atmosphere =
                        "thin argon atmosphere",
                    AtmosphereType =
                        "Argon",
                    SurfaceTemperature =
                        100.0
                },
                "Tussock Capillum");


        ExobiologyOccurrenceMatch methane =
            Match(
                PlanetA() with
                {
                    Atmosphere =
                        "thin methane atmosphere",
                    AtmosphereType =
                        "Methane",
                    SurfaceTemperature =
                        100.0
                },
                "Tussock Capillum");


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            argon.Status);

        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            methane.Status);
    }


    [Fact]
    public void WaterAndSulphurDioxidePathsSupportVirgamAndStigmasis()
    {
        ExobiologyOccurrenceMatch virgam =
            Match(
                PlanetA() with
                {
                    Atmosphere =
                        "thin water atmosphere",
                    AtmosphereType =
                        "Water"
                },
                "Tussock Virgam");


        ExobiologyOccurrenceMatch stigmasis =
            Match(
                PlanetA() with
                {
                    Atmosphere =
                        "thin sulphur dioxide atmosphere",
                    AtmosphereType =
                        "SulphurDioxide"
                },
                "Tussock Stigmasis");


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            virgam.Status);

        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            stigmasis.Status);
    }


    [Fact]
    public void ExactPointTwoSevenG_IsUnsupportedButNotDisproven()
    {
        BodyEnvironmentFacts body =
            PlanetA() with
            {
                // Frontier stores gravity in metres per second squared.
                //
                // Exactly 0.27 g, while this specialist shelf represents
                // the source condition as strictly below 0.27 g.

                SurfaceGravity =
                    0.27 * 9.80665
            };


        ExobiologyOccurrenceMatch cultro =
            Match(
                body,
                "Tussock Cultro");


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            cultro.Status);

        Assert.Empty(
            cultro.MissingFacts);
    }


    [Fact]
    public void PlanetA_WithResolvedRegion_NarrowsSupportedTussockToCultro()
    {
        var context =
            new ExobiologyOccurrenceContext(
                Body:
                    PlanetA(),
                GalacticRegion:
                    new GalacticRegion(
                        SystemAddress:
                            84256101090,
                        RegionId:
                            18,
                        RegionName:
                            "Inner Orion Spur"));


        IReadOnlyList<ExobiologyOccurrenceMatch> matches =
            ExobiologyOccurrenceCatalogue.Evaluate(
                context,
                ExobiologyGenus.Tussock);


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
                "Tussock Cultro"
            },
            supported);


        ExobiologyOccurrenceMatch catena =
            Assert.Single(
                matches,
                match =>
                    match.Rule.SpeciesName ==
                    "Tussock Catena");


        ExobiologyOccurrenceMatch cultro =
            Assert.Single(
                matches,
                match =>
                    match.Rule.SpeciesName ==
                    "Tussock Cultro");


        ExobiologyOccurrenceMatch divisa =
            Assert.Single(
                matches,
                match =>
                    match.Rule.SpeciesName ==
                    "Tussock Divisa");


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            catena.Status);

        Assert.Empty(
            catena.MissingFacts);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            cultro.Status);

        Assert.Empty(
            cultro.MissingFacts);


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            divisa.Status);

        Assert.Empty(
            divisa.MissingFacts);
    }


    [Fact]
    public void Catena_RepresentedScutumCentaurusRegionPathCanMatch()
    {
        var context =
            new ExobiologyOccurrenceContext(
                Body:
                    PlanetA(),
                GalacticRegion:
                    new GalacticRegion(
                        SystemAddress:
                            84256101090,
                        RegionId:
                            9,
                        RegionName:
                            "Inner Scutum-Centaurus Arm"));


        ExobiologyOccurrenceMatch catena =
            Assert.Single(
                ExobiologyOccurrenceCatalogue.Evaluate(
                    context,
                    ExobiologyGenus.Tussock),
                match =>
                    match.Rule.SpeciesName ==
                    "Tussock Catena");


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            catena.Status);
    }


    [Fact]
    public void Divisa_RepresentedPerseusRegionPathCanMatch()
    {
        var context =
            new ExobiologyOccurrenceContext(
                Body:
                    PlanetA(),
                GalacticRegion:
                    new GalacticRegion(
                        SystemAddress:
                            84256101090,
                        RegionId:
                            30,
                        RegionName:
                            "Perseus Arm"));


        ExobiologyOccurrenceMatch divisa =
            Assert.Single(
                ExobiologyOccurrenceCatalogue.Evaluate(
                    context,
                    ExobiologyGenus.Tussock),
                match =>
                    match.Rule.SpeciesName ==
                    "Tussock Divisa");


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            divisa.Status);
    }

    [Fact]
    public void TussockCoverage_RemainsExplicitlyPartial()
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
                ExobiologyGenus.Tussock));
    }


    [Fact]
    public void EveryTussockRule_JoinsTrustedValueCatalogue()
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
                    ExobiologyGenus.Tussock)
            .OrderBy(
                rule =>
                    rule.SpeciesId,
                StringComparer.Ordinal)
            .ToArray();
    }


    private static ExobiologyOccurrenceMatch Match(
        BodyEnvironmentFacts body,
        string speciesName)
    {
        return Assert.Single(
            ExobiologyOccurrenceCatalogue.Evaluate(
                body,
                ExobiologyGenus.Tussock),
            match =>
                match.Rule.SpeciesName ==
                speciesName);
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
