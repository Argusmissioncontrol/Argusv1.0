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
    public void Resolve_ReemittedIdenticalSaaSignalsProducesNoUpdate()
    {
        const string originalEvidence =
            """
        {
            "timestamp":"2026-08-10T12:00:00Z",
            "event":"SAASignalsFound",
            "BodyName":"Wregoe NX-E c26-5 1 f",
            "SystemAddress":1458376676066,
            "BodyID":15,
            "Signals":[
                {
                    "Type":"$SAA_SignalType_Biological;",
                    "Count":4
                }
            ],
            "Genuses":[
                {
                    "Genus":"$Codex_Ent_Bacterial_Genus_Name;",
                    "Genus_Localised":"Bacterium"
                },
                {
                    "Genus":"$Codex_Ent_Stratum_Genus_Name;",
                    "Genus_Localised":"Stratum"
                },
                {
                    "Genus":"$Codex_Ent_Tubus_Genus_Name;",
                    "Genus_Localised":"Tubus"
                },
                {
                    "Genus":"$Codex_Ent_Tussocks_Genus_Name;",
                    "Genus_Localised":"Tussock"
                }
            ]
        }
        """;

        const string repeatedEvidence =
            """
        {
            "timestamp":"2026-08-10T12:10:00Z",
            "event":"SAASignalsFound",
            "BodyName":"Wregoe NX-E c26-5 1 f",
            "SystemAddress":1458376676066,
            "BodyID":15,
            "Signals":[
                {
                    "Type":"$SAA_SignalType_Biological;",
                    "Count":4
                }
            ],
            "Genuses":[
                {
                    "Genus":"$Codex_Ent_Bacterial_Genus_Name;",
                    "Genus_Localised":"Bacterium"
                },
                {
                    "Genus":"$Codex_Ent_Stratum_Genus_Name;",
                    "Genus_Localised":"Stratum"
                },
                {
                    "Genus":"$Codex_Ent_Tubus_Genus_Name;",
                    "Genus_Localised":"Tubus"
                },
                {
                    "Genus":"$Codex_Ent_Tussocks_Genus_Name;",
                    "Genus_Localised":"Tussock"
                }
            ]
        }
        """;


        var knowledge =
            new BiologicalSurveyKnowledge();

        knowledge.Observe(
            new[]
            {
            originalEvidence,
            repeatedEvidence
            });


        var repeatedObservation =
            new Observation(
                EventName:
                    "SAASignalsFound",
                Timestamp:
                    DateTimeOffset.Parse(
                        "2026-08-10T12:10:00Z"),
                RawData:
                    repeatedEvidence);


        IReadOnlyList<BiologicalSurveyUpdateUnderstanding> updates =
            new BiologicalSurveyUpdateResolver()
                .Resolve(
                    new[]
                    {
                    repeatedObservation
                    },
                    knowledge);


        Assert.Empty(
            updates);
    }
    [Fact]
    public void Resolve_NewerChangedSaaSignalsProducesUpdate()
    {
        const string originalEvidence =
            """
        {
            "timestamp":"2026-08-10T12:00:00Z",
            "event":"SAASignalsFound",
            "BodyName":"Test Body",
            "SystemAddress":1458376676066,
            "BodyID":15,
            "Signals":[
                {
                    "Type":"$SAA_SignalType_Biological;",
                    "Count":2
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

        const string changedEvidence =
            """
        {
            "timestamp":"2026-08-10T12:10:00Z",
            "event":"SAASignalsFound",
            "BodyName":"Test Body",
            "SystemAddress":1458376676066,
            "BodyID":15,
            "Signals":[
                {
                    "Type":"$SAA_SignalType_Biological;",
                    "Count":2
                }
            ],
            "Genuses":[
                {
                    "Genus":"$Codex_Ent_Bacterial_Genus_Name;",
                    "Genus_Localised":"Bacterium"
                },
                {
                    "Genus":"$Codex_Ent_Tubus_Genus_Name;",
                    "Genus_Localised":"Tubus"
                }
            ]
        }
        """;


        var knowledge =
            new BiologicalSurveyKnowledge();

        knowledge.Observe(
            new[]
            {
            originalEvidence,
            changedEvidence
            });


        var changedObservation =
            new Observation(
                EventName:
                    "SAASignalsFound",
                Timestamp:
                    DateTimeOffset.Parse(
                        "2026-08-10T12:10:00Z"),
                RawData:
                    changedEvidence);


        IReadOnlyList<BiologicalSurveyUpdateUnderstanding> updates =
            new BiologicalSurveyUpdateResolver()
                .Resolve(
                    new[]
                    {
                    changedObservation
                    },
                    knowledge);


        BiologicalSurveyUpdateUnderstanding update =
            Assert.Single(
                updates);

        Assert.Equal(
            BiologicalSurveyUpdateKind.SurveyedGenusesConfirmed,
            update.Kind);

        Assert.Equal(
            2,
            update.SurveyedGenuses.Count);

        Assert.Contains(
            update.SurveyedGenuses,
            genus =>
                genus.GenusType ==
                ExobiologyGenus.Tubus);
    }

    [Fact]
    public void Resolve_ReemittedIdenticalFssBodySignalsProducesNoUpdate()
    {
        const string originalEvidence =
            """
        {
            "timestamp":"2026-08-10T12:00:00Z",
            "event":"FSSBodySignals",
            "BodyName":"Test Body",
            "BodyID":15,
            "SystemAddress":1458376676066,
            "Signals":[
                {
                    "Type":"$SAA_SignalType_Biological;",
                    "Count":4
                }
            ]
        }
        """;

        const string repeatedEvidence =
            """
        {
            "timestamp":"2026-08-10T12:10:00Z",
            "event":"FSSBodySignals",
            "BodyName":"Test Body",
            "BodyID":15,
            "SystemAddress":1458376676066,
            "Signals":[
                {
                    "Type":"$SAA_SignalType_Biological;",
                    "Count":4
                }
            ]
        }
        """;


        var knowledge =
            new BiologicalSurveyKnowledge();

        knowledge.Observe(
            new[]
            {
            originalEvidence,
            repeatedEvidence
            });


        var repeatedObservation =
            new Observation(
                EventName:
                    "FSSBodySignals",
                Timestamp:
                    DateTimeOffset.Parse(
                        "2026-08-10T12:10:00Z"),
                RawData:
                    repeatedEvidence);


        IReadOnlyList<BiologicalSurveyUpdateUnderstanding> updates =
            new BiologicalSurveyUpdateResolver()
                .Resolve(
                    new[]
                    {
                    repeatedObservation
                    },
                    knowledge);


        Assert.Empty(
            updates);
    }

    [Fact]
    public void Resolve_NewerChangedFssBodySignalsProducesUpdate()
    {
        const string originalEvidence =
            """
        {
            "timestamp":"2026-08-10T12:00:00Z",
            "event":"FSSBodySignals",
            "BodyName":"Test Body",
            "BodyID":15,
            "SystemAddress":1458376676066,
            "Signals":[
                {
                    "Type":"$SAA_SignalType_Biological;",
                    "Count":2
                }
            ]
        }
        """;

        const string changedEvidence =
            """
        {
            "timestamp":"2026-08-10T12:10:00Z",
            "event":"FSSBodySignals",
            "BodyName":"Test Body",
            "BodyID":15,
            "SystemAddress":1458376676066,
            "Signals":[
                {
                    "Type":"$SAA_SignalType_Biological;",
                    "Count":4
                }
            ]
        }
        """;


        var knowledge =
            new BiologicalSurveyKnowledge();

        knowledge.Observe(
            new[]
            {
            originalEvidence,
            changedEvidence
            });


        var changedObservation =
            new Observation(
                EventName:
                    "FSSBodySignals",
                Timestamp:
                    DateTimeOffset.Parse(
                        "2026-08-10T12:10:00Z"),
                RawData:
                    changedEvidence);


        IReadOnlyList<BiologicalSurveyUpdateUnderstanding> updates =
            new BiologicalSurveyUpdateResolver()
                .Resolve(
                    new[]
                    {
                    changedObservation
                    },
                    knowledge);


        BiologicalSurveyUpdateUnderstanding update =
            Assert.Single(
                updates);

        Assert.Equal(
            BiologicalSurveyUpdateKind.BiologicalSignalsObserved,
            update.Kind);

        Assert.Equal(
            4,
            update.BiologicalSignalCount);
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