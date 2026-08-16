using Argus.Core;
using Argus.Core.Cognition;
using Argus.Core.Memory;

namespace Argus.Core.Tests.Cognition;

public sealed class BiologicalSweepCandidateCaptureTests
{
    private static readonly DateTimeOffset SweepStartedAt =
        DateTimeOffset.Parse(
            "2026-08-10T12:05:00Z");


    [Fact]
    public void Capture_WithoutActiveSweep_DoesNotRetainCandidate()
    {
        string directory =
            CreateTemporaryDirectory();

        try
        {
            string path =
                Path.Combine(
                    directory,
                    "biological-sweep.json");

            var memory =
                new DurableBiologicalSweepMemory(
                    new BiologicalSweepMemoryFileStore(
                        path));

            var knowledge =
                new BiologicalSurveyKnowledge();

            knowledge.Observe(
                new[]
                {
                    """
                    {
                        "timestamp":"2026-08-10T12:10:00Z",
                        "event":"FSSBodySignals",
                        "BodyName":"Post Sweep Body",
                        "BodyID":15,
                        "SystemAddress":1458376676066,
                        "Signals":[
                            {
                                "Type":"$SAA_SignalType_Biological;",
                                "Count":4
                            }
                        ]
                    }
                    """
                });


            IReadOnlyList<BodyBiologyKey> captured =
                new BiologicalSweepCandidateCapture()
                    .Capture(
                        memory,
                        knowledge);


            Assert.Empty(
                captured);

            Assert.Empty(
                memory.CandidateBodyKeys);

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


    [Fact]
    public void Capture_RecoveredJournalKnowledge_PersistsOnlyPostSweepBodies()
    {
        string directory =
            CreateTemporaryDirectory();

        try
        {
            string path =
                Path.Combine(
                    directory,
                    "biological-sweep.json");

            var memory =
                new DurableBiologicalSweepMemory(
                    new BiologicalSweepMemoryFileStore(
                        path));

            Assert.True(
                memory.TryStart(
                    SweepStartedAt));


            var briefingService =
                new CommanderBriefingService();

            briefingService.RecoverBiologicalSurvey(
                new[]
                {
                    """
                    {
                        "timestamp":"2026-08-10T12:00:00Z",
                        "event":"FSSBodySignals",
                        "BodyName":"Pre Sweep Body",
                        "BodyID":14,
                        "SystemAddress":1458376676066,
                        "Signals":[
                            {
                                "Type":"$SAA_SignalType_Biological;",
                                "Count":2
                            }
                        ]
                    }
                    """,
                    """
                    {
                        "timestamp":"2026-08-10T12:10:00Z",
                        "event":"FSSBodySignals",
                        "BodyName":"Post Sweep Body",
                        "BodyID":15,
                        "SystemAddress":1458376676066,
                        "Signals":[
                            {
                                "Type":"$SAA_SignalType_Biological;",
                                "Count":4
                            }
                        ]
                    }
                    """
                });


            IReadOnlyList<BodyBiologyKey> captured =
                new BiologicalSweepCandidateCapture()
                    .Capture(
                        memory,
                        briefingService.BiologicalSurvey);


            BodyBiologyKey expected =
                new(
                    1458376676066,
                    15);


            BodyBiologyKey capturedBody =
                Assert.Single(
                    captured);

            Assert.Equal(
                expected,
                capturedBody);


            BodyBiologyKey rememberedBody =
                Assert.Single(
                    memory.CandidateBodyKeys);

            Assert.Equal(
                expected,
                rememberedBody);


            var reloaded =
                new DurableBiologicalSweepMemory(
                    new BiologicalSweepMemoryFileStore(
                        path));


            BodyBiologyKey durableBody =
                Assert.Single(
                    reloaded.CandidateBodyKeys);

            Assert.Equal(
                expected,
                durableBody);

            Assert.Equal(
                SweepStartedAt.ToUniversalTime(),
                reloaded.ActiveSweep!.StartedAtUtc);
        }
        finally
        {
            Directory.Delete(
                directory,
                recursive:
                    true);
        }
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