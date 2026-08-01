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

        string response =
            informationExpression.Express(
                resolution);

        Assert.Equal(
            "One sample remaining.",
            response);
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

        string response =
            pipeline.Process(
                "how many samples left?",
                state);

        Assert.Equal(
            "One sample remaining.",
            response);
    }
}
