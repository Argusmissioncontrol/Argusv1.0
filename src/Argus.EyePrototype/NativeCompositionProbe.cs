using System.Numerics;
using System.Runtime.InteropServices;
using Argus_EyePrototype.Rendering;
using WinRT;
using Windows.UI;
using Windows.UI.Composition;
using Windows.UI.Composition.Desktop;


namespace Argus_EyePrototype;


// =============================================================================
// ARGUS EYE
// DIRECT DESKTOP WINDOW TARGET RUNTIME PROBE
//
// Purpose:
//
//     ordinary Win32 top-level HWND
//             +
//     Windows.UI.Composition.Compositor
//             +
//     DesktopWindowTarget
//             +
//     Composition visuals
//
// NO:
//     ContentIsland
//     DesktopChildSiteBridge
//     XAML host
//     production Eye renderer
//
// First question:
//
//     CAN THIS DIRECT-HWND TOPOLOGY RENDER PIXELS?
//
// Transparency and click-through are deliberately NOT tested yet.
// =============================================================================

internal sealed class NativeCompositionProbe
{
    private const string WindowClassName =
        "ARGUS.DirectDesktopTargetProbe";


    private const int ProbeSize =
        420;


    private const uint WsPopup =
    0x80000000;


    private const uint WsExTopMost =
        0x00000008;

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


    private const int SwShowNoActivate =
        4;


    private const uint WmDestroy =
        0x0002;

    private const uint WmEraseBackground =
        0x0014;

    private static readonly WindowProcedure WindowProcedureInstance =
        WindowProcedureRouter;


    private Thread? _thread;


    public void Show()
    {
        _thread =
            new Thread(
                Run)
            {
                IsBackground =
                    false,

                Name =
                    "ARGUS Direct Desktop Target Probe"
            };


        _thread.SetApartmentState(
            ApartmentState.STA);


        _thread.Start();
    }


    private static void Run()
    {
        IntPtr dispatcherQueueController =
            IntPtr.Zero;


        try
        {
            // -------------------------------------------------------------
            // SYSTEM DISPATCHER QUEUE
            //
            // Windows.UI.Composition requires a DispatcherQueue on the
            // thread that creates and owns the compositor.
            //
            // This follows Microsoft's Win32 Composition hosting pattern:
            //
            //     current Win32 thread
            //         -> DispatcherQueue
            //         -> Compositor
            //         -> DesktopWindowTarget
            // -------------------------------------------------------------

            DispatcherQueueOptions queueOptions =
                new()
                {
                    Size =
                        Marshal.SizeOf<DispatcherQueueOptions>(),

                    ThreadType =
                        DispatcherQueueThreadType.Current,

                    ApartmentType =
                        DispatcherQueueApartmentType.Sta
                };


            int queueResult =
                CreateDispatcherQueueController(
                    queueOptions,
                    out dispatcherQueueController);


            Marshal.ThrowExceptionForHR(
                queueResult);


            if (
                dispatcherQueueController ==
                IntPtr.Zero)
            {
                throw new InvalidOperationException(
                    "DispatcherQueueController was not created.");
            }


            // -------------------------------------------------------------
            // ORDINARY WIN32 WINDOW
            //
            // Deliberately normal and opaque.
            //
            // We first prove direct Composition rendering before adding any
            // overlay/click-through styles.
            // -------------------------------------------------------------

            RegisterWindowClass();


            IntPtr module =
                GetModuleHandle(
                    null);


            IntPtr windowHandle =
    CreateWindowEx(
        WsExTopMost |
        WsExLayered |
        WsExTransparent |
        WsExToolWindow |
        WsExNoActivate,

        WindowClassName,

        "ARGUS DIRECT CLICKTHROUGH PROBE",

        WsPopup,

        80,
        80,

        ProbeSize,
        ProbeSize,

        IntPtr.Zero,
        IntPtr.Zero,
        module,
        IntPtr.Zero);

            if (
        !SetLayeredWindowAttributes(
            windowHandle,
            0,
            255,
            LwaAlpha))
            {
                throw new InvalidOperationException(
                    $"SetLayeredWindowAttributes failed. Win32 error: {Marshal.GetLastWin32Error()}");
            }


            if (
                windowHandle ==
                IntPtr.Zero)
            {
                throw new InvalidOperationException(
                    $"CreateWindowEx failed. Win32 error: {Marshal.GetLastWin32Error()}");
            }


            // -------------------------------------------------------------
            // SYSTEM COMPOSITION
            // -------------------------------------------------------------

            Compositor compositor =
                new();


            ContainerVisual root =
                compositor
                    .CreateContainerVisual();


            // Fill the complete HWND client area.

            root.RelativeSizeAdjustment =
                Vector2.One;


            // -------------------------------------------------------------
            // DISTINCTIVE VISUAL PROOF
            //
            // If direct desktop hosting is alive, this should be impossible
            // to mistake for the ordinary white Win32 window background.
            // -------------------------------------------------------------

            SpriteVisual cyan =
                compositor
                    .CreateSpriteVisual();


            cyan.Size =
                new Vector2(
                    220.0f,
                    220.0f);


            cyan.Offset =
                new Vector3(
                    70.0f,
                    60.0f,
                    0.0f);


            cyan.Brush =
                compositor
                    .CreateColorBrush(
                        Color.FromArgb(
                            255,
                            26,
                            225,
                            255));


            root.Children
                .InsertAtTop(
                    cyan);


            SpriteVisual purple =
                compositor
                    .CreateSpriteVisual();


            purple.Size =
                new Vector2(
                    90.0f,
                    90.0f);


            purple.Offset =
                new Vector3(
                    135.0f,
                    125.0f,
                    0.0f);


            purple.Brush =
                compositor
                    .CreateColorBrush(
                        Color.FromArgb(
                            255,
                            202,
                            80,
                            255));


            root.Children
                .InsertAtTop(
                    purple);


            SpriteVisual emitter =
                compositor
                    .CreateSpriteVisual();


            emitter.Size =
                new Vector2(
                    18.0f,
                    18.0f);


            emitter.Offset =
                new Vector3(
                    171.0f,
                    161.0f,
                    0.0f);


            emitter.Brush =
                compositor
                    .CreateColorBrush(
                        Color.FromArgb(
                            255,
                            255,
                            255,
                            255));


            root.Children
                .InsertAtTop(
                    emitter);


            // Add movement too, so we prove live Composition rather than
            // accidentally observing a static painted artifact.

            Vector3KeyFrameAnimation movement =
                compositor
                    .CreateVector3KeyFrameAnimation();


            movement.Duration =
                TimeSpan.FromSeconds(
                    1.8);


            movement.IterationBehavior =
                AnimationIterationBehavior.Forever;


            movement.Direction =
                AnimationDirection.Alternate;


            movement.InsertKeyFrame(
                0.0f,
                new Vector3(
                    135.0f,
                    125.0f,
                    0.0f));


            movement.InsertKeyFrame(
                1.0f,
                new Vector3(
                    175.0f,
                    125.0f,
                    0.0f));


            purple.StartAnimation(
                "Offset",
                movement);


            // -------------------------------------------------------------
            // DIRECT HWND TARGET
            //
            // This is the entire point of the experiment.
            //
            // HWND
            //   -> DesktopWindowTarget
            //   -> Composition root
            //
            // There is NO ContentIsland.
            // There is NO DesktopChildSiteBridge.
            // -------------------------------------------------------------

            ICompositorDesktopInterop desktopInterop =
                compositor
                    .As<ICompositorDesktopInterop>();


            desktopInterop
                .CreateDesktopWindowTarget(
                    windowHandle,
                    false,
                    out IntPtr targetAbi);


            if (
                targetAbi ==
                IntPtr.Zero)
            {
                throw new InvalidOperationException(
                    "CreateDesktopWindowTarget returned a null target.");
            }


            DesktopWindowTarget target;


            try
            {
                target =
                    MarshalInspectable<DesktopWindowTarget>
                        .FromAbi(
                            targetAbi);
            }
            finally
            {
                // FromAbi creates the managed projection.
                // Release the original ABI reference returned by COM.

                Marshal.Release(
                    targetAbi);
            }


            SystemCompositionEyeRenderer eye =
                new(
                    compositor,
                    ProbeSize,
                    ProbeSize);


            target.Root =
                eye.RootVisual;
            _ =
eye.PlayBootSequenceAsync();


            ShowWindow(
                windowHandle,
                SwShowNoActivate);


            UpdateWindow(
                windowHandle);


            // -------------------------------------------------------------
            // NATIVE MESSAGE LOOP
            //
            // No timer this time.
            //
            // Close the ordinary probe window manually with its X button.
            // This avoids the strange short lifetime seen in the previous
            // attached-host experiments.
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
                    result ==
                    0)
                {
                    break;
                }


                if (
                    result ==
                    -1)
                {
                    throw new InvalidOperationException(
                        $"GetMessage failed. Win32 error: {Marshal.GetLastWin32Error()}");
                }


                TranslateMessage(
                    ref message);


                DispatchMessage(
                    ref message);
            }


            // Keep every Composition object alive until the window is gone.

            GC.KeepAlive(
                eye);


            GC.KeepAlive(
                target);

            GC.KeepAlive(
                root);

            GC.KeepAlive(
                compositor);
        }
        finally
        {
            if (
                dispatcherQueueController !=
                IntPtr.Zero)
            {
                Marshal.Release(
                    dispatcherQueueController);
            }
        }


        Environment.Exit(
            0);
    }


    private static void RegisterWindowClass()
    {
        IntPtr module =
            GetModuleHandle(
                null);


        WindowClassEx windowClass =
            new()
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

                // WHITE_BRUSH
                BackgroundBrush =
    IntPtr.Zero,

                ClassName =
                    WindowClassName
            };


        ushort atom =
            RegisterClassEx(
                ref windowClass);


        if (
            atom !=
            0)
        {
            return;
        }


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


    private static IntPtr WindowProcedureRouter(
        IntPtr windowHandle,
        uint message,
        IntPtr wordParameter,
        IntPtr longParameter)
    {
        if (
    message ==
    WmEraseBackground)
        {
            // The Win32 shell paints nothing.
            // Composition is the only visible content.

            return new IntPtr(
                1);
        }
        if (
            message ==
            WmDestroy)
        {
            PostQuitMessage(
                0);


            return IntPtr.Zero;
        }


        return DefWindowProc(
            windowHandle,
            message,
            wordParameter,
            longParameter);
    }


    // =========================================================================
    // COMPOSITION INTEROP
    // =========================================================================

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
    // DISPATCHER QUEUE INTEROP
    // =========================================================================

    private enum DispatcherQueueThreadType
    {
        Dedicated =
            1,

        Current =
            2
    }


    private enum DispatcherQueueApartmentType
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
    private struct DispatcherQueueOptions
    {
        public int Size;


        [MarshalAs(
            UnmanagedType.I4)]
        public DispatcherQueueThreadType ThreadType;


        [MarshalAs(
            UnmanagedType.I4)]
        public DispatcherQueueApartmentType ApartmentType;
    }


    [DllImport(
        "CoreMessaging.dll",
        EntryPoint = "CreateDispatcherQueueController")]
    private static extern int CreateDispatcherQueueController(
        DispatcherQueueOptions options,
        out IntPtr dispatcherQueueController);


    // =========================================================================
    // WIN32
    // =========================================================================

    [UnmanagedFunctionPointer(
        CallingConvention.Winapi)]
    private delegate IntPtr WindowProcedure(
        IntPtr windowHandle,
        uint message,
        IntPtr wordParameter,
        IntPtr longParameter);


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

        public UIntPtr WordParameter;

        public IntPtr LongParameter;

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

        public int ClassExtra;

        public int WindowExtra;

        public IntPtr Instance;

        public IntPtr Icon;

        public IntPtr Cursor;

        public IntPtr BackgroundBrush;

        public string? MenuName;

        public string? ClassName;

        public IntPtr SmallIcon;
    }


    [DllImport(
        "kernel32.dll",
        CharSet = CharSet.Unicode)]
    private static extern IntPtr GetModuleHandle(
        string? moduleName);


    [DllImport(
        "gdi32.dll")]
    private static extern IntPtr GetStockObject(
        int objectIndex);


    [DllImport(
        "user32.dll",
        CharSet = CharSet.Unicode,
        SetLastError = true)]
    private static extern ushort RegisterClassEx(
        ref WindowClassEx windowClass);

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
        IntPtr parentWindow,
        IntPtr menu,
        IntPtr instance,
        IntPtr parameter);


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
        "user32.dll",
        EntryPoint = "DefWindowProcW")]
    private static extern IntPtr DefWindowProc(
        IntPtr windowHandle,
        uint message,
        IntPtr wordParameter,
        IntPtr longParameter);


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