using System.Text.Json;
using Argus.Core.Cognition;
using Argus.Core.Cognition.Concepts;

namespace Argus.Core.Tests.Cognition.Pipeline;

public sealed class ExobiologyHoldingsCognitivePipelineTests
{
    [Fact]
    public void ProcessWithInformationKnowledge_FieldValidatedExpeditionAnswers23303200()
    {
        var holdings =
            new UnsoldBiologicalHoldingsKnowledge();

        holdings.Observe(
            new[]
            {
                Analyse(
                    "2026-08-14T01:00:01Z",
                    "$Codex_Ent_Tussocks_04_Name;"),

                Analyse(
                    "2026-08-14T01:00:02Z",
                    "$Codex_Ent_Shrubs_01_Name;"),

                Analyse(
                    "2026-08-14T01:00:03Z",
                    "$Codex_Ent_Bacterial_06_Name;"),

                Analyse(
                    "2026-08-14T01:00:04Z",
                    "$Codex_Ent_Cactoid_02_Name;"),

                Analyse(
                    "2026-08-14T01:00:05Z",
                    "$Codex_Ent_Stratum_02_Name;"),

                Analyse(
                    "2026-08-14T01:00:06Z",
                    "$Codex_Ent_Stratum_01_Name;"),

                Analyse(
                    "2026-08-14T01:00:07Z",
                    "$Codex_Ent_Tubus_05_Name;"),

                Analyse(
                    "2026-08-14T01:00:08Z",
                    "$Codex_Ent_Bacterial_05_Name;"),

                Analyse(
                    "2026-08-14T01:00:09Z",
                    "$Codex_Ent_Fonticulus_02_Name;"),

                Analyse(
                    "2026-08-14T01:00:10Z",
                    "$Codex_Ent_Bacterial_05_Name;"),

                Analyse(
                    "2026-08-14T01:00:11Z",
                    "$Codex_Ent_Fonticulus_02_Name;")
            });

        var pipeline =
            new CognitivePipeline();


        CognitivePipelineResult result =
            pipeline.ProcessWithInformationKnowledge(
                "How much are we sitting on in exoscans?",
                new CommanderState(),
                holdings);


        Assert.Equal(
            "We're sitting on 23,303,200 credits in catalogue base value, before bonuses.",
            result.Communication);

        Assert.Null(
            result.Judgement);
    }


    [Fact]
    public void ProcessWithInformationKnowledge_NoHoldingsReportsKnownEmptyLedger()
    {
        var pipeline =
            new CognitivePipeline();

        var holdings =
            new UnsoldBiologicalHoldingsKnowledge();


        CognitivePipelineResult result =
            pipeline.ProcessWithInformationKnowledge(
                "What are the biologicals worth with no bonus?",
                new CommanderState(),
                holdings);


        Assert.Equal(
            "We don't currently have any completed unsold exobiology data.",
            result.Communication);

        Assert.Null(
            result.Judgement);
    }


    [Fact]
    public void Process_WithoutHoldingsKnowledge_DoesNotInventExpeditionValue()
    {
        var pipeline =
            new CognitivePipeline();


        CognitivePipelineResult result =
            pipeline.Process(
                "How much are we sitting on in exoscans?",
                new CommanderState());


        Assert.Equal(
            "Exact unsold exobiology value is unavailable.",
            result.Communication);

        Assert.Null(
            result.Judgement);
    }


    private static string Analyse(
        string timestamp,
        string speciesId)
    {
        return JsonSerializer.Serialize(
            new
            {
                timestamp,
                @event = "ScanOrganic",
                ScanType = "Analyse",
                Genus =
                    "$Codex_Ent_Bacterial_Genus_Name;",
                Genus_Localised =
                    "Biological",
                Species =
                    speciesId,
                Species_Localised =
                    speciesId,
                Variant =
                    $"{speciesId}_Variant;",
                Variant_Localised =
                    $"{speciesId} Variant"
            });
    }
}
