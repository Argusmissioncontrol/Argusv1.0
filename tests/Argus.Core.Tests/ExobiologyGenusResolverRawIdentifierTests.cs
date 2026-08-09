using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;

/// <summary>
/// Operation CODEX II:
///
/// Protect the boundary between Frontier's locale-independent ScanOrganic
/// identity and ARGUS-owned semantic genus identity.
///
/// Raw journal evidence outranks localized presentation text.
///
/// Legacy and xeno biology remain outside ExobiologyGenus until their semantic
/// model is deliberately earned.
/// </summary>
public sealed class ExobiologyGenusResolverRawIdentifierTests
{
    [Theory]
    [InlineData(
        "$Codex_Ent_Aleoids_Genus_Name;",
        ExobiologyGenus.Aleoida)]
    [InlineData(
        "$Codex_Ent_Bacterial_Genus_Name;",
        ExobiologyGenus.Bacterium)]
    [InlineData(
        "$Codex_Ent_Cactoid_Genus_Name;",
        ExobiologyGenus.Cactoida)]
    [InlineData(
        "$Codex_Ent_Clypeus_Genus_Name;",
        ExobiologyGenus.Clypeus)]
    [InlineData(
        "$Codex_Ent_Conchas_Genus_Name;",
        ExobiologyGenus.Concha)]
    [InlineData(
        "$Codex_Ent_Electricae_Genus_Name;",
        ExobiologyGenus.Electricae)]
    [InlineData(
        "$Codex_Ent_Fonticulus_Genus_Name;",
        ExobiologyGenus.Fonticulua)]
    [InlineData(
        "$Codex_Ent_Shrubs_Genus_Name;",
        ExobiologyGenus.Frutexa)]
    [InlineData(
        "$Codex_Ent_Fumerolas_Genus_Name;",
        ExobiologyGenus.Fumerola)]
    [InlineData(
        "$Codex_Ent_Fungoids_Genus_Name;",
        ExobiologyGenus.Fungoida)]
    [InlineData(
        "$Codex_Ent_Osseus_Genus_Name;",
        ExobiologyGenus.Osseus)]
    [InlineData(
        "$Codex_Ent_Recepta_Genus_Name;",
        ExobiologyGenus.Recepta)]
    [InlineData(
        "$Codex_Ent_Stratum_Genus_Name;",
        ExobiologyGenus.Stratum)]
    [InlineData(
        "$Codex_Ent_Tubus_Genus_Name;",
        ExobiologyGenus.Tubus)]
    [InlineData(
        "$Codex_Ent_Tussocks_Genus_Name;",
        ExobiologyGenus.Tussock)]
    public void Resolve_KnownRawOdysseyIdentifier_ReturnsSemanticGenus(
        string genusIdentifier,
        ExobiologyGenus expected)
    {
        ExobiologyGenus result =
            ExobiologyGenusResolver.Resolve(
                genusIdentifier,
                localizedGenus: null);

        Assert.Equal(
            expected,
            result);
    }


    [Fact]
    public void Resolve_HistoricFrontierClypeusTypo_ReturnsClypeus()
    {
        ExobiologyGenus result =
            ExobiologyGenusResolver.Resolve(
                "$Codex_Ent_Clepeus_Genus_Name;;",
                localizedGenus: null);

        Assert.Equal(
            ExobiologyGenus.Clypeus,
            result);
    }


    [Fact]
    public void Resolve_RawIdentifierOutranksConflictingLocalizedLabel()
    {
        ExobiologyGenus result =
            ExobiologyGenusResolver.Resolve(
                "$Codex_Ent_Bacterial_Genus_Name;",
                "Cactoida");

        Assert.Equal(
            ExobiologyGenus.Bacterium,
            result);
    }


    [Fact]
    public void Resolve_VerifiedRawRadicoidaIdentifier_ReturnsRadicoida()
    {
        ExobiologyGenus result =
            ExobiologyGenusResolver.Resolve(
                "$Codex_Ent_Ingensradices_Genus_Name;",
                localizedGenus: null);

        Assert.Equal(
            ExobiologyGenus.Radicoida,
            result);
    }


    [Fact]
    public void Resolve_VerifiedRawRadicoidaIdentifier_OutranksConflictingLocalizedLabel()
    {
        ExobiologyGenus result =
            ExobiologyGenusResolver.Resolve(
                "$Codex_Ent_Ingensradices_Genus_Name;",
                "Bacterium");

        Assert.Equal(
            ExobiologyGenus.Radicoida,
            result);
    }


    [Fact]
    public void Resolve_RadicoidaLocalizedFallback_RemainsCompatible()
    {
        ExobiologyGenus result =
            ExobiologyGenusResolver.Resolve(
                genusIdentifier: null,
                localizedGenus: "Radicoida");

        Assert.Equal(
            ExobiologyGenus.Radicoida,
            result);
    }


    [Fact]
    public void Resolve_LegacySampleableBiology_IsNotCoercedIntoOdysseyGenus()
    {
        ExobiologyGenus result =
            ExobiologyGenusResolver.Resolve(
                "$Codex_Ent_Ground_Struct_Ice_Name;",
                "Crystalline Shards");

        Assert.Equal(
            ExobiologyGenus.Unknown,
            result);
    }


    [Fact]
    public void Resolve_XenoBiology_IsNotCoercedIntoOdysseyGenus()
    {
        ExobiologyGenus result =
            ExobiologyGenusResolver.Resolve(
                "$Codex_Ent_Thargoid_Tower_Name;",
                "Thargoid Spires");

        Assert.Equal(
            ExobiologyGenus.Unknown,
            result);
    }


    [Fact]
    public void Reconstruct_RawGenusIdentifierResolvesSemanticGenusWithoutEnglishLabel()
    {
        string[] journalLines =
        {
            """
            {
                "timestamp":"2026-08-09T02:30:00Z",
                "event":"ScanOrganic",
                "ScanType":"Log",
                "Genus":"$Codex_Ent_Bacterial_Genus_Name;",
                "Genus_Localised":"Localized Bacterium Label",
                "Species":"$Codex_Ent_Bacterial_01_Name;",
                "Species_Localised":"Localized Species Label",
                "Variant":"$Codex_Ent_Bacterial_01_G_Name;",
                "Variant_Localised":"Localized Variant Label",
                "SystemAddress":123456789,
                "Body":4
            }
            """
        };

        var reconstructor =
            new CommanderStateReconstructor();

        CommanderState state =
            reconstructor.Reconstruct(
                journalLines);

        Assert.Equal(
            "$Codex_Ent_Bacterial_Genus_Name;",
            state.GenusId);

        Assert.Equal(
            "Localized Bacterium Label",
            state.Genus);

        Assert.Equal(
            ExobiologyGenus.Bacterium,
            state.GenusType);
    }


    [Fact]
    public void Reconstruct_KnownRawGenusIdentifierDoesNotRequireLocalizedGenus()
    {
        string[] journalLines =
        {
            """
            {
                "timestamp":"2026-08-09T02:31:00Z",
                "event":"ScanOrganic",
                "ScanType":"Log",
                "Genus":"$Codex_Ent_Tubus_Genus_Name;",
                "Species":"$Codex_Ent_Tubus_01_Name;",
                "SystemAddress":123456789,
                "Body":4
            }
            """
        };

        var reconstructor =
            new CommanderStateReconstructor();

        CommanderState state =
            reconstructor.Reconstruct(
                journalLines);

        Assert.Equal(
            "$Codex_Ent_Tubus_Genus_Name;",
            state.GenusId);

        Assert.Equal(
            ExobiologyGenus.Tubus,
            state.GenusType);

        Assert.Equal(
            CommanderBriefing.Unknown,
            state.Genus);
    }

    [Fact]
    public void Reconstruct_NewerRawOnlyIdentity_DoesNotBorrowOlderLocalizedIdentity()
    {
        string[] journalLines =
        {
            """
            {
                "timestamp":"2026-08-09T01:00:00Z",
                "event":"ScanOrganic",
                "ScanType":"Sample",
                "Genus":"$Codex_Ent_Cactoid_Genus_Name;",
                "Genus_Localised":"Cactoida",
                "Species":"$Codex_Test_Old_Cactoida_Species;",
                "Species_Localised":"Old Cactoida Species",
                "Variant":"$Codex_Test_Old_Cactoida_Variant;",
                "Variant_Localised":"Old Cactoida Variant"
            }
            """,

            """
            {
                "timestamp":"2026-08-09T02:00:00Z",
                "event":"ScanOrganic",
                "ScanType":"Log",
                "Genus":"$Codex_Ent_Tubus_Genus_Name;",
                "Species":"$Codex_Test_New_Tubus_Species;",
                "Variant":"$Codex_Test_New_Tubus_Variant;"
            }
            """
        };

        var reconstructor =
            new CommanderStateReconstructor();

        CommanderState state =
            reconstructor.Reconstruct(
                journalLines);

        Assert.Equal(
            "$Codex_Ent_Tubus_Genus_Name;",
            state.GenusId);

        Assert.Equal(
            ExobiologyGenus.Tubus,
            state.GenusType);

        Assert.Equal(
            CommanderBriefing.Unknown,
            state.Genus);

        Assert.Equal(
            "$Codex_Test_New_Tubus_Species;",
            state.SpeciesId);

        Assert.Equal(
            CommanderBriefing.Unknown,
            state.Species);

        Assert.Equal(
            "$Codex_Test_New_Tubus_Variant;",
            state.VariantId);

        Assert.Equal(
            CommanderBriefing.Unknown,
            state.Variant);

        Assert.Equal(
            1,
            state.SampleProgress.Completed);
    }


    [Fact]
    public void Reconstruct_NewerLocalizedOnlyIdentity_DoesNotBorrowOlderRawIdentity()
    {
        string[] journalLines =
        {
            """
            {
                "timestamp":"2026-08-09T01:00:00Z",
                "event":"ScanOrganic",
                "ScanType":"Sample",
                "Genus":"$Codex_Ent_Bacterial_Genus_Name;",
                "Genus_Localised":"Bacterium",
                "Species":"$Codex_Test_Old_Bacterium_Species;",
                "Species_Localised":"Old Bacterium Species",
                "Variant":"$Codex_Test_Old_Bacterium_Variant;",
                "Variant_Localised":"Old Bacterium Variant"
            }
            """,

            """
            {
                "timestamp":"2026-08-09T02:00:00Z",
                "event":"ScanOrganic",
                "ScanType":"Log",
                "Genus_Localised":"Radicoida",
                "Species_Localised":"Radicoida Unica",
                "Variant_Localised":"Radicoida Unica - Test Variant"
            }
            """
        };

        var reconstructor =
            new CommanderStateReconstructor();

        CommanderState state =
            reconstructor.Reconstruct(
                journalLines);

        Assert.Equal(
            CommanderBriefing.Unknown,
            state.GenusId);

        Assert.Equal(
            "Radicoida",
            state.Genus);

        Assert.Equal(
            ExobiologyGenus.Radicoida,
            state.GenusType);

        Assert.Equal(
            CommanderBriefing.Unknown,
            state.SpeciesId);

        Assert.Equal(
            "Radicoida Unica",
            state.Species);

        Assert.Equal(
            CommanderBriefing.Unknown,
            state.VariantId);

        Assert.Equal(
            "Radicoida Unica - Test Variant",
            state.Variant);

        Assert.Equal(
            1,
            state.SampleProgress.Completed);
    }
}