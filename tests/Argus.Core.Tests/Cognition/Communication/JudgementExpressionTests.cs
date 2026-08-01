using Argus.Core.Cognition.Communication;
using Argus.Core.Cognition.Concepts;

namespace Argus.Core.Tests.Cognition;

public sealed class JudgementExpressionTests
{
    [Fact]
    public void Express_Refuse_ReturnsOperationalRefusal()
    {
        var judgement =
            new JudgementResult(
                Outcome: JudgementOutcome.Refuse,
                Behaviour: BehaviourMode.Crewmate,
                ShouldCommunicate: true,
                RequiresImmediateAttention: false);

        var expression =
            new JudgementExpression();

        string response =
            expression.Express(
                judgement);

        Assert.Equal(
            "I can't do that from here.",
            response);
    }
}