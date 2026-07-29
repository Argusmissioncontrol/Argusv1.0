using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Threading;
using Argus.Core;
using Argus.Core.Journal;
using Argus.MissionControl.Services;

namespace Argus.MissionControl;

public partial class MainWindow : Window
{
    private readonly CommanderBriefingService _briefingService = new();
    private readonly JournalLocator _journalLocator = new();
    private readonly JournalReader _journalReader = new();
    private readonly DispatcherTimer _journalTimer = new();

    private CommanderBriefing? _lastBriefing;

    private const int HotkeyId = 9000;
    private const int WmHotkey = 0x0312;

    private const uint ModControl = 0x0002;
    private const uint ModShift = 0x0004;

    private const int GwlExStyle = -20;
    private const int WsExTransparent = 0x00000020;
    private const int WsExNoActivate = 0x08000000;

    private const uint SwpNoSize = 0x0001;
    private const uint SwpNoMove = 0x0002;
    private const uint SwpNoZOrder = 0x0004;
    private const uint SwpFrameChanged = 0x0020;

    private bool _clickThroughEnabled;
    private IntPtr _windowHandle;
    private HwndSource? _windowSource;

    [DllImport("user32.dll")]
    private static extern bool RegisterHotKey(
        IntPtr windowHandle,
        int hotkeyId,
        uint modifiers,
        uint virtualKey);

    [DllImport("user32.dll")]
    private static extern bool UnregisterHotKey(
        IntPtr windowHandle,
        int hotkeyId);

    [DllImport("user32.dll", EntryPoint = "GetWindowLongPtr")]
    private static extern IntPtr GetWindowLongPtr64(
        IntPtr windowHandle,
        int index);

    [DllImport("user32.dll", EntryPoint = "SetWindowLongPtr")]
    private static extern IntPtr SetWindowLongPtr64(
        IntPtr windowHandle,
        int index,
        IntPtr newStyle);

    [DllImport("user32.dll")]
    private static extern bool SetWindowPos(
        IntPtr windowHandle,
        IntPtr insertAfter,
        int x,
        int y,
        int width,
        int height,
        uint flags);

    public MainWindow()
    {
        InitializeComponent();

        _journalTimer.Interval = TimeSpan.FromSeconds(2);
        _journalTimer.Tick += (_, _) => CheckJournalDirectory();

        CheckJournalDirectory();
        _journalTimer.Start();
    }

    private void Window_MouseLeftButtonDown(
        object sender,
        MouseButtonEventArgs e)
    {
        if (e.ButtonState == MouseButtonState.Pressed)
        {
            DragMove();
        }
    }

    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);

        _windowHandle = new WindowInteropHelper(this).Handle;
        _windowSource = HwndSource.FromHwnd(_windowHandle);
        _windowSource?.AddHook(WindowMessageHook);

        const uint virtualKeyO = 0x4F;

        var registered = RegisterHotKey(
            _windowHandle,
            HotkeyId,
            ModControl | ModShift,
            virtualKeyO);

        if (!registered)
        {
            StatusText.Text = "Could not register Ctrl + Shift + O.";
        }
    }

    protected override void OnClosed(EventArgs e)
    {
        _journalTimer.Stop();

        if (_windowHandle != IntPtr.Zero)
        {
            UnregisterHotKey(_windowHandle, HotkeyId);
        }

        _windowSource?.RemoveHook(WindowMessageHook);

        base.OnClosed(e);
    }

    private IntPtr WindowMessageHook(
        IntPtr windowHandle,
        int message,
        IntPtr wordParameter,
        IntPtr longParameter,
        ref bool handled)
    {
        if (message == WmHotkey &&
            wordParameter.ToInt32() == HotkeyId)
        {
            ToggleClickThrough();
            handled = true;
        }

        return IntPtr.Zero;
    }

    private void ToggleClickThrough()
    {
        _clickThroughEnabled = !_clickThroughEnabled;

        var currentStyle = GetWindowLongPtr64(
            _windowHandle,
            GwlExStyle).ToInt64();

        if (_clickThroughEnabled)
        {
            currentStyle |= WsExTransparent;
            currentStyle |= WsExNoActivate;
        }
        else
        {
            currentStyle &= ~WsExTransparent;
            currentStyle &= ~WsExNoActivate;
        }

        SetWindowLongPtr64(
            _windowHandle,
            GwlExStyle,
            new IntPtr(currentStyle));

        SetWindowPos(
            _windowHandle,
            IntPtr.Zero,
            0,
            0,
            0,
            0,
            SwpNoMove |
            SwpNoSize |
            SwpNoZOrder |
            SwpFrameChanged);
    }

    private void CheckJournalDirectory()
    {
        JournalPathText.Text = "All systems Nominal";

        if (!_journalLocator.JournalDirectoryExists())
        {
            StatusText.Text =
                "Elite Dangerous journal directory not found.";

            return;
        }

        StatusText.Text =
            "Autonomous Reconnaissance Guidance Utility System";

        var newestJournal = _journalLocator.FindNewestJournal();

        var journalLines = newestJournal is null
            ? Enumerable.Empty<string>()
            : _journalReader.ReadAllLines(newestJournal);

        var currentBriefing = _briefingService.Build(journalLines);

        var mergedBriefing = MergeBriefings(
            _lastBriefing,
            currentBriefing);

        _lastBriefing = mergedBriefing;

        CommanderBriefingPanel.Briefing = mergedBriefing;
    }

    private static CommanderBriefing MergeBriefings(
        CommanderBriefing? previous,
        CommanderBriefing current)
    {
        if (previous is null)
        {
            return current;
        }

        return new CommanderBriefing
        {
            Status = KeepKnownValue(
                previous.Status,
                current.Status),

            Location = KeepKnownValue(
                previous.Location,
                current.Location),

            System = KeepKnownValue(
                previous.System,
                current.System),

            Activity = KeepKnownValue(
                previous.Activity,
                current.Activity),

            Species = KeepKnownValue(
                previous.Species,
                current.Species),

            Progress = KeepKnownValue(
                previous.Progress,
                current.Progress),

            State = current.State != CommanderStatus.Unknown
                ? current.State
                : previous.State
        };
    }

    private static string KeepKnownValue(
        string previousValue,
        string currentValue)
    {
        return currentValue != CommanderBriefing.Unknown
            ? currentValue
            : previousValue;
    }
}