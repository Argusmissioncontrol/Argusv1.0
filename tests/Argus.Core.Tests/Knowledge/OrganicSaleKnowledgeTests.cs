using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;

public sealed class OrganicSaleKnowledgeTests
{
    [Fact]
    public void Observe_RealFrontierSale_PreservesValueAndBonusSeparately()
    {
        var knowledge =
            new OrganicSaleKnowledge();


        knowledge.Observe(
            new[]
            {
                """
                {
                    "timestamp":"2026-07-26T20:14:04Z",
                    "event":"SellOrganicData",
                    "MarketID":4348670723,
                    "BioData":[
                        {
                            "Genus":"$Codex_Ent_Fungoids_Genus_Name;",
                            "Genus_Localised":"Fungoida",
                            "Species":"$Codex_Ent_Fungoids_03_Name;",
                            "Species_Localised":"Fungoida Bullarum",
                            "Variant":"$Codex_Ent_Fungoids_03_Polonium_Name;",
                            "Variant_Localised":"Fungoida Bullarum - Mulberry",
                            "Value":3703200,
                            "Bonus":14812800
                        }
                    ]
                }
                """
            });


        OrganicSaleTransaction transaction =
            Assert.Single(
                knowledge.Transactions);


        OrganicSaleRecord record =
            Assert.Single(
                transaction.Records);


        Assert.Equal(
            ExobiologyGenus.Fungoida,
            record.GenusType);

        Assert.Equal(
            3_703_200,
            record.Value);

        Assert.Equal(
            14_812_800,
            record.Bonus);

        Assert.Equal(
            18_516_000,
            record.RealizedPayout);

        Assert.Equal(
            3_703_200,
            transaction.ValueTotal);

        Assert.Equal(
            14_812_800,
            transaction.BonusTotal);

        Assert.Equal(
            18_516_000,
            transaction.RealizedPayoutTotal);
    }


    [Fact]
    public void Observe_ReplayedSaleEvidence_IsIdempotent()
    {
        string evidence =
            """
            {
                "timestamp":"2026-07-27T01:45:43Z",
                "event":"SellOrganicData",
                "MarketID":4360388867,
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
            """;


        var knowledge =
            new OrganicSaleKnowledge();


        knowledge.Observe(
            new[]
            {
                evidence,
                evidence
            });


        Assert.Single(
            knowledge.Transactions);
    }


    [Fact]
    public void RecoverOrganicSales_DoesNotMutateCommanderState()
    {
        var service =
            new CommanderBriefingService();


        service.RecoverOrganicSales(
            new[]
            {
                """
                {
                    "timestamp":"2026-07-27T01:45:43Z",
                    "event":"SellOrganicData",
                    "MarketID":4360388867,
                    "BioData":[
                        {
                            "Genus":"$Codex_Ent_Tubus_Genus_Name;",
                            "Genus_Localised":"Tubus",
                            "Species":"$Codex_Ent_Tubus_05_Name;",
                            "Species_Localised":"Tubus Compagibus",
                            "Variant":"$Codex_Ent_Tubus_05_F_Name;",
                            "Variant_Localised":"Tubus Compagibus - Grey",
                            "Value":7774700,
                            "Bonus":0
                        }
                    ]
                }
                """
            });


        Assert.Single(
            service.OrganicSales.Transactions);

        Assert.Equal(
            CommanderBriefing.Unknown,
            service.State.Species);

        Assert.False(
            service.State.SampleProgress.IsKnown);
    }
}