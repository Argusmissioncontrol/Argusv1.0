using Argus.Core.Cognition.Communication;
using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;
using Argus.Core.Cognition.Judgement;

namespace Argus.Core.Tests.Cognition.Communication;

/// <summary>
/// Operation COMMUNICATION:
///
/// Proves that autonomous Expression communicates already-established semantic
/// meaning without taking ownership of Judgement.
///
/// Expression must:
///
/// - distinguish accepted autonomous attention reasons;
/// - preserve the semantic difference between conditions sharing the same
///   AttentionTarget;
/// - obey ShouldCommunicate;
/// - remain silent for reasons it does not yet know how to express.
/// </summary>
public sealed class AutonomousJudgementExpressionTests
{
    private static AutonomousJudgementContext Context(
        AttentionTarget attention,
        AutonomousAttentionReason reason)
    {
        return new AutonomousJudgementContext(
            Attention:
                attention,
            AttentionReason:
                reason,
            Availability:
                CommanderAvailability.Available);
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

    [Fact]
    public void LowFuel_ExpressesEstablishedSafetyMeaning()
    {
        var expression =
            new AutonomousJudgementExpression();

        string? result =
            expression.Express(
                Context(
                    AttentionTarget.Safety,
                    AutonomousAttentionReason.LowFuel),
                Communicate());

        Assert.Equal(
            "Fuel is low.",
            result);
    }

    [Fact]
    public void WorseningLowFuelHeatDamage_ExpressesCombinedMeaning()
    {
        var expression =
            new AutonomousJudgementExpression();

        string? result =
            expression.Express(
                Context(
                    AttentionTarget.Safety,
                    AutonomousAttentionReason.WorseningLowFuelHeatDamage),
                Communicate());

        Assert.Equal(
            "Fuel is low, and we're taking heat damage.",
            result);
    }

    [Fact]
    public void OverHeatingStarted_ExpressesInitialThermalMeaning()
    {
        var expression =
            new AutonomousJudgementExpression();

        string? result =
            expression.Express(
                Context(
                    AttentionTarget.ShipCondition,
                    AutonomousAttentionReason.OverHeatingStarted),
                Communicate());

        Assert.Equal(
            "We're overheating.",
            result);
    }

    [Fact]
    public void SustainedOverHeating_ExpressesPersistentThermalMeaning()
    {
        var expression =
            new AutonomousJudgementExpression();

        string? result =
            expression.Express(
                Context(
                    AttentionTarget.ShipCondition,
                    AutonomousAttentionReason.SustainedOverHeating),
                Communicate());

        Assert.Equal(
            "We're still overheating.",
            result);
    }

    [Fact]
    public void SameAttentionTarget_WithDifferentReason_ProducesDifferentExpression()
    {
        var expression =
            new AutonomousJudgementExpression();

        string? initial =
            expression.Express(
                Context(
                    AttentionTarget.ShipCondition,
                    AutonomousAttentionReason.OverHeatingStarted),
                Communicate());

        string? sustained =
            expression.Express(
                Context(
                    AttentionTarget.ShipCondition,
                    AutonomousAttentionReason.SustainedOverHeating),
                Communicate());

        Assert.NotEqual(
            initial,
            sustained);

        Assert.Equal(
            "We're overheating.",
            initial);

        Assert.Equal(
            "We're still overheating.",
            sustained);
    }

    [Fact]
    public void InterestingBiologicalSignalCount_ExpressesEstablishedMeaning()
    {
        var expression =
            new AutonomousJudgementExpression();


        string? result =
            expression.Express(
                Context(
                    AttentionTarget.Environment,
                    AutonomousAttentionReason.InterestingBiologicalSignalCount),
                Communicate());


        Assert.Equal(
            "That's a decent biological signal count.",
            result);
    }


    [Fact]
    public void StrongBiologicalSignalCount_ExpressesEstablishedMeaning()
    {
        var expression =
            new AutonomousJudgementExpression();


        string? result =
            expression.Express(
                Context(
                    AttentionTarget.Environment,
                    AutonomousAttentionReason.StrongBiologicalSignalCount),
                Communicate());


        Assert.Equal(
            "That's a strong biological signal count.",
            result);
    }


    [Fact]
    public void SparseBiologicalSignalCount_HasNoAutonomousExpressionYet()
    {
        var expression =
            new AutonomousJudgementExpression();


        string? result =
            expression.Express(
                Context(
                    AttentionTarget.Environment,
                    AutonomousAttentionReason.SparseBiologicalSignalCount),
                Communicate());


        Assert.Null(
            result);
    }


    [Fact]
    public void ActiveInterdiction_ExpressesEstablishedSafetyMeaning()
    {
        var expression =
            new AutonomousJudgementExpression();

        var judgement =
            new JudgementResult(
                Outcome:
                    JudgementOutcome.Interrupt,
                Behaviour:
                    BehaviourMode.Guardian,
                ShouldCommunicate:
                    true,
                RequiresImmediateAttention:
                    true);

        string? result =
            expression.Express(
                Context(
                    AttentionTarget.Safety,
                    AutonomousAttentionReason.ActiveInterdiction),
                judgement);

        Assert.Equal(
            "We're being interdicted.",
            result);
    }


    [Fact]
    public void ShouldCommunicateFalse_ReturnsNoExpression()
    {
        var expression =
            new AutonomousJudgementExpression();

        var silentJudgement =
            new JudgementResult(
                Outcome:
                    JudgementOutcome.Defer,
                Behaviour:
                    BehaviourMode.Observer,
                ShouldCommunicate:
                    false,
                RequiresImmediateAttention:
                    false);

        string? result =
            expression.Express(
                Context(
                    AttentionTarget.ShipCondition,
                    AutonomousAttentionReason.SustainedOverHeating),
                silentJudgement);

        Assert.Null(
            result);
    }

    [Fact]
    public void UnsupportedReason_ReturnsNoExpressionRatherThanInventingMeaning()
    {
        var expression =
            new AutonomousJudgementExpression();

        string? result =
            expression.Express(
                Context(
                    AttentionTarget.Commander,
                    AutonomousAttentionReason.CommanderObservation),
                Communicate());

        Assert.Null(
            result);
    }
}
