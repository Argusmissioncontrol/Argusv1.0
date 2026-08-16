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
///
/// LastPinnedLocation refers only to the most recently successfully created
/// remembered-location pin. It does not refer to return-location Memory,
/// Commander State, current navigation selection, or any other Memory domain.
/// </summary>
public enum CommanderMemoryReferent
{
    Unknown,

    ContextualPlace,

    CurrentSystem,

    ContextualBody,

    LastPinnedLocation
}
