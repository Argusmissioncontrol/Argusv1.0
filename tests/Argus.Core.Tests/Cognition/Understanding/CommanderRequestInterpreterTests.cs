using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Understanding;
using Xunit;

namespace Argus.Core.Tests.Cognition.Understanding;

/// <summary>
/// Operation UNDERSTANDING:
///
/// Verifies broad Commander-request classification before
/// specialised operational, informational or Memory handling.
///
/// Understanding proposes meaning only.
///
/// These tests do not create Memory or grant authority.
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
            interpreter.Interpret(
                utterance);


        Assert.Equal(
            CommanderRequestKind.InformationRequest,
            result.Kind);

        Assert.Equal(
            InformationSubject.ExobiologySampleProgress,
            result.InformationSubject);

        Assert.Equal(
            CommanderMemoryRequest.Unknown,
            result.MemoryRequest);
    }


    [Fact]
    public void Interpret_ExplicitReturnLocationRequest_ReturnsMemoryMeaning()
    {
        var utterance =
            new CommanderUtterance(
                "Remember this place. I want to come back.");

        var interpreter =
            new CommanderRequestInterpreter();


        CommanderRequestInterpretation result =
            interpreter.Interpret(
                utterance);


        Assert.Equal(
            CommanderRequestKind.MemoryRequest,
            result.Kind);

        Assert.Equal(
            InformationSubject.Unknown,
            result.InformationSubject);

        Assert.Equal(
            CommanderMemoryRequest.RememberCurrentLocationForReturn,
            result.MemoryRequest);
    }


    [Fact]
    public void Interpret_RememberThisPlaceWithoutReturnIntent_RemainsUnknown()
    {
        var utterance =
            new CommanderUtterance(
                "Remember this place.");

        var interpreter =
            new CommanderRequestInterpreter();


        CommanderRequestInterpretation result =
            interpreter.Interpret(
                utterance);


        Assert.Equal(
            CommanderRequestKind.Unknown,
            result.Kind);

        Assert.Equal(
            CommanderMemoryRequest.Unknown,
            result.MemoryRequest);
    }
}
