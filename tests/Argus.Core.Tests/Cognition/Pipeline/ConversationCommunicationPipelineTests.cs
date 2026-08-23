using Argus.Core;
using Argus.Core.Cognition;
using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;

namespace Argus.Core.Tests.Cognition.Pipeline;

/// <summary>
/// FM-006 / FM-007 / FM-008 structured conversational Communication handoff.
///
/// The semantic Communication resolver is already sealed.
///
/// These tests prove whether CognitivePipeline carries that established
/// semantic act.
///
/// No Commander-facing prose or language model is involved.
/// </summary>
public sealed class ConversationCommunicationPipelineTests
{
    [Fact]
    public void Fm007_AvailableCasualRequest_CarriesBriefJokeCommunication()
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


        ConversationCommunication communication =
            Assert.IsType<ConversationCommunication>(
                result.ConversationCommunication);


        Assert.Equal(
            ConversationCommunicationKind.BriefJoke,
            communication.Kind);
    }


    [Fact]
    public void Fm008_AvailableGenericTask_CarriesGenericTaskDeflectionCommunication()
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


        ConversationCommunication communication =
            Assert.IsType<ConversationCommunication>(
                result.ConversationCommunication);


        Assert.Equal(
            ConversationCommunicationKind.GenericTaskDeflection,
            communication.Kind);
    }


    [Fact]
    public void BusyCommander_CarriesNoConversationCommunication()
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

        Assert.Null(
            result.ConversationCommunication);
    }


    [Fact]
    public void Fm006_FreshInterdiction_CarriesNoConversationCommunication()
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
            new EliteStatusFreshnessContext(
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
            result.ConversationCommunication);
    }
}