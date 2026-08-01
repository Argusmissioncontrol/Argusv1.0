using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Understanding;
using Xunit;

namespace Argus.Core.Tests.Cognition.Understanding;

/// <summary>
/// Operation UNDERSTANDING:
///
/// Verifies broad Commander-request classification before
/// specialised operational or informational handling.
///
/// C-001 proves that a real gameplay question about current
/// exobiology sample progress is recognised as an information
/// request rather than operational intent.
/// </summary>
public sealed class CommanderRequestInterpreterTests
{
    [Fact]
    public void Interpret_HowManySamplesLeft_ReturnsExobiologyProgressRequest()
    {
        var utterance =
            new CommanderUtterance(
                "how many samples left?");

        var interpreter =
            new CommanderRequestInterpreter();

        CommanderRequestInterpretation result =
            interpreter.Interpret(utterance);

        Assert.Equal(
            CommanderRequestKind.InformationRequest,
            result.Kind);

        Assert.Equal(
            InformationSubject.ExobiologySampleProgress,
            result.InformationSubject);
    }
}