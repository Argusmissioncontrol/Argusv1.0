using Argus.Core.Cognition;
using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;
using Argus.Core.Memory;

namespace Argus.Core.Tests.Cognition.Pipeline;

public sealed class ReturnLocationMemoryCognitivePipelineTests
{
    private static readonly DateTimeOffset RequestAt =
        DateTimeOffset.Parse(
            "2026-08-15T17:30:00Z");


    [Fact]
    public void ExplicitReturnRequest_KnownLocation_CreatesDurableMemory()
    {
        string directory =
            CreateTemporaryDirectory();

        try
        {
            string path =
                Path.Combine(
                    directory,
                    "return-location.json");

            var memory =
                new DurableReturnLocationMemory(
                    new ReturnLocationMemoryFileStore(
                        path));

            var pipeline =
                new CognitivePipeline();


            CognitivePipelineResult result =
                pipeline
                    .ProcessWithInformationKnowledgeAndReturnLocationMemory(
                        "Remember this place. I want to come back.",
                        State(
                            systemAddress: 111,
                            bodyId: 7,
                            systemName: "Test System"),
                        new UnsoldBiologicalHoldingsKnowledge(),
                        memory,
                        FreshStatus(),
                        RequestAt);


            Assert.NotNull(
                memory.Current);

            Assert.Equal(
                111,
                memory.Current!.SystemAddress);

            Assert.Equal(
                7,
                memory.Current.BodyId);

            Assert.Equal(
                "Test System",
                memory.Current.SystemName);

            Assert.True(
                File.Exists(
                    path));


            var reloaded =
                new DurableReturnLocationMemory(
                    new ReturnLocationMemoryFileStore(
                        path));


            Assert.Equal(
                111,
                reloaded.Current!.SystemAddress);

            Assert.Equal(
                7,
                reloaded.Current.BodyId);

            Assert.False(
                reloaded.Current.IsArmed);

            Assert.False(
                reloaded.Current.IsResolved);

            Assert.Null(
                result.Communication);

            Assert.Null(
                result.Judgement);
        }
        finally
        {
            Directory.Delete(
                directory,
                recursive:
                    true);
        }
    }


    [Fact]
    public void ExplicitReturnRequest_UnknownSystem_DoesNotInventMemory()
    {
        string directory =
            CreateTemporaryDirectory();

        try
        {
            string path =
                Path.Combine(
                    directory,
                    "return-location.json");

            var memory =
                new DurableReturnLocationMemory(
                    new ReturnLocationMemoryFileStore(
                        path));

            var pipeline =
                new CognitivePipeline();


            CognitivePipelineResult result =
                pipeline
                    .ProcessWithInformationKnowledgeAndReturnLocationMemory(
                        "Remember this place. I want to come back.",
                        new CommanderState(),
                        new UnsoldBiologicalHoldingsKnowledge(),
                        memory,
                        FreshStatus(),
                        RequestAt);


            Assert.Null(
                memory.Current);

            Assert.False(
                File.Exists(
                    path));

            Assert.Null(
                result.Communication);

            Assert.Null(
                result.Judgement);
        }
        finally
        {
            Directory.Delete(
                directory,
                recursive:
                    true);
        }
    }


    [Fact]
    public void ExplicitReturnRequest_ExistingUnresolvedMemory_IsNotReplaced()
    {
        string directory =
            CreateTemporaryDirectory();

        try
        {
            string path =
                Path.Combine(
                    directory,
                    "return-location.json");

            var memory =
                new DurableReturnLocationMemory(
                    new ReturnLocationMemoryFileStore(
                        path));

            Assert.True(
                memory.TryRemember(
                    State(
                        systemAddress: 111,
                        bodyId: null,
                        systemName: "First System"),
                    RequestAt.AddMinutes(-10)));


            var pipeline =
                new CognitivePipeline();


            _ =
                pipeline
                    .ProcessWithInformationKnowledgeAndReturnLocationMemory(
                        "Remember this place. I want to come back.",
                        State(
                            systemAddress: 222,
                            bodyId: null,
                            systemName: "Second System"),
                        new UnsoldBiologicalHoldingsKnowledge(),
                        memory,
                        FreshStatus(),
                        RequestAt);


            Assert.Equal(
                111,
                memory.Current!.SystemAddress);

            Assert.Equal(
                "First System",
                memory.Current.SystemName);


            var reloaded =
                new DurableReturnLocationMemory(
                    new ReturnLocationMemoryFileStore(
                        path));


            Assert.Equal(
                111,
                reloaded.Current!.SystemAddress);

            Assert.Equal(
                "First System",
                reloaded.Current.SystemName);
        }
        finally
        {
            Directory.Delete(
                directory,
                recursive:
                    true);
        }
    }


    [Fact]
    public void RecognisedMemoryRequest_WithoutCapability_DoesNotClaimMisunderstanding()
    {
        var pipeline =
            new CognitivePipeline();


        CognitivePipelineResult result =
            pipeline.Process(
                "Remember this place. I want to come back.",
                State(
                    systemAddress: 111,
                    bodyId: null,
                    systemName: "Test System"));


        Assert.Null(
            result.Communication);

        Assert.Null(
            result.Judgement);
    }


    [Fact]
    public void ExplicitReturnRequest_DoesNotChangeContinuingObjective()
    {
        string directory =
            CreateTemporaryDirectory();

        try
        {
            var pipeline =
                new CognitivePipeline();

            pipeline.Process(
                "I'm hunting biologicals for a while.",
                new CommanderState());

            var memory =
                new DurableReturnLocationMemory(
                    new ReturnLocationMemoryFileStore(
                        Path.Combine(
                            directory,
                            "return-location.json")));


            _ =
                pipeline
                    .ProcessWithInformationKnowledgeAndReturnLocationMemory(
                        "Remember this place. I want to come back.",
                        State(
                            systemAddress: 111,
                            bodyId: null,
                            systemName: "Test System"),
                        new UnsoldBiologicalHoldingsKnowledge(),
                        memory,
                        FreshStatus(),
                        RequestAt);


            Assert.Equal(
                CommanderObjective.BiologicalSearch,
                pipeline.CurrentObjective.Objective);
        }
        finally
        {
            Directory.Delete(
                directory,
                recursive:
                    true);
        }
    }


    [Fact]
    public void ExplicitReturnRequest_PersistenceFailure_IsNotSilentlyAccepted()
    {
        string directory =
            CreateTemporaryDirectory();

        try
        {
            string blockingFile =
                Path.Combine(
                    directory,
                    "not-a-directory");

            File.WriteAllText(
                blockingFile,
                "block");

            var memory =
                new DurableReturnLocationMemory(
                    new ReturnLocationMemoryFileStore(
                        Path.Combine(
                            blockingFile,
                            "memory.json")));

            var pipeline =
                new CognitivePipeline();


            Assert.Throws<IOException>(
                () =>
                    pipeline
                        .ProcessWithInformationKnowledgeAndReturnLocationMemory(
                            "Remember this place. I want to come back.",
                            State(
                                systemAddress: 111,
                                bodyId: null,
                                systemName: "Test System"),
                            new UnsoldBiologicalHoldingsKnowledge(),
                            memory,
                            FreshStatus(),
                            RequestAt));


            Assert.Null(
                memory.Current);

            Assert.False(
                memory.HasUnresolvedOpenLoop);
        }
        finally
        {
            Directory.Delete(
                directory,
                recursive:
                    true);
        }
    }


    [Fact]
    public void ExplicitReturnRequest_StaleStatus_DoesNotCreateMemory()
    {
        string directory =
            CreateTemporaryDirectory();

        try
        {
            string path =
                Path.Combine(
                    directory,
                    "return-location.json");

            var memory =
                new DurableReturnLocationMemory(
                    new ReturnLocationMemoryFileStore(
                        path));

            var pipeline =
                new CognitivePipeline();


            CognitivePipelineResult result =
                pipeline
                    .ProcessWithInformationKnowledgeAndReturnLocationMemory(
                        "Remember this place. I want to come back.",
                        State(
                            systemAddress: 111,
                            bodyId: null,
                            systemName: "Last Known System"),
                        new UnsoldBiologicalHoldingsKnowledge(),
                        memory,
                        new EliteStatusFreshnessContext(
                            HasSnapshot:
                                true,
                            IsFresh:
                                false,
                            Age:
                                TimeSpan.FromMinutes(5)),
                        RequestAt);


            Assert.Null(
                memory.Current);

            Assert.False(
                File.Exists(
                    path));

            Assert.Null(
                result.Communication);

            Assert.Null(
                result.Judgement);
        }
        finally
        {
            Directory.Delete(
                directory,
                recursive:
                    true);
        }
    }


    [Fact]
    public void ExplicitReturnRequest_NoStatusSnapshot_DoesNotCreateMemory()
    {
        string directory =
            CreateTemporaryDirectory();

        try
        {
            string path =
                Path.Combine(
                    directory,
                    "return-location.json");

            var memory =
                new DurableReturnLocationMemory(
                    new ReturnLocationMemoryFileStore(
                        path));

            var pipeline =
                new CognitivePipeline();


            _ =
                pipeline
                    .ProcessWithInformationKnowledgeAndReturnLocationMemory(
                        "Remember this place. I want to come back.",
                        State(
                            systemAddress: 111,
                            bodyId: null,
                            systemName: "Last Known System"),
                        new UnsoldBiologicalHoldingsKnowledge(),
                        memory,
                        new EliteStatusFreshnessContext(
                            HasSnapshot:
                                false,
                            IsFresh:
                                false,
                            Age:
                                null),
                        RequestAt);


            Assert.Null(
                memory.Current);

            Assert.False(
                File.Exists(
                    path));
        }
        finally
        {
            Directory.Delete(
                directory,
                recursive:
                    true);
        }
    }


    [Theory]
    [InlineData("Remember this place.")]
    [InlineData("Remember this system.")]
    [InlineData("Remember this planet.")]
    public void RecognisedMemoryWithoutReturnSignificance_DoesNotCreateReturnLocationOpenLoop(
        string commanderText)
    {
        string directory =
            CreateTemporaryDirectory();

        try
        {
            string path =
                Path.Combine(
                    directory,
                    "return-location.json");

            var memory =
                new DurableReturnLocationMemory(
                    new ReturnLocationMemoryFileStore(
                        path));

            var pipeline =
                new CognitivePipeline();


            CognitivePipelineResult result =
                pipeline
                    .ProcessWithInformationKnowledgeAndReturnLocationMemory(
                        commanderText,
                        State(
                            systemAddress: 111,
                            bodyId: 7,
                            systemName: "Test System"),
                        new UnsoldBiologicalHoldingsKnowledge(),
                        memory,
                        FreshStatus(),
                        RequestAt);


            // Understanding now recognises these as Memory requests,
            // but none expresses the already implemented FM-047
            // ReturnLater significance.
            //
            // Broader Understanding must not silently broaden durable
            // return-location capability.
            Assert.Null(
                memory.Current);

            Assert.False(
                memory.HasUnresolvedOpenLoop);

            Assert.False(
                File.Exists(
                    path));

            Assert.Null(
                result.Communication);

            Assert.Null(
                result.Judgement);
        }
        finally
        {
            Directory.Delete(
                directory,
                recursive:
                    true);
        }
    }


    private static EliteStatusFreshnessContext FreshStatus()
    {
        return new EliteStatusFreshnessContext(
            HasSnapshot:
                true,
            IsFresh:
                true,
            Age:
                TimeSpan.FromSeconds(2));
    }

    private static CommanderState State(
        long systemAddress,
        int? bodyId,
        string systemName)
    {
        return new CommanderState
        {
            CurrentSystemAddress =
                systemAddress,

            CurrentBodyId =
                bodyId,

            CurrentSystem =
                systemName
        };
    }


    private static string CreateTemporaryDirectory()
    {
        string directory =
            Path.Combine(
                Path.GetTempPath(),
                "Argus.Tests",
                Guid.NewGuid().ToString("N"));

        Directory.CreateDirectory(
            directory);

        return directory;
    }
}
