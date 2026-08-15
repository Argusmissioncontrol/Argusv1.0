using Argus.Core;
using Argus.Core.Cognition;
using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Judgement;

namespace Argus.Core.Tests.Cognition;

public sealed class CommanderObjectiveCognitivePipelineTests
{
    [Fact]
    public void NewPipeline_StartsWithUnknownContinuingObjective()
    {
        var pipeline =
            new CognitivePipeline();


        Assert.Equal(
            CommanderObjective.Unknown,
            pipeline.CurrentObjective.Objective);
    }


    [Fact]
    public void ExplicitBiologicalSearch_IsRetainedByPipeline()
    {
        var pipeline =
            new CognitivePipeline();


        CognitivePipelineResult result =
            pipeline.Process(
                "I'm hunting biologicals for a while.",
                new CommanderState());


        Assert.Equal(
            CommanderObjective.BiologicalSearch,
            pipeline.CurrentObjective.Objective);

        Assert.Null(
            result.Judgement);

        Assert.Null(
            result.Communication);
    }


    [Fact]
    public void ExplicitOpenExploration_ReplacesPreviousObjective()
    {
        var pipeline =
            new CognitivePipeline();

        pipeline.Process(
            "I'm hunting biologicals for a while.",
            new CommanderState());


        CognitivePipelineResult result =
            pipeline.Process(
                "Forget the bios. Let's just explore.",
                new CommanderState());


        Assert.Equal(
            CommanderObjective.OpenExploration,
            pipeline.CurrentObjective.Objective);

        Assert.Null(
            result.Judgement);

        Assert.Null(
            result.Communication);
    }


    [Fact]
    public void InformationRequest_DoesNotChangeContinuingObjective()
    {
        var state =
            new CommanderState();

        state.SetSampleProgress(
            new ExobiologySampleProgress(
                Completed: 2,
                Required: 3));

        var pipeline =
            new CognitivePipeline();

        pipeline.Process(
            "I'm hunting biologicals for a while.",
            state);


        CognitivePipelineResult result =
            pipeline.Process(
                "how many samples left?",
                state);


        Assert.Equal(
            CommanderObjective.BiologicalSearch,
            pipeline.CurrentObjective.Objective);

        Assert.Equal(
            "One sample remaining.",
            result.Communication);
    }


    [Fact]
    public void OperationalDelegation_DoesNotBecomeContinuingObjective()
    {
        var pipeline =
            new CognitivePipeline();

        var operationalFacts =
            new OperationalFacts(
                ProcedureAvailability:
                    ProcedureAvailability.Available,
                OperationalSafety:
                    OperationalSafety.Safe);


        CognitivePipelineResult result =
            pipeline.Process(
                "dock",
                new CommanderState(),
                operationalFacts);


        Assert.Equal(
            CommanderObjective.Unknown,
            pipeline.CurrentObjective.Objective);

        Assert.NotNull(
            result.Judgement);

        Assert.Equal(
            JudgementOutcome.Act,
            result.Judgement.Outcome);
    }
}
