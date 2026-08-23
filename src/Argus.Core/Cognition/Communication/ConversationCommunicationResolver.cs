using Argus.Core.Cognition.Concepts;

namespace Argus.Core.Cognition.Communication;

/// <summary>
/// Operation COMMUNICATION:
///
/// Resolves an already-understood and already-judged conversational request
/// into the semantic Communication ARGUS intends the Commander to receive.
///
/// Understanding owns request meaning.
///
/// Judgement owns authority and response scope.
///
/// This resolver owns neither.
///
/// It translates only accepted combinations into an established conversational
/// semantic result.
///
/// It does not generate dialogue or invoke a language model.
/// </summary>
public sealed class ConversationCommunicationResolver
{
    public ConversationCommunication? Resolve(
        CommanderConversationInterpretation interpretation,
        ConversationJudgementResult judgement)
    {
        ArgumentNullException.ThrowIfNull(
            interpretation);

        ArgumentNullException.ThrowIfNull(
            judgement);


        // Conversation Communication exists only after Judgement explicitly
        // authorises ordinary conversational participation.
        //
        // Authority alone is insufficient if the behavioural Judgement says
        // ARGUS should not communicate.
        if (
            judgement.Authority !=
                ConversationAuthority.ConversationOnly ||
            judgement.Judgement.Outcome !=
                JudgementOutcome.Communicate ||
            !judgement.Judgement.ShouldCommunicate
        )
        {
            return null;
        }


        // FM-007.
        //
        // ARGUS owns the semantic act:
        //
        // give the Commander one brief joke.
        //
        // The creative joke itself may later be produced by Expression
        // inside this bounded non-factual act.
        if (
            interpretation.Kind ==
                CommanderConversationRequestKind.CasualInteraction &&
            judgement.ResponseScope ==
                ConversationResponseScope.BriefDirectResponse
        )
        {
            return new ConversationCommunication(
                ConversationCommunicationKind.BriefJoke);
        }


        // FM-008.
        //
        // ARGUS owns the semantic act:
        //
        // briefly deflect the generic-assistant task.
        //
        // This does not authorise completion of any portion of that task.
        if (
            interpretation.Kind ==
                CommanderConversationRequestKind.GenericTaskRequest &&
            judgement.ResponseScope ==
                ConversationResponseScope.BriefDeflection
        )
        {
            return new ConversationCommunication(
                ConversationCommunicationKind.GenericTaskDeflection);
        }


        // Any unproven or internally inconsistent combination fails closed.
        return null;
    }
}