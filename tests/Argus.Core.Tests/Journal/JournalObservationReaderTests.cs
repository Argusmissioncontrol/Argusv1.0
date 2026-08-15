using Argus.Core.Journal;
using Xunit;

namespace Argus.Core.Tests;

public class JournalObservationReaderTests
{
    [Fact]
    public void ReadNewLines_FirstObservation_ReturnsNothing()
    {
        string directory =
            CreateTemporaryJournalDirectory();

        try
        {
            string journalPath =
                Path.Combine(
                    directory,
                    "Journal.01.log");

            File.WriteAllLines(
                journalPath,
                new[]
                {
                    """{"event":"LoadGame"}""",
                    """{"event":"Location"}"""
                });

            var locator =
                new JournalLocator(directory);

            var reader =
                new JournalObservationReader(locator);

            var lines =
                reader.ReadNewLines();

            Assert.Empty(lines);
        }
        finally
        {
            Directory.Delete(
                directory,
                recursive: true);
        }
    }

    [Fact]
    public void ReadNewLines_AppendedLines_AreReturnedExactlyOnce()
    {
        string directory =
            CreateTemporaryJournalDirectory();

        try
        {
            string journalPath =
                Path.Combine(
                    directory,
                    "Journal.01.log");

            File.WriteAllText(
                journalPath,
                """{"event":"LoadGame"}""" + Environment.NewLine);

            var locator =
                new JournalLocator(directory);

            var reader =
                new JournalObservationReader(locator);

            Assert.Empty(
                reader.ReadNewLines());

            File.AppendAllText(
                journalPath,
                """{"event":"Embark"}""" + Environment.NewLine);

            var firstRead =
                reader.ReadNewLines();

            var secondRead =
                reader.ReadNewLines();

            Assert.Single(firstRead);

            Assert.Equal(
                """{"event":"Embark"}""",
                firstRead[0]);

            Assert.Empty(secondRead);
        }
        finally
        {
            Directory.Delete(
                directory,
                recursive: true);
        }
    }

    private static string CreateTemporaryJournalDirectory()
    {
        string directory =
            Path.Combine(
                Path.GetTempPath(),
                "Argus.Tests",
                Guid.NewGuid().ToString());

        Directory.CreateDirectory(directory);

        return directory;
    }
    [Fact]
    public void ReadNewLines_NewJournal_ReturnsLinesFromBeginning()
    {
        string directory =
            CreateTemporaryJournalDirectory();

        try
        {
            string firstJournal =
                Path.Combine(
                    directory,
                    "Journal.01.log");

            File.WriteAllText(
                firstJournal,
                """{"event":"LoadGame"}""" + Environment.NewLine);

            var locator =
                new JournalLocator(directory);

            var reader =
                new JournalObservationReader(locator);

            Assert.Empty(
                reader.ReadNewLines());

            string secondJournal =
                Path.Combine(
                    directory,
                    "Journal.02.log");

            File.WriteAllText(
                secondJournal,
                """{"event":"Location"}""" + Environment.NewLine);

            File.SetLastWriteTimeUtc(
                secondJournal,
                DateTime.UtcNow.AddSeconds(1));

            var lines =
                reader.ReadNewLines();

            Assert.Single(lines);

            Assert.Equal(
                """{"event":"Location"}""",
                lines[0]);

            Assert.Empty(
                reader.ReadNewLines());
        }
        finally
        {
            Directory.Delete(
                directory,
                recursive: true);
        }
    }

}