using Argus.Core.Cognition.Communication;
using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;
using Argus.Core.Cognition.Information;
using Argus.Core.Cognition.Understanding;
using Argus.Core.Cognition.Judgement;

namespace Argus.Core.Cognition;

/// <summary>
/// Operation COGNITIVE PIPELINE:
///
/// Provides the Core-level entry point for Commander language.
///
/// This class coordinates proven cognition components.
/// It does not own authoritative Commander state or Knowledge.
/// It does not perform presentation.
/// It does not directly access Mission Control UI.
///
/// Additional routing paths should be introduced only when
/// accepted scenarios prove they are necessary.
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
            unsoldBiologicalHoldings: null);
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
            unsoldBiologicalHoldings);
    }


    private CognitivePipelineResult ProcessCore(
        string commanderText,
        CommanderState state,
        UnsoldBiologicalHoldingsKnowledge?
            unsoldBiologicalHoldings)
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
