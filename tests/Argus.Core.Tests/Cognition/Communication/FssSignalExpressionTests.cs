using Argus.Core.Cognition.Communication;
using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;
using Argus.Core.Cognition.Judgement;

namespace Argus.Core.Tests.Cognition.Communication;

// -----------------------------------------------------------------------------
// FM-038 / FM-039 Expression.
//
// Cognition and Judgement have already established whether the FSS meaning
// deserves communication.
//
// Expression owns wording only.
//
// It must not invent:
// - exact phenomenon contents;
// - guaranteed research opportunities;
// - immediate Thargoid combat;
// - exact threat semantics;
// - strategic authority.
// -----------------------------------------------------------------------------

public sealed class FssSignalExpressionTests
{
    [Fact]
    public void NotableStellarPhenomenon_ExpressesCuriosityRecommendation()
    {
        string? result =
            new AutonomousJudgementExpression()
                .Express(
                    Context(
                        AutonomousAttentionReason
                            .NotableStellarPhenomenonOpportunity),
                    Communicate());


        Assert.Equal(
            "Notable stellar phenomenon. That's worth a look.",
            result);
    }


    [Fact]
    public void NonHumanSignal_ExpressesBoundedCaution()
    {
        string? result =
            new AutonomousJudgementExpression()
                .Express(
                    Context(
                        AutonomousAttentionReason
                            .NonHumanSignalHazard),
                    Communicate());


        Assert.Equal(
            "Nonhuman signal. I'd treat that one with caution.",
            result);
    }


    [Fact]
    public void FssExpression_StillObeysSilentJudgement()
    {
        string? result =
            new AutonomousJudgementExpression()
                .Express(
                    Context(
                        AutonomousAttentionReason
                            .NotableStellarPhenomenonOpportunity),
                    new JudgementResult(
                        Outcome:
                            JudgementOutcome.Defer,
                        Behaviour:
                            BehaviourMode.Observer,
                        ShouldCommunicate:
                            false,
                        RequiresImmediateAttention:
                            false));


        Assert.Null(
            result);
    }


    private static AutonomousJudgementContext Context(
        AutonomousAttentionReason reason)
    {
        return new AutonomousJudgementContext(
            Attention:
                AttentionTarget.Environment,
            AttentionReason:
                reason,
            Availability:
                CommanderAvailability.Available,
            Significance:
                AutonomousAttentionSignificance.Noteworthy);
    }


    private static JudgementResult Communicate()
    {
        return new JudgementResult(
            Outcome:
                JudgementOutcome.Communicate,
            Behaviour:
                BehaviourMode.Crewmate,
            ShouldCommunicate:
                true,
            RequiresImmediateAttention:
                false);
    }
}
