using Microsoft.UI.Xaml;

namespace Argus_EyePrototype;

public partial class App :
    Application
{
    private MainWindow? _window;

    private NativeCompositionProbe? _nativeProbe;

    private NativeEyeHost? _nativeEye;


    public App()
    {
        InitializeComponent();
    }


    protected override void OnLaunched(
        LaunchActivatedEventArgs args)
    {
        if (
            HasArgument(
                "--native-probe"))
        {
            _nativeProbe =
                new NativeCompositionProbe();


            _nativeProbe.Show();

            return;
        }


        if (
            HasArgument(
                "--field-guide-preview"))
        {
            _window =
                new MainWindow(
                    null);


            // Explicit development catalogue preview.
            //
            // Do not apply the production overlay configuration here:
            // that path deliberately hides the window until Mission
            // Control supplies presentation bounds and visibility.

            _window.Activate();

            return;
        }


        string? pipeName =
            ReadArgument(
                "--pipe");


        if (
            !string.IsNullOrWhiteSpace(
                pipeName))
        {
            IntPtr ownerWindowHandle =
                ReadWindowHandle(
                    "--owner-hwnd");


            _nativeEye =
                new NativeEyeHost(
                    pipeName,
                    ownerWindowHandle);


            _nativeEye.Start();

            return;
        }


        // Manual development / rollback path only.
        //
        // Mission Control production integration always supplies --pipe and
        // therefore never creates the opaque WinUI top-level Window.

        _window =
            new MainWindow(
                null);


        _window.Activate();

        _window.ConfigureOverlayWindow();

        _window.StartPresentationBridge();
    }


    private static bool HasArgument(
        string expected)
    {
        return
            ReadArgument(
                expected)
            is not null;
    }


    private static string? ReadArgument(
        string expected)
    {
        string[] arguments =
            Environment.GetCommandLineArgs();


        for (
            int index = 0;
            index < arguments.Length;
            index++)
        {
            if (
                !string.Equals(
                    arguments[index],
                    expected,
                    StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }


            if (
                index + 1 <
                arguments.Length &&
                !arguments[index + 1]
                    .StartsWith(
                        "--",
                        StringComparison.Ordinal))
            {
                return arguments[
                    index + 1];
            }


            // Flag-style argument such as --native-probe.
            return string.Empty;
        }


        return null;
    }


    private static IntPtr ReadWindowHandle(
        string argumentName)
    {
        string? value =
            ReadArgument(
                argumentName);


        if (
            value is null ||
            !long.TryParse(
                value,
                out long numericHandle))
        {
            return IntPtr.Zero;
        }


        return new IntPtr(
            numericHandle);
    }
}
