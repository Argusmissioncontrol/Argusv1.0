using Argus.Core.Journal;

namespace Argus.Core.Tests;

public sealed class JournalHistoryReaderTests
{
    [Fact]
    public void ReadRecentHistory_ReturnsLinesInChronologicalJournalOrder()
    {
        string directory =
            Path.Combine(
                Path.GetTempPath(),
                Guid.NewGuid().ToString());

        Directory.CreateDirectory(
            directory);

        try
        {
            string previousJournal =
                Path.Combine(
                    directory,
                    "Journal.previous.log");

            string currentJournal =
                Path.Combine(
                    directory,
                    "Journal.current.log");

            File.WriteAllText(
                previousJournal,
                "previous-event");

            File.WriteAllText(
                currentJournal,
                "current-event");

            DateTime now =
                DateTime.UtcNow;

            File.SetLastWriteTimeUtc(
                previousJournal,
                now.AddMinutes(-2));

            File.SetLastWriteTimeUtc(
                currentJournal,
                now.AddMinutes(-1));

            var locator =
                new JournalLocator(
                    directory);

            var reader =
                new JournalReader();

            var historyReader =
                new JournalHistoryReader(
                    locator,
                    reader);

            IReadOnlyList<string> lines =
                historyReader.ReadRecentHistory(
                    maximumJournalCount: 2);

            Assert.Equal(
                2,
                lines.Count);

            Assert.Equal(
                "previous-event",
                lines[0]);

            Assert.Equal(
                "current-event",
                lines[1]);
        }
        finally
        {
            Directory.Delete(
                directory,
                recursive: true);
        }
    }
}