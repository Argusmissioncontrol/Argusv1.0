using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;
using Argus.Core.Cognition.Judgement;
using Argus.Core.Cognition.Perception;

namespace Argus.Core.Tests.Cognition;

/// <summary>
/// Operation COGNITION:
///
/// Defines the first bounded thermal-condition scenario.
///
/// Crossing Elite's documented overheating threshold is noteworthy
/// ship-condition evidence.
///
/// It may justify Crewmate communication without automatically becoming
/// Guardian-level immediate safety attention.
///
/// Repeated HeatWarning events during the same unresolved overheating
/// episode must not repeatedly claim attention.
///
/// Cooling below the overheating threshold rearms the concern.
///
/// HeatDamage remains separate worsening evidence handled by the existing
/// deteriorating-condition scenario.
/// </summary>
public sealed class ThermalWarningCognitionTests
{
    private const long OverHeatingFlag =
        1L << 20;

    private static Observation HeatWarning(
        string timestamp)
    {
        return new Observation(
            EventName: "HeatWarning",
            Timestamp:
                DateTimeOffset.Parse(
                    timestamp),
            RawData:
                """
                {
                    "event":"HeatWarning"
                }
                """);
    }

    [Fact]
    public void EliteStatus_WithOverHeatingFlag_ReportsOverHeatingActive()
    {
        var status =
            new EliteStatus(
                Timestamp:
                    DateTimeOffset.Parse(
                        "2026-08-04T20:57:50Z"),
                SelectedWeapon: null,
                SelectedWeaponLocalised: null,
                Flags: OverHeatingFlag);

        Assert.True(
            status.OverHeatingActive);
    }

    [Fact]
    public void PerceiveOverHeatingStart_WhenThresholdIsCrossed_ReturnsObservation()
    {
        var previous =
            new EliteStatus(
                Timestamp:
                    DateTimeOffset.Parse(
                        "2026-08-04T20:57:48Z"),
                SelectedWeapon: null,
                SelectedWeaponLocalised: null,
                Flags: 0);

        var current =
            new EliteStatus(
                Timestamp:
                    DateTimeOffset.Parse(
                        "2026-08-04T20:57:50Z"),
                SelectedWeapon: null,
                SelectedWeaponLocalised: null,
                Flags: OverHeatingFlag);

        var perception =
            new StatusPerception();

        Observation? observation =
            perception.PerceiveOverHeatingStart(
                previous,
                current);

        Assert.NotNull(
            observation);

        Assert.Equal(
            "OverHeatingStarted",
            observation.EventName);

        Assert.Equal(
            current.Timestamp,
            observation.Timestamp);
    }

    [Fact]
    public void PerceiveOverHeatingStart_WhenAlreadyOverHeating_ReturnsNull()
    {
        var previous =
            new EliteStatus(
                Timestamp:
                    DateTimeOffset.Parse(
                        "2026-08-04T20:57:50Z"),
                SelectedWeapon: null,
                SelectedWeaponLocalised: null,
                Flags: OverHeatingFlag);

        var current =
            new EliteStatus(
                Timestamp:
                    DateTimeOffset.Parse(
                        "2026-08-04T20:57:52Z"),
                SelectedWeapon: null,
                SelectedWeaponLocalised: null,
                Flags: OverHeatingFlag);

        var perception =
            new StatusPerception();

        Observation? observation =
            perception.PerceiveOverHeatingStart(
                previous,
                current);

        Assert.Null(
            observation);
    }

    [Fact]
    public void PerceiveOverHeatingStart_WhenFirstSnapshotIsAlreadyHot_ReturnsObservation()
    {
        var current =
            new EliteStatus(
                Timestamp:
                    DateTimeOffset.Parse(
                        "2026-08-04T20:57:50Z"),
                SelectedWeapon: null,
                SelectedWeaponLocalised: null,
                Flags: OverHeatingFlag);

        var perception =
            new StatusPerception();

        Observation? observation =
            perception.PerceiveOverHeatingStart(
                previous: null,
                current);

        Assert.NotNull(
            observation);

        Assert.Equal(
            "OverHeatingStarted",
            observation.EventName);
    }

    [Fact]
    public void HeatWarning_WhenOverHeating_ClaimsShipConditionAttentionOnce()
    {
        var resolver =
            new AutonomousAttentionResolver();

        AutonomousAttentionResolution first =
            resolver.Resolve(
                new[]
                {
                    HeatWarning(
                        "2026-08-04T20:57:50Z")
                },
                lowFuelActive: false,
                overHeatingActive: true);

        AutonomousAttentionResolution repeated =
            resolver.Resolve(
                new[]
                {
                    HeatWarning(
                        "2026-08-04T20:57:58Z")
                },
                lowFuelActive: false,
                overHeatingActive: true);

        Assert.Equal(
            AttentionTarget.ShipCondition,
            first.Attention);

        Assert.Equal(
            AttentionTarget.None,
            repeated.Attention);
    }

    [Fact]
    public void HeatWarning_AfterCoolingAndOverHeatingAgain_CanClaimAttentionAgain()
    {
        var resolver =
            new AutonomousAttentionResolver();

        AutonomousAttentionResolution first =
            resolver.Resolve(
                new[]
                {
                    HeatWarning(
                        "2026-08-04T20:57:50Z")
                },
                lowFuelActive: false,
                overHeatingActive: true);

        AutonomousAttentionResolution cooled =
            resolver.Resolve(
                Array.Empty<Observation>(),
                lowFuelActive: false,
                overHeatingActive: false);

        AutonomousAttentionResolution later =
            resolver.Resolve(
                new[]
                {
                    HeatWarning(
                        "2026-08-04T21:09:54Z")
                },
                lowFuelActive: false,
                overHeatingActive: true);

        Assert.Equal(
            AttentionTarget.ShipCondition,
            first.Attention);

        Assert.Equal(
            AttentionTarget.None,
            cooled.Attention);

        Assert.Equal(
            AttentionTarget.ShipCondition,
            later.Attention);
    }

    [Fact]
    public void OverHeatingConcern_CommunicatesAsCrewmateWithoutImmediateAttention()
    {
        var attentionResolver =
            new AutonomousAttentionResolver();

        AutonomousAttentionResolution attention =
            attentionResolver.Resolve(
                new[]
                {
                    HeatWarning(
                        "2026-08-04T20:57:50Z")
                },
                lowFuelActive: false,
                overHeatingActive: true);

        Assert.Equal(
            AttentionTarget.ShipCondition,
            attention.Attention);

        var contextBuilder =
            new AutonomousJudgementContextBuilder();

        AutonomousJudgementContext context =
            contextBuilder.Build(
                attention,
                CommanderAvailability.Available);

        var engine =
            new JudgementEngine();

        JudgementResult result =
            engine.Evaluate(
                context);

        Assert.Equal(
            JudgementOutcome.Communicate,
            result.Outcome);

        Assert.Equal(
            BehaviourMode.Crewmate,
            result.Behaviour);

        Assert.True(
            result.ShouldCommunicate);

        Assert.False(
            result.RequiresImmediateAttention);
    }
    [Fact]
    public void SustainedOverHeating_WhenThresholdIsCrossed_ClaimsShipConditionAttentionAgain()
    {
        var resolver =
            new AutonomousAttentionResolver();

        AutonomousAttentionResolution initial =
            resolver.Resolve(
                new[]
                {
                HeatWarning(
                    "2026-08-04T21:00:00Z")
                },
                lowFuelActive: false,
                overHeatingActive: true);

        var thermalContext =
            new ThermalConditionContext(
                OverHeating: true,
                Duration:
                    TimeSpan.FromSeconds(10),
                IsSustained: true,
                BecameSustained: true);

        AutonomousAttentionResolution sustained =
            resolver.Resolve(
                Array.Empty<Observation>(),
                lowFuelActive: false,
                overHeatingActive: true,
                thermalContext: thermalContext);

        Assert.Equal(
            AttentionTarget.ShipCondition,
            initial.Attention);

        Assert.Equal(
            AttentionTarget.ShipCondition,
            sustained.Attention);
    }

    [Fact]
    public void SustainedOverHeating_AfterThreshold_DoesNotClaimAttentionAgain()
    {
        var resolver =
            new AutonomousAttentionResolver();

        var firstSustained =
            new ThermalConditionContext(
                OverHeating: true,
                Duration:
                    TimeSpan.FromSeconds(10),
                IsSustained: true,
                BecameSustained: true);

        var stillSustained =
            new ThermalConditionContext(
                OverHeating: true,
                Duration:
                    TimeSpan.FromSeconds(20),
                IsSustained: true,
                BecameSustained: false);

        AutonomousAttentionResolution first =
            resolver.Resolve(
                Array.Empty<Observation>(),
                lowFuelActive: false,
                overHeatingActive: true,
                thermalContext: firstSustained);

        AutonomousAttentionResolution later =
            resolver.Resolve(
                Array.Empty<Observation>(),
                lowFuelActive: false,
                overHeatingActive: true,
                thermalContext: stillSustained);

        Assert.Equal(
            AttentionTarget.ShipCondition,
            first.Attention);

        Assert.Equal(
            AttentionTarget.None,
            later.Attention);
    }

    [Fact]
    public void HeatDamageAndSustainedOverHeatingInSameCycle_SafetyWins()
    {
        var resolver =
            new AutonomousAttentionResolver();

        var thermalContext =
            new ThermalConditionContext(
                OverHeating: true,
                Duration:
                    TimeSpan.FromSeconds(10),
                IsSustained: true,
                BecameSustained: true);

        Observation heatDamage =
            new(
                EventName: "HeatDamage",
                Timestamp:
                    DateTimeOffset.Parse(
                        "2026-08-04T21:00:10Z"),
                RawData:
                    """
                {
                    "event":"HeatDamage"
                }
                """);

        AutonomousAttentionResolution result =
            resolver.Resolve(
                new[]
                {
                heatDamage
                },
                lowFuelActive: true,
                overHeatingActive: true,
                thermalContext: thermalContext);

        Assert.Equal(
            AttentionTarget.Safety,
            result.Attention);
    }
    [Fact]
    public void HeatWarning_WhenCurrentStatusHasAlreadyCooled_DoesNotClaimAttention()
    {
        var resolver =
            new AutonomousAttentionResolver();

        AutonomousAttentionResolution result =
            resolver.Resolve(
                new[]
                {
                HeatWarning(
                    "2026-08-04T21:00:00Z")
                },
                lowFuelActive: false,
                overHeatingActive: false);

        Assert.Equal(
            AttentionTarget.None,
            result.Attention);
    }
}