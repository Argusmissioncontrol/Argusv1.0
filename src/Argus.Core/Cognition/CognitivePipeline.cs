using Argus.Core.Cognition.Communication;
using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;
using Argus.Core.Cognition.Information;
using Argus.Core.Cognition.Understanding;
using Argus.Core.Cognition.Judgement;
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

    private readonly InformationResolver _informationResolver =
        new();

    private readonly InformationExpression _informationExpression =
        new();

    private readonly IntentInterpreter _intentInterpreter =
        new();

    private readonly CommanderObjectiveInterpreter _objectiveInterpreter =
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


    public CommanderObjectiveContext CurrentObjective =>
        _objectiveContextResolver.Current;


    public CognitivePipelineResult Process(
        string commanderText,
        CommanderState state)
    {
        return ProcessCore(
            commanderText,
            state,
            unsoldBiologicalHoldings: null,
            returnLocationMemory: null,
            statusFreshness: null,
            requestAtUtc: null);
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
            returnLocationMemory: null,
            statusFreshness: null,
            requestAtUtc: null);
    }


    /// <summary>
    /// Processes Commander language with the currently accepted information
    /// Knowledge and bounded durable return-location Memory capability.
    ///
    /// The pipeline routes the explicit Commander request only.
    ///
    /// DurableReturnLocationMemory owns semantic / persistence coherence.
    /// CommanderState remains the authoritative source of location identity.
    /// EliteStatusFreshnessContext establishes whether live Status evidence is
    /// recent enough to treat that identity as current for this request.
    ///
    /// Supplying these inputs does not transfer their ownership into this
    /// language router.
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


        return ProcessCore(
            commanderText,
            state,
            unsoldBiologicalHoldings,
            returnLocationMemory,
            statusFreshness,
            requestAtUtc);
    }


    private CognitivePipelineResult ProcessCore(
        string commanderText,
        CommanderState state,
        UnsoldBiologicalHoldingsKnowledge?
            unsoldBiologicalHoldings,
        DurableReturnLocationMemory?
            returnLocationMemory,
        EliteStatusFreshnessContext?
            statusFreshness,
        DateTimeOffset?
            requestAtUtc)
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
                    state,
                    unsoldBiologicalHoldings);

            string communication =
                _informationExpression.Express(
                    resolution);

            return new CognitivePipelineResult(
                Communication: communication,
                Judgement: null);
        }


        if (requestInterpretation.Kind ==
            CommanderRequestKind.MemoryRequest)
        {
            return ProcessMemoryRequest(
                requestInterpretation.MemoryRequest,
                state,
                returnLocationMemory,
                statusFreshness,
                requestAtUtc);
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


        OperationalFacts operationalFacts =
            _operationalFactsBuilder.Build(
                intentInterpretation.CandidateIntent,
                state);

        return ProcessOperationalIntent(
            intentInterpretation,
            operationalFacts);
    }


    private static CognitivePipelineResult ProcessMemoryRequest(
        CommanderMemoryRequest memoryRequest,
        CommanderState state,
        DurableReturnLocationMemory? returnLocationMemory,
        EliteStatusFreshnessContext? statusFreshness,
        DateTimeOffset? requestAtUtc)
    {
        if (memoryRequest !=
            CommanderMemoryRequest.RememberCurrentLocationForReturn)
        {
            return new CognitivePipelineResult(
                Communication: null,
                Judgement: null);
        }


        // The request was understood even when this application composition
        // has not supplied the capability required to fulfil it.
        //
        // Missing capability is not language misunderstanding.
        if (
            returnLocationMemory is null ||
            statusFreshness is null ||
            !statusFreshness.IsFresh ||
            !requestAtUtc.HasValue
        )
        {
            return new CognitivePipelineResult(
                Communication: null,
                Judgement: null);
        }


        // DurableReturnLocationMemory owns semantic / persistence coherence.
        //
        // Persistence failure is deliberately allowed to surface. Cognition
        // must not claim durable Memory when durability actually failed.
        _ =
            returnLocationMemory.TryRemember(
                state,
                requestAtUtc.Value);


        // FM-047 does not yet require acknowledgement wording.
        //
        // Successful creation, Unknown authoritative location and refusal to
        // replace an existing unresolved loop remain semantic outcomes without
        // automatic communication in this bounded slice.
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

            return new CognitivePipelineResult(
                Communication: communication,
                Judgement: null);
        }


        if (requestInterpretation.Kind ==
            CommanderRequestKind.MemoryRequest)
        {
            return ProcessMemoryRequest(
                requestInterpretation.MemoryRequest,
                state,
                returnLocationMemory: null,
                statusFreshness: null,
                requestAtUtc: null);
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
