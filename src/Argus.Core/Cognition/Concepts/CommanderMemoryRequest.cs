namespace Argus.Core.Cognition.Concepts;

/// <summary>
/// Operation UNDERSTANDING:
///
/// Identifies an explicit Commander request for ARGUS Memory.
///
/// This is interpreted meaning only.
///
/// It does not create Memory, establish location truth, persist data,
/// grant authority, change an objective, or decide whether ARGUS should
/// communicate.
///
/// Additional values should be introduced only when accepted scenarios
/// prove another distinct Commander Memory request is necessary.
/// </summary>
public enum CommanderMemoryRequest
{
    Unknown,

    RememberCurrentLocationForReturn
}
