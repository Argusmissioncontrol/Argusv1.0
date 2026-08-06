using Argus.Core.Cognition.Communication;
using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;
using Argus.Core.Cognition.Judgement;

namespace Argus.Core.Tests.Cognition;

/// <summary>
/// Operation COGNITION:
///
/// Proves the bounded extension from thermal onset/sustained understanding into:
///
/// - persistent unresolved overheating;
/// - factual overheating-caused damage;
/// - precedence;
/// - no-spam behavior;
/// - cooling re-arm;
/// - unknown-gap truth semantics;
/// - deterministic semantic Expression.
///
/// The persistent threshold is ARGUS context.
///
/// It is not an Elite heat percentage or universal danger threshold.
/// </summary>
public sealed class PersistentThermalCognitionTests
{
    private static readonly TimeSpan SustainedThreshold =
        TimeSpan.FromSeconds(10);

    private static readonly TimeSpan PersistentThreshold =
        TimeSpan.FromSeconds(30);

    private static readonly DateTimeOffset StartTime =
        DateTimeOffset.Parse(
            "2026-08-06T20:00:00Z");

    private static Observation ObservationOf(
        string eventName,
        DateTimeOffset? timestamp = null)
    {
        return new Observation(
            EventName:
                eventName,
            Timestamp:
                timestamp ?? StartTime,
            RawData:
                $$"""
                {
                    "event":"{{eventName}}"
                }
                """);
    }

    private static ThermalConditionContext PersistentContext()
    {
        return new ThermalConditionContext(
            OverHeating: true,
            Duration:
                PersistentThreshold,
            IsSustained: true,
            BecameSustained: false,
            IsPersistent: true,
            BecamePersistent: true);
    }

    [Fact]
    public void PersistentThreshold_BeforeThirtySeconds_IsNotPersistent()
    {
        var resolver =
            new ThermalConditionContextResolver(
                SustainedThreshold,
                PersistentThreshold);

        resolver.Resolve(
            overHeatingActive: true,
            now: StartTime);

        ThermalConditionContext result =
            resolver.Resolve(
                overHeatingActive: true,
                now:
                    StartTime.AddSeconds(29));

        Assert.True(
            result.IsSustained);

        Assert.False(
            result.IsPersistent);

        Assert.False(
            result.BecamePersistent);
    }

    [Fact]
    public void PersistentThreshold_AtThirtySeconds_BecomesPersistentOnce()
    {
        var resolver =
            new ThermalConditionContextResolver(
                SustainedThreshold,
                PersistentThreshold);

        resolver.Resolve(
            overHeatingActive: true,
            now: StartTime);

        resolver.Resolve(
            overHeatingActive: true,
            now:
                StartTime.AddSeconds(10));

        ThermalConditionContext firstPersistent =
            resolver.Resolve(
                overHeatingActive: true,
                now:
                    StartTime.AddSeconds(30));

        ThermalConditionContext later =
            resolver.Resolve(
                overHeatingActive: true,
                now:
                    StartTime.AddSeconds(40));

        Assert.True(
            firstPersistent.IsPersistent);

        Assert.True(
            firstPersistent.BecamePersistent);

        Assert.True(
            later.IsPersistent);

        Assert.False(
            later.BecamePersistent);
    }

    [Fact]
    public void UnknownGap_BeforePersistentThreshold_RestartsContinuousProof()
    {
        var resolver =
            new ThermalConditionContextResolver(
                SustainedThreshold,
                PersistentThreshold);

        resolver.Resolve(
            overHeatingActive: true,
            now: StartTime);

        resolver.Resolve(
            overHeatingActive: true,
            now:
                StartTime.AddSeconds(20));

        ThermalConditionContext? unavailable =
            resolver.Resolve(
                overHeatingActive: null,
                now:
                    StartTime.AddSeconds(21));

        ThermalConditionContext resumed =
            resolver.Resolve(
                overHeatingActive: true,
                now:
                    StartTime.AddSeconds(40));

        ThermalConditionContext almostPersistent =
            resolver.Resolve(
                overHeatingActive: true,
                now:
                    StartTime.AddSeconds(69));

        ThermalConditionContext persistent =
            resolver.Resolve(
                overHeatingActive: true,
                now:
                    StartTime.AddSeconds(70));

        Assert.Null(
            unavailable);

        Assert.Equal(
            TimeSpan.Zero,
            resumed.Duration);

        Assert.False(
            almostPersistent.IsPersistent);

        Assert.Equal(
            PersistentThreshold,
            persistent.Duration);

        Assert.True(
            persistent.IsPersistent);

        Assert.True(
            persistent.BecamePersistent);
    }

    [Fact]
    public void UnknownGap_AfterPersistentRecognition_DoesNotCreateSecondPersistentMilestone()
    {
        var resolver =
            new ThermalConditionContextResolver(
                SustainedThreshold,
                PersistentThreshold);

        resolver.Resolve(
            overHeatingActive: true,
            now: StartTime);

        ThermalConditionContext firstPersistent =
            resolver.Resolve(
                overHeatingActive: true,
                now:
                    StartTime.AddSeconds(30));

        resolver.Resolve(
            overHeatingActive: null,
            now:
                StartTime.AddSeconds(31));

        resolver.Resolve(
            overHeatingActive: true,
            now:
                StartTime.AddSeconds(40));

        ThermalConditionContext persistentAgain =
            resolver.Resolve(
                overHeatingActive: true,
                now:
                    StartTime.AddSeconds(70));

        Assert.True(
            firstPersistent.BecamePersistent);

        Assert.True(
            persistentAgain.IsPersistent);

        Assert.False(
            persistentAgain.BecamePersistent);
    }

    [Fact]
    public void Cooling_RearmsPersistentMilestone()
    {
        var resolver =
            new ThermalConditionContextResolver(
                SustainedThreshold,
                PersistentThreshold);

        resolver.Resolve(
            overHeatingActive: true,
            now: StartTime);

        ThermalConditionContext first =
            resolver.Resolve(
                overHeatingActive: true,
                now:
                    StartTime.AddSeconds(30));

        resolver.Resolve(
            overHeatingActive: false,
            now:
                StartTime.AddSeconds(31));

        DateTimeOffset secondStart =
            StartTime.AddSeconds(60);

        resolver.Resolve(
            overHeatingActive: true,
            now:
                secondStart);

        ThermalConditionContext second =
            resolver.Resolve(
                overHeatingActive: true,
                now:
                    secondStart.AddSeconds(30));

        Assert.True(
            first.BecamePersistent);

        Assert.True(
            second.BecamePersistent);
    }

    [Fact]
    public void PersistentThermalContext_ClaimsShipConditionWithSemanticReason()
    {
        var resolver =
            new AutonomousAttentionResolver();

        AutonomousAttentionResolution result =
            resolver.Resolve(
                Array.Empty<Observation>(),
                lowFuelActive: false,
                overHeatingActive: true,
                thermalContext:
                    PersistentContext());

        Assert.Equal(
            AttentionTarget.ShipCondition,
            result.Attention);

        Assert.Equal(
            AutonomousAttentionReason.PersistentOverHeating,
            result.Reason);
    }

    [Fact]
    public void HeatDamage_WithCurrentOverHeating_ClaimsSafetyGuardianAttention()
    {
        var resolver =
            new AutonomousAttentionResolver();

        AutonomousAttentionResolution attention =
            resolver.Resolve(
                new[]
                {
                    ObservationOf(
                        "HeatDamage")
                },
                lowFuelActive: false,
                overHeatingActive: true);

        Assert.Equal(
            AttentionTarget.Safety,
            attention.Attention);

        Assert.Equal(
            AutonomousAttentionReason.OverHeatingCausingDamage,
            attention.Reason);

        var builder =
            new AutonomousJudgementContextBuilder();

        AutonomousJudgementContext context =
            builder.Build(
                attention,
                CommanderAvailability.Available);

        JudgementResult judgement =
            new JudgementEngine()
                .Evaluate(
                    context);

        Assert.Equal(
            JudgementOutcome.Interrupt,
            judgement.Outcome);

        Assert.Equal(
            BehaviourMode.Guardian,
            judgement.Behaviour);

        Assert.True(
            judgement.ShouldCommunicate);

        Assert.True(
            judgement.RequiresImmediateAttention);
    }

    [Fact]
    public void HeatDamage_WithoutCurrentOverHeating_DoesNotClaimThermalAttention()
    {
        var resolver =
            new AutonomousAttentionResolver();

        AutonomousAttentionResolution result =
            resolver.Resolve(
                new[]
                {
                    ObservationOf(
                        "HeatDamage")
                },
                lowFuelActive: false,
                overHeatingActive: false);

        Assert.Equal(
            AttentionTarget.None,
            result.Attention);

        Assert.Equal(
            AutonomousAttentionReason.None,
            result.Reason);
    }

    [Fact]
    public void RepeatedHeatDamage_DuringSameThermalEpisode_DoesNotSpam()
    {
        var resolver =
            new AutonomousAttentionResolver();

        AutonomousAttentionResolution first =
            resolver.Resolve(
                new[]
                {
                    ObservationOf(
                        "HeatDamage")
                },
                lowFuelActive: false,
                overHeatingActive: true);

        AutonomousAttentionResolution repeated =
            resolver.Resolve(
                new[]
                {
                    ObservationOf(
                        "HeatDamage",
                        StartTime.AddSeconds(5))
                },
                lowFuelActive: false,
                overHeatingActive: true);

        Assert.Equal(
            AttentionTarget.Safety,
            first.Attention);

        Assert.Equal(
            AttentionTarget.None,
            repeated.Attention);
    }

    [Fact]
    public void Cooling_RearmsThermalHeatDamageRecognition()
    {
        var resolver =
            new AutonomousAttentionResolver();

        AutonomousAttentionResolution first =
            resolver.Resolve(
                new[]
                {
                    ObservationOf(
                        "HeatDamage")
                },
                lowFuelActive: false,
                overHeatingActive: true);

        resolver.Resolve(
            Array.Empty<Observation>(),
            lowFuelActive: false,
            overHeatingActive: false);

        AutonomousAttentionResolution second =
            resolver.Resolve(
                new[]
                {
                    ObservationOf(
                        "HeatDamage",
                        StartTime.AddMinutes(1))
                },
                lowFuelActive: false,
                overHeatingActive: true);

        Assert.Equal(
            AttentionTarget.Safety,
            first.Attention);

        Assert.Equal(
            AttentionTarget.Safety,
            second.Attention);

        Assert.Equal(
            AutonomousAttentionReason.OverHeatingCausingDamage,
            second.Reason);
    }

    [Fact]
    public void LowFuelHeatDamage_WhenThermalDamageAlsoApplies_PreservesCombinedSafetyPrecedence()
    {
        var resolver =
            new AutonomousAttentionResolver();

        AutonomousAttentionResolution result =
            resolver.Resolve(
                new[]
                {
                    ObservationOf(
                        "HeatDamage")
                },
                lowFuelActive: true,
                overHeatingActive: true,
                thermalContext:
                    PersistentContext());

        Assert.Equal(
            AttentionTarget.Safety,
            result.Attention);

        Assert.Equal(
            AutonomousAttentionReason.WorseningLowFuelHeatDamage,
            result.Reason);
    }

    [Fact]
    public void ThermalHeatDamage_WhenPersistentMilestoneOccursSameCycle_DamageWins()
    {
        var resolver =
            new AutonomousAttentionResolver();

        AutonomousAttentionResolution result =
            resolver.Resolve(
                new[]
                {
                    ObservationOf(
                        "HeatDamage")
                },
                lowFuelActive: false,
                overHeatingActive: true,
                thermalContext:
                    PersistentContext());

        Assert.Equal(
            AttentionTarget.Safety,
            result.Attention);

        Assert.Equal(
            AutonomousAttentionReason.OverHeatingCausingDamage,
            result.Reason);
    }

    [Fact]
    public void RecognizedThermalDamage_SuppressesLaterLowerLevelPersistenceReminder()
    {
        var resolver =
            new AutonomousAttentionResolver();

        AutonomousAttentionResolution damage =
            resolver.Resolve(
                new[]
                {
                    ObservationOf(
                        "HeatDamage")
                },
                lowFuelActive: false,
                overHeatingActive: true);

        AutonomousAttentionResolution laterPersistent =
            resolver.Resolve(
                Array.Empty<Observation>(),
                lowFuelActive: false,
                overHeatingActive: true,
                thermalContext:
                    PersistentContext());

        Assert.Equal(
            AttentionTarget.Safety,
            damage.Attention);

        Assert.Equal(
            AttentionTarget.None,
            laterPersistent.Attention);
    }

    [Fact]
    public void PersistentReason_ProducesDeterministicExpression()
    {
        var expression =
            new AutonomousJudgementExpression();

        var context =
            new AutonomousJudgementContext(
                Attention:
                    AttentionTarget.ShipCondition,
                AttentionReason:
                    AutonomousAttentionReason.PersistentOverHeating,
                Availability:
                    CommanderAvailability.Available);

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
            "Overheating is persisting.",
            result);
    }

    [Fact]
    public void ThermalDamageReason_ProducesDeterministicExpression()
    {
        var expression =
            new AutonomousJudgementExpression();

        var context =
            new AutonomousJudgementContext(
                Attention:
                    AttentionTarget.Safety,
                AttentionReason:
                    AutonomousAttentionReason.OverHeatingCausingDamage,
                Availability:
                    CommanderAvailability.Available);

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
                context,
                judgement);

        Assert.Equal(
            "We're taking heat damage.",
            result);
    }

    [Fact]
    public void PersistentThreshold_MustBeGreaterThanSustainedThreshold()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () =>
                new ThermalConditionContextResolver(
                    sustainedThreshold:
                        TimeSpan.FromSeconds(10),
                    persistentThreshold:
                        TimeSpan.FromSeconds(10)));
    }
}