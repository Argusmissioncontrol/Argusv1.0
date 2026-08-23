using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Judgement;

namespace Argus.Core.Tests.Cognition;

public sealed class JudgementEngineTests
{
    [Fact]
    public void Evaluate_ValidDockingDelegation_ActsAsCrewmate()
    {
        // Flight Manual FM-001:
        //
        // The Commander has selected a known station,
        // docking is available, and no danger exists.
        //
        // ARGUS may execute the bounded procedure,
        // but it must not assume broader control.

        var context = new JudgementContext(
            CommanderIntent: CommanderIntent.Dock,
            Attention: AttentionTarget.Navigation,
            TargetClarity: TargetClarity.Clear,
            ProcedureAvailability: ProcedureAvailability.Available,
            OperationalSafety: OperationalSafety.Safe);

        var engine = new JudgementEngine();

        JudgementResult result =
            engine.Evaluate(context);

        Assert.Equal(
            JudgementOutcome.Act,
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
    public void Evaluate_AmbiguousDockingDelegation_ClarifiesAsCrewmate()
    {
        // Flight Manual FM-002:
        //
        // The Commander appears to request docking assistance,
        // but no unambiguous target has been established.
        //
        // ARGUS must clarify rather than invent authority.

        var context = new JudgementContext(
            CommanderIntent: CommanderIntent.Dock,
            Attention: AttentionTarget.Navigation,
            TargetClarity: TargetClarity.Ambiguous,
            ProcedureAvailability: ProcedureAvailability.Available,
            OperationalSafety: OperationalSafety.Safe);

        var engine = new JudgementEngine();

        JudgementResult result =
            engine.Evaluate(context);

        Assert.Equal(
            JudgementOutcome.Clarify,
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
    public void Dock_WhenProcedureUnavailable_RefusesAsCrewmate()
    {
        var context =
            new JudgementContext(
                CommanderIntent: CommanderIntent.Dock,
                Attention: AttentionTarget.Navigation,
                TargetClarity: TargetClarity.Clear,
                ProcedureAvailability:
                    ProcedureAvailability.Unavailable,
                OperationalSafety:
                    OperationalSafety.Unknown);

        var engine =
            new JudgementEngine();

        JudgementResult result =
            engine.Evaluate(context);

        Assert.Equal(
            JudgementOutcome.Refuse,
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
    public void Evaluate_ReturnedToShipWithoutAdditionalSignificance_ObservesWithoutCommunicating()
    {
        var engine =
            new JudgementEngine();

        var context =
    new ContextResolution(
        Situation:
            SituationType.ReturnedToShip,
        RelevantActivity:
            CommanderActivity.Unknown);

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
    public void Evaluate_ReturnedToShipAfterBiologicalSampling_RequiresJudgement()
    {
        var engine =
            new JudgementEngine();

        var context =
            new ContextResolution(
                Situation:
                    SituationType.ReturnedToShip,
                RelevantActivity:
                    CommanderActivity.BiologicalSampling);

        JudgementResult result =
            engine.Evaluate(
                context);

        Assert.Equal(
            JudgementOutcome.Observe,
            result.Outcome);

        Assert.Equal(
BehaviourMode.Crewmate,
result.Behaviour);

        Assert.False(
            result.ShouldCommunicate);
        Assert.False(
result.RequiresImmediateAttention);
    }


    [Fact]
    public void Evaluate_CommanderRequestDuringActiveSafety_InterruptsAsGuardian()
    {
        // FM-006:
        //
        // A Commander-originated request is competing with an already
        // established current Safety concern.
        //
        // Understanding of the conversational request is deliberately
        // outside this test.
        //
        // This regression proves only the Judgement law:
        // current Safety owns attention and must interrupt ordinary
        // Commander-request processing as Guardian.
        var context =
            new JudgementContext(
                CommanderIntent:
                    CommanderIntent.Unknown,
                Attention:
                    AttentionTarget.Safety,
                TargetClarity:
                    TargetClarity.Ambiguous,
                ProcedureAvailability:
                    ProcedureAvailability.Available,
                OperationalSafety:
                    OperationalSafety.Safe);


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
