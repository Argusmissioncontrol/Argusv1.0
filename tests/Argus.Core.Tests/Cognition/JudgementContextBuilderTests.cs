using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Judgement;

namespace Argus.Core.Tests.Cognition;

public sealed class JudgementContextBuilderTests
{
    [Fact]
    public void Build_ClearDockInterpretationAndValidReality_CreatesActionableContext()
    {
        // Operation SYNAPSE:
        //
        // Understanding suggests that the Commander intends to dock.
        //
        // The interpretation alone grants no authority.
        // Authoritative operational evidence must confirm that:
        //
        // - the target is clear;
        // - the procedure is available;
        // - current conditions are safe.

        var interpretation = new IntentInterpretation(
            CandidateIntent: CommanderIntent.Dock,
            Confidence: 0.95,
            TargetClarity: TargetClarity.Clear);

        var operationalFacts = new OperationalFacts(
            ProcedureAvailability: ProcedureAvailability.Available,
            OperationalSafety: OperationalSafety.Safe);

        var builder = new JudgementContextBuilder();

        JudgementContext context =
            builder.Build(
                interpretation,
                operationalFacts);

        Assert.Equal(
            CommanderIntent.Dock,
            context.CommanderIntent);

        Assert.Equal(
            AttentionTarget.Navigation,
            context.Attention);

        Assert.Equal(
            TargetClarity.Clear,
            context.TargetClarity);

        Assert.Equal(
            ProcedureAvailability.Available,
            context.ProcedureAvailability);

        Assert.Equal(
            OperationalSafety.Safe,
            context.OperationalSafety);
    }
}