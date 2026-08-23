using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;
using Argus.Core.Cognition.Judgement;

namespace Argus.Core.Tests.Cognition.Judgement;

/// <summary>
/// FM-006 / FM-007 / FM-008 conversation-specific Judgement.
///
/// Understanding has already established what kind of conversational request
/// the Commander made.
///
/// These tests prove what ARGUS is authorised to do with that meaning.
///
/// They do not generate dialogue or invoke a language model.
/// </summary>
public sealed class ConversationJudgementTests
{
    [Fact]
    public void Fm007_AvailableCasualInteraction_AuthorisesBriefDirectCrewmateResponse()
    {
        var context =
            new ConversationJudgementContext(
                Interpretation:
                    new CommanderConversationInterpretation(
                        CommanderConversationRequestKind.CasualInteraction),
                Attention:
                    AttentionTarget.Conversation,
                Availability:
                    CommanderAvailability.Available);

        var engine =
            new JudgementEngine();


        ConversationJudgementResult result =
            engine.Evaluate(
                context);


        Assert.Equal(
            JudgementOutcome.Communicate,
            result.Judgement.Outcome);

        Assert.Equal(
            BehaviourMode.Crewmate,
            result.Judgement.Behaviour);

        Assert.True(
            result.Judgement.ShouldCommunicate);

        Assert.False(
            result.Judgement.RequiresImmediateAttention);

        Assert.Equal(
            ConversationAuthority.ConversationOnly,
            result.Authority);

        Assert.Equal(
            ConversationResponseScope.BriefDirectResponse,
            result.ResponseScope);
    }


    [Fact]
    public void Fm008_AvailableGenericTaskRequest_AuthorisesBriefDeflectionOnly()
    {
        var context =
            new ConversationJudgementContext(
                Interpretation:
                    new CommanderConversationInterpretation(
                        CommanderConversationRequestKind.GenericTaskRequest),
                Attention:
                    AttentionTarget.Conversation,
                Availability:
                    CommanderAvailability.Available);

        var engine =
            new JudgementEngine();


        ConversationJudgementResult result =
            engine.Evaluate(
                context);


        Assert.Equal(
            JudgementOutcome.Communicate,
            result.Judgement.Outcome);

        Assert.Equal(
            BehaviourMode.Crewmate,
            result.Judgement.Behaviour);

        Assert.True(
            result.Judgement.ShouldCommunicate);

        Assert.False(
            result.Judgement.RequiresImmediateAttention);

        Assert.Equal(
            ConversationAuthority.ConversationOnly,
            result.Authority);

        Assert.Equal(
            ConversationResponseScope.BriefDeflection,
            result.ResponseScope);
    }


    [Fact]
    public void CasualInteraction_WhenCommanderAvailabilityLimited_DefersWithoutAuthority()
    {
        var context =
            new ConversationJudgementContext(
                Interpretation:
                    new CommanderConversationInterpretation(
                        CommanderConversationRequestKind.CasualInteraction),
                Attention:
                    AttentionTarget.Conversation,
                Availability:
                    CommanderAvailability.Limited);

        var engine =
            new JudgementEngine();


        ConversationJudgementResult result =
            engine.Evaluate(
                context);


        Assert.Equal(
            JudgementOutcome.Defer,
            result.Judgement.Outcome);

        Assert.Equal(
            BehaviourMode.Observer,
            result.Judgement.Behaviour);

        Assert.False(
            result.Judgement.ShouldCommunicate);

        Assert.False(
            result.Judgement.RequiresImmediateAttention);

        Assert.Equal(
            ConversationAuthority.None,
            result.Authority);

        Assert.Equal(
            ConversationResponseScope.None,
            result.ResponseScope);
    }


    [Fact]
    public void CasualInteraction_WhenConversationDoesNotOwnAttention_DefersWithoutAuthority()
    {
        var context =
            new ConversationJudgementContext(
                Interpretation:
                    new CommanderConversationInterpretation(
                        CommanderConversationRequestKind.CasualInteraction),
                Attention:
                    AttentionTarget.Navigation,
                Availability:
                    CommanderAvailability.Available);

        var engine =
            new JudgementEngine();


        ConversationJudgementResult result =
            engine.Evaluate(
                context);


        Assert.Equal(
            JudgementOutcome.Defer,
            result.Judgement.Outcome);

        Assert.Equal(
            BehaviourMode.Observer,
            result.Judgement.Behaviour);

        Assert.False(
            result.Judgement.ShouldCommunicate);

        Assert.Equal(
            ConversationAuthority.None,
            result.Authority);

        Assert.Equal(
            ConversationResponseScope.None,
            result.ResponseScope);
    }


    [Fact]
    public void Fm006_SafetyAttention_InterruptsWithoutConversationAuthority()
    {
        var context =
            new ConversationJudgementContext(
                Interpretation:
                    new CommanderConversationInterpretation(
                        CommanderConversationRequestKind.CasualInteraction),
                Attention:
                    AttentionTarget.Safety,
                Availability:
                    CommanderAvailability.Available);

        var engine =
            new JudgementEngine();


        ConversationJudgementResult result =
            engine.Evaluate(
                context);


        Assert.Equal(
            JudgementOutcome.Interrupt,
            result.Judgement.Outcome);

        Assert.Equal(
            BehaviourMode.Guardian,
            result.Judgement.Behaviour);

        Assert.True(
            result.Judgement.ShouldCommunicate);

        Assert.True(
            result.Judgement.RequiresImmediateAttention);

        Assert.Equal(
            ConversationAuthority.None,
            result.Authority);

        Assert.Equal(
            ConversationResponseScope.None,
            result.ResponseScope);
    }


    [Fact]
    public void UnknownConversationMeaning_FailsClosedWithoutAuthority()
    {
        var context =
            new ConversationJudgementContext(
                Interpretation:
                    CommanderConversationInterpretation.Unknown,
                Attention:
                    AttentionTarget.Conversation,
                Availability:
                    CommanderAvailability.Available);

        var engine =
            new JudgementEngine();


        ConversationJudgementResult result =
            engine.Evaluate(
                context);


        Assert.Equal(
            JudgementOutcome.Observe,
            result.Judgement.Outcome);

        Assert.Equal(
            BehaviourMode.Observer,
            result.Judgement.Behaviour);

        Assert.False(
            result.Judgement.ShouldCommunicate);

        Assert.False(
            result.Judgement.RequiresImmediateAttention);

        Assert.Equal(
            ConversationAuthority.None,
            result.Authority);

        Assert.Equal(
            ConversationResponseScope.None,
            result.ResponseScope);
    }
}