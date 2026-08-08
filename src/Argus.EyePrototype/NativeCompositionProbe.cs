using System.Numerics;
using System.Runtime.InteropServices;
using Microsoft.UI;
using Microsoft.UI.Composition;
using Microsoft.UI.Content;
using Microsoft.UI.Dispatching;
using Windows.Graphics;
using Windows.UI;

namespace Argus_EyePrototype;


// =============================================================================
// ARGUS NEW EYES
// CONTENT ISLAND RUNTIME PROBE
//
// Purpose:
//
//     Raw transparent Win32 parent
//             +
//     supported Windows App SDK ContentIsland
//             +
//     DesktopChildSiteBridge
//             +
//     Microsoft.UI.Composition visuals
//
// NO:
//     XAML Window
//     hand-written ICompositionTarget COM projection
//     production Eye renderer
//
// This probe auto-closes after 15 seconds.
// =============================================================================

internal sealed class NativeCompositionProbe
{
    private const string WindowClassName =
        "ARGUS.ContentIslandRuntimeProbe";


    private const int ProbeSize =
        316;


    private const uint WsPopup =
        0x80000000;

    private const uint WsVisible =
        0x10000000;


    private const uint WsExTopMost =
        0x00000008;

    private const uint WsExToolWindow =
        0x00000080;

    private const uint WsExNoActivate =
        0x08000000;

    private const uint WsExNoRedirectionBitmap =
        0x00200000;


    private const uint WmDestroy =
        0x0002;

    private const uint WmEraseBackground =
        0x0014;

    private const uint WmTimer =
        0x0113;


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
                    "ARGUS ContentIsland Runtime Probe"
            };


        _thread.SetApartmentState(
            ApartmentState.STA);


        _thread.Start();
    }


    private static void Run()
    {
        // Composition objects and DesktopChildSiteBridge must share
        // an appropriate DispatcherQueue on their owning thread.

        DispatcherQueueController dispatcherController =
            DispatcherQueueController
                .CreateOnCurrentThread();


        RegisterWindowClass();


        IntPtr module =
            GetModuleHandle(
                null);


        IntPtr parentWindow =
            CreateWindowEx(
                WsExTopMost |
                WsExToolWindow |
                WsExNoActivate |
                WsExNoRedirectionBitmap,

                WindowClassName,
                "ARGUS CONTENT ISLAND RUNTIME PROBE",

                WsPopup |
                WsVisible,

                80,
                80,

                ProbeSize,
                ProbeSize,

                IntPtr.Zero,
                IntPtr.Zero,
                module,
                IntPtr.Zero);


        if (
            parentWindow ==
            IntPtr.Zero)
        {
            throw new InvalidOperationException(
                $"CreateWindowEx failed. Win32 error: {Marshal.GetLastWin32Error()}");
        }


        // ---------------------------------------------------------------------
        // COMPOSITOR
        // ---------------------------------------------------------------------

        using Compositor compositor =
            new();


        // ---------------------------------------------------------------------
        // VISUAL TREE
        // ---------------------------------------------------------------------

        ContainerVisual root =
            compositor
                .CreateContainerVisual();


        root.Size =
            new Vector2(
                ProbeSize,
                ProbeSize);


        // Big cyan proof plate.
        //
        // Deliberately NOT full-window so transparency around it is obvious.

        SpriteVisual cyan =
            compositor
                .CreateSpriteVisual();


        cyan.Size =
            new Vector2(
                180.0f,
                180.0f);


        cyan.Offset =
            new Vector3(
                68.0f,
                68.0f,
                0.0f);


        cyan.Brush =
            compositor
                .CreateColorBrush(
                    Color.FromArgb(
                        235,
                        26,
                        225,
                        255));


        root.Children.InsertAtTop(
            cyan);


        // Purple centre.

        SpriteVisual purple =
            compositor
                .CreateSpriteVisual();


        purple.Size =
            new Vector2(
                64.0f,
                64.0f);


        purple.Offset =
            new Vector3(
                126.0f,
                126.0f,
                0.0f);


        purple.Brush =
            compositor
                .CreateColorBrush(
                    Color.FromArgb(
                        255,
                        202,
                        80,
                        255));


        root.Children.InsertAtTop(
            purple);


        // Small white emitter proof.

        SpriteVisual emitter =
            compositor
                .CreateSpriteVisual();


        emitter.Size =
            new Vector2(
                12.0f,
                12.0f);


        emitter.Offset =
            new Vector3(
                152.0f,
                152.0f,
                0.0f);


        emitter.Brush =
            compositor
                .CreateColorBrush(
                    Color.FromArgb(
                        255,
                        245,
                        253,
                        255));


        root.Children.InsertAtTop(
            emitter);


        // ---------------------------------------------------------------------
        // SUPPORTED WINDOWS APP SDK HOSTING PATH
        // ---------------------------------------------------------------------

        Microsoft.UI.WindowId parentWindowId =
            Win32Interop
                .GetWindowIdFromWindow(
                    parentWindow);


        using ContentIsland island =
            ContentIsland
                .Create(
                    root);


        using DesktopChildSiteBridge bridge =
            DesktopChildSiteBridge
                .Create(
                    compositor,
                    parentWindowId);


        bridge.Connect(
            island);


        island.RequestSize(
            new Vector2(
                ProbeSize,
                ProbeSize));


        bridge.MoveAndResize(
            new RectInt32(
                0,
                0,
                ProbeSize,
                ProbeSize));


        bridge.MoveInZOrderAtTop();


        bridge.Show();


        ShowWindow(
            parentWindow,
            5);


        UpdateWindow(
            parentWindow);


        // Auto-close after 15 seconds so Windows Grandpa cannot collect pets.

        SetTimer(
            parentWindow,
            new UIntPtr(
                1),

            15000,

            IntPtr.Zero);


        // ---------------------------------------------------------------------
        // NATIVE MESSAGE LOOP
        // ---------------------------------------------------------------------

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


        GC.KeepAlive(
            bridge);

        GC.KeepAlive(
            island);

        GC.KeepAlive(
            compositor);

        GC.KeepAlive(
            dispatcherController);


        Environment.Exit(
            0);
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

                // No GDI background.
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

                // Parent shell itself paints absolutely nothing.
                return new IntPtr(
                    1);


            case WmTimer:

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
        IntPtr parent,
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
        "user32.dll")]
    [return: MarshalAs(
        UnmanagedType.Bool)]
    private static extern bool DestroyWindow(
        IntPtr windowHandle);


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


    [DllImport(
        "user32.dll")]
    private static extern UIntPtr SetTimer(
        IntPtr windowHandle,
        UIntPtr timerId,
        uint intervalMilliseconds,
        IntPtr timerProcedure);
}