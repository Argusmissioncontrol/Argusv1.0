using System.IO;
using System.IO.Pipes;
using System.Runtime.InteropServices;
using System.Text.Json;
using Argus_EyePrototype.Rendering;
using Argus.MissionControl.Presentation;
using Microsoft.UI.Dispatching;
using WinRT;
using Windows.UI.Composition;
using Windows.UI.Composition.Desktop;
namespace Argus_EyePrototype;


// =============================================================================
// OPERATION NEW EYES III-F
// PRODUCTION CONTENT ISLAND HOST
//
// Mission Control owns:
//     process lifecycle
//     screen placement
//     visibility
//     semantic presentation requests
//     authoritative ARGUS state
//
// This sidecar owns:
//     native transparent presentation shell
//     Microsoft.UI.Composition renderer
//     compositor animation
//
// It owns no Elite telemetry, State, Context, Judgement, or Expression.
// =============================================================================

internal sealed class DirectNativeEyeHost
{
    private const string WindowClassName =
        "ARGUS.DirectNativeEyeHost";


    private const int DefaultEyeSize =
        316;


    private const uint WsPopup =
        0x80000000;


    private const uint WsExTransparent =
        0x00000020;

    private const uint WsExToolWindow =
        0x00000080;

    private const uint WsExLayered =
        0x00080000;

    private const uint WsExNoActivate =
        0x08000000;


    private const uint LwaAlpha =
        0x00000002;


    private const uint WmDestroy =
        0x0002;

    private const uint WmClose =
        0x0010;

    private const uint WmEraseBackground =
        0x0014;


    private const int SwHide =
        0;

    private const int SwShowNoActivate =
        4;


    private const uint SwpNoZOrder =
        0x0004;

    private const uint SwpNoActivate =
        0x0010;


    private static readonly WindowProcedure WindowProcedureInstance =
        WindowProcedureRouter;


    private readonly string _pipeName;

    private readonly IntPtr _ownerWindowHandle;


    private readonly CancellationTokenSource _pipeCancellation =
        new();


    private readonly List<VisualRequest> _pendingVisualRequests =
        [];


    private Thread? _thread;


    private DispatcherQueue? _dispatcherQueue;


    private IntPtr _windowHandle;


    private Compositor? _compositor;

    private DesktopWindowTarget? _target;

    private SystemCompositionEyeRenderer? _eye;


    private double? _pendingRetainedProgress;

    private bool _pendingRetainedProgressDormant;


    private bool _eyeReady;


    public DirectNativeEyeHost(
        string pipeName,
        IntPtr ownerWindowHandle)
    {
        if (
            string.IsNullOrWhiteSpace(
                pipeName))
        {
            throw new ArgumentException(
                "A presentation pipe name is required.",
                nameof(pipeName));
        }


        _pipeName =
            pipeName;


        _ownerWindowHandle =
            ownerWindowHandle;
    }


    public void Start()
    {
        if (_thread is not null)
        {
            return;
        }


        _thread =
            new Thread(
                Run)
            {
                IsBackground =
                    false,

                Name =
                    "ARGUS Composition Eye"
            };


        _thread.SetApartmentState(
            ApartmentState.STA);


        _thread.Start();
    }


    private void Run()
    {
        IntPtr systemDispatcherQueueController =
            IntPtr.Zero;

        DispatcherQueueController dispatcherController =
            DispatcherQueueController
                .CreateOnCurrentThread();


        _dispatcherQueue =
            DispatcherQueue
                .GetForCurrentThread();


        SynchronizationContext.SetSynchronizationContext(
            new EyeDispatcherSynchronizationContext(
                _dispatcherQueue));


        try
        {
            RegisterWindowClass();


            IntPtr module =
                GetModuleHandle(
                    null);


            // -------------------------------------------------------------
            // TRANSPARENT OWNED TOP-LEVEL SHELL
            //
            // Deliberately starts hidden.
            //
            // Mission Control sends Bounds and Visibility after the pipe
            // connection succeeds.
            //
            // Because this is an owned popup rather than an independent
            // topmost window, it remains visually attached to Mission
            // Control instead of fighting unrelated applications for z-order.
            // -------------------------------------------------------------

            _windowHandle =
                CreateWindowEx(
                    WsExTransparent |
                    WsExToolWindow |
                    WsExLayered |
                    WsExNoActivate,

                    WindowClassName,
                    "ARGUS Eye",

                    WsPopup,

                    0,
                    0,

                    DefaultEyeSize,
                    DefaultEyeSize,

                    _ownerWindowHandle,
                    IntPtr.Zero,
                    module,
                    IntPtr.Zero);


            if (
                _windowHandle ==
                IntPtr.Zero)
            {
                throw new InvalidOperationException(
                    $"CreateWindowEx failed. Win32 error: {Marshal.GetLastWin32Error()}");
            }


            // -------------------------------------------------------------
            // DIRECT DESKTOP COMPOSITION
            //
            // Floating Eye pilot:
            //
            //     one transparent layered HWND
            //         ->
            //     DesktopWindowTarget
            //         ->
            //     real ARGUS Eye
            //
            // No island host.
            // No child-site bridge.
            // -------------------------------------------------------------

            if (
                !SetLayeredWindowAttributes(
                    _windowHandle,
                    0,
                    255,
                    LwaAlpha))
            {
                throw new InvalidOperationException(
                    $"SetLayeredWindowAttributes failed. Win32 error: {Marshal.GetLastWin32Error()}");
            }


            // Windows.UI.Composition requires the Windows system
            // DispatcherQueue on this Win32 thread. The existing
            // Microsoft.UI.Dispatching queue is a different queue.

            SystemDispatcherQueueOptions systemQueueOptions =
                new()
                {
                    Size =
                        Marshal.SizeOf<SystemDispatcherQueueOptions>(),

                    ThreadType =
                        SystemDispatcherQueueThreadType.Current,

                    ApartmentType =
                        SystemDispatcherQueueApartmentType.Sta
                };


            int systemQueueResult =
                CreateSystemDispatcherQueueController(
                    systemQueueOptions,
                    out systemDispatcherQueueController);


            Marshal.ThrowExceptionForHR(
                systemQueueResult);


            if (
                systemDispatcherQueueController ==
                IntPtr.Zero)
            {
                throw new InvalidOperationException(
                    "Windows system DispatcherQueue controller was not created.");
            }

            _compositor =
                new Compositor();


            _eye =
                new SystemCompositionEyeRenderer(
                    _compositor,
                    DefaultEyeSize,
                    DefaultEyeSize);


            ICompositorDesktopInterop desktopInterop =
                _compositor
                    .As<ICompositorDesktopInterop>();


            desktopInterop
                .CreateDesktopWindowTarget(
                    _windowHandle,
                    false,
                    out IntPtr targetAbi);


            if (
                targetAbi ==
                IntPtr.Zero)
            {
                throw new InvalidOperationException(
                    "CreateDesktopWindowTarget returned a null target.");
            }


            try
            {
                _target =
                    MarshalInspectable<DesktopWindowTarget>
                        .FromAbi(
                            targetAbi);
            }
            finally
            {
                Marshal.Release(
                    targetAbi);
            }


            _target.Root =
                _eye.RootVisual;


            // -------------------------------------------------------------
            // PRESENTATION CHANNEL + ONE-SHOT BOOT
            // -------------------------------------------------------------

            _ =
                RunPresentationBridgeAsync(
                    _pipeCancellation.Token);


            _ =
                PlayBootAsync();


            // -------------------------------------------------------------
            // NATIVE MESSAGE PUMP
            //
            // DispatcherQueue work and HWND messages share this native UI
            // thread.
            // -------------------------------------------------------------

            while (true)
            {
                int result =
                    GetMessage(
                        out NativeMessage message,
                        IntPtr.Zero,
                        0,
                        0);


                if (
                    result == 0)
                {
                    break;
                }


                if (
                    result == -1)
                {
                    throw new InvalidOperationException(
                        $"GetMessage failed. Win32 error: {Marshal.GetLastWin32Error()}");
                }


                TranslateMessage(
                    ref message);


                DispatchMessage(
                    ref message);
            }
        }
        finally
        {
            _pipeCancellation.Cancel();


            _target =
                null;




            _compositor?.Dispose();
            _compositor =
                null;

            if (
                systemDispatcherQueueController !=
                IntPtr.Zero)
            {
                Marshal.Release(
                    systemDispatcherQueueController);

                systemDispatcherQueueController =
                    IntPtr.Zero;
            }


            GC.KeepAlive(
                dispatcherController);


            // This process exists only as Mission Control's presentation
            // sidecar. When the native host ends, the sidecar ends.

            Environment.Exit(
                0);
        }
    }


    private async Task PlayBootAsync()
    {
        if (_eye is null)
        {
            return;
        }


        try
        {
            await _eye
                .PlayBootSequenceAsync();


            _eyeReady =
                true;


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
        catch
        {
            RequestShutdown();
        }
    }


    private async Task RunPresentationBridgeAsync(
        CancellationToken cancellationToken)
    {
        try
        {
            using var pipe =
                new NamedPipeClientStream(
                    ".",
                    _pipeName,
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
                    RequestShutdown();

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


                HandlePresentationMessage(
                    message);
            }
        }
        catch (
            OperationCanceledException)
        {
            if (
                !cancellationToken
                    .IsCancellationRequested)
            {
                RequestShutdown();
            }
        }
        catch (
            IOException)
        {
            RequestShutdown();
        }
    }


    private void HandlePresentationMessage(
        EyeWireMessage message)
    {
        switch (message.Command)
        {
            case EyeWireCommand.Bounds:
                SetBounds(
                    message.X,
                    message.Y,
                    message.Width,
                    message.Height);

                return;


            case EyeWireCommand.Visibility:
                SetVisible(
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
                RequestShutdown();

                return;
        }
    }


    private void SetBounds(
        int x,
        int y,
        int width,
        int height)
    {
        width =
            Math.Max(
                1,
                width);


        height =
            Math.Max(
                1,
                height);


        if (
            _windowHandle !=
            IntPtr.Zero)
        {
            SetWindowPos(
                _windowHandle,
                IntPtr.Zero,
                x,
                y,
                width,
                height,
                SwpNoZOrder |
                SwpNoActivate);
        }




        _eye?.Resize(
            width,
            height);
    }


    private void SetVisible(
        bool visible)
    {
        if (
            _windowHandle ==
            IntPtr.Zero)
        {
            return;
        }


        if (visible)
        {
            ShowWindow(
                _windowHandle,
                SwShowNoActivate);


            UpdateWindow(
                _windowHandle);
        }
        else
        {
            ShowWindow(
                _windowHandle,
                SwHide);
        }
    }




    private void RequestShutdown()
    {
        if (
            _windowHandle ==
            IntPtr.Zero)
        {
            return;
        }


        IntPtr handle =
            _windowHandle;


        _windowHandle =
            IntPtr.Zero;


        DestroyWindow(
            handle);
    }


    private static void RegisterWindowClass()
    {
        IntPtr module =
            GetModuleHandle(
                null);


        var windowClass =
            new WindowClassEx
            {
                Size =
                    (uint)Marshal.SizeOf<WindowClassEx>(),

                WindowProcedure =
                    Marshal.GetFunctionPointerForDelegate(
                        WindowProcedureInstance),

                Instance =
                    module,

                Cursor =
                    LoadCursor(
                        IntPtr.Zero,
                        new IntPtr(
                            32512)),

                BackgroundBrush =
                    IntPtr.Zero,

                ClassName =
                    WindowClassName
            };


        ushort atom =
            RegisterClassEx(
                ref windowClass);


        if (
            atom == 0)
        {
            int error =
                Marshal.GetLastWin32Error();


            // ERROR_CLASS_ALREADY_EXISTS

            if (
                error !=
                1410)
            {
                throw new InvalidOperationException(
                    $"RegisterClassEx failed. Win32 error: {error}");
            }
        }
    }


    private static IntPtr WindowProcedureRouter(
        IntPtr windowHandle,
        uint message,
        IntPtr wParam,
        IntPtr lParam)
    {
        switch (message)
        {
            case WmEraseBackground:

                // Absolutely no GDI/XAML background.
                return new IntPtr(
                    1);


            case WmClose:

                DestroyWindow(
                    windowHandle);

                return IntPtr.Zero;


            case WmDestroy:

                PostQuitMessage(
                    0);

                return IntPtr.Zero;
        }


        return DefWindowProc(
            windowHandle,
            message,
            wParam,
            lParam);
    }


    // =========================================================================
    // DIRECT DESKTOP COMPOSITION INTEROP
    // =========================================================================

    // =========================================================================
    // WINDOWS SYSTEM DISPATCHER QUEUE INTEROP
    // =========================================================================

    private enum SystemDispatcherQueueThreadType
    {
        Dedicated =
            1,

        Current =
            2
    }


    private enum SystemDispatcherQueueApartmentType
    {
        None =
            0,

        Asta =
            1,

        Sta =
            2
    }


    [StructLayout(
        LayoutKind.Sequential)]
    private struct SystemDispatcherQueueOptions
    {
        public int Size;


        [MarshalAs(
            UnmanagedType.I4)]
        public SystemDispatcherQueueThreadType ThreadType;


        [MarshalAs(
            UnmanagedType.I4)]
        public SystemDispatcherQueueApartmentType ApartmentType;
    }


    [DllImport(
        "CoreMessaging.dll",
        EntryPoint = "CreateDispatcherQueueController")]
    private static extern int CreateSystemDispatcherQueueController(
        SystemDispatcherQueueOptions options,
        out IntPtr dispatcherQueueController);

    [ComImport]
    [Guid(
        "29E691FA-4567-4DCA-B319-D0F207EB6807")]
    [InterfaceType(
        ComInterfaceType.InterfaceIsIUnknown)]
    private interface ICompositorDesktopInterop
    {
        void CreateDesktopWindowTarget(
            IntPtr hwndTarget,

            [MarshalAs(
                UnmanagedType.Bool)]
            bool isTopmost,

            out IntPtr result);
    }

    // =========================================================================
    // ASYNC CONTINUATIONS
    //
    // Renderer choreography uses async Task.Delay extensively.
    //
    // This synchronization context returns those continuations to the native
    // Composition thread instead of allowing compositor access from a
    // ThreadPool thread.
    // =========================================================================

    private sealed class EyeDispatcherSynchronizationContext :
        SynchronizationContext
    {
        private readonly DispatcherQueue _queue;


        public EyeDispatcherSynchronizationContext(
            DispatcherQueue queue)
        {
            _queue =
                queue;
        }


        public override void Post(
            SendOrPostCallback callback,
            object? state)
        {
            _queue.TryEnqueue(
                () =>
                {
                    callback(
                        state);
                });
        }
    }


    // =========================================================================
    // WIN32
    // =========================================================================

    [UnmanagedFunctionPointer(
        CallingConvention.Winapi)]
    private delegate IntPtr WindowProcedure(
        IntPtr windowHandle,
        uint message,
        IntPtr wParam,
        IntPtr lParam);


    [StructLayout(
        LayoutKind.Sequential)]
    private struct NativePoint
    {
        public int X;

        public int Y;
    }


    [StructLayout(
        LayoutKind.Sequential)]
    private struct NativeMessage
    {
        public IntPtr WindowHandle;

        public uint Message;

        public UIntPtr WParam;

        public IntPtr LParam;

        public uint Time;

        public NativePoint Point;

        public uint Private;
    }


    [StructLayout(
        LayoutKind.Sequential,
        CharSet = CharSet.Unicode)]
    private struct WindowClassEx
    {
        public uint Size;

        public uint Style;

        public IntPtr WindowProcedure;

        public int ClassExtraBytes;

        public int WindowExtraBytes;

        public IntPtr Instance;

        public IntPtr Icon;

        public IntPtr Cursor;

        public IntPtr BackgroundBrush;

        [MarshalAs(
            UnmanagedType.LPWStr)]
        public string? MenuName;

        [MarshalAs(
            UnmanagedType.LPWStr)]
        public string ClassName;

        public IntPtr SmallIcon;
    }


    [DllImport(
        "kernel32.dll",
        CharSet = CharSet.Unicode)]
    private static extern IntPtr GetModuleHandle(
        string? moduleName);


    [DllImport(
        "user32.dll",
        CharSet = CharSet.Unicode,
        SetLastError = true)]
    private static extern ushort RegisterClassEx(
        ref WindowClassEx windowClass);


    [DllImport(
        "user32.dll",
        EntryPoint = "CreateWindowExW",
        CharSet = CharSet.Unicode,
        SetLastError = true)]
    private static extern IntPtr CreateWindowEx(
        uint extendedStyle,
        string className,
        string windowName,
        uint style,
        int x,
        int y,
        int width,
        int height,
        IntPtr parentOrOwner,
        IntPtr menu,
        IntPtr instance,
        IntPtr parameter);


    [DllImport(
        "user32.dll",
        SetLastError = true)]
    [return: MarshalAs(
        UnmanagedType.Bool)]
    private static extern bool SetLayeredWindowAttributes(
        IntPtr windowHandle,
        uint colorKey,
        byte alpha,
        uint flags);

    [DllImport(
        "user32.dll")]
    [return: MarshalAs(
        UnmanagedType.Bool)]
    private static extern bool ShowWindow(
        IntPtr windowHandle,
        int command);


    [DllImport(
        "user32.dll")]
    [return: MarshalAs(
        UnmanagedType.Bool)]
    private static extern bool UpdateWindow(
        IntPtr windowHandle);


    [DllImport(
        "user32.dll")]
    [return: MarshalAs(
        UnmanagedType.Bool)]
    private static extern bool DestroyWindow(
        IntPtr windowHandle);


    [DllImport(
        "user32.dll",
        SetLastError = true)]
    [return: MarshalAs(
        UnmanagedType.Bool)]
    private static extern bool SetWindowPos(
        IntPtr windowHandle,
        IntPtr insertAfter,
        int x,
        int y,
        int width,
        int height,
        uint flags);


    [DllImport(
        "user32.dll",
        EntryPoint = "DefWindowProcW")]
    private static extern IntPtr DefWindowProc(
        IntPtr windowHandle,
        uint message,
        IntPtr wParam,
        IntPtr lParam);


    [DllImport(
        "user32.dll",
        EntryPoint = "LoadCursorW")]
    private static extern IntPtr LoadCursor(
        IntPtr instance,
        IntPtr cursorName);


    [DllImport(
        "user32.dll",
        SetLastError = true)]
    private static extern int GetMessage(
        out NativeMessage message,
        IntPtr windowHandle,
        uint minimumMessage,
        uint maximumMessage);


    [DllImport(
        "user32.dll")]
    [return: MarshalAs(
        UnmanagedType.Bool)]
    private static extern bool TranslateMessage(
        ref NativeMessage message);


    [DllImport(
        "user32.dll",
        EntryPoint = "DispatchMessageW")]
    private static extern IntPtr DispatchMessage(
        ref NativeMessage message);


    [DllImport(
        "user32.dll")]
    private static extern void PostQuitMessage(
        int exitCode);
}
