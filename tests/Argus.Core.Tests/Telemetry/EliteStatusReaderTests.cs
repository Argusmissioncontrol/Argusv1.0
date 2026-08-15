using Argus.Core.Cognition.Perception;
using Argus.Core.Journal;
using Argus.Core.Telemetry;

namespace Argus.Core.Tests;

public class EliteStatusReaderTests
{
    [Fact]
    public void ReadCurrent_StatusFileExists_ReturnsParsedStatus()
    {
        string directory =
            Path.Combine(
                Path.GetTempPath(),
                Guid.NewGuid().ToString());

        Directory.CreateDirectory(
            directory);

        try
        {
            string statusPath =
                Path.Combine(
                    directory,
                    "Status.json");

            File.WriteAllText(
                statusPath,
                """
                {
                    "timestamp":"2026-08-02T18:36:30Z",
                    "event":"Status",
                    "SelectedWeapon":"$humanoid_sampletool_name;",
                    "SelectedWeapon_Localised":"Genetic Sampler"
                }
                """);

            var locator =
                new JournalLocator(
                    directory);

            var parser =
                new EliteStatusParser();

            var reader =
                new EliteStatusReader(
                    locator,
                    parser);

            EliteStatus? status =
                reader.ReadCurrent();

            Assert.NotNull(
                status);

            Assert.Equal(
                "$humanoid_sampletool_name;",
                status.SelectedWeapon);

            Assert.Equal(
                "Genetic Sampler",
                status.SelectedWeaponLocalised);
        }
        finally
        {
            Directory.Delete(
                directory,
                recursive: true);
        }
    }

    [Fact]
    public void ReadCurrent_StatusFileMissing_ReturnsNull()
    {
        string directory =
            Path.Combine(
                Path.GetTempPath(),
                Guid.NewGuid().ToString());

        Directory.CreateDirectory(
            directory);

        try
        {
            var locator =
                new JournalLocator(
                    directory);

            var parser =
                new EliteStatusParser();

            var reader =
                new EliteStatusReader(
                    locator,
                    parser);

            EliteStatus? status =
                reader.ReadCurrent();

            Assert.Null(
                status);
        }
        finally
        {
            Directory.Delete(
                directory,
                recursive: true);
        }
    }

    [Fact]
    public void ReadCurrent_StatusFileLocked_ReturnsNullWithoutThrowing()
    {
        string directory =
            Path.Combine(
                Path.GetTempPath(),
                Guid.NewGuid().ToString());

        Directory.CreateDirectory(
            directory);

        try
        {
            string statusPath =
                Path.Combine(
                    directory,
                    "Status.json");

            File.WriteAllText(
                statusPath,
                """
                {
                    "timestamp":"2026-08-04T14:00:00Z",
                    "event":"Status",
                    "Flags":524288
                }
                """);

            var locator =
                new JournalLocator(
                    directory);

            var parser =
                new EliteStatusParser();

            var reader =
                new EliteStatusReader(
                    locator,
                    parser);

            using var lockedFile =
                new FileStream(
                    statusPath,
                    FileMode.Open,
                    FileAccess.ReadWrite,
                    FileShare.None);

            EliteStatus? status =
                reader.ReadCurrent();

            Assert.Null(
                status);
        }
        finally
        {
            Directory.Delete(
                directory,
                recursive: true);
        }
    }

    [Fact]
    public void ReadCurrent_IncompleteStatusJson_ReturnsNullWithoutThrowing()
    {
        string directory =
            Path.Combine(
                Path.GetTempPath(),
                Guid.NewGuid().ToString());

        Directory.CreateDirectory(
            directory);

        try
        {
            string statusPath =
                Path.Combine(
                    directory,
                    "Status.json");

            File.WriteAllText(
                statusPath,
                """
                {
                    "timestamp":"2026-08-04T14:00:00Z",
                """);

            var locator =
                new JournalLocator(
                    directory);

            var parser =
                new EliteStatusParser();

            var reader =
                new EliteStatusReader(
                    locator,
                    parser);

            EliteStatus? status =
                reader.ReadCurrent();

            Assert.Null(
                status);
        }
        finally
        {
            Directory.Delete(
                directory,
                recursive: true);
        }
    }
}