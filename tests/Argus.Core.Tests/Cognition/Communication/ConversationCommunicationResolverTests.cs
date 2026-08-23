using Argus.Core.Cognition.Communication;
using Argus.Core.Cognition.Concepts;

namespace Argus.Core.Tests.Cognition.Communication;

/// <summary>
/// FM-007 / FM-008 semantic conversation Communication.
///
/// Understanding has already established the request meaning.
///
/// Judgement has already established authority and response scope.
///
/// These tests prove the semantic result ARGUS intends before Expression.
///
/// No Commander-facing prose or language model is involved.
/// </summary>
public sealed class ConversationCommunicationResolverTests
{
    [Fact]
    public void Fm007_AuthorisedBriefDirectResponse_ResolvesBriefJokeMeaning()
    {
        var interpretation =
            new CommanderConversationInterpretation(
                CommanderConversationRequestKind.CasualInteraction);

        var judgement =
            Authorised(
                ConversationResponseScope.BriefDirectResponse);

        var resolver =
            new ConversationCommunicationResolver();


        ConversationCommunication communication =
            Assert.IsType<ConversationCommunication>(
                resolver.Resolve(
                    interpretation,
                    judgement));


        Assert.Equal(
            ConversationCommunicationKind.BriefJoke,
            communication.Kind);
    }


    [Fact]
    public void Fm008_AuthorisedBriefDeflection_ResolvesGenericTaskDeflectionMeaning()
    {
        var interpretation =
            new CommanderConversationInterpretation(
                CommanderConversationRequestKind.GenericTaskRequest);

        var judgement =
            Authorised(
                ConversationResponseScope.BriefDeflection);

        var resolver =
            new ConversationCommunicationResolver();


        ConversationCommunication communication =
            Assert.IsType<ConversationCommunication>(
                resolver.Resolve(
                    interpretation,
                    judgement));


        Assert.Equal(
            ConversationCommunicationKind.GenericTaskDeflection,
            communication.Kind);
    }


    [Fact]
    public void NoConversationAuthority_ResolvesNoCommunication()
    {
        var interpretation =
            new CommanderConversationInterpretation(
                CommanderConversationRequestKind.CasualInteraction);

        var judgement =
            new ConversationJudgementResult(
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

        var resolver =
            new ConversationCommunicationResolver();


        ConversationCommunication? communication =
            resolver.Resolve(
                interpretation,
                judgement);


        Assert.Null(
            communication);
    }


    [Fact]
    public void MismatchedMeaningAndScope_FailsClosed()
    {
        var interpretation =
            new CommanderConversationInterpretation(
                CommanderConversationRequestKind.CasualInteraction);

        var judgement =
            Authorised(
                ConversationResponseScope.BriefDeflection);

        var resolver =
            new ConversationCommunicationResolver();


        ConversationCommunication? communication =
            resolver.Resolve(
                interpretation,
                judgement);


        Assert.Null(
            communication);
    }


    private static ConversationJudgementResult Authorised(
        ConversationResponseScope scope)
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
                scope);
    }
}