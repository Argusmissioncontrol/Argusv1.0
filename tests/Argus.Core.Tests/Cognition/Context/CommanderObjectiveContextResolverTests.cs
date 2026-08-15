using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;

namespace Argus.Core.Tests.Cognition.Context;

public sealed class CommanderObjectiveContextResolverTests
{
    [Fact]
    public void NewResolver_StartsUnknown()
    {
        var resolver =
            new CommanderObjectiveContextResolver();


        Assert.Equal(
            CommanderObjective.Unknown,
            resolver.Current.Objective);
    }


    [Fact]
    public void ExplicitBiologicalSearch_IsRetained()
    {
        var resolver =
            new CommanderObjectiveContextResolver();


        CommanderObjectiveContext result =
            resolver.Establish(
                CommanderObjective.BiologicalSearch);


        Assert.Equal(
            CommanderObjective.BiologicalSearch,
            result.Objective);

        Assert.Equal(
            CommanderObjective.BiologicalSearch,
            resolver.Current.Objective);
    }


    [Fact]
    public void NewExplicitObjective_ReplacesPreviousObjective()
    {
        var resolver =
            new CommanderObjectiveContextResolver();

        resolver.Establish(
            CommanderObjective.BiologicalSearch);


        CommanderObjectiveContext result =
            resolver.Establish(
                CommanderObjective.OpenExploration);


        Assert.Equal(
            CommanderObjective.OpenExploration,
            result.Objective);

        Assert.Equal(
            CommanderObjective.OpenExploration,
            resolver.Current.Objective);
    }


    [Fact]
    public void Clear_ReturnsObjectiveToUnknown()
    {
        var resolver =
            new CommanderObjectiveContextResolver();

        resolver.Establish(
            CommanderObjective.BiologicalSearch);


        CommanderObjectiveContext result =
            resolver.Clear();


        Assert.Equal(
            CommanderObjective.Unknown,
            result.Objective);

        Assert.Equal(
            CommanderObjective.Unknown,
            resolver.Current.Objective);
    }


    [Fact]
    public void Unknown_CannotMasqueradeAsExplicitClear()
    {
        var resolver =
            new CommanderObjectiveContextResolver();

        resolver.Establish(
            CommanderObjective.BiologicalSearch);


        Assert.Throws<ArgumentOutOfRangeException>(
            () =>
                resolver.Establish(
                    CommanderObjective.Unknown));


        Assert.Equal(
            CommanderObjective.BiologicalSearch,
            resolver.Current.Objective);
    }
}
