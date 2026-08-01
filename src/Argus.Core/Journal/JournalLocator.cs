using System.IO;

namespace Argus.Core.Journal;



public sealed class JournalLocator
{
    public string GetDefaultJournalDirectory()
    {
        if (_journalDirectory is not null)
        {
            return _journalDirectory;
        }
        var userProfile =
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

        return Path.Combine(
            userProfile,
            "Saved Games",
            "Frontier Developments",
            "Elite Dangerous");
    }

    private readonly string? _journalDirectory;

    public JournalLocator()
    {
    }

    public JournalLocator(
        string journalDirectory)
    {
        _journalDirectory =
            journalDirectory;
    }

    public bool JournalDirectoryExists()
    {
        return Directory.Exists(GetDefaultJournalDirectory());
    }

    public IReadOnlyList<string> FindJournalsNewestFirst()
    {
        var directory =
            GetDefaultJournalDirectory();

        if (!Directory.Exists(directory))
        {
            return Array.Empty<string>();
        }


        return Directory
            .EnumerateFiles(
                directory,
                "Journal.*.log")
            .Select(path =>
                new FileInfo(path))
            .OrderByDescending(file =>
                file.LastWriteTimeUtc)
            .Select(file =>
                file.FullName)
            .ToList();
    }
    public IReadOnlyList<string> FindRecentJournals(
    int maximumCount)
    {
        if (maximumCount <= 0)
        {
            return Array.Empty<string>();
        }

        return FindJournalsNewestFirst()
            .Take(maximumCount)
            .ToList();
    }
    public string? FindNewestJournal()
    {
        var directory = GetDefaultJournalDirectory();

        if (!Directory.Exists(directory))
        {
            return null;
        }

        return Directory
            .EnumerateFiles(directory, "Journal.*.log")
            .Select(path => new FileInfo(path))
            .OrderByDescending(file => file.LastWriteTimeUtc)
            .Select(file => file.FullName)
            .FirstOrDefault();
    }
}