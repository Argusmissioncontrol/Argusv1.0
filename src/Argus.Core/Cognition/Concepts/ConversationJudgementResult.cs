namespace Argus.Core.Cognition.Concepts;

/// <summary>
/// Operation JUDGEMENT:
///
/// Completed conversation-specific Judgement.
///
/// Judgement preserves the ordinary behavioural decision.
///
/// Authority records whether ARGUS is permitted to participate
/// conversationally.
///
/// ResponseScope records the bounded semantic response ARGUS intends.
///
/// This contract contains no dialogue and grants no downstream model authority
/// beyond the established response scope.
/// </summary>
public sealed record ConversationJudgementResult(
    JudgementResult Judgement,
    ConversationAuthority Authority,
    ConversationResponseScope ResponseScope);