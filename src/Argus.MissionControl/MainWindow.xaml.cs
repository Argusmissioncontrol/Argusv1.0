using System.Windows.Input;
using System.Windows.Threading;
using Argus.Core;
using System.Linq;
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
    

        var journalLines = newestJournal is null
            ? Enumerable.Empty<string>()
            : _journalReader.ReadAllLines(newestJournal);

        var briefing = _briefingService.Build(journalLines);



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
