using Argus.Core.Cognition.Concepts;

namespace Argus.Core.Cognition.Understanding;

/// <summary>
/// Operation UNDERSTANDING:
///
/// Identifies conversational request meaning after established specialised
/// Commander-request paths have had the opportunity to handle the utterance.
///
/// Initial accepted scenarios:
///
/// - FM-007: casual conversational interaction;
/// - FM-008: complete generic-assistant task request.
///
/// This interpreter does not perform Judgement.
///
/// In particular, identifying a GenericTaskRequest does not authorise ARGUS
/// or any downstream model to perform that task.
///
/// Recognition remains deliberately bounded to accepted scenarios rather than
/// attempting broad conversational inference.
/// </summary>
public sealed class CommanderConversationInterpreter
{
    public CommanderConversationInterpretation Interpret(
        CommanderUtterance utterance)
    {
        ArgumentNullException.ThrowIfNull(
            utterance);


        string text =
            NormalizeSurfaceText(
                utterance.Text);


        // FM-007.
        //
        // Understanding identifies a casual conversational request only.
        //
        // Whether ARGUS is currently permitted to engage, and how much
        // response scope is authorised, remain Judgement responsibilities.
        if (text == "tell me a joke")
        {
            return new CommanderConversationInterpretation(
                CommanderConversationRequestKind.CasualInteraction);
        }


        // FM-008.
        //
        // Understanding identifies that the Commander is asking ARGUS to
        // perform a complete generic task outside currently established
        // ARGUS capability.
        //
        // Classification does not grant authority to fulfil any part of it.
        if (text == "give me a recipe for mushroom pie")
        {
            return new CommanderConversationInterpretation(
                CommanderConversationRequestKind.GenericTaskRequest);
        }


        return CommanderConversationInterpretation.Unknown;
    }


    /// <summary>
    /// Normalizes only non-semantic outer sentence surface required by the
    /// accepted deterministic scenarios.
    ///
    /// At most one terminal question mark or period is removed.
    ///
    /// This is not tokenization, fuzzy matching, paraphrase recognition,
    /// semantic inference or model-backed Understanding.
    /// </summary>
    private static string NormalizeSurfaceText(
        string text)
    {
        string normalized =
            text
                .Trim()
                .ToLowerInvariant();


        if (
            normalized.Length > 0 &&
            (
                normalized[^1] == '?' ||
                normalized[^1] == '.'
            )
        )
        {
            return normalized[..^1];
        }


        return normalized;
    }
}