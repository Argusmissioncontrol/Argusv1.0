using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;

namespace Argus.Core.Cognition.Judgement;

/// <summary>
/// Operation JUDGEMENT:
///
/// Immutable context for Commander-originated conversational Judgement.
///
/// Interpretation supplies already-understood conversational meaning.
///
/// Attention identifies the current primary cognitive focus.
///
/// Availability describes whether ordinary non-critical communication is
/// suitable for the Commander's current workload.
///
/// This context does not itself grant authority or generate dialogue.
/// </summary>
public sealed record ConversationJudgementContext(
    CommanderConversationInterpretation Interpretation,
    AttentionTarget Attention,
    CommanderAvailability Availability);