using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using Argus.MissionControl.Views;


namespace Argus.MissionControl.Controls;

public partial class OverlayControls : Window
{
    private const int WmNcLButtonDown = 0x00A1;
    private const int HtCaption = 0x0002;

    [DllImport("user32.dll")]
    private static extern bool ReleaseCapture();

    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(
        IntPtr windowHandle,
        int message,
        IntPtr wordParameter,
        IntPtr longParameter);

    public OverlayControls()
    {
        InitializeComponent();
    }

    private void DragHandle_MouseLeftButtonDown(
        object sender,
        MouseButtonEventArgs e)
    {
        if (e.ButtonState != MouseButtonState.Pressed ||
            Owner is null)
        {
            return;
        }

        var ownerHandle = new WindowInteropHelper(Owner).Handle;

        ReleaseCapture();

        SendMessage(
            ownerHandle,
            WmNcLButtonDown,
            new IntPtr(HtCaption),
            IntPtr.Zero);
    }


    private void CloseButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        Owner?.Close();
    }

    private void ConversationButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        if (Owner is MainWindow mainWindow)
        {
            mainWindow.ToggleConversationMode();
        }
    }
    private void DevConsoleButton_Click(
    object sender,
    RoutedEventArgs e)
    {
        if (Owner is MainWindow mainWindow)
        {
            mainWindow.ToggleDevConsole();
        }
    }

}