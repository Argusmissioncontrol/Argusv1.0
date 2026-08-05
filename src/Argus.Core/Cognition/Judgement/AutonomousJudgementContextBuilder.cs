using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;

namespace Argus.Core.Cognition.Judgement;

// -----------------------------------------------------------------------------
// Operation COGNITION
//
// Produces an AutonomousJudgementContext by assembling ARGUS-owned situational
// understanding into the validated input consumed by Judgement.
//
// This class does not perform judgement.
// This class does not decide communication.
//
// It preserves the resolved attention target and semantic reason while adding
// Commander communication availability.
//
// Behaviour belongs exclusively to JudgementEngine.
// -----------------------------------------------------------------------------

public sealed class AutonomousJudgementContextBuilder
{
    public AutonomousJudgementContext Build(
        AutonomousAttentionResolution attentionResolution,
        CommanderAvailability availability)
    {
        ArgumentNullException.ThrowIfNull(
            attentionResolution);

        return new AutonomousJudgementContext(
            Attention:
                attentionResolution.Attention,
            AttentionReason:
                attentionResolution.Reason,
            Availability:
                availability);
    }
}