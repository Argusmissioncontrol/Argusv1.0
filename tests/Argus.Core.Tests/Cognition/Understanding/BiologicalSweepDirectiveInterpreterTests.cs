using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Understanding;

namespace Argus.Core.Tests.Cognition.Understanding;

public sealed class BiologicalSweepDirectiveInterpreterTests
{
    [Fact]
    public void ExplicitSweepDirective_ProducesStartMeaning()
    {
        var interpreter =
            new BiologicalSweepDirectiveInterpreter();


        BiologicalSweepDirective result =
            interpreter.Interpret(
                new CommanderUtterance(
                    "Keep track of bios while we're out here."));


        Assert.Equal(
            BiologicalSweepDirective.Start,
            result);
    }


    [Fact]
    public void UnrelatedLanguage_RemainsUnknown()
    {
        var interpreter =
            new BiologicalSweepDirectiveInterpreter();


        BiologicalSweepDirective result =
            interpreter.Interpret(
                new CommanderUtterance(
                    "How many jumps left?"));


        Assert.Equal(
            BiologicalSweepDirective.Unknown,
            result);
    }
}
