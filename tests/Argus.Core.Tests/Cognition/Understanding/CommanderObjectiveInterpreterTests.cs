using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Understanding;

namespace Argus.Core.Tests.Cognition.Understanding;

public sealed class CommanderObjectiveInterpreterTests
{
    [Fact]
    public void ExplicitBiologicalSearch_IsUnderstood()
    {
        CommanderObjective result =
            new CommanderObjectiveInterpreter()
                .Interpret(
                    new CommanderUtterance(
                        "I'm hunting biologicals for a while."));


        Assert.Equal(
            CommanderObjective.BiologicalSearch,
            result);
    }


    [Fact]
    public void BiologicalSearchVariant_IsUnderstood()
    {
        CommanderObjective result =
            new CommanderObjectiveInterpreter()
                .Interpret(
                    new CommanderUtterance(
                        "We're looking for bios for a while."));


        Assert.Equal(
            CommanderObjective.BiologicalSearch,
            result);
    }


    [Fact]
    public void ExplicitOpenExploration_IsUnderstood()
    {
        CommanderObjective result =
            new CommanderObjectiveInterpreter()
                .Interpret(
                    new CommanderUtterance(
                        "Let's just see what we find."));


        Assert.Equal(
            CommanderObjective.OpenExploration,
            result);
    }


    [Fact]
    public void ExplicitChangeOfPlan_ToOpenExploration_IsUnderstood()
    {
        CommanderObjective result =
            new CommanderObjectiveInterpreter()
                .Interpret(
                    new CommanderUtterance(
                        "Forget the bios. Let's just explore."));


        Assert.Equal(
            CommanderObjective.OpenExploration,
            result);
    }


    [Fact]
    public void OperationalDelegation_IsNotAContinuingObjective()
    {
        CommanderObjective result =
            new CommanderObjectiveInterpreter()
                .Interpret(
                    new CommanderUtterance(
                        "dock"));


        Assert.Equal(
            CommanderObjective.Unknown,
            result);
    }


    [Fact]
    public void InformationRequest_IsNotAContinuingObjective()
    {
        CommanderObjective result =
            new CommanderObjectiveInterpreter()
                .Interpret(
                    new CommanderUtterance(
                        "how many samples left?"));


        Assert.Equal(
            CommanderObjective.Unknown,
            result);
    }


    [Theory]
    [InlineData("I've got my Artemis suit on.")]
    [InlineData("I've got the sampler out.")]
    [InlineData("I'm sampling this plant.")]
    public void CapabilityOrActivityLanguage_DoesNotInventContinuingObjective(
        string text)
    {
        CommanderObjective result =
            new CommanderObjectiveInterpreter()
                .Interpret(
                    new CommanderUtterance(
                        text));


        Assert.Equal(
            CommanderObjective.Unknown,
            result);
    }
}
