namespace Argus.Core.Cognition.Concepts;

/// <summary>
/// Operation UNDERSTANDING:
///
/// Identifies the kind of referent expressed by a Commander Memory request.
///
/// These values describe Commander meaning.
///
/// They do not establish factual identity.
///
/// In particular, ContextualBody does not decide whether the relevant body is
/// the Commander's authoritative current body or a fresh selected navigation
/// body. That requires downstream authoritative evidence and Context.
/// </summary>
public enum CommanderMemoryReferent
{
    Unknown,

    ContextualPlace,

    CurrentSystem,

    ContextualBody
}
