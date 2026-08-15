using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;

public sealed class OsseusOccurrenceRulesTests
{
    [Fact]
    public void CatalogueOwnsAllSixKnownOsseusSpecies()
    {
        ExobiologyOccurrenceRule[] rules =
            Rules();


        Assert.Equal(
            6,
            rules.Length);


        Assert.Equal(
            new[]
            {
                "Osseus Fractus",
                "Osseus Discus",
                "Osseus Spiralis",
                "Osseus Pumice",
                "Osseus Cornibus",
                "Osseus Pellebantus"
            },
            rules.Select(
                    rule =>
                        rule.SpeciesName)
                .ToArray());
    }


    [Fact]
    public void PlanetA_OsseusSupportNarrowsToSpiralis()
    {
        IReadOnlyList<ExobiologyOccurrenceMatch> matches =
            ExobiologyOccurrenceCatalogue.Evaluate(
                PlanetA(),
                ExobiologyGenus.Osseus);


        Assert.Equal(
            6,
            matches.Count);


        ExobiologyOccurrenceMatch spiralis =
            Assert.Single(
                Supported(
                    matches));


        Assert.Equal(
            "Osseus Spiralis",
            spiralis.Rule.SpeciesName);

        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            spiralis.Status);
    }


    [Fact]
    public void Pumice_SupportsRepresentedRockyIceNitrogenPath()
    {
        BodyEnvironmentFacts body =
            PlanetA() with
            {
                PlanetClass =
                    "Rocky ice body",
                Atmosphere =
                    "thin nitrogen atmosphere",
                AtmosphereType =
                    "Nitrogen"
            };


        ExobiologyOccurrenceMatch pumice =
            Assert.Single(
                ExobiologyOccurrenceCatalogue.Evaluate(
                    body,
                    ExobiologyGenus.Osseus),
                match =>
                    match.Rule.SpeciesName ==
                    "Osseus Pumice");


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            pumice.Status);
    }


    [Fact]
    public void Spiralis_AboveRepresentedGravityCeiling_IsUnsupportedButNotDisproven()
    {
        BodyEnvironmentFacts body =
            PlanetA() with
            {
                // Frontier journal gravity is metres per second squared.
                //
                // 2.941995 m/s^2 = 0.30 g, above the represented 0.27 g
                // specialist ceiling.

                SurfaceGravity =
                    2.941995
            };


        ExobiologyOccurrenceMatch spiralis =
            Assert.Single(
                ExobiologyOccurrenceCatalogue.Evaluate(
                    body,
                    ExobiologyGenus.Osseus),
                match =>
                    match.Rule.SpeciesName ==
                    "Osseus Spiralis");


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            spiralis.Status);

        Assert.Empty(
            spiralis.MissingFacts);
    }


    [Fact]
    public void Cornibus_RepresentedPerseusFamilyRegionsCanMatch()
    {
        BodyEnvironmentFacts body =
            PlanetA() with
            {
                Atmosphere =
                    "thin carbon dioxide atmosphere",
                AtmosphereType =
                    "CarbonDioxide",
                SurfaceTemperature =
                    185.0
            };


        (int RegionId, string RegionName)[] representedRegions =
        {
            (
                1,
                "Galactic Centre"
            ),
            (
                3,
                "Ryker's Hope"
            ),
            (
                30,
                "Perseus Arm"
            )
        };


        foreach (
            (int regionId, string regionName) in
            representedRegions)
        {
            var context =
                new ExobiologyOccurrenceContext(
                    Body:
                        body,
                    GalacticRegion:
                        new GalacticRegion(
                            SystemAddress:
                                body.Key.SystemAddress,
                            RegionId:
                                regionId,
                            RegionName:
                                regionName));


            ExobiologyOccurrenceMatch cornibus =
                Assert.Single(
                    ExobiologyOccurrenceCatalogue.Evaluate(
                        context,
                        ExobiologyGenus.Osseus),
                    match =>
                        match.Rule.SpeciesName ==
                        "Osseus Cornibus");


            Assert.Equal(
                ExobiologyOccurrenceMatchStatus.Eligible,
                cornibus.Status);

            Assert.Empty(
                cornibus.MissingFacts);


            Assert.Equal(
                ExobiologyOccurrenceCoverage.Partial,
                cornibus.Rule.Coverage);

            Assert.Contains(
                "Canonn Research",
                cornibus.Rule.Source,
                StringComparison.Ordinal);
        }
    }


    [Fact]
    public void Cornibus_KnownInnerOrionSpur_IsUnsupportedButNotDisproven()
    {
        BodyEnvironmentFacts body =
            PlanetA() with
            {
                Atmosphere =
                    "thin carbon dioxide atmosphere",
                AtmosphereType =
                    "CarbonDioxide",
                SurfaceTemperature =
                    185.0
            };


        var context =
            new ExobiologyOccurrenceContext(
                Body:
                    body,
                GalacticRegion:
                    new GalacticRegion(
                        SystemAddress:
                            body.Key.SystemAddress,
                        RegionId:
                            18,
                        RegionName:
                            "Inner Orion Spur"));


        ExobiologyOccurrenceMatch cornibus =
            Assert.Single(
                ExobiologyOccurrenceCatalogue.Evaluate(
                    context,
                    ExobiologyGenus.Osseus),
                match =>
                    match.Rule.SpeciesName ==
                    "Osseus Cornibus");


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            cornibus.Status);

        Assert.Empty(
            cornibus.MissingFacts);

        Assert.Equal(
            ExobiologyOccurrenceCoverage.Partial,
            cornibus.Rule.Coverage);
    }

    [Fact]
    public void OsseusCoverage_RemainsExplicitlyPartial()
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
                ExobiologyGenus.Osseus));
    }


    [Fact]
    public void EveryOsseusRule_JoinsTrustedValueCatalogue()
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
                    ExobiologyGenus.Osseus)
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
