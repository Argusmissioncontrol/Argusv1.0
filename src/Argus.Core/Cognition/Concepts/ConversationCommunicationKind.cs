namespace Argus.Core.Cognition.Concepts;

/// <summary>
/// Operation COMMUNICATION:
///
/// Identifies the semantic conversational result ARGUS intends the Commander
/// to receive after Understanding and Judgement have completed.
///
/// These are not wording templates.
///
/// They do not grant authority.
///
/// They describe only currently accepted semantic communication acts.
///
/// Additional kinds must be earned by accepted scenarios.
/// </summary>
public enum ConversationCommunicationKind
{
    Unknown,

    BriefJoke,

    GenericTaskDeflection
}