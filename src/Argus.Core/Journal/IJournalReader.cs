namespace Argus.Core.Journal;

public interface IJournalReader
{
    string? ReadLastLine(string journalPath);
DateTime? GetLastModifiedTime(string journalPath);

IEnumerable<string> ReadAllLines(string journalPath);
}
