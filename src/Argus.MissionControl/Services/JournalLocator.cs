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
}