using System.Windows.Input;
using System.Windows.Threading;
using Argus.Core;
using System.Linq;
using System.Text.Json;
using System.IO;
using System.Windows;
using Argus.MissionControl.Services;
using Argus.Core.Journal;

namespace Argus.MissionControl;

public partial class MainWindow : Window
{
    private void Window_MouseLeftButtonDown(
        object sender,
        MouseButtonEventArgs e)
    {
        if (e.ButtonState == MouseButtonState.Pressed)
        {
            DragMove();
        }
    }
    private readonly CommanderBriefingService _briefingService = new();
    private readonly JournalLocator _journalLocator = new();
    private readonly JournalReader _journalReader = new();
    private readonly DispatcherTimer _journalTimer = new();
    private string? _activeJournalPath;
    public MainWindow()
    {

        InitializeComponent();
        _journalTimer.Interval = TimeSpan.FromSeconds(2);
        _journalTimer.Tick += (_, _) => CheckJournalDirectory();

        CheckJournalDirectory();
        _journalTimer.Start();
    }

    private void CheckJournalDirectory()
    {
        var journalDirectory =
            _journalLocator.GetDefaultJournalDirectory();

        JournalPathText.Text = "All systems Nominal";

        if (!_journalLocator.JournalDirectoryExists())
        {
            StatusText.Text =
                "Elite Dangerous journal directory not found.";

            ActiveJournalText.Text =
                "No active journal available.";

            return;
        }

        StatusText.Text =
            "Welcome, Commander.";

        var newestJournal = _journalLocator.FindNewestJournal();
        _activeJournalPath = newestJournal;

        var lastJournalLine = newestJournal is null
            ? null
            : _journalReader.ReadLastLine(newestJournal);

        string? lastEventName = null;

        if (lastJournalLine is not null)
        {
            using JsonDocument journalEvent =
                JsonDocument.Parse(lastJournalLine);

            lastEventName =
                journalEvent.RootElement
                    .GetProperty("event")
                    .GetString();
        }

        var lastModified = newestJournal is null
            ? null
            : _journalReader.GetLastModifiedTime(newestJournal);

        var journalLines = newestJournal is null
            ? Enumerable.Empty<string>()
            : _journalReader.ReadAllLines(newestJournal);

        var briefing = _briefingService.Build(journalLines);

        var journalLineCount = journalLines.Count();

        var meaningfulEventNames = new[]
        {
           "Location",
           "FSDJump",
           "ApproachBody",
           "SupercruiseExit",
           "Touchdown",
           "Liftoff",
           "Docked",
           "Undocked",
           "ScanOrganic",
           "SellOrganicData"
};


        if (newestJournal is null)
        {
            ActiveJournalText.Text = "No journal files found.";
        }
        else
        {
            ActiveJournalText.Text =
     $"Status: {briefing.Status ?? "Unknown"}\n" +
     $"Location: {briefing.Location ?? "Unknown"}\n" +
     $"System: {briefing.System ?? "Unknown"}\n" +
     $"Activity: {briefing.Activity ?? "Unknown"}\n" +
     $"Species: {briefing.Species ?? "Unknown"}\n" +
     $"Progress: {briefing.Progress ?? "Unknown"}";
        }
    }
}
