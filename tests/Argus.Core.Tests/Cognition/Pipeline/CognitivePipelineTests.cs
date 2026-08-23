using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Judgement;
using Argus.Core.Cognition.Understanding;
using Argus.Core;
using Argus.Core.Cognition.Communication;
using Argus.Core.Cognition.Information;
using Argus.Core.Cognition;


namespace Argus.Core.Tests.Cognition;

public sealed class CognitivePipelineTests
{
    [Fact]
    public void DockUtterance_WithValidOperationalReality_ActsAsCrewmate()
    {
        // Operation FIRST UNDERSTANDING:
        //
        // Proves the first complete path from Commander language
        // to a deterministic ARGUS judgement.
        //
        // The interpreter proposes meaning.
        // Operational understanding supplies authoritative reality.
        // The context builder reconciles both.
        // The Judgement Engine decides.

        var utterance =
            new CommanderUtterance("dock");

        var interpreter =
            new IntentInterpreter();

        IntentInterpretation interpretation =
            interpreter.Interpret(utterance);

        var operationalFacts =
            new OperationalFacts(
                ProcedureAvailability:
                    ProcedureAvailability.Available,

                OperationalSafety:
                    OperationalSafety.Safe);

        var contextBuilder =
            new JudgementContextBuilder();

        JudgementContext context =
            contextBuilder.Build(
                interpretation,
                operationalFacts);

        var judgementEngine =
            new JudgementEngine();

        JudgementResult result =
            judgementEngine.Evaluate(context);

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

    // Operation FIRST CONTACT:
    //
    // C-001 proves the complete typed-information path through
    // ARGUS Core:
    //
    // Commander language -> Understanding -> authoritative
    // information resolution -> Communication.
    //
    // Mission Control presentation is deliberately excluded.
    public void C001_HowManySamplesLeft_ReturnsOneSampleRemaining()
    {
        var state =
            new CommanderState();

        state.SetSampleProgress(
            new ExobiologySampleProgress(
                Completed: 2,
                Required: 3));

        var requestInterpreter =
            new CommanderRequestInterpreter();

        var informationResolver =
            new InformationResolver();

        var informationExpression =
            new InformationExpression();

        var utterance =
            new CommanderUtterance(
                "how many samples left?");

        CommanderRequestInterpretation interpretation =
            requestInterpreter.Interpret(
                utterance);

        Assert.Equal(
            CommanderRequestKind.InformationRequest,
            interpretation.Kind);

        InformationResolution resolution =
            informationResolver.Resolve(
                interpretation.InformationSubject,
                state);
        var pipeline =
            new CognitivePipeline();

        CognitivePipelineResult result =

    pipeline.Process(
        "how many samples left?",
        state);

        Assert.Equal(
            "One sample remaining.",
            result.Communication);

        Assert.Null(
            result.Judgement);
    }

    [Fact]
    public void C002_Dock_WithValidOperationalReality_ReturnsActJudgement()
    {
        var state =
            new CommanderState();

        var operationalFacts =
            new OperationalFacts(
                ProcedureAvailability:
                    ProcedureAvailability.Available,
                OperationalSafety:
                    OperationalSafety.Safe);

        var pipeline =
            new CognitivePipeline();

        CognitivePipelineResult result =
            pipeline.Process(
                "dock",
                state,
                operationalFacts);

        Assert.Null(
            result.Communication);

        Assert.NotNull(
            result.Judgement);

        Assert.Equal(
            JudgementOutcome.Act,
            result.Judgement.Outcome);

        Assert.Equal(
            BehaviourMode.Crewmate,
            result.Judgement.Behaviour);
    }

    [Fact]
    public void Process_HowManySamplesLeft_ReturnsOneSampleRemaining()
    {
        var state =
            new CommanderState();

        state.SetSampleProgress(
            new ExobiologySampleProgress(
                Completed: 2,
                Required: 3));

        var pipeline =
    new CognitivePipeline();

        CognitivePipelineResult result =
            pipeline.Process(
                "how many samples left?",
                state);

        Assert.Equal(
            "One sample remaining.",
            result.Communication);
    }
    [Fact]
    public void Process_DockWhileOnFoot_ReturnsRefuseJudgement()
    {
        var state =
            new CommanderState();

        state.SetStatus(
            CommanderStatus.OnFoot);

        var pipeline =
            new CognitivePipeline();

        CognitivePipelineResult result =
            pipeline.Process(
                "dock",
                state);



        Assert.NotNull(
            result.Judgement);

        Assert.Equal(
            JudgementOutcome.Refuse,
            result.Judgement.Outcome);

        Assert.Equal(
            BehaviourMode.Crewmate,
            result.Judgement.Behaviour);

        Assert.True(
            result.Judgement.ShouldCommunicate);
        Assert.Equal(
"I can't do that from here.",
result.Communication);
    }


    [Fact]
    public void Fm006_UnknownCasualRequestDuringFreshInterdiction_InterruptsAsGuardian()
    {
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
                    new CommanderState(),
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

        JudgementResult judgement =
            Assert.IsType<JudgementResult>(
                result.Judgement);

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

        Assert.Equal(
            CommunicationExpressionEligibility.DeterministicOnly,
            result.ExpressionEligibility);
    }


    [Fact]
    public void Fm006_FreshInactiveInterdiction_DoesNotInventSafetyAndFallsThrough()
    {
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
                    0);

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
                    new CommanderState(),
                    new UnsoldBiologicalHoldingsKnowledge(),
                    locationMemoryResources:
                        null,
                    biologicalSweepResources:
                        null,
                    requestStatus:
                        status,
                    requestStatusFreshness:
                        freshness);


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

        Assert.False(
            conversation.Judgement.RequiresImmediateAttention);

        Assert.Equal(
            ConversationAuthority.None,
            conversation.Authority);

        Assert.Equal(
            ConversationResponseScope.None,
            conversation.ResponseScope);
    }


    [Fact]
    public void Fm006_StaleActiveInterdiction_DoesNotInventCurrentSafetyAndFallsThrough()
    {
        var status =
            new Argus.Core.Cognition.Perception.EliteStatus(
                Timestamp:
                    DateTimeOffset.Parse(
                        "2026-08-23T19:59:30Z"),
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
                    false,
                Age:
                    TimeSpan.FromSeconds(30));


        CognitivePipelineResult result =
            new CognitivePipeline()
                .ProcessWithInformationKnowledgeAndMemoryResources(
                    "Tell me a joke.",
                    new CommanderState(),
                    new UnsoldBiologicalHoldingsKnowledge(),
                    locationMemoryResources:
                        null,
                    biologicalSweepResources:
                        null,
                    requestStatus:
                        status,
                    requestStatusFreshness:
                        freshness);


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

        Assert.False(
            conversation.Judgement.RequiresImmediateAttention);

        Assert.Equal(
            ConversationAuthority.None,
            conversation.Authority);

        Assert.Equal(
            ConversationResponseScope.None,
            conversation.ResponseScope);
    }
}
