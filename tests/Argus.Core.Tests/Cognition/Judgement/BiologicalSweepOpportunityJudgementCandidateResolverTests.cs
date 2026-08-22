using System.Text.Json;
using Argus.Core;
using Argus.Core.Cognition.Judgement;
using Argus.Core.Cognition.Understanding;
using Xunit;

namespace Argus.Core.Tests.Cognition.Judgement;

public sealed class BiologicalSweepOpportunityJudgementCandidateResolverTests
{
    private readonly BiologicalSweepOpportunityJudgementCandidateResolver
        _resolver =
            new();

    private readonly DssBiologicalOpportunityResolver
        _dssResolver =
            new();


    [Fact]
    public void NoRetainedCandidates_ReturnsKnownEmptyCandidateSet()
    {
        IReadOnlyList<BiologicalSweepOpportunityJudgementCandidate> result =
            _resolver.Resolve(
                Array.Empty<BodyBiologyKey>(),
                new BiologicalSurveyKnowledge(),
                new BodyEnvironmentKnowledge());


        Assert.Empty(
            result);
    }


    [Fact]
    public void RetainedSignalKnowledge_BecomesJudgementCandidate()
    {
        var biology =
            new BiologicalSurveyKnowledge();

        biology.Observe(
            new[]
            {
                Fss(
                    100,
                    1,
                    "Signal Body",
                    5)
            });


        BiologicalSweepOpportunityJudgementCandidate result =
            Assert.Single(
                _resolver.Resolve(
                    new[]
                    {
                        new BodyBiologyKey(
                            100,
                            1)
                    },
                    biology,
                    new BodyEnvironmentKnowledge()));


        Assert.Equal(
            new BodyBiologyKey(
                100,
                1),
            result.BodyKey);

        Assert.Equal(
            "Signal Body",
            result.BodyName);

        Assert.Equal(
            5,
            result.BiologicalSignalCount);

        Assert.False(
            result.HasKnowledgeConflict);

        Assert.False(
            result.IsBodyValueRangeBounded);

        Assert.Null(
            result.MinimumCatalogueBaseValue);

        Assert.Null(
            result.MaximumCatalogueBaseValue);
    }


    [Fact]
    public void MissingWorldKnowledge_PreservesRetainedCandidateAsUnknown()
    {
        BiologicalSweepOpportunityJudgementCandidate result =
            Assert.Single(
                _resolver.Resolve(
                    new[]
                    {
                        new BodyBiologyKey(
                            200,
                            2)
                    },
                    new BiologicalSurveyKnowledge(),
                    new BodyEnvironmentKnowledge()));


        Assert.Equal(
            CommanderBriefing.Unknown,
            result.BodyName);

        Assert.Null(
            result.BiologicalSignalCount);

        Assert.False(
            result.HasKnowledgeConflict);

        Assert.False(
            result.IsBodyValueRangeBounded);
    }


    [Fact]
    public void NonRetainedBiologicalKnowledge_DoesNotLeakIntoSweepComparison()
    {
        var biology =
            new BiologicalSurveyKnowledge();

        biology.Observe(
            new[]
            {
                Fss(
                    100,
                    1,
                    "Retained",
                    4),

                Fss(
                    999,
                    9,
                    "Not Retained",
                    12)
            });


        BiologicalSweepOpportunityJudgementCandidate result =
            Assert.Single(
                _resolver.Resolve(
                    new[]
                    {
                        new BodyBiologyKey(
                            100,
                            1)
                    },
                    biology,
                    new BodyEnvironmentKnowledge()));


        Assert.Equal(
            new BodyBiologyKey(
                100,
                1),
            result.BodyKey);

        Assert.Equal(
            4,
            result.BiologicalSignalCount);
    }


    [Fact]
    public void DuplicateRetainedIdentity_IsCollapsedBeforeJudgement()
    {
        var biology =
            new BiologicalSurveyKnowledge();

        biology.Observe(
            new[]
            {
                Fss(
                    100,
                    1,
                    "One",
                    4)
            });


        IReadOnlyList<BiologicalSweepOpportunityJudgementCandidate> result =
            _resolver.Resolve(
                new[]
                {
                    new BodyBiologyKey(
                        100,
                        1),

                    new BodyBiologyKey(
                        100,
                        1)
                },
                biology,
                new BodyEnvironmentKnowledge());


        Assert.Single(
            result);
    }


    [Fact]
    public void CandidateOrdering_IsStableByAuthoritativeBodyIdentity()
    {
        var biology =
            new BiologicalSurveyKnowledge();

        biology.Observe(
            new[]
            {
                Fss(
                    300,
                    3,
                    "Three",
                    3),

                Fss(
                    100,
                    7,
                    "One Seven",
                    3),

                Fss(
                    100,
                    2,
                    "One Two",
                    3)
            });


        IReadOnlyList<BiologicalSweepOpportunityJudgementCandidate> result =
            _resolver.Resolve(
                new[]
                {
                    new BodyBiologyKey(
                        300,
                        3),

                    new BodyBiologyKey(
                        100,
                        7),

                    new BodyBiologyKey(
                        100,
                        2)
                },
                biology,
                new BodyEnvironmentKnowledge());


        Assert.Equal(
            new[]
            {
                new BodyBiologyKey(
                    100,
                    2),

                new BodyBiologyKey(
                    100,
                    7),

                new BodyBiologyKey(
                    300,
                    3)
            },
            result
                .Select(
                    candidate =>
                        candidate.BodyKey)
                .ToArray());
    }


    [Fact]
    public void SurveyedGenusWithoutEnvironment_DoesNotInventValueKnowledge()
    {
        var biology =
            new BiologicalSurveyKnowledge();

        biology.Observe(
            new[]
            {
                Saa(
                    400,
                    4,
                    "DSS Without Environment",
                    3)
            });


        BiologicalSweepOpportunityJudgementCandidate result =
            Assert.Single(
                _resolver.Resolve(
                    new[]
                    {
                        new BodyBiologyKey(
                            400,
                            4)
                    },
                    biology,
                    new BodyEnvironmentKnowledge()));


        Assert.Equal(
            3,
            result.BiologicalSignalCount);

        Assert.False(
            result.HasKnowledgeConflict);

        Assert.False(
            result.IsBodyValueRangeBounded);

        Assert.Null(
            result.MinimumCatalogueBaseValue);

        Assert.Null(
            result.MaximumCatalogueBaseValue);
    }


    [Fact]
    public void StableSurveyKnowledge_CanResolveDssOpportunityWithoutPretendingFreshEvent()
    {
        var biology =
            new BiologicalSurveyKnowledge();

        biology.Observe(
            new[]
            {
                Saa(
                    500,
                    5,
                    "Stable DSS Body",
                    2)
            });


        var environment =
            new BodyEnvironmentKnowledge();

        environment.Observe(
            new[]
            {
                Scan(
                    500,
                    5,
                    "Stable DSS Body")
            });


        BodyBiologyKnowledge body =
            Assert.IsType<BodyBiologyKnowledge>(
                biology.Find(
                    500,
                    5));


        DssBiologicalOpportunityUnderstanding stable =
            Assert.IsType<DssBiologicalOpportunityUnderstanding>(
                _dssResolver.ResolveKnownBody(
                    body,
                    environment));


        BiologicalSweepOpportunityJudgementCandidate assembled =
            Assert.Single(
                _resolver.Resolve(
                    new[]
                    {
                        body.Key
                    },
                    biology,
                    environment));


        Assert.Equal(
            stable.BodyKey,
            assembled.BodyKey);

        Assert.Equal(
            stable.BodyName,
            assembled.BodyName);

        Assert.Equal(
            stable.BiologicalSignalCount,
            assembled.BiologicalSignalCount);

        Assert.Equal(
            stable.HasKnowledgeConflict,
            assembled.HasKnowledgeConflict);

        Assert.Equal(
            stable.IsBodyValueRangeBounded,
            assembled.IsBodyValueRangeBounded);

        Assert.Equal(
            stable.MinimumCatalogueBaseValue,
            assembled.MinimumCatalogueBaseValue);

        Assert.Equal(
            stable.MaximumCatalogueBaseValue,
            assembled.MaximumCatalogueBaseValue);
    }


    [Fact]
    public void StableWorldKnowledgeResolution_MatchesFreshDssSemanticResult()
    {
        var biology =
            new BiologicalSurveyKnowledge();

        biology.Observe(
            new[]
            {
                Saa(
                    600,
                    6,
                    "Semantic Equivalence Body",
                    2)
            });


        var environment =
            new BodyEnvironmentKnowledge();

        environment.Observe(
            new[]
            {
                Scan(
                    600,
                    6,
                    "Semantic Equivalence Body")
            });


        BodyBiologyKnowledge body =
            Assert.IsType<BodyBiologyKnowledge>(
                biology.Find(
                    600,
                    6));


        DssBiologicalOpportunityUnderstanding stable =
            Assert.IsType<DssBiologicalOpportunityUnderstanding>(
                _dssResolver.ResolveKnownBody(
                    body,
                    environment));


        DssBiologicalOpportunityUnderstanding fresh =
            Assert.IsType<DssBiologicalOpportunityUnderstanding>(
                _dssResolver.Resolve(
                    new BiologicalSurveyUpdateUnderstanding(
                        Kind:
                            BiologicalSurveyUpdateKind
                                .SurveyedGenusesConfirmed,

                        BodyKey:
                            body.Key,

                        BodyName:
                            body.BodyName,

                        BiologicalSignalCount:
                            body.BiologicalSignalCount,

                        SurveyedGenuses:
                            body.SurveyedGenuses),
                    environment));


        Assert.Equal(
            fresh.BodyKey,
            stable.BodyKey);

        Assert.Equal(
            fresh.BodyName,
            stable.BodyName);

        Assert.Equal(
            fresh.BiologicalSignalCount,
            stable.BiologicalSignalCount);

        Assert.Equal(
            fresh.IsBodyValueRangeBounded,
            stable.IsBodyValueRangeBounded);

        Assert.Equal(
            fresh.HasKnowledgeConflict,
            stable.HasKnowledgeConflict);

        Assert.Equal(
            fresh.MinimumCatalogueBaseValue,
            stable.MinimumCatalogueBaseValue);

        Assert.Equal(
            fresh.MaximumCatalogueBaseValue,
            stable.MaximumCatalogueBaseValue);


        var freshCandidates =
            fresh.Genuses
                .SelectMany(
                    genus =>
                        genus.KnownCandidates)
                .Select(
                    candidate =>
                        new
                        {
                            candidate.Genus,
                            candidate.SpeciesId,
                            candidate.SpeciesName,
                            candidate.MatchStatus,
                            candidate.Confidence,
                            candidate.CatalogueBaseValue
                        })
                .OrderBy(
                    candidate =>
                        candidate.SpeciesName,
                    StringComparer.Ordinal)
                .ToArray();


        var stableCandidates =
            stable.Genuses
                .SelectMany(
                    genus =>
                        genus.KnownCandidates)
                .Select(
                    candidate =>
                        new
                        {
                            candidate.Genus,
                            candidate.SpeciesId,
                            candidate.SpeciesName,
                            candidate.MatchStatus,
                            candidate.Confidence,
                            candidate.CatalogueBaseValue
                        })
                .OrderBy(
                    candidate =>
                        candidate.SpeciesName,
                    StringComparer.Ordinal)
                .ToArray();


        Assert.Equal(
            freshCandidates,
            stableCandidates);
    }


    [Fact]
    public void UnknownSignalCandidate_RemainsCompetitiveThroughBsr08AJudgement()
    {
        var biology =
            new BiologicalSurveyKnowledge();

        biology.Observe(
            new[]
            {
                Fss(
                    700,
                    7,
                    "Known Signals",
                    6)
            });


        IReadOnlyList<BiologicalSweepOpportunityJudgementCandidate> candidates =
            _resolver.Resolve(
                new[]
                {
                    new BodyBiologyKey(
                        700,
                        7),

                    new BodyBiologyKey(
                        800,
                        8)
                },
                biology,
                new BodyEnvironmentKnowledge());


        BiologicalSweepOpportunityJudgement judgement =
            new BiologicalSweepOpportunityJudgementResolver()
                .Resolve(
                    candidates);


        Assert.False(
            judgement.IsComplete);

        Assert.Equal(
            BiologicalSweepOpportunityJudgementBasis
                .IncompleteEvidence,
            judgement.Basis);

        Assert.Equal(
            2,
            judgement.LeadingCandidates.Count);

        Assert.Contains(
            judgement.LeadingCandidates,
            candidate =>
                candidate.BodyKey ==
                    new BodyBiologyKey(
                        800,
                        8));
    }


    [Fact]
    public void KnownSignalsWithEquallyUnboundedValue_ProduceOnlyProvisionalLeader()
    {
        var biology =
            new BiologicalSurveyKnowledge();

        biology.Observe(
            new[]
            {
                Fss(
                    900,
                    9,
                    "Six Signals",
                    6),

                Fss(
                    901,
                    10,
                    "Three Signals",
                    3)
            });


        IReadOnlyList<BiologicalSweepOpportunityJudgementCandidate> candidates =
            _resolver.Resolve(
                new[]
                {
                    new BodyBiologyKey(
                        901,
                        10),

                    new BodyBiologyKey(
                        900,
                        9)
                },
                biology,
                new BodyEnvironmentKnowledge());


        BiologicalSweepOpportunityJudgement judgement =
            new BiologicalSweepOpportunityJudgementResolver()
                .Resolve(
                    candidates);


        BiologicalSweepOpportunityJudgementCandidate leader =
            Assert.Single(
                judgement.LeadingCandidates);


        Assert.Equal(
            new BodyBiologyKey(
                900,
                9),
            leader.BodyKey);

        Assert.False(
            judgement.IsComplete);

        Assert.Equal(
            BiologicalSweepOpportunityJudgementBasis
                .SignalRichness,
            judgement.Basis);
    }


    private static string Fss(
        long systemAddress,
        int bodyId,
        string bodyName,
        int signalCount)
    {
        return JsonSerializer.Serialize(
            new
            {
                timestamp =
                    "2026-08-22T03:40:00Z",

                @event =
                    "FSSBodySignals",

                BodyName =
                    bodyName,

                BodyID =
                    bodyId,

                SystemAddress =
                    systemAddress,

                Signals =
                    new[]
                    {
                        new
                        {
                            Type =
                                "\u0024SAA_SignalType_Biological;",

                            Count =
                                signalCount
                        }
                    }
            });
    }


    private static string Saa(
        long systemAddress,
        int bodyId,
        string bodyName,
        int signalCount)
    {
        return JsonSerializer.Serialize(
            new
            {
                timestamp =
                    "2026-08-22T03:41:00Z",

                @event =
                    "SAASignalsFound",

                BodyName =
                    bodyName,

                BodyID =
                    bodyId,

                SystemAddress =
                    systemAddress,

                Signals =
                    new[]
                    {
                        new
                        {
                            Type =
                                "\u0024SAA_SignalType_Biological;",

                            Count =
                                signalCount
                        }
                    },

                Genuses =
                    new[]
                    {
                        new
                        {
                            Genus =
                                "\u0024Codex_Ent_Bacterial_Genus_Name;",

                            Genus_Localised =
                                "Bacterium"
                        }
                    }
            });
    }


    private static string Scan(
        long systemAddress,
        int bodyId,
        string bodyName)
    {
        return JsonSerializer.Serialize(
            new
            {
                timestamp =
                    "2026-08-22T03:42:00Z",

                @event =
                    "Scan",

                BodyName =
                    bodyName,

                BodyID =
                    bodyId,

                SystemAddress =
                    systemAddress,

                PlanetClass =
                    "Rocky body",

                Atmosphere =
                    "thin ammonia atmosphere",

                AtmosphereType =
                    "Ammonia",

                AtmosphereComposition =
                    new[]
                    {
                        new
                        {
                            Name =
                                "Ammonia",

                            Percent =
                                100.0
                        }
                    },

                Volcanism =
                    "",

                SurfaceTemperature =
                    166.831711,

                SurfaceGravity =
                    1.279993,

                SurfacePressure =
                    105.508911,

                Landable =
                    true,

                MassEM =
                    0.003897,

                Radius =
                    1101564.25
            });
    }
}