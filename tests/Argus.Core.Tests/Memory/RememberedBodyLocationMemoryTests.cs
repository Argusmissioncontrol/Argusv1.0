using Argus.Core.Memory;

namespace Argus.Core.Tests.Memory;

public sealed class RememberedBodyLocationMemoryTests
{
    private static readonly DateTimeOffset RememberedAt =
        DateTimeOffset.Parse(
            "2026-08-15T20:00:00Z");


    [Fact]
    public void TryRememberBody_NewIdentity_AddsBodyScopedMemory()
    {
        var memory =
            new RememberedLocationMemory();


        Assert.True(
            memory.TryRememberBody(
                111,
                9,
                " Selected Body ",
                RememberedAt));


        RememberedLocation location =
            Assert.Single(
                memory.Locations);

        Assert.Equal(
            111,
            location.SystemAddress);

        Assert.Equal(
            9,
            location.BodyId);

        Assert.True(
            location.IsBodyScoped);

        Assert.Equal(
            "Selected Body",
            location.Label);

        Assert.Equal(
            RememberedAt,
            location.RememberedAtUtc);
    }


    [Fact]
    public void TryRememberBody_SystemAndBodyScopes_CanCoexist()
    {
        var memory =
            new RememberedLocationMemory();


        Assert.True(
            memory.TryRememberSystem(
                111,
                "Test System",
                RememberedAt));

        Assert.True(
            memory.TryRememberBody(
                111,
                9,
                "Test System 6",
                RememberedAt.AddMinutes(1)));


        Assert.Equal(
            2,
            memory.Locations.Count);

        Assert.False(
            memory.Locations[0].IsBodyScoped);

        Assert.True(
            memory.Locations[1].IsBodyScoped);
    }


    [Fact]
    public void TryRememberBody_DuplicateStableIdentity_IsNotRewritten()
    {
        var memory =
            new RememberedLocationMemory();


        Assert.True(
            memory.TryRememberBody(
                111,
                9,
                "Original",
                RememberedAt));

        Assert.False(
            memory.TryRememberBody(
                111,
                9,
                "Later",
                RememberedAt.AddHours(1)));


        RememberedLocation location =
            Assert.Single(
                memory.Locations);

        Assert.Equal(
            "Original",
            location.Label);

        Assert.Equal(
            RememberedAt,
            location.RememberedAtUtc);
    }


    [Fact]
    public void TryRememberBody_DurableMemory_PersistsAndReloads()
    {
        string directory =
            CreateTemporaryDirectory();

        try
        {
            string path =
                Path.Combine(
                    directory,
                    "remembered-locations.json");

            var durable =
                new DurableRememberedLocationMemory(
                    new RememberedLocationMemoryFileStore(
                        path));


            Assert.True(
                durable.TryRememberBody(
                    111,
                    9,
                    "Selected Body",
                    RememberedAt));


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

            Assert.Equal(
                9,
                location.BodyId);

            Assert.Equal(
                "Selected Body",
                location.Label);

            Assert.Equal(
                RememberedAt,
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
    public void TryRememberBody_PersistenceFailure_RollsBackSemanticMemory()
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

            var durable =
                new DurableRememberedLocationMemory(
                    new RememberedLocationMemoryFileStore(
                        Path.Combine(
                            blockingFile,
                            "remembered-locations.json")));


            Assert.Throws<IOException>(
                () =>
                    durable.TryRememberBody(
                        111,
                        9,
                        "Selected Body",
                        RememberedAt));


            Assert.Empty(
                durable.Locations);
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
