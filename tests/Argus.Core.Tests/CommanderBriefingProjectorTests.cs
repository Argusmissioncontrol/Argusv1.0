using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;

public class CommanderBriefingProjectorTests
{
    [Fact]
    public void Project_FormatsKnownCommanderState()
    {
        var state = new CommanderState();

        state.SetStatus(CommanderStatus.OnFoot);
        state.SetLocation("Surface of Synuefe PX-J c25-8 1 a");
        state.SetCurrentSystem("Synuefe PX-J c25-8");
        state.SetActivity(CommanderActivity.BiologicalSampling);
        state.SetSpecies("Bacterium");
        state.SetSampleProgress(
            new ExobiologySampleProgress(
    Completed: 2,
    Required: 3));

        var projector = new CommanderBriefingProjector();

        var briefing = projector.Project(state);

        Assert.Equal("On foot", briefing.Status);
        Assert.Equal(
            "Surface of Synuefe PX-J c25-8 1 a",
            briefing.Location);
        Assert.Equal(
            "Synuefe PX-J c25-8",
            briefing.System);
        Assert.Equal(
            "Biological sampling",
            briefing.Activity);
        Assert.Equal("Bacterium", briefing.Species);
        Assert.Equal("2 of 3", briefing.Progress);
    }
}