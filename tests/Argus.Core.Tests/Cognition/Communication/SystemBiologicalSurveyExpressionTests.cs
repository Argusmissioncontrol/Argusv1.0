using Argus.Core.Cognition.Communication;
using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;
using Argus.Core.Cognition.Judgement;

namespace Argus.Core.Tests.Cognition.Communication;

public sealed class SystemBiologicalSurveyExpressionTests
{
    [Fact]
    public void NoteworthyBiologicalSignalCount_ExpressesEstablishedMeaning()
    {
        var expression =
            new AutonomousJudgementExpression();


        var context =
            new AutonomousJudgementContext(
                Attention:
                    AttentionTarget.Environment,
                AttentionReason:
                    AutonomousAttentionReason.NoteworthyBiologicalSignalCount,
                Availability:
                    CommanderAvailability.Available,
                Significance:
                    AutonomousAttentionSignificance.Noteworthy);


        var judgement =
            new JudgementResult(
                Outcome:
                    JudgementOutcome.Communicate,
                Behaviour:
                    BehaviourMode.Crewmate,
                ShouldCommunicate:
                    true,
                RequiresImmediateAttention:
                    false);


        string? result =
            expression.Express(
                context,
                judgement);


        Assert.Equal(
            "That's an unusually high biological signal count.",
            result);
    }
}