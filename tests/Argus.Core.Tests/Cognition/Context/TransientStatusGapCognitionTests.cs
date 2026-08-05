using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;

namespace Argus.Core.Tests.Cognition;

/// <summary>
/// Operation COGNITION:
///
/// Defines the truth boundary for a transient missing Status.json snapshot.
///
/// A missing snapshot means current factual status is unavailable.
///
/// It does not prove recovery and must not re-arm already-recognised
/// autonomous concerns.
///
/// It also cannot prove uninterrupted temporal continuity, so unknown time
/// must not count toward sustained-condition duration.
/// </summary>
public sealed class TransientStatusGapCognitionTests
{
    private static readonly TimeSpan SustainedThreshold =
        TimeSpan.FromSeconds(10);

    private static readonly DateTimeOffset StartTime =
        DateTimeOffset.Parse(
            "2026-08-05T09:00:00Z");

    private static Observation HeatWarning(
        DateTimeOffset timestamp)
    {
        return new Observation(
            EventName: "HeatWarning",
            Timestamp: timestamp,
            RawData:
                """
                {
                    "event":"HeatWarning"
                }
                """);
    }

    private static Observation HeatDamage(
        DateTimeOffset timestamp)
    {
        return new Observation(
            EventName: "HeatDamage",
            Timestamp: timestamp,
            RawData:
                """
                {
                    "event":"HeatDamage"
                }
                """);
    }

    [Fact]
    public void OverHeatingAttention_WhenStatusSnapshotIsUnavailable_DoesNotRearmConcern()
    {
        var resolver =
            new AutonomousAttentionResolver();

        AutonomousAttentionResolution initial =
            resolver.Resolve(
                new[]
                {
                    HeatWarning(
                        StartTime)
                },
                lowFuelActive: false,
                overHeatingActive: true);

        AutonomousAttentionResolution unavailable =
            resolver.Resolve(
                Array.Empty<Observation>(),
                lowFuelActive: null,
                overHeatingActive: null);

        AutonomousAttentionResolution resumed =
            resolver.Resolve(
                new[]
                {
                    HeatWarning(
                        StartTime.AddSeconds(8))
                },
                lowFuelActive: false,
                overHeatingActive: true);

        Assert.Equal(
            AttentionTarget.ShipCondition,
            initial.Attention);

        Assert.Equal(
            AttentionTarget.None,
            unavailable.Attention);

        Assert.Equal(
            AttentionTarget.None,
            resumed.Attention);
    }

    [Fact]
    public void LowFuelDeterioration_WhenStatusSnapshotIsUnavailable_DoesNotRearmEscalation()
    {
        var resolver =
            new AutonomousAttentionResolver();

        AutonomousAttentionResolution firstDamage =
            resolver.Resolve(
                new[]
                {
                    HeatDamage(
                        StartTime)
                },
                lowFuelActive: true,
                overHeatingActive: false);

        AutonomousAttentionResolution unavailable =
            resolver.Resolve(
                Array.Empty<Observation>(),
                lowFuelActive: null,
                overHeatingActive: null);

        AutonomousAttentionResolution repeatedDamage =
            resolver.Resolve(
                new[]
                {
                    HeatDamage(
                        StartTime.AddSeconds(8))
                },
                lowFuelActive: true,
                overHeatingActive: false);

        Assert.Equal(
            AttentionTarget.Safety,
            firstDamage.Attention);

        Assert.Equal(
            AttentionTarget.None,
            unavailable.Attention);

        Assert.Equal(
            AttentionTarget.None,
            repeatedDamage.Attention);
    }

    [Fact]
    public void ThermalContext_WhenStatusSnapshotIsUnavailable_ReturnsNoCurrentContext()
    {
        var resolver =
            new ThermalConditionContextResolver(
                SustainedThreshold);

        resolver.Resolve(
            overHeatingActive: true,
            now: StartTime);

        ThermalConditionContext? unavailable =
            resolver.Resolve(
                overHeatingActive: null,
                now:
                    StartTime.AddSeconds(4));

        Assert.Null(
            unavailable);
    }

    [Fact]
    public void ThermalContext_AfterUnavailableSnapshot_RestartsContinuousDuration()
    {
        var resolver =
            new ThermalConditionContextResolver(
                SustainedThreshold);

        resolver.Resolve(
            overHeatingActive: true,
            now: StartTime);

        ThermalConditionContext beforeGap =
            resolver.Resolve(
                overHeatingActive: true,
                now:
                    StartTime.AddSeconds(4));

        resolver.Resolve(
            overHeatingActive: null,
            now:
                StartTime.AddSeconds(6));

        ThermalConditionContext resumed =
            resolver.Resolve(
                overHeatingActive: true,
                now:
                    StartTime.AddSeconds(12));

        ThermalConditionContext nineSecondsAfterResume =
            resolver.Resolve(
                overHeatingActive: true,
                now:
                    StartTime.AddSeconds(21));

        ThermalConditionContext sustained =
            resolver.Resolve(
                overHeatingActive: true,
                now:
                    StartTime.AddSeconds(22));

        Assert.Equal(
            TimeSpan.FromSeconds(4),
            beforeGap.Duration);

        Assert.Equal(
            TimeSpan.Zero,
            resumed.Duration);

        Assert.False(
            resumed.IsSustained);

        Assert.Equal(
            TimeSpan.FromSeconds(9),
            nineSecondsAfterResume.Duration);

        Assert.False(
            nineSecondsAfterResume.IsSustained);

        Assert.Equal(
            TimeSpan.FromSeconds(10),
            sustained.Duration);

        Assert.True(
            sustained.IsSustained);

        Assert.True(
            sustained.BecameSustained);
    }

    [Fact]
    public void ThermalContext_WhenAlreadySustainedBeforeGap_DoesNotBecomeSustainedAgain()
    {
        var resolver =
            new ThermalConditionContextResolver(
                SustainedThreshold);

        resolver.Resolve(
            overHeatingActive: true,
            now: StartTime);

        ThermalConditionContext firstSustained =
            resolver.Resolve(
                overHeatingActive: true,
                now:
                    StartTime.AddSeconds(10));

        resolver.Resolve(
            overHeatingActive: null,
            now:
                StartTime.AddSeconds(12));

        ThermalConditionContext resumed =
            resolver.Resolve(
                overHeatingActive: true,
                now:
                    StartTime.AddSeconds(20));

        ThermalConditionContext sustainedAgain =
            resolver.Resolve(
                overHeatingActive: true,
                now:
                    StartTime.AddSeconds(30));

        Assert.True(
            firstSustained.BecameSustained);

        Assert.Equal(
            TimeSpan.Zero,
            resumed.Duration);

        Assert.True(
            sustainedAgain.IsSustained);

        Assert.False(
            sustainedAgain.BecameSustained);
    }

    [Fact]
    public void ThermalContext_KnownCoolingAfterGap_RearmsFutureSustainedCondition()
    {
        var resolver =
            new ThermalConditionContextResolver(
                SustainedThreshold);

        resolver.Resolve(
            overHeatingActive: true,
            now: StartTime);

        resolver.Resolve(
            overHeatingActive: true,
            now:
                StartTime.AddSeconds(10));

        resolver.Resolve(
            overHeatingActive: null,
            now:
                StartTime.AddSeconds(12));

        ThermalConditionContext cooled =
            resolver.Resolve(
                overHeatingActive: false,
                now:
                    StartTime.AddSeconds(20));

        resolver.Resolve(
            overHeatingActive: true,
            now:
                StartTime.AddSeconds(30));

        ThermalConditionContext sustainedAgain =
            resolver.Resolve(
                overHeatingActive: true,
                now:
                    StartTime.AddSeconds(40));

        Assert.False(
            cooled.OverHeating);

        Assert.True(
            sustainedAgain.IsSustained);

        Assert.True(
            sustainedAgain.BecameSustained);
    }
}