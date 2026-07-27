using System.Windows;
using Argus.MissionControl.Services;

namespace Argus.MissionControl;

public partial class MainWindow : Window
{
    private readonly JournalLocator _journalLocator = new();

    public MainWindow()
    {
        InitializeComponent();
        CheckJournalDirectory();
    }

    private void CheckJournalDirectory()
    {
        var journalDirectory =
            _journalLocator.GetDefaultJournalDirectory();

        JournalPathText.Text = journalDirectory;

        StatusText.Text = _journalLocator.JournalDirectoryExists()
            ? "Elite Dangerous journal directory detected."
            : "Elite Dangerous journal directory not found.";
    }
}