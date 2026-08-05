using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;

namespace Argus.MissionControl.Views;

public partial class DevConsoleWindow : Window
{
    private const int MaximumDiagnosticRows =
        500;

    private const int GwlExStyle =
        -20;

    private const int WsExTransparent =
        0x00000020;

    private const int WsExNoActivate =
        0x08000000;

    private const uint SwpNoSize =
        0x0001;

    private const uint SwpNoMove =
        0x0002;

    private const uint SwpNoZOrder =
        0x0004;

    private const uint SwpFrameChanged =
        0x0020;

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

    public DevConsoleWindow()
    {
        InitializeComponent();
    }

    protected override void OnSourceInitialized(
        EventArgs e)
    {
        base.OnSourceInitialized(
            e);

        IntPtr windowHandle =
            new WindowInteropHelper(
                this).Handle;

        EnableClickThrough(
            windowHandle);
    }

    private static void EnableClickThrough(
        IntPtr windowHandle)
    {
        long currentStyle =
            GetWindowLongPtr64(
                windowHandle,
                GwlExStyle)
            .ToInt64();

        currentStyle |=
            WsExTransparent;

        currentStyle |=
            WsExNoActivate;

        SetWindowLongPtr64(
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

    public void AddDiagnostic(
        DateTimeOffset timestamp,
        string category,
        string message)
    {
        var diagnosticRow =
            new Grid
            {
                Margin =
                    new Thickness(
                        0,
                        1,
                        0,
                        1)
            };

        diagnosticRow.ColumnDefinitions.Add(
            new ColumnDefinition
            {
                Width =
                    new GridLength(
                        72)
            });

        diagnosticRow.ColumnDefinitions.Add(
            new ColumnDefinition
            {
                Width =
                    new GridLength(
                        1,
                        GridUnitType.Star)
            });

        var categoryText =
            new TextBlock
            {
                Text =
                    $"{category} >",

                Foreground =
                    new BrushConverter()
                        .ConvertFromString(
                            "#8CA3B5")
                        as Brush
                    ?? Brushes.White,

                FontFamily =
                    new FontFamily(
                        "Consolas"),

                FontSize =
                    10,

                FontWeight =
                    FontWeights.SemiBold,

                VerticalAlignment =
                    VerticalAlignment.Top
            };

        var diagnosticText =
            new TextBlock
            {
                Text =
                    $"{timestamp:HH:mm:ss}  {message}",

                Foreground =
                    new BrushConverter()
                        .ConvertFromString(
                            "#D7E8F0")
                        as Brush
                    ?? Brushes.White,

                FontFamily =
                    new FontFamily(
                        "Consolas"),

                FontSize =
                    10,

                TextWrapping =
                    TextWrapping.Wrap
            };

        Grid.SetColumn(
            categoryText,
            0);

        Grid.SetColumn(
            diagnosticText,
            1);

        diagnosticRow.Children.Add(
            categoryText);

        diagnosticRow.Children.Add(
            diagnosticText);

        DevConsoleHistory.Children.Add(
            diagnosticRow);

        while (
            DevConsoleHistory.Children.Count >
            MaximumDiagnosticRows)
        {
            DevConsoleHistory.Children.RemoveAt(
                0);
        }

        Dispatcher.BeginInvoke(
            DevConsoleScrollViewer.ScrollToEnd,
            DispatcherPriority.Background);
    }

    public void ClearDiagnostics()
    {
        DevConsoleHistory.Children.Clear();
    }
}