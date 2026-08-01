using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Judgement;
using Argus.Core.Cognition.Understanding;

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
}