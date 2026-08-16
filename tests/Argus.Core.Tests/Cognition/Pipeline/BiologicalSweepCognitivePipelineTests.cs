using Argus.Core;
using Argus.Core.Cognition;
using Argus.Core.Cognition.Concepts;
using Argus.Core.Memory;

namespace Argus.Core.Tests.Cognition;

public sealed class BiologicalSweepCognitivePipelineTests
{
    private static readonly DateTimeOffset StartedAt =
        DateTimeOffset.Parse(
            "2026-08-16T03:30:00+01:00");


    [Fact]
    public void ExplicitDirective_StartsDurableSweepAndAcknowledges()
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

            var pipeline =
                new CognitivePipeline();


            CognitivePipelineResult result =
                pipeline.ProcessWithBiologicalSweepMemory(
                    "Keep track of bios while we're out here.",
                    new CommanderState(),
                    memory,
                    StartedAt);


            Assert.NotNull(
                memory.ActiveSweep);

            Assert.Equal(
                StartedAt.ToUniversalTime(),
                memory.ActiveSweep!.StartedAtUtc);

            Assert.Equal(
                "Got it. I'll keep track of biological finds.",
                result.Communication);

            Assert.Null(
                result.Judgement);

            Assert.True(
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
    public void DuplicateDirective_DoesNotResetSweep()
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

            var pipeline =
                new CognitivePipeline();


            pipeline.ProcessWithBiologicalSweepMemory(
                "Keep track of bios while we're out here.",
                new CommanderState(),
                memory,
                StartedAt);

            CognitivePipelineResult second =
                pipeline.ProcessWithBiologicalSweepMemory(
                    "Keep track of bios while we're out here.",
                    new CommanderState(),
                    memory,
                    StartedAt.AddHours(2));


            Assert.NotNull(
                memory.ActiveSweep);

            Assert.Equal(
                StartedAt.ToUniversalTime(),
                memory.ActiveSweep!.StartedAtUtc);

            Assert.Equal(
                "I'm already keeping track of biological finds.",
                second.Communication);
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
    public void StartingSweep_DoesNotChangeContinuingCommanderObjective()
    {
        string directory =
            CreateTemporaryDirectory();

        try
        {
            var memory =
                new DurableBiologicalSweepMemory(
                    new BiologicalSweepMemoryFileStore(
                        Path.Combine(
                            directory,
                            "biological-sweep.json")));

            var pipeline =
                new CognitivePipeline();

            pipeline.Process(
                "Let's just see what we find.",
                new CommanderState());


            Assert.Equal(
                CommanderObjective.OpenExploration,
                pipeline.CurrentObjective.Objective);


            _ =
                pipeline.ProcessWithBiologicalSweepMemory(
                    "Keep track of bios while we're out here.",
                    new CommanderState(),
                    memory,
                    StartedAt);


            Assert.Equal(
                CommanderObjective.OpenExploration,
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
    public void PersistenceFailure_DoesNotClaimSweepStarted()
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
                new DurableBiologicalSweepMemory(
                    new BiologicalSweepMemoryFileStore(
                        Path.Combine(
                            blockingFile,
                            "biological-sweep.json")));

            var pipeline =
                new CognitivePipeline();


            Assert.Throws<IOException>(
                () =>
                    pipeline.ProcessWithBiologicalSweepMemory(
                        "Keep track of bios while we're out here.",
                        new CommanderState(),
                        memory,
                        StartedAt));


            Assert.Null(
                memory.ActiveSweep);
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
