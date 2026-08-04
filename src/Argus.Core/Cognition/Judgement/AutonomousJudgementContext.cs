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
// Initial scope:
// - communication restraint;
// - relevance judgement;
// - defer vs communicate decisions.
//
// Additional inputs must only be added when accepted scenarios require them.
// -----------------------------------------------------------------------------

public sealed record AutonomousJudgementContext(
    AttentionTarget Attention,
    CommanderAvailability Availability);