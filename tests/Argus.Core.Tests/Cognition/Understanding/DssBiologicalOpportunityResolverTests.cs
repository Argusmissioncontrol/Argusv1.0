using Argus.Core;
using Argus.Core.Cognition.Understanding;
using Xunit;

namespace Argus.Core.Tests.Cognition.Understanding;

public sealed class DssBiologicalOpportunityResolverTests
{
    private readonly DssBiologicalOpportunityResolver _resolver =
        new();


    [Fact]
    public void NonDssSurveyUpdate_DoesNotProduceDssOpportunityUnderstanding()
    {
        var environment =
            PlanetAEnvironment();


        DssBiologicalOpportunityUnderstanding? result =
            _resolver.Resolve(
                PlanetAUpdate(
                    BiologicalSurveyUpdateKind
                        .BiologicalSignalsObserved),
                environment);


        Assert.Null(
            result);
    }


    [Fact]
    public void DssUpdateWithoutEnvironment_DoesNotInventOpportunityUnderstanding()
    {
        var environment =
            new BodyEnvironmentKnowledge();


        DssBiologicalOpportunityUnderstanding? result =
            _resolver.Resolve(
                PlanetAUpdate(
                    BiologicalSurveyUpdateKind
                        .SurveyedGenusesConfirmed),
                environment);


        Assert.Null(
            result);
    }


    [Fact]
    public void PlanetADss_ProducesKnownCandidatesForEveryConfirmedGenus()
    {
        DssBiologicalOpportunityUnderstanding result =
            Assert.IsType<DssBiologicalOpportunityUnderstanding>(
                _resolver.Resolve(
                    PlanetAUpdate(
                        BiologicalSurveyUpdateKind
                            .SurveyedGenusesConfirmed),
                    PlanetAEnvironment()));


        Assert.Equal(
            5,
            result.Genuses.Count);


        string[] candidates =
            result.Genuses
                .SelectMany(
                    genus =>
                        genus.KnownCandidates)
                .Select(
                    candidate =>
                        candidate.SpeciesName)
                .OrderBy(
                    name =>
                        name,
                    StringComparer.Ordinal)
                .ToArray();


        Assert.Equal(
            new[]
            {
                "Bacterium Alcyoneum",
                "Fungoida Setisis",
                "Osseus Spiralis",
                "Stratum Laminamus",
                "Stratum Paleas",
                "Tussock Catena",
                "Tussock Cultro",
                "Tussock Divisa"
            },
            candidates);
    }


    [Fact]
    public void PlanetADss_PartialSpecialistKnowledgeDoesNotInventBoundedBodyValue()
    {
        DssBiologicalOpportunityUnderstanding result =
            Assert.IsType<DssBiologicalOpportunityUnderstanding>(
                _resolver.Resolve(
                    PlanetAUpdate(
                        BiologicalSurveyUpdateKind
                            .SurveyedGenusesConfirmed),
                    PlanetAEnvironment()));


        Assert.False(
            result.IsBodyValueRangeBounded);

        Assert.Null(
            result.MinimumCatalogueBaseValue);

        Assert.Null(
            result.MaximumCatalogueBaseValue);

        Assert.False(
            result.HasKnowledgeConflict);


        Assert.All(
            result.Genuses,
            genus =>
            {
                Assert.False(
                    genus.SpecialistCoverageComplete);

                Assert.Null(
                    genus.MinimumCatalogueBaseValue);

                Assert.Null(
                    genus.MaximumCatalogueBaseValue);
            });
    }


    [Fact]
    public void PlanetADss_KnownCandidatesCarryTrustedCatalogueValues()
    {
        DssBiologicalOpportunityUnderstanding result =
            Assert.IsType<DssBiologicalOpportunityUnderstanding>(
                _resolver.Resolve(
                    PlanetAUpdate(
                        BiologicalSurveyUpdateKind
                            .SurveyedGenusesConfirmed),
                    PlanetAEnvironment()));


        foreach (BiologicalOpportunitySpeciesCandidate candidate in
                 result.Genuses.SelectMany(
                     genus =>
                         genus.KnownCandidates))
        {
            Assert.True(
                candidate.CatalogueBaseValue.HasValue);


            ExobiologyValueEntry expected =
                Assert.IsType<ExobiologyValueEntry>(
                    ExobiologyValueCatalogue.Find(
                        candidate.SpeciesId));


            Assert.Equal(
                expected.SpeciesName,
                candidate.SpeciesName);

            Assert.Equal(
                expected.BaseValue,
                candidate.CatalogueBaseValue);
        }
    }


    [Fact]
    public void PartialRuleKnownMismatch_IsNotPresentedAsSupportedCandidate()
    {
        var environment =
            new BodyEnvironmentKnowledge();


        environment.Observe(
            new[]
            {
                """
                {
                    "timestamp":"2026-08-11T20:00:00Z",
                    "event":"Scan",
                    "BodyName":"Wregoe LY-H c26-0 4 c",
                    "BodyID":28,
                    "SystemAddress":84256101090,
                    "PlanetClass":"Rocky body",
                    "Atmosphere":"thin hydrogen atmosphere",
                    "AtmosphereType":"Hydrogen",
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


        var update =
            new BiologicalSurveyUpdateUnderstanding(
                Kind:
                    BiologicalSurveyUpdateKind
                        .SurveyedGenusesConfirmed,
                BodyKey:
                    new BodyBiologyKey(
                        84256101090,
                        28),
                BodyName:
                    "Wregoe LY-H c26-0 4 c",
                BiologicalSignalCount:
                    1,
                SurveyedGenuses:
                    new[]
                    {
                        Genus(
                            "$Codex_Ent_Bacterial_Genus_Name;",
                            "Bacterium",
                            ExobiologyGenus.Bacterium)
                    });


        DssBiologicalOpportunityUnderstanding result =
            Assert.IsType<DssBiologicalOpportunityUnderstanding>(
                _resolver.Resolve(
                    update,
                    environment));


        BiologicalOpportunityGenusUnderstanding genus =
            Assert.Single(
                result.Genuses);


        Assert.Empty(
            genus.KnownCandidates);


        // Partial specialist coverage means ARGUS still cannot conclude
        // Bacterium Alcyoneum is impossible here.
        //
        // It only means the known Alcyoneum occurrence path does not support
        // presenting it as a candidate for this environment.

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
    }


    [Fact]
    public void PartialRuleMissingFrontierFact_RemainsSupportedUnresolvedCandidate()
    {
        var environment =
            new BodyEnvironmentKnowledge();


        environment.Observe(
            new[]
            {
                """
                {
                    "timestamp":"2026-08-11T20:00:00Z",
                    "event":"Scan",
                    "BodyName":"Wregoe LY-H c26-0 4 c",
                    "BodyID":28,
                    "SystemAddress":84256101090,
                    "PlanetClass":"Rocky body",
                    "Atmosphere":"thin ammonia atmosphere",
                    "AtmosphereType":"Ammonia",
                    "SurfaceTemperature":166.831711,
                    "SurfaceGravity":1.279993,
                    "SurfacePressure":105.508911,
                    "Landable":true,
                    "MassEM":0.003897,
                    "Radius":1101564.25
                }
                """
            });


        var update =
            new BiologicalSurveyUpdateUnderstanding(
                Kind:
                    BiologicalSurveyUpdateKind
                        .SurveyedGenusesConfirmed,
                BodyKey:
                    new BodyBiologyKey(
                        84256101090,
                        28),
                BodyName:
                    "Wregoe LY-H c26-0 4 c",
                BiologicalSignalCount:
                    1,
                SurveyedGenuses:
                    new[]
                    {
                        Genus(
                            "$Codex_Ent_Bacterial_Genus_Name;",
                            "Bacterium",
                            ExobiologyGenus.Bacterium)
                    });


        DssBiologicalOpportunityUnderstanding result =
            Assert.IsType<DssBiologicalOpportunityUnderstanding>(
                _resolver.Resolve(
                    update,
                    environment));


        BiologicalOpportunityGenusUnderstanding genus =
            Assert.Single(
                result.Genuses);


        Assert.Equal(
            2,
            genus.KnownCandidates.Count);


        Assert.Contains(
            genus.KnownCandidates,
            candidate =>
                candidate.SpeciesName ==
                    "Bacterium Alcyoneum" &&
                candidate.MatchStatus ==
                    ExobiologyOccurrenceMatchStatus.Eligible);


        BiologicalOpportunitySpeciesCandidate candidate =
            Assert.Single(
                genus.KnownCandidates,
                candidate =>
                    candidate.SpeciesName ==
                    "Bacterium Tela");


        Assert.Equal(
            ExobiologyOccurrenceMatchStatus.Indeterminate,
            candidate.MatchStatus);


        Assert.False(
            genus.SpecialistCoverageComplete);

        Assert.Null(
            genus.MinimumCatalogueBaseValue);

        Assert.Null(
            genus.MaximumCatalogueBaseValue);

        Assert.False(
            result.IsBodyValueRangeBounded);
    }


    [Fact]
    public void UnknownConfirmedGenus_IsPreservedWithoutInventingSpecies()
    {
        var update =
            new BiologicalSurveyUpdateUnderstanding(
                Kind:
                    BiologicalSurveyUpdateKind
                        .SurveyedGenusesConfirmed,
                BodyKey:
                    new BodyBiologyKey(
                        84256101090,
                        28),
                BodyName:
                    "Wregoe LY-H c26-0 4 c",
                BiologicalSignalCount:
                    1,
                SurveyedGenuses:
                    new[]
                    {
                        new SurveyedBiologicalGenus(
                            GenusId:
                                "$Codex_Ent_Future_Genus_Name;",
                            Genus:
                                "Future Biology",
                            GenusType:
                                ExobiologyGenus.Unknown)
                    });


        DssBiologicalOpportunityUnderstanding result =
            Assert.IsType<DssBiologicalOpportunityUnderstanding>(
                _resolver.Resolve(
                    update,
                    PlanetAEnvironment()));


        BiologicalOpportunityGenusUnderstanding genus =
            Assert.Single(
                result.Genuses);


        Assert.Equal(
            "$Codex_Ent_Future_Genus_Name;",
            genus.GenusId);

        Assert.Equal(
            "Future Biology",
            genus.GenusName);

        Assert.Equal(
            ExobiologyGenus.Unknown,
            genus.Genus);

        Assert.Empty(
            genus.KnownCandidates);

        Assert.False(
            genus.SpecialistCoverageComplete);

        Assert.False(
            genus.HasKnowledgeConflict);

        Assert.False(
            result.IsBodyValueRangeBounded);
    }


    private static BiologicalSurveyUpdateUnderstanding PlanetAUpdate(
        BiologicalSurveyUpdateKind kind)
    {
        return new BiologicalSurveyUpdateUnderstanding(
            Kind:
                kind,
            BodyKey:
                new BodyBiologyKey(
                    84256101090,
                    28),
            BodyName:
                "Wregoe LY-H c26-0 4 c",
            BiologicalSignalCount:
                5,
            SurveyedGenuses:
                new[]
                {
                    Genus(
                        "$Codex_Ent_Bacterial_Genus_Name;",
                        "Bacterium",
                        ExobiologyGenus.Bacterium),

                    Genus(
                        "$Codex_Ent_Fungoids_Genus_Name;",
                        "Fungoida",
                        ExobiologyGenus.Fungoida),

                    Genus(
                        "$Codex_Ent_Osseus_Genus_Name;",
                        "Osseus",
                        ExobiologyGenus.Osseus),

                    Genus(
                        "$Codex_Ent_Stratum_Genus_Name;",
                        "Stratum",
                        ExobiologyGenus.Stratum),

                    Genus(
                        "$Codex_Ent_Tussocks_Genus_Name;",
                        "Tussock",
                        ExobiologyGenus.Tussock)
                });
    }


    private static SurveyedBiologicalGenus Genus(
        string id,
        string name,
        ExobiologyGenus genus)
    {
        return new SurveyedBiologicalGenus(
            GenusId:
                id,
            Genus:
                name,
            GenusType:
                genus);
    }


    private static BodyEnvironmentKnowledge PlanetAEnvironment()
    {
        var knowledge =
            new BodyEnvironmentKnowledge();


        knowledge.Observe(
            new[]
            {
                """
                {
                    "timestamp":"2026-08-11T20:00:00Z",
                    "event":"Scan",
                    "BodyName":"Wregoe LY-H c26-0 4 c",
                    "BodyID":28,
                    "SystemAddress":84256101090,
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
}
