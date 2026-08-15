using System.Text.Json;

namespace Argus.Core.Tests;

public sealed class UnsoldBiologicalHoldingsCommanderBriefingServiceTests
{
    [Fact]
    public void RecoverUnsoldBiologicalHoldings_PopulatesKnowledgeWithoutMutatingCommanderState()
    {
        var service =
            new CommanderBriefingService();


        service.RecoverUnsoldBiologicalHoldings(
            new[]
            {
                Analyse(
                    "$Codex_Ent_Stratum_02_Name;",
                    "Stratum Paleas",
                    "$Codex_Ent_Stratum_02_K_Name;",
                    "Stratum Paleas - Lime")
            });


        Assert.Single(
            service.UnsoldBiologicalHoldings.Holdings);

        Assert.Equal(
            1_362_000L,
            service.UnsoldBiologicalHoldings.ExpectedCatalogueBaseValue);

        Assert.Equal(
            CommanderBriefing.Unknown,
            service.State.Species);

        Assert.False(
            service.State.SampleProgress.IsKnown);
    }


    [Fact]
    public void Build_LiveAnalyseUpdatesUnsoldBiologicalHoldings()
    {
        var service =
            new CommanderBriefingService();


        service.Build(
            new[]
            {
                Analyse(
                    "$Codex_Ent_Tubus_05_Name;",
                    "Tubus Compagibus",
                    "$Codex_Ent_Tubus_05_K_Name;",
                    "Tubus Compagibus - Maroon")
            });


        Assert.Single(
            service.UnsoldBiologicalHoldings.Holdings);

        Assert.Equal(
            7_774_700L,
            service.UnsoldBiologicalHoldings.ExpectedCatalogueBaseValue);
    }


    [Fact]
    public void Build_SellOrganicDataReconcilesHoldingThroughService()
    {
        var service =
            new CommanderBriefingService();


        service.Build(
            new[]
            {
                Analyse(
                    "$Codex_Ent_Tubus_05_Name;",
                    "Tubus Compagibus",
                    "$Codex_Ent_Tubus_05_K_Name;",
                    "Tubus Compagibus - Maroon")
            });


        Assert.Single(
            service.UnsoldBiologicalHoldings.Holdings);


        service.Build(
            new[]
            {
                SellOrganicData(
                    "$Codex_Ent_Tubus_05_Name;",
                    "Tubus Compagibus",
                    "$Codex_Ent_Tubus_05_K_Name;",
                    "Tubus Compagibus - Maroon")
            });


        Assert.Empty(
            service.UnsoldBiologicalHoldings.Holdings);

        Assert.Equal(
            0L,
            service.UnsoldBiologicalHoldings.ExpectedCatalogueBaseValue);
    }


    private static string Analyse(
        string speciesId,
        string species,
        string variantId,
        string variant)
    {
        return JsonSerializer.Serialize(
            new
            {
                timestamp = "2026-08-14T01:00:00Z",
                @event = "ScanOrganic",
                ScanType = "Analyse",
                Genus = "$Codex_Ent_Stratum_Genus_Name;",
                Genus_Localised = "Stratum",
                Species = speciesId,
                Species_Localised = species,
                Variant = variantId,
                Variant_Localised = variant
            });
    }


    private static string SellOrganicData(
        string speciesId,
        string species,
        string variantId,
        string variant)
    {
        return JsonSerializer.Serialize(
            new
            {
                timestamp = "2026-08-14T02:00:00Z",
                @event = "SellOrganicData",
                MarketID = 123456789,
                BioData =
                    new[]
                    {
                        new
                        {
                            Species = speciesId,
                            Species_Localised = species,
                            Variant = variantId,
                            Variant_Localised = variant,
                            Value = 0,
                            Bonus = 0
                        }
                    }
            });
    }
}
