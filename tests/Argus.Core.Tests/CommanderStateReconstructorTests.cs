using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;

public class CommanderStateReconstructorTests
{
    [Fact]
    public void Reconstruct_ScanOrganicWithNumericBody_DoesNotThrow()
    {
        string[] journalLines =
        {
            """
            {
                "timestamp":"2026-08-02T14:54:30Z",
                "event":"ScanOrganic",
                "ScanType":"Sample",
                "Genus":"$Codex_Ent_Bacterial_Genus_Name;",
                "Genus_Localised":"Bacterium",
                "Species":"$Codex_Ent_Bacterial_01_Name;",
                "Species_Localised":"Bacterium Aurasus",
                "Variant":"$Codex_Ent_Bacterial_01_G_Name;",
                "Variant_Localised":"Bacterium Aurasus - Emerald",
                "WasLogged":false,
                "SystemAddress":2283211657946,
                "Body":10
            }
            """
        };

        var reconstructor =
            new CommanderStateReconstructor();

        CommanderState state =
            reconstructor.Reconstruct(
                journalLines);

        Assert.Equal(
            CommanderActivity.BiologicalSampling,
            state.Activity);

        Assert.Equal(
            2283211657946,
            state.CurrentSystemAddress);

        Assert.Equal(
            10,
            state.CurrentBodyId);

        Assert.Equal(
            "$Codex_Ent_Bacterial_Genus_Name;",
            state.GenusId);

        Assert.Equal(
            "$Codex_Ent_Bacterial_01_Name;",
            state.SpeciesId);

        Assert.Equal(
            "$Codex_Ent_Bacterial_01_G_Name;",
            state.VariantId);
    }
    [Fact]
    public void Reconstruct_SupercruiseExit_PreservesCurrentBodyIdentity()
    {
        string[] journalLines =
        {
            """
            {
                "timestamp":"2026-08-09T12:00:00Z",
                "event":"SupercruiseExit",
                "StarSystem":"Test System",
                "SystemAddress":123456789,
                "Body":"Test System 2 a",
                "BodyID":7
            }
            """
        };

        var reconstructor =
            new CommanderStateReconstructor();

        CommanderState state =
            reconstructor.Reconstruct(
                journalLines);

        Assert.Equal(
            123456789,
            state.CurrentSystemAddress);

        Assert.Equal(
            7,
            state.CurrentBodyId);
    }


    [Fact]
    public void Reconstruct_NewerSupercruiseEntry_DoesNotResurrectOlderBodyIdentity()
    {
        string[] journalLines =
        {
            """
            {
                "timestamp":"2026-08-09T11:00:00Z",
                "event":"ScanOrganic",
                "ScanType":"Sample",
                "Species_Localised":"Test Species",
                "SystemAddress":123456789,
                "Body":7
            }
            """,

            """
            {
                "timestamp":"2026-08-09T12:00:00Z",
                "event":"SupercruiseEntry",
                "StarSystem":"Test System"
            }
            """
        };

        var reconstructor =
            new CommanderStateReconstructor();

        CommanderState state =
            reconstructor.Reconstruct(
                journalLines);

        Assert.Equal(
            "In system",
            state.Location);

        Assert.Null(
            state.CurrentSystemAddress);

        Assert.Null(
            state.CurrentBodyId);
    }


    [Fact]
    public void Reconstruct_OlderUnfinishedOrganicScan_DoesNotOverrideNewerEmbarkActivity()
    {
        string[] journalLines =
        {
        """
        {
            "timestamp":"2026-08-02T15:57:07Z",
            "event":"ScanOrganic",
            "ScanType":"Sample",
            "Species_Localised":"Bacterium Aurasus"
        }
        """,
        """
        {
            "timestamp":"2026-08-02T16:50:01Z",
            "event":"Embark",
            "SRV":false,
            "OnPlanet":true,
            "Body":"Wregoe QH-G c25-8 1 b"
        }
        """
    };

        var reconstructor =
            new CommanderStateReconstructor();

        CommanderState state =
            reconstructor.Reconstruct(
                journalLines);

        Assert.Equal(
            CommanderActivity.Idle,
            state.Activity);

        Assert.Equal(
            2,
            state.SampleProgress.Completed);

        Assert.Equal(
            3,
            state.SampleProgress.Required);
    }
    [Fact]
public void Reconstruct_FreshLoginAfterHistoricalUnfinishedScan_DoesNotResumeSamplingActivity()
{
    string[] journalLines =
    {
        """
        {
            "timestamp":"2026-08-01T20:00:00Z",
            "event":"ScanOrganic",
            "ScanType":"Sample",
            "Species_Localised":"Bacterium Aurasus"
        }
        """,
        """
        {
            "timestamp":"2026-08-02T15:47:53Z",
            "event":"LoadGame",
            "Ship":"ExplorationSuit_Class1",
            "Ship_Localised":"Artemis Suit"
        }
        """,
        """
        {
            "timestamp":"2026-08-02T15:48:13Z",
            "event":"Location",
            "OnFoot":true,
            "Body":"Wregoe QH-G c25-8 1 b"
        }
        """
    };

    var reconstructor =
        new CommanderStateReconstructor();

    CommanderState state =
        reconstructor.Reconstruct(
            journalLines);

    Assert.Equal(
        CommanderActivity.Idle,
        state.Activity);

    Assert.Equal(
        2,
        state.SampleProgress.Completed);

    Assert.Equal(
        3,
        state.SampleProgress.Required);
}

    [Fact]
    public void Reconstruct_FreshLoginOnFootWithoutCoordinates_PreservesCurrentBodyIdentity()
    {
        string[] journalLines =
        {
            """
            {
                "timestamp":"2026-08-09T21:40:02Z",
                "event":"LoadGame",
                "Ship":"ExplorationSuit_Class1",
                "Ship_Localised":"Artemis Suit"
            }
            """,

            """
            {
                "timestamp":"2026-08-09T21:40:10Z",
                "event":"Location",
                "Docked":false,
                "OnFoot":true,
                "StarSystem":"HIP 63141",
                "SystemAddress":10494249331,
                "Body":"HIP 63141 BC 1 h",
                "BodyID":52,
                "BodyType":"Planet"
            }
            """
        };

        var reconstructor =
            new CommanderStateReconstructor();

        CommanderState state =
            reconstructor.Reconstruct(
                journalLines);

        Assert.Equal(
            CommanderStatus.OnFoot,
            state.Status);

        Assert.Equal(
            "HIP 63141",
            state.CurrentSystem);

        Assert.Equal(
            "Surface of HIP 63141 BC 1 h",
            state.Location);

        Assert.Equal(
            10494249331,
            state.CurrentSystemAddress);

        Assert.Equal(
            52,
            state.CurrentBodyId);
    }


    [Fact]
    public void Reconstruct_NewerScanOrganicRawIdentifiersWinOverOlderScan()
    {
        string[] journalLines =
        {
            """
            {
                "event":"ScanOrganic",
                "ScanType":"Sample",
                "Genus":"$Codex_Test_Old_Genus;",
                "Genus_Localised":"Old Genus",
                "Species":"$Codex_Test_Old_Species;",
                "Species_Localised":"Old Species",
                "Variant":"$Codex_Test_Old_Variant;",
                "Variant_Localised":"Old Variant"
            }
            """,
            """
            {
                "event":"ScanOrganic",
                "ScanType":"Log",
                "Genus":"$Codex_Test_New_Genus;",
                "Genus_Localised":"New Genus",
                "Species":"$Codex_Test_New_Species;",
                "Species_Localised":"New Species",
                "Variant":"$Codex_Test_New_Variant;",
                "Variant_Localised":"New Variant"
            }
            """
        };

        var reconstructor =
            new CommanderStateReconstructor();

        CommanderState state =
            reconstructor.Reconstruct(
                journalLines);

        Assert.Equal(
            "$Codex_Test_New_Genus;",
            state.GenusId);

        Assert.Equal(
            "$Codex_Test_New_Species;",
            state.SpeciesId);

        Assert.Equal(
            "$Codex_Test_New_Variant;",
            state.VariantId);
    }

    [Fact]
    public void Reconstruct_EncodedWakeData_DoesNotInventMaterialProspecting()
    {
        string[] journalLines =
        {
            """
            {
                "timestamp":"2026-08-15T02:51:53Z",
                "event":"MaterialCollected",
                "Category":"Encoded",
                "Name":"wakesolutions",
                "Name_Localised":"Strange Wake Solutions",
                "Count":3
            }
            """
        };

        var reconstructor =
            new CommanderStateReconstructor();

        CommanderState state =
            reconstructor.Reconstruct(
                journalLines);

        Assert.NotEqual(
            CommanderActivity.MaterialProspecting,
            state.Activity);
    }

    [Fact]
    public void Reconstruct_ManufacturedUssSalvage_DoesNotInventMaterialProspecting()
    {
        string[] journalLines =
        {
            """
            {
                "timestamp":"2026-08-15T02:27:03Z",
                "event":"MaterialCollected",
                "Category":"Manufactured",
                "Name":"mechanicalscrap",
                "Name_Localised":"Mechanical Scrap",
                "Count":3
            }
            """
        };

        var reconstructor =
            new CommanderStateReconstructor();

        CommanderState state =
            reconstructor.Reconstruct(
                journalLines);

        Assert.NotEqual(
            CommanderActivity.MaterialProspecting,
            state.Activity);
    }
}
