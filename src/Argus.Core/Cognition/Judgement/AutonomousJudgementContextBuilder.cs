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
// It only composes the context that the Judgement Engine evaluates.
//
// Interpretation belongs to dedicated context resolvers.
// Behaviour belongs exclusively to JudgementEngine.
//
// -----------------------------------------------------------------------------

public sealed class AutonomousJudgementContextBuilder
{
    public AutonomousJudgementContext Build(
        AttentionTarget attention,
        CommanderAvailability availability)
    {

        return new AutonomousJudgementContext(
            attention,
            availability);
    }
}