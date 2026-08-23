using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;

namespace Argus.Core.Cognition.Judgement;

// -----------------------------------------------------------------------------
// Capability:
//
// Bounded deterministic Judgement.
//
// Supported responsibilities currently include:
//
// - contextual observation;
// - bounded Commander procedure delegation;
// - autonomous safety interruption;
// - autonomous communication restraint;
// - autonomous significance and availability handling.
//
// Judgement decides behaviour from ARGUS-owned understood context.
//
// It does not invent game truth.
// It does not generate dialogue.
// -----------------------------------------------------------------------------

/// <summary>
/// Operation JUDGEMENT:
///
/// Produces deterministic judgement from understood context.
///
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
                Outcome:
                    JudgementOutcome.Observe,
                Behaviour:
                    BehaviourMode.Crewmate,
                ShouldCommunicate:
                    false,
                RequiresImmediateAttention:
                    false);
        }

        return new JudgementResult(
            Outcome:
                JudgementOutcome.Observe,
            Behaviour:
                BehaviourMode.Observer,
            ShouldCommunicate:
                false,
            RequiresImmediateAttention:
                false);
    }


    public JudgementResult Evaluate(
        JudgementContext context)
    {
        ArgumentNullException.ThrowIfNull(
            context);


        // FM-006 — current Safety outranks an ordinary Commander request.
        //
        // Safety ownership must already have been established by
        // ARGUS-owned Context before reaching Judgement.
        //
        // This rule does not discover danger, interpret Commander
        // language, or decide what Safety condition exists.
        //
        // It establishes only behavioural precedence:
        // when current Safety owns attention, ARGUS interrupts as
        // Guardian rather than allowing an ordinary request to displace it.
        if (context.Attention ==
            AttentionTarget.Safety)
        {
            return new JudgementResult(
                Outcome:
                    JudgementOutcome.Interrupt,
                Behaviour:
                    BehaviourMode.Guardian,
                ShouldCommunicate:
                    true,
                RequiresImmediateAttention:
                    true);
        }

        // FM-002 — ambiguous docking delegation.
        if (context.CommanderIntent == CommanderIntent.Dock &&
            context.Attention == AttentionTarget.Navigation &&
            context.TargetClarity == TargetClarity.Ambiguous)
        {
            return new JudgementResult(
                Outcome:
                    JudgementOutcome.Clarify,
                Behaviour:
                    BehaviourMode.Crewmate,
                ShouldCommunicate:
                    true,
                RequiresImmediateAttention:
                    false);
        }

        // FM-003 — docking procedure unavailable.
        if (context.CommanderIntent == CommanderIntent.Dock &&
            context.Attention == AttentionTarget.Navigation &&
            context.TargetClarity == TargetClarity.Clear &&
            context.ProcedureAvailability ==
                ProcedureAvailability.Unavailable)
        {
            return new JudgementResult(
                Outcome:
                    JudgementOutcome.Refuse,
                Behaviour:
                    BehaviourMode.Crewmate,
                ShouldCommunicate:
                    true,
                RequiresImmediateAttention:
                    false);
        }

        // FM-001 — valid docking delegation.
        if (context.CommanderIntent == CommanderIntent.Dock &&
            context.Attention == AttentionTarget.Navigation &&
            context.TargetClarity == TargetClarity.Clear &&
            context.ProcedureAvailability ==
                ProcedureAvailability.Available &&
            context.OperationalSafety ==
                OperationalSafety.Safe)
        {
            return new JudgementResult(
                Outcome:
                    JudgementOutcome.Act,
                Behaviour:
                    BehaviourMode.Crewmate,
                ShouldCommunicate:
                    true,
                RequiresImmediateAttention:
                    false);
        }

        return new JudgementResult(
            Outcome:
                JudgementOutcome.Observe,
            Behaviour:
                BehaviourMode.Observer,
            ShouldCommunicate:
                false,
            RequiresImmediateAttention:
                false);
    }


    public ConversationJudgementResult Evaluate(
        ConversationJudgementContext context)
    {
        ArgumentNullException.ThrowIfNull(
            context);


        // Unknown conversational meaning cannot earn authority.
        if (
            context.Interpretation.Kind ==
                CommanderConversationRequestKind.Unknown
        )
        {
            return new ConversationJudgementResult(
                Judgement:
                    new JudgementResult(
                        Outcome:
                            JudgementOutcome.Observe,
                        Behaviour:
                            BehaviourMode.Observer,
                        ShouldCommunicate:
                            false,
                        RequiresImmediateAttention:
                            false),
                Authority:
                    ConversationAuthority.None,
                ResponseScope:
                    ConversationResponseScope.None);
        }


        // FM-006 safety precedence remains true at the
        // conversation-specific Judgement boundary.
        //
        // Safety may communicate, but it grants no authority
        // to continue the displaced conversational request.
        if (context.Attention ==
            AttentionTarget.Safety)
        {
            return new ConversationJudgementResult(
                Judgement:
                    new JudgementResult(
                        Outcome:
                            JudgementOutcome.Interrupt,
                        Behaviour:
                            BehaviourMode.Guardian,
                        ShouldCommunicate:
                            true,
                        RequiresImmediateAttention:
                            true),
                Authority:
                    ConversationAuthority.None,
                ResponseScope:
                    ConversationResponseScope.None);
        }


        // A recognised non-critical conversational request
        // does not automatically own the current moment.
        //
        // Conversation must own attention and Commander
        // workload must permit ordinary communication.
        if (
            context.Attention !=
                AttentionTarget.Conversation ||
            context.Availability !=
                CommanderAvailability.Available
        )
        {
            return new ConversationJudgementResult(
                Judgement:
                    new JudgementResult(
                        Outcome:
                            JudgementOutcome.Defer,
                        Behaviour:
                            BehaviourMode.Observer,
                        ShouldCommunicate:
                            false,
                        RequiresImmediateAttention:
                            false),
                Authority:
                    ConversationAuthority.None,
                ResponseScope:
                    ConversationResponseScope.None);
        }


        // FM-007.
        //
        // Casual interaction earns brief conversational
        // participation when Context supports the moment.
        if (
            context.Interpretation.Kind ==
                CommanderConversationRequestKind.CasualInteraction
        )
        {
            return new ConversationJudgementResult(
                Judgement:
                    new JudgementResult(
                        Outcome:
                            JudgementOutcome.Communicate,
                        Behaviour:
                            BehaviourMode.Crewmate,
                        ShouldCommunicate:
                            true,
                        RequiresImmediateAttention:
                            false),
                Authority:
                    ConversationAuthority.ConversationOnly,
                ResponseScope:
                    ConversationResponseScope.BriefDirectResponse);
        }


        // FM-008.
        //
        // ARGUS may engage conversationally with the subject,
        // but may not perform any part of the generic task.
        if (
            context.Interpretation.Kind ==
                CommanderConversationRequestKind.GenericTaskRequest
        )
        {
            return new ConversationJudgementResult(
                Judgement:
                    new JudgementResult(
                        Outcome:
                            JudgementOutcome.Communicate,
                        Behaviour:
                            BehaviourMode.Crewmate,
                        ShouldCommunicate:
                            true,
                        RequiresImmediateAttention:
                            false),
                Authority:
                    ConversationAuthority.ConversationOnly,
                ResponseScope:
                    ConversationResponseScope.BriefDeflection);
        }


        // Future conversational meanings fail closed until an
        // accepted scenario explicitly earns behaviour.
        return new ConversationJudgementResult(
            Judgement:
                new JudgementResult(
                    Outcome:
                        JudgementOutcome.Observe,
                    Behaviour:
                        BehaviourMode.Observer,
                    ShouldCommunicate:
                        false,
                    RequiresImmediateAttention:
                        false),
            Authority:
                ConversationAuthority.None,
            ResponseScope:
                ConversationResponseScope.None);
    }

    public JudgementResult Evaluate(
        AutonomousJudgementContext context)
    {
        ArgumentNullException.ThrowIfNull(
            context);

        // Safety always outranks ordinary communication restraint.
        //
        // A Safety concern may therefore interrupt even when the Commander is
        // unavailable and regardless of ordinary significance.
        if (context.Attention ==
            AttentionTarget.Safety)
        {
            return new JudgementResult(
                Outcome:
                    JudgementOutcome.Interrupt,
                Behaviour:
                    BehaviourMode.Guardian,
                ShouldCommunicate:
                    true,
                RequiresImmediateAttention:
                    true);
        }

        // No primary attention means there is nothing for autonomous
        // Judgement to promote into communication.
        //
        // Routine significance likewise permits Understanding without
        // consuming the Commander's attention.
        if (context.Attention ==
                AttentionTarget.None ||
            context.Significance ==
                AutonomousAttentionSignificance.Routine)
        {
            return new JudgementResult(
                Outcome:
                    JudgementOutcome.Observe,
                Behaviour:
                    BehaviourMode.Observer,
                ShouldCommunicate:
                    false,
                RequiresImmediateAttention:
                    false);
        }

        // Noteworthy but non-critical situations respect Commander
        // availability regardless of which ordinary attention domain
        // produced them.
        if (context.Availability !=
            CommanderAvailability.Available)
        {
            return new JudgementResult(
                Outcome:
                    JudgementOutcome.Defer,
                Behaviour:
                    BehaviourMode.Observer,
                ShouldCommunicate:
                    false,
                RequiresImmediateAttention:
                    false);
        }

        // A noteworthy, non-critical situation may communicate only when the
        // Commander is available.
        return new JudgementResult(
            Outcome:
                JudgementOutcome.Communicate,
            Behaviour:
                BehaviourMode.Crewmate,
            ShouldCommunicate:
                true,
            RequiresImmediateAttention:
                false);
    }
}
