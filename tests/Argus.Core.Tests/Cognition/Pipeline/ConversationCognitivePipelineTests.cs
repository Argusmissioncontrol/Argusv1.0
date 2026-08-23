using Argus.Core;
using Argus.Core.Cognition;
using Argus.Core.Cognition.Concepts;

namespace Argus.Core.Tests.Cognition.Pipeline;

/// <summary>
/// FM-006 / FM-007 / FM-008 CognitivePipeline conversation handoff.
///
/// Understanding and conversation-specific Judgement are sealed Brain
/// responsibilities.
///
/// These tests prove that CognitivePipeline carries the completed Brain-owned
/// conversation decision without fabricating Commander-facing dialogue.
///
/// Natural Expression and language models remain outside this boundary.
/// </summary>
public sealed class ConversationCognitivePipelineTests
{
    [Fact]
    public void Fm007_AvailableCasualRequest_CarriesBriefDirectConversationJudgement()
    {
        var state =
            new CommanderState();

        state.SetActivity(
            CommanderActivity.InTransit);


        CognitivePipelineResult result =
            new CognitivePipeline()
                .ProcessWithInformationKnowledgeAndMemoryResources(
                    "Tell me a joke.",
                    state,
                    new UnsoldBiologicalHoldingsKnowledge(),
                    locationMemoryResources:
                        null,
                    biologicalSweepResources:
                        null);


        Assert.Null(
            result.Communication);

        Assert.Equal(
            CommunicationExpressionEligibility.DeterministicOnly,
            result.ExpressionEligibility);


        ConversationJudgementResult conversation =
            Assert.IsType<ConversationJudgementResult>(
                result.ConversationJudgement);


        Assert.Same(
            conversation.Judgement,
            result.Judgement);

        Assert.Equal(
            JudgementOutcome.Communicate,
            conversation.Judgement.Outcome);

        Assert.Equal(
            BehaviourMode.Crewmate,
            conversation.Judgement.Behaviour);

        Assert.True(
            conversation.Judgement.ShouldCommunicate);

        Assert.False(
            conversation.Judgement.RequiresImmediateAttention);

        Assert.Equal(
            ConversationAuthority.ConversationOnly,
            conversation.Authority);

        Assert.Equal(
            ConversationResponseScope.BriefDirectResponse,
            conversation.ResponseScope);
    }


    [Fact]
    public void Fm008_AvailableGenericTaskRequest_CarriesBriefDeflectionConversationJudgement()
    {
        var state =
            new CommanderState();

        state.SetActivity(
            CommanderActivity.InTransit);


        CognitivePipelineResult result =
            new CognitivePipeline()
                .ProcessWithInformationKnowledgeAndMemoryResources(
                    "Give me a recipe for mushroom pie.",
                    state,
                    new UnsoldBiologicalHoldingsKnowledge(),
                    locationMemoryResources:
                        null,
                    biologicalSweepResources:
                        null);


        Assert.Null(
            result.Communication);

        Assert.Equal(
            CommunicationExpressionEligibility.DeterministicOnly,
            result.ExpressionEligibility);


        ConversationJudgementResult conversation =
            Assert.IsType<ConversationJudgementResult>(
                result.ConversationJudgement);


        Assert.Same(
            conversation.Judgement,
            result.Judgement);

        Assert.Equal(
            JudgementOutcome.Communicate,
            conversation.Judgement.Outcome);

        Assert.Equal(
            BehaviourMode.Crewmate,
            conversation.Judgement.Behaviour);

        Assert.True(
            conversation.Judgement.ShouldCommunicate);

        Assert.False(
            conversation.Judgement.RequiresImmediateAttention);

        Assert.Equal(
            ConversationAuthority.ConversationOnly,
            conversation.Authority);

        Assert.Equal(
            ConversationResponseScope.BriefDeflection,
            conversation.ResponseScope);
    }


    [Fact]
    public void CasualRequest_WhenCommanderIsBusy_CarriesDeferredConversationJudgement()
    {
        var state =
            new CommanderState();

        state.SetActivity(
            CommanderActivity.BiologicalSampling);


        CognitivePipelineResult result =
            new CognitivePipeline()
                .ProcessWithInformationKnowledgeAndMemoryResources(
                    "Tell me a joke.",
                    state,
                    new UnsoldBiologicalHoldingsKnowledge(),
                    locationMemoryResources:
                        null,
                    biologicalSweepResources:
                        null);


        Assert.Null(
            result.Communication);


        ConversationJudgementResult conversation =
            Assert.IsType<ConversationJudgementResult>(
                result.ConversationJudgement);


        Assert.Same(
            conversation.Judgement,
            result.Judgement);

        Assert.Equal(
            JudgementOutcome.Defer,
            conversation.Judgement.Outcome);

        Assert.Equal(
            BehaviourMode.Observer,
            conversation.Judgement.Behaviour);

        Assert.False(
            conversation.Judgement.ShouldCommunicate);

        Assert.Equal(
            ConversationAuthority.None,
            conversation.Authority);

        Assert.Equal(
            ConversationResponseScope.None,
            conversation.ResponseScope);
    }


    [Fact]
    public void Fm006_FreshInterdiction_PreemptsConversationPipeline()
    {
        var state =
            new CommanderState();

        state.SetActivity(
            CommanderActivity.InTransit);

        var status =
            new Argus.Core.Cognition.Perception.EliteStatus(
                Timestamp:
                    DateTimeOffset.Parse(
                        "2026-08-23T20:00:00Z"),
                SelectedWeapon:
                    null,
                SelectedWeaponLocalised:
                    null,
                Flags:
                    1L << 23);

        var freshness =
            new Argus.Core.Cognition.Context.EliteStatusFreshnessContext(
                HasSnapshot:
                    true,
                IsFresh:
                    true,
                Age:
                    TimeSpan.FromSeconds(2));


        CognitivePipelineResult result =
            new CognitivePipeline()
                .ProcessWithInformationKnowledgeAndMemoryResources(
                    "Tell me a joke.",
                    state,
                    new UnsoldBiologicalHoldingsKnowledge(),
                    locationMemoryResources:
                        null,
                    biologicalSweepResources:
                        null,
                    requestStatus:
                        status,
                    requestStatusFreshness:
                        freshness);


        Assert.Equal(
            "We're being interdicted.",
            result.Communication);

        Assert.Null(
            result.ConversationJudgement);

        Assert.NotNull(
            result.Judgement);

        Assert.Equal(
            JudgementOutcome.Interrupt,
            result.Judgement.Outcome);

        Assert.Equal(
            BehaviourMode.Guardian,
            result.Judgement.Behaviour);

        Assert.True(
            result.Judgement.RequiresImmediateAttention);

        Assert.Equal(
            CommunicationExpressionEligibility.DeterministicOnly,
            result.ExpressionEligibility);
    }
}