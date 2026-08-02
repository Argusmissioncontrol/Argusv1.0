namespace Argus.Core.Journal;

public sealed class JournalObservationReader
{
    private readonly JournalLocator _journalLocator;

    private string? _currentJournalPath;
    private long _position;
    private bool _initialized;

    public JournalObservationReader(
        JournalLocator journalLocator)
    {
        _journalLocator =
            journalLocator;
    }

    public IReadOnlyList<string> ReadNewLines()
    {
        string? journalPath =
            _journalLocator.FindNewestJournal();

        if (journalPath is null)
        {
            return Array.Empty<string>();
        }

        if (!_initialized)
        {
            _currentJournalPath =
                journalPath;

            _position =
                new FileInfo(journalPath).Length;

            _initialized = true;

            return Array.Empty<string>();
        }

        if (!string.Equals(
                _currentJournalPath,
                journalPath,
                StringComparison.Ordinal))
        {
            _currentJournalPath =
                journalPath;

            _position = 0;
        }

        using var stream =
            new FileStream(
                journalPath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.ReadWrite);

        if (_position > stream.Length)
        {
            _position = 0;
        }

        stream.Seek(
            _position,
            SeekOrigin.Begin);

        using var reader =
            new StreamReader(stream);

        var lines =
            new List<string>();

        string? line;

        while ((line = reader.ReadLine()) is not null)
        {
            lines.Add(line);
        }

        _position =
            stream.Position;

        return lines;
    }
}