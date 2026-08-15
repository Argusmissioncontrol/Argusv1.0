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
    [Fact]
    public void ReadHistoryThroughLatestOrganicEvent_IncludesOlderJournalContainingOrganicScan()
    {
        string directory =
            Path.Combine(
                Path.GetTempPath(),
                Guid.NewGuid().ToString());

        Directory.CreateDirectory(
            directory);

        try
        {
            string biologicalJournal =
                Path.Combine(
                    directory,
                    "Journal.biological.log");

            string intermediateJournal =
                Path.Combine(
                    directory,
                    "Journal.intermediate.log");

            string currentJournal =
                Path.Combine(
                    directory,
                    "Journal.current.log");

            File.WriteAllText(
                biologicalJournal,
                """
            {"event":"ScanOrganic","Species_Localised":"Test Species","ScanType":"Sample"}
            """);

            File.WriteAllText(
                intermediateJournal,
                """
            {"event":"LoadGame"}
            """);

            File.WriteAllText(
                currentJournal,
                """
            {"event":"Embark","SRV":true}
            """);

            DateTime now =
                DateTime.UtcNow;

            File.SetLastWriteTimeUtc(
                biologicalJournal,
                now.AddMinutes(-3));

            File.SetLastWriteTimeUtc(
                intermediateJournal,
                now.AddMinutes(-2));

            File.SetLastWriteTimeUtc(
                currentJournal,
                now.AddMinutes(-1));

            var historyReader =
                new JournalHistoryReader(
                    new JournalLocator(directory),
                    new JournalReader());

            IReadOnlyList<string> lines =
                historyReader.ReadHistoryThroughLatestOrganicEvent();

            Assert.Equal(
                3,
                lines.Count);

            Assert.Contains(
                "\"ScanOrganic\"",
                lines[0]);

            Assert.Contains(
                "\"LoadGame\"",
                lines[1]);

            Assert.Contains(
                "\"Embark\"",
                lines[2]);
        }
        finally
        {
            Directory.Delete(
                directory,
                recursive: true);
        }
    }
    [Fact]
    public void ReadHistoryThroughLatestOrganicEvent_ReconstructsOlderExobiologyProgress()
    {
        string directory =
            Path.Combine(
                Path.GetTempPath(),
                Guid.NewGuid().ToString());

        Directory.CreateDirectory(
            directory);

        try
        {
            string biologicalJournal =
                Path.Combine(
                    directory,
                    "Journal.biological.log");

            string intermediateJournal =
                Path.Combine(
                    directory,
                    "Journal.intermediate.log");

            string currentJournal =
                Path.Combine(
                    directory,
                    "Journal.current.log");

            File.WriteAllLines(
                biologicalJournal,
                new[]
                {
                """
                {"event":"ScanOrganic","Species_Localised":"Test Species","ScanType":"Log"}
                """,
                """
                {"event":"ScanOrganic","Species_Localised":"Test Species","ScanType":"Sample"}
                """
                });

            File.WriteAllText(
                intermediateJournal,
                """
            {"event":"LoadGame"}
            """);

            File.WriteAllText(
                currentJournal,
                """
            {"event":"Embark","SRV":true}
            """);

            DateTime now =
                DateTime.UtcNow;

            File.SetLastWriteTimeUtc(
                biologicalJournal,
                now.AddMinutes(-3));

            File.SetLastWriteTimeUtc(
                intermediateJournal,
                now.AddMinutes(-2));

            File.SetLastWriteTimeUtc(
                currentJournal,
                now.AddMinutes(-1));

            var historyReader =
                new JournalHistoryReader(
                    new JournalLocator(directory),
                    new JournalReader());

            IReadOnlyList<string> history =
                historyReader.ReadHistoryThroughLatestOrganicEvent();

            var briefingService =
                new CommanderBriefingService();

            briefingService.Build(
                history);

            Assert.Equal(
                "Test Species",
                briefingService.State.Species);

            Assert.True(
                briefingService.State.SampleProgress.IsKnown);

            Assert.Equal(
                2,
                briefingService.State.SampleProgress.Completed);

            Assert.Equal(
                3,
                briefingService.State.SampleProgress.Required);
        }
        finally
        {
            Directory.Delete(
                directory,
                recursive: true);
        }
    }
    [Fact]
    public void ReadHistoryThroughLatestOrganicEvent_PreservesCompletedExobiologyProgress()
    {
        string directory =
            Path.Combine(
                Path.GetTempPath(),
                Guid.NewGuid().ToString());

        Directory.CreateDirectory(
            directory);

        try
        {
            string biologicalJournal =
                Path.Combine(
                    directory,
                    "Journal.biological.log");

            string intermediateJournal =
                Path.Combine(
                    directory,
                    "Journal.intermediate.log");

            string currentJournal =
                Path.Combine(
                    directory,
                    "Journal.current.log");

            File.WriteAllLines(
                biologicalJournal,
                new[]
                {
                """
                {"event":"ScanOrganic","Species_Localised":"Test Species","ScanType":"Log"}
                """,
                """
                {"event":"ScanOrganic","Species_Localised":"Test Species","ScanType":"Sample"}
                """,
                """
                {"event":"ScanOrganic","Species_Localised":"Test Species","ScanType":"Analyse"}
                """
                });

            File.WriteAllText(
                intermediateJournal,
                """
            {"event":"LoadGame"}
            """);

            File.WriteAllText(
                currentJournal,
                """
            {"event":"Embark","SRV":true}
            """);

            DateTime now =
                DateTime.UtcNow;

            File.SetLastWriteTimeUtc(
                biologicalJournal,
                now.AddMinutes(-3));

            File.SetLastWriteTimeUtc(
                intermediateJournal,
                now.AddMinutes(-2));

            File.SetLastWriteTimeUtc(
                currentJournal,
                now.AddMinutes(-1));

            var historyReader =
                new JournalHistoryReader(
                    new JournalLocator(directory),
                    new JournalReader());

            IReadOnlyList<string> history =
                historyReader.ReadHistoryThroughLatestOrganicEvent();

            var briefingService =
                new CommanderBriefingService();

            briefingService.Build(
                history);

            Assert.Equal(
                "Test Species",
                briefingService.State.Species);

            Assert.True(
                briefingService.State.SampleProgress.IsKnown);

            Assert.Equal(
                3,
                briefingService.State.SampleProgress.Completed);

            Assert.Equal(
                3,
                briefingService.State.SampleProgress.Required);
        }
        finally
        {
            Directory.Delete(
                directory,
                recursive: true);
        }

    }
    [Fact]
    public void ReadHistoryThroughLatestOrganicEvent_PrefersNewestExobiologyProgress()
    {
        string directory =
            Path.Combine(
                Path.GetTempPath(),
                Guid.NewGuid().ToString());

        Directory.CreateDirectory(
            directory);

        try
        {
            string olderBiologicalJournal =
                Path.Combine(
                    directory,
                    "Journal.older-biological.log");

            string newerBiologicalJournal =
                Path.Combine(
                    directory,
                    "Journal.newer-biological.log");

            string currentJournal =
                Path.Combine(
                    directory,
                    "Journal.current.log");

            File.WriteAllLines(
                olderBiologicalJournal,
                new[]
                {
                """
                {"event":"ScanOrganic","Species_Localised":"Old Species","ScanType":"Log"}
                """,
                """
                {"event":"ScanOrganic","Species_Localised":"Old Species","ScanType":"Sample"}
                """
                });

            File.WriteAllText(
                newerBiologicalJournal,
                """
            {"event":"ScanOrganic","Species_Localised":"New Species","ScanType":"Log"}
            """);

            File.WriteAllText(
                currentJournal,
                """
            {"event":"Embark","SRV":true}
            """);

            DateTime now =
                DateTime.UtcNow;

            File.SetLastWriteTimeUtc(
                olderBiologicalJournal,
                now.AddMinutes(-3));

            File.SetLastWriteTimeUtc(
                newerBiologicalJournal,
                now.AddMinutes(-2));

            File.SetLastWriteTimeUtc(
                currentJournal,
                now.AddMinutes(-1));

            var historyReader =
                new JournalHistoryReader(
                    new JournalLocator(directory),
                    new JournalReader());

            IReadOnlyList<string> history =
                historyReader.ReadHistoryThroughLatestOrganicEvent();

            var briefingService =
                new CommanderBriefingService();

            briefingService.Build(
                history);

            Assert.Equal(
                "New Species",
                briefingService.State.Species);

            Assert.True(
                briefingService.State.SampleProgress.IsKnown);

            Assert.Equal(
                1,
                briefingService.State.SampleProgress.Completed);

            Assert.Equal(
                3,
                briefingService.State.SampleProgress.Required);

            Assert.DoesNotContain(
                history,
                line => line.Contains(
                    "Old Species",
                    StringComparison.Ordinal));
        }
        finally
        {
            Directory.Delete(
                directory,
                recursive: true);
        }
    }

    [Fact]
    public void ReadAllHistory_ReturnsEveryAvailableJournalInChronologicalOrder()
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

            string middleJournal =
                Path.Combine(
                    directory,
                    "Journal.middle.log");

            string newestJournal =
                Path.Combine(
                    directory,
                    "Journal.newest.log");


            File.WriteAllText(
                oldestJournal,
                "oldest-event");

            File.WriteAllText(
                middleJournal,
                "middle-event");

            File.WriteAllText(
                newestJournal,
                "newest-event");


            DateTime now =
                DateTime.UtcNow;


            File.SetLastWriteTimeUtc(
                oldestJournal,
                now.AddMinutes(-3));

            File.SetLastWriteTimeUtc(
                middleJournal,
                now.AddMinutes(-2));

            File.SetLastWriteTimeUtc(
                newestJournal,
                now.AddMinutes(-1));


            var historyReader =
                new JournalHistoryReader(
                    new JournalLocator(
                        directory),
                    new JournalReader());


            IReadOnlyList<string> history =
                historyReader.ReadAllHistory();


            Assert.Equal(
                3,
                history.Count);

            Assert.Equal(
                "oldest-event",
                history[0]);

            Assert.Equal(
                "middle-event",
                history[1]);

            Assert.Equal(
                "newest-event",
                history[2]);
        }
        finally
        {
            Directory.Delete(
                directory,
                recursive: true);
        }
    }
}