using Argus.Core.Cognition.Concepts;

namespace Argus.Core.Cognition.Understanding;

/// <summary>
/// Operation UNDERSTANDING:
///
/// Classifies a Commander utterance at the broad request level
/// before specialised operational or informational handling.
///
/// This first implementation supports only accepted conversation
/// scenario C-001: requesting current exobiology sample progress.
///
/// It does not perform judgement, access Commander state,
/// generate dialogue, or execute actions.
///
/// Future implementations may use deterministic parsing, a local
/// model, or a hosted model while preserving this contract.
/// </summary>
public sealed class CommanderRequestInterpreter
{
    public CommanderRequestInterpretation Interpret(
        CommanderUtterance utterance)
    {
        string text =
            utterance.Text
                .Trim()
                .ToLowerInvariant();

        if (text == "how many samples left?")
        {
            return new CommanderRequestInterpretation(
                CommanderRequestKind.InformationRequest,
                InformationSubject.ExobiologySampleProgress);
        }

        return new CommanderRequestInterpretation(
            CommanderRequestKind.Unknown,
            InformationSubject.Unknown);
    }
}