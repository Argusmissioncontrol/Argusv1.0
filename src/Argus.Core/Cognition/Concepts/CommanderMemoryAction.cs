namespace Argus.Core.Cognition.Concepts;

/// <summary>
/// Operation UNDERSTANDING:
///
/// Identifies what the Commander is asking ARGUS Memory to do.
///
/// This is interpreted meaning only.
///
/// It does not identify the factual referent, create or persist Memory,
/// grant authority, change an objective, or decide whether ARGUS should
/// communicate.
/// </summary>
public enum CommanderMemoryAction
{
    Unknown,

    Remember,

    Forget
}
