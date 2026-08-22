using System.Text.Json;
using Argus.Core;
using Argus.Core.Cognition;
using Argus.Core.Cognition.Concepts;
using Argus.Core.Memory;
using Xunit;

namespace Argus.Core.Tests.Cognition.Pipeline;

public sealed class BiologicalSweepBestHitCognitivePipelineTests
{
    private static readonly DateTimeOffset StartedAt =
        DateTimeOffset.Parse(
            "2026-08-22T03:50:00Z");


    [Fact]
    public void Process_BestHitQuery_HigherKnownSignalsIsProvisionalAndDoesNotMutateSweep()
    {
        string directory =
            CreateTemporaryDirectory();

        try
        {
            string memoryPath =
                Path.Combine(
                    directory,
                    "biological-sweep.json");


            DurableBiologicalSweepMemory memory =
                CreateMemory(
                    memoryPath);


            var leader =
                new BodyBiologyKey(
                    100,
                    1);

            var lower =
                new BodyBiologyKey(
                    200,
                    2);


            Assert.True(
                memory.TryAddCandidate(
                    leader));

            Assert.True(
                memory.TryAddCandidate(
                    lower));


            string hashBefore =
                Convert.ToHexString(
                    System.Security.Cryptography.SHA256.HashData(
                        File.ReadAllBytes(
                            memoryPath)));


            var biology =
                new BiologicalSurveyKnowledge();

            biology.Observe(
                new[]
                {
                    Fss(
                        leader,
                        "Six Signals",
                        6),

                    Fss(
                        lower,
                        "Three Signals",
                        3)
                });


            CognitivePipelineResult result =
                Pipeline(
                    memory,
                    biology,
                    new BodyEnvironmentKnowledge());


            Assert.Equal(
                "Six Signals looks like the strongest hit on the evidence I have with 6 known biological signals, but the value side of the comparison is still incomplete.",
                result.Communication);

            Assert.Null(
                result.Judgement);


            string hashAfter =
                Convert.ToHexString(
                    System.Security.Cryptography.SHA256.HashData(
                        File.ReadAllBytes(
                            memoryPath)));


            Assert.Equal(
                hashBefore,
                hashAfter);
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
    public void Process_BestHitQuery_UnknownCandidateRemainsCompetitive()
    {
        string directory =
            CreateTemporaryDirectory();

        try
        {
            DurableBiologicalSweepMemory memory =
                CreateMemory(
                    Path.Combine(
                        directory,
                        "sweep.json"));


            var known =
                new BodyBiologyKey(
                    700,
                    7);

            var unknown =
                new BodyBiologyKey(
                    800,
                    8);


            Assert.True(
                memory.TryAddCandidate(
                    known));

            Assert.True(
                memory.TryAddCandidate(
                    unknown));


            var biology =
                new BiologicalSurveyKnowledge();

            biology.Observe(
                new[]
                {
                    Fss(
                        known,
                        "Known Six",
                        6)
                });


            CognitivePipelineResult result =
                Pipeline(
                    memory,
                    biology,
                    new BodyEnvironmentKnowledge());


            Assert.Equal(
                "I can't call a unique best hit yet. The opportunity comparison is incomplete, and Known Six and body 8 in system 800 remain viable leaders.",
                result.Communication);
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
    public void Process_BestHitQuery_EqualKnownSignalsDoesNotInventWinner()
    {
        string directory =
            CreateTemporaryDirectory();

        try
        {
            DurableBiologicalSweepMemory memory =
                CreateMemory(
                    Path.Combine(
                        directory,
                        "sweep.json"));


            var first =
                new BodyBiologyKey(
                    100,
                    1);

            var second =
                new BodyBiologyKey(
                    200,
                    2);


            Assert.True(
                memory.TryAddCandidate(
                    first));

            Assert.True(
                memory.TryAddCandidate(
                    second));


            var biology =
                new BiologicalSurveyKnowledge();

            biology.Observe(
                new[]
                {
                    Fss(
                        first,
                        "First",
                        5),

                    Fss(
                        second,
                        "Second",
                        5)
                });


            CognitivePipelineResult result =
                Pipeline(
                    memory,
                    biology,
                    new BodyEnvironmentKnowledge());


            Assert.Equal(
                "I can't call a unique best hit yet. The opportunity comparison is incomplete, and First and Second remain viable leaders.",
                result.Communication);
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
    public void Process_BestHitQuery_NoRetainedCandidatesReturnsKnownEmpty()
    {
        string directory =
            CreateTemporaryDirectory();

        try
        {
            DurableBiologicalSweepMemory memory =
                CreateMemory(
                    Path.Combine(
                        directory,
                        "sweep.json"));


            CognitivePipelineResult result =
                Pipeline(
                    memory,
                    new BiologicalSurveyKnowledge(),
                    new BodyEnvironmentKnowledge());


            Assert.Equal(
                "I don't have any biological sweep candidates to compare.",
                result.Communication);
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
    public void Process_BestHitQuery_MissingSweepResourcesFailsClosed()
    {
        CognitivePipelineResult result =
            new CognitivePipeline()
                .ProcessWithInformationKnowledgeAndMemoryResources(
                    "Which one looks like the best hit?",
                    new CommanderState(),
                    new UnsoldBiologicalHoldingsKnowledge(),
                    locationMemoryResources:
                        null,
                    biologicalSweepResources:
                        null,
                    biologicalSurvey:
                        new BiologicalSurveyKnowledge(),
                    systemPositions:
                        null,
                    bodyEnvironment:
                        new BodyEnvironmentKnowledge());


        Assert.Equal(
            "I don't have enough Biological Sweep context to compare the candidates.",
            result.Communication);

        Assert.Null(
            result.Judgement);
    }


    [Fact]
    public void Process_BestHitQuery_NonRetainedKnowledgeCannotEnterComparison()
    {
        string directory =
            CreateTemporaryDirectory();

        try
        {
            DurableBiologicalSweepMemory memory =
                CreateMemory(
                    Path.Combine(
                        directory,
                        "sweep.json"));


            var retained =
                new BodyBiologyKey(
                    100,
                    1);

            var outsider =
                new BodyBiologyKey(
                    999,
                    9);


            Assert.True(
                memory.TryAddCandidate(
                    retained));


            var biology =
                new BiologicalSurveyKnowledge();

            biology.Observe(
                new[]
                {
                    Fss(
                        retained,
                        "Retained",
                        4),

                    Fss(
                        outsider,
                        "Outsider",
                        12)
                });


            CognitivePipelineResult result =
                Pipeline(
                    memory,
                    biology,
                    new BodyEnvironmentKnowledge());


            Assert.Equal(
                "Retained is the only sweep candidate I have, but its opportunity evidence is incomplete.",
                result.Communication);

            Assert.DoesNotContain(
                "Outsider",
                result.Communication,
                StringComparison.Ordinal);
        }
        finally
        {
            Directory.Delete(
                directory,
                recursive:
                    true);
        }
    }


    private static CognitivePipelineResult Pipeline(
        DurableBiologicalSweepMemory memory,
        BiologicalSurveyKnowledge biology,
        BodyEnvironmentKnowledge environment)
    {
        return new CognitivePipeline()
            .ProcessWithInformationKnowledgeAndMemoryResources(
                "Which one looks like the best hit?",
                new CommanderState(),
                new UnsoldBiologicalHoldingsKnowledge(),
                locationMemoryResources:
                    null,
                biologicalSweepResources:
                    new BiologicalSweepRequestResources(
                        memory,
                        StartedAt),
                biologicalSurvey:
                    biology,
                systemPositions:
                    null,
                bodyEnvironment:
                    environment);
    }


    private static DurableBiologicalSweepMemory CreateMemory(
        string path)
    {
        var memory =
            new DurableBiologicalSweepMemory(
                new BiologicalSweepMemoryFileStore(
                    path));


        Assert.True(
            memory.TryStart(
                StartedAt));


        return memory;
    }


    private static string Fss(
        BodyBiologyKey bodyKey,
        string bodyName,
        int signalCount)
    {
        return JsonSerializer.Serialize(
            new
            {
                timestamp =
                    "2026-08-22T03:50:10Z",

                @event =
                    "FSSBodySignals",

                BodyName =
                    bodyName,

                BodyID =
                    bodyKey.BodyId,

                SystemAddress =
                    bodyKey.SystemAddress,

                Signals =
                    new[]
                    {
                        new
                        {
                            Type =
                                "\u0024SAA_SignalType_Biological;",

                            Count =
                                signalCount
                        }
                    }
            });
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