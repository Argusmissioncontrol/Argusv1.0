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
/// These tests do not resolve factual referents, create Memory or grant
/// authority.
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
    public void Interpret_ExplicitReturnLocationRequest_SeparatesMemoryMeaning()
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
            CommanderMemoryAction.Remember,
            result.MemoryRequest.Action);

        Assert.Equal(
            CommanderMemoryReferent.ContextualPlace,
            result.MemoryRequest.Referent);

        Assert.Equal(
            CommanderMemorySignificance.ReturnLater,
            result.MemoryRequest.Significance);

        Assert.Equal(
            CommanderMemoryRequest.RememberCurrentLocationForReturn,
            result.MemoryRequest);
    }


    [Fact]
    public void Interpret_RememberThisPlace_ReturnsMemoryWithoutFutureSignificance()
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
            CommanderRequestKind.MemoryRequest,
            result.Kind);

        Assert.Equal(
            CommanderMemoryAction.Remember,
            result.MemoryRequest.Action);

        Assert.Equal(
            CommanderMemoryReferent.ContextualPlace,
            result.MemoryRequest.Referent);

        Assert.Equal(
            CommanderMemorySignificance.Unknown,
            result.MemoryRequest.Significance);
    }


    [Fact]
    public void Interpret_RememberThisSystem_ReturnsCurrentSystemReferent()
    {
        var utterance =
            new CommanderUtterance(
                "Remember this system.");

        var interpreter =
            new CommanderRequestInterpreter();


        CommanderRequestInterpretation result =
            interpreter.Interpret(
                utterance);


        Assert.Equal(
            CommanderRequestKind.MemoryRequest,
            result.Kind);

        Assert.Equal(
            CommanderMemoryAction.Remember,
            result.MemoryRequest.Action);

        Assert.Equal(
            CommanderMemoryReferent.CurrentSystem,
            result.MemoryRequest.Referent);

        Assert.Equal(
            CommanderMemorySignificance.Unknown,
            result.MemoryRequest.Significance);
    }


    [Fact]
    public void Interpret_RememberThisPlanet_ReturnsContextualBodyReferent()
    {
        var utterance =
            new CommanderUtterance(
                "Remember this planet.");

        var interpreter =
            new CommanderRequestInterpreter();


        CommanderRequestInterpretation result =
            interpreter.Interpret(
                utterance);


        Assert.Equal(
            CommanderRequestKind.MemoryRequest,
            result.Kind);

        Assert.Equal(
            CommanderMemoryAction.Remember,
            result.MemoryRequest.Action);

        Assert.Equal(
            CommanderMemoryReferent.ContextualBody,
            result.MemoryRequest.Referent);

        Assert.Equal(
            CommanderMemorySignificance.Unknown,
            result.MemoryRequest.Significance);
    }


    [Fact]
    public void Interpret_UnsupportedMemoryReferent_RemainsUnknown()
    {
        var utterance =
            new CommanderUtterance(
                "Remember this ship.");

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
