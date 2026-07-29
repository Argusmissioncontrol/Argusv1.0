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

        Assert.Equal("Unknown", briefing.Activity);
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
}

