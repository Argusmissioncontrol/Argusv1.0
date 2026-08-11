using System.Runtime.InteropServices;

namespace Argus.MissionControl.Controls;

internal sealed class NativeMaintenanceControls : IDisposable
{
    public const int WidthPixels =
        122;

    public const int HeightPixels =
        28;


    private const string WindowClassName =
        "ARGUS.NativeMaintenanceControls";


    private const uint WsPopup =
        0x80000000;

    private const uint WsExTopmost =
        0x00000008;

    private const uint WsExToolWindow =
        0x00000080;


    private const int SwShowNoActivate =
        4;


    private const uint WmDestroy =
        0x0002;

    private const uint WmPaint =
        0x000F;

    private const uint WmClose =
        0x0010;

    private const uint WmEraseBkgnd =
        0x0014;

    private const uint WmMouseActivate =
        0x0021;

    private const uint WmTimer =
        0x0113;

    private const uint WmLButtonDown =
        0x0201;

    private const uint WmLButtonUp =
        0x0202;


    private const int MaActivate =
        1;

    private const int VkLButton =
        0x01;


    private const uint SwpNoSize =
        0x0001;

    private const uint SwpNoActivate =
        0x0010;


    private const int RegionNone =
        0;

    private const int RegionDrag =
        1;

    private const int RegionMenu =
        2;

    private const int RegionClose =
        3;

    private const int RegionDev =
        4;


    private static readonly IntPtr HwndTopmost =
        new(-1);


    private static readonly WindowProcedure WindowProcedureInstance =
        WindowProcedureRouter;


    private static NativeMaintenanceControls? _activeControls;


    private readonly Action<int, int> _dragDelta;

    private readonly Action _dragCompleted;

    private readonly Action _closeRequested;

    private readonly Action _devConsoleRequested;


    private readonly Thread _thread;

    private readonly ManualResetEventSlim _started =
        new(false);


    private IntPtr _windowHandle =
        IntPtr.Zero;


    private bool _isDragging;

    private NativePoint _dragStartCursor;

    private NativePoint _lastDragCursor;

    private int _dragStartLeft;

    private int _dragStartTop;


    private int _pressedRegion =
        RegionNone;


    private IntPtr _foregroundBeforeInteraction =
        IntPtr.Zero;


    private int _initialX;

    private int _initialY;


    public NativeMaintenanceControls(
        Action<int, int> dragDelta,
        Action dragCompleted,
        Action closeRequested,
        Action devConsoleRequested)
    {
        _dragDelta =
            dragDelta ??
            throw new ArgumentNullException(
                nameof(dragDelta));


        _dragCompleted =
            dragCompleted ??
            throw new ArgumentNullException(
                nameof(dragCompleted));


        _closeRequested =
            closeRequested ??
            throw new ArgumentNullException(
                nameof(closeRequested));


        _devConsoleRequested =
            devConsoleRequested ??
            throw new ArgumentNullException(
                nameof(devConsoleRequested));


        _thread =
            new Thread(
                Run)
            {
                IsBackground =
                    true,

                Name =
                    "ARGUS Native Maintenance Controls"
            };


        _thread.SetApartmentState(
            ApartmentState.STA);
    }


    public void Start(
        int x,
        int y)
    {
        _initialX =
            x;

        _initialY =
            y;


        _thread.Start();


        if (
            !_started.Wait(
                TimeSpan.FromSeconds(
                    5)))
        {
            throw new InvalidOperationException(
                "Native maintenance controls did not start.");
        }


        if (
            _windowHandle ==
            IntPtr.Zero)
        {
            throw new InvalidOperationException(
                "Native maintenance controls failed to create their window.");
        }
    }


    public void SetPosition(
        int x,
        int y)
    {
        IntPtr handle =
            _windowHandle;


        if (
            handle ==
            IntPtr.Zero)
        {
            return;
        }


        _ =
            SetWindowPos(
                handle,
                HwndTopmost,
                x,
                y,
                0,
                0,
                SwpNoSize |
                SwpNoActivate);
    }


    public void Dispose()
    {
        IntPtr handle =
            _windowHandle;


        if (
            handle !=
            IntPtr.Zero)
        {
            PostMessage(
                handle,
                WmClose,
                IntPtr.Zero,
                IntPtr.Zero);
        }


        if (_thread.IsAlive)
        {
            _thread.Join(
                TimeSpan.FromSeconds(
                    2));
        }


        _started.Dispose();
    }


    private void Run()
    {
        try
        {
            RegisterWindowClass();


            _activeControls =
                this;


            IntPtr module =
                GetModuleHandle(
                    null);


            _windowHandle =
                CreateWindowEx(
                    WsExTopmost |
                    WsExToolWindow,

                    WindowClassName,
                    "ARGUS Maintenance",

                    WsPopup,

                    _initialX,
                    _initialY,

                    WidthPixels,
                    HeightPixels,

                    IntPtr.Zero,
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


            // Appears without stealing focus at startup.
            //
            // It activates only when the Commander deliberately clicks it.
            ShowWindow(
                _windowHandle,
                SwShowNoActivate);


            UpdateWindow(
                _windowHandle);


            _started.Set();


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
        }
        finally
        {
            _windowHandle =
                IntPtr.Zero;

            _activeControls =
                null;

            _started.Set();
        }
    }


    private IntPtr HandleWindowMessage(
        IntPtr windowHandle,
        uint message,
        IntPtr wordParameter,
        IntPtr longParameter)
    {
        switch (message)
        {
            case WmMouseActivate:

                RememberPreviousForeground(
                    windowHandle);


                // IMPORTANT:
                //
                // The maintenance strip intentionally activates while it
                // is being used.
                //
                // Testing proved that if Elite remains foreground, Elite
                // also consumes the same physical mouse click.
                //
                // We therefore take foreground ownership temporarily and
                // hand it back when maintenance interaction finishes.

                return new IntPtr(
                    MaActivate);


            case WmLButtonDown:

                HandleLeftButtonDown(
                    windowHandle,
                    longParameter);

                return IntPtr.Zero;


            case WmLButtonUp:

                HandleLeftButtonUp(
                    windowHandle,
                    longParameter);

                return IntPtr.Zero;


            case WmTimer:

                HandleDragTimer(
                    windowHandle);

                return IntPtr.Zero;


            case WmEraseBkgnd:

                return new IntPtr(
                    1);


            case WmPaint:

                Paint(
                    windowHandle);

                return IntPtr.Zero;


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
            wordParameter,
            longParameter);
    }


    private void RememberPreviousForeground(
        IntPtr windowHandle)
    {
        IntPtr foreground =
            GetForegroundWindow();


        if (
            foreground ==
                IntPtr.Zero ||
            foreground ==
                windowHandle)
        {
            return;
        }


        _foregroundBeforeInteraction =
            foreground;
    }


    private void RestorePreviousForeground()
    {
        IntPtr foreground =
            _foregroundBeforeInteraction;


        _foregroundBeforeInteraction =
            IntPtr.Zero;


        if (
            foreground ==
                IntPtr.Zero ||
            !IsWindow(
                foreground))
        {
            return;
        }


        _ =
            SetForegroundWindow(
                foreground);
    }


    private void HandleLeftButtonDown(
        IntPtr windowHandle,
        IntPtr longParameter)
    {
        int x =
            GetSignedLowWord(
                longParameter);


        int region =
            GetRegion(
                x);


        if (
            region ==
            RegionDrag)
        {
            if (
                GetCursorPos(
                    out NativePoint cursor) &&
                GetWindowRect(
                    windowHandle,
                    out NativeRect rectangle))
            {
                _dragStartCursor =
                    cursor;

                _lastDragCursor =
                    cursor;

                _dragStartLeft =
                    rectangle.Left;

                _dragStartTop =
                    rectangle.Top;

                _isDragging =
                    true;


                SetTimer(
                    windowHandle,
                    new UIntPtr(
                        1),
                    16,
                    IntPtr.Zero);
            }


            return;
        }


        _pressedRegion =
            region;


        if (
            region !=
            RegionNone)
        {
            SetCapture(
                windowHandle);
        }


        InvalidateRect(
            windowHandle,
            IntPtr.Zero,
            false);
    }


    private void HandleLeftButtonUp(
        IntPtr windowHandle,
        IntPtr longParameter)
    {
        if (_isDragging)
        {
            // Drag completion is owned by the polling timer.
            //
            // This works even if the pointer has moved outside the small
            // maintenance strip before the mouse button is released.

            return;
        }


        ReleaseCapture();


        int x =
            GetSignedLowWord(
                longParameter);


        int releasedRegion =
            GetRegion(
                x);


        int pressedRegion =
            _pressedRegion;


        _pressedRegion =
            RegionNone;


        InvalidateRect(
            windowHandle,
            IntPtr.Zero,
            false);


        if (
            releasedRegion !=
            pressedRegion)
        {
            RestorePreviousForeground();

            return;
        }


        switch (releasedRegion)
        {
            case RegionMenu:

                // Reserved for the future Floating Eye menu.
                //
                // Nothing remains open, so immediately hand control
                // back to whatever the Commander was using.

                RestorePreviousForeground();

                return;


            case RegionClose:

                // ARGUS is terminating.
                _closeRequested();

                return;


            case RegionDev:

                // Dev Console is deliberately interactive.
                //
                // Do not immediately return foreground to Elite here.
                // The developer window is allowed to become interactive.

                _devConsoleRequested();

                return;


            default:

                RestorePreviousForeground();

                return;
        }
    }


    private void HandleDragTimer(
        IntPtr windowHandle)
    {
        if (!_isDragging)
        {
            return;
        }


        bool leftButtonDown =
            (GetAsyncKeyState(
                VkLButton) &
             0x8000) !=
            0;


        if (!leftButtonDown)
        {
            _isDragging =
                false;


            KillTimer(
                windowHandle,
                new UIntPtr(
                    1));


            // Tell Mission Control that the drag has finished.
            //
            // Surfaces that do not need live movement, such as Dev Console,
            // can reposition once here instead of being thrashed every frame.
            _dragCompleted();


            // Commander/game foreground returns immediately after drag.
            RestorePreviousForeground();


            return;
        }


        if (
            !GetCursorPos(
                out NativePoint cursor))
        {
            return;
        }


        int totalDeltaX =
            cursor.X -
            _dragStartCursor.X;

        int totalDeltaY =
            cursor.Y -
            _dragStartCursor.Y;


        // Move the native maintenance strip itself.
        //
        // SWP_NOACTIVATE prevents movement from causing another activation
        // transition while the current interaction is already in progress.
        SetWindowPos(
            windowHandle,
            HwndTopmost,
            _dragStartLeft +
                totalDeltaX,
            _dragStartTop +
                totalDeltaY,
            0,
            0,
            SwpNoSize |
            SwpNoActivate);


        int incrementalDeltaX =
            cursor.X -
            _lastDragCursor.X;

        int incrementalDeltaY =
            cursor.Y -
            _lastDragCursor.Y;


        if (
            incrementalDeltaX !=
                0 ||
            incrementalDeltaY !=
                0)
        {
            _lastDragCursor =
                cursor;


            _dragDelta(
                incrementalDeltaX,
                incrementalDeltaY);
        }
    }


    private void Paint(
        IntPtr windowHandle)
    {
        IntPtr deviceContext =
            BeginPaint(
                windowHandle,
                out PaintStruct paint);


        if (
            deviceContext ==
            IntPtr.Zero)
        {
            return;
        }


        try
        {
            GetClientRect(
                windowHandle,
                out NativeRect client);


            IntPtr backgroundBrush =
                CreateSolidBrush(
                    0x00171411);

            IntPtr borderBrush =
                CreateSolidBrush(
                    0x00403A33);

            IntPtr pressedBrush =
                CreateSolidBrush(
                    0x00302A26);


            try
            {
                FillRect(
                    deviceContext,
                    ref client,
                    backgroundBrush);


                FrameRect(
                    deviceContext,
                    ref client,
                    borderBrush);


                if (
                    _pressedRegion !=
                    RegionNone)
                {
                    NativeRect pressedRectangle =
                        GetRegionRectangle(
                            _pressedRegion,
                            client);


                    FillRect(
                        deviceContext,
                        ref pressedRectangle,
                        pressedBrush);
                }


                SetBkMode(
                    deviceContext,
                    1);


                DrawRegionText(
                    deviceContext,
                    client,
                    RegionDrag,
                    "::",
                    0x00B5A38C);


                DrawRegionText(
                    deviceContext,
                    client,
                    RegionMenu,
                    "M",
                    0x007D6F62);


                DrawRegionText(
                    deviceContext,
                    client,
                    RegionClose,
                    "X",
                    0x00B5A38C);


                DrawRegionText(
                    deviceContext,
                    client,
                    RegionDev,
                    "D",
                    0x00FFEB6E);
            }
            finally
            {
                DeleteObject(
                    backgroundBrush);

                DeleteObject(
                    borderBrush);

                DeleteObject(
                    pressedBrush);
            }
        }
        finally
        {
            EndPaint(
                windowHandle,
                ref paint);
        }
    }


    private static void DrawRegionText(
        IntPtr deviceContext,
        NativeRect client,
        int region,
        string text,
        uint color)
    {
        NativeRect rectangle =
            GetRegionRectangle(
                region,
                client);


        SetTextColor(
            deviceContext,
            color);


        DrawText(
            deviceContext,
            text,
            -1,
            ref rectangle,
            0x00000001 |
            0x00000004 |
            0x00000020);
    }


    private static NativeRect GetRegionRectangle(
        int region,
        NativeRect client)
    {
        int dragRight =
            Math.Min(
                client.Right,
                38);

        int menuRight =
            Math.Min(
                client.Right,
                66);

        int closeRight =
            Math.Min(
                client.Right,
                94);


        return region switch
        {
            RegionDrag =>
                new NativeRect
                {
                    Left =
                        0,

                    Top =
                        0,

                    Right =
                        dragRight,

                    Bottom =
                        client.Bottom
                },

            RegionMenu =>
                new NativeRect
                {
                    Left =
                        dragRight,

                    Top =
                        0,

                    Right =
                        menuRight,

                    Bottom =
                        client.Bottom
                },

            RegionClose =>
                new NativeRect
                {
                    Left =
                        menuRight,

                    Top =
                        0,

                    Right =
                        closeRight,

                    Bottom =
                        client.Bottom
                },

            RegionDev =>
                new NativeRect
                {
                    Left =
                        closeRight,

                    Top =
                        0,

                    Right =
                        client.Right,

                    Bottom =
                        client.Bottom
                },

            _ =>
                client
        };
    }


    private static int GetRegion(
        int x)
    {
        if (
            x <
            0)
        {
            return RegionNone;
        }


        if (
            x <
            38)
        {
            return RegionDrag;
        }


        if (
            x <
            66)
        {
            return RegionMenu;
        }


        if (
            x <
            94)
        {
            return RegionClose;
        }


        if (
            x <
            WidthPixels)
        {
            return RegionDev;
        }


        return RegionNone;
    }


    private static int GetSignedLowWord(
        IntPtr value)
    {
        return unchecked(
            (short)(
                value.ToInt64() &
                0xFFFF));
    }


    private static IntPtr WindowProcedureRouter(
        IntPtr windowHandle,
        uint message,
        IntPtr wordParameter,
        IntPtr longParameter)
    {
        NativeMaintenanceControls? controls =
            _activeControls;


        if (
            controls is not null)
        {
            return controls.HandleWindowMessage(
                windowHandle,
                message,
                wordParameter,
                longParameter);
        }


        return DefWindowProc(
            windowHandle,
            message,
            wordParameter,
            longParameter);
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

                ClassName =
                    WindowClassName
            };


        ushort atom =
            RegisterClassEx(
                ref windowClass);


        if (
            atom ==
            0)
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


    [StructLayout(
        LayoutKind.Sequential)]
    private struct NativePoint
    {
        public int X;

        public int Y;
    }


    [StructLayout(
        LayoutKind.Sequential)]
    private struct NativeRect
    {
        public int Left;

        public int Top;

        public int Right;

        public int Bottom;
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

        [MarshalAs(
            UnmanagedType.LPWStr)]
        public string? MenuName;

        [MarshalAs(
            UnmanagedType.LPWStr)]
        public string ClassName;

        public IntPtr SmallIcon;
    }


    [StructLayout(
        LayoutKind.Sequential)]
    private struct PaintStruct
    {
        public IntPtr DeviceContext;

        [MarshalAs(
            UnmanagedType.Bool)]
        public bool Erase;

        public NativeRect PaintRectangle;

        [MarshalAs(
            UnmanagedType.Bool)]
        public bool Restore;

        [MarshalAs(
            UnmanagedType.Bool)]
        public bool IncrementalUpdate;

        [MarshalAs(
            UnmanagedType.ByValArray,
            SizeConst = 32)]
        public byte[] Reserved;
    }


    [UnmanagedFunctionPointer(
        CallingConvention.Winapi)]
    private delegate IntPtr WindowProcedure(
        IntPtr windowHandle,
        uint message,
        IntPtr wordParameter,
        IntPtr longParameter);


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
        "user32.dll")]
    private static extern IntPtr GetForegroundWindow();


    [DllImport(
        "user32.dll")]
    [return: MarshalAs(
        UnmanagedType.Bool)]
    private static extern bool SetForegroundWindow(
        IntPtr windowHandle);


    [DllImport(
        "user32.dll")]
    [return: MarshalAs(
        UnmanagedType.Bool)]
    private static extern bool IsWindow(
        IntPtr windowHandle);


    [DllImport(
        "user32.dll")]
    private static extern IntPtr SetCapture(
        IntPtr windowHandle);


    [DllImport(
        "user32.dll")]
    [return: MarshalAs(
        UnmanagedType.Bool)]
    private static extern bool ReleaseCapture();


    [DllImport(
        "user32.dll")]
    [return: MarshalAs(
        UnmanagedType.Bool)]
    private static extern bool GetCursorPos(
        out NativePoint point);


    [DllImport(
        "user32.dll")]
    [return: MarshalAs(
        UnmanagedType.Bool)]
    private static extern bool GetWindowRect(
        IntPtr windowHandle,
        out NativeRect rectangle);


    [DllImport(
        "user32.dll")]
    private static extern short GetAsyncKeyState(
        int virtualKey);


    [DllImport(
        "user32.dll")]
    private static extern UIntPtr SetTimer(
        IntPtr windowHandle,
        UIntPtr timerId,
        uint intervalMilliseconds,
        IntPtr timerProcedure);


    [DllImport(
        "user32.dll")]
    [return: MarshalAs(
        UnmanagedType.Bool)]
    private static extern bool KillTimer(
        IntPtr windowHandle,
        UIntPtr timerId);


    [DllImport(
        "user32.dll")]
    [return: MarshalAs(
        UnmanagedType.Bool)]
    private static extern bool DestroyWindow(
        IntPtr windowHandle);


    [DllImport(
        "user32.dll")]
    [return: MarshalAs(
        UnmanagedType.Bool)]
    private static extern bool PostMessage(
        IntPtr windowHandle,
        uint message,
        IntPtr wordParameter,
        IntPtr longParameter);


    [DllImport(
        "user32.dll")]
    private static extern void PostQuitMessage(
        int exitCode);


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
        "user32.dll",
        EntryPoint = "DefWindowProcW")]
    private static extern IntPtr DefWindowProc(
        IntPtr windowHandle,
        uint message,
        IntPtr wordParameter,
        IntPtr longParameter);


    [DllImport(
        "user32.dll")]
    private static extern IntPtr BeginPaint(
        IntPtr windowHandle,
        out PaintStruct paint);


    [DllImport(
        "user32.dll")]
    [return: MarshalAs(
        UnmanagedType.Bool)]
    private static extern bool EndPaint(
        IntPtr windowHandle,
        ref PaintStruct paint);


    [DllImport(
        "user32.dll")]
    [return: MarshalAs(
        UnmanagedType.Bool)]
    private static extern bool GetClientRect(
        IntPtr windowHandle,
        out NativeRect rectangle);


    [DllImport(
        "user32.dll")]
    [return: MarshalAs(
        UnmanagedType.Bool)]
    private static extern bool InvalidateRect(
        IntPtr windowHandle,
        IntPtr rectangle,
        bool erase);


    [DllImport(
        "gdi32.dll")]
    private static extern IntPtr CreateSolidBrush(
        uint color);


    [DllImport(
        "user32.dll")]
    private static extern int FillRect(
        IntPtr deviceContext,
        ref NativeRect rectangle,
        IntPtr brush);


    [DllImport(
        "user32.dll")]
    private static extern int FrameRect(
        IntPtr deviceContext,
        ref NativeRect rectangle,
        IntPtr brush);


    [DllImport(
        "gdi32.dll")]
    [return: MarshalAs(
        UnmanagedType.Bool)]
    private static extern bool DeleteObject(
        IntPtr graphicsObject);


    [DllImport(
        "gdi32.dll")]
    private static extern int SetBkMode(
        IntPtr deviceContext,
        int mode);


    [DllImport(
        "gdi32.dll")]
    private static extern uint SetTextColor(
        IntPtr deviceContext,
        uint color);


    [DllImport(
        "user32.dll",
        EntryPoint = "DrawTextW",
        CharSet = CharSet.Unicode)]
    private static extern int DrawText(
        IntPtr deviceContext,
        string text,
        int characterCount,
        ref NativeRect rectangle,
        uint format);
}