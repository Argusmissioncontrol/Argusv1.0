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
