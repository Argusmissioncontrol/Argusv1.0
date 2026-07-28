using System.Collections.Generic;
using System.IO;

namespace Argus.Core.Journal;

public sealed class JournalReader : IJournalReader
{
    public string? ReadLastLine(string journalPath)
    {
        using var stream = new FileStream(
            journalPath,
            FileMode.Open,
            FileAccess.Read,
            FileShare.ReadWrite);

        using var reader = new StreamReader(stream);

        string? lastLine = null;
        string? currentLine;

        while ((currentLine = reader.ReadLine()) is not null)
        {
            lastLine = currentLine;
        }

        return lastLine;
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
        var lines = new List<string>();

        using var stream = new FileStream(
            journalPath,
            FileMode.Open,
            FileAccess.Read,
            FileShare.ReadWrite);

        using var reader = new StreamReader(stream);

        string? line;

        while ((line = reader.ReadLine()) is not null)
        {
            lines.Add(line);
        }

        return lines;
    }
}