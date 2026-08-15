namespace Argus.Core.Cognition.Concepts;

/// <summary>
/// Operation UNDERSTANDING:
///
/// Identifies optional future significance expressed by the Commander alongside
/// a Memory request.
///
/// Significance describes why the remembered referent may matter later.
///
/// It does not grant permission to navigate, act, buy, sell, execute a
/// procedure, or communicate autonomously.
/// </summary>
public enum CommanderMemorySignificance
{
    Unknown,

    ReturnLater
}
