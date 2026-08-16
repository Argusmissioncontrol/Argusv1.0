using Argus.Core.Memory;

namespace Argus.Core.Tests.Memory;

public sealed class BiologicalSweepMemoryTests
{
    private static readonly DateTimeOffset StartedAt =
        DateTimeOffset.Parse(
            "2026-08-16T02:00:00+01:00");


    [Fact]
    public void TryStart_NoActiveSweep_StartsSweepInUtc()
    {
        var memory =
            new BiologicalSweepMemory();


        Assert.True(
            memory.TryStart(
                StartedAt));


        Assert.NotNull(
            memory.ActiveSweep);

        Assert.Equal(
            StartedAt.ToUniversalTime(),
            memory.ActiveSweep!.StartedAtUtc);
    }


    [Fact]
    public void TryStart_AlreadyActive_IsIdempotentAndPreservesOriginalStart()
    {
        var memory =
            new BiologicalSweepMemory();


        Assert.True(
            memory.TryStart(
                StartedAt));

        Assert.False(
            memory.TryStart(
                StartedAt.AddHours(3)));


        Assert.NotNull(
            memory.ActiveSweep);

        Assert.Equal(
            StartedAt.ToUniversalTime(),
            memory.ActiveSweep!.StartedAtUtc);
    }


    [Fact]
    public void Load_MissingFile_HasNoActiveSweep()
    {
        string directory =
            CreateTemporaryDirectory();

        try
        {
            var store =
                new BiologicalSweepMemoryFileStore(
                    Path.Combine(
                        directory,
                        "biological-sweep.json"));


            BiologicalSweepMemory memory =
                store.Load();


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
    public void TryStart_DurableMemory_PersistsAndReloads()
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
                    StartedAt));

            Assert.True(
                File.Exists(
                    path));


            var reloaded =
                new DurableBiologicalSweepMemory(
                    new BiologicalSweepMemoryFileStore(
                        path));


            Assert.NotNull(
                reloaded.ActiveSweep);

            Assert.Equal(
                StartedAt.ToUniversalTime(),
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


    [Fact]
    public void TryStart_Duplicate_DoesNotRewriteDurableMemory()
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
                    StartedAt));


            string before =
                File.ReadAllText(
                    path);


            Assert.False(
                memory.TryStart(
                    StartedAt.AddHours(3)));


            string after =
                File.ReadAllText(
                    path);


            Assert.Equal(
                before,
                after);

            Assert.Equal(
                StartedAt.ToUniversalTime(),
                memory.ActiveSweep!.StartedAtUtc);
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
    public void TryStart_PersistenceFailure_RollsBackSemanticMemory()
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


            Assert.Throws<IOException>(
                () =>
                    memory.TryStart(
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
