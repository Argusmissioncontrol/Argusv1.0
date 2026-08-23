using Argus.MissionControl.Models;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Threading;
using Argus.Core;
using Argus.Core.Journal;
using Argus.MissionControl.Controls;
using Argus.MissionControl.Presentation;
using Argus.Core.Cognition.Judgement;
using System.Windows.Media;
using System.Windows.Controls;
using Argus.Core.Cognition;
using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;
using Argus.Core.Cognition.Perception;
using Argus.Core.Cognition.Understanding;
using Argus.Core.Telemetry;
using Argus.Core.Cognition.Communication;
using Argus.Core.Memory;
using Argus.MissionControl.Speech;


namespace Argus.MissionControl.Views;

public partial class MainWindow : Window
{

    // Operation VITAL SIGNS:
    //
    // Temporary presentation mode while developing
    // ARGUS's visual language.
    //
    // This will later evolve into selectable Mission
    // Control presentation modes.

    private const bool PrototypeMode = true;
    private readonly CommanderBriefingService _briefingService = new();
    private readonly CognitivePipeline _cognitivePipeline = new();

    // FM-047 / FM-048:
    //
    // Mission Control owns only this capability's application lifetime.
    //
    // Core owns Memory semantics and durability coherence.
    // Mission Control does not decide what a remembered location means.
    private readonly DurableReturnLocationMemory? _returnLocationMemory;

    // FM-049:
    //
    // Application-lifetime durable retained location Memory.
    //
    // This remains separate from return-location unfinished business.
    //
    // Mission Control composes the capability only.
    // Core Cognition decides whether a Commander request may use it.
    private readonly DurableRememberedLocationMemory?
        _rememberedLocationMemory;

    // BSR-01:
    //
    // Application-lifetime durable Biological Sweep Memory.
    //
    // Mission Control supplies this capability only.
    //
    // Core Cognition owns whether Commander language means Start Sweep.
    // The durable Memory owner owns semantic / persistence coherence.
    private readonly DurableBiologicalSweepMemory?
        _biologicalSweepMemory;

    private readonly JournalLocator _journalLocator = new();
    private readonly JournalReader _journalReader = new();
    private readonly DispatcherTimer _journalTimer = new();
    private readonly AutonomousJudgementExpression _autonomousJudgementExpression =
        new();

    // Development Voice:
    //
    // Downstream presentation machinery only.
    //
    // ARGUS Cognition must never depend on speech availability.
    private readonly ISpeechOutput _speechOutput;

    private readonly JournalObservationReader _journalObservationReader;
    private readonly JournalPerception _journalPerception =
        new();
    private readonly EliteStatusReader _eliteStatusReader;
    private readonly StatusPerception _statusPerception;
    private readonly ActivityInterpreter _activityInterpreter;

    private EliteStatus? _previousEliteStatus;

    // Location Memory requests require evidence that Status.json is recent
    // enough to describe the current live session.
    //
    // Ten seconds is a bounded Context lease, not Elite game truth.
    // Perception preserves the Status timestamp; Core Context decides whether
    // that timestamp is recent enough for a "where am I now?" Memory request.
    private readonly EliteStatusFreshnessResolver _eliteStatusFreshnessResolver =
        new(
            TimeSpan.FromSeconds(
                10));

    // Operation CODEX VII / RANGE:
    //
    // Core owns the separation Context.
    //
    // Mission Control merely supplies coherent live observations/status and
    // exposes development diagnostics.
    private readonly ExobiologySeparationResolver _exobiologySeparationResolver =
        new();

    // Retained exobiology freshness is Context only.
    //
    // Ten minutes is an initial presentation lease for field tuning.
    // It is NOT Elite game truth and it never clears authoritative
    // sample State or Knowledge.
    private readonly ExobiologyRetainedProgressFreshnessResolver _exobiologyRetainedProgressFreshnessResolver =
        new(
            TimeSpan.FromMinutes(
                10));

    private readonly ContextResolver _contextResolver =
     new();

    private readonly AutonomousAttentionResolver _autonomousAttentionResolver =
        new();
    private readonly ThermalConditionContextResolver _thermalConditionContextResolver =
        new(
            sustainedThreshold:
                TimeSpan.FromSeconds(10),
            persistentThreshold:
                TimeSpan.FromSeconds(30));

    private readonly CommanderAvailabilityResolver _commanderAvailabilityResolver =
     new();

    private readonly AutonomousJudgementContextResolver
        _autonomousJudgementContextResolver =
            new();
    private readonly BiologicalCuriosityRestraint
_biologicalCuriosityRestraint =
new();

    private readonly SystemBiologicalSurveyResolver
        _systemBiologicalSurveyResolver =
            new();

    private readonly JudgementEngine _judgementEngine =
        new();

    private readonly JournalHistoryReader _journalHistoryReader;

    // Operation CODEX IV:
    //
    // Available historical body-survey Knowledge is recovered once when
    // Mission Control first sees the Elite journal directory.
    //
    // Normal two-second polling remains bounded operational reconstruction.
    private bool _biologicalSurveyHistoryRecovered;

    private CommanderBriefing? _lastBriefing;

    // Operation TAKE THE SEAT:
    //
    // Mission Control owns the external Composition Eye lifecycle and sends
    // it already-established semantic presentation meaning.
    private readonly CompositionEyeBridge _compositionEye =
        new();

    private OverlayControls? _overlayControls;

    private ConversationInputOverlay? _conversationInputOverlay;

    private const int GwlExStyle = -20;
    private const int WsExTransparent = 0x00000020;
    private const int WsExNoActivate = 0x08000000;

    private const uint SwpNoSize = 0x0001;

    private bool _isDevConsoleOpen;
    private DevConsoleWindow? _devConsoleWindow;

    private const double DevConsolePreferredWidth =
    460.0;

    private const double DevConsoleMinimumWidth =
        360.0;

    private const double DevConsoleGap =
        2.0;

    private static readonly string DevDiagnosticLogPath =
        System.IO.Path.Combine(
            System.Environment.GetFolderPath(
                System.Environment.SpecialFolder.LocalApplicationData),
            "ARGUS",
            "Logs",
            "argus-dev.log");
    private const uint SwpNoMove = 0x0002;
    private const uint SwpNoZOrder = 0x0004;
    private const uint SwpFrameChanged = 0x0020;

    // Operation FIRST CONTACT:
    //
    // Temporary presentation-state flag for switching between
    // the Eye and the future conversation surface.
    //
    // This remains intentionally simple until additional
    // presentation modes prove that a dedicated enum is required.
    private bool _isConversationMode;

    // Operation FIRST CONTACT:
    //
    // Initial conversation acknowledgements.
    //
    // These lines are intentionally brief and restrained.
    // Opening-line selection belongs to presentation for this prototype.
    // A later Expression subsystem may select context-aware openings.
    private static readonly string[] ConversationOpeningLines =
    [
        "Ready, Commander.",
    "Go ahead.",
    "Ready.",
    "Standing by.",
    "I'm here.",
    "What've you got?"
    ];

    private bool _hasOpenedConversation;

    private IntPtr _windowHandle;

    [DllImport(
        "user32.dll",
        EntryPoint = "GetWindowLongPtr")]
    private static extern IntPtr GetWindowLongPtr64(
        IntPtr windowHandle,
        int index);

    [DllImport(
        "user32.dll",
        EntryPoint = "SetWindowLongPtr")]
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

        string? returnLocationMemoryLoadFailure =
            null;

        string? rememberedLocationMemoryLoadFailure =
            null;

        string? biologicalSweepMemoryLoadFailure =
            null;

        try
        {
            _returnLocationMemory =
                new DurableReturnLocationMemory(
                    new ReturnLocationMemoryFileStore(
                        ReturnLocationMemoryFileStore
                            .GetDefaultFilePath()));
        }
        catch (Exception exception)
            when (
                exception is System.IO.IOException ||
                exception is UnauthorizedAccessException ||
                exception is System.IO.InvalidDataException)
        {
            // Fail closed.
            //
            // Corrupt or unavailable durable Memory is not silently replaced
            // with an invented empty history.
            //
            // ARGUS may continue operating without this capability for the
            // current process while preserving the failed evidence for
            // diagnosis.
            _returnLocationMemory =
                null;

            returnLocationMemoryLoadFailure =
                exception.Message;
        }

        try
        {
            _rememberedLocationMemory =
                new DurableRememberedLocationMemory(
                    new RememberedLocationMemoryFileStore(
                        RememberedLocationMemoryFileStore
                            .GetDefaultFilePath()));
        }
        catch (Exception exception)
            when (
                exception is System.IO.IOException ||
                exception is UnauthorizedAccessException ||
                exception is System.IO.InvalidDataException)
        {
            // Fail closed independently from return-location Memory.
            //
            // Corrupt or unavailable retained Memory is not silently
            // replaced with invented empty history.
            //
            // ARGUS may continue without this capability while
            // preserving the failed durable evidence for diagnosis.
            _rememberedLocationMemory =
                null;

            rememberedLocationMemoryLoadFailure =
                exception.Message;
        }

        try
        {
            _biologicalSweepMemory =
                new DurableBiologicalSweepMemory(
                    new BiologicalSweepMemoryFileStore(
                        BiologicalSweepMemoryFileStore
                            .GetDefaultFilePath()));
        }
        catch (Exception exception)
            when (
                exception is System.IO.IOException ||
                exception is UnauthorizedAccessException ||
                exception is System.IO.InvalidDataException)
        {
            // Fail closed independently from other Memory capabilities.
            //
            // Invalid durable sweep evidence is preserved for diagnosis rather
            // than silently replaced with invented empty Memory.
            _biologicalSweepMemory =
                null;

            biologicalSweepMemoryLoadFailure =
                exception.Message;
        }


        _speechOutput =
            new WindowsSpeechOutput();
        _journalHistoryReader =
    new JournalHistoryReader(
        _journalLocator,
        _journalReader);

        _journalObservationReader =
    new JournalObservationReader(
        _journalLocator);

        _eliteStatusReader =
    new EliteStatusReader(
        _journalLocator,
        new EliteStatusParser());

        _statusPerception =
            new StatusPerception();

        _activityInterpreter =
            new ActivityInterpreter();

        Loaded += MainWindow_Loaded;
        LocationChanged += (_, _) =>
        {
            PositionOverlayControls();
            PositionConversationInputOverlay();
            PositionCompositionEye();
        };

        SizeChanged += (_, _) =>
        {
            PositionOverlayControls();
            PositionConversationInputOverlay();
            PositionCompositionEye();
        };

        _journalTimer.Interval = TimeSpan.FromSeconds(2);
        _journalTimer.Tick += (_, _) => CheckJournalDirectory();

        if (!string.IsNullOrWhiteSpace(
                returnLocationMemoryLoadFailure))
        {
            AddDevDiagnostic(
                "MEM",
                $"Return-location Memory unavailable: " +
                $"{returnLocationMemoryLoadFailure}");
        }

        if (!string.IsNullOrWhiteSpace(
                rememberedLocationMemoryLoadFailure))
        {
            AddDevDiagnostic(
                "MEM",
                $"Remembered-location Memory unavailable: " +
                $"{rememberedLocationMemoryLoadFailure}");
        }

        if (!string.IsNullOrWhiteSpace(
                biologicalSweepMemoryLoadFailure))
        {
            AddDevDiagnostic(
                "MEM",
                $"Biological Sweep Memory unavailable: " +
                $"{biologicalSweepMemoryLoadFailure}");
        }

        CheckJournalDirectory();
        _journalTimer.Start();
    }

    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);

        _windowHandle = new WindowInteropHelper(this).Handle;

        EnableClickThrough();
    }

    protected override void OnClosed(EventArgs e)
    {
        // Operation CLEAN KILL:
        //
        // MainWindow owns ARGUS application lifetime.
        //
        // Auxiliary presentation windows are explicitly released here so
        // closing ARGUS means terminating ARGUS rather than merely hiding
        // its primary surface while a sidecar keeps the process alive.

        _journalTimer.Stop();

        LocationChanged -=
            MainWindow_LocationChanged;

        _isDevConsoleOpen =
            false;

        if (_devConsoleWindow is not null)
        {
            if (_devConsoleWindow.IsLoaded)
            {
                _devConsoleWindow.Close();
            }

            _devConsoleWindow =
                null;
        }

        if (_overlayControls is not null)
        {
            _overlayControls.Close();
            _overlayControls = null;
        }

        ShutdownNaturalExpression();
        ShutdownVoiceInput();

        if (_conversationInputOverlay is not null)
        {
            _conversationInputOverlay.MessageSubmitted -=
                ConversationInputOverlay_MessageSubmitted;

            _conversationInputOverlay.Close();
            _conversationInputOverlay = null;
        }

        // Composition Eye is a Mission Control-owned presentation sidecar.
        // Closing ARGUS closes the Eye.

        _compositionEye.Dispose();


        _speechOutput.Dispose();

        base.OnClosed(e);
    }

    private async void MainWindow_Loaded(
    object sender,
    RoutedEventArgs e)
    {
        _overlayControls = new OverlayControls
        {
            Owner = this
        };

        _conversationInputOverlay =
            new ConversationInputOverlay
            {
                Owner = this
            };

        _conversationInputOverlay.MessageSubmitted +=
            ConversationInputOverlay_MessageSubmitted;

        InitializeVoiceInput();
        InitializeNaturalExpression();

        PositionOverlayControls();
        _overlayControls.Show();

        JournalPathText.Visibility =
            PrototypeMode
                ? Visibility.Collapsed
                : Visibility.Visible;

        CommanderBriefingPanel.Visibility =
            PrototypeMode
                ? Visibility.Collapsed
                : Visibility.Visible;

        await RunStartupEyeSequenceAsync();
    }
    private async Task RunStartupEyeSequenceAsync()
    {
        // Operation TAKE THE SEAT:
        //
        // Mission Control starts the external Composition renderer.
        //
        // The Composition Eye owns its accepted one-shot boot choreography.
        // Mission Control owns only process lifecycle, placement, visibility,
        // and semantic presentation requests.

        try
        {
            await _compositionEye
                .StartAsync(
                    _windowHandle);


            PositionCompositionEye();


            _compositionEye.SetVisible(
                !_isConversationMode);


            AddDevDiagnostic(
                "EYE",
                "Composition renderer connected.");
        }
        catch (Exception exception)
        {
            AddDevDiagnostic(
                "EYE",
                $"Composition renderer failed to connect: {exception.Message}");
        }
    }


    public void ToggleConversationMode()
    {
        _isConversationMode =
            !_isConversationMode;


        if (
            _isConversationMode &&
            _isDevConsoleOpen)
        {
            _isDevConsoleOpen =
                false;


            LocationChanged -=
                MainWindow_LocationChanged;


            _devConsoleWindow?.Hide();
        }


        // -------------------------------------------------------------
        // ENTERING CONVERSATION
        //
        // Hide the external Eye before changing the WPF presentation.
        // -------------------------------------------------------------

        if (_isConversationMode)
        {
            _compositionEye.SetVisible(
                false);
        }


        // -------------------------------------------------------------
        // ESTABLISH THE FINAL WPF LAYOUT FIRST
        //
        // EyeAnchor screen coordinates are meaningful only after these
        // visibility changes have participated in layout.
        // -------------------------------------------------------------

        IdentityPlate.Visibility =
            _isConversationMode
                ? Visibility.Collapsed
                : Visibility.Visible;


        ConversationPanel.Visibility =
            _isConversationMode
                ? Visibility.Visible
                : Visibility.Collapsed;


        UpdateLayout();

        EyeAnchor.UpdateLayout();


        if (_isConversationMode)
        {
            AddInitialConversationOpening();


            ConversationPanel.UpdateLayout();


            PositionConversationInputOverlay();


            _conversationInputOverlay?.ShowInput();
        }
        else
        {
            _conversationInputOverlay?.HideInput();


            // ---------------------------------------------------------
            // RETURNING TO EYE
            //
            // Measure only AFTER Eye-mode layout is final, then reveal.
            //
            // This removes the stale chat-layout coordinate that
            // previously shifted NEW EYES downward until the window was
            // dragged.
            // ---------------------------------------------------------

            PositionCompositionEye();


            _compositionEye.SetVisible(
                true);
        }
    }


    public void ToggleDevConsole()
    {
        if (_isConversationMode)
        {
            return;
        }

        _isDevConsoleOpen =
            !_isDevConsoleOpen;

        if (_isDevConsoleOpen)
        {
            DevConsoleWindow devConsole =
                EnsureDevConsoleWindow();

            PositionDevConsoleWindow();

            LocationChanged -=
                MainWindow_LocationChanged;

            LocationChanged +=
                MainWindow_LocationChanged;

            devConsole.Show();
        }
        else
        {
            LocationChanged -=
                MainWindow_LocationChanged;

            _devConsoleWindow?.Hide();
        }
    }

    public bool ToggleDevelopmentVoice()
    {
        _speechOutput.IsEnabled =
            !_speechOutput.IsEnabled;

        AddDevDiagnostic(
            "VOICE",
            _speechOutput.IsEnabled
                ? "Development voice enabled."
                : "Development voice disabled.");

        return _speechOutput.IsEnabled;
    }

    private DevConsoleWindow EnsureDevConsoleWindow()
    {
        if (_devConsoleWindow is not null)
        {
            return _devConsoleWindow;
        }

        _devConsoleWindow =
            new DevConsoleWindow();

        if (IsLoaded)
        {
            _devConsoleWindow.Owner =
                this;
        }

        return _devConsoleWindow;
    }

    private void PositionDevConsoleWindow()
    {
        if (_devConsoleWindow is null)
        {
            return;
        }

        Rect workArea =
            SystemParameters.WorkArea;

        Point mainShellTopRight =
     MainShell.TranslatePoint(
         new Point(
             MainShell.ActualWidth,
             0.0),
         this);

        double mainShellRight =
            Left +
            mainShellTopRight.X;

        double availableWidthToRight =
            workArea.Right -
            mainShellRight -
            DevConsoleGap;

        double targetWidth =
            Math.Min(
                DevConsolePreferredWidth,
                Math.Max(
                    DevConsoleMinimumWidth,
                    availableWidthToRight));

        double targetHeight =
            ActualHeight > 0.0
                ? ActualHeight
                : Height;

        double targetLeft =
            mainShellRight +
            DevConsoleGap;

        double targetTop =
            Top;

        targetLeft =
            Math.Max(
                workArea.Left,
                Math.Min(
                    targetLeft,
                    workArea.Right -
                    targetWidth));

        targetTop =
            Math.Max(
                workArea.Top,
                Math.Min(
                    targetTop,
                    workArea.Bottom -
                    targetHeight));

        _devConsoleWindow.Width =
            targetWidth;

        _devConsoleWindow.Height =
            targetHeight;

        _devConsoleWindow.Left =
            targetLeft;

        _devConsoleWindow.Top =
            targetTop;
    }

    private void MainWindow_LocationChanged(
        object? sender,
        EventArgs e)
    {
        if (_isDevConsoleOpen)
        {
            PositionDevConsoleWindow();
        }
    }

    public void AddDevDiagnostic(
    string category,
    string message)
    {
        DateTimeOffset timestamp =
            DateTimeOffset.Now;

        AppendDevDiagnosticLog(
            timestamp,
            category,
            message);

        DevConsoleWindow devConsole =
            EnsureDevConsoleWindow();

        devConsole.AddDiagnostic(
            timestamp,
            category,
            message);
    }

    private static void AppendDevDiagnosticLog(
    DateTimeOffset timestamp,
    string category,
    string message)
    {
        try
        {
            string? directory =
                System.IO.Path.GetDirectoryName(
                    DevDiagnosticLogPath);

            if (string.IsNullOrWhiteSpace(
                    directory))
            {
                return;
            }

            System.IO.Directory.CreateDirectory(
                directory);

            string line =
                $"{timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} | " +
                $"{category,-6} | " +
                $"{message}" +
                System.Environment.NewLine;

            System.IO.File.AppendAllText(
                DevDiagnosticLogPath,
                line);
        }
        catch (System.IO.IOException exception)
        {
            System.Diagnostics.Debug.WriteLine(
                $"ARGUS developer diagnostic log unavailable: {exception.Message}");
        }
        catch (UnauthorizedAccessException exception)
        {
            System.Diagnostics.Debug.WriteLine(
                $"ARGUS developer diagnostic log unavailable: {exception.Message}");
        }
    }
    public void ClearDevDiagnostics()
    {
        _devConsoleWindow?.ClearDiagnostics();
    }
    private void AddInitialConversationOpening()
    {
        if (_hasOpenedConversation)
        {
            return;
        }

        _hasOpenedConversation = true;

        string openingLine =
            ConversationOpeningLines[
                Random.Shared.Next(
                    ConversationOpeningLines.Length)];

        AddConversationMessage(
            speaker: "ARGUS",
            text: openingLine,
            speakerBrush: "#6EEBFF");
    }

    private void ConversationInputOverlay_MessageSubmitted(
    object? sender,
    string commanderText)
    {
        AddConversationMessage(
            speaker: "CMDR",
            text: commanderText,
            speakerBrush: "#8CA3B5");

        CognitivePipelineResult cognitiveResult;

        try
        {
            // Mission Control supplies available application-lifetime
            // capabilities and authoritative current State.
            //
            // It does NOT decide which capability the Commander meant.
            //
            // Core Cognition owns semantic routing.
            DateTimeOffset requestAtUtc =
                DateTimeOffset.UtcNow;


            // Request-time Status is factual evidence available to Core
            // independently of any particular Memory capability.
            //
            // Mission Control acquires the snapshot and freshness only.
            // It does not decide whether the evidence establishes Safety,
            // Memory meaning, or any other cognitive conclusion.
            EliteStatus? currentStatus =
                _eliteStatusReader.ReadCurrent();

            EliteStatusFreshnessContext statusFreshness =
                _eliteStatusFreshnessResolver.Resolve(
                    currentStatus,
                    requestAtUtc);


            LocationMemoryRequestResources?
                locationMemoryResources =
                    null;


            if (
                _returnLocationMemory is not null ||
                _rememberedLocationMemory is not null
            )
            {
                locationMemoryResources =
                    new LocationMemoryRequestResources(
                        ReturnLocationMemory:
                            _returnLocationMemory,
                        RememberedLocationMemory:
                            _rememberedLocationMemory,
                        Status:
                            currentStatus,
                        StatusFreshness:
                            statusFreshness,
                        RequestAtUtc:
                            requestAtUtc);
            }


            BiologicalSweepRequestResources?
                biologicalSweepResources =
                    _biologicalSweepMemory is null
                        ? null
                        : new BiologicalSweepRequestResources(
                            _biologicalSweepMemory,
                            requestAtUtc);


            cognitiveResult =
                _cognitivePipeline
                    .ProcessWithInformationKnowledgeAndMemoryResources(
                        commanderText,
                        _briefingService.State,
                        _briefingService.UnsoldBiologicalHoldings,
                        locationMemoryResources,
                        biologicalSweepResources,
                            biologicalSurvey:
                                _briefingService.BiologicalSurvey,
                            systemPositions:
                                _briefingService.SystemPositions,
                            bodyEnvironment:
                                _briefingService.BodyEnvironment,
                            requestStatus:
                                currentStatus,
                            requestStatusFreshness:
                                statusFreshness);
        }
        catch (Exception exception)
            when (
                exception is System.IO.IOException ||
                exception is UnauthorizedAccessException)
        {
            // The concrete durable Memory owner has already rolled semantic Memory
            // back if persistence failed.
            //
            // Presentation records the operational failure but must not claim
            // the Commander request was durably remembered.
            AddDevDiagnostic(
                "MEM",
                $"Durable Memory persistence failed: " +
                $"{exception.Message}");

            return;
        }

        // Cognition owns whether Commander language was understood and
        // whether communication was produced.
        //
        // Null communication is valid handled silence. Mission Control must
        // not reinterpret that silence as "I don't understand that yet."
        if (!string.IsNullOrWhiteSpace(
                cognitiveResult.Communication))
        {
            string authoritativeCommunication =
                cognitiveResult.Communication!;

            AddConversationMessage(
                speaker: "ARGUS",
                text: authoritativeCommunication,
                speakerBrush: "#6EEBFF");

            // VOICE-00B1:
            //
            // Commander-facing output above is already the
            // authoritative deterministic ARGUS Communication.
            //
            // The model receives a copy only for shadow diagnostic
            // observation. It cannot replace this response.
            ObserveNaturalExpression(
                authoritativeCommunication,
                cognitiveResult.ExpressionEligibility);
        }
    }

    private void AddConversationMessage(
    string speaker,
    string text,
    string speakerBrush)
    {
        bool shouldAutoScroll =
            ConversationScrollViewer.ScrollableHeight -
            ConversationScrollViewer.VerticalOffset <
            24;

        var messageRow = new Grid
        {
            Margin = new Thickness(
                0,
                2,
                0,
                2)
        };

        messageRow.ColumnDefinitions.Add(
            new ColumnDefinition
            {
                Width = new GridLength(58)
            });

        messageRow.ColumnDefinitions.Add(
            new ColumnDefinition
            {
                Width = new GridLength(
                    1,
                    GridUnitType.Star)
            });

        var speakerText = new TextBlock
        {
            Text = $"{speaker} >",
            Foreground =
                new System.Windows.Media.BrushConverter()
                    .ConvertFromString(speakerBrush)
                    as System.Windows.Media.Brush
                ?? System.Windows.Media.Brushes.White,

            FontFamily =
                new System.Windows.Media.FontFamily(
                    "Consolas"),

            FontSize = 11,
            FontWeight = FontWeights.SemiBold,
            VerticalAlignment = VerticalAlignment.Top
        };

        var messageText = new TextBlock
        {
            Text = text,
            Foreground =
                new System.Windows.Media.BrushConverter()
                    .ConvertFromString("#E8F4FA")
                    as System.Windows.Media.Brush
                ?? System.Windows.Media.Brushes.White,

            FontFamily =
                new System.Windows.Media.FontFamily(
                    "Consolas"),

            FontSize = 12,
            TextWrapping = TextWrapping.Wrap
        };

        Grid.SetColumn(
            speakerText,
            0);

        Grid.SetColumn(
            messageText,
            1);

        messageRow.Children.Add(
            speakerText);

        messageRow.Children.Add(
            messageText);

        ConversationHistory.Children.Add(
            messageRow);

        if (shouldAutoScroll)
        {
            Dispatcher.BeginInvoke(
                ConversationScrollViewer.ScrollToEnd,
                DispatcherPriority.Background);
        }
    }
    private void PositionCompositionEye()
    {
        if (
            !IsLoaded ||
            EyeAnchor.ActualWidth <= 0.0 ||
            EyeAnchor.ActualHeight <= 0.0)
        {
            return;
        }


        Point topLeft =
            EyeAnchor.PointToScreen(
                new Point(
                    0.0,
                    0.0));


        Point bottomRight =
            EyeAnchor.PointToScreen(
                new Point(
                    EyeAnchor.ActualWidth,
                    EyeAnchor.ActualHeight));


        int x =
            (int)Math.Round(
                topLeft.X);


        int y =
            (int)Math.Round(
                topLeft.Y);


        int width =
            Math.Max(
                1,
                (int)Math.Round(
                    bottomRight.X -
                    topLeft.X));


        int height =
            Math.Max(
                1,
                (int)Math.Round(
                    bottomRight.Y -
                    topLeft.Y));


        _compositionEye.SetBounds(
            x,
            y,
            width,
            height);
    }

    private void PositionOverlayControls()
    {
        if (_overlayControls is null)
        {
            return;
        }

        const double rightInset = 15;
        const double topInset = 12.5;

        _overlayControls.Left =
            Left +
            ActualWidth -
            _overlayControls.Width -
            rightInset;

        _overlayControls.Top =
            Top + topInset;
    }

    private void PositionConversationInputOverlay()
    {
        if (_conversationInputOverlay is null ||
            !ConversationPanel.IsVisible)
        {
            return;
        }

        Point panelBottomLeft =
            ConversationPanel.TranslatePoint(
                new Point(
                    0,
                    ConversationPanel.ActualHeight),
                this);

        _conversationInputOverlay.Left =
            Left +
            panelBottomLeft.X +
            (
                ConversationPanel.ActualWidth -
                _conversationInputOverlay.Width
            ) / 2;

        _conversationInputOverlay.Top =
     Top +
     panelBottomLeft.Y -
     _conversationInputOverlay.Height +
     15;
    }

    private void EnableClickThrough()
    {
        var currentStyle = GetWindowLongPtr64(
            _windowHandle,
            GwlExStyle).ToInt64();

        currentStyle |= WsExTransparent;
        currentStyle |= WsExNoActivate;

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

    private void ObserveSystemScopedReturnLocationLifecycle(
        CommanderState currentState,
        IReadOnlyList<Observation> observations)
    {
        if (_returnLocationMemory is null)
        {
            return;
        }


        ReturnLocationOpenLoop? openLoop =
            _returnLocationMemory.Current;


        if (
            openLoop is null ||
            openLoop.IsResolved
        )
        {
            return;
        }


        // CurrentBodyId still has an accepted lifecycle evidence debt.
        //
        // This first live FM-048 slice therefore observes only
        // system-scoped unfinished return business.
        //
        // Stable SystemAddress is sufficient for that capability.
        if (openLoop.IsBodyScoped)
        {
            return;
        }


        // FM-048 requires later authoritative evidence.
        //
        // Use fresh process-local FSDJump Observation time rather than
        // DateTimeOffset.UtcNow so historical reconstruction cannot
        // masquerade as a newly observed departure or return.
        Observation? systemObservation =
            observations
                .Where(
                    observation =>
                        string.Equals(
                            observation.EventName,
                            "FSDJump",
                            StringComparison.Ordinal))
                .OrderByDescending(
                    observation =>
                        observation.Timestamp)
                .FirstOrDefault();


        if (systemObservation is null)
        {
            return;
        }


        try
        {
            ReturnLocationMemoryTransition transition =
                _returnLocationMemory.Observe(
                    currentState,
                    systemObservation.Timestamp);


            if (
                transition ==
                ReturnLocationMemoryTransition.None
            )
            {
                return;
            }


            string observedSystem =
                currentState.CurrentSystemAddress.HasValue
                    ? currentState
                        .CurrentSystemAddress
                        .Value
                        .ToString()
                    : CommanderBriefing.Unknown;


            AddDevDiagnostic(
                "MEM",
                $"ReturnLocation={transition} | " +
                $"Target={openLoop.SystemAddress} | " +
                $"Observed={observedSystem} | " +
                $"Evidence=FSDJump");
        }
        catch (Exception exception)
            when (
                exception is System.IO.IOException ||
                exception is UnauthorizedAccessException)
        {
            // DurableReturnLocationMemory already restores its previous
            // semantic state when persistence fails.
            //
            // Presentation may report the failure, but must not pretend
            // the lifecycle transition succeeded.
            AddDevDiagnostic(
                "MEM",
                $"Return-location lifecycle persistence failed: " +
                $"{exception.Message}");
        }
    }

    private void CheckJournalDirectory()
    {
        JournalPathText.Text =
            "All systems Nominal";

        if (!_journalLocator.JournalDirectoryExists())
        {
            StatusText.Text =
                "Elite Dangerous journal directory not found.";

            return;
        }

        StatusText.Text =
            "Autonomous Reconnaissance Guidance Utility System";


        // Operation CODEX IV:
        //
        // Recover available body-level survey history exactly once per ARGUS
        // process.
        //
        // This does not reconstruct CommanderState and does not run every
        // two-second polling cycle.
        //
        // Subsequent live/bounded Build calls continue feeding overlapping
        // survey evidence safely through CODEX III freshness rules.

        if (!_biologicalSurveyHistoryRecovered)
        {
            IReadOnlyList<string> surveyHistory =
                _journalHistoryReader
                    .ReadAllHistory();

            _briefingService
    .RecoverBiologicalSurvey(
        surveyHistory);

            _briefingService
                .RecoverBodyEnvironment(
                    surveyHistory);

            _briefingService
                .RecoverSystemSurvey(
                    surveyHistory);

            _briefingService
                .RecoverSystemPositions(
                    surveyHistory);

            _briefingService
                .RecoverShipJumpCapability(
                    surveyHistory);
            _briefingService
                .RecoverHistoricalTraversals(
                    surveyHistory);
            _briefingService
                .RecoverOrganicSales(
                    surveyHistory);
            _briefingService
                .RecoverUnsoldBiologicalHoldings(
                    surveyHistory);

            _biologicalSurveyHistoryRecovered =
                true;
        }


        CommanderState previousState =
            _briefingService.State;

        IReadOnlyList<string> newJournalLines =
            _journalObservationReader.ReadNewLines();

        EliteStatus? currentEliteStatus =
_eliteStatusReader.ReadCurrent();

        IReadOnlyList<string> journalLines =
            _journalHistoryReader
                .ReadHistoryThroughLatestOrganicEvent();

        var currentBriefing =
            _briefingService.Build(
                journalLines);

        CaptureBiologicalSweepCandidates();

        CommanderState currentState =
            _briefingService.State;

        // Operation CURRENT BODY BIOLOGY:
        //
        // Project ARGUS-owned Understanding into the developer console.
        // This is diagnostic presentation only and must not affect
        // State, Knowledge, Judgement or communication.

        DiagnoseCurrentBodyBiology(
            currentState);

        var observations =
            new List<Observation>();

        foreach (string journalLine in newJournalLines)
        {
            Observation? observation =
                _journalPerception.Perceive(
                    journalLine);

            if (observation is not null)
            {
                observations.Add(
                    observation);
            }
        }
        // FM-048:
        //
        // Fresh process-local FSDJump evidence proves that current
        // system identity has just been authoritatively re-established.
        //
        // Mission Control supplies that live evidence and the resulting
        // authoritative CommanderState to the existing durable Memory owner.
        //
        // Core alone decides whether the evidence means:
        // - no transition;
        // - departure / arm;
        // - return / resolution.
        ObserveSystemScopedReturnLocationLifecycle(
            currentState,
            observations);

        IReadOnlyList<BiologicalSurveyUpdateUnderstanding>
            biologicalSurveyUpdates =
                DiagnoseFreshBiologicalSurvey(
                    observations);


        DiagnoseFreshDssBiologicalOpportunity(
            biologicalSurveyUpdates);


        ConfirmedBiologicalSpeciesValueUnderstanding?
            confirmedSpeciesValue =
                DiagnoseFreshConfirmedBiologicalSpeciesValue(
                    observations);


        IReadOnlyList<DssEfficiencyStreakContext>
            dssEfficiencyUpdates =
                DiagnoseFreshDssEfficiency(
                    observations);

        // FM-036:
        //
        // Fresh non-body FSS signal evidence is understood by Core,
        // exposed for diagnostics, and passed into autonomous Judgement.
        // Recognition alone still does not claim communication.
        IReadOnlyList<FssSignalUnderstanding>
            fssSignalUpdates =
                DiagnoseFreshFssSignals(
                    observations);

        IReadOnlyList<SystemBiologicalSurveyUnderstanding>
            systemBiologicalSurveyUpdates =
                _systemBiologicalSurveyResolver.Resolve(
                    observations,
                    _briefingService.SystemSurvey,
                    _briefingService.BiologicalSurvey);


        DiagnoseSystemBiologicalSurvey(
            systemBiologicalSurveyUpdates);

        if (_previousEliteStatus is not null &&
     currentEliteStatus is not null)
        {
            Observation? selectedWeaponObservation =
                _statusPerception.PerceiveSelectedWeaponChange(
                    _previousEliteStatus,
                    currentEliteStatus);

            if (selectedWeaponObservation is not null)
            {
                observations.Add(
                    selectedWeaponObservation);
            }
        }

        ThermalConditionContext? thermalContext;

        DateTimeOffset statusContextTime =
            DateTimeOffset.UtcNow;

        if (currentEliteStatus is not null)
        {
            Observation? lowFuelObservation =
                _statusPerception.PerceiveLowFuelWarning(
                    _previousEliteStatus,
                    currentEliteStatus);

            if (lowFuelObservation is not null)
            {
                observations.Add(
                    lowFuelObservation);
            }

            Observation? overHeatingObservation =
                _statusPerception.PerceiveOverHeatingStart(
                    _previousEliteStatus,
                    currentEliteStatus);

            if (overHeatingObservation is not null)
            {
                observations.Add(
                    overHeatingObservation);
            }

            thermalContext =
                _thermalConditionContextResolver.Resolve(
                    overHeatingActive:
                        currentEliteStatus.OverHeatingActive,
                    now:
                        statusContextTime);
        }
        else
        {
            thermalContext =
                _thermalConditionContextResolver.Resolve(
                    overHeatingActive: (bool?)null,
                    now:
                        statusContextTime);
        }
        CommanderActivity previousStatusActivity =
    _previousEliteStatus is not null
        ? _activityInterpreter.Interpret(
            _previousEliteStatus)
        : CommanderActivity.Unknown;


        // Operation CODEX VII / RANGE:
        //
        // The fresh journal observations and the adjacent live Status
        // snapshots are supplied together before _previousEliteStatus moves
        // forward.
        //
        // Historical journal reconstruction is deliberately not used to
        // manufacture a surface coordinate anchor.

        ExobiologySeparationContext separationContext =
            _exobiologySeparationResolver.Resolve(
                observations,
                currentState,
                _previousEliteStatus,
                currentEliteStatus);


        if (
            separationContext.TrackingStarted &&
            separationContext.RequiredDistanceMeters
                is int requiredDistance
        )
        {
            AddDevDiagnostic(
                "BIO",
                $"{separationContext.Genus} | " +
                $"sample {separationContext.CompletedSamples}/3 | " +
                $"separation tracking started | " +
                $"required={requiredDistance} m");
        }


        if (
            separationContext.BecameReady &&
            separationContext.SeparationDistanceMeters
                is double separationDistance &&
            separationContext.RequiredDistanceMeters
                is int readyDistance
        )
        {
            AddDevDiagnostic(
                "BIO",
                $"{separationContext.Genus} | " +
                $"genetic separation reached | " +
                $"{separationDistance:F0} m / {readyDistance} m");
        }


        if (currentEliteStatus is not null)
        {
            _previousEliteStatus =
                currentEliteStatus;
        }

        CommanderActivity observedActivity =
CommanderActivity.Unknown;

        foreach (Observation observation in observations)
        {
            CommanderActivity interpretedActivity =
                _activityInterpreter.Interpret(
                    observation);

            if (interpretedActivity !=
                CommanderActivity.Unknown)
            {
                observedActivity =
                    interpretedActivity;
            }
        }
        if (observedActivity ==
        CommanderActivity.Unknown &&
    previousStatusActivity !=
        CommanderActivity.Unknown)
        {
            observedActivity =
                previousStatusActivity;
        }

        ContextResolution context =
            _contextResolver.Resolve(
    previousState,
    observations,
    currentState,
     observedActivity);

        if (context.Situation is SituationType situation)
        {
            AddDevDiagnostic(
    "CTX",
    $"{situation} | Activity={context.RelevantActivity}");
            JudgementResult judgement =
_judgementEngine.Evaluate(
    context);

            AddDevDiagnostic(
                "JUDGE",
                $"{judgement.Outcome} | Communicate={judgement.ShouldCommunicate}");
        }
        AutonomousAttentionResolution autonomousAttention =
      _autonomousAttentionResolver.Resolve(
          observations,
          lowFuelActive:
              currentEliteStatus is null
                  ? null
                  : currentEliteStatus.LowFuelWarningActive,
          overHeatingActive:
              currentEliteStatus is null
                  ? null
                  : currentEliteStatus.OverHeatingActive,
          thermalContext:
              thermalContext);


        CommanderAvailability commanderAvailability =
            _commanderAvailabilityResolver.Resolve(
                context.RelevantActivity);


        AutonomousJudgementContext?
    pendingBiologicalCuriosity =
        _biologicalCuriosityRestraint
            .ResolvePending(
                commanderAvailability);


        AutonomousJudgementContext? autonomousContext =
            _autonomousJudgementContextResolver.Resolve(
                autonomousAttention,
                confirmedSpeciesValue,
                biologicalSurveyUpdates,
                systemBiologicalSurveyUpdates,
                fssSignalUpdates,
                dssEfficiencyUpdates,
                commanderAvailability,
                _cognitivePipeline.CurrentObjective,
                pendingBiologicalCuriosity);


        if (autonomousContext is not null)
        {
            JudgementResult autonomousJudgement =
                _judgementEngine.Evaluate(
                    autonomousContext);
            autonomousJudgement =
                _biologicalCuriosityRestraint.Apply(
                    autonomousContext,
                    autonomousJudgement);


            _autonomousJudgementContextResolver
                .RecordBiologicalSurveyAcknowledgement(
                    biologicalSurveyUpdates,
                    systemBiologicalSurveyUpdates,
                    autonomousContext,
                    autonomousJudgement);


            string? autonomousExpression =
                _autonomousJudgementExpression.Express(
                    autonomousContext,
                    autonomousJudgement);


            AddDevDiagnostic(
                "AUTO",
                $"{autonomousContext.Attention} | " +
                $"Reason={autonomousContext.AttentionReason} | " +
                $"Significance={autonomousContext.Significance} | " +
                $"Activity={context.RelevantActivity} | " +
                $"Availability={autonomousContext.Availability} | " +
                $"{autonomousJudgement.Outcome} | " +
                $"Behaviour={autonomousJudgement.Behaviour} | " +
                $"Communicate={autonomousJudgement.ShouldCommunicate} | " +
                $"Immediate={autonomousJudgement.RequiresImmediateAttention}");


            if (!string.IsNullOrWhiteSpace(
                    autonomousExpression))
            {
                AddDevDiagnostic(
                    "EXPR",
                    autonomousExpression);


                // Development Voice receives only text whose meaning
                // has already been established by ARGUS Cognition
                // and accepted by Judgement.
                //
                // "Requested" deliberately does not claim that an
                // external audio device successfully rendered it.

                AddDevDiagnostic(
                    "VOICE",
                    $"Requested | {autonomousExpression}");


                _speechOutput.Speak(
                    autonomousExpression);
            }
        }

        PresentExobiologyProgress(
            observations,
            currentState,
            statusContextTime);

        var mergedBriefing =
            MergeBriefings(
                _lastBriefing,
                currentBriefing);

        _lastBriefing =
            mergedBriefing;

        CommanderBriefingPanel.Briefing =
            mergedBriefing;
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
                current.Progress)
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
