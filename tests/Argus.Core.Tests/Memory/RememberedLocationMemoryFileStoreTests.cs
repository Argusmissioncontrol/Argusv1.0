using Argus.Core.Memory;

namespace Argus.Core.Tests.Memory;

public sealed class RememberedLocationMemoryFileStoreTests
{
    [Fact]
    public void Load_MissingFile_ReturnsEmptyMemory()
    {
        string directory =
            CreateTemporaryDirectory();

        try
        {
            var store =
                new RememberedLocationMemoryFileStore(
                    Path.Combine(
                        directory,
                        "remembered-locations.json"));


            RememberedLocationMemory memory =
                store.Load();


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
    public void SaveAndLoad_MultipleSystems_PreservesCollection()
    {
        string directory =
            CreateTemporaryDirectory();

        try
        {
            string path =
                Path.Combine(
                    directory,
                    "remembered-locations.json");

            var store =
                new RememberedLocationMemoryFileStore(
                    path);

            var memory =
                new RememberedLocationMemory();

            DateTimeOffset firstAt =
                DateTimeOffset.Parse(
                    "2026-08-15T18:00:00Z");

            DateTimeOffset secondAt =
                firstAt.AddMinutes(5);


            Assert.True(
                memory.TryRememberSystem(
                    111,
                    "First System",
                    firstAt));

            Assert.True(
                memory.TryRememberSystem(
                    222,
                    "Second System",
                    secondAt));


            store.Save(
                memory);


            RememberedLocationMemory restored =
                store.Load();


            Assert.Equal(
                2,
                restored.Locations.Count);

            Assert.Equal(
                111,
                restored.Locations[0].SystemAddress);

            Assert.Equal(
                "First System",
                restored.Locations[0].Label);

            Assert.Equal(
                firstAt,
                restored.Locations[0].RememberedAtUtc);

            Assert.Equal(
                222,
                restored.Locations[1].SystemAddress);

            Assert.Equal(
                "Second System",
                restored.Locations[1].Label);

            Assert.Equal(
                secondAt,
                restored.Locations[1].RememberedAtUtc);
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
    public void Load_MalformedJson_ThrowsInvalidDataException()
    {
        string directory =
            CreateTemporaryDirectory();

        try
        {
            string path =
                Path.Combine(
                    directory,
                    "remembered-locations.json");

            File.WriteAllText(
                path,
                "{");

            var store =
                new RememberedLocationMemoryFileStore(
                    path);


            Assert.Throws<InvalidDataException>(
                () =>
                    store.Load());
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
    public void Load_DuplicateStableIdentity_ThrowsInvalidDataException()
    {
        string directory =
            CreateTemporaryDirectory();

        try
        {
            string path =
                Path.Combine(
                    directory,
                    "remembered-locations.json");

            File.WriteAllText(
                path,
                """
                [
                  {
                    "SystemAddress": 111,
                    "BodyId": null,
                    "Label": "First",
                    "RememberedAtUtc": "2026-08-15T18:00:00+00:00"
                  },
                  {
                    "SystemAddress": 111,
                    "BodyId": null,
                    "Label": "Duplicate",
                    "RememberedAtUtc": "2026-08-15T19:00:00+00:00"
                  }
                ]
                """);

            var store =
                new RememberedLocationMemoryFileStore(
                    path);


            Assert.Throws<InvalidDataException>(
                () =>
                    store.Load());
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
    public void Load_BodyScopedRecord_PreservesStableIdentity()
    {
        string directory =
            CreateTemporaryDirectory();

        try
        {
            string path =
                Path.Combine(
                    directory,
                    "remembered-locations.json");

            File.WriteAllText(
                path,
                """
                [
                  {
                    "SystemAddress": 111,
                    "BodyId": 9,
                    "Label": "Selected Body",
                    "RememberedAtUtc": "2026-08-15T18:00:00+00:00"
                  }
                ]
                """);

            var store =
                new RememberedLocationMemoryFileStore(
                    path);


            RememberedLocationMemory restored =
                store.Load();


            RememberedLocation location =
                Assert.Single(
                    restored.Locations);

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
