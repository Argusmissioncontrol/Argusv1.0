using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Understanding;
using Xunit;

namespace Argus.Core.Tests.Cognition;

public sealed class IntentInterpreterTests
{
    [Fact]
    public void Interpret_Dock_ReturnsDockIntent()
    {
        var utterance =
            new CommanderUtterance("dock");

        var interpreter =
            new IntentInterpreter();

        IntentInterpretation result =
            interpreter.Interpret(utterance);

        Assert.Equal(
            CommanderIntent.Dock,
            result.CandidateIntent);

        Assert.Equal(
            TargetClarity.Clear,
            result.TargetClarity);
    }
}