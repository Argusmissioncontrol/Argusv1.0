using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Understanding;
using Xunit;

namespace Argus.Core.Tests.Cognition.Understanding;

/// <summary>
/// FM-007 / FM-008 conversational Understanding boundary.
///
/// These tests prove meaning only.
///
/// They do not grant conversational authority, perform Judgement, invoke
/// Expression, or make a language model Commander-facing.
/// </summary>
public sealed class CommanderConversationInterpreterTests
{
    [Fact]
    public void Interpret_TellMeAJoke_IdentifiesCasualInteraction()
    {
        var interpreter =
            new CommanderConversationInterpreter();

        var utterance =
            new CommanderUtterance(
                "Tell me a joke.");


        CommanderConversationInterpretation result =
            interpreter.Interpret(
                utterance);


        Assert.Equal(
            CommanderConversationRequestKind.CasualInteraction,
            result.Kind);
    }


    [Fact]
    public void Interpret_MushroomPieRecipe_IdentifiesGenericTaskRequest()
    {
        var interpreter =
            new CommanderConversationInterpreter();

        var utterance =
            new CommanderUtterance(
                "Give me a recipe for mushroom pie.");


        CommanderConversationInterpretation result =
            interpreter.Interpret(
                utterance);


        Assert.Equal(
            CommanderConversationRequestKind.GenericTaskRequest,
            result.Kind);
    }


    [Fact]
    public void Interpret_UnprovenConversation_RemainsUnknown()
    {
        var interpreter =
            new CommanderConversationInterpreter();

        var utterance =
            new CommanderUtterance(
                "Explain quantum chromodynamics.");


        CommanderConversationInterpretation result =
            interpreter.Interpret(
                utterance);


        Assert.Equal(
            CommanderConversationRequestKind.Unknown,
            result.Kind);
    }
}