using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;

public class CommanderBriefingServiceTests
{
    [Fact]
    public void Build_UsesNewestRelevantActivityEvent()
    {
        var journal = new[]
        {
        """
        {
            "event":"ScanOrganic",
            "Species_Localised":"Test Species",
            "ScanType":"Log"
        }
        """
    };

        var service = new CommanderBriefingService();

        var briefing = service.Build(journal);

        Assert.Equal("Biological sampling", briefing.Activity);
    }


    [Fact]
    public void Build_DoesNotRestoreFlyingAfterDisembarkingOnSurface()
    {
        var journal = new[]
            {
        """
        {
            "event":"SupercruiseExit",
            "Body":"Test Body"
        }
        """,

        """
        {
            "event":"Touchdown",
            "StarSystem":"Test System",
            "Body":"Test Body"
        }
        """,

        """
        {
            "event":"LaunchSRV"
        }
        """,

        """
        {
            "event":"Disembark"
        }
        """
    };

        var service = new CommanderBriefingService();

        var briefing = service.Build(journal);

        Assert.Equal("On foot", briefing.Status);
    }

    [Fact]
    public void Build_DoesNotResumeBiologicalSamplingAfterSellingOrganicData()
    {
        var journal = new[]
        {
        """
        {
            "event":"ScanOrganic",
            "Species_Localised":"Test Species",
            "ScanType":"Log"
        }
        """,

        """
        {
            "event":"SellOrganicData"
        }
        """
    };

        var service = new CommanderBriefingService();

        var briefing = service.Build(journal);

        Assert.Equal("Idle", briefing.Activity);
    }
    [Fact]
    public void Build_ReturnsIndependentSnapshots()
    {
        var journal = new[]
        {
        """
        {
            "event":"ScanOrganic",
            "Species_Localised":"Test Species",
            "ScanType":"Log"
        }
        """
    };

        var service = new CommanderBriefingService();

        var first = service.Build(journal);
        var second = service.Build(journal);

        Assert.NotSame(first, second);
    }

    [Fact]
    public void Build_ReportsJumpingWhenHyperspaceJumpStarts()
    {
        var journal = new[]
        {
        """
        {
            "event":"StartJump",
            "JumpType":"Hyperspace",
            "StarSystem":"Destination System"
        }
        """
    };

        var service = new CommanderBriefingService();

        var briefing = service.Build(journal);

        Assert.Equal("Hyperspace", briefing.Status);
        Assert.Equal("Jumping", briefing.Activity);
    }
    [Fact]
    public void Build_OlderStartJumpDoesNotOverwriteNewerCommanderStatus()
    {
        var journal = new[]
        {
        """
        {
            "event":"StartJump",
            "JumpType":"Hyperspace",
            "StarSystem":"Destination System"
        }
        """,

        """
        {
            "event":"Disembark",
            "OnPlanet":true,
            "Body":"Test Body"
        }
        """
    };

        var service = new CommanderBriefingService();

        var briefing = service.Build(journal);

        Assert.Equal("On foot", briefing.Status);
    }

    [Fact]
    public void Build_ReportsInTransitForSupercruiseStart()
    {
        var journal = new[]
        {
        """
        {
            "event":"StartJump",
            "JumpType":"Supercruise"
        }
        """
    };

        var service = new CommanderBriefingService();

        var briefing = service.Build(journal);

        Assert.Equal("In Transit", briefing.Activity);
    }

    [Fact]
    public void Build_ReplacesJumpingWithInTransitAfterFsdJump()
    {
        var journal = new[]
        {
        """
        {
            "event":"StartJump",
            "JumpType":"Hyperspace",
            "StarSystem":"Destination System"
        }
        """,

        """
        {
            "event":"FSDJump",
            "StarSystem":"Destination System"
        }
        """
    };

        var service = new CommanderBriefingService();

        var briefing = service.Build(journal);

        Assert.Equal("In Transit", briefing.Activity);
        Assert.Equal("Destination System", briefing.System);
        Assert.Equal("Flying", briefing.Status);
    }

    [Fact]
    public void Build_ReportsJumpingDuringSecondConsecutiveJump()
    {
        var journal = new[]
        {
        """
        {
            "event":"StartJump",
            "JumpType":"Hyperspace",
            "StarSystem":"First Destination"
        }
        """,

        """
        {
            "event":"FSDJump",
            "StarSystem":"First Destination"
        }
        """,

        """
        {
            "event":"StartJump",
            "JumpType":"Hyperspace",
            "StarSystem":"Second Destination"
        }
        """
    };

        var service = new CommanderBriefingService();

        var briefing = service.Build(journal);

        Assert.Equal("Jumping", briefing.Activity);
    }

    [Fact]
    public void Build_ReportsInTransitAfterSecondConsecutiveJumpCompletes()
    {
        var journal = new[]
        {
        """
        {
            "event":"StartJump",
            "JumpType":"Hyperspace",
            "StarSystem":"First Destination"
        }
        """,

        """
        {
            "event":"FSDJump",
            "StarSystem":"First Destination"
        }
        """,

        """
        {
            "event":"StartJump",
            "JumpType":"Hyperspace",
            "StarSystem":"Second Destination"
        }
        """,

        """
        {
            "event":"FSDJump",
            "StarSystem":"Second Destination"
        }
        """
    };

        var service = new CommanderBriefingService();

        var briefing = service.Build(journal);

        Assert.Equal("In Transit", briefing.Activity);
        Assert.Equal("Second Destination", briefing.System);
        Assert.Equal("Flying", briefing.Status);
    }

    [Fact]
    public void Build_DoesNotLeakStateBetweenCalls()
    {
        var firstJournal = new[]
        {
        """
        {
            "event":"ScanOrganic",
            "Species_Localised":"Test Species",
            "ScanType":"Log"
        }
        """
    };

        var secondJournal = new[]
        {
        """
        {
            "event":"Disembark"
        }
        """
    };

        var service = new CommanderBriefingService();

        var first = service.Build(firstJournal);
        var second = service.Build(secondJournal);

        Assert.Equal("Biological sampling", first.Activity);
        Assert.Equal("Unknown", second.Activity);
        Assert.Equal("Unknown", second.Species);
        Assert.Equal("Unknown", second.Progress);
    }
    [Fact]
    public void Build_ReportsFirstExobiologySampleProgress()
    {
        var journal = new[]
        {
        """
        {
            "event":"ScanOrganic",
            "Species_Localised":"Test Species",
            "ScanType":"Log"
        }
        """
    };

        var service = new CommanderBriefingService();

        var briefing = service.Build(journal);

        Assert.Equal("Test Species", briefing.Species);
        Assert.Equal("1 of 3", briefing.Progress);
    }

    [Fact]
    public void Build_ReportsSecondExobiologySampleProgress()
    {
        var journal = new[]
        {
        """
        {
            "event":"ScanOrganic",
            "Species_Localised":"Test Species",
            "ScanType":"Sample"
        }
        """
    };

        var service = new CommanderBriefingService();

        var briefing = service.Build(journal);

        Assert.Equal("Test Species", briefing.Species);
        Assert.Equal("2 of 3", briefing.Progress);
    }

    [Fact]
    public void Build_ReportsCompletedExobiologySampleProgress()
    {
        var journal = new[]
        {
        """
        {
            "event":"ScanOrganic",
            "Species_Localised":"Test Species",
            "ScanType":"Analyse"
        }
        """
    };

        var service = new CommanderBriefingService();

        var briefing = service.Build(journal);

        Assert.Equal("Test Species", briefing.Species);
        Assert.Equal("3 of 3", briefing.Progress);
    }
    [Fact]
    public void State_RetainsExobiologyProgressAcrossUnrelatedBuilds()
    {
        var firstJournal = new[]
        {
        """
        {
            "event":"ScanOrganic",
            "Species_Localised":"Test Species",
            "ScanType":"Log"
        }
        """
    };

        var secondJournal = new[]
        {
        """
        {
            "event":"Disembark"
        }
        """
    };

        var service =
            new CommanderBriefingService();

        service.Build(firstJournal);
        service.Build(secondJournal);

        Assert.Equal(
            "Test Species",
            service.State.Species);

        Assert.True(
            service.State.SampleProgress.IsKnown);

        Assert.Equal(
            1,
            service.State.SampleProgress.Completed);

        Assert.Equal(
            3,
            service.State.SampleProgress.Required);
    }




    [Fact]
    public void Build_RecoversExobiologyProgressFromEarlierJournalHistory()
    {
        var journalHistory = new[]
        {
        """
        {
            "event":"ScanOrganic",
            "Species_Localised":"Test Species",
            "ScanType":"Log"
        }
        """,
        """
        {
            "event":"ScanOrganic",
            "Species_Localised":"Test Species",
            "ScanType":"Sample"
        }
        """,
        """
        {
            "event":"Embark",
            "SRV":true
        }
        """
    };

        var service =
            new CommanderBriefingService();

        service.Build(
            journalHistory);

        Assert.Equal(
            "Test Species",
            service.State.Species);

        Assert.True(
            service.State.SampleProgress.IsKnown);

        Assert.Equal(
            2,
            service.State.SampleProgress.Completed);

        Assert.Equal(
            3,
            service.State.SampleProgress.Required);
    }

    [Fact]
    public void Build_SellOrganicDataPreservesKnownLiveUnfinishedSamplerState()
    {
        var service =
            new CommanderBriefingService();


        service.Build(
            new[]
            {
                """
                {
                    "timestamp":"2026-08-09T01:00:00Z",
                    "event":"ScanOrganic",
                    "ScanType":"Log",
                    "Genus":"$Codex_Ent_Bacterial_Genus_Name;",
                    "Genus_Localised":"Bacterium",
                    "Species":"$Codex_Ent_Bacterial_01_Name;",
                    "Species_Localised":"Bacterium Aurasus",
                    "Variant":"$Codex_Ent_Bacterial_01_F_Name;",
                    "Variant_Localised":"Bacterium Aurasus - Lime"
                }
                """
            });


        Assert.True(
            service.State.SampleProgress.IsKnown);

        Assert.Equal(
            1,
            service.State.SampleProgress.Completed);


        service.Build(
            new[]
            {
                """
                {
                    "timestamp":"2026-08-09T02:00:00Z",
                    "event":"SellOrganicData",
                    "MarketID":123456789,
                    "BioData":[
                        {
                            "Genus":"$Codex_Ent_Bacterial_Genus_Name;",
                            "Genus_Localised":"Bacterium",
                            "Species":"$Codex_Ent_Bacterial_01_Name;",
                            "Species_Localised":"Bacterium Aurasus",
                            "Variant":"$Codex_Ent_Bacterial_01_F_Name;",
                            "Variant_Localised":"Bacterium Aurasus - Lime",
                            "Value":1000000,
                            "Bonus":0
                        }
                    ]
                }
                """
            });


        Assert.Equal(
            "Bacterium",
            service.State.Genus);

        Assert.Equal(
            "Bacterium Aurasus",
            service.State.Species);

        Assert.Equal(
            "Bacterium Aurasus - Lime",
            service.State.Variant);

        Assert.Equal(
            ExobiologyGenus.Bacterium,
            service.State.GenusType);

        Assert.True(
            service.State.SampleProgress.IsKnown);

        Assert.Equal(
            1,
            service.State.SampleProgress.Completed);

        Assert.Equal(
            3,
            service.State.SampleProgress.Required);

        Assert.Equal(
            CommanderActivity.Idle,
            service.State.Activity);
    }


    [Fact]
    public void Build_ColdHistorySellOrganicDataStillBlocksOlderUnfinishedSamplerEvidence()
    {
        var service =
            new CommanderBriefingService();


        service.Build(
            new[]
            {
                """
                {
                    "timestamp":"2026-08-09T01:00:00Z",
                    "event":"ScanOrganic",
                    "ScanType":"Log",
                    "Genus":"$Codex_Ent_Bacterial_Genus_Name;",
                    "Genus_Localised":"Bacterium",
                    "Species":"$Codex_Ent_Bacterial_01_Name;",
                    "Species_Localised":"Bacterium Aurasus",
                    "Variant":"$Codex_Ent_Bacterial_01_F_Name;",
                    "Variant_Localised":"Bacterium Aurasus - Lime"
                }
                """,

                """
                {
                    "timestamp":"2026-08-09T02:00:00Z",
                    "event":"SellOrganicData",
                    "MarketID":123456789,
                    "BioData":[]
                }
                """
            });


        Assert.Equal(
            CommanderBriefing.Unknown,
            service.State.Genus);

        Assert.Equal(
            CommanderBriefing.Unknown,
            service.State.Species);

        Assert.Equal(
            CommanderBriefing.Unknown,
            service.State.Variant);

        Assert.False(
            service.State.SampleProgress.IsKnown);

        Assert.Equal(
            CommanderActivity.Idle,
            service.State.Activity);
    }


    [Fact]
    public void Build_OlderDeathBehindSellBoundaryDoesNotEraseKnownLiveSamplerState()
    {
        var service =
            new CommanderBriefingService();


        service.Build(
            new[]
            {
                """
                {
                    "timestamp":"2026-08-09T01:00:00Z",
                    "event":"ScanOrganic",
                    "ScanType":"Log",
                    "Genus":"$Codex_Ent_Bacterial_Genus_Name;",
                    "Genus_Localised":"Bacterium",
                    "Species":"$Codex_Ent_Bacterial_01_Name;",
                    "Species_Localised":"Bacterium Aurasus",
                    "Variant":"$Codex_Ent_Bacterial_01_F_Name;",
                    "Variant_Localised":"Bacterium Aurasus - Lime"
                }
                """
            });


        service.Build(
            new[]
            {
                """
                {
                    "timestamp":"2026-08-08T23:00:00Z",
                    "event":"Died"
                }
                """,

                """
                {
                    "timestamp":"2026-08-09T02:00:00Z",
                    "event":"SellOrganicData",
                    "MarketID":123456789,
                    "BioData":[]
                }
                """
            });


        Assert.Equal(
            "Bacterium Aurasus",
            service.State.Species);

        Assert.True(
            service.State.SampleProgress.IsKnown);

        Assert.Equal(
            1,
            service.State.SampleProgress.Completed);

        Assert.Equal(
            3,
            service.State.SampleProgress.Required);
    }




    [Fact]
    public void Build_SellOrganicDataDoesNotCreateCompletedSpecies()
    {
        var service =
            new CommanderBriefingService();


        service.Build(
            new[]
            {
                """
                {
                    "event":"ScanOrganic",
                    "ScanType":"Analyse",
                    "Species_Localised":"Test Species"
                }
                """,

                """
                {
                    "event":"SellOrganicData",
                    "BioData":[
                        {
                            "Species":"$Codex_Test_Species_Name;",
                            "Species_Localised":"Test Species",
                            "Value":100,
                            "Bonus":0
                        }
                    ]
                }
                """
            });


        Assert.Equal(
            CommanderBriefing.Unknown,
            service.State.Species);

        Assert.NotEqual(
            "Completed",
            service.State.Species);

        Assert.False(
            service.State.SampleProgress.IsKnown);
    }
}

