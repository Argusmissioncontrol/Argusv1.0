using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;

namespace Argus.Core.Cognition.Judgement;

// -----------------------------------------------------------------------------
// Capability:
//
// Bounded Procedure Delegation
//
// Supported Flight Manual scenarios:
//
// FM-001
// FM-002
// FM-003
// FM-004
//
// This capability determines whether ARGUS may safely execute
// a bounded Commander-delegated procedure such as docking or landing.
//
// -----------------------------------------------------------------------------

/// <summary>
/// Operation JUDGEMENT:
///
/// Produces deterministic judgement from understood context.
///
/// This initial implementation supports only Flight Manual FM-001.
/// Further rules must be introduced through accepted scenarios
/// rather than speculative generalisation.
/// </summary>
public sealed class JudgementEngine
{
    public JudgementResult Evaluate(
    ContextResolution context)
    {
        ArgumentNullException.ThrowIfNull(
            context);

        if (context.Situation == SituationType.ReturnedToShip &&
            context.RelevantActivity != CommanderActivity.Unknown &&
            context.RelevantActivity != CommanderActivity.Idle)
        {
            return new JudgementResult(
                Outcome: JudgementOutcome.Observe,
                Behaviour: BehaviourMode.Crewmate,
                ShouldCommunicate: false,
                RequiresImmediateAttention: false);
        }

        return new JudgementResult(
            Outcome: JudgementOutcome.Observe,
            Behaviour: BehaviourMode.Observer,
            ShouldCommunicate: false,
            RequiresImmediateAttention: false);
    }
    public JudgementResult Evaluate(
        JudgementContext context)


    {
        // FM-002 — ambiguous docking delegation.
        if (context.CommanderIntent == CommanderIntent.Dock &&
            context.Attention == AttentionTarget.Navigation &&
            context.TargetClarity == TargetClarity.Ambiguous)
        {
            return new JudgementResult(
                Outcome: JudgementOutcome.Clarify,
                Behaviour: BehaviourMode.Crewmate,
                ShouldCommunicate: true,
                RequiresImmediateAttention: false);
        }

        // FM-003 — docking procedure unavailable.
        if (context.CommanderIntent == CommanderIntent.Dock &&
            context.Attention == AttentionTarget.Navigation &&
            context.TargetClarity == TargetClarity.Clear &&
            context.ProcedureAvailability == ProcedureAvailability.Unavailable)
        {
            return new JudgementResult(
                Outcome: JudgementOutcome.Refuse,
                Behaviour: BehaviourMode.Crewmate,
                ShouldCommunicate: true,
                RequiresImmediateAttention: false);
        }

        // FM-001 — valid docking delegation.
        if (context.CommanderIntent == CommanderIntent.Dock &&
            context.Attention == AttentionTarget.Navigation &&
            context.TargetClarity == TargetClarity.Clear &&
            context.ProcedureAvailability == ProcedureAvailability.Available &&
            context.OperationalSafety == OperationalSafety.Safe)
        {
            return new JudgementResult(
                Outcome: JudgementOutcome.Act,
                Behaviour: BehaviourMode.Crewmate,
                ShouldCommunicate: true,
                RequiresImmediateAttention: false);
        }

        return new JudgementResult(
            Outcome: JudgementOutcome.Observe,
            Behaviour: BehaviourMode.Observer,
            ShouldCommunicate: false,
            RequiresImmediateAttention: false);
    }
    public JudgementResult Evaluate(
    AutonomousJudgementContext context)
    {
        ArgumentNullException.ThrowIfNull(
            context);

        if (context.Attention == AttentionTarget.Safety)
        {
            return new JudgementResult(
                Outcome: JudgementOutcome.Interrupt,
                Behaviour: BehaviourMode.Guardian,
                ShouldCommunicate: true,
                RequiresImmediateAttention: true);
        }

        if (context.Availability != CommanderAvailability.Available &&
     context.Attention == AttentionTarget.Commander)
        {
            return new JudgementResult(
                Outcome: JudgementOutcome.Defer,
                Behaviour: BehaviourMode.Observer,
                ShouldCommunicate: false,
                RequiresImmediateAttention: false);
        }

        return new JudgementResult(
            Outcome: JudgementOutcome.Communicate,
            Behaviour: BehaviourMode.Crewmate,
            ShouldCommunicate: true,
            RequiresImmediateAttention: false);
    }
}
