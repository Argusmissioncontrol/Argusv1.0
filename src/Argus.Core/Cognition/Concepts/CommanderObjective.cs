namespace Argus.Core.Cognition.Concepts;

/// <summary>
/// Describes the Commander's currently understood continuing objective.
///
/// This is not:
///
/// - current Activity;
/// - equipment capability;
/// - learned preference;
/// - an Elite mission;
/// - delegated operational authority.
///
/// Unknown means ARGUS does not currently know the continuing objective.
/// It is not an explicit "clear" command.
/// </summary>
public enum CommanderObjective
{
    Unknown,
    OpenExploration,
    BiologicalSearch
}
