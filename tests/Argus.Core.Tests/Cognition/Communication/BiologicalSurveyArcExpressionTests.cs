using Argus.Core.Cognition.Communication;
using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;
using Argus.Core.Cognition.Judgement;

namespace Argus.Core.Tests.Cognition.Communication;

// -----------------------------------------------------------------------------
// FM-030 Expression.
//
// The semantic closing meaning is already established by Cognition.
//
// These tests protect wording only.
// -----------------------------------------------------------------------------

public sealed class BiologicalSurveyArcExpressionTests
{
    [Fact]
    public void OnlyNoteworthyHit_ExpressesClosingSurveyMeaning()
    {
        string? result =
            new AutonomousJudgementExpression()
                .Express(
                    Context(
                        AutonomousAttentionReason
                            .BiologicalSurveyOnlyNoteworthyHit),
                    Communicate());


        Assert.Equal(
            "Looks like that was the biological highlight of the system.",
            result);
    }


    [Fact]
    public void MultipleNoteworthyBodies_ExpressesPositiveClosingSurveyMeaning()
    {
        string? result =
            new AutonomousJudgementExpression()
                .Express(
                    Context(
                        AutonomousAttentionReason
                            .BiologicalSurveyMultipleNoteworthyBodies),
                    Communicate());


        Assert.Equal(
            "That turned into a solid biological spread.",
            result);
    }


    private static AutonomousJudgementContext
        Context(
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


    private static JudgementResult
        Communicate()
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
