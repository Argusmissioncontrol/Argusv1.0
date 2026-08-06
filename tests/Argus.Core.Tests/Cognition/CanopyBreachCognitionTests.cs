using Argus.Core.Cognition.Communication;
using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;
using Argus.Core.Cognition.Judgement;
using Argus.Core.Cognition.Perception;

namespace Argus.Core.Tests.Cognition;

/// <summary>
/// Operation COGNITION:
///
/// Proves the first bounded canopy-breach Guardian scenario.
///
/// Truth boundary:
///
/// - CockpitBreached is authoritative evidence that a breach occurred.
/// - the new occurrence claims immediate Safety attention;
/// - Judgement owns Guardian interruption;
/// - Expression communicates only the established breach fact;
/// - no oxygen countdown is invented;
/// - no persistent breach/recovery model is created yet;
/// - RebootRepair does not by itself establish canopy recovery.
///
/// This slice deliberately reuses the existing generic journal-perception
/// plumbing rather than introducing a canopy-specific telemetry reader.
/// </summary>
public sealed class CanopyBreachCognitionTests
{
    private static readonly DateTimeOffset StartTime =
        DateTimeOffset.Parse(
            "2026-08-07T00:20:00Z");

    private static Observation ObservationOf(
        string eventName)
    {
        return new Observation(
            EventName:
                eventName,
            Timestamp:
                StartTime,
            RawData:
                $$"""
                {
                    "timestamp":"2026-08-07T00:20:00Z",
                    "event":"{{eventName}}"
                }
                """);
    }

    [Fact]
    public void JournalPerception_CockpitBreached_PreservesAuthoritativeObservation()
    {
        const string journalLine =
            """
            {
                "timestamp":"2026-08-07T00:20:00Z",
                "event":"CockpitBreached"
            }
            """;

        var perception =
            new JournalPerception();

        Observation? observation =
            perception.Perceive(
                journalLine);

        Assert.NotNull(
            observation);

        Assert.Equal(
            "CockpitBreached",
            observation.EventName);

        Assert.Equal(
            StartTime,
            observation.Timestamp);

        Assert.Equal(
            journalLine,
            observation.RawData);
    }

    [Fact]
    public void CockpitBreached_ClaimsSafetyAttentionWithSemanticReason()
    {
        var resolver =
            new AutonomousAttentionResolver();

        AutonomousAttentionResolution result =
            resolver.Resolve(
                new[]
                {
                    ObservationOf(
                        "CockpitBreached")
                },
                lowFuelActive: false,
                overHeatingActive: false);

        Assert.Equal(
            AttentionTarget.Safety,
            result.Attention);

        Assert.Equal(
            AutonomousAttentionReason.CanopyBreached,
            result.Reason);
    }

    [Fact]
    public void CockpitBreached_WhenCommanderAvailabilityLimited_StillInterruptsAsGuardian()
    {
        var resolver =
            new AutonomousAttentionResolver();

        AutonomousAttentionResolution attention =
            resolver.Resolve(
                new[]
                {
                    ObservationOf(
                        "CockpitBreached")
                });

        var builder =
            new AutonomousJudgementContextBuilder();

        AutonomousJudgementContext context =
            builder.Build(
                attention,
                CommanderAvailability.Limited);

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
    public void CockpitBreached_ProducesBoundedDeterministicExpression()
    {
        var resolver =
            new AutonomousAttentionResolver();

        AutonomousAttentionResolution attention =
            resolver.Resolve(
                new[]
                {
                    ObservationOf(
                        "CockpitBreached")
                });

        var context =
            new AutonomousJudgementContextBuilder()
                .Build(
                    attention,
                    CommanderAvailability.Available);

        JudgementResult judgement =
            new JudgementEngine()
                .Evaluate(
                    context);

        string? expression =
            new AutonomousJudgementExpression()
                .Express(
                    context,
                    judgement);

        Assert.Equal(
            "Canopy breach.",
            expression);

        Assert.DoesNotContain(
            "oxygen",
            expression!,
            StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void CockpitBreached_WithNoNewBreachEvent_DoesNotRepeatAttention()
    {
        var resolver =
            new AutonomousAttentionResolver();

        AutonomousAttentionResolution first =
            resolver.Resolve(
                new[]
                {
                    ObservationOf(
                        "CockpitBreached")
                });

        AutonomousAttentionResolution unchanged =
            resolver.Resolve(
                Array.Empty<Observation>());

        Assert.Equal(
            AttentionTarget.Safety,
            first.Attention);

        Assert.Equal(
            AutonomousAttentionReason.CanopyBreached,
            first.Reason);

        Assert.Equal(
            AttentionTarget.None,
            unchanged.Attention);

        Assert.Equal(
            AutonomousAttentionReason.None,
            unchanged.Reason);
    }

    [Fact]
    public void RebootRepair_WithoutNewCockpitBreach_DoesNotInventCanopyRecoveryOrAttention()
    {
        var resolver =
            new AutonomousAttentionResolver();

        AutonomousAttentionResolution result =
            resolver.Resolve(
                new[]
                {
                    ObservationOf(
                        "RebootRepair")
                });

        Assert.Equal(
            AttentionTarget.None,
            result.Attention);

        Assert.Equal(
            AutonomousAttentionReason.None,
            result.Reason);
    }

    [Fact]
    public void CockpitBreached_WithLowFuelSameCycle_PrioritizesAcuteCanopyBreach()
    {
        var resolver =
            new AutonomousAttentionResolver();

        AutonomousAttentionResolution result =
            resolver.Resolve(
                new[]
                {
                    ObservationOf(
                        "LowFuelWarning"),

                    ObservationOf(
                        "CockpitBreached")
                },
                lowFuelActive: true,
                overHeatingActive: false);

        Assert.Equal(
            AttentionTarget.Safety,
            result.Attention);

        Assert.Equal(
            AutonomousAttentionReason.CanopyBreached,
            result.Reason);
    }
}