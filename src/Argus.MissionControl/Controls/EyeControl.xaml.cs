using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Argus.MissionControl.Models;
using System.Windows.Shapes;

namespace Argus.MissionControl.Controls;

public partial class EyeControl : UserControl
{
    private List<Path> _outerCompanionRing = [];
    private List<Path> _outerGhostRing = [];
    private List<Path> _primaryRing = [];
    private List<Path> _innerGhostRing = [];
    private List<Path> _secondaryRing = [];
    private List<Path> _hairlineRing = [];
    private void BuildCalibrationTicks()
    {
        // Operation INSTRUMENTATION:
        //
        // The Tick Ring uses only two levels of hierarchy:
        //
        // - ordinary calibration ticks
        // - four subtly emphasized cardinal ticks
        //
        // Cardinal ticks keep the same length as every other mark.
        // They differ only slightly in thickness and brightness so the
        // ring reads as navigation instrumentation rather than a gunsight.

        const int tickCount = 48;
        const double center = 37.0;
        const double outerRadius = 35.0;
        const double tickLength = 3.0;

        CalibrationTickLayer.Children.Clear();

        for (int index = 0; index < tickCount; index++)
        {
            bool isCardinalTick =
                index == 0 ||
                index == tickCount / 4 ||
                index == tickCount / 2 ||
                index == tickCount * 3 / 4;

            double angleDegrees =
                index * (360.0 / tickCount);

            double angleRadians =
                angleDegrees * Math.PI / 180.0;

            double innerRadius =
                outerRadius - tickLength;

            double cosine = Math.Cos(angleRadians);
            double sine = Math.Sin(angleRadians);

            var tick = new Line
            {
                X1 = center + innerRadius * cosine,
                Y1 = center + innerRadius * sine,
                X2 = center + outerRadius * cosine,
                Y2 = center + outerRadius * sine,

                Stroke = new SolidColorBrush(
                    isCardinalTick
                        ? Color.FromRgb(105, 218, 250)
                        : Color.FromRgb(78, 207, 255)),

                StrokeThickness =
                    isCardinalTick
                        ? 1.0
                        : 0.8,

                Opacity =
                    isCardinalTick
                        ? 0.62
                        : 0.52,

                StrokeStartLineCap = PenLineCap.Round,
                StrokeEndLineCap = PenLineCap.Round
            };

            CalibrationTickLayer.Children.Add(tick);
        }
    }
    private void BuildGeneratedRings()
    {
        GeneratedRingLayer.Children.Clear();

        Brush ghostBrush =
            new SolidColorBrush(Color.FromArgb(45, 110, 225, 255));

        Brush primaryBrush =
            new SolidColorBrush(Color.FromArgb(255, 110, 235, 255));

        Brush secondaryBrush =
            new SolidColorBrush(Color.FromArgb(140, 100, 220, 255));

        // Outer fragmented companion
        _outerCompanionRing = BuildRing(
            radius: 98,
            thickness: 0.9,
            brush: secondaryBrush,
            segments:
            [
                (18d, 82d),
            (112d, 170d),
            (212d, 330d)
            ]);

        // Outer companion ring
        _outerGhostRing = BuildRing(
            radius: 102,
            thickness: 0.45,
            brush: ghostBrush,
            segments:
            [
                (8d, 352d)
            ]);

        // Outer ghost ring
        BuildRing(
            radius: 72,
            thickness: 0.7,
            brush: ghostBrush,
            segments:
            [
                (6d, 354d)
            ]);

        // Primary fragmented ring
        _primaryRing = BuildRing(
            radius: 69,
            thickness: 2.2,
            brush: primaryBrush,
            segments:
            [
                (18d, 110d),
            (145d, 198d),
            (228d, 338d)
            ]);

        // Inner ghost ring
        _innerGhostRing = BuildRing(
            radius: 66,
            thickness: 0.6,
            brush: ghostBrush,
            segments:
            [
                (12d, 348d)
            ]);

        // Secondary fragmented ring
        _secondaryRing = BuildRing(
            radius: 63,
            thickness: 1.3,
            brush: secondaryBrush,
            segments:
            [
                (42d, 148d),
            (188d, 320d)
            ]);

        // Hairline guide ring
        _hairlineRing = BuildRing(
            radius: 60,
            thickness: 0.55,
            brush: ghostBrush,
            segments:
            [
                (4d, 356d)
            ]);
    }

   
    private List<Path> BuildRing(
     double radius,
     double thickness,
     Brush brush,
     params (double Start, double End)[] segments)
    {
        List<Path> paths = [];

        foreach (var segment in segments)
        {
            Path path = AddRingSegment(
                GeneratedRingLayer,
                110,
                radius,
                segment.Start,
                segment.End,
                thickness,
                brush);

            paths.Add(path);
        }

        return paths;
    }

    private Path AddRingSegment(
    Canvas layer,
    double center,
    double radius,
    double startAngle,
    double endAngle,
    double thickness,
    Brush stroke)
    {
        Point Polar(double angle)
        {
            double radians = angle * Math.PI / 180.0;

            return new Point(
                center + radius * Math.Cos(radians),
                center + radius * Math.Sin(radians));
        }

        Path path = new()
        {
            Stroke = stroke,
            StrokeThickness = thickness,
            StrokeStartLineCap = PenLineCap.Round,
            StrokeEndLineCap = PenLineCap.Round,
            Data = new PathGeometry
            {
                Figures =
            {
                new PathFigure
                {
                    StartPoint = Polar(startAngle),
                    Segments =
                    {
                        new ArcSegment
                        {
                            Point = Polar(endAngle),
                            Size = new Size(radius, radius),
                            SweepDirection = SweepDirection.Clockwise,
                            IsLargeArc = (endAngle - startAngle) > 180
                        }
                    }
                }
            }
            }
        };

        layer.Children.Add(path);

        return path;
    }

    public static readonly DependencyProperty StateProperty =
        DependencyProperty.Register(
            nameof(State),
            typeof(EyeState),
            typeof(EyeControl),
            new PropertyMetadata(
                EyeState.Ready,
                OnStateChanged));

    public EyeState State
    {
        get => (EyeState)GetValue(StateProperty);
        set => SetValue(StateProperty, value);
    }

    public EyeControl()
    {
        InitializeComponent();

        BuildGeneratedRings();
        BuildCalibrationTicks();


        ApplyState(State);
    }

    private static void OnStateChanged(
        DependencyObject dependencyObject,
        DependencyPropertyChangedEventArgs e)
    {
        if (dependencyObject is not EyeControl eyeControl ||
            e.NewValue is not EyeState newState)
        {
            return;
        }

        eyeControl.ApplyState(newState);
    }


    private void ApplyState(EyeState state)
    {
        // Operation AWAKENING:
        //
        // External systems choose the EyeState.
        // EyeControl owns how that state is visually expressed.

        ToolTip = $"ARGUS Eye: {state}";

        switch (state)
        {
            case EyeState.Offline:
                EyeVisualRoot.Opacity = 0.15;
                SetScale(0.90);
                break;

            case EyeState.Initializing:
                EyeVisualRoot.Opacity = 0.45;
                SetScale(0.94);
                break;

            case EyeState.Ready:
                EyeVisualRoot.Opacity = 1.00;
                SetScale(1.00);
                break;

            case EyeState.Listening:
                EyeVisualRoot.Opacity = 1.00;
                SetScale(1.06);
                break;

            case EyeState.SignalDetected:
                EyeVisualRoot.Opacity = 1.00;
                SetScale(1.10);
                break;

            case EyeState.Speaking:
                EyeVisualRoot.Opacity = 0.85;
                SetScale(1.04);
                break;

            case EyeState.Alert:
                EyeVisualRoot.Opacity = 1.00;
                SetScale(1.14);
                break;

            default:
                EyeVisualRoot.Opacity = 1.00;
                SetScale(1.00);
                break;
        }

    }


    private void SetScale(double scale)
    {
        EyeScale.ScaleX = scale;
        EyeScale.ScaleY = scale;
    }

}