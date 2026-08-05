using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;
using Argus.Core.Cognition.Judgement;

namespace Argus.Core.Tests.Cognition;

/// <summary>
/// Operation COGNITION:
///
/// Proves the first bounded deteriorating-condition scenario.
///
/// HeatDamage is not automatically treated as an independent reason
/// for ARGUS to interrupt.
///
/// The accepted scenario is:
///
///     existing low-fuel condition
///         +
///     new HeatDamage evidence
///
/// which establishes that an already-known operational risk has worsened.
///
/// The escalation is recognised once during the same unresolved
/// low-fuel episode rather than narrated repeatedly.
///
/// Judgement remains responsible for deciding the behavioural response.
/// </summary>
public sealed class DeterioratingShipConditionCognitionTests
{
    private static Observation HeatDamage(
        string timestamp)
    {
        return new Observation(
            EventName: "HeatDamage",
            Timestamp:
                DateTimeOffset.Parse(
                    timestamp),
            RawData:
                """
                {
                    "event":"HeatDamage"
                }
                """);
    }

    private static Observation LowFuelWarning(
        string timestamp)
    {
        return new Observation(
            EventName: "LowFuelWarning",
            Timestamp:
                DateTimeOffset.Parse(
                    timestamp),
            RawData:
                """
                {
                    "event":"LowFuelWarning"
                }
                """);
    }

    [Fact]
    public void HeatDamage_WhenLowFuelIsNotActive_DoesNotYetClaimSafetyAttention()
    {
        var resolver =
            new AutonomousAttentionResolver();

        AutonomousAttentionResolution result =
            resolver.Resolve(
                new[]
                {
                    HeatDamage(
                        "2026-08-04T14:39:16Z")
                },
                lowFuelActive: false);

        Assert.Equal(
            AttentionTarget.None,
            result.Attention);
    }

    [Fact]
    public void HeatDamage_WhenLowFuelIsAlreadyActive_ClaimsSafetyAttention()
    {
        var resolver =
            new AutonomousAttentionResolver();

        AutonomousAttentionResolution result =
            resolver.Resolve(
                new[]
                {
                    HeatDamage(
                        "2026-08-04T14:39:16Z")
                },
                lowFuelActive: true);

        Assert.Equal(
            AttentionTarget.Safety,
            result.Attention);
    }

    [Fact]
    public void RepeatedHeatDamageDuringSameLowFuelEpisode_DoesNotClaimSafetyAttentionAgain()
    {
        var resolver =
            new AutonomousAttentionResolver();

        AutonomousAttentionResolution first =
            resolver.Resolve(
                new[]
                {
                    HeatDamage(
                        "2026-08-04T14:39:16Z")
                },
                lowFuelActive: true);

        AutonomousAttentionResolution repeated =
            resolver.Resolve(
                new[]
                {
                    HeatDamage(
                        "2026-08-04T14:39:38Z")
                },
                lowFuelActive: true);

        Assert.Equal(
            AttentionTarget.Safety,
            first.Attention);

        Assert.Equal(
            AttentionTarget.None,
            repeated.Attention);
    }

    [Fact]
    public void HeatDamageAfterLowFuelClearsAndReturns_CanEscalateAgain()
    {
        var resolver =
            new AutonomousAttentionResolver();

        AutonomousAttentionResolution first =
            resolver.Resolve(
                new[]
                {
                    HeatDamage(
                        "2026-08-04T14:39:16Z")
                },
                lowFuelActive: true);

        AutonomousAttentionResolution cleared =
            resolver.Resolve(
                Array.Empty<Observation>(),
                lowFuelActive: false);

        AutonomousAttentionResolution later =
            resolver.Resolve(
                new[]
                {
                    HeatDamage(
                        "2026-08-04T15:00:00Z")
                },
                lowFuelActive: true);

        Assert.Equal(
            AttentionTarget.Safety,
            first.Attention);

        Assert.Equal(
            AttentionTarget.None,
            cleared.Attention);

        Assert.Equal(
            AttentionTarget.Safety,
            later.Attention);
    }

    [Fact]
    public void LowFuelWarningAndHeatDamageInSameCycle_CountAsOneSafetyEscalation()
    {
        var resolver =
            new AutonomousAttentionResolver();

        AutonomousAttentionResolution initial =
            resolver.Resolve(
                new Observation[]
                {
                    LowFuelWarning(
                        "2026-08-04T14:39:15Z"),

                    HeatDamage(
                        "2026-08-04T14:39:16Z")
                },
                lowFuelActive: true);

        AutonomousAttentionResolution repeatedHeatDamage =
            resolver.Resolve(
                new[]
                {
                    HeatDamage(
                        "2026-08-04T14:39:38Z")
                },
                lowFuelActive: true);

        Assert.Equal(
            AttentionTarget.Safety,
            initial.Attention);

        Assert.Equal(
            AttentionTarget.None,
            repeatedHeatDamage.Attention);
    }

    [Fact]
    public void HeatDamageDuringActiveLowFuel_InterruptsAsGuardian()
    {
        var attentionResolver =
            new AutonomousAttentionResolver();

        AutonomousAttentionResolution attention =
            attentionResolver.Resolve(
                new[]
                {
                    HeatDamage(
                        "2026-08-04T14:39:16Z")
                },
                lowFuelActive: true);

        Assert.Equal(
            AttentionTarget.Safety,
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
            JudgementOutcome.Interrupt,
            result.Outcome);

        Assert.Equal(
            BehaviourMode.Guardian,
            result.Behaviour);

        Assert.True(
            result.ShouldCommunicate);

        Assert.True(
            result.RequiresImmediateAttention);
    }
}