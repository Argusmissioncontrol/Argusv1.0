using Argus.Core;
using Argus.Core.Cognition.Understanding;

namespace Argus.Core.Tests;

/// <summary>
/// Protect the State + World Knowledge -> Understanding boundary.
///
/// These tests deliberately distinguish:
///
/// - no authoritative current body;
/// - a known current body with no biological survey Knowledge;
/// - FSS biological signal evidence;
/// - DSS-confirmed genus evidence.
///
/// Related evidence must not be silently upgraded into stronger evidence.
/// </summary>
public sealed class CurrentBodyBiologyResolverTests
{
    [Fact]
    public void Resolve_WithoutCurrentBodyIdentity_ReturnsUnknownCurrentBody()
    {
        var state =
            new CommanderState();

        var knowledge =
            new BiologicalSurveyKnowledge();

        var resolver =
            new CurrentBodyBiologyResolver();


        CurrentBodyBiologyUnderstanding result =
            resolver.Resolve(
                state,
                knowledge);


        Assert.False(
            result.HasCurrentBodyIdentity);

        Assert.False(
            result.HasSurveyKnowledge);

        Assert.False(
            result.HasBiologicalSignalEvidence);

        Assert.False(
            result.HasSurveyedGenusEvidence);

        Assert.Null(
            result.BodyKey);

        Assert.Equal(
            CommanderBriefing.Unknown,
            result.BodyName);
    }


    [Fact]
    public void Resolve_KnownBodyWithoutSurveyKnowledge_PreservesIdentityWithoutInventingBiology()
    {
        var state =
            new CommanderState();

        state.SetCurrentBodyIdentity(
            111111111,
            5);

        var knowledge =
            new BiologicalSurveyKnowledge();

        var resolver =
            new CurrentBodyBiologyResolver();


        CurrentBodyBiologyUnderstanding result =
            resolver.Resolve(
                state,
                knowledge);


        Assert.True(
            result.HasCurrentBodyIdentity);

        Assert.False(
            result.HasSurveyKnowledge);

        Assert.False(
            result.HasBiologicalSignalEvidence);

        Assert.False(
            result.HasSurveyedGenusEvidence);

        Assert.Equal(
            new BodyBiologyKey(
                111111111,
                5),
            result.BodyKey);

        Assert.Null(
            result.BiologicalSignalCount);

        Assert.Empty(
            result.SurveyedGenuses);
    }


    [Fact]
    public void Resolve_CurrentBodyWithFssKnowledge_ReturnsSignalEvidenceOnly()
    {
        var state =
            new CommanderState();

        state.SetCurrentBodyIdentity(
            222222222,
            6);

        var knowledge =
            new BiologicalSurveyKnowledge();

        knowledge.Observe(
            new[]
            {
                """
                {
                    "timestamp":"2026-08-09T12:00:00Z",
                    "event":"FSSBodySignals",
                    "BodyName":"Test System 3 a",
                    "SystemAddress":222222222,
                    "BodyID":6,
                    "Signals":[
                        {
                            "Type":"$SAA_SignalType_Biological;",
                            "Type_Localised":"Biological",
                            "Count":4
                        }
                    ]
                }
                """
            });

        var resolver =
            new CurrentBodyBiologyResolver();


        CurrentBodyBiologyUnderstanding result =
            resolver.Resolve(
                state,
                knowledge);


        Assert.True(
            result.HasCurrentBodyIdentity);

        Assert.True(
            result.HasSurveyKnowledge);

        Assert.True(
            result.HasBiologicalSignalEvidence);

        Assert.False(
            result.HasSurveyedGenusEvidence);

        Assert.Equal(
            "Test System 3 a",
            result.BodyName);

        Assert.Equal(
            4,
            result.BiologicalSignalCount);

        Assert.Empty(
            result.SurveyedGenuses);
    }


    [Fact]
    public void Resolve_CurrentBodyWithDssKnowledge_ReturnsSurveyConfirmedGenuses()
    {
        var state =
            new CommanderState();

        state.SetCurrentBodyIdentity(
            333333333,
            7);

        var knowledge =
            new BiologicalSurveyKnowledge();

        knowledge.Observe(
            new[]
            {
                """
                {
                    "timestamp":"2026-08-09T12:00:00Z",
                    "event":"SAASignalsFound",
                    "BodyName":"Test System 4 b",
                    "SystemAddress":333333333,
                    "BodyID":7,
                    "Signals":[
                        {
                            "Type":"$SAA_SignalType_Biological;",
                            "Type_Localised":"Biological",
                            "Count":3
                        }
                    ],
                    "Genuses":[
                        {
                            "Genus":"$Codex_Ent_Bacterial_Genus_Name;",
                            "Genus_Localised":"Bacterium"
                        },
                        {
                            "Genus":"$Codex_Ent_Shrubs_Genus_Name;",
                            "Genus_Localised":"Frutexa"
                        },
                        {
                            "Genus":"$Codex_Ent_Tussocks_Genus_Name;",
                            "Genus_Localised":"Tussock"
                        }
                    ]
                }
                """
            });

        var resolver =
            new CurrentBodyBiologyResolver();


        CurrentBodyBiologyUnderstanding result =
            resolver.Resolve(
                state,
                knowledge);


        Assert.True(
            result.HasCurrentBodyIdentity);

        Assert.True(
            result.HasSurveyKnowledge);

        Assert.True(
            result.HasBiologicalSignalEvidence);

        Assert.True(
            result.HasSurveyedGenusEvidence);

        Assert.Equal(
            3,
            result.BiologicalSignalCount);

        Assert.Equal(
            3,
            result.SurveyedGenuses.Count);

        Assert.Contains(
            result.SurveyedGenuses,
            genus =>
                genus.GenusType ==
                    ExobiologyGenus.Bacterium);

        Assert.Contains(
            result.SurveyedGenuses,
            genus =>
                genus.GenusType ==
                    ExobiologyGenus.Frutexa);

        Assert.Contains(
            result.SurveyedGenuses,
            genus =>
                genus.GenusType ==
                    ExobiologyGenus.Tussock);
    }


    [Fact]
    public void Resolve_DoesNotUseBiologyKnowledgeFromDifferentBody()
    {
        var state =
            new CommanderState();

        state.SetCurrentBodyIdentity(
            444444444,
            8);

        var knowledge =
            new BiologicalSurveyKnowledge();

        knowledge.Observe(
            new[]
            {
                """
                {
                    "timestamp":"2026-08-09T12:00:00Z",
                    "event":"SAASignalsFound",
                    "BodyName":"Wrong Body",
                    "SystemAddress":444444444,
                    "BodyID":9,
                    "Signals":[
                        {
                            "Type":"$SAA_SignalType_Biological;",
                            "Count":5
                        }
                    ],
                    "Genuses":[
                        {
                            "Genus":"$Codex_Ent_Bacterial_Genus_Name;",
                            "Genus_Localised":"Bacterium"
                        }
                    ]
                }
                """
            });

        var resolver =
            new CurrentBodyBiologyResolver();


        CurrentBodyBiologyUnderstanding result =
            resolver.Resolve(
                state,
                knowledge);


        Assert.True(
            result.HasCurrentBodyIdentity);

        Assert.False(
            result.HasSurveyKnowledge);

        Assert.False(
            result.HasBiologicalSignalEvidence);

        Assert.False(
            result.HasSurveyedGenusEvidence);

        Assert.Equal(
            new BodyBiologyKey(
                444444444,
                8),
            result.BodyKey);

        Assert.Equal(
            CommanderBriefing.Unknown,
            result.BodyName);

        Assert.Empty(
            result.SurveyedGenuses);
    }
}