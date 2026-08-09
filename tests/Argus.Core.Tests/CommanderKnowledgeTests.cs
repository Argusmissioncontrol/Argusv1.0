using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;

public class CommanderKnowledgeTests
{
    [Fact]
    public void PreserveAndRestore_RetainsKnownExobiologyState()
    {
        var knowledge = new CommanderKnowledge();

        var knownState = new CommanderState();

        knownState.SetGenusId(
            "$Codex_Ent_Bacterial_Genus_Name;");

        knownState.SetSpecies(
            "Test Species");

        knownState.SetSpeciesId(
            "$Codex_Ent_Bacterial_01_Name;");

        knownState.SetVariant(
            "Test Variant");

        knownState.SetVariantId(
            "$Codex_Ent_Bacterial_01_G_Name;");

        knownState.SetSampleProgress(
            new ExobiologySampleProgress(
                Completed: 2,
                Required: 3));

        knowledge.PreserveAndRestore(
            knownState);


        var freshState =
            new CommanderState();

        knowledge.PreserveAndRestore(
            freshState);


        Assert.Equal(
            "$Codex_Ent_Bacterial_Genus_Name;",
            freshState.GenusId);

        Assert.Equal(
            "Test Species",
            freshState.Species);

        Assert.Equal(
            "$Codex_Ent_Bacterial_01_Name;",
            freshState.SpeciesId);

        Assert.Equal(
            "Test Variant",
            freshState.Variant);

        Assert.Equal(
            "$Codex_Ent_Bacterial_01_G_Name;",
            freshState.VariantId);

        Assert.Equal(
            new ExobiologySampleProgress(
                Completed: 2,
                Required: 3),
            freshState.SampleProgress);


        knowledge.InvalidateVolatileExobiology();


        var invalidatedState =
            new CommanderState();

        knowledge.PreserveAndRestore(
            invalidatedState);


        Assert.Equal(
            CommanderBriefing.Unknown,
            invalidatedState.GenusId);

        Assert.Equal(
            CommanderBriefing.Unknown,
            invalidatedState.SpeciesId);

        Assert.Equal(
            CommanderBriefing.Unknown,
            invalidatedState.VariantId);

        Assert.False(
            invalidatedState.SampleProgress.IsKnown);
    }
}
