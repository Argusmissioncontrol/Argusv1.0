namespace Argus.Core.Journal;

public interface IJournalReader
{
    IEnumerable<string> ReadAllLines(string journalPath);
}