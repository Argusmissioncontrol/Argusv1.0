using System.Text.Json;

namespace Argus.Core.Tests;

public sealed class UnsoldBiologicalHoldingsKnowledgeTests
{
    [Fact]
    public void Observe_OnlyAnalyseCreatesCompletedHolding()
    {
        var knowledge =
            new UnsoldBiologicalHoldingsKnowledge();


        knowledge.Observe(
            new[]
            {
                ScanOrganic(
                    "2026-08-14T01:00:00Z",
                    "Log",
                    "$Codex_Ent_Bacterial_05_Name;",
                    "Bacterium Vesicula",
                    "$Codex_Ent_Bacterial_05_Tellurium_Name;",
                    "Bacterium Vesicula - Red"),

                ScanOrganic(
                    "2026-08-14T01:05:00Z",
                    "Sample",
                    "$Codex_Ent_Bacterial_05_Name;",
                    "Bacterium Vesicula",
                    "$Codex_Ent_Bacterial_05_Tellurium_Name;",
                    "Bacterium Vesicula - Red"),

                ScanOrganic(
                    "2026-08-14T01:10:00Z",
                    "Analyse",
                    "$Codex_Ent_Bacterial_05_Name;",
                    "Bacterium Vesicula",
                    "$Codex_Ent_Bacterial_05_Tellurium_Name;",
                    "Bacterium Vesicula - Red")
            });


        Assert.Single(
            knowledge.Holdings);

        Assert.Equal(
            1_000_000L,
            knowledge.ExpectedCatalogueBaseValue);
    }


    [Fact]
    public void Observe_DuplicateCompletedIdentityRemainsTwoOccurrences()
    {
        var knowledge =
            new UnsoldBiologicalHoldingsKnowledge();


        knowledge.Observe(
            new[]
            {
                ScanOrganic(
                    "2026-08-14T01:00:00Z",
                    "Analyse",
                    "$Codex_Ent_Fonticulus_02_Name;",
                    "Fonticulua Campestris",
                    "$Codex_Ent_Fonticulus_02_M_Name;",
                    "Fonticulua Campestris - Amethyst"),

                ScanOrganic(
                    "2026-08-14T02:00:00Z",
                    "Analyse",
                    "$Codex_Ent_Fonticulus_02_Name;",
                    "Fonticulua Campestris",
                    "$Codex_Ent_Fonticulus_02_M_Name;",
                    "Fonticulua Campestris - Amethyst")
            });


        Assert.Equal(
            2,
            knowledge.Count);

        Assert.Equal(
            2_000_000L,
            knowledge.ExpectedCatalogueBaseValue);
    }


    [Fact]
    public void Observe_SaleRemovesOneMatchingOccurrencePerBioDataRow()
    {
        var knowledge =
            new UnsoldBiologicalHoldingsKnowledge();


        knowledge.Observe(
            new[]
            {
                ScanOrganic(
                    "2026-08-14T01:00:00Z",
                    "Analyse",
                    "$Codex_Ent_Fonticulus_02_Name;",
                    "Fonticulua Campestris",
                    "$Codex_Ent_Fonticulus_02_M_Name;",
                    "Fonticulua Campestris - Amethyst"),

                ScanOrganic(
                    "2026-08-14T02:00:00Z",
                    "Analyse",
                    "$Codex_Ent_Fonticulus_02_Name;",
                    "Fonticulua Campestris",
                    "$Codex_Ent_Fonticulus_02_M_Name;",
                    "Fonticulua Campestris - Amethyst")
            });


        knowledge.Observe(
            new[]
            {
                SellOrganicData(
                    "2026-08-14T03:00:00Z",
                    (
                        "$Codex_Ent_Fonticulus_02_Name;",
                        "Fonticulua Campestris",
                        "$Codex_Ent_Fonticulus_02_M_Name;",
                        "Fonticulua Campestris - Amethyst"))
            });


        Assert.Single(
            knowledge.Holdings);

        Assert.Equal(
            1_000_000L,
            knowledge.ExpectedCatalogueBaseValue);
    }


    [Fact]
    public void Observe_DiedClearsCompletedHoldings()
    {
        var knowledge =
            new UnsoldBiologicalHoldingsKnowledge();


        knowledge.Observe(
            new[]
            {
                ScanOrganic(
                    "2026-08-14T01:00:00Z",
                    "Analyse",
                    "$Codex_Ent_Tubus_05_Name;",
                    "Tubus Compagibus",
                    "$Codex_Ent_Tubus_05_K_Name;",
                    "Tubus Compagibus - Maroon"),

                Died(
                    "2026-08-14T02:00:00Z")
            });


        Assert.Empty(
            knowledge.Holdings);

        Assert.Equal(
            0L,
            knowledge.ExpectedCatalogueBaseValue);
    }


    [Fact]
    public void Observe_UnknownCatalogueEntryMakesExactExpectedValueUnknown()
    {
        var knowledge =
            new UnsoldBiologicalHoldingsKnowledge();


        knowledge.Observe(
            new[]
            {
                ScanOrganic(
                    "2026-08-14T01:00:00Z",
                    "Analyse",
                    "$Codex_Ent_Bacterial_05_Name;",
                    "Bacterium Vesicula",
                    "$Codex_Ent_Bacterial_05_Tellurium_Name;",
                    "Bacterium Vesicula - Red"),

                ScanOrganic(
                    "2026-08-14T02:00:00Z",
                    "Analyse",
                    "$Codex_Ent_Imaginary_99_Name;",
                    "Unknown Test Biology",
                    "$Codex_Ent_Imaginary_99_A_Name;",
                    "Unknown Test Biology - Test")
            });


        Assert.Equal(
            2,
            knowledge.Count);

        Assert.False(
            knowledge.AllCatalogueValuesKnown);

        Assert.Equal(
            1_000_000L,
            knowledge.KnownCatalogueBaseSubtotal);

        Assert.Null(
            knowledge.ExpectedCatalogueBaseValue);
    }


    [Fact]
    public void Observe_ReplayingSameEvidenceIsIdempotent()
    {
        var knowledge =
            new UnsoldBiologicalHoldingsKnowledge();

        string evidence =
            ScanOrganic(
                "2026-08-14T01:00:00Z",
                "Analyse",
                "$Codex_Ent_Stratum_02_Name;",
                "Stratum Paleas",
                "$Codex_Ent_Stratum_02_K_Name;",
                "Stratum Paleas - Lime");


        knowledge.Observe(
            new[] { evidence });

        knowledge.Observe(
            new[] { evidence });


        Assert.Single(
            knowledge.Holdings);

        Assert.Equal(
            1_362_000L,
            knowledge.ExpectedCatalogueBaseValue);
    }

    [Fact]
    public void Observe_EveryCatalogueEntryResolvesForAnalyseEvidence()
    {
        var knowledge =
            new UnsoldBiologicalHoldingsKnowledge();


        IReadOnlyList<string> evidence =
            ExobiologyValueCatalogue.All
                .Select(
                    (entry, index) =>
                        ScanOrganic(
                            $"2026-08-14T{index / 3600:00}:{index / 60 % 60:00}:{index % 60:00}Z",
                            "Analyse",
                            $"{entry.SpeciesId}_Name;",
                            entry.SpeciesName,
                            $"{entry.SpeciesId}_Variant;",
                            $"{entry.SpeciesName} - Test"))
                .ToArray();


        knowledge.Observe(
            evidence);


        Assert.Equal(
            ExobiologyValueCatalogue.All.Count,
            knowledge.Count);

        Assert.True(
            knowledge.AllCatalogueValuesKnown);

        Assert.Equal(
            ExobiologyValueCatalogue.All
                .Sum(
                    entry =>
                        (long)entry.BaseValue),
            knowledge.ExpectedCatalogueBaseValue);
    }

    [Fact]
    public void Observe_FieldValidatedExpeditionManifestTotals23303200()
    {
        var knowledge =
            new UnsoldBiologicalHoldingsKnowledge();


        IReadOnlyList<string> expedition =
            FieldValidatedExpedition();


        knowledge.Observe(
            expedition);


        Assert.Equal(
            11,
            knowledge.Count);

        Assert.True(
            knowledge.AllCatalogueValuesKnown);

        Assert.Equal(
            23_303_200L,
            knowledge.ExpectedCatalogueBaseValue);
    }


    [Fact]
    public void Observe_FieldValidatedExpeditionSaleReconcilesAllElevenOccurrences()
    {
        var knowledge =
            new UnsoldBiologicalHoldingsKnowledge();


        knowledge.Observe(
            FieldValidatedExpedition());


        knowledge.Observe(
            new[]
            {
                SellOrganicData(
                    "2026-08-14T23:17:34Z",

                    (
                        "$Codex_Ent_Tussocks_04_Name;",
                        "Tussock Cultro",
                        "$Codex_Ent_Tussocks_04_G_Name;",
                        "Tussock Cultro - Lime"),

                    (
                        "$Codex_Ent_Shrubs_01_Name;",
                        "Frutexa Flabellum",
                        "$Codex_Ent_Shrubs_01_G_Name;",
                        "Frutexa Flabellum - Emerald"),

                    (
                        "$Codex_Ent_Bacterial_06_Name;",
                        "Bacterium Alcyoneum",
                        "$Codex_Ent_Bacterial_06_G_Name;",
                        "Bacterium Alcyoneum - Emerald"),

                    (
                        "$Codex_Ent_Cactoid_02_Name;",
                        "Cactoida Lapis",
                        "$Codex_Ent_Cactoid_02_G_Name;",
                        "Cactoida Lapis - Teal"),

                    (
                        "$Codex_Ent_Stratum_02_Name;",
                        "Stratum Paleas",
                        "$Codex_Ent_Stratum_02_K_Name;",
                        "Stratum Paleas - Lime"),

                    (
                        "$Codex_Ent_Stratum_01_Name;",
                        "Stratum Excutitus",
                        "$Codex_Ent_Stratum_01_K_Name;",
                        "Stratum Excutitus - Lime"),

                    (
                        "$Codex_Ent_Tubus_05_Name;",
                        "Tubus Compagibus",
                        "$Codex_Ent_Tubus_05_K_Name;",
                        "Tubus Compagibus - Maroon"),

                    (
                        "$Codex_Ent_Bacterial_05_Name;",
                        "Bacterium Vesicula",
                        "$Codex_Ent_Bacterial_05_Tellurium_Name;",
                        "Bacterium Vesicula - Red"),

                    (
                        "$Codex_Ent_Fonticulus_02_Name;",
                        "Fonticulua Campestris",
                        "$Codex_Ent_Fonticulus_02_M_Name;",
                        "Fonticulua Campestris - Amethyst"),

                    (
                        "$Codex_Ent_Bacterial_05_Name;",
                        "Bacterium Vesicula",
                        "$Codex_Ent_Bacterial_05_Technetium_Name;",
                        "Bacterium Vesicula - Gold"),

                    (
                        "$Codex_Ent_Fonticulus_02_Name;",
                        "Fonticulua Campestris",
                        "$Codex_Ent_Fonticulus_02_M_Name;",
                        "Fonticulua Campestris - Amethyst"))
            });


        Assert.Empty(
            knowledge.Holdings);

        Assert.Equal(
            0L,
            knowledge.ExpectedCatalogueBaseValue);
    }


    private static IReadOnlyList<string> FieldValidatedExpedition()
    {
        return new[]
        {
            ScanOrganic(
                "2026-08-14T01:00:01Z",
                "Analyse",
                "$Codex_Ent_Tussocks_04_Name;",
                "Tussock Cultro",
                "$Codex_Ent_Tussocks_04_G_Name;",
                "Tussock Cultro - Lime"),

            ScanOrganic(
                "2026-08-14T01:00:02Z",
                "Analyse",
                "$Codex_Ent_Shrubs_01_Name;",
                "Frutexa Flabellum",
                "$Codex_Ent_Shrubs_01_G_Name;",
                "Frutexa Flabellum - Emerald"),

            ScanOrganic(
                "2026-08-14T01:00:03Z",
                "Analyse",
                "$Codex_Ent_Bacterial_06_Name;",
                "Bacterium Alcyoneum",
                "$Codex_Ent_Bacterial_06_G_Name;",
                "Bacterium Alcyoneum - Emerald"),

            ScanOrganic(
                "2026-08-14T01:00:04Z",
                "Analyse",
                "$Codex_Ent_Cactoid_02_Name;",
                "Cactoida Lapis",
                "$Codex_Ent_Cactoid_02_G_Name;",
                "Cactoida Lapis - Teal"),

            ScanOrganic(
                "2026-08-14T01:00:05Z",
                "Analyse",
                "$Codex_Ent_Stratum_02_Name;",
                "Stratum Paleas",
                "$Codex_Ent_Stratum_02_K_Name;",
                "Stratum Paleas - Lime"),

            ScanOrganic(
                "2026-08-14T01:00:06Z",
                "Analyse",
                "$Codex_Ent_Stratum_01_Name;",
                "Stratum Excutitus",
                "$Codex_Ent_Stratum_01_K_Name;",
                "Stratum Excutitus - Lime"),

            ScanOrganic(
                "2026-08-14T01:00:07Z",
                "Analyse",
                "$Codex_Ent_Tubus_05_Name;",
                "Tubus Compagibus",
                "$Codex_Ent_Tubus_05_K_Name;",
                "Tubus Compagibus - Maroon"),

            ScanOrganic(
                "2026-08-14T01:00:08Z",
                "Analyse",
                "$Codex_Ent_Bacterial_05_Name;",
                "Bacterium Vesicula",
                "$Codex_Ent_Bacterial_05_Tellurium_Name;",
                "Bacterium Vesicula - Red"),

            ScanOrganic(
                "2026-08-14T01:00:09Z",
                "Analyse",
                "$Codex_Ent_Fonticulus_02_Name;",
                "Fonticulua Campestris",
                "$Codex_Ent_Fonticulus_02_M_Name;",
                "Fonticulua Campestris - Amethyst"),

            ScanOrganic(
                "2026-08-14T01:00:10Z",
                "Analyse",
                "$Codex_Ent_Bacterial_05_Name;",
                "Bacterium Vesicula",
                "$Codex_Ent_Bacterial_05_Technetium_Name;",
                "Bacterium Vesicula - Gold"),

            ScanOrganic(
                "2026-08-14T01:00:11Z",
                "Analyse",
                "$Codex_Ent_Fonticulus_02_Name;",
                "Fonticulua Campestris",
                "$Codex_Ent_Fonticulus_02_M_Name;",
                "Fonticulua Campestris - Amethyst")
        };
    }


    private static string ScanOrganic(
        string timestamp,
        string scanType,
        string speciesId,
        string species,
        string variantId,
        string variant)
    {
        return JsonSerializer.Serialize(
            new
            {
                timestamp,
                @event = "ScanOrganic",
                ScanType = scanType,
                Genus = "$Codex_Ent_Bacterial_Genus_Name;",
                Genus_Localised = "Biological",
                Species = speciesId,
                Species_Localised = species,
                Variant = variantId,
                Variant_Localised = variant
            });
    }


    private static string SellOrganicData(
        string timestamp,
        params (
            string SpeciesId,
            string Species,
            string VariantId,
            string Variant)[] sold)
    {
        object[] bioData =
            sold
                .Select(
                    record =>
                        (object)new
                        {
                            Species = record.SpeciesId,
                            Species_Localised = record.Species,
                            Variant = record.VariantId,
                            Variant_Localised = record.Variant,
                            Value = 0,
                            Bonus = 0
                        })
                .ToArray();


        return JsonSerializer.Serialize(
            new
            {
                timestamp,
                @event = "SellOrganicData",
                MarketID = 123456789,
                BioData = bioData
            });
    }


    private static string Died(
        string timestamp)
    {
        return JsonSerializer.Serialize(
            new
            {
                timestamp,
                @event = "Died"
            });
    }
}
