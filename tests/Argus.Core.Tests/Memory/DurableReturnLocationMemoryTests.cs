using Argus.Core.Memory;

namespace Argus.Core.Tests.Memory;

public sealed class DurableReturnLocationMemoryTests
{
    private static readonly DateTimeOffset CreatedAt =
        DateTimeOffset.Parse(
            "2026-08-15T17:00:00Z");


    [Fact]
    public void TryRemember_Success_PersistsAndReloadsSameOpenLoop()
    {
        string directory =
            CreateTemporaryDirectory();

        try
        {
            string path =
                Path.Combine(
                    directory,
                    "memory.json");

            var store =
                new ReturnLocationMemoryFileStore(
                    path);

            var durable =
                new DurableReturnLocationMemory(
                    store);


            bool remembered =
                durable.TryRemember(
                    State(
                        systemAddress: 111,
                        bodyId: 7,
                        systemName: "Test System"),
                    CreatedAt);


            Assert.True(
                remembered);

            Assert.True(
                File.Exists(
                    path));

            Assert.Equal(
                111,
                durable.Current!.SystemAddress);

            Assert.Equal(
                7,
                durable.Current.BodyId);


            var reloaded =
                new DurableReturnLocationMemory(
                    new ReturnLocationMemoryFileStore(
                        path));


            Assert.NotNull(
                reloaded.Current);

            Assert.Equal(
                111,
                reloaded.Current!.SystemAddress);

            Assert.Equal(
                7,
                reloaded.Current.BodyId);

            Assert.Equal(
                "Test System",
                reloaded.Current.SystemName);

            Assert.Equal(
                CreatedAt,
                reloaded.Current.CreatedAtUtc);

            Assert.False(
                reloaded.Current.IsArmed);

            Assert.False(
                reloaded.Current.IsResolved);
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
    public void Observe_DepartureAndReturn_PersistAcrossReload()
    {
        string directory =
            CreateTemporaryDirectory();

        try
        {
            string path =
                Path.Combine(
                    directory,
                    "memory.json");

            var durable =
                new DurableReturnLocationMemory(
                    new ReturnLocationMemoryFileStore(
                        path));

            Assert.True(
                durable.TryRemember(
                    State(
                        systemAddress: 111,
                        bodyId: null,
                        systemName: "Remembered System"),
                    CreatedAt));


            ReturnLocationMemoryTransition departed =
                durable.Observe(
                    State(
                        systemAddress: 222,
                        bodyId: null,
                        systemName: "Away System"),
                    CreatedAt.AddMinutes(5));


            Assert.Equal(
                ReturnLocationMemoryTransition.ArmedForReturn,
                departed);


            var afterDeparture =
                new DurableReturnLocationMemory(
                    new ReturnLocationMemoryFileStore(
                        path));


            Assert.True(
                afterDeparture.Current!.IsArmed);

            Assert.False(
                afterDeparture.Current.IsResolved);


            ReturnLocationMemoryTransition returned =
                durable.Observe(
                    State(
                        systemAddress: 111,
                        bodyId: null,
                        systemName: "Remembered System"),
                    CreatedAt.AddMinutes(10));


            Assert.Equal(
                ReturnLocationMemoryTransition.Resolved,
                returned);


            var afterReturn =
                new DurableReturnLocationMemory(
                    new ReturnLocationMemoryFileStore(
                        path));


            Assert.True(
                afterReturn.Current!.IsArmed);

            Assert.True(
                afterReturn.Current.IsResolved);

            Assert.Equal(
                CreatedAt.AddMinutes(5),
                afterReturn.Current.ArmedAtUtc);

            Assert.Equal(
                CreatedAt.AddMinutes(10),
                afterReturn.Current.ResolvedAtUtc);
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
    public void TryRemember_PersistenceFailure_RollsBackInMemoryCreation()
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

            string impossiblePath =
                Path.Combine(
                    blockingFile,
                    "memory.json");

            var durable =
                new DurableReturnLocationMemory(
                    new ReturnLocationMemoryFileStore(
                        impossiblePath));


            Assert.Throws<IOException>(
                () =>
                    durable.TryRemember(
                        State(
                            systemAddress: 111,
                            bodyId: null,
                            systemName: "Test System"),
                        CreatedAt));


            Assert.Null(
                durable.Current);

            Assert.False(
                durable.HasUnresolvedOpenLoop);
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
    public void Observe_PersistenceFailure_RollsBackLifecycleTransition()
    {
        string directory =
            CreateTemporaryDirectory();

        try
        {
            string storageDirectory =
                Path.Combine(
                    directory,
                    "storage");

            string path =
                Path.Combine(
                    storageDirectory,
                    "memory.json");

            var durable =
                new DurableReturnLocationMemory(
                    new ReturnLocationMemoryFileStore(
                        path));

            Assert.True(
                durable.TryRemember(
                    State(
                        systemAddress: 111,
                        bodyId: null,
                        systemName: "Remembered System"),
                    CreatedAt));

            Assert.False(
                durable.Current!.IsArmed);


            File.Delete(
                path);

            Directory.Delete(
                storageDirectory);

            File.WriteAllText(
                storageDirectory,
                "block");


            Assert.Throws<IOException>(
                () =>
                    durable.Observe(
                        State(
                            systemAddress: 222,
                            bodyId: null,
                            systemName: "Away System"),
                        CreatedAt.AddMinutes(5)));


            Assert.NotNull(
                durable.Current);

            Assert.False(
                durable.Current!.IsArmed);

            Assert.False(
                durable.Current.IsResolved);

            Assert.Equal(
                111,
                durable.Current.SystemAddress);
        }
        finally
        {
            Directory.Delete(
                directory,
                recursive:
                    true);
        }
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
