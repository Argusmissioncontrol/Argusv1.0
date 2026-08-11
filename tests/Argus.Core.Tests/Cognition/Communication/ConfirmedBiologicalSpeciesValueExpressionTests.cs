using Argus.Core.Cognition.Communication;
using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;
using Argus.Core.Cognition.Judgement;
using Xunit;

namespace Argus.Core.Tests.Cognition.Communication;

public sealed class ConfirmedBiologicalSpeciesValueExpressionTests
{
    [Fact]
    public void NoteworthyExactValue_ExpressesGoodFind()
    {
        string? text =
            new AutonomousJudgementExpression()
                .Express(
                    Context(
                        AutonomousAttentionReason
                            .ConfirmedNoteworthyValueSpecies),
                    Communicate());


        Assert.Equal(
            "That's a good find.",
            text);
    }


    [Fact]
    public void HighExactValue_ExpressesBingoConfirmation()
    {
        string? text =
            new AutonomousJudgementExpression()
                .Express(
                    Context(
                        AutonomousAttentionReason
                            .ConfirmedHighValueSpecies),
                    Communicate());


        Assert.Equal(
            "Bingo. That's one of the valuable ones.",
            text);
    }


    [Fact]
    public void HighExactValue_WhenJudgementIsSilent_ExpressionRemainsSilent()
    {
        string? text =
            new AutonomousJudgementExpression()
                .Express(
                    Context(
                        AutonomousAttentionReason
                            .ConfirmedHighValueSpecies),
                    new JudgementResult(
                        Outcome:
                            JudgementOutcome.Observe,
                        Behaviour:
                            BehaviourMode.Observer,
                        ShouldCommunicate:
                            false,
                        RequiresImmediateAttention:
                            false));


        Assert.Null(
            text);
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
