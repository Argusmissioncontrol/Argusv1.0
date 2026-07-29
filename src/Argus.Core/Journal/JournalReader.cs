using System.Collections.Generic;
using System.IO;

namespace Argus.Core.Journal;

public sealed class JournalReader : IJournalReader
{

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