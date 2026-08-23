namespace Argus.Core.Cognition.Concepts;

/// <summary>
/// Operation COMMUNICATION:
///
/// Structured semantic conversational Communication owned by ARGUS Cognition.
///
/// This is the meaning ARGUS intends to communicate.
///
/// It is not Commander-facing prose.
///
/// Expression may later render this established meaning naturally within the
/// authority and response scope already decided by Judgement.
/// </summary>
public sealed record ConversationCommunication(
    ConversationCommunicationKind Kind);