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
}