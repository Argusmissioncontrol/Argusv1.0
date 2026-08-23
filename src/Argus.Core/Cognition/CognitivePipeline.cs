using Argus.Core.Cognition.Communication;
using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;
using Argus.Core.Cognition.Information;
using Argus.Core.Cognition.Understanding;
using Argus.Core.Cognition.Judgement;
using Argus.Core.Cognition.Perception;
using Argus.Core.Memory;

namespace Argus.Core.Cognition;

/// <summary>
/// Operation COGNITIVE PIPELINE:
///
/// Provides the Core-level entry point for Commander language.
///
/// This class coordinates proven cognition components.
/// It does not own authoritative Commander State, Knowledge or Memory.
/// It does not perform presentation.
/// It does not directly access Mission Control UI.
///
/// External semantic owners are supplied only when a proven routing path
/// requires them.
///
/// Additional routing paths should be introduced only when accepted scenarios
/// prove they are necessary.
/// </summary>
public sealed class CognitivePipeline
{
    private readonly CommanderRequestInterpreter _requestInterpreter =
        new();

    private readonly CommanderConversationInterpreter
        _conversationInterpreter =
            new();

    private readonly CommanderAvailabilityResolver
        _commanderAvailabilityResolver =
            new();

    private readonly ConversationCommunicationResolver
        _conversationCommunicationResolver =
            new();

    private readonly InformationResolver _informationResolver =
        new();

    private readonly InformationExpression _informationExpression =
        new();

    private readonly BiologicalSweepMostSignalsResolver
        _biologicalSweepMostSignalsResolver =
            new();

    private readonly BiologicalSweepMostSignalsExpression
        _biologicalSweepMostSignalsExpression =
            new();

    private readonly BiologicalSweepClosestCandidateResolver
        _biologicalSweepClosestCandidateResolver =
            new();

    private readonly BiologicalSweepClosestCandidateExpression
        _biologicalSweepClosestCandidateExpression =
            new();

    private readonly BiologicalSweepOpportunityJudgementCandidateResolver
        _biologicalSweepOpportunityCandidateResolver =
            new();

    private readonly BiologicalSweepOpportunityJudgementResolver
        _biologicalSweepOpportunityJudgementResolver =
            new();

    private readonly BiologicalSweepBestHitExpression
        _biologicalSweepBestHitExpression =
            new();

    private readonly LocationMemoryExpression _locationMemoryExpression =
        new();

    private readonly IntentInterpreter _intentInterpreter =
        new();

    private readonly CommanderObjectiveInterpreter _objectiveInterpreter =
        new();

    private readonly BiologicalSweepDirectiveInterpreter
        _biologicalSweepDirectiveInterpreter =
            new();

    private readonly BiologicalSweepExpression _biologicalSweepExpression =
        new();

    private readonly CommanderObjectiveContextResolver _objectiveContextResolver =
        new();

    private readonly JudgementExpression _judgementExpression =
        new();

    private readonly OperationalFactsBuilder _operationalFactsBuilder =
        new();

    private readonly JudgementContextBuilder _judgementContextBuilder =
        new();

    private readonly JudgementEngine _judgementEngine =
        new();

    private readonly InterdictionAttentionResolver
        _interdictionAttentionResolver =
            new();

    private readonly AutonomousJudgementExpression
        _autonomousJudgementExpression =
            new();

    private readonly MemoryLocationReferentResolver
        _memoryLocationReferentResolver =
            new();


    public CommanderObjectiveContext CurrentObjective =>
        _objectiveContextResolver.Current;


    public CognitivePipelineResult Process(
        string commanderText,
        CommanderState state)
    {
        return ProcessCore(
            commanderText,
            state,
            unsoldBiologicalHoldings:
                null,
            locationMemoryResources:
                null);
    }


    /// <summary>
    /// Processes Commander language with access to the authoritative
    /// persistent Knowledge required by currently accepted information
    /// requests.
    ///
    /// Knowledge remains owned outside this pipeline. Passing it here does
    /// not make cognition its authority or move expedition facts into
    /// CommanderState.
    /// </summary>
    public CognitivePipelineResult ProcessWithInformationKnowledge(
        string commanderText,
        CommanderState state,
        UnsoldBiologicalHoldingsKnowledge unsoldBiologicalHoldings)
    {
        ArgumentNullException.ThrowIfNull(
            unsoldBiologicalHoldings);


        return ProcessCore(
            commanderText,
            state,
            unsoldBiologicalHoldings,
            locationMemoryResources:
                null);
    }


    /// <summary>
    /// Compatibility entry point for the already-proven FM-047
    /// return-location Memory capability.
    ///
    /// The concrete durable Memory owner remains external.
    ///
    /// This entry point does not provide a live EliteStatus snapshot because
    /// the FM-047 current-location path does not require selected-Destination
    /// referent resolution.
    /// </summary>
    public CognitivePipelineResult
        ProcessWithInformationKnowledgeAndReturnLocationMemory(
            string commanderText,
            CommanderState state,
            UnsoldBiologicalHoldingsKnowledge unsoldBiologicalHoldings,
            DurableReturnLocationMemory returnLocationMemory,
            EliteStatusFreshnessContext statusFreshness,
            DateTimeOffset requestAtUtc)
    {
        ArgumentNullException.ThrowIfNull(
            unsoldBiologicalHoldings);

        ArgumentNullException.ThrowIfNull(
            returnLocationMemory);

        ArgumentNullException.ThrowIfNull(
            statusFreshness);


        var resources =
            new LocationMemoryRequestResources(
                ReturnLocationMemory:
                    returnLocationMemory,
                RememberedLocationMemory:
                    null,
                Status:
                    null,
                StatusFreshness:
                    statusFreshness,
                RequestAtUtc:
                    requestAtUtc);


        return ProcessCore(
            commanderText,
            state,
            unsoldBiologicalHoldings,
            resources);
    }


    /// <summary>
    /// Processes Commander language with the currently accepted location
    /// Memory capabilities and request-time live evidence.
    ///
    /// The supplied resource bundle owns nothing.
    ///
    /// Cognition interprets the Commander request, resolves the factual
    /// referent through Core Context, and routes only to the concrete Memory
    /// capability whose semantics match the request.
    ///
    /// Mission Control and callers must not pre-decide which Memory capability
    /// the Commander meant.
    /// </summary>
    public CognitivePipelineResult
        ProcessWithInformationKnowledgeAndLocationMemory(
            string commanderText,
            CommanderState state,
            UnsoldBiologicalHoldingsKnowledge unsoldBiologicalHoldings,
            LocationMemoryRequestResources locationMemoryResources)
    {
        ArgumentNullException.ThrowIfNull(
            unsoldBiologicalHoldings);

        ArgumentNullException.ThrowIfNull(
            locationMemoryResources);

        ArgumentNullException.ThrowIfNull(
            locationMemoryResources.StatusFreshness);


        return ProcessCore(
            commanderText,
            state,
            unsoldBiologicalHoldings,
            locationMemoryResources);
    }


    /// <summary>
    /// Processes Commander language while Mission Control supplies all
    /// currently available externally owned Memory capabilities.
    ///
    /// Mission Control supplies capabilities.
    ///
    /// Cognition still owns semantic request routing.
    ///
    /// A null resource means that capability is unavailable for this process.
    /// It does not mean the Commander did or did not request that capability.
    /// </summary>
    public CognitivePipelineResult
        ProcessWithInformationKnowledgeAndMemoryResources(
            string commanderText,
            CommanderState state,
            UnsoldBiologicalHoldingsKnowledge unsoldBiologicalHoldings,
            LocationMemoryRequestResources?
                locationMemoryResources,
            BiologicalSweepRequestResources?
                biologicalSweepResources,
            BiologicalSurveyKnowledge?
                biologicalSurvey = null,
            SystemPositionKnowledge?
                systemPositions = null,
            BodyEnvironmentKnowledge?
                bodyEnvironment = null,
            EliteStatus?
                requestStatus = null,
            EliteStatusFreshnessContext?
                requestStatusFreshness = null)
    {
        ArgumentNullException.ThrowIfNull(
            unsoldBiologicalHoldings);


        if (locationMemoryResources is not null)
        {
            ArgumentNullException.ThrowIfNull(
                locationMemoryResources.StatusFreshness);
        }


        return ProcessCore(
            commanderText,
            state,
            unsoldBiologicalHoldings,
            locationMemoryResources,
            biologicalSweepResources,
            biologicalSurvey,
            systemPositions,
            bodyEnvironment,
            requestStatus,
            requestStatusFreshness);
    }

    /// <summary>
    /// Processes Commander language with access to the dedicated durable
    /// Biological Sweep Memory required by BSR-01.
    ///
    /// The supplied Memory remains externally owned.
    ///
    /// The sweep directive is independent from continuing CommanderObjective.
    /// </summary>
    public CognitivePipelineResult ProcessWithBiologicalSweepMemory(
        string commanderText,
        CommanderState state,
        DurableBiologicalSweepMemory biologicalSweepMemory,
        DateTimeOffset requestAtUtc)
    {
        ArgumentNullException.ThrowIfNull(
            biologicalSweepMemory);


        var sweepResources =
            new BiologicalSweepRequestResources(
                biologicalSweepMemory,
                requestAtUtc);


        return ProcessCore(
            commanderText,
            state,
            unsoldBiologicalHoldings:
                null,
            locationMemoryResources:
                null,
            biologicalSweepResources:
                sweepResources);
    }


    private CognitivePipelineResult ProcessCore(
        string commanderText,
        CommanderState state,
        UnsoldBiologicalHoldingsKnowledge?
            unsoldBiologicalHoldings,
        LocationMemoryRequestResources?
            locationMemoryResources,
        BiologicalSweepRequestResources?
            biologicalSweepResources =
                null,
        BiologicalSurveyKnowledge?
            biologicalSurvey =
                null,
        SystemPositionKnowledge?
            systemPositions =
                null,
        BodyEnvironmentKnowledge?
            bodyEnvironment =
                null,
        EliteStatus?
            requestStatus = null,
        EliteStatusFreshnessContext?
            requestStatusFreshness = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(
            commanderText);

        ArgumentNullException.ThrowIfNull(
            state);


        var utterance =
            new CommanderUtterance(
                commanderText);

        CommanderRequestInterpretation requestInterpretation =
            _requestInterpreter.Interpret(
                utterance);


        if (requestInterpretation.Kind ==
            CommanderRequestKind.InformationRequest)
        {
            if (
                requestInterpretation.InformationSubject ==
                InformationSubject.BiologicalSweepMostSignals
            )
            {
                return ProcessBiologicalSweepMostSignalsInformation(
                    biologicalSweepResources,
                    biologicalSurvey);
            }


            if (
                requestInterpretation.InformationSubject ==
                InformationSubject.BiologicalSweepClosestCandidate
            )
            {
                return ProcessBiologicalSweepClosestCandidateInformation(
                    state,
                    biologicalSweepResources,
                    biologicalSurvey,
                    systemPositions);
            }


            if (
                requestInterpretation.InformationSubject ==
                InformationSubject.BiologicalSweepBestHit
            )
            {
                return ProcessBiologicalSweepBestHitInformation(
                    biologicalSweepResources,
                    biologicalSurvey,
                    bodyEnvironment);
            }


            InformationResolution resolution =
                _informationResolver.Resolve(
                    requestInterpretation.InformationSubject,
                    state,
                    unsoldBiologicalHoldings);

            string communication =
                _informationExpression.Express(
                    resolution);

            string approvedConversationalCommunication =
                _informationExpression.ExpressConversationalCandidate(
                    resolution);

            bool hasApprovedConversationalVariation =
                !string.Equals(
                    communication,
                    approvedConversationalCommunication,
                    StringComparison.Ordinal);

            return new CognitivePipelineResult(
                Communication: communication,
                Judgement: null)
            {
                ExpressionEligibility =
                    hasApprovedConversationalVariation
                        ? CommunicationExpressionEligibility
                            .CandidateForNaturalVariation
                        : CommunicationExpressionEligibility
                            .DeterministicOnly,

                ResolvedInformation =
                    resolution,

                ApprovedConversationalCommunication =
                    hasApprovedConversationalVariation
                        ? approvedConversationalCommunication
                        : null
            };
        }


        if (requestInterpretation.Kind ==
            CommanderRequestKind.MemoryRequest)
        {
            return ProcessMemoryRequest(
                requestInterpretation.MemoryRequest,
                state,
                locationMemoryResources);
        }


        BiologicalSweepDirective sweepDirective =
            _biologicalSweepDirectiveInterpreter.Interpret(
                utterance);

        if (
            sweepDirective ==
                BiologicalSweepDirective.Start)
        {
            return ProcessBiologicalSweepDirective(
                biologicalSweepResources);
        }


        CommanderObjective objective =
            _objectiveInterpreter.Interpret(
                utterance);

        if (objective !=
            CommanderObjective.Unknown)
        {
            _objectiveContextResolver.Establish(
                objective);

            return new CognitivePipelineResult(
                Communication: null,
                Judgement: null);
        }


        IntentInterpretation intentInterpretation =
            _intentInterpreter.Interpret(
                utterance);

        if (intentInterpretation.CandidateIntent ==
            CommanderIntent.Unknown)
        {
            // FM-006: an otherwise-unhandled Commander request
            // must not displace verified-current Safety.
            //
            // Mission Control supplies evidence only.
            // Core owns Context, Judgement and meaning.
            CognitivePipelineResult? requestTimeSafety =
                ProcessRequestTimeSafety(
                    requestStatus,
                    requestStatusFreshness);

            if (requestTimeSafety is not null)
            {
                return requestTimeSafety;
            }


            CommanderConversationInterpretation
                conversationInterpretation =
                    _conversationInterpreter.Interpret(
                        utterance);


            if (
                conversationInterpretation.Kind !=
                    CommanderConversationRequestKind.Unknown
            )
            {
                CommanderAvailability availability =
                    _commanderAvailabilityResolver.Resolve(
                        state.Activity);


                var conversationContext =
                    new ConversationJudgementContext(
                        Interpretation:
                            conversationInterpretation,
                        Attention:
                            AttentionTarget.Conversation,
                        Availability:
                            availability);


                ConversationJudgementResult conversationJudgement =
                    _judgementEngine.Evaluate(
                        conversationContext);


                ConversationCommunication? conversationCommunication =
                    _conversationCommunicationResolver.Resolve(
                        conversationInterpretation,
                        conversationJudgement);


                // The Brain now carries both:
                //
                // - Judgement-owned conversational authority / scope;
                // - Communication-owned semantic conversational act.
                //
                // Neither is Commander-facing prose.
                return new CognitivePipelineResult(
                    Communication:
                        null,
                    Judgement:
                        conversationJudgement.Judgement)
                {
                    ConversationJudgement =
                        conversationJudgement,

                    ConversationCommunication =
                        conversationCommunication
                };
            }


            return new CognitivePipelineResult(
                Communication:
                    "I don't understand that yet.",
                Judgement: null);
        }


        OperationalFacts operationalFacts =
            _operationalFactsBuilder.Build(
                intentInterpretation.CandidateIntent,
                state);

        return ProcessOperationalIntent(
            intentInterpretation,
            operationalFacts);
    }


    private CognitivePipelineResult? ProcessRequestTimeSafety(
        EliteStatus? status,
        EliteStatusFreshnessContext? statusFreshness)
    {
        if (statusFreshness is null)
        {
            return null;
        }


        AutonomousAttentionResolution? attention =
            _interdictionAttentionResolver.Resolve(
                status,
                statusFreshness);


        if (
            attention is null ||
            attention.Attention !=
                AttentionTarget.Safety
        )
        {
            return null;
        }


        // Context has already established the current concern.
        //
        // These procedure-specific values remain Unknown because
        // FM-006 is not inventing a docking or landing request.
        var judgementContext =
            new JudgementContext(
                CommanderIntent:
                    CommanderIntent.Unknown,
                Attention:
                    attention.Attention,
                TargetClarity:
                    TargetClarity.Unknown,
                ProcedureAvailability:
                    ProcedureAvailability.Unknown,
                OperationalSafety:
                    OperationalSafety.Unknown);


        JudgementResult judgement =
            _judgementEngine.Evaluate(
                judgementContext);


        // Preserve the already-established semantic reason for
        // deterministic Expression. Expression owns wording only.
        var expressionContext =
            new AutonomousJudgementContext(
                Attention:
                    attention.Attention,
                AttentionReason:
                    attention.Reason,
                Availability:
                    CommanderAvailability.Unavailable,
                Significance:
                    AutonomousAttentionSignificance.Noteworthy);


        string? communication =
            _autonomousJudgementExpression.Express(
                expressionContext,
                judgement);


        return new CognitivePipelineResult(
            Communication:
                communication,
            Judgement:
                judgement);
    }

    private CognitivePipelineResult ProcessMemoryRequest(
        CommanderMemoryRequest memoryRequest,
        CommanderState state,
        LocationMemoryRequestResources? resources)
    {
        if (memoryRequest ==
            CommanderMemoryRequest.RememberCurrentLocationForReturn)
        {
            return ProcessReturnLocationMemoryRequest(
                state,
                resources);
        }


        if (
            memoryRequest.Action ==
                CommanderMemoryAction.Remember &&
            memoryRequest.Referent ==
                CommanderMemoryReferent.CurrentSystem &&
            memoryRequest.Significance ==
                CommanderMemorySignificance.Unknown
        )
        {
            return ProcessRememberedSystemMemoryRequest(
                memoryRequest,
                state,
                resources);
        }


        if (
            memoryRequest.Action ==
                CommanderMemoryAction.Remember &&
            memoryRequest.Referent ==
                CommanderMemoryReferent.ContextualBody &&
            memoryRequest.Significance ==
                CommanderMemorySignificance.Unknown
        )
        {
            return ProcessRememberedBodyMemoryRequest(
                memoryRequest,
                state,
                resources);
        }

        if (
            memoryRequest.Action ==
                CommanderMemoryAction.Forget &&
            memoryRequest.Referent ==
                CommanderMemoryReferent.LastPinnedLocation &&
            memoryRequest.Significance ==
                CommanderMemorySignificance.Unknown
        )
        {
            return ProcessForgetLastRememberedLocationRequest(
                resources);
        }

        // The Memory request was understood but no currently accepted concrete
        // capability fulfils this semantic combination.
        //
return HandledSilence();
    }


    private static CognitivePipelineResult
        ProcessReturnLocationMemoryRequest(
            CommanderState state,
            LocationMemoryRequestResources? resources)
    {
        DurableReturnLocationMemory? returnLocationMemory =
            resources?
                .ReturnLocationMemory;


        if (
            resources is null ||
            returnLocationMemory is null ||
            !resources.StatusFreshness.IsFresh
        )
        {
            return HandledSilence();
        }


        // DurableReturnLocationMemory owns semantic / persistence coherence.
        //
        // Persistence failure is deliberately allowed to surface. Cognition
        // must not claim durable Memory when durability actually failed.
        _ =
            returnLocationMemory.TryRemember(
                state,
                resources.RequestAtUtc);


        return HandledSilence();
    }


    private CognitivePipelineResult
        ProcessRememberedSystemMemoryRequest(
            CommanderMemoryRequest memoryRequest,
            CommanderState state,
            LocationMemoryRequestResources? resources)
    {
        DurableRememberedLocationMemory? rememberedLocationMemory =
            resources?
                .RememberedLocationMemory;


        if (
            resources is null ||
            rememberedLocationMemory is null
        )
        {
            return HandledSilence();
        }


        MemoryLocationReferentContext referent =
            _memoryLocationReferentResolver.Resolve(
                memoryRequest.Referent,
                state,
                resources.Status,
                resources.StatusFreshness);


        if (
            !referent.IsResolved ||
            referent.IsBodyScoped ||
            !referent.SystemAddress.HasValue ||
            referent.Source !=
                MemoryLocationReferentSource.CurrentSystemState
        )
        {
            return HandledSilence();
        }


        // DurableRememberedLocationMemory owns semantic / persistence
        // coherence.
        //
        // Duplicate stable identity is a valid no-op.
        //
        // Persistence failure is deliberately allowed to surface.
        bool created =
            rememberedLocationMemory.TryRememberSystem(
                referent.SystemAddress.Value,
                referent.Label,
                resources.RequestAtUtc);


        return new CognitivePipelineResult(
            Communication:
                _locationMemoryExpression
                    .Express(
                        referent.SystemAddress.Value,
                        bodyId:
                            null,
                        referent.Label,
                        created),
            Judgement:
                null);
    }


    private CognitivePipelineResult
        ProcessRememberedBodyMemoryRequest(
            CommanderMemoryRequest memoryRequest,
            CommanderState state,
            LocationMemoryRequestResources? resources)
    {
        DurableRememberedLocationMemory? rememberedLocationMemory =
            resources?
                .RememberedLocationMemory;


        if (
            resources is null ||
            rememberedLocationMemory is null
        )
        {
            return HandledSilence();
        }


        MemoryLocationReferentContext referent =
            _memoryLocationReferentResolver.Resolve(
                memoryRequest.Referent,
                state,
                resources.Status,
                resources.StatusFreshness);


        if (
            !referent.IsResolved ||
            !referent.IsBodyScoped ||
            !referent.SystemAddress.HasValue ||
            !referent.BodyId.HasValue ||
            referent.Source !=
                MemoryLocationReferentSource
                    .SelectedNavigationDestination
        )
        {
            return HandledSilence();
        }


        // The selected Destination remains a selected referent.
        //
        // Remembering it does not mutate Commander State and does not claim
        // physical presence at that body.
        //
        // Duplicate stable identity is a valid no-op.
        //
        // Persistence failure is deliberately allowed to surface.
        bool created =
            rememberedLocationMemory.TryRememberBody(
                referent.SystemAddress.Value,
                referent.BodyId.Value,
                referent.Label,
                resources.RequestAtUtc);


        return new CognitivePipelineResult(
            Communication:
                _locationMemoryExpression
                    .Express(
                        referent.SystemAddress.Value,
                        referent.BodyId.Value,
                        referent.Label,
                        created),
            Judgement:
                null);
    }

    private CognitivePipelineResult
        ProcessForgetLastRememberedLocationRequest(
            LocationMemoryRequestResources? resources)
    {
        DurableRememberedLocationMemory? rememberedLocationMemory =
            resources?
                .RememberedLocationMemory;


        if (rememberedLocationMemory is null)
        {
            return HandledSilence();
        }


        // DurableRememberedLocationMemory owns semantic / persistence
        // coherence.
        //
        // Persistence failure is deliberately allowed to surface. Cognition
        // must not claim removal unless durable Memory actually changed.
        bool removed =
            rememberedLocationMemory.TryForgetLast(
                out RememberedLocation? forgotten);


        if (
            !removed ||
            forgotten is null
        )
        {
            return new CognitivePipelineResult(
                Communication:
                    _locationMemoryExpression
                        .ExpressNoPins(),
                Judgement:
                    null);
        }


        return new CognitivePipelineResult(
            Communication:
                _locationMemoryExpression
                    .ExpressForgotten(
                        forgotten.SystemAddress,
                        forgotten.BodyId,
                        forgotten.Label),
            Judgement:
                null);
    }

    private CognitivePipelineResult
        ProcessBiologicalSweepBestHitInformation(
            BiologicalSweepRequestResources?
                biologicalSweepResources,
            BiologicalSurveyKnowledge?
                biologicalSurvey,
            BodyEnvironmentKnowledge?
                bodyEnvironment)
    {
        BiologicalSweepOpportunityJudgement judgement;


        if (biologicalSweepResources is null)
        {
            judgement =
                new BiologicalSweepOpportunityJudgement(
                    IsAvailable:
                        false,

                    IsComplete:
                        false,

                    Basis:
                        BiologicalSweepOpportunityJudgementBasis.None,

                    LeadingCandidates:
                        Array.Empty<
                            BiologicalSweepOpportunityJudgementCandidate>());
        }
        else
        {
            BiologicalSurveyKnowledge survey =
                biologicalSurvey ??
                new BiologicalSurveyKnowledge();

            BodyEnvironmentKnowledge environment =
                bodyEnvironment ??
                new BodyEnvironmentKnowledge();


            IReadOnlyList<
                BiologicalSweepOpportunityJudgementCandidate> candidates =
                    _biologicalSweepOpportunityCandidateResolver.Resolve(
                        biologicalSweepResources.Memory.CandidateBodyKeys,
                        survey,
                        environment);


            judgement =
                _biologicalSweepOpportunityJudgementResolver.Resolve(
                    candidates);
        }


        return new CognitivePipelineResult(
            Communication:
                _biologicalSweepBestHitExpression.Express(
                    judgement),

            Judgement:
                null);
    }

    private CognitivePipelineResult
        ProcessBiologicalSweepClosestCandidateInformation(
            CommanderState state,
            BiologicalSweepRequestResources?
                biologicalSweepResources,
            BiologicalSurveyKnowledge?
                biologicalSurvey,
            SystemPositionKnowledge?
                systemPositions)
    {
        BiologicalSweepClosestCandidateResolution resolution;


        if (
            biologicalSweepResources is null ||
            systemPositions is null
        )
        {
            resolution =
                new BiologicalSweepClosestCandidateResolution(
                    IsAvailable:
                        false,
                    IsComplete:
                        false,
                    DistanceLy:
                        null,
                    Bodies:
                        Array.Empty<BiologicalSweepClosestCandidateBody>());
        }
        else
        {
            resolution =
                _biologicalSweepClosestCandidateResolver.Resolve(
                    currentSystemAddress:
                        state.CurrentSystemAddress,
                    candidateBodyKeys:
                        biologicalSweepResources.Memory.CandidateBodyKeys,
                    positions:
                        systemPositions);
        }


        var bodyNames =
            new Dictionary<BodyBiologyKey, string>();


        foreach (
            BiologicalSweepClosestCandidateBody body
            in resolution.Bodies)
        {
            var bodyKnowledge =
                biologicalSurvey?.Find(
                    body.BodyKey.SystemAddress,
                    body.BodyKey.BodyId);


            if (
                bodyKnowledge is not null &&
                !string.IsNullOrWhiteSpace(
                    bodyKnowledge.BodyName) &&
                bodyKnowledge.BodyName !=
                    CommanderBriefing.Unknown
            )
            {
                bodyNames[body.BodyKey] =
                    bodyKnowledge.BodyName;
            }
        }


        return new CognitivePipelineResult(
            Communication:
                _biologicalSweepClosestCandidateExpression.Express(
                    resolution,
                    bodyNames),
            Judgement:
                null);
    }


    private CognitivePipelineResult
        ProcessBiologicalSweepMostSignalsInformation(
            BiologicalSweepRequestResources?
                biologicalSweepResources,
            BiologicalSurveyKnowledge?
                biologicalSurvey)
    {
        BiologicalSweepMostSignalsResolution resolution;


        if (
            biologicalSweepResources is null ||
            biologicalSurvey is null
        )
        {
            resolution =
                new BiologicalSweepMostSignalsResolution(
                    IsAvailable: false,
                    IsComplete: false,
                    BiologicalSignalCount: null,
                    Bodies:
                        Array.Empty<BiologicalSweepMostSignalsBody>());
        }
        else
        {
            resolution =
                _biologicalSweepMostSignalsResolver.Resolve(
                    biologicalSweepResources.Memory.CandidateBodyKeys,
                    biologicalSurvey);
        }


        return new CognitivePipelineResult(
            Communication:
                _biologicalSweepMostSignalsExpression.Express(
                    resolution),
            Judgement:
                null);
    }


    private CognitivePipelineResult
        ProcessBiologicalSweepDirective(
            BiologicalSweepRequestResources? resources)
    {
        if (resources is null)
        {
            return HandledSilence();
        }


        bool started =
            resources.Memory.TryStart(
                resources.RequestAtUtc);


        return new CognitivePipelineResult(
            Communication:
                _biologicalSweepExpression
                    .ExpressStart(
                        started),
            Judgement:
                null);
    }


    private static CognitivePipelineResult HandledSilence()
    {
        return new CognitivePipelineResult(
            Communication: null,
            Judgement: null);
    }


    private CognitivePipelineResult ProcessOperationalIntent(
        IntentInterpretation intentInterpretation,
        OperationalFacts operationalFacts)
    {
        JudgementContext context =
            _judgementContextBuilder.Build(
                intentInterpretation,
                operationalFacts);

        JudgementResult judgement =
            _judgementEngine.Evaluate(
                context);

        string? communication =
            judgement.ShouldCommunicate
                ? _judgementExpression.Express(
                    judgement)
                : null;

        return new CognitivePipelineResult(
            Communication: communication,
            Judgement: judgement);
    }


    public CognitivePipelineResult Process(
        string commanderText,
        CommanderState state,
        OperationalFacts? operationalFacts)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(
            commanderText);

        ArgumentNullException.ThrowIfNull(
            state);


        var utterance =
            new CommanderUtterance(
                commanderText);

        CommanderRequestInterpretation requestInterpretation =
            _requestInterpreter.Interpret(
                utterance);


        if (requestInterpretation.Kind ==
            CommanderRequestKind.InformationRequest)
        {
            InformationResolution resolution =
                _informationResolver.Resolve(
                    requestInterpretation.InformationSubject,
                    state);

            string communication =
                _informationExpression.Express(
                    resolution);

            string approvedConversationalCommunication =
                _informationExpression.ExpressConversationalCandidate(
                    resolution);

            bool hasApprovedConversationalVariation =
                !string.Equals(
                    communication,
                    approvedConversationalCommunication,
                    StringComparison.Ordinal);

            return new CognitivePipelineResult(
                Communication: communication,
                Judgement: null)
            {
                ExpressionEligibility =
                    hasApprovedConversationalVariation
                        ? CommunicationExpressionEligibility
                            .CandidateForNaturalVariation
                        : CommunicationExpressionEligibility
                            .DeterministicOnly,

                ResolvedInformation =
                    resolution,

                ApprovedConversationalCommunication =
                    hasApprovedConversationalVariation
                        ? approvedConversationalCommunication
                        : null
            };
        }


        if (requestInterpretation.Kind ==
            CommanderRequestKind.MemoryRequest)
        {
            return ProcessMemoryRequest(
                requestInterpretation.MemoryRequest,
                state,
                resources:
                    null);
        }


        BiologicalSweepDirective sweepDirective =
            _biologicalSweepDirectiveInterpreter.Interpret(
                utterance);

        if (
            sweepDirective ==
                BiologicalSweepDirective.Start)
        {
            return ProcessBiologicalSweepDirective(
                resources:
                    null);
        }


        CommanderObjective objective =
            _objectiveInterpreter.Interpret(
                utterance);

        if (objective !=
            CommanderObjective.Unknown)
        {
            _objectiveContextResolver.Establish(
                objective);

            return new CognitivePipelineResult(
                Communication: null,
                Judgement: null);
        }


        IntentInterpretation intentInterpretation =
            _intentInterpreter.Interpret(
                utterance);

        if (intentInterpretation.CandidateIntent ==
            CommanderIntent.Unknown)
        {
            return new CognitivePipelineResult(
                Communication:
                    "I don't understand that yet.",
                Judgement: null);
        }


        if (operationalFacts is null)
        {
            return new CognitivePipelineResult(
                Communication: null,
                Judgement: null);
        }


        JudgementContext context =
            _judgementContextBuilder.Build(
                intentInterpretation,
                operationalFacts);

        JudgementResult judgement =
            _judgementEngine.Evaluate(
                context);

        return new CognitivePipelineResult(
            Communication: null,
            Judgement: judgement);
    }
}
