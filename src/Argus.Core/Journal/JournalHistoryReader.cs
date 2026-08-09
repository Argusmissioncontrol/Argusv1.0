namespace Argus.Core.Journal;

/// <summary>
/// Reads a bounded sequence of Elite Dangerous journals as one
/// chronological event history.
///
/// Operation PERSISTENCE:
/// JournalLocator exposes journals newest-first for discovery.
/// Reconstruction requires historical events oldest-to-newest, so this
/// boundary owns ordering and aggregation without interpreting events.
///
/// Persistent knowledge recovery policy belongs above this class.
/// </summary>
public sealed class JournalHistoryReader
{
    private readonly JournalLocator _journalLocator;
    private readonly IJournalReader _journalReader;

    public JournalHistoryReader(
        JournalLocator journalLocator,
        IJournalReader journalReader)
    {
        _journalLocator =
            journalLocator;

        _journalReader =
            journalReader;
    }

    public IReadOnlyList<string> ReadRecentHistory(
        int maximumJournalCount)
    {
        IReadOnlyList<string> journals =
            _journalLocator.FindRecentJournals(
                maximumJournalCount);

        var lines =
            new List<string>();

        foreach (string journal in journals.Reverse())
        {
            lines.AddRange(
                _journalReader.ReadAllLines(
                    journal));
        }

        return lines;
    }
    /// <summary>
    /// Returns all currently available Elite journal lines in chronological
    /// journal order.
    ///
    /// Operation CODEX IV:
    ///
    /// This method owns aggregation only.
    ///
    /// It does not decide which persistent Knowledge domain should consume
    /// the resulting history.
    /// </summary>
    public IReadOnlyList<string> ReadAllHistory()
    {
        IReadOnlyList<string> journals =
            _journalLocator.FindJournalsNewestFirst();

        var history =
            new List<string>();

        foreach (string journal in journals.Reverse())
        {
            history.AddRange(
                _journalReader.ReadAllLines(
                    journal));
        }

        return history;
    }


    public IReadOnlyList<string> ReadHistoryThroughLatestOrganicEvent()
    {
        IReadOnlyList<string> journals =
            _journalLocator.FindJournalsNewestFirst();

        var selectedJournals =
            new List<string>();

        foreach (string journal in journals)
        {
            var lines =
    _journalReader.ReadAllLines(
        journal);
            selectedJournals.Add(
                journal);

            if (lines.Any(line =>
                line.Contains(
                    "\"event\":\"ScanOrganic\"",
                    StringComparison.Ordinal)))
            {
                break;
            }
        }

        var history =
            new List<string>();

        foreach (string journal in selectedJournals.AsEnumerable().Reverse())
        {
            history.AddRange(
                _journalReader.ReadAllLines(
                    journal));
        }

        return history;
    }
}