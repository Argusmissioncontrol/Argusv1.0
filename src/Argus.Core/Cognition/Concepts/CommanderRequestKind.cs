namespace Argus.Core.Cognition.Concepts;

/// <summary>
/// Operation UNDERSTANDING:
///
/// Identifies the broad semantic kind of request the Commander
/// is making of ARGUS.
///
/// This does not perform judgement, grant operational authority,
/// or decide how ARGUS should respond.
///
/// Additional request kinds should be introduced only when
/// accepted scenarios prove they are necessary.
/// </summary>
public enum CommanderRequestKind
{
    Unknown,
    OperationalIntent,
    InformationRequest,
    MemoryRequest,
    GuidanceRequest
}
