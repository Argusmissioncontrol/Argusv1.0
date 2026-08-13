using System.IO;
using System.IO.Pipes;
using System.Runtime.InteropServices;
using System.Text.Json;
using Argus_EyePrototype.Rendering;
using Argus.MissionControl.Presentation;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Windows.Graphics;

namespace Argus_EyePrototype;

// =============================================================================
// OPERATION NEW EYES III - TAKE THE SEAT
//
// Composition Eye production sidecar.
//
// Mission Control owns:
//     lifecycle
//     semantic presentation requests
//     conversation mode
//     authoritative state
//
// This process owns:
//     rendering
//     compositor animation
//     its borderless visual surface
//
// It deliberately does not read Elite telemetry.
// =============================================================================

public sealed partial class MainWindow :
    Window
{
    private const int DefaultEyeSize =
        316;


    private const int GwlExStyle =
        -20;


    private const long WsExTransparent =
        0x00000020L;

    private const long WsExToolWindow =
        0x00000080L;

    private const long WsExNoActivate =
        0x08000000L;


    private const uint SwpNoMove =
        0x0002;

    private const uint SwpNoSize =
        0x0001;

    private const uint SwpNoZOrder =
        0x0004;

    private const uint SwpFrameChanged =
        0x0020;


    private readonly string? _pipeName;


    private readonly DispatcherQueue _dispatcherQueue;


    private readonly CancellationTokenSource _pipeCancellation =
        new();


    private readonly List<VisualRequest> _pendingVisualRequests =
        [];


    private CompositionEyeRenderer? _eye;


    private double? _pendingRetainedProgress;

    private bool _pendingRetainedProgressDormant;


    private bool _eyeReady;


    public MainWindow(
        string? pipeName)
    {
        _pipeName =
            pipeName;


        _dispatcherQueue =
            DispatcherQueue
                .GetForCurrentThread();


        InitializeComponent();


        Closed +=
            (_, _) =>
            {
                _pipeCancellation.Cancel();
            };
    }


    public void ConfigureOverlayWindow()
    {
        // Start life hidden.
        //
        // Mission Control owns placement and reveal. This prevents the
        // Composition surface from briefly materialising at a Windows-chosen
        // location before the real EyeAnchor bounds arrive.

        AppWindow.Hide();


        AppWindow.SetPresenter(
            AppWindowPresenterKind.Default);


        if (
            AppWindow.Presenter
            is not OverlappedPresenter presenter)
        {
            throw new InvalidOperationException(
                "ARGUS Eye could not obtain an OverlappedPresenter.");
        }


        presenter.SetBorderAndTitleBar(
            false,
            false);


        presenter.IsResizable =
            false;

        presenter.IsMaximizable =
            false;

        presenter.IsMinimizable =
            false;

        presenter.IsAlwaysOnTop =
            true;


        AppWindow.Resize(
            new SizeInt32(
                DefaultEyeSize,
                DefaultEyeSize));


        EnablePresentationWindowStyles();
    }


    public void StartPresentationBridge()
    {
        if (
            string.IsNullOrWhiteSpace(
                _pipeName))
        {
            return;
        }


        _ =
            RunPresentationBridgeAsync(
                _pipeName,
                _pipeCancellation.Token);
    }


    private async void EyeHost_Loaded(
        object sender,
        RoutedEventArgs e)
    {
        if (_eye is not null)
        {
            return;
        }


        _eye =
            new CompositionEyeRenderer(
                EyeHost);


        // Production boot is one-shot.
        //
        // There is no prototype replay loop here.

        await _eye
            .PlayBootSequenceAsync();


        _eyeReady =
            true;

        foreach (
            string argument
            in System.Environment.GetCommandLineArgs())
        {
            if (
                string.Equals(
                    argument,
                    "--field-guide-preview",
                    System.StringComparison.OrdinalIgnoreCase))
            {
                Title =
                    "ARGUS FIELD GUIDE // STARTING";

                await _eye
                    .PlayFieldGuideCataloguePreviewAsync(
                        status =>
                        {
                            Title =
                                $"ARGUS FIELD GUIDE // {status}";
                        });

                Title =
                    "ARGUS FIELD GUIDE // COMPLETE";

                break;
            }
        }


        if (
            _pendingRetainedProgress
            is double retained)
        {
            _eye.SetRetainedBiologicalProgress(
                retained,
                _pendingRetainedProgressDormant);
        }


        foreach (
            VisualRequest request
            in _pendingVisualRequests)
        {
            _eye.Apply(
                request);
        }


        _pendingVisualRequests.Clear();
    }


    private async Task RunPresentationBridgeAsync(
        string pipeName,
        CancellationToken cancellationToken)
    {
        try
        {
            using var pipe =
                new NamedPipeClientStream(
                    ".",
                    pipeName,
                    PipeDirection.In,
                    PipeOptions.Asynchronous);


            using var timeout =
                CancellationTokenSource
                    .CreateLinkedTokenSource(
                        cancellationToken);


            timeout.CancelAfter(
                TimeSpan.FromSeconds(
                    20));


            await pipe
                .ConnectAsync(
                    timeout.Token);


            using var reader =
                new StreamReader(
                    pipe);


            while (
                !cancellationToken
                    .IsCancellationRequested)
            {
                string? line =
                    await reader
                        .ReadLineAsync(
                            cancellationToken);


                if (line is null)
                {
                    // Mission Control closed its end of the presentation
                    // channel.
                    //
                    // The Eye is a Mission Control-owned sidecar and has no
                    // independent lifetime.

                    if (
                        !cancellationToken
                            .IsCancellationRequested)
                    {
                        _dispatcherQueue.TryEnqueue(
                            Close);
                    }


                    return;
                }


                EyeWireMessage? message;

                try
                {
                    message =
                        JsonSerializer
                            .Deserialize<EyeWireMessage>(
                                line);
                }
                catch (
                    JsonException)
                {
                    continue;
                }


                if (message is null)
                {
                    continue;
                }


                _dispatcherQueue.TryEnqueue(
                    () =>
                    {
                        HandlePresentationMessage(
                            message);
                    });
            }
        }
        catch (
            OperationCanceledException)
        {
            // Normal during shutdown.
        }
        catch (
            IOException)
        {
            // Mission Control disappeared.
            //
            // The renderer has no reason to survive without its owner.

            _dispatcherQueue.TryEnqueue(
                Close);
        }
    }


    private void HandlePresentationMessage(
        EyeWireMessage message)
    {
        switch (message.Command)
        {
            case EyeWireCommand.Bounds:
                AppWindow.MoveAndResize(
                    new RectInt32(
                        message.X,
                        message.Y,
                        Math.Max(
                            1,
                            message.Width),
                        Math.Max(
                            1,
                            message.Height)));

                return;


            case EyeWireCommand.Visibility:
                SetNativeVisibility(
                    message.Visible);

                return;


            case EyeWireCommand.RetainedBiologicalProgress:
            {
                double retained =
                    Math.Clamp(
                        message.Progress,
                        0.0,
                        1.0);


                _pendingRetainedProgress =
                    retained;

                _pendingRetainedProgressDormant =
                    message.Dormant;


                if (
                    _eyeReady &&
                    _eye is not null)
                {
                    _eye.SetRetainedBiologicalProgress(
                        retained,
                        message.Dormant);
                }


                return;
            }


            case EyeWireCommand.VisualRequest:
            {
                var request =
                    new VisualRequest(
                        message.Intent,
                        message.Importance,
                        message.Progress,
                        message.Symbol);


                if (
                    !_eyeReady ||
                    _eye is null)
                {
                    _pendingVisualRequests.Add(
                        request);

                    return;
                }


                _eye.Apply(
                    request);

                return;
            }


            case EyeWireCommand.Shutdown:
                Close();

                return;
        }
    }


    private void SetNativeVisibility(
        bool visible)
    {
        if (visible)
        {
            // Reveal without activating or stealing focus from Elite /
            // Mission Control.

            AppWindow.Show(
                activateWindow:
                    false);
        }
        else
        {
            AppWindow.Hide();
        }
    }


    private void EnablePresentationWindowStyles()
    {
        IntPtr windowHandle =
            WinRT.Interop.WindowNative
                .GetWindowHandle(
                    this);


        long currentStyle =
            GetWindowLongPtrCompat(
                windowHandle,
                GwlExStyle)
            .ToInt64();


        currentStyle |=
            WsExTransparent;

        currentStyle |=
            WsExToolWindow;

        currentStyle |=
            WsExNoActivate;


        SetWindowLongPtrCompat(
            windowHandle,
            GwlExStyle,
            new IntPtr(
                currentStyle));


        SetWindowPos(
            windowHandle,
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


    private static IntPtr GetWindowLongPtrCompat(
        IntPtr windowHandle,
        int index)
    {
        return IntPtr.Size ==
            8
                ? GetWindowLongPtr64(
                    windowHandle,
                    index)
                : new IntPtr(
                    GetWindowLong32(
                        windowHandle,
                        index));
    }


    private static IntPtr SetWindowLongPtrCompat(
        IntPtr windowHandle,
        int index,
        IntPtr newStyle)
    {
        return IntPtr.Size ==
            8
                ? SetWindowLongPtr64(
                    windowHandle,
                    index,
                    newStyle)
                : new IntPtr(
                    SetWindowLong32(
                        windowHandle,
                        index,
                        newStyle.ToInt32()));
    }


    [DllImport(
        "user32.dll",
        EntryPoint = "GetWindowLongW")]
    private static extern int GetWindowLong32(
        IntPtr windowHandle,
        int index);


    [DllImport(
        "user32.dll",
        EntryPoint = "SetWindowLongW")]
    private static extern int SetWindowLong32(
        IntPtr windowHandle,
        int index,
        int newStyle);


    [DllImport(
        "user32.dll",
        EntryPoint = "GetWindowLongPtrW")]
    private static extern IntPtr GetWindowLongPtr64(
        IntPtr windowHandle,
        int index);


    [DllImport(
        "user32.dll",
        EntryPoint = "SetWindowLongPtrW")]
    private static extern IntPtr SetWindowLongPtr64(
        IntPtr windowHandle,
        int index,
        IntPtr newStyle);


    [DllImport(
        "user32.dll")]
    private static extern bool SetWindowPos(
        IntPtr windowHandle,
        IntPtr insertAfter,
        int x,
        int y,
        int width,
        int height,
        uint flags);

}
