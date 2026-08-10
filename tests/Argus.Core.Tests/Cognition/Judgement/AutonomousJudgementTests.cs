// -----------------------------------------------------------------------------
// Operation COGNITION
//
// Autonomous judgement foundation.
//
// This test suite validates the path where ARGUS observes a situation,
// evaluates whether it deserves attention, and decides whether communication
// is appropriate.
//
// Unlike Commander request scenarios (FM-001 → FM-004), these scenarios begin
// from ARGUS-owned observations rather than direct Commander intent.
//
// Initial scope:
// - communication restraint;
// - relevance judgement;
// - defer vs communicate decisions.
//
// This is intentionally minimal. Additional judgement inputs should only be
// introduced when an accepted Flight Manual scenario proves they are required.
//
// ----------------------------------------------------------------------------- 
using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Judgement;
using Argus.Core.Cognition.Context;
using Argus.Core;

namespace Argus.Core.Tests.Cognition;

public sealed class AutonomousJudgementTests
{
    private static AutonomousAttentionResolution CommanderAttention()
    {
        return new AutonomousAttentionResolution(
            Attention:
                AttentionTarget.Commander,
            Reason:
                AutonomousAttentionReason.CommanderObservation);
    }

    private static AutonomousAttentionResolution SafetyAttention()
    {
        return new AutonomousAttentionResolution(
            Attention:
                AttentionTarget.Safety,
            Reason:
                AutonomousAttentionReason.LowFuel);
    }
    [Fact]
    public void InterestingObservation_WhenCommanderIsBiologicallySampling_ShouldDeferCommunication()
    {
        var engine =
    new JudgementEngine();

        var resolver =
            new CommanderAvailabilityResolver();

        var availability =
            resolver.Resolve(
                CommanderActivity.BiologicalSampling);
        var builder =
new AutonomousJudgementContextBuilder();

        var context =
     builder.Build(
    CommanderAttention(),
         availability);

        JudgementResult result =
            engine.Evaluate(
                context);
        Assert.Equal(
JudgementOutcome.Defer,
result.Outcome);

        Assert.Equal(
            BehaviourMode.Observer,
            result.Behaviour);

        Assert.False(
            result.ShouldCommunicate);
    }

    [Fact]
    public void InterestingObservation_WhenCommanderIsUnavailable_ShouldDeferCommunication()
    {
        var engine =
            new JudgementEngine();

        var builder =
            new AutonomousJudgementContextBuilder();

        var context =
            builder.Build(
    CommanderAttention(),
                CommanderAvailability.Unavailable);

        JudgementResult result =
            engine.Evaluate(
                context);

        Assert.Equal(
            JudgementOutcome.Defer,
            result.Outcome);

        Assert.Equal(
            BehaviourMode.Observer,
            result.Behaviour);

        Assert.False(
            result.ShouldCommunicate);
    }

    [Fact]
    public void SafetyConcern_WhenCommanderIsUnavailable_ShouldInterruptCommunication()
    {
        var engine =
            new JudgementEngine();

        var builder =
            new AutonomousJudgementContextBuilder();

        var context =
            builder.Build(
    SafetyAttention(),
                CommanderAvailability.Unavailable);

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
    [Fact]
    public void InterestingObservation_WhenCommanderIsInTransit_ShouldCommunicate()
    {
        var engine =
    new JudgementEngine();

        var resolver =
            new CommanderAvailabilityResolver();

        var availability =
            resolver.Resolve(
                CommanderActivity.InTransit);
        var builder =
new AutonomousJudgementContextBuilder();

        var context =
    builder.Build(
    CommanderAttention(),
        availability);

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
    }
    [Fact]
    public void RoutineEnvironmentAttention_WhenCommanderAvailable_ObservesWithoutCommunicating()
    {
        var engine =
            new JudgementEngine();

        var context =
            new AutonomousJudgementContext(
                Attention:
                    AttentionTarget.Environment,
                AttentionReason:
                    AutonomousAttentionReason.None,
                Availability:
                    CommanderAvailability.Available,
                Significance:
                    AutonomousAttentionSignificance.Routine);


        JudgementResult result =
            engine.Evaluate(
                context);


        Assert.Equal(
            JudgementOutcome.Observe,
            result.Outcome);

        Assert.Equal(
            BehaviourMode.Observer,
            result.Behaviour);

        Assert.False(
            result.ShouldCommunicate);

        Assert.False(
            result.RequiresImmediateAttention);
    }


    [Fact]
    public void NoteworthyEnvironmentAttention_WhenCommanderAvailable_Communicates()
    {
        var engine =
            new JudgementEngine();

        var context =
            new AutonomousJudgementContext(
                Attention:
                    AttentionTarget.Environment,
                AttentionReason:
                    AutonomousAttentionReason.None,
                Availability:
                    CommanderAvailability.Available,
                Significance:
                    AutonomousAttentionSignificance.Noteworthy);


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
    public void NoteworthyEnvironmentAttention_WhenCommanderLimited_DefersCommunication()
    {
        var engine =
            new JudgementEngine();

        var context =
            new AutonomousJudgementContext(
                Attention:
                    AttentionTarget.Environment,
                AttentionReason:
                    AutonomousAttentionReason.None,
                Availability:
                    CommanderAvailability.Limited,
                Significance:
                    AutonomousAttentionSignificance.Noteworthy);


        JudgementResult result =
            engine.Evaluate(
                context);


        Assert.Equal(
            JudgementOutcome.Defer,
            result.Outcome);

        Assert.Equal(
            BehaviourMode.Observer,
            result.Behaviour);

        Assert.False(
            result.ShouldCommunicate);

        Assert.False(
            result.RequiresImmediateAttention);
    }
}