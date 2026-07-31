using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;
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
    private const double RestingBreathingScale = 1.0;
    private const double ExpandedBreathingScale = 1.012;
    private const int BreathingHalfCycleMilliseconds = 2600;

    private readonly DispatcherTimer _blinkTimer = new();
    private readonly Random _random = new();

    private bool _isBlinking;
    private bool _isBreathing;
    private BlinkPlan _nextBlinkPlan;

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

        // Operation AWAKENING:
        //
        // EyeControl owns natural visual behaviour.
        // External systems choose the EyeState.
        //
        // The Blink Director chooses presentation behaviour only:
        // quick blink, normal blink, long stare, or double blink.
        //
        // It does not infer commander intent or application state.

        // Operation VITAL SIGNS:
        //
        // EyeControl temporarily owns ambient breathing while we prove
        // how multiple independent behaviours coexist.
        //
        // Do not prematurely extract a full animation-director
        // architecture. Once breathing, blinking, pulse and scanning
        // establish a real shared pattern, orchestration can move into
        // a dedicated presentation-animation coordinator.
        //
        // The current solid ellipse remains temporary scaffolding.
        // Future work will hollow the sensor core and replace it with
        // animated concentric rings using ARGUS's luminous blue palette.

        _blinkTimer.Tick += BlinkTimer_Tick;

        Loaded += EyeControl_Loaded;
        Unloaded += EyeControl_Unloaded;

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

    // -----------------------------------------------------------------------------
    // Operation VITAL SIGNS
    //
    // The original Blink and Breathing systems were developed against the temporary
    // solid-eye scaffold.
    //
    // They remain in the codebase as validated presentation experiments until the
    // Sensor Core acquires equivalent state-driven behaviours.
    //
    // When Listening, Sweep, Pulse and Signal animations fully replace them,
    // this region can be removed during a dedicated maintenance flight.
    // -----------------------------------------------------------------------------

    private void EyeControl_Loaded(
        object sender,
        RoutedEventArgs e)
    {
        EnsureBlinkingScheduled();
        RefreshBreathingForState(State);
    }

    private void EyeControl_Unloaded(
        object sender,
        RoutedEventArgs e)
    {
        StopBlinking();
        StopBreathing();
    }

    private void ScheduleNextBlink()
    {
        _blinkTimer.Stop();

        if (!IsLoaded || !CanBlink(State))
        {
            return;
        }

        _nextBlinkPlan = CreateBlinkPlan();
        _blinkTimer.Interval = _nextBlinkPlan.Delay;
        _blinkTimer.Start();
    }

    private BlinkPlan CreateBlinkPlan()
    {
        int roll = _random.Next(100);

        // 20% chance:
        // A relatively quick follow-up blink.
        if (roll < 20)
        {
            return new BlinkPlan(
                Delay: RandomDelay(1800, 3200),
                BlinkCount: 1,
                DoubleBlinkGapMilliseconds: 0);
        }

        // 55% chance:
        // The ordinary resting rhythm.
        if (roll < 75)
        {
            return new BlinkPlan(
                Delay: RandomDelay(3500, 7500),
                BlinkCount: 1,
                DoubleBlinkGapMilliseconds: 0);
        }

        // 17% chance:
        // ARGUS holds its gaze for noticeably longer.
        if (roll < 92)
        {
            return new BlinkPlan(
                Delay: RandomDelay(8000, 14000),
                BlinkCount: 1,
                DoubleBlinkGapMilliseconds: 0);
        }

        // 8% chance:
        // An occasional natural-looking double blink.
        return new BlinkPlan(
            Delay: RandomDelay(2500, 6500),
            BlinkCount: 2,
            DoubleBlinkGapMilliseconds: _random.Next(110, 230));
    }

    private TimeSpan RandomDelay(
        int minimumMilliseconds,
        int maximumMilliseconds)
    {
        return TimeSpan.FromMilliseconds(
            _random.Next(
                minimumMilliseconds,
                maximumMilliseconds));
    }

    private void BlinkTimer_Tick(
        object? sender,
        EventArgs e)
    {
        _blinkTimer.Stop();

        if (!IsLoaded || !CanBlink(State))
        {
            return;
        }

        if (_isBlinking)
        {
            ScheduleNextBlink();
            return;
        }

        RunBlinkAnimation(_nextBlinkPlan);
    }

    private void RunBlinkAnimation(BlinkPlan plan)
    {
        _isBlinking = true;

        DoubleAnimationUsingKeyFrames blinkAnimation =
            plan.BlinkCount == 2
                ? CreateDoubleBlinkAnimation(
                    plan.DoubleBlinkGapMilliseconds)
                : CreateSingleBlinkAnimation();

        blinkAnimation.FillBehavior = FillBehavior.Stop;

        blinkAnimation.Completed += (_, _) =>
        {
            EyeBlinkScale.ScaleY = 1.0;
            _isBlinking = false;

            if (IsLoaded && CanBlink(State))
            {
                ScheduleNextBlink();
            }
        };

        EyeBlinkScale.BeginAnimation(
            ScaleTransform.ScaleYProperty,
            blinkAnimation);
    }

    private static DoubleAnimationUsingKeyFrames
        CreateSingleBlinkAnimation()
    {
        var animation = new DoubleAnimationUsingKeyFrames
        {
            Duration = TimeSpan.FromMilliseconds(330)
        };

        AddBlinkKeyFrames(
            animation,
            startMilliseconds: 0);

        return animation;
    }

    private static DoubleAnimationUsingKeyFrames
        CreateDoubleBlinkAnimation(int gapMilliseconds)
    {
        int secondBlinkStart =
            330 + gapMilliseconds;

        var animation = new DoubleAnimationUsingKeyFrames
        {
            Duration = TimeSpan.FromMilliseconds(
                secondBlinkStart + 330)
        };

        AddBlinkKeyFrames(
            animation,
            startMilliseconds: 0);

        AddBlinkKeyFrames(
            animation,
            startMilliseconds: secondBlinkStart);

        return animation;
    }

    private static void AddBlinkKeyFrames(
        DoubleAnimationUsingKeyFrames animation,
        int startMilliseconds)
    {
        var closeEase = new QuadraticEase
        {
            EasingMode = EasingMode.EaseIn
        };

        var openEase = new QuadraticEase
        {
            EasingMode = EasingMode.EaseOut
        };

        animation.KeyFrames.Add(
            new EasingDoubleKeyFrame(
                1.0,
                KeyTime.FromTimeSpan(
                    TimeSpan.FromMilliseconds(
                        startMilliseconds))));

        animation.KeyFrames.Add(
            new EasingDoubleKeyFrame(
                0.08,
                KeyTime.FromTimeSpan(
                    TimeSpan.FromMilliseconds(
                        startMilliseconds + 110)),
                closeEase));

        animation.KeyFrames.Add(
            new EasingDoubleKeyFrame(
                1.0,
                KeyTime.FromTimeSpan(
                    TimeSpan.FromMilliseconds(
                        startMilliseconds + 330)),
                openEase));
    }

    private void StartBreathing()
    {
        if (!IsLoaded ||
            !CanBreathe(State) ||
            _isBreathing)
        {
            return;
        }

        // Operation VITAL SIGNS:
        //
        // This is an ambient presence behaviour, not literal biological
        // respiration. The motion must remain subtle enough to be felt
        // without reading as a loading spinner or pulsing notification.

        var breathingEase = new SineEase
        {
            EasingMode = EasingMode.EaseInOut
        };

        var breatheX = new DoubleAnimation
        {
            From = RestingBreathingScale,
            To = ExpandedBreathingScale,
            Duration = TimeSpan.FromMilliseconds(
                BreathingHalfCycleMilliseconds),
            AutoReverse = true,
            RepeatBehavior = RepeatBehavior.Forever,
            EasingFunction = breathingEase
        };

        var breatheY = new DoubleAnimation
        {
            From = RestingBreathingScale,
            To = ExpandedBreathingScale,
            Duration = TimeSpan.FromMilliseconds(
                BreathingHalfCycleMilliseconds),
            AutoReverse = true,
            RepeatBehavior = RepeatBehavior.Forever,
            EasingFunction = breathingEase
        };

        EyeBreathingScale.BeginAnimation(
            ScaleTransform.ScaleXProperty,
            breatheX);

        EyeBreathingScale.BeginAnimation(
            ScaleTransform.ScaleYProperty,
            breatheY);

        _isBreathing = true;
    }

    private void StopBreathing()
    {
        EyeBreathingScale.BeginAnimation(
            ScaleTransform.ScaleXProperty,
            null);

        EyeBreathingScale.BeginAnimation(
            ScaleTransform.ScaleYProperty,
            null);

        EyeBreathingScale.ScaleX = RestingBreathingScale;
        EyeBreathingScale.ScaleY = RestingBreathingScale;

        _isBreathing = false;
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

        RefreshBlinkingForState(state);
        RefreshBreathingForState(state);
    }

    private void RefreshBlinkingForState(EyeState state)
    {
        if (!CanBlink(state))
        {
            StopBlinking();
            return;
        }

        EnsureBlinkingScheduled();
    }

    private void RefreshBreathingForState(EyeState state)
    {
        if (!CanBreathe(state))
        {
            StopBreathing();
            return;
        }

        StartBreathing();
    }

    private static bool CanBlink(EyeState state)
    {
        // Operation VITAL SIGNS:
        //
        // Natural blinking was validated against the temporary solid-eye
        // scaffold. It is temporarily disabled while the hollow Sensor Core
        // establishes its own visual language.
        //
        // Reintroduce a sensor-appropriate micro-behaviour after the
        // concentric ring structure exists.

        return false;
    }

    private static bool CanBreathe(EyeState state)
    {
        // Operation VITAL SIGNS:
        //
        // Ambient breathing was technically validated against the temporary
        // Sensor Core scaffold, but continuous whole-core scaling does not
        // communicate a meaningful state.
        //
        // Reintroduce expansion and contraction later as a deliberate
        // behaviour for speaking, listening, signal detection, or layered
        // ring activity.

        return false;
    }

    private void EnsureBlinkingScheduled()
    {
        if (!IsLoaded ||
            !CanBlink(State) ||
            _blinkTimer.IsEnabled ||
            _isBlinking)
        {
            return;
        }

        ScheduleNextBlink();
    }

    private void StopBlinking()
    {
        _blinkTimer.Stop();

        EyeBlinkScale.BeginAnimation(
            ScaleTransform.ScaleYProperty,
            null);

        EyeBlinkScale.ScaleY = 1.0;
        _isBlinking = false;
    }

    private void SetScale(double scale)
    {
        EyeScale.ScaleX = scale;
        EyeScale.ScaleY = scale;
    }

    private readonly record struct BlinkPlan(
        TimeSpan Delay,
        int BlinkCount,
        int DoubleBlinkGapMilliseconds);
}