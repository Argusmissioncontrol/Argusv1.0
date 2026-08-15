using Argus.Core.Memory;

namespace Argus.Core.Tests.Memory;

public sealed class ReturnLocationMemoryFileStoreTests
{
    private static readonly DateTimeOffset CreatedAt =
        DateTimeOffset.Parse(
            "2026-08-15T12:00:00Z");


    [Fact]
    public void Load_MissingFile_ReturnsEmptyMemory()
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


            ReturnLocationMemory loaded =
                store.Load();


            Assert.Null(
                loaded.Current);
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
    public void SaveThenLoad_UnresolvedMemory_SurvivesRestart()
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

            var original =
                new ReturnLocationMemory();

            Assert.True(
                original.TryRemember(
                    State(
                        systemAddress: 111,
                        bodyId: 7),
                    CreatedAt));


            store.Save(
                original);


            ReturnLocationMemory loaded =
                store.Load();


            Assert.NotNull(
                loaded.Current);

            Assert.Equal(
                111,
                loaded.Current!.SystemAddress);

            Assert.Equal(
                7,
                loaded.Current.BodyId);

            Assert.Equal(
                "Persistent Test System",
                loaded.Current.SystemName);

            Assert.False(
                loaded.Current.IsArmed);

            Assert.False(
                loaded.Current.IsResolved);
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
    public void SaveThenLoad_ArmedAndResolvedLifecycle_IsPreserved()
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

            var original =
                new ReturnLocationMemory();

            Assert.True(
                original.TryRemember(
                    State(
                        systemAddress: 111,
                        bodyId: null),
                    CreatedAt));

            Assert.Equal(
                ReturnLocationMemoryTransition.ArmedForReturn,
                original.Observe(
                    State(
                        systemAddress: 222,
                        bodyId: null),
                    CreatedAt.AddMinutes(5)));

            Assert.Equal(
                ReturnLocationMemoryTransition.Resolved,
                original.Observe(
                    State(
                        systemAddress: 111,
                        bodyId: null),
                    CreatedAt.AddMinutes(10)));


            store.Save(
                original);


            ReturnLocationMemory loaded =
                store.Load();


            Assert.True(
                loaded.Current!.IsArmed);

            Assert.True(
                loaded.Current.IsResolved);

            Assert.Equal(
                CreatedAt.AddMinutes(5),
                loaded.Current.ArmedAtUtc);

            Assert.Equal(
                CreatedAt.AddMinutes(10),
                loaded.Current.ResolvedAtUtc);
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
    public void Load_ImpossibleLifecycle_DoesNotAcceptCorruptSemanticMemory()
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


            ReturnLocationOpenLoop[] impossible =
            [
                new(
                    SystemAddress: 111,
                    BodyId: null,
                    SystemName: "Test System",
                    CreatedAtUtc: CreatedAt,
                    ArmedAtUtc: CreatedAt.AddMinutes(-1),
                    ResolvedAtUtc: null),

                new(
                    SystemAddress: 111,
                    BodyId: null,
                    SystemName: "Test System",
                    CreatedAtUtc: CreatedAt,
                    ArmedAtUtc: CreatedAt,
                    ResolvedAtUtc: null),

                new(
                    SystemAddress: 111,
                    BodyId: null,
                    SystemName: "Test System",
                    CreatedAtUtc: CreatedAt,
                    ArmedAtUtc: null,
                    ResolvedAtUtc: CreatedAt.AddMinutes(10)),

                new(
                    SystemAddress: 111,
                    BodyId: null,
                    SystemName: "Test System",
                    CreatedAtUtc: CreatedAt,
                    ArmedAtUtc: CreatedAt.AddMinutes(10),
                    ResolvedAtUtc: CreatedAt.AddMinutes(5)),

                new(
                    SystemAddress: 111,
                    BodyId: null,
                    SystemName: "Test System",
                    CreatedAtUtc: CreatedAt,
                    ArmedAtUtc: CreatedAt.AddMinutes(10),
                    ResolvedAtUtc: CreatedAt.AddMinutes(10))
            ];


            foreach (
                ReturnLocationOpenLoop stored
                in impossible)
            {
                string json =
                    System.Text.Json.JsonSerializer.Serialize(
                        stored);

                File.WriteAllText(
                    path,
                    json);


                Assert.Throws<InvalidDataException>(
                    store.Load);
            }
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
    public void Load_MissingRequiredConstructorField_DoesNotInventMemory()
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

            var valid =
                new ReturnLocationOpenLoop(
                    SystemAddress: 111,
                    BodyId: null,
                    SystemName: "Test System",
                    CreatedAtUtc: CreatedAt,
                    ArmedAtUtc: null,
                    ResolvedAtUtc: null);

            string validJson =
                System.Text.Json.JsonSerializer.Serialize(
                    valid);

            string[] requiredProperties =
            [
                "SystemAddress",
                "CreatedAtUtc"
            ];


            foreach (
                string requiredProperty
                in requiredProperties)
            {
                System.Text.Json.Nodes.JsonObject json =
                    System.Text.Json.Nodes.JsonNode
                        .Parse(validJson)!
                        .AsObject();

                Assert.True(
                    json.Remove(
                        requiredProperty));

                File.WriteAllText(
                    path,
                    json.ToJsonString());


                Assert.Throws<InvalidDataException>(
                    store.Load);
            }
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
    public void Load_InvalidJson_DoesNotSilentlyInventEmptyMemory()
    {
        string directory =
            CreateTemporaryDirectory();

        try
        {
            string path =
                Path.Combine(
                    directory,
                    "memory.json");

            File.WriteAllText(
                path,
                "{ this is not valid json");


            var store =
                new ReturnLocationMemoryFileStore(
                    path);


            Assert.Throws<InvalidDataException>(
                store.Load);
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


    private static CommanderState State(
        long systemAddress,
        int? bodyId)
    {
        return new CommanderState
        {
            CurrentSystemAddress =
                systemAddress,
            CurrentBodyId =
                bodyId,
            CurrentSystem =
                "Persistent Test System"
        };
    }
}
