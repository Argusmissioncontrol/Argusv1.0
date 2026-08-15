using Argus.Core.Cognition.Concepts;

namespace Argus.Core.Cognition.Understanding;

/// <summary>
/// Understands only explicit continuing Commander objectives.
///
/// This interpreter deliberately does not:
///
/// - interpret delegated operational intent;
/// - answer information requests;
/// - infer objective from equipment;
/// - infer objective from current Activity;
/// - learn preferences;
/// - grant operational authority.
///
/// Unknown means the utterance did not establish one of the currently accepted
/// continuing objectives.
/// </summary>
public sealed class CommanderObjectiveInterpreter
{
    public CommanderObjective Interpret(
        CommanderUtterance utterance)
    {
        ArgumentNullException.ThrowIfNull(
            utterance);


        string text =
            utterance.Text
                .Trim()
                .ToLowerInvariant();


        return text switch
        {
            "i'm hunting biologicals for a while." =>
                CommanderObjective.BiologicalSearch,

            "we're looking for bios for a while." =>
                CommanderObjective.BiologicalSearch,

            "let's just see what we find." =>
                CommanderObjective.OpenExploration,

            "forget the bios. let's just explore." =>
                CommanderObjective.OpenExploration,

            _ =>
                CommanderObjective.Unknown
        };
    }
}
