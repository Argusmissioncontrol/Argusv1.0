using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;
using Argus.Core.Cognition.Judgement;
using Argus.Core.Cognition.Perception;

namespace Argus.Core.Tests.Cognition.Context;

/// <summary>
/// FM-006 current-safety Context.
///
/// These tests prove only the interdiction-context seam and its reuse of
/// established Safety Judgement.
///
/// They do not implement Commander-language conversation handling.
/// </summary>
public sealed class InterdictionAttentionResolverTests
{
    private static readonly DateTimeOffset ObservedAt =
        DateTimeOffset.Parse(
            "2026-08-23T20:00:00Z");


    [Fact]
    public void Resolve_FreshActiveInterdiction_ClaimsSafetyAttention()
    {
        var resolver =
            new InterdictionAttentionResolver();


        AutonomousAttentionResolution result =
            Assert.IsType<AutonomousAttentionResolution>(
                resolver.Resolve(
                    Status(
                        beingInterdicted:
                            true),
                    Fresh()));


        Assert.Equal(
            AttentionTarget.Safety,
            result.Attention);

        Assert.Equal(
            AutonomousAttentionReason.ActiveInterdiction,
            result.Reason);
    }


    [Fact]
    public void Resolve_FreshInactiveInterdiction_ExplicitlyHasNoInterdictionAttention()
    {
        var resolver =
            new InterdictionAttentionResolver();


        AutonomousAttentionResolution result =
            Assert.IsType<AutonomousAttentionResolution>(
                resolver.Resolve(
                    Status(
                        beingInterdicted:
                            false),
                    Fresh()));


        Assert.Equal(
            AutonomousAttentionResolution.None,
            result);
    }


    [Fact]
    public void Resolve_StaleActiveInterdiction_RemainsUnknown()
    {
        var resolver =
            new InterdictionAttentionResolver();


        AutonomousAttentionResolution? result =
            resolver.Resolve(
                Status(
                    beingInterdicted:
                        true),
                Stale());


        Assert.Null(
            result);
    }


    [Fact]
    public void Resolve_NoStatusSnapshot_RemainsUnknown()
    {
        var resolver =
            new InterdictionAttentionResolver();


        AutonomousAttentionResolution? result =
            resolver.Resolve(
                status:
                    null,
                NoStatus());


        Assert.Null(
            result);
    }


    [Fact]
    public void FreshActiveInterdiction_ReusesExistingSafetyGuardianJudgement()
    {
        var resolver =
            new InterdictionAttentionResolver();


        AutonomousAttentionResolution attention =
            Assert.IsType<AutonomousAttentionResolution>(
                resolver.Resolve(
                    Status(
                        beingInterdicted:
                            true),
                    Fresh()));


        AutonomousJudgementContext context =
            new AutonomousJudgementContextBuilder()
                .Build(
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


    private static EliteStatus Status(
        bool beingInterdicted)
    {
        long flags =
            beingInterdicted
                ? 1L << 23
                : 0;


        return new EliteStatus(
            Timestamp:
                ObservedAt,
            SelectedWeapon:
                null,
            SelectedWeaponLocalised:
                null,
            Flags:
                flags);
    }


    private static EliteStatusFreshnessContext Fresh()
    {
        return new EliteStatusFreshnessContext(
            HasSnapshot:
                true,
            IsFresh:
                true,
            Age:
                TimeSpan.FromSeconds(2));
    }


    private static EliteStatusFreshnessContext Stale()
    {
        return new EliteStatusFreshnessContext(
            HasSnapshot:
                true,
            IsFresh:
                false,
            Age:
                TimeSpan.FromSeconds(30));
    }


    private static EliteStatusFreshnessContext NoStatus()
    {
        return new EliteStatusFreshnessContext(
            HasSnapshot:
                false,
            IsFresh:
                false,
            Age:
                null);
    }
}