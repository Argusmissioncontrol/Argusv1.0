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
}

