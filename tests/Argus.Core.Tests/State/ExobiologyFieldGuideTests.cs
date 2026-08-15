using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;

public sealed class ExobiologyFieldGuideTests
{
    [Fact]
    public void Reconstruct_ScanOrganicRetainsRichConfirmedIdentity()
    {
        string[] journal =
        {
            """
            {
                "event":"ScanOrganic",
                "ScanType":"Sample",
                "Genus_Localised":"Bacterium",
                "Species_Localised":"Bacterium Aurasus",
                "Variant_Localised":"Bacterium Aurasus - Emerald"
            }
            """
        };


        var reconstructor =
            new CommanderStateReconstructor();


        CommanderState state =
            reconstructor.Reconstruct(
                journal);


        Assert.Equal(
            "Bacterium",
            state.Genus);

        Assert.Equal(
            ExobiologyGenus.Bacterium,
            state.GenusType);

        Assert.Equal(
            "Bacterium Aurasus",
            state.Species);

        Assert.Equal(
            "Bacterium Aurasus - Emerald",
            state.Variant);

        Assert.Equal(
            2,
            state.SampleProgress.Completed);

        Assert.Equal(
            3,
            state.SampleProgress.Required);
    }


    [Fact]
    public void Reconstruct_DiedInvalidatesOlderUnfinishedOrganicProgress()
    {
        string[] journal =
        {
            """
            {
                "event":"ScanOrganic",
                "ScanType":"Sample",
                "Genus_Localised":"Frutexa",
                "Species_Localised":"Frutexa Acus",
                "Variant_Localised":"Frutexa Acus - Emerald"
            }
            """,

            """
            {
                "event":"Died"
            }
            """,

            """
            {
                "event":"Resurrect"
            }
            """
        };


        var reconstructor =
            new CommanderStateReconstructor();


        CommanderState state =
            reconstructor.Reconstruct(
                journal);


        Assert.True(
            reconstructor.VolatileExobiologyInvalidated);

        Assert.Equal(
            CommanderBriefing.Unknown,
            state.Genus);

        Assert.Equal(
            ExobiologyGenus.Unknown,
            state.GenusType);

        Assert.Equal(
            CommanderBriefing.Unknown,
            state.Species);

        Assert.Equal(
            CommanderBriefing.Unknown,
            state.Variant);

        Assert.False(
            state.SampleProgress.IsKnown);
    }


    [Fact]
    public void Reconstruct_PostResurrectionOrganicScanWinsOverOlderDeath()
    {
        string[] journal =
        {
            """
            {
                "event":"ScanOrganic",
                "ScanType":"Sample",
                "Genus_Localised":"Frutexa",
                "Species_Localised":"Old Species",
                "Variant_Localised":"Old Variant"
            }
            """,

            """
            {
                "event":"Died"
            }
            """,

            """
            {
                "event":"Resurrect"
            }
            """,

            """
            {
                "event":"ScanOrganic",
                "ScanType":"Log",
                "Genus_Localised":"Tussock",
                "Species_Localised":"New Species",
                "Variant_Localised":"New Variant"
            }
            """
        };


        var reconstructor =
            new CommanderStateReconstructor();


        CommanderState state =
            reconstructor.Reconstruct(
                journal);


        Assert.False(
            reconstructor.VolatileExobiologyInvalidated);

        Assert.Equal(
            "Tussock",
            state.Genus);

        Assert.Equal(
            ExobiologyGenus.Tussock,
            state.GenusType);

        Assert.Equal(
            "New Species",
            state.Species);

        Assert.Equal(
            "New Variant",
            state.Variant);

        Assert.Equal(
            1,
            state.SampleProgress.Completed);
    }


    [Fact]
    public void BriefingService_DiedClearsRememberedVolatileExobiology()
    {
        var service =
            new CommanderBriefingService();


        service.Build(
            new[]
            {
                """
                {
                    "event":"ScanOrganic",
                    "ScanType":"Sample",
                    "Genus_Localised":"Cactoida",
                    "Species_Localised":"Test Species",
                    "Variant_Localised":"Test Variant"
                }
                """
            });


        Assert.True(
            service.State.SampleProgress.IsKnown);


        service.Build(
            new[]
            {
                """
                {
                    "event":"ScanOrganic",
                    "ScanType":"Sample",
                    "Genus_Localised":"Cactoida",
                    "Species_Localised":"Test Species",
                    "Variant_Localised":"Test Variant"
                }
                """,

                """
                {
                    "event":"Died"
                }
                """,

                """
                {
                    "event":"Resurrect"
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
    }


    [Theory]
    [InlineData("Aleoida", ExobiologyGenus.Aleoida)]
    [InlineData("Bacterium", ExobiologyGenus.Bacterium)]
    [InlineData("Cactoida", ExobiologyGenus.Cactoida)]
    [InlineData("Clypeus", ExobiologyGenus.Clypeus)]
    [InlineData("Concha", ExobiologyGenus.Concha)]
    [InlineData("Electricae", ExobiologyGenus.Electricae)]
    [InlineData("Fonticulua", ExobiologyGenus.Fonticulua)]
    [InlineData("Frutexa", ExobiologyGenus.Frutexa)]
    [InlineData("Fumerola", ExobiologyGenus.Fumerola)]
    [InlineData("Fungoida", ExobiologyGenus.Fungoida)]
    [InlineData("Osseus", ExobiologyGenus.Osseus)]
    [InlineData("Recepta", ExobiologyGenus.Recepta)]
    [InlineData("Stratum", ExobiologyGenus.Stratum)]
    [InlineData("Tubus", ExobiologyGenus.Tubus)]
    [InlineData("Tussock", ExobiologyGenus.Tussock)]
    [InlineData("Radicoida", ExobiologyGenus.Radicoida)]
    public void GenusResolver_MapsSupportedConfirmedGenus(
        string journalGenus,
        ExobiologyGenus expected)
    {
        Assert.Equal(
            expected,
            ExobiologyGenusResolver.Resolve(
                journalGenus));
    }


    [Fact]
    public void GenusResolver_UnknownGenusRemainsUnknown()
    {
        Assert.Equal(
            ExobiologyGenus.Unknown,
            ExobiologyGenusResolver.Resolve(
                "Some Future Space Cabbage"));
    }
}