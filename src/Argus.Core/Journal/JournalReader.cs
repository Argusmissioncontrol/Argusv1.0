using System.IO;

namespace Argus.Core.Journal;

public sealed class JournalReader : IJournalReader
{
    public string? ReadLastLine(string journalPath)
    {
        if (!File.Exists(journalPath))
        {
            return null;
        }

        return File
            .ReadLines(journalPath)
            .LastOrDefault();
    }

    public DateTime? GetLastModifiedTime(string journalPath)
{
    if (!File.Exists(journalPath))
    {
        return null;
    }

    return File.GetLastWriteTime(journalPath);
}

public IEnumerable<string> ReadAllLines(string journalPath)
{
    return File.ReadLines(journalPath);
}
}