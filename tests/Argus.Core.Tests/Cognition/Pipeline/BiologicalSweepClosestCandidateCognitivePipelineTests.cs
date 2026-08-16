using Argus.Core;
using Argus.Core.Cognition;
using Argus.Core.Cognition.Concepts;
using Argus.Core.Memory;

namespace Argus.Core.Tests.Cognition.Pipeline;

/// <summary>
/// BSR-04 Cognition contract.
///
/// These tests assume the pure spatial comparison has already been proven
/// separately.
///
/// They prove the final Cognition join between:
///
/// - understood Commander meaning;
/// - CommanderState current-system identity;
/// - durable Biological Sweep membership;
/// - authoritative SystemPositionKnowledge;
/// - authoritative BiologicalSurveyKnowledge body naming;
/// - downstream Expression.
///
/// The query is factual and read-only.
///
/// It must not create Judgement or navigation authority.
/// </summary>
public sealed class BiologicalSweepClosestCandidateCognitivePipelineTests
{
    private static readonly DateTimeOffset StartedAt =
        DateTimeOffset.Parse(
            "2026-08-16T12:00:00Z");


    [Fact]
    public void Process_ClosestBioQuery_AnswersNamedNearestCandidateWithoutMutatingSweepMemory()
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


            var nearest =
                new BodyBiologyKey(
                    SystemAddress:
                        200,
                    BodyId:
                        5);

            var farther =
                new BodyBiologyKey(
                    SystemAddress:
                        300,
                    BodyId:
                        6);


            Assert.True(
                memory.TryAddCandidate(
                    nearest));

            Assert.True(
                memory.TryAddCandidate(
                    farther));


            string hashBefore =
                Convert.ToHexString(
                    System.Security.Cryptography.SHA256.HashData(
                        File.ReadAllBytes(
                            memoryPath)));


            var state =
                new CommanderState();

            state.SetCurrentSystemAddress(
                100);


            var positions =
                new SystemPositionKnowledge();

            positions.Observe(
                new[]
                {
                    Position(
                        100,
                        "Current",
                        0,
                        0,
                        0),

                    Position(
                        200,
                        "Near System",
                        3,
                        4,
                        0),

                    Position(
                        300,
                        "Far System",
                        30,
                        40,
                        0)
                });


            var biologicalSurvey =
                new BiologicalSurveyKnowledge();

            biologicalSurvey.Observe(
                new[]
                {
                    Fss(
                        nearest,
                        "Near System A 1"),

                    Fss(
                        farther,
                        "Far System B 2")
                });


            CognitivePipelineResult result =
                new CognitivePipeline()
                    .ProcessWithInformationKnowledgeAndMemoryResources(
                        "Which bio is closest to us?",
                        state,
                        new UnsoldBiologicalHoldingsKnowledge(),
                        locationMemoryResources:
                            null,
                        biologicalSweepResources:
                            new BiologicalSweepRequestResources(
                                memory,
                                StartedAt),
                        biologicalSurvey:
                            biologicalSurvey,
                        systemPositions:
                            positions);


            Assert.Equal(
                "Near System A 1 is closest by system distance at 5 ly.",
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
    public void Process_ClosestBioQuery_SameCurrentSystem_DoesNotPretendZeroLyIsBodyDistance()
    {
        string directory =
            CreateTemporaryDirectory();

        try
        {
            var memory =
                CreateSweepMemory(
                    directory,
                    out _);


            var candidate =
                new BodyBiologyKey(
                    SystemAddress:
                        673373496833,
                    BodyId:
                        5);

            Assert.True(
                memory.TryAddCandidate(
                    candidate));


            var state =
                new CommanderState();

            state.SetCurrentSystemAddress(
                candidate.SystemAddress);


            var positions =
                new SystemPositionKnowledge();

            positions.Observe(
                new[]
                {
                    Position(
                        candidate.SystemAddress,
                        "Praea Euq UC-J b0",
                        177.28125,
                        935.375,
                        220.28125)
                });


            var biologicalSurvey =
                new BiologicalSurveyKnowledge();

            biologicalSurvey.Observe(
                new[]
                {
                    Fss(
                        candidate,
                        "Praea Euq UC-J b0 A 1")
                });


            CognitivePipelineResult result =
                new CognitivePipeline()
                    .ProcessWithInformationKnowledgeAndMemoryResources(
                        "Which bio is closest to us?",
                        state,
                        new UnsoldBiologicalHoldingsKnowledge(),
                        locationMemoryResources:
                            null,
                        biologicalSweepResources:
                            new BiologicalSweepRequestResources(
                                memory,
                                StartedAt),
                        biologicalSurvey:
                            biologicalSurvey,
                        systemPositions:
                            positions);


            Assert.Equal(
                "Praea Euq UC-J b0 A 1 is in our current system, so it's closest by system distance.",
                result.Communication);

            Assert.Null(
                result.Judgement);

            Assert.DoesNotContain(
                "0 metres",
                result.Communication,
                StringComparison.OrdinalIgnoreCase);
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
    public void Process_ClosestBioQuery_TiedBodiesInCurrentSystem_PreservesTie()
    {
        string directory =
            CreateTemporaryDirectory();

        try
        {
            var memory =
                CreateSweepMemory(
                    directory,
                    out _);


            var first =
                new BodyBiologyKey(
                    42,
                    7);

            var second =
                new BodyBiologyKey(
                    42,
                    8);


            Assert.True(
                memory.TryAddCandidate(
                    first));

            Assert.True(
                memory.TryAddCandidate(
                    second));


            var state =
                new CommanderState();

            state.SetCurrentSystemAddress(
                42);


            var positions =
                new SystemPositionKnowledge();

            positions.Observe(
                new[]
                {
                    Position(
                        42,
                        "Current",
                        10,
                        20,
                        30)
                });


            var biologicalSurvey =
                new BiologicalSurveyKnowledge();

            biologicalSurvey.Observe(
                new[]
                {
                    Fss(
                        first,
                        "Current A 1"),

                    Fss(
                        second,
                        "Current A 2")
                });


            CognitivePipelineResult result =
                new CognitivePipeline()
                    .ProcessWithInformationKnowledgeAndMemoryResources(
                        "Which bio is closest to us?",
                        state,
                        new UnsoldBiologicalHoldingsKnowledge(),
                        locationMemoryResources:
                            null,
                        biologicalSweepResources:
                            new BiologicalSweepRequestResources(
                                memory,
                                StartedAt),
                        biologicalSurvey:
                            biologicalSurvey,
                        systemPositions:
                            positions);


            Assert.Equal(
                "Current A 1 and Current A 2 are in our current system, so they're tied as closest by system distance.",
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
    public void Process_ClosestBioQuery_UnknownCandidatePosition_QualifiesKnownResult()
    {
        string directory =
            CreateTemporaryDirectory();

        try
        {
            var memory =
                CreateSweepMemory(
                    directory,
                    out _);


            var known =
                new BodyBiologyKey(
                    200,
                    5);

            var unknown =
                new BodyBiologyKey(
                    999,
                    6);


            Assert.True(
                memory.TryAddCandidate(
                    known));

            Assert.True(
                memory.TryAddCandidate(
                    unknown));


            var state =
                new CommanderState();

            state.SetCurrentSystemAddress(
                100);


            var positions =
                new SystemPositionKnowledge();

            positions.Observe(
                new[]
                {
                    Position(
                        100,
                        "Current",
                        0,
                        0,
                        0),

                    Position(
                        200,
                        "Known",
                        8,
                        0,
                        0)
                });


            var biologicalSurvey =
                new BiologicalSurveyKnowledge();

            biologicalSurvey.Observe(
                new[]
                {
                    Fss(
                        known,
                        "Known Candidate"),

                    Fss(
                        unknown,
                        "Unknown Candidate")
                });


            CognitivePipelineResult result =
                new CognitivePipeline()
                    .ProcessWithInformationKnowledgeAndMemoryResources(
                        "Which bio is closest to us?",
                        state,
                        new UnsoldBiologicalHoldingsKnowledge(),
                        locationMemoryResources:
                            null,
                        biologicalSweepResources:
                            new BiologicalSweepRequestResources(
                                memory,
                                StartedAt),
                        biologicalSurvey:
                            biologicalSurvey,
                        systemPositions:
                            positions);


            Assert.Equal(
                "Of the sweep candidates with known system positions, Known Candidate is closest by system distance at 8 ly, but I don't have positions for every candidate.",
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


    private static DurableBiologicalSweepMemory CreateSweepMemory(
        string directory,
        out string memoryPath)
    {
        memoryPath =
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


        return memory;
    }


    private static string Position(
        long systemAddress,
        string systemName,
        double x,
        double y,
        double z)
    {
        return
            $$"""
            {
                "timestamp":"2026-08-16T12:10:00Z",
                "event":"Location",
                "StarSystem":"{{systemName}}",
                "SystemAddress":{{systemAddress}},
                "StarPos":[{{x}},{{y}},{{z}}]
            }
            """;
    }


    private static string Fss(
        BodyBiologyKey bodyKey,
        string bodyName)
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
                        "Count":1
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