using Argus.Core.Cognition.Communication;
using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;
using Argus.Core.Cognition.Judgement;
using Xunit;

namespace Argus.Core.Tests.Cognition.Communication;

public sealed class DssEfficiencyExpressionTests
{
    [Fact]
    public void EstablishedStreak_ExpressesThreeForThreeMeaning()
    {
        string? text =
            new AutonomousJudgementExpression()
                .Express(
                    Context(
                        AutonomousAttentionReason
                            .DssEfficiencyStreakEstablished),
                    Communicate());


        Assert.Equal(
            "Three for three. You're on a roll.",
            text);
    }


    [Fact]
    public void BrokenStreak_ExpressesDryBrokenPatternMeaning()
    {
        string? text =
            new AutonomousJudgementExpression()
                .Express(
                    Context(
                        AutonomousAttentionReason
                            .DssEfficiencyStreakBroken),
                    Communicate());


        Assert.Equal(
            "Ah, there it is. The streak was getting dangerous.",
            text);
    }


    [Fact]
    public void DssExpression_StillObeysSilentJudgement()
    {
        string? text =
            new AutonomousJudgementExpression()
                .Express(
                    Context(
                        AutonomousAttentionReason
                            .DssEfficiencyStreakEstablished),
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
