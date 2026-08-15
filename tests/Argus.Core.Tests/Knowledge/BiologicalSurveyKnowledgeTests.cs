using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;

/// <summary>
/// Operation CODEX III:
///
/// Protect body-level biological survey Knowledge.
///
/// FSS establishes biological interest.
///
/// SAASignalsFound establishes survey-confirmed genus presence.
///
/// Neither event becomes Commander-held Genetic Sampler State.
/// </summary>
public sealed class BiologicalSurveyKnowledgeTests
{
    [Fact]
    public void Observe_FssBiologicalSignals_RecordsBodySignalCount()
    {
        var knowledge =
            new BiologicalSurveyKnowledge();


        knowledge.Observe(
            new[]
            {
                """
                {
                    "timestamp":"2026-07-30T18:26:28Z",
                    "event":"FSSBodySignals",
                    "BodyName":"Wregoe QH-G c25-8 1 a",
                    "BodyID":9,
                    "SystemAddress":2283211657946,
                    "Signals":[
                        {
                            "Type":"$SAA_SignalType_Biological;",
                            "Type_Localised":"Biological",
                            "Count":5
                        }
                    ]
                }
                """
            });


        BodyBiologyKnowledge? body =
            knowledge.Find(
                2283211657946,
                9);


        Assert.NotNull(
            body);

        Assert.Equal(
            "Wregoe QH-G c25-8 1 a",
            body.BodyName);

        Assert.Equal(
            5,
            body.BiologicalSignalCount);

        Assert.True(
            body.HasBiologicalSignalEvidence);

        Assert.False(
            body.HasSurveyedGenusEvidence);
    }


    [Fact]
    public void Observe_SaaSignals_UpgradesBodyWithSurveyConfirmedGenuses()
    {
        var knowledge =
            new BiologicalSurveyKnowledge();


        knowledge.Observe(
            new[]
            {
                """
                {
                    "event":"FSSBodySignals",
                    "BodyName":"Wregoe QH-G c25-8 1 a",
                    "BodyID":9,
                    "SystemAddress":2283211657946,
                    "Signals":[
                        {
                            "Type":"$SAA_SignalType_Biological;",
                            "Type_Localised":"Biological",
                            "Count":5
                        }
                    ]
                }
                """,

                """
                {
                    "event":"SAASignalsFound",
                    "BodyName":"Wregoe QH-G c25-8 1 a",
                    "SystemAddress":2283211657946,
                    "BodyID":9,
                    "Signals":[
                        {
                            "Type":"$SAA_SignalType_Biological;",
                            "Type_Localised":"Biological",
                            "Count":5
                        }
                    ],
                    "Genuses":[
                        {
                            "Genus":"$Codex_Ent_Bacterial_Genus_Name;",
                            "Genus_Localised":"Bacterium"
                        },
                        {
                            "Genus":"$Codex_Ent_Conchas_Genus_Name;",
                            "Genus_Localised":"Concha"
                        },
                        {
                            "Genus":"$Codex_Ent_Tubus_Genus_Name;",
                            "Genus_Localised":"Tubus"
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


        BodyBiologyKnowledge? body =
            knowledge.Find(
                2283211657946,
                9);


        Assert.NotNull(
            body);

        Assert.Equal(
            5,
            body.BiologicalSignalCount);

        Assert.True(
            body.HasSurveyedGenusEvidence);

        Assert.Equal(
            5,
            body.SurveyedGenuses.Count);


        Assert.Contains(
            body.SurveyedGenuses,
            genus =>
                genus.GenusId ==
                    "$Codex_Ent_Bacterial_Genus_Name;" &&
                genus.GenusType ==
                    ExobiologyGenus.Bacterium);


        Assert.Contains(
            body.SurveyedGenuses,
            genus =>
                genus.GenusId ==
                    "$Codex_Ent_Tubus_Genus_Name;" &&
                genus.GenusType ==
                    ExobiologyGenus.Tubus);
    }


    [Fact]
    public void Observe_RepeatedSaaSignals_IsIdempotent()
    {
        string eventLine =
            """
            {
                "event":"SAASignalsFound",
                "BodyName":"Test 1 a",
                "SystemAddress":123456789,
                "BodyID":4,
                "Signals":[
                    {
                        "Type":"$SAA_SignalType_Biological;",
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
            """;


        var knowledge =
            new BiologicalSurveyKnowledge();


        knowledge.Observe(
            new[]
            {
                eventLine,
                eventLine
            });


        Assert.Single(
            knowledge.Bodies);


        BodyBiologyKnowledge? body =
            knowledge.Find(
                123456789,
                4);


        Assert.NotNull(
            body);

        Assert.Equal(
            3,
            body.SurveyedGenuses.Count);
    }


    [Fact]
    public void Observe_LegacyBiology_PreservesRawIdentityWithoutOdysseyCoercion()
    {
        var knowledge =
            new BiologicalSurveyKnowledge();


        knowledge.Observe(
            new[]
            {
                """
                {
                    "event":"SAASignalsFound",
                    "BodyName":"Legacy Test",
                    "SystemAddress":987654321,
                    "BodyID":7,
                    "Signals":[
                        {
                            "Type":"$SAA_SignalType_Biological;",
                            "Count":1
                        }
                    ],
                    "Genuses":[
                        {
                            "Genus":"$Codex_Ent_Ground_Struct_Ice_Name;",
                            "Genus_Localised":"Crystalline Shards"
                        }
                    ]
                }
                """
            });


        BodyBiologyKnowledge? body =
            knowledge.Find(
                987654321,
                7);


        Assert.NotNull(
            body);

        Assert.Single(
            body.SurveyedGenuses);


        SurveyedBiologicalGenus genus =
            body.SurveyedGenuses[0];


        Assert.Equal(
            "$Codex_Ent_Ground_Struct_Ice_Name;",
            genus.GenusId);

        Assert.Equal(
            "Crystalline Shards",
            genus.Genus);

        Assert.Equal(
            ExobiologyGenus.Unknown,
            genus.GenusType);
    }


    [Fact]
    public void Observe_GeologicalOnlyFssEvent_DoesNotInventBiologicalKnowledge()
    {
        var knowledge =
            new BiologicalSurveyKnowledge();


        knowledge.Observe(
            new[]
            {
                """
                {
                    "event":"FSSBodySignals",
                    "BodyName":"HIP 60247 9 a",
                    "BodyID":21,
                    "SystemAddress":182309701995,
                    "Signals":[
                        {
                            "Type":"$SAA_SignalType_Geological;",
                            "Type_Localised":"Geological",
                            "Count":2
                        }
                    ]
                }
                """
            });


        Assert.Empty(
            knowledge.Bodies);
    }


    [Fact]
    public void CommanderBriefingService_SurveyKnowledgeDoesNotBecomeCommanderSampleState()
    {
        var service =
            new CommanderBriefingService();


        service.Build(
            new[]
            {
                """
                {
                    "event":"SAASignalsFound",
                    "BodyName":"Wregoe QH-G c25-8 1 b",
                    "SystemAddress":2283211657946,
                    "BodyID":10,
                    "Signals":[
                        {
                            "Type":"$SAA_SignalType_Biological;",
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


        BodyBiologyKnowledge? body =
            service.BiologicalSurvey.Find(
                2283211657946,
                10);


        Assert.NotNull(
            body);

        Assert.Equal(
            3,
            body.SurveyedGenuses.Count);


        // DSS survey knowledge is about the world.
        //
        // It must not masquerade as the specimen currently held by the
        // Commander.

        Assert.Equal(
            ExobiologyGenus.Unknown,
            service.State.GenusType);

        Assert.Equal(
            CommanderBriefing.Unknown,
            service.State.Species);
    }


    [Fact]
    public void CommanderBriefingService_BodySurveyKnowledgeSurvivesCommanderDeath()
    {
        var service =
            new CommanderBriefingService();


        service.Build(
            new[]
            {
                """
                {
                    "event":"FSSBodySignals",
                    "BodyName":"Persistent World",
                    "BodyID":12,
                    "SystemAddress":444444444,
                    "Signals":[
                        {
                            "Type":"$SAA_SignalType_Biological;",
                            "Count":4
                        }
                    ]
                }
                """
            });


        Assert.NotNull(
            service.BiologicalSurvey.Find(
                444444444,
                12));


        // SECOND CHANCE invalidates Commander-held unfinished samples.
        //
        // It must not erase an observed fact about a planet.

        service.Build(
            new[]
            {
                """
                {
                    "event":"Died"
                }
                """,
                """
                {
                    "event":"LoadGame"
                }
                """
            });


        BodyBiologyKnowledge? body =
            service.BiologicalSurvey.Find(
                444444444,
                12);


        Assert.NotNull(
            body);

        Assert.Equal(
            4,
            body.BiologicalSignalCount);
    }

    [Fact]
    public void Observe_OlderDssReplayCannotDowngradeNewerSurveyedGenuses()
    {
        var knowledge =
            new BiologicalSurveyKnowledge();


        knowledge.Observe(
            new[]
            {
                """
                {
                    "timestamp":"2026-08-09T03:00:00Z",
                    "event":"SAASignalsFound",
                    "BodyName":"Freshness Test",
                    "SystemAddress":111111111,
                    "BodyID":5,
                    "Signals":[
                        {
                            "Type":"$SAA_SignalType_Biological;",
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


        // Simulate an older journal snapshot being replayed later.

        knowledge.Observe(
            new[]
            {
                """
                {
                    "timestamp":"2026-08-09T02:00:00Z",
                    "event":"SAASignalsFound",
                    "BodyName":"Freshness Test",
                    "SystemAddress":111111111,
                    "BodyID":5,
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
                """
            });


        BodyBiologyKnowledge? body =
            knowledge.Find(
                111111111,
                5);


        Assert.NotNull(
            body);

        Assert.Equal(
            3,
            body.BiologicalSignalCount);

        Assert.Equal(
            3,
            body.SurveyedGenuses.Count);

        Assert.Equal(
            DateTimeOffset.Parse(
                "2026-08-09T03:00:00Z"),
            body.SurveyedGenusesObservedAtUtc);
    }


    [Fact]
    public void Observe_OlderFssReplayCannotDowngradeNewerSignalCount()
    {
        var knowledge =
            new BiologicalSurveyKnowledge();


        knowledge.Observe(
            new[]
            {
                """
                {
                    "timestamp":"2026-08-09T03:00:00Z",
                    "event":"FSSBodySignals",
                    "BodyName":"Signal Freshness Test",
                    "SystemAddress":222222222,
                    "BodyID":6,
                    "Signals":[
                        {
                            "Type":"$SAA_SignalType_Biological;",
                            "Count":5
                        }
                    ]
                }
                """
            });


        knowledge.Observe(
            new[]
            {
                """
                {
                    "timestamp":"2026-08-09T01:00:00Z",
                    "event":"FSSBodySignals",
                    "BodyName":"Signal Freshness Test",
                    "SystemAddress":222222222,
                    "BodyID":6,
                    "Signals":[
                        {
                            "Type":"$SAA_SignalType_Biological;",
                            "Count":2
                        }
                    ]
                }
                """
            });


        BodyBiologyKnowledge? body =
            knowledge.Find(
                222222222,
                6);


        Assert.NotNull(
            body);

        Assert.Equal(
            5,
            body.BiologicalSignalCount);

        Assert.Equal(
            DateTimeOffset.Parse(
                "2026-08-09T03:00:00Z"),
            body.BiologicalSignalObservedAtUtc);
    }


    [Fact]
    public void Observe_NewerDssSnapshotMayReplaceOlderSurveySnapshot()
    {
        var knowledge =
            new BiologicalSurveyKnowledge();


        knowledge.Observe(
            new[]
            {
                """
                {
                    "timestamp":"2026-08-09T01:00:00Z",
                    "event":"SAASignalsFound",
                    "BodyName":"Replacement Test",
                    "SystemAddress":333333333,
                    "BodyID":7,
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
                """,

                """
                {
                    "timestamp":"2026-08-09T02:00:00Z",
                    "event":"SAASignalsFound",
                    "BodyName":"Replacement Test",
                    "SystemAddress":333333333,
                    "BodyID":7,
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
                """
            });


        BodyBiologyKnowledge? body =
            knowledge.Find(
                333333333,
                7);


        Assert.NotNull(
            body);

        Assert.Equal(
            2,
            body.BiologicalSignalCount);

        Assert.Equal(
            2,
            body.SurveyedGenuses.Count);

        Assert.Contains(
            body.SurveyedGenuses,
            genus =>
                genus.GenusType ==
                ExobiologyGenus.Tubus);
    }

    [Fact]
    public void RecoverBiologicalSurvey_HistoricalEvidenceDoesNotMutateCommanderState()
    {
        var service =
            new CommanderBriefingService();


        service.RecoverBiologicalSurvey(
            new[]
            {
                """
                {
                    "timestamp":"2026-07-21T20:29:28Z",
                    "event":"SAASignalsFound",
                    "BodyName":"Recovered World",
                    "SystemAddress":555555555,
                    "BodyID":8,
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
                """
            });


        BodyBiologyKnowledge? body =
            service.BiologicalSurvey.Find(
                555555555,
                8);


        Assert.NotNull(
            body);

        Assert.Equal(
            2,
            body.SurveyedGenuses.Count);


        // Historical World Knowledge recovery is deliberately not current
        // Commander operational State.

        Assert.Equal(
            CommanderStatus.Unknown,
            service.State.Status);

        Assert.Equal(
            ExobiologyGenus.Unknown,
            service.State.GenusType);

        Assert.False(
            service.State.SampleProgress.IsKnown);
    }


    [Fact]
    public void RecoverBiologicalSurvey_NormalBuildPreservesRecoveredWorldKnowledge()
    {
        var service =
            new CommanderBriefingService();


        service.RecoverBiologicalSurvey(
            new[]
            {
                """
                {
                    "timestamp":"2026-07-21T20:29:28Z",
                    "event":"FSSBodySignals",
                    "BodyName":"Recovered World",
                    "SystemAddress":666666666,
                    "BodyID":9,
                    "Signals":[
                        {
                            "Type":"$SAA_SignalType_Biological;",
                            "Count":4
                        }
                    ]
                }
                """
            });


        service.Build(
            new[]
            {
                """
                {
                    "timestamp":"2026-08-09T03:00:00Z",
                    "event":"LoadGame"
                }
                """
            });


        BodyBiologyKnowledge? body =
            service.BiologicalSurvey.Find(
                666666666,
                9);


        Assert.NotNull(
            body);

        Assert.Equal(
            4,
            body.BiologicalSignalCount);
    }
}