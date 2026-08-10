using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;

namespace Argus.Core.Cognition.Judgement;

// -----------------------------------------------------------------------------
// Operation COGNITION
//
// Produces an AutonomousJudgementContext by assembling ARGUS-owned situational
// understanding into the validated input consumed by Judgement.
//
// This class does not perform Judgement.
// This class does not decide communication.
//
// Existing AutonomousAttentionResolution values come from the established,
// bounded autonomous attention path. That path only emits concerns that were
// already accepted as meaningful enough to claim primary attention.
//
// The two-argument overload therefore preserves that established behaviour as
// Noteworthy.
//
// Richer future domains, including biological/environmental cognition, may use
// the explicit significance overload so routine Understanding can reach
// Judgement without automatically becoming communication.
//
// Behaviour belongs exclusively to JudgementEngine.
// -----------------------------------------------------------------------------

public sealed class AutonomousJudgementContextBuilder
{
    public AutonomousJudgementContext Build(
        AutonomousAttentionResolution attentionResolution,
        CommanderAvailability availability)
    {
        return Build(
            attentionResolution,
            availability,
            AutonomousAttentionSignificance.Noteworthy);
    }

    public AutonomousJudgementContext Build(
        AutonomousAttentionResolution attentionResolution,
        CommanderAvailability availability,
        AutonomousAttentionSignificance significance)
    {
        ArgumentNullException.ThrowIfNull(
            attentionResolution);

        return new AutonomousJudgementContext(
            Attention:
                attentionResolution.Attention,
            AttentionReason:
                attentionResolution.Reason,
            Availability:
                availability,
            Significance:
                significance);
    }
}