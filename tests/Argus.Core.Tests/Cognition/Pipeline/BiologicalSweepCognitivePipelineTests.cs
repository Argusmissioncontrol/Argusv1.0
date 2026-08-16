using Argus.Core;
using Argus.Core.Cognition;
using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;
using Argus.Core.Cognition.Perception;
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


    [Fact]
    public void UnifiedResources_SweepDirectiveRoutesOnlyToSweepMemory()
    {
        string directory =
            CreateTemporaryDirectory();

        try
        {
            var sweepMemory =
                new DurableBiologicalSweepMemory(
                    new BiologicalSweepMemoryFileStore(
                        Path.Combine(
                            directory,
                            "biological-sweep.json")));

            var rememberedMemory =
                new DurableRememberedLocationMemory(
                    new RememberedLocationMemoryFileStore(
                        Path.Combine(
                            directory,
                            "remembered-locations.json")));

            var pipeline =
                new CognitivePipeline();

            var locationResources =
                new LocationMemoryRequestResources(
                    ReturnLocationMemory:
                        null,
                    RememberedLocationMemory:
                        rememberedMemory,
                    Status:
                        null,
                    StatusFreshness:
                        new EliteStatusFreshnessContext(
                            HasSnapshot:
                                false,
                            IsFresh:
                                false,
                            Age:
                                null),
                    RequestAtUtc:
                        StartedAt);

            var sweepResources =
                new BiologicalSweepRequestResources(
                    sweepMemory,
                    StartedAt);


            CognitivePipelineResult result =
                pipeline
                    .ProcessWithInformationKnowledgeAndMemoryResources(
                        "Keep track of bios while we're out here.",
                        new CommanderState(),
                        new UnsoldBiologicalHoldingsKnowledge(),
                        locationResources,
                        sweepResources);


            Assert.NotNull(
                sweepMemory.ActiveSweep);

            Assert.Empty(
                rememberedMemory.Locations);

            Assert.Equal(
                "Got it. I'll keep track of biological finds.",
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
    public void UnifiedResources_LocationRequestStillRoutesOnlyToLocationMemory()
    {
        string directory =
            CreateTemporaryDirectory();

        try
        {
            var sweepMemory =
                new DurableBiologicalSweepMemory(
                    new BiologicalSweepMemoryFileStore(
                        Path.Combine(
                            directory,
                            "biological-sweep.json")));

            var rememberedMemory =
                new DurableRememberedLocationMemory(
                    new RememberedLocationMemoryFileStore(
                        Path.Combine(
                            directory,
                            "remembered-locations.json")));

            var pipeline =
                new CognitivePipeline();

            var state =
                new CommanderState
                {
                    CurrentSystemAddress =
                        111,

                    CurrentSystem =
                        "Test System"
                };

            var status =
                new EliteStatus(
                    Timestamp:
                        StartedAt.AddSeconds(-2),
                    SelectedWeapon:
                        null,
                    SelectedWeaponLocalised:
                        null,
                    Destination:
                        null);

            var locationResources =
                new LocationMemoryRequestResources(
                    ReturnLocationMemory:
                        null,
                    RememberedLocationMemory:
                        rememberedMemory,
                    Status:
                        status,
                    StatusFreshness:
                        new EliteStatusFreshnessContext(
                            HasSnapshot:
                                true,
                            IsFresh:
                                true,
                            Age:
                                TimeSpan.FromSeconds(2)),
                    RequestAtUtc:
                        StartedAt);

            var sweepResources =
                new BiologicalSweepRequestResources(
                    sweepMemory,
                    StartedAt);


            CognitivePipelineResult result =
                pipeline
                    .ProcessWithInformationKnowledgeAndMemoryResources(
                        "Remember this system.",
                        state,
                        new UnsoldBiologicalHoldingsKnowledge(),
                        locationResources,
                        sweepResources);


            RememberedLocation location =
                Assert.Single(
                    rememberedMemory.Locations);

            Assert.Equal(
                111,
                location.SystemAddress);

            Assert.Null(
                sweepMemory.ActiveSweep);

            Assert.Equal(
                "Got it. I've pinned Test System.",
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
