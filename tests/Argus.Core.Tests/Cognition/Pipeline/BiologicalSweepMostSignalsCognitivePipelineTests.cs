using Argus.Core;
using Argus.Core.Cognition;
using Argus.Core.Cognition.Concepts;
using Argus.Core.Memory;

namespace Argus.Core.Tests.Cognition.Pipeline;

/// <summary>
/// BSR-03.
///
/// Proves the end-to-end Cognition join for one available factual answer.
///
/// Factual ranking itself is already regression-proven separately.
///
/// This test proves that the unified CognitivePipeline receives:
///
/// - understood Commander meaning;
/// - externally-owned Sweep Memory;
/// - authoritative Biological World Knowledge;
///
/// and routes them through the accepted factual resolver before Expression.
///
/// The query must not mutate durable Sweep Memory.
/// </summary>
public sealed class BiologicalSweepMostSignalsCognitivePipelineTests
{
    private static readonly DateTimeOffset StartedAt =
        DateTimeOffset.Parse(
            "2026-08-16T12:00:00Z");


    [Fact]
    public void Process_MostSignalsQuery_AnswersFromSweepMembershipAndWorldKnowledgeWithoutMutatingMemory()
    {
        string directory =
            CreateTemporaryDirectory();

        try
        {
            string memoryPath =
                Path.Combine(
                    directory,
                    "biological-sweep.json");


            var memory =
                new DurableBiologicalSweepMemory(
                    new BiologicalSweepMemoryFileStore(
                        memoryPath));


            Assert.True(
                memory.TryStart(
                    StartedAt));


            var sweepCandidate =
                new BodyBiologyKey(
                    111,
                    5);

            var notInSweep =
                new BodyBiologyKey(
                    222,
                    6);


            Assert.True(
                memory.TryAddCandidate(
                    sweepCandidate));


            string memoryHashBefore =
                Convert.ToHexString(
                    System.Security.Cryptography.SHA256.HashData(
                        File.ReadAllBytes(
                            memoryPath)));


            var biologicalSurvey =
                new BiologicalSurveyKnowledge();


            biologicalSurvey.Observe(
                new[]
                {
                    Fss(
                        sweepCandidate,
                        "Test System A 5",
                        biologicalSignalCount:
                            4),

                    Fss(
                        notInSweep,
                        "Test System B 6",
                        biologicalSignalCount:
                            9)
                });


            var pipeline =
                new CognitivePipeline();


            var sweepResources =
                new BiologicalSweepRequestResources(
                    memory,
                    StartedAt);


            CognitivePipelineResult result =
                pipeline
                    .ProcessWithInformationKnowledgeAndMemoryResources(
                        "Which one had the most biosignals?",
                        new CommanderState(),
                        new UnsoldBiologicalHoldingsKnowledge(),
                        locationMemoryResources:
                            null,
                        biologicalSweepResources:
                            sweepResources,
                        biologicalSurvey:
                            biologicalSurvey);


            Assert.Equal(
                "Test System A 5 had 4 biological signals.",
                result.Communication);

            Assert.Null(
                result.Judgement);


            BodyBiologyKey remembered =
                Assert.Single(
                    memory.CandidateBodyKeys);

            Assert.Equal(
                sweepCandidate,
                remembered);


            string memoryHashAfter =
                Convert.ToHexString(
                    System.Security.Cryptography.SHA256.HashData(
                        File.ReadAllBytes(
                            memoryPath)));


            Assert.Equal(
                memoryHashBefore,
                memoryHashAfter);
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
    public void Process_MostSignalsQuery_EqualMaximumCounts_PreservesTie()
    {
        string directory =
            CreateTemporaryDirectory();

        try
        {
            string memoryPath =
                Path.Combine(
                    directory,
                    "biological-sweep.json");


            var memory =
                new DurableBiologicalSweepMemory(
                    new BiologicalSweepMemoryFileStore(
                        memoryPath));


            Assert.True(
                memory.TryStart(
                    StartedAt));


            var first =
                new BodyBiologyKey(
                    111,
                    5);

            var second =
                new BodyBiologyKey(
                    222,
                    6);


            Assert.True(
                memory.TryAddCandidate(
                    first));

            Assert.True(
                memory.TryAddCandidate(
                    second));


            var biologicalSurvey =
                new BiologicalSurveyKnowledge();


            biologicalSurvey.Observe(
                new[]
                {
                    Fss(
                        first,
                        "First Maximum",
                        biologicalSignalCount:
                            6),

                    Fss(
                        second,
                        "Second Maximum",
                        biologicalSignalCount:
                            6)
                });


            CognitivePipelineResult result =
                new CognitivePipeline()
                    .ProcessWithInformationKnowledgeAndMemoryResources(
                        "Which one had the most biosignals?",
                        new CommanderState(),
                        new UnsoldBiologicalHoldingsKnowledge(),
                        locationMemoryResources:
                            null,
                        biologicalSweepResources:
                            new BiologicalSweepRequestResources(
                                memory,
                                StartedAt),
                        biologicalSurvey:
                            biologicalSurvey);


            Assert.Equal(
                "First Maximum and Second Maximum were tied at 6 biological signals.",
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
    public void Process_MostSignalsQuery_UnknownCandidate_ExpressesIncompleteComparison()
    {
        string directory =
            CreateTemporaryDirectory();

        try
        {
            string memoryPath =
                Path.Combine(
                    directory,
                    "biological-sweep.json");


            var memory =
                new DurableBiologicalSweepMemory(
                    new BiologicalSweepMemoryFileStore(
                        memoryPath));


            Assert.True(
                memory.TryStart(
                    StartedAt));


            var known =
                new BodyBiologyKey(
                    333,
                    7);

            var unknown =
                new BodyBiologyKey(
                    444,
                    8);


            Assert.True(
                memory.TryAddCandidate(
                    known));

            Assert.True(
                memory.TryAddCandidate(
                    unknown));


            var biologicalSurvey =
                new BiologicalSurveyKnowledge();


            biologicalSurvey.Observe(
                new[]
                {
                    Fss(
                        known,
                        "Known Five",
                        biologicalSignalCount:
                            5)
                });


            CognitivePipelineResult result =
                new CognitivePipeline()
                    .ProcessWithInformationKnowledgeAndMemoryResources(
                        "Which one had the most biosignals?",
                        new CommanderState(),
                        new UnsoldBiologicalHoldingsKnowledge(),
                        locationMemoryResources:
                            null,
                        biologicalSweepResources:
                            new BiologicalSweepRequestResources(
                                memory,
                                StartedAt),
                        biologicalSurvey:
                            biologicalSurvey);


            Assert.Equal(
                "Of the sweep candidates with known counts, Known Five had 5 biological signals, but I don't have counts for every candidate.",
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

    private static string Fss(
        BodyBiologyKey bodyKey,
        string bodyName,
        int biologicalSignalCount)
    {
        return
            $$"""
            {
                "timestamp":"2026-08-16T12:10:00Z",
                "event":"FSSBodySignals",
                "BodyName":"{{bodyName}}",
                "BodyID":{{bodyKey.BodyId}},
                "SystemAddress":{{bodyKey.SystemAddress}},
                "Signals":[
                    {
                        "Type":"$SAA_SignalType_Biological;",
                        "Count":{{biologicalSignalCount}}
                    }
                ]
            }
            """;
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