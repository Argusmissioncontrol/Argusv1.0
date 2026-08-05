using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;
using Argus.Core.Cognition.Judgement;

namespace Argus.Core.Tests.Cognition;

/// <summary>
/// Operation COGNITION:
///
/// Proves that autonomous attention preserves its semantic cause.
///
/// Attention identifies what currently owns ARGUS's cognitive focus.
///
/// AttentionReason preserves why that focus was claimed.
///
/// The reason must survive the handoff into autonomous Judgement context so
/// future Expression never has to reconstruct ARGUS's meaning from raw events,
/// polling timing, or presentation-layer inference.
/// </summary>
public sealed class AutonomousAttentionReasonTests
{
    private static readonly DateTimeOffset StartTime =
        DateTimeOffset.Parse(
            "2026-08-05T10:00:00Z");

    private static Observation ObservationOf(
        string eventName,
        DateTimeOffset timestamp)
    {
        return new Observation(
            EventName: eventName,
            Timestamp: timestamp,
            RawData:
                $$"""
                {
                    "event":"{{eventName}}"
                }
                """);
    }

    [Fact]
    public void LowFuelWarning_PreservesLowFuelReason()
    {
        var resolver =
            new AutonomousAttentionResolver();

        AutonomousAttentionResolution result =
            resolver.Resolve(
                new[]
                {
                    ObservationOf(
                        "LowFuelWarning",
                        StartTime)
                },
                lowFuelActive: true,
                overHeatingActive: false);

        Assert.Equal(
            AttentionTarget.Safety,
            result.Attention);

        Assert.Equal(
            AutonomousAttentionReason.LowFuel,
            result.Reason);
    }

    [Fact]
    public void LowFuelWithHeatDamage_PreservesCombinedReason()
    {
        var resolver =
            new AutonomousAttentionResolver();

        AutonomousAttentionResolution result =
            resolver.Resolve(
                new[]
                {
                    ObservationOf(
                        "LowFuelWarning",
                        StartTime),

                    ObservationOf(
                        "HeatDamage",
                        StartTime)
                },
                lowFuelActive: true,
                overHeatingActive: true);

        Assert.Equal(
            AttentionTarget.Safety,
            result.Attention);

        Assert.Equal(
            AutonomousAttentionReason.WorseningLowFuelHeatDamage,
            result.Reason);
    }

    [Fact]
    public void InitialOverHeatingConcern_PreservesOverHeatingStartedReason()
    {
        var resolver =
            new AutonomousAttentionResolver();

        AutonomousAttentionResolution result =
            resolver.Resolve(
                new[]
                {
                    ObservationOf(
                        "HeatWarning",
                        StartTime)
                },
                lowFuelActive: false,
                overHeatingActive: true);

        Assert.Equal(
            AttentionTarget.ShipCondition,
            result.Attention);

        Assert.Equal(
            AutonomousAttentionReason.OverHeatingStarted,
            result.Reason);
    }

    [Fact]
    public void SustainedOverHeating_PreservesSustainedReason()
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

        AutonomousAttentionResolution result =
            resolver.Resolve(
                Array.Empty<Observation>(),
                lowFuelActive: false,
                overHeatingActive: true,
                thermalContext:
                    thermalContext);

        Assert.Equal(
            AttentionTarget.ShipCondition,
            result.Attention);

        Assert.Equal(
            AutonomousAttentionReason.SustainedOverHeating,
            result.Reason);
    }

    [Fact]
    public void AutonomousJudgementContext_PreservesAttentionReason()
    {
        var resolution =
            new AutonomousAttentionResolution(
                Attention:
                    AttentionTarget.ShipCondition,
                Reason:
                    AutonomousAttentionReason.SustainedOverHeating);

        var builder =
            new AutonomousJudgementContextBuilder();

        AutonomousJudgementContext context =
            builder.Build(
                resolution,
                CommanderAvailability.Available);

        Assert.Equal(
            AttentionTarget.ShipCondition,
            context.Attention);

        Assert.Equal(
            AutonomousAttentionReason.SustainedOverHeating,
            context.AttentionReason);

        Assert.Equal(
            CommanderAvailability.Available,
            context.Availability);
    }
}