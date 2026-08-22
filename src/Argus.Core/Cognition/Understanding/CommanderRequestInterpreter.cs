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
/// - highest known biological signal count among active Sweep candidates.
///
/// Current bounded Memory language separates:
///
/// - the requested Memory action;
/// - the expressed referent;
/// - optional future significance.
///
/// Understanding does not resolve factual location identity.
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
            NormalizeSurfaceText(
                utterance.Text);


        if (text == "take me back there")
        {
            return new CommanderRequestInterpretation(
                CommanderRequestKind.GuidanceRequest,
                InformationSubject.Unknown,
                CommanderMemoryRequest.Unknown,
                CommanderGuidanceReferent.ReturnLocation);
        }


        if (text == "how many samples left")
        {
            return new CommanderRequestInterpretation(
                CommanderRequestKind.InformationRequest,
                InformationSubject.ExobiologySampleProgress);
        }


        if (
            text == "which one had the most biosignals" ||
            text == "which had the most biosignals" ||
            text == "which one had the most bio signals"
        )
        {
            return new CommanderRequestInterpretation(
                CommanderRequestKind.InformationRequest,
                InformationSubject.BiologicalSweepMostSignals);
        }


        if (
            text == "which one looks like the best hit" ||
            text == "which looks like the best hit" ||
            text == "which one looks most promising"
        )
        {
            return new CommanderRequestInterpretation(
                CommanderRequestKind.InformationRequest,
                InformationSubject.BiologicalSweepBestHit);
        }

        if (
            text == "which bio is closest to us" ||
            text == "which bio is nearest to us"
        )
        {
            return new CommanderRequestInterpretation(
                CommanderRequestKind.InformationRequest,
                InformationSubject.BiologicalSweepClosestCandidate);
        }


        if (
            text == "how much are we sitting on in exoscans" ||
            text == "what are the biologicals worth with no bonus" ||
            text == "what's our exobiology worth before bonuses")
        {
            return new CommanderRequestInterpretation(
                CommanderRequestKind.InformationRequest,
                InformationSubject.UnsoldExobiologyExpectedBaseValue);
        }


        if (text == "remember this place. i want to come back")
        {
            return MemoryRequest(
                CommanderMemoryReferent.ContextualPlace,
                CommanderMemorySignificance.ReturnLater);
        }


        if (text == "remember this place")
        {
            return MemoryRequest(
                CommanderMemoryReferent.ContextualPlace);
        }


        if (text == "remember this system")
        {
            return MemoryRequest(
                CommanderMemoryReferent.CurrentSystem);
        }


        if (text == "remember this planet")
        {
            return MemoryRequest(
                CommanderMemoryReferent.ContextualBody);
        }


        if (
            text == "forget last pin" ||
            text == "forget the last pin")
        {
            return ForgetMemoryRequest(
                CommanderMemoryReferent.LastPinnedLocation);
        }


        return new CommanderRequestInterpretation(
            CommanderRequestKind.Unknown,
            InformationSubject.Unknown);
    }


    /// <summary>
    /// Normalizes only non-semantic outer sentence surface for broad
    /// Commander-request classification.
    ///
    /// At most one terminal question mark or period is removed.
    ///
    /// Internal punctuation remains untouched.
    ///
    /// This does not perform tokenization, fuzzy matching, semantic inference
    /// or punctuation normalization for other Understanding responsibilities.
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

    private static CommanderRequestInterpretation MemoryRequest(
        CommanderMemoryReferent referent,
        CommanderMemorySignificance significance =
            CommanderMemorySignificance.Unknown)
    {
        return new CommanderRequestInterpretation(
            CommanderRequestKind.MemoryRequest,
            InformationSubject.Unknown,
            new CommanderMemoryRequest(
                CommanderMemoryAction.Remember,
                referent,
                significance));
    }


    private static CommanderRequestInterpretation ForgetMemoryRequest(
        CommanderMemoryReferent referent)
    {
        return new CommanderRequestInterpretation(
            CommanderRequestKind.MemoryRequest,
            InformationSubject.Unknown,
            new CommanderMemoryRequest(
                CommanderMemoryAction.Forget,
                referent,
                CommanderMemorySignificance.Unknown));
    }
}
