using Argus.Core;
using Argus.Core.Cognition.Understanding;
using Xunit;

namespace Argus.Core.Tests.Cognition.Understanding;

public sealed class Codex06DssNarrowingRegressionTests
{
    private const long TestSystemAddress =
        990000006006;

    private const int TestBodyId =
        6;


    private readonly DssBiologicalOpportunityResolver _resolver =
        new();


    [Fact]
    public void DssConfirmedBacterium_EqualsEnvironmentSupportedBacteriumSubset()
    {
        BodyEnvironmentKnowledge knowledge =
            AmmoniaKnowledge();


        BodyEnvironmentFacts body =
            Assert.IsType<BodyEnvironmentFacts>(
                knowledge.Find(
                    TestSystemAddress,
                    TestBodyId));


        string[] beforeDss =
            ExobiologyOccurrenceCatalogue
                .Evaluate(
                    body,
                    ExobiologyGenus.Bacterium)
                .Where(
                    match =>
                        match.Status ==
                            ExobiologyOccurrenceMatchStatus.Eligible ||
                        (
                            match.Status ==
                                ExobiologyOccurrenceMatchStatus.Indeterminate &&
                            match.MissingFacts.Count > 0
                        ))
                .Select(
                    match =>
                        match.Rule.SpeciesName)
                .OrderBy(
                    name =>
                        name,
                    StringComparer.Ordinal)
                .ToArray();


        DssBiologicalOpportunityUnderstanding result =
            Assert.IsType<DssBiologicalOpportunityUnderstanding>(
                _resolver.Resolve(
                    Update(
                        "Bacterium",
                        ExobiologyGenus.Bacterium),
                    knowledge));


        BiologicalOpportunityGenusUnderstanding genus =
            Assert.Single(
                result.Genuses);


        string[] afterDss =
            genus.KnownCandidates
                .Select(
                    candidate =>
                        candidate.SpeciesName)
                .OrderBy(
                    name =>
                        name,
                    StringComparer.Ordinal)
                .ToArray();


        Assert.Equal(
            beforeDss,
            afterDss);
    }


    [Fact]
    public void DssConfirmedGenus_DoesNotImportCandidatesFromOtherGenera()
    {
        DssBiologicalOpportunityUnderstanding result =
            Assert.IsType<DssBiologicalOpportunityUnderstanding>(
                _resolver.Resolve(
                    Update(
                        "Bacterium",
                        ExobiologyGenus.Bacterium),
                    AmmoniaKnowledge()));


        BiologicalOpportunityGenusUnderstanding genus =
            Assert.Single(
                result.Genuses);


        Assert.NotEmpty(
            genus.KnownCandidates);


        Assert.All(
            genus.KnownCandidates,
            candidate =>
                Assert.Equal(
                    ExobiologyGenus.Bacterium,
                    candidate.Genus));
    }


    [Fact]
    public void DssKnownMismatchUnderPartialCoverage_DoesNotManufactureCandidateOrConflict()
    {
        DssBiologicalOpportunityUnderstanding result =
            Assert.IsType<DssBiologicalOpportunityUnderstanding>(
                _resolver.Resolve(
                    Update(
                        "Bacterium",
                        ExobiologyGenus.Bacterium),
                    HydrogenKnowledge()));


        BiologicalOpportunityGenusUnderstanding genus =
            Assert.Single(
                result.Genuses);


        Assert.Empty(
            genus.KnownCandidates);

        Assert.False(
            genus.SpecialistCoverageComplete);

        Assert.False(
            genus.HasKnowledgeConflict);

        Assert.Null(
            genus.MinimumCatalogueBaseValue);

        Assert.Null(
            genus.MaximumCatalogueBaseValue);

        Assert.False(
            result.IsBodyValueRangeBounded);

        Assert.False(
            result.HasKnowledgeConflict);
    }


    [Fact]
    public void DssMissingFrontierFact_PreservesIndeterminateConchaCandidate()
    {
        DssBiologicalOpportunityUnderstanding result =
            Assert.IsType<DssBiologicalOpportunityUnderstanding>(
                _resolver.Resolve(
                    Update(
                        "Concha",
                        ExobiologyGenus.Concha),
                    ConchaMissingTemperatureKnowledge()));


        BiologicalOpportunityGenusUnderstanding genus =
            Assert.Single(
                result.Genuses);


        BiologicalOpportunitySpeciesCandidate labiata =
            Assert.Single(
                genus.KnownCandidates,
                candidate =>
                    candidate.SpeciesName ==
                        "Concha Labiata");


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            labiata.MatchStatus);

        Assert.False(
            genus.SpecialistCoverageComplete);

        Assert.False(
            genus.HasKnowledgeConflict);

        Assert.False(
            result.IsBodyValueRangeBounded);
    }


    [Fact]
    public void DssPartialCoverage_WithTrustedCandidateValues_DoesNotInventBoundedBodyRange()
    {
        DssBiologicalOpportunityUnderstanding result =
            Assert.IsType<DssBiologicalOpportunityUnderstanding>(
                _resolver.Resolve(
                    Update(
                        "Bacterium",
                        ExobiologyGenus.Bacterium),
                    AmmoniaKnowledge()));


        BiologicalOpportunityGenusUnderstanding genus =
            Assert.Single(
                result.Genuses);


        Assert.NotEmpty(
            genus.KnownCandidates);


        Assert.All(
            genus.KnownCandidates,
            candidate =>
                Assert.True(
                    candidate.CatalogueBaseValue.HasValue));


        Assert.False(
            genus.SpecialistCoverageComplete);

        Assert.Null(
            genus.MinimumCatalogueBaseValue);

        Assert.Null(
            genus.MaximumCatalogueBaseValue);

        Assert.False(
            result.IsBodyValueRangeBounded);

        Assert.Null(
            result.MinimumCatalogueBaseValue);

        Assert.Null(
            result.MaximumCatalogueBaseValue);
    }


    [Fact]
    public void DssPreservesEnvironmentalMatchStatusRatherThanUpgradingIt()
    {
        BodyEnvironmentKnowledge knowledge =
            AmmoniaKnowledge();


        BodyEnvironmentFacts body =
            Assert.IsType<BodyEnvironmentFacts>(
                knowledge.Find(
                    TestSystemAddress,
                    TestBodyId));


        ExobiologyOccurrenceMatch before =
            Assert.Single(
                ExobiologyOccurrenceCatalogue.Evaluate(
                    body,
                    ExobiologyGenus.Bacterium),
                match =>
                    match.Rule.SpeciesName ==
                        "Bacterium Alcyoneum");


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Eligible,
            before.Status);


        DssBiologicalOpportunityUnderstanding result =
            Assert.IsType<DssBiologicalOpportunityUnderstanding>(
                _resolver.Resolve(
                    Update(
                        "Bacterium",
                        ExobiologyGenus.Bacterium),
                    knowledge));


        BiologicalOpportunitySpeciesCandidate after =
            Assert.Single(
                Assert.Single(
                    result.Genuses)
                .KnownCandidates,
                candidate =>
                    candidate.SpeciesName ==
                        "Bacterium Alcyoneum");


        Assert.Equal(
            before.Status,
            after.MatchStatus);
    }


    [Fact]
    public void UnknownDssGenus_IsPreservedWithoutInventingSpecies()
    {
        DssBiologicalOpportunityUnderstanding result =
            Assert.IsType<DssBiologicalOpportunityUnderstanding>(
                _resolver.Resolve(
                    Update(
                        "Future Biology",
                        ExobiologyGenus.Unknown),
                    AmmoniaKnowledge()));


        BiologicalOpportunityGenusUnderstanding genus =
            Assert.Single(
                result.Genuses);


        Assert.Equal(
            ExobiologyGenus.Unknown,
            genus.Genus);

        Assert.Equal(
            "Future Biology",
            genus.GenusName);

        Assert.Empty(
            genus.KnownCandidates);

        Assert.False(
            genus.SpecialistCoverageComplete);

        Assert.False(
            genus.HasKnowledgeConflict);

        Assert.False(
            result.IsBodyValueRangeBounded);
    }


    private static BiologicalSurveyUpdateUnderstanding Update(
        string genusName,
        ExobiologyGenus genus)
    {
        return new BiologicalSurveyUpdateUnderstanding(
            Kind:
                BiologicalSurveyUpdateKind.SurveyedGenusesConfirmed,
            BodyKey:
                new BodyBiologyKey(
                    TestSystemAddress,
                    TestBodyId),
            BodyName:
                "CODEX-06 DSS narrowing synthetic body",
            BiologicalSignalCount:
                1,
            SurveyedGenuses:
                new[]
                {
                    new SurveyedBiologicalGenus(
                        GenusId:
                            "ARGUS-CODEX06-TEST-GENUS",
                        Genus:
                            genusName,
                        GenusType:
                            genus)
                });
    }


    private static BodyEnvironmentKnowledge AmmoniaKnowledge()
    {
        var knowledge =
            new BodyEnvironmentKnowledge();


        knowledge.Observe(
            new[]
            {
                """
                {
                    "timestamp":"2026-08-22T03:35:00Z",
                    "event":"Scan",
                    "BodyName":"CODEX-06 Ammonia Body",
                    "BodyID":6,
                    "SystemAddress":990000006006,
                    "PlanetClass":"Rocky body",
                    "Atmosphere":"thin ammonia atmosphere",
                    "AtmosphereType":"Ammonia",
                    "AtmosphereComposition":[
                        {
                            "Name":"Ammonia",
                            "Percent":100.0
                        }
                    ],
                    "Volcanism":"",
                    "SurfaceTemperature":166.831711,
                    "SurfaceGravity":1.279993,
                    "SurfacePressure":105.508911,
                    "Landable":true,
                    "MassEM":0.003897,
                    "Radius":1101564.25
                }
                """
            });


        return knowledge;
    }


    private static BodyEnvironmentKnowledge HydrogenKnowledge()
    {
        var knowledge =
            new BodyEnvironmentKnowledge();


        knowledge.Observe(
            new[]
            {
                """
                {
                    "timestamp":"2026-08-22T03:36:00Z",
                    "event":"Scan",
                    "BodyName":"CODEX-06 Hydrogen Body",
                    "BodyID":6,
                    "SystemAddress":990000006006,
                    "PlanetClass":"Rocky body",
                    "Atmosphere":"thin hydrogen atmosphere",
                    "AtmosphereType":"Hydrogen",
                    "AtmosphereComposition":[
                        {
                            "Name":"Hydrogen",
                            "Percent":100.0
                        }
                    ],
                    "Volcanism":"",
                    "SurfaceTemperature":166.0,
                    "SurfaceGravity":1.20,
                    "SurfacePressure":100.0,
                    "Landable":true,
                    "MassEM":0.01,
                    "Radius":1200000.0
                }
                """
            });


        return knowledge;
    }


    private static BodyEnvironmentKnowledge ConchaMissingTemperatureKnowledge()
    {
        var knowledge =
            new BodyEnvironmentKnowledge();


        knowledge.Observe(
            new[]
            {
                """
                {
                    "timestamp":"2026-08-22T03:37:00Z",
                    "event":"Scan",
                    "BodyName":"CODEX-06 Concha Body",
                    "BodyID":6,
                    "SystemAddress":990000006006,
                    "PlanetClass":"Rocky body",
                    "Atmosphere":"thin carbon dioxide atmosphere",
                    "AtmosphereType":"CarbonDioxide",
                    "AtmosphereComposition":[
                        {
                            "Name":"CarbonDioxide",
                            "Percent":100.0
                        }
                    ],
                    "Volcanism":"",
                    "SurfaceGravity":1.50,
                    "SurfacePressure":100.0,
                    "Landable":true,
                    "MassEM":0.01,
                    "Radius":1200000.0
                }
                """
            });


        return knowledge;
    }
}