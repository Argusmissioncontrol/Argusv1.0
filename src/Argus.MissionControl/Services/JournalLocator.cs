using System.IO;

namespace Argus.MissionControl.Services;

public sealed class JournalLocator
{
    public string GetDefaultJournalDirectory()
    {
        var userProfile =
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

        return Path.Combine(
            userProfile,
            "Saved Games",
            "Frontier Developments",
            "Elite Dangerous");
    }

    public bool JournalDirectoryExists()
    {
        return Directory.Exists(GetDefaultJournalDirectory());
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