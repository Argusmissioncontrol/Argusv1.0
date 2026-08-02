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
        knownState.SetSpecies("Test Species");
        knownState.SetSampleProgress(
            new ExobiologySampleProgress(
                Completed: 2,
                Required: 3));

        knowledge.PreserveAndRestore(knownState);

        var freshState = new CommanderState();

        knowledge.PreserveAndRestore(freshState);

        Assert.Equal(
            "Test Species",
            freshState.Species);

        Assert.Equal(
            new ExobiologySampleProgress(
                Completed: 2,
                Required: 3),
            freshState.SampleProgress);
    }
}