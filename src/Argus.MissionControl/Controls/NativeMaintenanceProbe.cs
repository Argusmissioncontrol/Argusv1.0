using System.Runtime.InteropServices;

namespace Argus.MissionControl.Controls;

internal sealed class NativeMaintenanceProbe : IDisposable
{
    private const string WindowClassName =
        "ARGUS.NativeMaintenanceProbe";


    private const uint WsPopup =
        0x80000000;

    private const uint WsExTopmost =
        0x00000008;

    private const uint WsExToolWindow =
        0x00000080;

    private const uint WsExNoActivate =
        0x08000000;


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


    private const int MaNoActivate =
        3;

    private const int VkLButton =
        0x01;


    private const uint SwpNoSize =
        0x0001;

    private const uint SwpNoActivate =
        0x0010;


    private static readonly IntPtr HwndTopmost =
        new(-1);


    private static readonly WindowProcedure WindowProcedureInstance =
        WindowProcedureRouter;


    private static NativeMaintenanceProbe? _activeProbe;


    private readonly Thread _thread;

    private readonly ManualResetEventSlim _started =
        new(false);


    private IntPtr _windowHandle =
        IntPtr.Zero;


    private bool _isDragging;

    private NativePoint _dragStartCursor;

    private int _dragStartLeft;

    private int _dragStartTop;


    private int _initialX;

    private int _initialY;


    public NativeMaintenanceProbe()
    {
        _thread =
            new Thread(
                Run)
            {
                IsBackground =
                    true,

                Name =
                    "ARGUS Native Maintenance Probe"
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
                "Native maintenance probe did not start.");
        }


        if (
            _windowHandle ==
            IntPtr.Zero)
        {
            throw new InvalidOperationException(
                "Native maintenance probe failed to create its window.");
        }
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


        if (
            _thread.IsAlive)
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


            _activeProbe =
                this;


            IntPtr module =
                GetModuleHandle(
                    null);


            _windowHandle =
                CreateWindowEx(
                    WsExTopmost |
                    WsExToolWindow |
                    WsExNoActivate,

                    WindowClassName,
                    "ARGUS NATIVE DRAG TEST",

                    WsPopup,

                    _initialX,
                    _initialY,

                    220,
                    42,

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

            _activeProbe =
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

                // Receive mouse input but never activate ARGUS.
                return new IntPtr(
                    MaNoActivate);


            case WmLButtonDown:

                if (
                    GetCursorPos(
                        out NativePoint cursor) &&
                    GetWindowRect(
                        windowHandle,
                        out NativeRect rectangle))
                {
                    _dragStartCursor =
                        cursor;

                    _dragStartLeft =
                        rectangle.Left;

                    _dragStartTop =
                        rectangle.Top;

                    _isDragging =
                        true;


                    SetTimer(
                        windowHandle,
                        1,
                        16,
                        IntPtr.Zero);
                }


                return IntPtr.Zero;


            case WmTimer:

                if (!_isDragging)
                {
                    return IntPtr.Zero;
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
                        1);


                    return IntPtr.Zero;
                }


                if (
                    GetCursorPos(
                        out NativePoint currentCursor))
                {
                    int deltaX =
                        currentCursor.X -
                        _dragStartCursor.X;

                    int deltaY =
                        currentCursor.Y -
                        _dragStartCursor.Y;


                    SetWindowPos(
                        windowHandle,
                        HwndTopmost,
                        _dragStartLeft + deltaX,
                        _dragStartTop + deltaY,
                        0,
                        0,
                        SwpNoSize |
                        SwpNoActivate);
                }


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


    private static void Paint(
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
                out NativeRect rectangle);


            IntPtr backgroundBrush =
                CreateSolidBrush(
                    0x00171411);


            IntPtr borderBrush =
                CreateSolidBrush(
                    0x00FFCF47);


            try
            {
                FillRect(
                    deviceContext,
                    ref rectangle,
                    backgroundBrush);


                FrameRect(
                    deviceContext,
                    ref rectangle,
                    borderBrush);


                SetBkMode(
                    deviceContext,
                    1);


                SetTextColor(
                    deviceContext,
                    0x00FFCF47);


                NativeRect textRectangle =
                    rectangle;


                DrawText(
                    deviceContext,
                    "ARGUS NATIVE DRAG TEST",
                    -1,
                    ref textRectangle,
                    0x00000001 |
                    0x00000004 |
                    0x00000020);
            }
            finally
            {
                DeleteObject(
                    backgroundBrush);

                DeleteObject(
                    borderBrush);
            }
        }
        finally
        {
            EndPaint(
                windowHandle,
                ref paint);
        }
    }


    private static IntPtr WindowProcedureRouter(
        IntPtr windowHandle,
        uint message,
        IntPtr wordParameter,
        IntPtr longParameter)
    {
        NativeMaintenanceProbe? probe =
            _activeProbe;


        if (
            probe is not null)
        {
            return probe.HandleWindowMessage(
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