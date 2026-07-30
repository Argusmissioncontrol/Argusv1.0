using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using Argus.MissionControl.Models;

namespace Argus.MissionControl.Controls;

public partial class EyeControl : UserControl
{
    private readonly DispatcherTimer _blinkTimer = new();
    private readonly Random _random = new();

    private bool _isBlinking;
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

        // Operation AWAKENING:
        //
        // EyeControl owns natural visual behaviour.
        // External systems choose the EyeState.
        //
        // The Blink Director chooses presentation behaviour only:
        // quick blink, normal blink, long stare, or double blink.
        //
        // It does not infer commander intent or application state.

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

    private void EyeControl_Loaded(
        object sender,
        RoutedEventArgs e)
    {
        EnsureBlinkingScheduled();
    }

    private void EyeControl_Unloaded(
        object sender,
        RoutedEventArgs e)
    {
        StopBlinking();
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

    private static bool CanBlink(EyeState state)
    {
        return state is
            EyeState.Ready or
            EyeState.Listening or
            EyeState.SignalDetected or
            EyeState.Speaking;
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