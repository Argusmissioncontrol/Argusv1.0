using System.Windows;
using System.Windows.Controls;
using Argus.MissionControl.Models;

namespace Argus.MissionControl.Controls;

public partial class EyeControl : UserControl
{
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
    //
    // These are intentionally static visual differences.
    // Animation will be introduced only after state mapping is proven.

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