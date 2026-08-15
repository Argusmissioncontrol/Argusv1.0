using Argus.Core.Cognition.Concepts;

namespace Argus.Core.Cognition.Understanding;

/// <summary>
/// Operation UNDERSTANDING:
///
/// Classifies a Commander utterance at the broad request level
/// before specialised operational, informational or Memory handling.
///
/// Current deterministic information requests include:
///
/// - current exobiology sample progress;
/// - expected base value of completed unsold exobiology holdings.
///
/// Current deterministic Memory requests include:
///
/// - explicitly remembering the current location for a later return.
///
/// It does not perform judgement, access Commander State or Knowledge,
/// create or persist Memory, generate dialogue, or execute actions.
///
/// Future implementations may use deterministic parsing, a local
/// model, or a hosted model while preserving this contract.
/// </summary>
public sealed class CommanderRequestInterpreter
{
    public CommanderRequestInterpretation Interpret(
        CommanderUtterance utterance)
    {
        ArgumentNullException.ThrowIfNull(
            utterance);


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


        if (
            text == "how much are we sitting on in exoscans?" ||
            text == "what are the biologicals worth with no bonus?")
        {
            return new CommanderRequestInterpretation(
                CommanderRequestKind.InformationRequest,
                InformationSubject.UnsoldExobiologyExpectedBaseValue);
        }


        if (
            text == "remember this place. i want to come back." ||
            text == "remember this place. i want to come back")
        {
            return new CommanderRequestInterpretation(
                CommanderRequestKind.MemoryRequest,
                InformationSubject.Unknown,
                CommanderMemoryRequest.RememberCurrentLocationForReturn);
        }


        return new CommanderRequestInterpretation(
            CommanderRequestKind.Unknown,
            InformationSubject.Unknown);
    }
}
