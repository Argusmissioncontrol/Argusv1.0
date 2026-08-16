using Argus.Core.Memory;

namespace Argus.Core.Tests.Memory;

public sealed class DurableRememberedLocationMemoryTests
{
    [Fact]
    public void TryRememberSystem_PersistsAndReloads()
    {
        string directory =
            CreateTemporaryDirectory();

        try
        {
            string path =
                Path.Combine(
                    directory,
                    "remembered-locations.json");

            var memory =
                new DurableRememberedLocationMemory(
                    new RememberedLocationMemoryFileStore(
                        path));

            DateTimeOffset rememberedAt =
                DateTimeOffset.Parse(
                    "2026-08-15T18:00:00Z");


            Assert.True(
                memory.TryRememberSystem(
                    111,
                    "Test System",
                    rememberedAt));

            Assert.True(
                File.Exists(
                    path));


            var reloaded =
                new DurableRememberedLocationMemory(
                    new RememberedLocationMemoryFileStore(
                        path));


            RememberedLocation location =
                Assert.Single(
                    reloaded.Locations);

            Assert.Equal(
                111,
                location.SystemAddress);

            Assert.Null(
                location.BodyId);

            Assert.Equal(
                "Test System",
                location.Label);

            Assert.Equal(
                rememberedAt,
                location.RememberedAtUtc);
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
    public void TryRememberSystem_Duplicate_DoesNotRewriteDurableMemory()
    {
        string directory =
            CreateTemporaryDirectory();

        try
        {
            string path =
                Path.Combine(
                    directory,
                    "remembered-locations.json");

            var memory =
                new DurableRememberedLocationMemory(
                    new RememberedLocationMemoryFileStore(
                        path));

            DateTimeOffset firstAt =
                DateTimeOffset.Parse(
                    "2026-08-15T18:00:00Z");


            Assert.True(
                memory.TryRememberSystem(
                    111,
                    "Original",
                    firstAt));

            string before =
                File.ReadAllText(
                    path);


            Assert.False(
                memory.TryRememberSystem(
                    111,
                    "Later",
                    firstAt.AddHours(1)));


            string after =
                File.ReadAllText(
                    path);


            Assert.Equal(
                before,
                after);

            RememberedLocation location =
                Assert.Single(
                    memory.Locations);

            Assert.Equal(
                "Original",
                location.Label);

            Assert.Equal(
                firstAt,
                location.RememberedAtUtc);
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
    public void TryRememberSystem_PersistenceFailure_RollsBackSemanticMemory()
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
                new DurableRememberedLocationMemory(
                    new RememberedLocationMemoryFileStore(
                        Path.Combine(
                            blockingFile,
                            "remembered-locations.json")));


            Assert.Throws<IOException>(
                () =>
                    memory.TryRememberSystem(
                        111,
                        "Test System",
                        DateTimeOffset.Parse(
                            "2026-08-15T18:00:00Z")));


            Assert.Empty(
                memory.Locations);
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
    public void TryForgetLast_PersistsRemainingCollection_ThenDeletesEmptyFile()
    {
        string directory =
            CreateTemporaryDirectory();

        try
        {
            string path =
                Path.Combine(
                    directory,
                    "remembered-locations.json");

            var memory =
                new DurableRememberedLocationMemory(
                    new RememberedLocationMemoryFileStore(
                        path));

            DateTimeOffset firstAt =
                DateTimeOffset.Parse(
                    "2026-08-15T18:00:00Z");


            Assert.True(
                memory.TryRememberSystem(
                    111,
                    "First System",
                    firstAt));

            Assert.True(
                memory.TryRememberBody(
                    111,
                    9,
                    "Newest Body",
                    firstAt.AddMinutes(1)));


            Assert.True(
                memory.TryForgetLast(
                    out RememberedLocation? firstForgotten));

            Assert.NotNull(
                firstForgotten);

            Assert.Equal(
                9,
                firstForgotten!.BodyId);

            Assert.True(
                File.Exists(
                    path));


            var reloaded =
                new DurableRememberedLocationMemory(
                    new RememberedLocationMemoryFileStore(
                        path));

            RememberedLocation remaining =
                Assert.Single(
                    reloaded.Locations);

            Assert.Equal(
                111,
                remaining.SystemAddress);

            Assert.Null(
                remaining.BodyId);


            Assert.True(
                memory.TryForgetLast(
                    out RememberedLocation? secondForgotten));

            Assert.NotNull(
                secondForgotten);

            Assert.Null(
                secondForgotten!.BodyId);

            Assert.Empty(
                memory.Locations);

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
    public void TryForgetLast_PersistenceFailure_RollsBackSemanticMemory()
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
                    "remembered-locations.json");

            var memory =
                new DurableRememberedLocationMemory(
                    new RememberedLocationMemoryFileStore(
                        path));

            DateTimeOffset rememberedAt =
                DateTimeOffset.Parse(
                    "2026-08-15T18:00:00Z");


            Assert.True(
                memory.TryRememberSystem(
                    111,
                    "First System",
                    rememberedAt));

            Assert.True(
                memory.TryRememberBody(
                    111,
                    9,
                    "Newest Body",
                    rememberedAt.AddMinutes(1)));


            File.Delete(
                path);

            Directory.Delete(
                storageDirectory);

            File.WriteAllText(
                storageDirectory,
                "block");


            Assert.Throws<IOException>(
                () =>
                    memory.TryForgetLast(
                        out _));


            Assert.Equal(
                2,
                memory.Locations.Count);

            Assert.Equal(
                111,
                memory.Locations[0].SystemAddress);

            Assert.Null(
                memory.Locations[0].BodyId);

            Assert.Equal(
                9,
                memory.Locations[1].BodyId);

            Assert.Equal(
                "Newest Body",
                memory.Locations[1].Label);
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
