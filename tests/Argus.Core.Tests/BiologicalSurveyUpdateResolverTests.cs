using Argus.Core;
using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Understanding;

namespace Argus.Core.Tests;

public sealed class BiologicalSurveyUpdateResolverTests
{
    [Fact]
    public void Resolve_FreshFssBiologicalSignal_ProducesSurveyUnderstanding()
    {
        const string evidence =
            """
            {
                "timestamp":"2026-08-09T21:53:35Z",
                "event":"FSSBodySignals",
                "BodyName":"Wregoe YZ-J b52-1 2 a",
                "BodyID":25,
                "SystemAddress":2870784632257,
                "Signals":[
                    {
                        "Type":"$SAA_SignalType_Biological;",
                        "Type_Localised":"Biological",
                        "Count":1
                    }
                ]
            }
            """;


        var knowledge =
            new BiologicalSurveyKnowledge();

        knowledge.Observe(
            new[]
            {
                evidence
            });


        var observation =
            new Observation(
                EventName:
                    "FSSBodySignals",
                Timestamp:
                    DateTimeOffset.Parse(
                        "2026-08-09T21:53:35Z"),
                RawData:
                    evidence);


        BiologicalSurveyUpdateUnderstanding update =
            Assert.Single(
                new BiologicalSurveyUpdateResolver()
                    .Resolve(
                        new[]
                        {
                            observation
                        },
                        knowledge));


        Assert.Equal(
            BiologicalSurveyUpdateKind
                .BiologicalSignalsObserved,
            update.Kind);

        Assert.Equal(
            new BodyBiologyKey(
                2870784632257,
                25),
            update.BodyKey);

        Assert.Equal(
            "Wregoe YZ-J b52-1 2 a",
            update.BodyName);

        Assert.Equal(
            1,
            update.BiologicalSignalCount);

        Assert.Empty(
            update.SurveyedGenuses);
    }


    [Fact]
    public void Resolve_FreshSaaGenusEvidence_ProducesConfirmedGenusUnderstanding()
    {
        const string fssEvidence =
            """
            {
                "timestamp":"2026-08-09T21:53:35Z",
                "event":"FSSBodySignals",
                "BodyName":"Wregoe YZ-J b52-1 2 a",
                "BodyID":25,
                "SystemAddress":2870784632257,
                "Signals":[
                    {
                        "Type":"$SAA_SignalType_Biological;",
                        "Count":1
                    }
                ]
            }
            """;

        const string dssEvidence =
            """
            {
                "timestamp":"2026-08-09T22:01:01Z",
                "event":"SAASignalsFound",
                "BodyName":"Wregoe YZ-J b52-1 2 a",
                "SystemAddress":2870784632257,
                "BodyID":25,
                "Signals":[
                    {
                        "Type":"$SAA_SignalType_Biological;",
                        "Type_Localised":"Biological",
                        "Count":1
                    }
                ],
                "Genuses":[
                    {
                        "Genus":"$Codex_Ent_Bacterial_Genus_Name;",
                        "Genus_Localised":"Bacterium"
                    }
                ]
            }
            """;


        var knowledge =
            new BiologicalSurveyKnowledge();

        knowledge.Observe(
            new[]
            {
                fssEvidence,
                dssEvidence
            });


        var observation =
            new Observation(
                EventName:
                    "SAASignalsFound",
                Timestamp:
                    DateTimeOffset.Parse(
                        "2026-08-09T22:01:01Z"),
                RawData:
                    dssEvidence);


        BiologicalSurveyUpdateUnderstanding update =
            Assert.Single(
                new BiologicalSurveyUpdateResolver()
                    .Resolve(
                        new[]
                        {
                            observation
                        },
                        knowledge));


        Assert.Equal(
            BiologicalSurveyUpdateKind
                .SurveyedGenusesConfirmed,
            update.Kind);

        Assert.Equal(
            1,
            update.BiologicalSignalCount);


        SurveyedBiologicalGenus genus =
            Assert.Single(
                update.SurveyedGenuses);


        Assert.Equal(
            ExobiologyGenus.Bacterium,
            genus.GenusType);
    }


    [Fact]
    public void Resolve_FssWithoutBiologicalSignal_ProducesNoUpdate()
    {
        const string evidence =
            """
            {
                "timestamp":"2026-08-09T21:50:00Z",
                "event":"FSSBodySignals",
                "BodyName":"Boring Rock",
                "BodyID":24,
                "SystemAddress":2870784632257,
                "Signals":[
                    {
                        "Type":"$SAA_SignalType_Geological;",
                        "Count":2
                    }
                ]
            }
            """;


        var knowledge =
            new BiologicalSurveyKnowledge();

        knowledge.Observe(
            new[]
            {
                evidence
            });


        var observation =
            new Observation(
                EventName:
                    "FSSBodySignals",
                Timestamp:
                    DateTimeOffset.Parse(
                        "2026-08-09T21:50:00Z"),
                RawData:
                    evidence);


        IReadOnlyList<BiologicalSurveyUpdateUnderstanding> updates =
            new BiologicalSurveyUpdateResolver()
                .Resolve(
                    new[]
                    {
                        observation
                    },
                    knowledge);


        Assert.Empty(
            updates);
    }


    [Fact]
    public void Resolve_OlderObservationCannotNarrateNewerKnowledgeAsFresh()
    {
        const string olderEvidence =
            """
            {
                "timestamp":"2026-08-09T21:53:35Z",
                "event":"FSSBodySignals",
                "BodyName":"Wregoe YZ-J b52-1 2 a",
                "BodyID":25,
                "SystemAddress":2870784632257,
                "Signals":[
                    {
                        "Type":"$SAA_SignalType_Biological;",
                        "Count":1
                    }
                ]
            }
            """;

        const string newerEvidence =
            """
            {
                "timestamp":"2026-08-09T22:01:01Z",
                "event":"SAASignalsFound",
                "BodyName":"Wregoe YZ-J b52-1 2 a",
                "SystemAddress":2870784632257,
                "BodyID":25,
                "Signals":[
                    {
                        "Type":"$SAA_SignalType_Biological;",
                        "Count":1
                    }
                ],
                "Genuses":[
                    {
                        "Genus":"$Codex_Ent_Bacterial_Genus_Name;",
                        "Genus_Localised":"Bacterium"
                    }
                ]
            }
            """;


        var knowledge =
            new BiologicalSurveyKnowledge();

        knowledge.Observe(
            new[]
            {
                olderEvidence,
                newerEvidence
            });


        var oldObservation =
            new Observation(
                EventName:
                    "FSSBodySignals",
                Timestamp:
                    DateTimeOffset.Parse(
                        "2026-08-09T21:53:35Z"),
                RawData:
                    olderEvidence);


        IReadOnlyList<BiologicalSurveyUpdateUnderstanding> updates =
            new BiologicalSurveyUpdateResolver()
                .Resolve(
                    new[]
                    {
                        oldObservation
                    },
                    knowledge);


        Assert.Empty(
            updates);
    }
}