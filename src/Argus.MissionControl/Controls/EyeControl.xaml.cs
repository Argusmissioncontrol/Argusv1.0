using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Argus.MissionControl.Models;
using System.Windows.Shapes;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using Argus.MissionControl.Presentation;

namespace Argus.MissionControl.Controls;

public partial class EyeControl : UserControl
{
    private List<Path> _outerCompanionRing = [];
    // Operation LIFEBLOOD:
    //
    // Independent emitted-light layer for the outer structural ring.
    // The structure moves during boot; this layer communicates powered presence.
    private List<Path> _outerEnergyLayer = [];
    private List<Path> _outerGhostRing = [];
    private List<Path> _middleGhostRing = [];
    private List<Path> _primaryRing = [];
    private List<Path> _innerGhostRing = [];
    private List<Path> _secondaryRing = [];
    // Operation LIFEBLOOD:
    //
    // Independent emitted-light layer for the secondary structural ring.
    private List<Path> _secondaryEnergyLayer = [];
    private List<Path> _hairlineRing = [];
    // Operation CONSTELLATION:
    // Deliberately positioned reference points that enrich the Sensor Core
    // without introducing another complete ring.
    // Operation PULSE:
    // Tracks only the glow underlays of the primary structural ring.
    private List<Path> _primaryRingGlowPaths = [];
    // Operation CURRENT:
    //
    // Physical pulse halos are collected first, then grouped into
    // higher-level visual energy regions after ring construction.

    private List<Ellipse> _calibrationDots = [];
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
    public void ApplyVisualRequest(VisualRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        VisualResolution resolution =
            VisualStateResolver.Resolve(request);

        State = resolution.State;

        ApplyVisualResponse(resolution.Response);
    }
    private void ApplyVisualResponse(VisualResponse response)
    {
        // Operation PRESENCE:
        //
        // Semantic meaning has already been established upstream.
        //
        // EyeControl owns only how that accepted visual meaning appears.

        if (response.Kind == VisualResponseKind.None)
        {
            return;
        }

        RenderSemanticVisualResponse(response);
    }
    private void BuildGeneratedRings()
    {
        GeneratedRingLayer.Children.Clear();
        _outerEnergyLayer.Clear();
        _secondaryEnergyLayer.Clear();
        _primaryRingGlowPaths.Clear();


        Brush ghostBrush =
            new SolidColorBrush(Color.FromArgb(45, 110, 225, 255));

        Brush primaryBrush =
            new SolidColorBrush(Color.FromArgb(255, 110, 235, 255));

        Brush secondaryBrush =
            new SolidColorBrush(Color.FromArgb(140, 100, 220, 255));

        // Outer fragmented companion
        // Outer fragmented companion energy layer.
        //
        // This is deliberately built before the structural stroke so the sharp
        // machinery remains visually above its emitted light.
        _outerEnergyLayer = BuildStaticEnergyRing(
            radius: 98,
            thickness: 0.9,
            brush: secondaryBrush,
            energyScale: 3.00,
            segments:
            [
                (14.72d, 85.28d),
        (109.03d, 172.97d),
        (205.96d, 336.04d)
            ]);

        // Outer fragmented companion structure
        _outerCompanionRing = BuildRing(
            radius: 98,
            thickness: 0.9,
            brush: secondaryBrush,
            segments:
            [
                (14.72d, 85.28d),
        (109.03d, 172.97d),
        (205.96d, 336.04d)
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

        // Middle ghost ring
        _middleGhostRing = BuildRing(
            radius: 72,
            thickness: 0.7,
            brush: ghostBrush,
            segments:
            [
                (6d, 354d)
            ]);

        // Primary fragmented ring
        _primaryRing = BuildSegmentedRing(
    radius: 69,
    thickness: 1.7,
    brush: primaryBrush,
    segments:
    [
        (13.29d, 114.71d),
        (142.29d, 200.71d),
        (222.37d, 343.63d)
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
        _secondaryEnergyLayer = BuildStaticEnergyRing(
            radius: 63,
            thickness: 1.15,
            brush: secondaryBrush,
            energyScale: 3.0,
            segments:
            [
                (36.57d, 153.43d),
        (181.24d, 326.76d)
            ]);

        // Secondary fragmented ring
        _secondaryRing = BuildRing(
            radius: 63,
            thickness: 1.15,
            brush: secondaryBrush,
            segments:
            [
                (36.57d, 153.43d),
            (181.24d, 326.76d)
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

        BuildCalibrationDots();
        BuildRingBeadClusters();
    }



    // Operation LIFEBLOOD:
    //
    // Builds emitted light independently from structural ring geometry.
    //
    // Unlike AddIlluminatedRingSegment, this helper creates no event pulse halo
    // and does not register paths with the old primary-ring pulse system.
    // It exists specifically for quiet, persistent energy presence.
    private List<Path> BuildStaticEnergyRing(
        double radius,
        double thickness,
        Brush brush,
        double energyScale,
        params (double Start, double End)[] segments)
    {
        List<Path> paths = [];

        for (int segmentIndex = 0;
             segmentIndex < segments.Length;
             segmentIndex++)
        {
            var segment = segments[segmentIndex];

            double totalLength =
                segment.End - segment.Start;

            double firstBoundary =
                segmentIndex switch
                {
                    0 => 0.31,
                    1 => 0.43,
                    2 => 0.27,
                    _ => 0.35
                };

            double secondBoundary =
                segmentIndex switch
                {
                    0 => 0.73,
                    1 => 0.69,
                    2 => 0.66,
                    _ => 0.70
                };

            double firstZoneEnd =
                segment.Start +
                totalLength * firstBoundary;

            double secondZoneEnd =
                segment.Start +
                totalLength * secondBoundary;

            paths.Add(
                AddStaticEnergyZone(
                    GeneratedRingLayer,
                    radius,
                    segment.Start,
                    firstZoneEnd,
                    thickness,
                    brush,
                    opacity: 0.18 * energyScale,
                    blurRadius: 5.0));

            paths.Add(
                AddStaticEnergyZone(
                    GeneratedRingLayer,
                    radius,
                    firstZoneEnd,
                    secondZoneEnd,
                    thickness,
                    brush,
                    opacity: 0.34 * energyScale,
                    blurRadius: 8.0));

            paths.Add(
                AddStaticEnergyZone(
                    GeneratedRingLayer,
                    radius,
                    secondZoneEnd,
                    segment.End,
                    thickness,
                    brush,
                    opacity: 0.24 * energyScale,
                    blurRadius: 6.0));
        }

        return paths;
    }
    private Path AddStaticEnergyZone(
        Canvas layer,
        double radius,
        double startAngle,
        double endAngle,
        double thickness,
        Brush stroke,
        double opacity,
        double blurRadius)
    {
        Path glowZone = AddRingSegment(
            layer,
            center: 110,
            radius,
            startAngle,
            endAngle,
            thickness + 1.1,
            stroke);

        glowZone.Opacity = opacity;
        glowZone.IsHitTestVisible = false;

        glowZone.Effect = new DropShadowEffect
        {
            Color = Color.FromRgb(71, 207, 255),
            BlurRadius = blurRadius,
            ShadowDepth = 0,
            Opacity = 0.58
        };

        return glowZone;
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
    // Operation PARALLAX:
    //
    // Structural rings use this builder to introduce deliberate
    // engineering joints and relief gaps.
    private List<Path> BuildSegmentedRing(
        double radius,
        double thickness,
        Brush brush,
        params (double Start, double End)[] segments)
    {
        List<Path> paths = [];

        for (int segmentIndex = 0;
             segmentIndex < segments.Length;
             segmentIndex++)
        {
            var segment = segments[segmentIndex];

            double totalLength =
                segment.End - segment.Start;

            double gapOffset =
                segmentIndex switch
                {
                    0 => 0.68,
                    1 => 0.44,
                    2 => 0.76,
                    _ => 0.50
                };

            double gapSize =
                segmentIndex switch
                {
                    0 => 1.8,
                    1 => 1.3,
                    2 => 2.1,
                    _ => 1.5
                };

            double gapCenter =
                segment.Start + totalLength * gapOffset;

            double gapStart =
                gapCenter - gapSize / 2.0;

            double gapEnd =
                gapCenter + gapSize / 2.0;

            paths.AddRange(
                AddIlluminatedRingSegment(
                    GeneratedRingLayer,
                    110,
                    radius,
                    segment.Start,
                    gapStart,
                    thickness,
                    brush,
                    segmentIndex));

            paths.AddRange(
                AddIlluminatedRingSegment(
                    GeneratedRingLayer,
                    110,
                    radius,
                    gapEnd,
                    segment.End,
                    thickness,
                    brush,
                    segmentIndex));
        }

        return paths;
    }
    private Ellipse AddCalibrationDot(
    double radius,
    double angle,
    double diameter,
    byte alpha)
    {
        const double center = 110.0;

        double radians =
            angle * Math.PI / 180.0;

        double x =
            center + radius * Math.Cos(radians);

        double y =
            center + radius * Math.Sin(radians);

        var dot = new Ellipse
        {
            Width = diameter,
            Height = diameter,

            Fill = new SolidColorBrush(
                Color.FromArgb(
                    alpha,
                    110,
                    225,
                    255)),

            IsHitTestVisible = false
        };

        Canvas.SetLeft(
            dot,
            x - diameter / 2.0);

        Canvas.SetTop(
            dot,
            y - diameter / 2.0);

        GeneratedRingLayer.Children.Add(dot);

        return dot;
    }

    private Ellipse AddRingBead(
    double radius,
    double angle,
    double diameter,
    byte alpha)
    {
        const double center = 110.0;

        double radians =
            angle * Math.PI / 180.0;

        double x =
            center + radius * Math.Cos(radians);

        double y =
            center + radius * Math.Sin(radians);

        var bead = new Ellipse
        {
            Width = diameter,
            Height = diameter,

            Fill = new SolidColorBrush(
                Color.FromArgb(
                    alpha,
                    110,
                    225,
                    255)),

            IsHitTestVisible = false
        };

        Canvas.SetLeft(
            bead,
            x - diameter / 2.0);

        Canvas.SetTop(
            bead,
            y - diameter / 2.0);

        GeneratedRingLayer.Children.Add(bead);

        return bead;
    }
    private void AddRingBeadCluster(
    double radius,
    double startAngle,
    int beadCount,
    double angleSpacing,
    double diameter,
    byte alpha,
    int anchorIndex = -1,
    double anchorScale = 1.5)
    {
        for (int index = 0; index < beadCount; index++)
        {
            double angle =
                startAngle + index * angleSpacing;

            double currentDiameter =
                index == anchorIndex
                    ? diameter * anchorScale
                    : diameter;

            AddRingBead(
                radius,
                angle,
                currentDiameter,
                alpha);
        }
    }


    private void BuildCalibrationDots()
    {
        // Operation CONSTELLATION:
        //
        // These points are intentionally asymmetric.
        // They behave as sparse calibration references rather than decoration.
        //
        // Avoid evenly distributing them or generating them randomly.
        // Their placement should remain curated against the reference concept art.

        _calibrationDots.Clear();

        _calibrationDots.Add(
            AddCalibrationDot(
                radius: 95,
                angle: 34,
                diameter: 2.2,
                alpha: 175));

        _calibrationDots.Add(
            AddCalibrationDot(
                radius: 88,
                angle: 126,
                diameter: 1.6,
                alpha: 115));

        _calibrationDots.Add(
            AddCalibrationDot(
                radius: 76,
                angle: 204,
                diameter: 1.8,
                alpha: 140));

        _calibrationDots.Add(
            AddCalibrationDot(
                radius: 105,
                angle: 252,
                diameter: 1.4,
                alpha: 100));

        _calibrationDots.Add(
            AddCalibrationDot(
                radius: 83,
                angle: 318,
                diameter: 2.0,
                alpha: 155));
    }

    private void BuildRingBeadClusters()
    {
        // Operation CONSTELLATION:
        //
        // These short dotted runs sit directly on existing ring radii.
        // They are deliberately sparse and asymmetrical, reproducing the
        // reference concept's instrument-detail language without creating
        // another continuous ring.
        //
        // Keep these positions curated. Do not randomize them.

        AddRingBeadCluster(
            radius: 102,
            startAngle: 176,
            beadCount: 7,
            angleSpacing: 1.35,
            diameter: 1.0,
            alpha: 125);

        AddRingBeadCluster(
     radius: 102,
     startAngle: 350,
     beadCount: 5,
     angleSpacing: 1.45,
     diameter: 1.0,
     alpha: 145,
     anchorIndex: 2);

        AddRingBeadCluster(
            radius: 98,
            startAngle: 157,
            beadCount: 4,
            angleSpacing: 1.5,
            diameter: 1.1,
            alpha: 155);

        AddRingBeadCluster(
            radius: 72,
            startAngle: 312,
            beadCount: 3,
            angleSpacing: 1.7,
            diameter: 1.0,
            alpha: 110);

        AddRingBeadCluster(
            radius: 66,
            startAngle: 20,
            beadCount: 3,
            angleSpacing: 1.8,
            diameter: 0.9,
            alpha: 115);
        AddRingBeadCluster(
radius: 72,
startAngle: 232,
beadCount: 4,
angleSpacing: 1.55,
diameter: 0.95,
alpha: 105);

        AddRingBeadCluster(
    radius: 66,
    startAngle: 103,
    beadCount: 3,
    angleSpacing: 1.7,
    diameter: 0.9,
    alpha: 120,
    anchorIndex: 1);

        AddRingBeadCluster(
            radius: 60,
            startAngle: 286,
            beadCount: 3,
            angleSpacing: 1.8,
            diameter: 0.85,
            alpha: 95);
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
    // Operation LUMINANCE:
    //
    // Structural light is rendered as two aligned paths:
    //
    // - a wider, low-opacity energy underlay
    // - the original sharp core stroke
    //
    // This remains separate from AddRingSegment so ghost and guide rings
    // retain their restrained single-stroke rendering.
    private List<Path> AddIlluminatedRingSegment(
    Canvas layer,
    double center,
    double radius,
    double startAngle,
    double endAngle,
    double thickness,
    Brush stroke,
    int profileIndex)
    {
        List<Path> paths = [];

        double totalLength =
            endAngle - startAngle;

        (
         double FirstBoundary,
         double SecondBoundary,
         double FirstOpacity,
         double SecondOpacity,
         double ThirdOpacity,
         double FirstBlur,
         double SecondBlur,
         double ThirdBlur
     ) profile;

        switch (profileIndex % 3)
        {
            // Quiet beginning, strongest middle.
            case 0:
                profile = (
                    FirstBoundary: 0.30,
                    SecondBoundary: 0.72,
                    FirstOpacity: 0.20,
                    SecondOpacity: 0.40,
                    ThirdOpacity: 0.27,
                    FirstBlur: 4.0,
                    SecondBlur: 7.0,
                    ThirdBlur: 5.0);
                break;

            // Stronger beginning, quieter middle.
            case 1:
                profile = (
                    FirstBoundary: 0.38,
                    SecondBoundary: 0.70,
                    FirstOpacity: 0.40,
                    SecondOpacity: 0.21,
                    ThirdOpacity: 0.31,
                    FirstBlur: 7.0,
                    SecondBlur: 4.0,
                    ThirdBlur: 5.5);
                break;

            // Quiet beginning and middle, charged ending.
            default:
                profile = (
                    FirstBoundary: 0.28,
                    SecondBoundary: 0.66,
                    FirstOpacity: 0.23,
                    SecondOpacity: 0.29,
                    ThirdOpacity: 0.43,
                    FirstBlur: 4.5,
                    SecondBlur: 5.0,
                    ThirdBlur: 7.0);
                break;
        }

        double firstZoneEnd =
            startAngle +
            totalLength * profile.FirstBoundary;

        double secondZoneEnd =
            startAngle +
            totalLength * profile.SecondBoundary;


        Path firstGlowZone = AddRingSegment(
            layer,
            center,
            radius,
            startAngle,
            firstZoneEnd,
            thickness + 0.7,
            stroke);

        firstGlowZone.Opacity =
            profile.FirstOpacity;

        firstGlowZone.IsHitTestVisible = false;

        firstGlowZone.Effect = new DropShadowEffect
        {
            Color = Color.FromRgb(71, 207, 255),
            BlurRadius = profile.FirstBlur,
            ShadowDepth = 0,
            Opacity = 0.50
        };
        _primaryRingGlowPaths.Add(firstGlowZone);

        paths.Add(firstGlowZone);

        Path secondGlowZone = AddRingSegment(
            layer,
            center,
            radius,
            firstZoneEnd,
            secondZoneEnd,
            thickness + 0.8,
            stroke);

        secondGlowZone.Opacity =
            profile.SecondOpacity;

        secondGlowZone.IsHitTestVisible = false;

        secondGlowZone.Effect = new DropShadowEffect
        {
            Color = Color.FromRgb(71, 207, 255),
            BlurRadius = profile.SecondBlur,
            ShadowDepth = 0,
            Opacity = 0.50
        };
        _primaryRingGlowPaths.Add(secondGlowZone);

        paths.Add(secondGlowZone);

        Path thirdGlowZone = AddRingSegment(
            layer,
            center,
            radius,
            secondZoneEnd,
            endAngle,
            thickness + 0.75,
            stroke);

        thirdGlowZone.Opacity =
            profile.ThirdOpacity;

        thirdGlowZone.IsHitTestVisible = false;

        thirdGlowZone.Effect = new DropShadowEffect
        {
            Color = Color.FromRgb(71, 207, 255),
            BlurRadius = profile.ThirdBlur,
            ShadowDepth = 0,
            Opacity = 0.50
        };
        _primaryRingGlowPaths.Add(thirdGlowZone);

        paths.Add(thirdGlowZone);

        Path coreStroke = AddRingSegment(
            layer,
            center,
            radius,
            startAngle,
            endAngle,
            thickness,
            stroke);

        coreStroke.IsHitTestVisible = false;

        paths.Add(coreStroke);

        return paths;
    }

    // Operation PULSE:
    //
    // Gently expands and contracts the primary ring's emitted light.
    // The structural core remains stable while the halo visibly blooms,
    // allowing the idle pulse to survive against bright in-game backgrounds.
    // Operation CURRENT:
    //
    // Adjacent halo halves are paired into three structural energy regions.
    // Their broad overlap reads as power redistribution rather than a
    // six-step clockwise chase.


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
        ApplyRingHierarchy();

        ApplyOperationalPresence(state);
        // Ensure the idle pulse is removed before applying the new state.

        switch (state)
        {
            case EyeState.Offline:
                EyeVisualRoot.Opacity = 0.15;
                SetScale(0.90);
                break;

            case EyeState.Initializing:
                EyeVisualRoot.Opacity = 1.00;
                SetScale(1.00);

                AnimateBootPresence();
                AnimateBootOuterSystems();
                AnimateBootRingAlignment();


                break;

            case EyeState.Ready:
                EyeVisualRoot.Opacity = 1.00;
                SetScale(1.00);

                CalibrationTickLayer.BeginAnimation(
                    UIElement.OpacityProperty,
                    null);

                CalibrationTickLayer.Opacity = 1.0;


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

        ApplyCanonicalE2EmitterState(state);}
    private static void SetRingOpacity(
    IEnumerable<Path> ring,
    double opacity)
    {
        foreach (Path segment in ring)
        {
            segment.Opacity = opacity;
        }
    }

    private void ApplyRingHierarchy()
    {
        // Operation HIERARCHY:
        //
        // Each generated ring has a permanent visual responsibility.
        // Brightness establishes importance and depth before movement
        // introduces state-specific expression.

        SetRingOpacity(_outerCompanionRing, 0.72);
        SetRingOpacity(_outerGhostRing, 0.38);
        SetRingOpacity(_middleGhostRing, 0.50);


        SetRingOpacity(_innerGhostRing, 0.42);
        SetRingOpacity(_secondaryRing, 0.78);
        SetRingOpacity(_hairlineRing, 0.34);
    }



    private void AnimateBootRingAlignment()
    {
        // Operation AWAKENING — Mechanical alignment:
        //
        // Only visibly asymmetric structures rotate during startup.
        // Complete guide rings are rotationally symmetrical and therefore
        // cannot communicate mechanical movement.
        //
        // The large starting offsets are deliberate: ARGUS is a powerful
        // machine assembling and indexing its optical systems into position.

        AnimateRingIntoAlignment(
            _outerCompanionRing,
            startingAngle: -180.0,
            beginSeconds: 0.08,
            durationSeconds: 0.92);
        AnimateRingIntoAlignment(
_outerEnergyLayer,
startingAngle: -180.0,
beginSeconds: 0.08,
durationSeconds: 0.92);

        AnimateCalibrationIntoAlignment(
            startingAngle: 135.0,
            beginSeconds: 0.28,
            durationSeconds: 0.88);

        AnimateRingIntoAlignment(
            _primaryRing,
            startingAngle: 165.0,
            beginSeconds: 0.48,
            durationSeconds: 0.96);

        AnimateRingIntoAlignment(
            _secondaryRing,
            startingAngle: -140.0,
            beginSeconds: 0.76,
            durationSeconds: 0.90);
        AnimateRingIntoAlignment(
_secondaryEnergyLayer,
startingAngle: -140.0,
beginSeconds: 0.76,
durationSeconds: 0.90);
    }

    // Operation DORMANCY:
    //
    // Candidate shutdown animation discovered during
    // Operation FIRST BREATH experimentation.
    //
    // Visual language:
    //
    // Strong containment pulse
    // ↓
    // Brief delay
    // ↓
    // Softer residual pulse
    // ↓
    // Energy dissipates into darkness
    //
    // This behaviour reads as a controlled power-down,
    // not as startup completion.
    //
    // Reserved for the future Offline transition.
    public async Task PlayShutdownContainmentFadeAsync()
    {
        await Task.Delay(150);

        DoubleAnimationUsingKeyFrames opacity = new()
        {
            Duration = TimeSpan.FromMilliseconds(1050)
        };

        opacity.KeyFrames.Add(
            new EasingDoubleKeyFrame(
                0.0,
                KeyTime.FromTimeSpan(TimeSpan.Zero)));

        opacity.KeyFrames.Add(
            new EasingDoubleKeyFrame(
                0.88,
                KeyTime.FromTimeSpan(
                    TimeSpan.FromMilliseconds(180)),
                new QuadraticEase
                {
                    EasingMode = EasingMode.EaseOut
                }));

        // Let the bloom fully establish itself.
        opacity.KeyFrames.Add(
            new LinearDoubleKeyFrame(
                0.88,
                KeyTime.FromTimeSpan(
                    TimeSpan.FromMilliseconds(330))));

        // Controlled contraction.
        opacity.KeyFrames.Add(
            new EasingDoubleKeyFrame(
                0.48,
                KeyTime.FromTimeSpan(
                    TimeSpan.FromMilliseconds(520)),
                new QuadraticEase
                {
                    EasingMode = EasingMode.EaseInOut
                }));

        // Small rebound: part of the same throb, not a second pulse.
        opacity.KeyFrames.Add(
            new EasingDoubleKeyFrame(
                0.66,
                KeyTime.FromTimeSpan(
                    TimeSpan.FromMilliseconds(680)),
                new QuadraticEase
                {
                    EasingMode = EasingMode.EaseOut
                }));

        opacity.KeyFrames.Add(
            new EasingDoubleKeyFrame(
                0.0,
                KeyTime.FromTimeSpan(
                    TimeSpan.FromMilliseconds(1050)),
                new QuadraticEase
                {
                    EasingMode = EasingMode.EaseIn
                }));


        DoubleAnimationUsingKeyFrames scaleX = new()
        {
            Duration = TimeSpan.FromMilliseconds(1050)
        };

        scaleX.KeyFrames.Add(
            new EasingDoubleKeyFrame(
                1.12,
                KeyTime.FromTimeSpan(
                    TimeSpan.FromMilliseconds(180))));

        scaleX.KeyFrames.Add(
            new LinearDoubleKeyFrame(
                1.12,
                KeyTime.FromTimeSpan(
                    TimeSpan.FromMilliseconds(330))));

        scaleX.KeyFrames.Add(
            new EasingDoubleKeyFrame(
                0.94,
                KeyTime.FromTimeSpan(
                    TimeSpan.FromMilliseconds(520))));

        scaleX.KeyFrames.Add(
            new EasingDoubleKeyFrame(
                1.03,
                KeyTime.FromTimeSpan(
                    TimeSpan.FromMilliseconds(680))));

        scaleX.KeyFrames.Add(
            new EasingDoubleKeyFrame(
                1.00,
                KeyTime.FromTimeSpan(
                    TimeSpan.FromMilliseconds(1050))));

        DoubleAnimationUsingKeyFrames scaleY =
            scaleX.Clone();

        Storyboard storyboard = new();

        // Centre opacity — two visible pulses.
        Storyboard.SetTarget(
            opacity,
            CenterBloom);

        Storyboard.SetTargetProperty(
            opacity,
            new PropertyPath(UIElement.OpacityProperty));

        // Horizontal bloom expansion.
        Storyboard.SetTarget(
            scaleX,
            CenterBloomScale);

        Storyboard.SetTargetProperty(
            scaleX,
            new PropertyPath(ScaleTransform.ScaleXProperty));

        // Vertical bloom expansion.
        Storyboard.SetTarget(
            scaleY,
            CenterBloomScale);

        Storyboard.SetTargetProperty(
            scaleY,
            new PropertyPath(ScaleTransform.ScaleYProperty));

        storyboard.Children.Add(opacity);
        storyboard.Children.Add(scaleX);
        storyboard.Children.Add(scaleY);

        storyboard.Begin();

        await Task.Delay(1070);
    }

    public async Task PlayBootContainmentBloomAsync()
    {
        // Operation AWAKENING — containment confirmation:
        //
        // One confident optical bloom confirms that mechanical alignment
        // and energy stabilization have completed.
        //
        // This is not a permanent centre object and not a shutdown echo.
        // It appears once, holds briefly, then dissolves into quiet Idle.

        DoubleAnimationUsingKeyFrames opacity = new()
        {
            Duration = TimeSpan.FromMilliseconds(620)
        };

        opacity.KeyFrames.Add(
            new EasingDoubleKeyFrame(
                0.0,
                KeyTime.FromTimeSpan(TimeSpan.Zero)));

        opacity.KeyFrames.Add(
            new EasingDoubleKeyFrame(
                0.88,
                KeyTime.FromTimeSpan(
                    TimeSpan.FromMilliseconds(150)),
                new QuadraticEase
                {
                    EasingMode = EasingMode.EaseOut
                }));

        opacity.KeyFrames.Add(
            new LinearDoubleKeyFrame(
                0.88,
                KeyTime.FromTimeSpan(
                    TimeSpan.FromMilliseconds(300))));

        opacity.KeyFrames.Add(
            new EasingDoubleKeyFrame(
                0.0,
                KeyTime.FromTimeSpan(
                    TimeSpan.FromMilliseconds(620)),
                new QuadraticEase
                {
                    EasingMode = EasingMode.EaseIn
                }));

        DoubleAnimationUsingKeyFrames scaleX = new()
        {
            Duration = TimeSpan.FromMilliseconds(620)
        };

        scaleX.KeyFrames.Add(
            new EasingDoubleKeyFrame(
                0.72,
                KeyTime.FromTimeSpan(TimeSpan.Zero)));

        scaleX.KeyFrames.Add(
            new EasingDoubleKeyFrame(
                1.08,
                KeyTime.FromTimeSpan(
                    TimeSpan.FromMilliseconds(170)),
                new QuadraticEase
                {
                    EasingMode = EasingMode.EaseOut
                }));

        scaleX.KeyFrames.Add(
            new LinearDoubleKeyFrame(
                1.08,
                KeyTime.FromTimeSpan(
                    TimeSpan.FromMilliseconds(300))));

        scaleX.KeyFrames.Add(
            new EasingDoubleKeyFrame(
                1.00,
                KeyTime.FromTimeSpan(
                    TimeSpan.FromMilliseconds(620)),
                new QuadraticEase
                {
                    EasingMode = EasingMode.EaseInOut
                }));

        DoubleAnimationUsingKeyFrames scaleY =
            scaleX.Clone();

        Storyboard storyboard = new();

        Storyboard.SetTarget(
            opacity,
            CenterBloom);

        Storyboard.SetTargetProperty(
            opacity,
            new PropertyPath(UIElement.OpacityProperty));

        Storyboard.SetTarget(
            scaleX,
            CenterBloomScale);

        Storyboard.SetTargetProperty(
            scaleX,
            new PropertyPath(ScaleTransform.ScaleXProperty));

        Storyboard.SetTarget(
            scaleY,
            CenterBloomScale);

        Storyboard.SetTargetProperty(
            scaleY,
            new PropertyPath(ScaleTransform.ScaleYProperty));

        storyboard.Children.Add(opacity);
        storyboard.Children.Add(scaleX);
        storyboard.Children.Add(scaleY);

        storyboard.Begin();

        await Task.Delay(640);
    }


    private static void AnimateRingIntoAlignment(
    IEnumerable<Path> ring,
    double startingAngle,
    double beginSeconds,
    double durationSeconds)
    {
        foreach (Path segment in ring)
        {
            var rotation = new RotateTransform
            {
                CenterX = 110,
                CenterY = 110,
                Angle = startingAngle
            };

            segment.RenderTransform = rotation;

            var animation = new DoubleAnimation
            {
                From = startingAngle,
                To = 0.0,
                BeginTime = TimeSpan.FromSeconds(beginSeconds),
                Duration = TimeSpan.FromSeconds(durationSeconds),
                EasingFunction = new CubicEase
                {
                    EasingMode = EasingMode.EaseOut
                },
                FillBehavior = FillBehavior.HoldEnd
            };

            rotation.BeginAnimation(
                RotateTransform.AngleProperty,
                animation,
                HandoffBehavior.SnapshotAndReplace);
        }
    }

    private void AnimateCalibrationIntoAlignment(
        double startingAngle,
        double beginSeconds,
        double durationSeconds)
    {
        // CalibrationTickLayer is a 74 x 74 local instrument.
        //
        // Its one physical pivot is therefore 37,37.
        //
        // Keep RenderTransformOrigin neutral so we do not accidentally apply
        // a second pivot and launch the calibration ring into low orbit.
        CalibrationTickLayer.RenderTransformOrigin =
            new Point(
                0.0,
                0.0);

        var rotation = new RotateTransform
        {
            CenterX = 37,
            CenterY = 37,
            Angle = startingAngle
        };

        CalibrationTickLayer.RenderTransform = rotation;

        var animation = new DoubleAnimation
        {
            From = startingAngle,
            To = 0.0,
            BeginTime = TimeSpan.FromSeconds(beginSeconds),
            Duration = TimeSpan.FromSeconds(durationSeconds),
            EasingFunction = new CubicEase
            {
                EasingMode = EasingMode.EaseOut
            },
            FillBehavior = FillBehavior.HoldEnd
        };

        rotation.BeginAnimation(
            RotateTransform.AngleProperty,
            animation,
            HandoffBehavior.SnapshotAndReplace);
    }

    private void AnimateBootPresence()
    {
        // Operation AWAKENING:
        //
        // ARGUS enters operational presence rather than simply appearing.
        // The Eye begins dim and slightly contracted, then settles into its
        // initializing posture before the Ready state takes control.
        //
        // This is the first state-driven visual behaviour in the semantic
        // presentation pipeline.

        var duration = new Duration(
    TimeSpan.FromSeconds(1.5));

        var easing = new CubicEase
        {
            EasingMode = EasingMode.EaseOut
        };

        var opacityAnimation = new DoubleAnimation
        {
            From = 0.15,
            To = 1.00,
            Duration = duration,
            EasingFunction = easing,
            FillBehavior = FillBehavior.Stop
        };

        var scaleXAnimation = new DoubleAnimation
        {
            From = 0.90,
            To = 1.00,
            Duration = duration,
            EasingFunction = easing,
            FillBehavior = FillBehavior.Stop
        };

        var scaleYAnimation = new DoubleAnimation
        {
            From = 0.90,
            To = 1.00,
            Duration = duration,
            EasingFunction = easing,
            FillBehavior = FillBehavior.Stop
        };

        EyeVisualRoot.BeginAnimation(
            UIElement.OpacityProperty,
            opacityAnimation,
            HandoffBehavior.SnapshotAndReplace);

        EyeScale.BeginAnimation(
            ScaleTransform.ScaleXProperty,
            scaleXAnimation,
            HandoffBehavior.SnapshotAndReplace);

        EyeScale.BeginAnimation(
            ScaleTransform.ScaleYProperty,
            scaleYAnimation,
            HandoffBehavior.SnapshotAndReplace);
    }
    private void AnimateBootOuterSystems()
    {
        // Operation AWAKENING — Phase 2:
        //
        // The outer structure establishes power first.
        // Later phases will carry that activation inward before
        // the temporary centre bloom confirms successful startup.
        AnimateBootRingGroup(
            _middleGhostRing,
            fromOpacity: 0.02,
            toOpacity: 0.50,
            beginSeconds: 0.72,
            durationSeconds: 0.58);

        AnimateBootRingGroup(
            _primaryRing,
            fromOpacity: 0.04,
            toOpacity: 1.00,
            beginSeconds: 0.86,
            durationSeconds: 0.62);

        AnimateBootRingGroup(
            _outerGhostRing,
            fromOpacity: 0.02,
            toOpacity: 0.38,
            beginSeconds: 0.15,
            durationSeconds: 0.65);

        AnimateBootRingGroup(
            _outerCompanionRing,
            fromOpacity: 0.04,
            toOpacity: 0.72,
            beginSeconds: 0.28,
            durationSeconds: 0.72);

        var calibrationAnimation = new DoubleAnimation
        {
            From = 0.0,
            To = 1.0,
            BeginTime = TimeSpan.FromSeconds(0.42),
            Duration = TimeSpan.FromSeconds(0.65),
            EasingFunction = new CubicEase
            {
                EasingMode = EasingMode.EaseOut
            },
            FillBehavior = FillBehavior.HoldEnd
        };

        CalibrationTickLayer.BeginAnimation(
            UIElement.OpacityProperty,
            calibrationAnimation,
            HandoffBehavior.SnapshotAndReplace);
    }
    private static void AnimateBootRingGroup(
    IEnumerable<Path> ring,
    double fromOpacity,
    double toOpacity,
    double beginSeconds,
    double durationSeconds)
    {
        foreach (Path segment in ring)
        {
            var animation = new DoubleAnimation
            {
                From = fromOpacity,
                To = toOpacity,
                BeginTime = TimeSpan.FromSeconds(beginSeconds),
                Duration = TimeSpan.FromSeconds(durationSeconds),
                EasingFunction = new CubicEase
                {
                    EasingMode = EasingMode.EaseOut
                },
                FillBehavior = FillBehavior.Stop
            };

            segment.BeginAnimation(
                UIElement.OpacityProperty,
                animation,
                HandoffBehavior.SnapshotAndReplace);
        }
    }
    private void SetScale(double scale)
    {
        EyeScale.ScaleX = scale;
        EyeScale.ScaleY = scale;
    }

}