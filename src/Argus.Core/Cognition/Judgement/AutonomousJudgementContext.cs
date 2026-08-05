using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;

namespace Argus.Core.Cognition.Judgement;

// -----------------------------------------------------------------------------
// Operation COGNITION
//
// Autonomous judgement input.
//
// Represents situations noticed by ARGUS itself rather than requested by the
// Commander.
//
// Attention identifies what currently owns cognitive focus.
//
// AttentionReason preserves why that focus was claimed.
//
// Availability describes suitability for ordinary non-critical communication.
//
// Judgement remains responsible for deciding behavioural significance.
// -----------------------------------------------------------------------------

public sealed record AutonomousJudgementContext(
    AttentionTarget Attention,
    AutonomousAttentionReason AttentionReason,
    CommanderAvailability Availability);