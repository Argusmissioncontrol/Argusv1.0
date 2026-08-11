using System;
using System.Windows;
using System.Windows.Media;
using Argus.MissionControl.Controls;

namespace Argus.MissionControl.Views;

public partial class MainWindow
{
    private NativeMaintenanceControls? _nativeMaintenanceControls;

    // Floating presentation displacement in physical screen pixels.
    //
    // The Composition Eye consumes physical screen pixels directly.
    //
    // WPF presentation surfaces convert this displacement back to DIPs
    // when they need to follow the floating presentation.
    private int _floatingOffsetX;

    private int _floatingOffsetY;

    private bool _floatingPresentationStarted;


    private void StartFloatingPresentation()
    {
        if (_floatingPresentationStarted)
        {
            return;
        }


        _floatingPresentationStarted =
            true;


        Point initialPosition =
            GetNativeMaintenancePosition();


        _nativeMaintenanceControls =
            new NativeMaintenanceControls(
                dragDelta:
                    (deltaX, deltaY) =>
                    {
                        Dispatcher.BeginInvoke(
                            new Action(
                                () =>
                                {
                                    MoveFloatingPresentationBy(
                                        deltaX,
                                        deltaY);
                                }));
                    },

                dragCompleted:
                    () =>
                    {
                        // Dev Console does not need to surf beside the Eye
                        // during every drag frame.
                        //
                        // Reposition it once after the floating presentation
                        // reaches its new resting position.

                        Dispatcher.BeginInvoke(
                            new Action(
                                PositionFloatingDevConsole));
                    },

                closeRequested:
                    () =>
                    {
                        Dispatcher.BeginInvoke(
                            new Action(
                                Close));
                    },

                devConsoleRequested:
                    () =>
                    {
                        Dispatcher.BeginInvoke(
                            new Action(
                                ToggleFloatingDevConsole));
                    });


        _nativeMaintenanceControls.Start(
            (int)Math.Round(
                initialPosition.X),

            (int)Math.Round(
                initialPosition.Y));


        // MainWindow remains the parked/invisible orchestration scaffold.
        //
        // If its geometry changes for some other legitimate reason,
        // recalculate the floating presentation relative to that base.
        LocationChanged +=
            (_, _) =>
            {
                RefreshFloatingPresentation();
            };


        SizeChanged +=
            (_, _) =>
            {
                RefreshFloatingPresentation();
            };


        Closed +=
            (_, _) =>
            {
                _nativeMaintenanceControls?.Dispose();

                _nativeMaintenanceControls =
                    null;
            };
    }


    private void MoveFloatingPresentationBy(
        int deltaX,
        int deltaY)
    {
        if (
            deltaX == 0 &&
            deltaY == 0)
        {
            return;
        }


        _floatingOffsetX +=
            deltaX;

        _floatingOffsetY +=
            deltaY;


        RefreshFloatingPresentation();
    }


    private void RefreshFloatingPresentation()
    {
        // Only surfaces that genuinely need live movement participate here.
        //
        // Dev Console deliberately does not.
        //
        // Live-moving the WPF Dev Console during native drag produced
        // unstable presentation behaviour during the Floating Eye pilot.

        PositionFloatingCompositionEye();

        PositionNativeMaintenanceControls();
    }


    private void PositionFloatingCompositionEye()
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
                topLeft.X +
                _floatingOffsetX);


        int y =
            (int)Math.Round(
                topLeft.Y +
                _floatingOffsetY);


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


    private Point GetNativeMaintenancePosition()
    {
        DpiScale dpi =
            VisualTreeHelper.GetDpi(
                this);


        double mainWindowWidth =
            ActualWidth > 0.0
                ? ActualWidth
                : Width;


        double nativeControlWidthDips =
            NativeMaintenanceControls.WidthPixels /
            dpi.DpiScaleX;


        const double rightInsetDips =
            15.0;

        const double topInsetDips =
            12.5;


        Point basePosition =
            PointToScreen(
                new Point(
                    mainWindowWidth -
                    nativeControlWidthDips -
                    rightInsetDips,

                    topInsetDips));


        return new Point(
            basePosition.X +
            _floatingOffsetX,

            basePosition.Y +
            _floatingOffsetY);
    }


    private void PositionNativeMaintenanceControls()
    {
        if (
            _nativeMaintenanceControls is
            null)
        {
            return;
        }


        Point position =
            GetNativeMaintenancePosition();


        _nativeMaintenanceControls.SetPosition(
            (int)Math.Round(
                position.X),

            (int)Math.Round(
                position.Y));
    }


    private void ToggleFloatingDevConsole()
    {
        ToggleDevConsole();

        PositionFloatingDevConsole();
    }


    private void PositionFloatingDevConsole()
    {
        if (
            !_isDevConsoleOpen ||
            _devConsoleWindow is null)
        {
            return;
        }


        // Existing Mission Control logic remains responsible for Dev Console
        // size and its normal base placement.
        //
        // Floating presentation adds only the accepted screen displacement.
        PositionDevConsoleWindow();


        DpiScale dpi =
            VisualTreeHelper.GetDpi(
                this);


        double offsetXDips =
            _floatingOffsetX /
            dpi.DpiScaleX;


        double offsetYDips =
            _floatingOffsetY /
            dpi.DpiScaleY;


        _devConsoleWindow.Left +=
            offsetXDips;


        _devConsoleWindow.Top +=
            offsetYDips;
    }
}