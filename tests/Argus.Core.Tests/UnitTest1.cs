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
}