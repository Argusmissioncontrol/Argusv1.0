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
// Significance preserves whether the understood situation is routine or
// noteworthy.
//
// Judgement remains responsible for deciding the behavioural outcome.
//
// Routine is the default significance so incomplete context fails toward
// restraint rather than unsolicited communication.
// -----------------------------------------------------------------------------

public sealed record AutonomousJudgementContext(
    AttentionTarget Attention,
    AutonomousAttentionReason AttentionReason,
    CommanderAvailability Availability,
    AutonomousAttentionSignificance Significance =
        AutonomousAttentionSignificance.Routine);