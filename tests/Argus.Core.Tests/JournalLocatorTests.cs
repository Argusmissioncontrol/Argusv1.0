using Argus.Core.Journal;

namespace Argus.Core.Tests;

public sealed class JournalLocatorTests
{
    [Fact]
    public void FindJournalsNewestFirst_ReturnsJournalsOrderedByLastWriteTime()
    {
        string directory =
            Path.Combine(
                Path.GetTempPath(),
                Guid.NewGuid().ToString());

        Directory.CreateDirectory(
            directory);

        try
        {
            string olderJournal =
                Path.Combine(
                    directory,
                    "Journal.older.log");

            string newerJournal =
                Path.Combine(
                    directory,
                    "Journal.newer.log");

            File.WriteAllText(
                olderJournal,
                "{}");

            File.WriteAllText(
                newerJournal,
                "{}");

            File.SetLastWriteTimeUtc(
                olderJournal,
                DateTime.UtcNow.AddMinutes(-2));

            File.SetLastWriteTimeUtc(
                newerJournal,
                DateTime.UtcNow.AddMinutes(-1));

            var locator =
                new JournalLocator(
                    directory);

            IReadOnlyList<string> journals =
                locator.FindJournalsNewestFirst();

            Assert.Equal(
                2,
                journals.Count);

            Assert.Equal(
                newerJournal,
                journals[0]);

            Assert.Equal(
                olderJournal,
                journals[1]);
        }
        finally
        {
            Directory.Delete(
                directory,
                recursive: true);
        }

    }
    [Fact]
    public void FindRecentJournals_ReturnsNewestAndPreviousJournal()
    {
        string directory =
            Path.Combine(
                Path.GetTempPath(),
                Guid.NewGuid().ToString());

        Directory.CreateDirectory(
            directory);

        try
        {
            string oldestJournal =
                Path.Combine(
                    directory,
                    "Journal.oldest.log");

            string previousJournal =
                Path.Combine(
                    directory,
                    "Journal.previous.log");

            string newestJournal =
                Path.Combine(
                    directory,
                    "Journal.newest.log");

            File.WriteAllText(
                oldestJournal,
                "{}");

            File.WriteAllText(
                previousJournal,
                "{}");

            File.WriteAllText(
                newestJournal,
                "{}");

            DateTime now =
                DateTime.UtcNow;

            File.SetLastWriteTimeUtc(
                oldestJournal,
                now.AddMinutes(-3));

            File.SetLastWriteTimeUtc(
                previousJournal,
                now.AddMinutes(-2));

            File.SetLastWriteTimeUtc(
                newestJournal,
                now.AddMinutes(-1));

            var locator =
                new JournalLocator(
                    directory);

            IReadOnlyList<string> journals =
                locator.FindRecentJournals(
                    maximumCount: 2);

            Assert.Equal(
                2,
                journals.Count);

            Assert.Equal(
                newestJournal,
                journals[0]);

            Assert.Equal(
                previousJournal,
                journals[1]);
        }
        finally
        {
            Directory.Delete(
                directory,
                recursive: true);
        }
    }
}