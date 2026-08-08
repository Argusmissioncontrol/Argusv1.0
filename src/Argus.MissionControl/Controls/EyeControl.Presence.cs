using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using Argus.MissionControl.Models;
using Argus.MissionControl.Presentation;
using System.Threading.Tasks;

namespace Argus.MissionControl.Controls;

// -----------------------------------------------------------------------------
// Operation PRESENCE
//
// The Eye should appear continuously powered but not continuously expressive.
//
// Presence III changes the composition model.
//
// Permanent idle movement is no longer attached to every Path.
//
// Instead:
//
//     many expensive vector paths
//             ↓
//     cached optical assembly
//             ↓
//     ONE continuously animated transform
//
// There are only three mechanical accommodation clocks:
//
// - outer assembly;
// - primary assembly;
// - secondary assembly.
//
// The canonical CenterBloom is now also the canonical emitter.
// Boot, Ready, Speaking and semantic responses therefore use the same visual
// object at different energy regimes.
// -----------------------------------------------------------------------------
public partial class EyeControl
{
    private bool _operationalAccommodationActive;
    private bool _operationalPlasmaActive;
    private bool _calibrationServoActive;
    private bool _accommodationLayersPrepared;

    private Canvas? _outerAccommodationLayer;
    private Canvas? _primaryAccommodationLayer;
    private Canvas? _secondaryAccommodationLayer;


    // -------------------------------------------------------------------------
    // OPERATIONAL PRESENCE
    // -------------------------------------------------------------------------

    private void ApplyOperationalPresence(
        EyeState state)
    {
        bool operational =
            state is EyeState.Ready
                or EyeState.Listening
                or EyeState.SignalDetected
                or EyeState.Speaking
                or EyeState.Alert;

        if (operational)
        {
            EnsureOperationalAccommodation();
            EnsureCalibrationServo();
            EnsureOperationalPlasma();
        }
        else
        {
            StopOperationalAccommodation();
            StopCalibrationServo();
            StopOperationalPlasma();
        }

        ApplyEmitterEnergyRegime(
            state);
    }

    // -----------------------------------------------------------------------------
    // DEV PREVIEW — SPEAKING MOCK
    //
    // Temporary visual preview so we can judge what ARGUS looks like when actively
    // speaking, before real voice cadence is wired to the Eye.
    //
    // This is intentionally self-contained and does not alter cognition.
    // -----------------------------------------------------------------------------

    public async Task RunSpeakingPreviewAsync()
    {
        if (_isSpeakingPreviewRunning)
        {
            return;
        }

        _isSpeakingPreviewRunning =
            true;

        try
        {
            StopEmitterAcquisitionBlip();

            await Dispatcher.InvokeAsync(
                EnterSpeakingBaseline);

            // Rough "speech" cadence:
            // short / medium / short / pause / stronger phrase / tail-off
            int[] beatDurations =
            {
            120, 90, 140, 80,
            220, 110, 100, 180,
            70, 90, 130, 240,
            120, 100, 160
        };

            double[] beatStrengths =
            {
            0.72, 0.60, 0.78, 0.55,
            0.95, 0.70, 0.66, 0.88,
            0.52, 0.60, 0.74, 0.92,
            0.68, 0.58, 0.82
        };

            for (int i = 0; i < beatDurations.Length; i++)
            {
                double strength =
                    beatStrengths[i];

                int duration =
                    beatDurations[i];

                await Dispatcher.InvokeAsync(
                    () => PulseSpeakingBeat(
                        strength,
                        duration));

                await Task.Delay(
                    duration + 30);
            }

            // Soft tail / end-of-sentence resolve.
            await Dispatcher.InvokeAsync(
                ExitSpeakingToIdleBridge);

            await Task.Delay(
                650);

            await Dispatcher.InvokeAsync(
                StartEmitterAcquisitionBlip);
        }
        finally
        {
            _isSpeakingPreviewRunning =
                false;
        }
    }

    private bool _isSpeakingPreviewRunning;

    private void EnterSpeakingBaseline()
    {
        AnimateOpacity(
            CenterBloom,
            to: 0.38,
            milliseconds: 220);

        AnimateScale(
            CenterBloomScale,
            to: 0.92,
            milliseconds: 220);

        if (EmitterAcquisitionGlint is not null)
        {
            AnimateOpacity(
                EmitterAcquisitionGlint,
                to: 0.14,
                milliseconds: 180);
        }
    }

    private void PulseSpeakingBeat(
        double strength,
        int duration)
    {
        double bloomOpacity =
            0.35 + (0.45 * strength);

        double bloomScale =
            0.88 + (0.28 * strength);

        double glintOpacity =
            0.10 + (0.22 * strength);

        int attack =
            Math.Max(
                60,
                duration / 3);

        int release =
            Math.Max(
                90,
                duration / 2);

        AnimateOpacity(
            CenterBloom,
            to: bloomOpacity,
            milliseconds: attack);

        AnimateScale(
            CenterBloomScale,
            to: bloomScale,
            milliseconds: attack);

        if (EmitterAcquisitionGlint is not null)
        {
            AnimateOpacity(
                EmitterAcquisitionGlint,
                to: glintOpacity,
                milliseconds: attack);
        }

        _ = Task.Run(
            async () =>
            {
                await Task.Delay(
                    attack);

                await Dispatcher.InvokeAsync(
                    () =>
                    {
                        AnimateOpacity(
                            CenterBloom,
                            to: 0.42,
                            milliseconds: release);

                        AnimateScale(
                            CenterBloomScale,
                            to: 0.94,
                            milliseconds: release);

                        if (EmitterAcquisitionGlint is not null)
                        {
                            AnimateOpacity(
                                EmitterAcquisitionGlint,
                                to: 0.14,
                                milliseconds: release);
                        }
                    });
            });
    }

    private void ExitSpeakingToIdleBridge()
    {
        AnimateOpacity(
            CenterBloom,
            to: 0.18,
            milliseconds: 360);

        AnimateScale(
            CenterBloomScale,
            to: 0.84,
            milliseconds: 360);

        if (EmitterAcquisitionGlint is not null)
        {
            AnimateOpacity(
                EmitterAcquisitionGlint,
                to: 0.08,
                milliseconds: 320);
        }
    }

    private static void AnimateOpacity(
        UIElement element,
        double to,
        int milliseconds)
    {
        var animation =
            new DoubleAnimation
            {
                To = to,
                Duration =
                    TimeSpan.FromMilliseconds(
                        milliseconds),
                EasingFunction =
                    new QuadraticEase
                    {
                        EasingMode =
                            EasingMode.EaseInOut
                    }
            };

        element.BeginAnimation(
            OpacityProperty,
            animation,
            HandoffBehavior.SnapshotAndReplace);
    }

    private static void AnimateScale(
        ScaleTransform scaleTransform,
        double to,
        int milliseconds)
    {
        var animationX =
            new DoubleAnimation
            {
                To = to,
                Duration =
                    TimeSpan.FromMilliseconds(
                        milliseconds),
                EasingFunction =
                    new QuadraticEase
                    {
                        EasingMode =
                            EasingMode.EaseInOut
                    }
            };

        var animationY =
            new DoubleAnimation
            {
                To = to,
                Duration =
                    TimeSpan.FromMilliseconds(
                        milliseconds),
                EasingFunction =
                    new QuadraticEase
                    {
                        EasingMode =
                            EasingMode.EaseInOut
                    }
            };

        scaleTransform.BeginAnimation(
            ScaleTransform.ScaleXProperty,
            animationX,
            HandoffBehavior.SnapshotAndReplace);

        scaleTransform.BeginAnimation(
            ScaleTransform.ScaleYProperty,
            animationY,
            HandoffBehavior.SnapshotAndReplace);
    }


    // -------------------------------------------------------------------------
    // COMPOSITION REPAIR
    //
    // GeneratedRingLayer originally contains every generated Path directly.
    //
    // We preserve the existing visual order but re-parent only the three
    // asymmetric moving assemblies into dedicated cached canvases.
    //
    // Expensive DropShadow geometry is then rasterized once per group while
    // the parent transform performs the continuous motion.
    // -------------------------------------------------------------------------

    private void EnsureAccommodationLayers()
    {
        if (_accommodationLayersPrepared)
        {
            return;
        }

        _outerAccommodationLayer =
            CreateAccommodationLayer();

        _primaryAccommodationLayer =
            CreateAccommodationLayer();

        _secondaryAccommodationLayer =
            CreateAccommodationLayer();


        var outerPaths =
            new HashSet<UIElement>();

        AddPaths(
            outerPaths,
            _outerEnergyLayer);

        AddPaths(
            outerPaths,
            _outerCompanionRing);


        var primaryPaths =
            new HashSet<UIElement>();

        AddPaths(
            primaryPaths,
            _primaryRing);


        var secondaryPaths =
            new HashSet<UIElement>();

        AddPaths(
            secondaryPaths,
            _secondaryEnergyLayer);

        AddPaths(
            secondaryPaths,
            _secondaryRing);


        var originalChildren =
            new List<UIElement>();

        foreach (
            UIElement child
            in GeneratedRingLayer.Children)
        {
            originalChildren.Add(
                child);
        }

        GeneratedRingLayer.Children.Clear();


        bool outerInserted =
            false;

        bool primaryInserted =
            false;

        bool secondaryInserted =
            false;


        foreach (
            UIElement child
            in originalChildren)
        {
            if (outerPaths.Contains(child))
            {
                if (!outerInserted)
                {
                    GeneratedRingLayer.Children.Add(
                        _outerAccommodationLayer);

                    outerInserted =
                        true;
                }

                _outerAccommodationLayer.Children.Add(
                    child);

                continue;
            }


            if (primaryPaths.Contains(child))
            {
                if (!primaryInserted)
                {
                    GeneratedRingLayer.Children.Add(
                        _primaryAccommodationLayer);

                    primaryInserted =
                        true;
                }

                _primaryAccommodationLayer.Children.Add(
                    child);

                continue;
            }


            if (secondaryPaths.Contains(child))
            {
                if (!secondaryInserted)
                {
                    GeneratedRingLayer.Children.Add(
                        _secondaryAccommodationLayer);

                    secondaryInserted =
                        true;
                }

                _secondaryAccommodationLayer.Children.Add(
                    child);

                continue;
            }


            GeneratedRingLayer.Children.Add(
                child);
        }


        if (
            !outerInserted ||
            !primaryInserted ||
            !secondaryInserted)
        {
            throw new InvalidOperationException(
                "ARGUS Eye accommodation layers could not be constructed.");
        }


        _accommodationLayersPrepared =
            true;
    }


    private static Canvas CreateAccommodationLayer()
    {
        var rotation =
            new RotateTransform
            {
                Angle = 0.0
            };

        return new Canvas
        {
            Width = 220.0,
            Height = 220.0,

            IsHitTestVisible = false,

            RenderTransformOrigin =
                new Point(
                    0.5,
                    0.5),

            RenderTransform =
                rotation,

            // The generated energy rings contain multiple glow effects.
            //
            // Cache the finished optical assembly so WPF can transform the
            // composition instead of repeatedly re-rasterizing every path.
            CacheMode =
                new BitmapCache
                {
                    RenderAtScale =
                        1.35
                }
        };
    }


    private static void AddPaths(
        HashSet<UIElement> destination,
        IEnumerable<Path> source)
    {
        foreach (
            Path path
            in source)
        {
            destination.Add(
                path);
        }
    }


    // -------------------------------------------------------------------------
    // SMOOTH OPTICAL ACCOMMODATION
    //
    // Presence II proved the amount of motion was much closer to correct,
    // but the many eased sub-keyframes visually read as repeated stutters.
    //
    // Presence III uses long continuous sweeps.
    //
    // Each assembly:
    //
    //       zero
    //        ↓
    //   positive limit
    //        ↓
    //   negative limit
    //        ↓
    //       zero
    //        ↓
    //      repeat
    //
    // Velocity reaches zero only at the two actual gimbal limits.
    //
    // Crossing the neutral position remains continuous.
    //
    // Different amplitudes, durations and peak positions prevent the Eye
    // from reading as synchronized machinery.
    // -------------------------------------------------------------------------

    private void EnsureOperationalAccommodation()
    {
        EnsureAccommodationLayers();

        if (_operationalAccommodationActive)
        {
            return;
        }

        ResetBootAlignmentTransforms();

        _operationalAccommodationActive =
            true;


        StartSmoothAccommodation(
            _outerAccommodationLayer!,
            durationSeconds: 21.8,
            positiveAngle: 17.0,
            negativeAngle: -15.0,
            positivePeakFraction: 0.27,
            negativePeakFraction: 0.72);


        StartSmoothAccommodation(
            _primaryAccommodationLayer!,
            durationSeconds: 17.6,
            positiveAngle: 14.0,
            negativeAngle: -13.0,
            positivePeakFraction: 0.23,
            negativePeakFraction: 0.67);


        StartSmoothAccommodation(
            _secondaryAccommodationLayer!,
            durationSeconds: 25.4,
            positiveAngle: 19.0,
            negativeAngle: -18.0,
            positivePeakFraction: 0.31,
            negativePeakFraction: 0.77);
    }


    private static void StartSmoothAccommodation(
        Canvas layer,
        double durationSeconds,
        double positiveAngle,
        double negativeAngle,
        double positivePeakFraction,
        double negativePeakFraction)
    {
        if (
            layer.RenderTransform
            is not RotateTransform rotation)
        {
            rotation =
                new RotateTransform();

            layer.RenderTransform =
                rotation;
        }

        rotation.BeginAnimation(
            RotateTransform.AngleProperty,
            null);

        rotation.Angle =
            0.0;


        var animation =
            new DoubleAnimationUsingKeyFrames
            {
                Duration =
                    TimeSpan.FromSeconds(
                        durationSeconds),

                RepeatBehavior =
                    RepeatBehavior.Forever
            };


        animation.KeyFrames.Add(
            new LinearDoubleKeyFrame(
                0.0,
                KeyTime.FromTimeSpan(
                    TimeSpan.Zero)));


        // 0 -> positive limit.
        //
        // EaseOut starts with useful velocity and settles naturally at the
        // mechanical limit.
        animation.KeyFrames.Add(
            new EasingDoubleKeyFrame(
                positiveAngle,
                KeyTime.FromTimeSpan(
                    TimeSpan.FromSeconds(
                        durationSeconds *
                        positivePeakFraction)),
                new SineEase
                {
                    EasingMode =
                        EasingMode.EaseOut
                }));


        // Positive -> negative limit.
        //
        // EaseInOut is slow only at the physical limits and fast through the
        // neutral crossing. No fake stop in the middle.
        animation.KeyFrames.Add(
            new EasingDoubleKeyFrame(
                negativeAngle,
                KeyTime.FromTimeSpan(
                    TimeSpan.FromSeconds(
                        durationSeconds *
                        negativePeakFraction)),
                new SineEase
                {
                    EasingMode =
                        EasingMode.EaseInOut
                }));


        // Negative -> zero.
        //
        // EaseIn exits the mechanical limit gently but ends with velocity.
        // The repeated first segment begins with compatible forward velocity,
        // avoiding an obvious loop seam.
        animation.KeyFrames.Add(
            new EasingDoubleKeyFrame(
                0.0,
                KeyTime.FromTimeSpan(
                    TimeSpan.FromSeconds(
                        durationSeconds)),
                new SineEase
                {
                    EasingMode =
                        EasingMode.EaseIn
                }));


        rotation.BeginAnimation(
            RotateTransform.AngleProperty,
            animation,
            HandoffBehavior.SnapshotAndReplace);
    }


    private void StopOperationalAccommodation()
    {
        if (!_operationalAccommodationActive)
        {
            return;
        }

        _operationalAccommodationActive =
            false;

        StopAccommodationLayer(
            _outerAccommodationLayer);

        StopAccommodationLayer(
            _primaryAccommodationLayer);

        StopAccommodationLayer(
            _secondaryAccommodationLayer);
    }


    private static void StopAccommodationLayer(
        Canvas? layer)
    {
        if (
            layer?.RenderTransform
            is not RotateTransform rotation)
        {
            return;
        }

        rotation.BeginAnimation(
            RotateTransform.AngleProperty,
            null);

        rotation.Angle =
            0.0;
    }


    // -------------------------------------------------------------------------
    // BOOT CLOCK CLEANUP
    //
    // Existing AWAKENING correctly animates the individual structures during
    // startup.
    //
    // Those animations use FillBehavior.HoldEnd.
    //
    // Once Ready begins, the completed per-Path rotation clocks no longer
    // provide visual value. Remove them before beginning cached parent motion.
    // -------------------------------------------------------------------------

    private void ResetBootAlignmentTransforms()
    {
        ResetPathRotations(
            _outerEnergyLayer);

        ResetPathRotations(
            _outerCompanionRing);

        ResetPathRotations(
            _primaryRing);

        ResetPathRotations(
            _secondaryEnergyLayer);

        ResetPathRotations(
            _secondaryRing);


        if (
            CalibrationTickLayer.RenderTransform
            is RotateTransform calibrationRotation)
        {
            calibrationRotation.BeginAnimation(
                RotateTransform.AngleProperty,
                null);

            calibrationRotation.Angle =
                0.0;
        }
    }


    private static void ResetPathRotations(
        IEnumerable<Path> paths)
    {
        foreach (
            Path path
            in paths)
        {
            if (
                path.RenderTransform
                is not RotateTransform rotation)
            {
                continue;
            }

            rotation.BeginAnimation(
                RotateTransform.AngleProperty,
                null);

            rotation.Angle =
                0.0;
        }
    }


    // -------------------------------------------------------------------------
    // CALIBRATION SERVO
    //
    // The dashed inner instrumentation ring is not a fourth optical gimbal.
    //
    // It represents the stabilized reference instrument against which the
    // larger optical assemblies accommodate.
    //
    // Most of the time it makes tiny tracking corrections.
    //
    // Occasionally it performs a visibly quicker re-index:
    //
    //     track
    //       ->
    //     servo movement
    //       ->
    //     slight overshoot
    //       ->
    //     settle
    //
    // The movement is deliberately bounded. A complete revolution would read
    // as a loading spinner rather than precision instrumentation.
    // -------------------------------------------------------------------------

    private void EnsureCalibrationServo()
    {
        if (_calibrationServoActive)
        {
            return;
        }

        _calibrationServoActive =
            true;


        // The layer contains many tiny tick visuals.
        //
        // Cache the completed instrumentation layer and animate only its parent
        // transform, matching the performance lesson learned from the primary
        // optical assemblies.
        CalibrationTickLayer.CacheMode =
            new BitmapCache
            {
                RenderAtScale =
                    1.35
            };


        var rotation =
            new RotateTransform
            {
                CenterX =
                    37.0,

                CenterY =
                    37.0,

                Angle =
                    0.0
            };

        // Use the same single local pivot convention as boot.
        //
        // RenderTransformOrigin must remain neutral because RotateTransform
        // already owns the 37,37 mechanical centre.
        CalibrationTickLayer.RenderTransformOrigin =
            new Point(
                0.0,
                0.0);

        CalibrationTickLayer.RenderTransform =
            rotation;


        var animation =
            new DoubleAnimationUsingKeyFrames
            {
                Duration =
                    TimeSpan.FromSeconds(
                        71.0),

                RepeatBehavior =
                    RepeatBehavior.Forever
            };


        // Quiet tracking after entering Ready.
        AddCalibrationTrackingFrame(
            animation,
            angle: 0.0,
            seconds: 0.0);

        AddCalibrationTrackingFrame(
            animation,
            angle: 1.4,
            seconds: 6.0);

        AddCalibrationTrackingFrame(
            animation,
            angle: 2.8,
            seconds: 12.0);


        // -----------------------------------------------------------------
        // Re-index 1.
        //
        // Positive correction, visible overshoot, mechanical settle.
        // -----------------------------------------------------------------

        AddCalibrationServoFrame(
            animation,
            angle: 23.5,
            seconds: 13.10);

        AddCalibrationServoFrame(
            animation,
            angle: 27.5,
            seconds: 13.36);

        AddCalibrationServoFrame(
            animation,
            angle: 21.0,
            seconds: 13.90);


        // Quiet stabilization.
        AddCalibrationTrackingFrame(
            animation,
            angle: 18.5,
            seconds: 21.5);

        AddCalibrationTrackingFrame(
            animation,
            angle: 15.5,
            seconds: 28.7);


        // -----------------------------------------------------------------
        // Re-index 2.
        //
        // Opposite direction so the behaviour does not acquire an obvious
        // single rotational preference.
        // -----------------------------------------------------------------

        AddCalibrationServoFrame(
            animation,
            angle: -10.5,
            seconds: 29.80);

        AddCalibrationServoFrame(
            animation,
            angle: -14.5,
            seconds: 30.06);

        AddCalibrationServoFrame(
            animation,
            angle: -8.5,
            seconds: 30.62);


        // Quiet stabilization.
        AddCalibrationTrackingFrame(
            animation,
            angle: -6.2,
            seconds: 39.0);

        AddCalibrationTrackingFrame(
            animation,
            angle: -3.2,
            seconds: 46.8);


        // -----------------------------------------------------------------
        // Re-index 3.
        //
        // Smaller positive correction than the first.
        // -----------------------------------------------------------------

        AddCalibrationServoFrame(
            animation,
            angle: 17.0,
            seconds: 47.90);

        AddCalibrationServoFrame(
            animation,
            angle: 20.5,
            seconds: 48.16);

        AddCalibrationServoFrame(
            animation,
            angle: 14.2,
            seconds: 48.72);


        // Long quiet return toward neutral.
        AddCalibrationTrackingFrame(
            animation,
            angle: 10.5,
            seconds: 57.0);

        AddCalibrationTrackingFrame(
            animation,
            angle: 5.0,
            seconds: 65.0);

        AddCalibrationTrackingFrame(
            animation,
            angle: 0.0,
            seconds: 71.0);


        rotation.BeginAnimation(
            RotateTransform.AngleProperty,
            animation,
            HandoffBehavior.SnapshotAndReplace);
    }


    private static void AddCalibrationTrackingFrame(
        DoubleAnimationUsingKeyFrames animation,
        double angle,
        double seconds)
    {
        animation.KeyFrames.Add(
            new EasingDoubleKeyFrame(
                angle,
                KeyTime.FromTimeSpan(
                    TimeSpan.FromSeconds(
                        seconds)),
                new SineEase
                {
                    EasingMode =
                        EasingMode.EaseInOut
                }));
    }


    private static void AddCalibrationServoFrame(
        DoubleAnimationUsingKeyFrames animation,
        double angle,
        double seconds)
    {
        animation.KeyFrames.Add(
            new EasingDoubleKeyFrame(
                angle,
                KeyTime.FromTimeSpan(
                    TimeSpan.FromSeconds(
                        seconds)),
                new QuadraticEase
                {
                    EasingMode =
                        EasingMode.EaseOut
                }));
    }


    private void StopCalibrationServo()
    {
        if (!_calibrationServoActive)
        {
            return;
        }

        _calibrationServoActive =
            false;


        if (
            CalibrationTickLayer.RenderTransform
            is not RotateTransform rotation)
        {
            return;
        }


        rotation.BeginAnimation(
            RotateTransform.AngleProperty,
            null);

        rotation.Angle =
            0.0;
    }

    // -------------------------------------------------------------------------
    // CANONICAL EMITTER
    //
    // CenterBloom is now THE emitter.
    //
    // There is no separate idle bead/sprite.
    //
    // Boot already proved this emitted-light visual language works.
    //
    // Ready simply keeps the same emitter at a low baseline energy while two
    // translucent internal gradient fields move through it.
    // -------------------------------------------------------------------------

    private void ApplyEmitterEnergyRegime(
        EyeState state)
    {
        switch (state)
        {
            case EyeState.Offline:
                SetEmitterBaseline(
                    opacity: 0.0,
                    scale: 0.65);
                break;


            case EyeState.Initializing:
                // AWAKENING takes control immediately after this method returns.
                SetEmitterBaseline(
                    opacity: 0.0,
                    scale: 0.65);
                break;


            case EyeState.Ready:
                SetEmitterBaseline(
                    opacity: 0.34,
                    scale: 0.84);
                break;


            case EyeState.Listening:
                SetEmitterBaseline(
                    opacity: 0.38,
                    scale: 0.88);
                break;


            case EyeState.SignalDetected:
                SetEmitterBaseline(
                    opacity: 0.46,
                    scale: 0.94);
                break;


            case EyeState.Speaking:
                SetEmitterBaseline(
                    opacity: 0.58,
                    scale: 1.02);
                break;


            case EyeState.Alert:
                SetEmitterBaseline(
                    opacity: 0.72,
                    scale: 1.10);
                break;


            default:
                SetEmitterBaseline(
                    opacity: 0.34,
                    scale: 0.84);
                break;
        }
    }


    private void SetEmitterBaseline(
        double opacity,
        double scale)
    {
        // Clear completed boot / transient clocks before establishing the
        // persistent energy regime.

        CenterBloom.BeginAnimation(
            UIElement.OpacityProperty,
            null);

        CenterBloomScale.BeginAnimation(
            ScaleTransform.ScaleXProperty,
            null);

        CenterBloomScale.BeginAnimation(
            ScaleTransform.ScaleYProperty,
            null);


        CenterBloom.Opacity =
            opacity;

        CenterBloomScale.ScaleX =
            scale;

        CenterBloomScale.ScaleY =
            scale;
    }


    // -------------------------------------------------------------------------
    // INTERNAL PLASMA
    //
    // Only two tiny gradient fields move continuously.
    //
    // There is no GIF, PNG, video, bitmap generator or CPU noise field.
    //
    // Because the gradients are off-centre, counter-rotation causes energy to
    // redistribute inside the existing emitter.
    // -------------------------------------------------------------------------

    private void EnsureOperationalPlasma()
    {
        if (_operationalPlasmaActive)
        {
            return;
        }

        _operationalPlasmaActive =
            true;


        // -------------------------------------------------------------
        // Primary diffraction field.
        //
        // Tiny optical accommodation rather than rotation.
        // -------------------------------------------------------------

        var causticA =
            new DoubleAnimation
            {
                From =
                    -5.0,

                To =
                    6.0,

                Duration =
                    TimeSpan.FromSeconds(
                        6.8),

                AutoReverse =
                    true,

                RepeatBehavior =
                    RepeatBehavior.Forever,

                EasingFunction =
                    new SineEase
                    {
                        EasingMode =
                            EasingMode.EaseInOut
                    }
            };


        // -------------------------------------------------------------
        // Secondary diffraction field.
        //
        // Offset and slightly quicker so the combined diffraction shape
        // continuously changes without performing a circular lap.
        // -------------------------------------------------------------

        var causticB =
            new DoubleAnimation
            {
                From =
                    39.0,

                To =
                    52.0,

                Duration =
                    TimeSpan.FromSeconds(
                        5.1),

                AutoReverse =
                    true,

                RepeatBehavior =
                    RepeatBehavior.Forever,

                EasingFunction =
                    new SineEase
                    {
                        EasingMode =
                            EasingMode.EaseInOut
                    }
            };


        EmitterPlasmaRotationA.BeginAnimation(
            RotateTransform.AngleProperty,
            causticA,
            HandoffBehavior.SnapshotAndReplace);


        EmitterPlasmaRotationB.BeginAnimation(
            RotateTransform.AngleProperty,
            causticB,
            HandoffBehavior.SnapshotAndReplace);


        // -------------------------------------------------------------
        // Energy migration.
        //
        // Because these are thin diffraction spikes rather than solid
        // shapes, they can safely carry significantly more opacity.
        // -------------------------------------------------------------

        var causticOpacityA =
            new DoubleAnimation
            {
                From =
                    0.58,

                To =
                    0.96,

                Duration =
                    TimeSpan.FromSeconds(
                        3.4),

                AutoReverse =
                    true,

                RepeatBehavior =
                    RepeatBehavior.Forever,

                EasingFunction =
                    new SineEase
                    {
                        EasingMode =
                            EasingMode.EaseInOut
                    }
            };


        var causticOpacityB =
            new DoubleAnimation
            {
                From =
                    0.34,

                To =
                    0.72,

                Duration =
                    TimeSpan.FromSeconds(
                        4.7),

                AutoReverse =
                    true,

                RepeatBehavior =
                    RepeatBehavior.Forever,

                EasingFunction =
                    new SineEase
                    {
                        EasingMode =
                            EasingMode.EaseInOut
                    }
            };


        EmitterPlasmaFieldA.BeginAnimation(
            UIElement.OpacityProperty,
            causticOpacityA,
            HandoffBehavior.SnapshotAndReplace);


        EmitterPlasmaFieldB.BeginAnimation(
            UIElement.OpacityProperty,
            causticOpacityB,
            HandoffBehavior.SnapshotAndReplace);

        StartEmitterAcquisitionBlip();
    }

    // -------------------------------------------------------------------------
    // IDLE EMITTER ACQUISITION BLIP
    //
    // Operational presence without semantic meaning.
    //
    // The emitter spends most of its time quiet.
    //
    // Occasionally a short energy correction passes through the kernel:
    //
    //     baseline
    //        ->
    //     sharp acquisition
    //        ->
    //     small decay
    //        ->
    //     baseline
    //
    // This must never be interpreted as an alert or gameplay event.
    // -------------------------------------------------------------------------

    private void StartEmitterAcquisitionBlip()
    {
        StopEmitterAcquisitionBlip();


        const double cycleSeconds =
            43.0;


        // -----------------------------------------------------------------
        // GLINT OPACITY
        // -----------------------------------------------------------------

        var glintOpacity =
            new DoubleAnimationUsingKeyFrames
            {
                Duration =
                    TimeSpan.FromSeconds(
                        cycleSeconds),

                RepeatBehavior =
                    RepeatBehavior.Forever
            };


        AddEmitterGlintFrame(
            glintOpacity,
            value: 0.0,
            seconds: 0.0);

        AddEmitterGlintFrame(
            glintOpacity,
            value: 0.0,
            seconds: 8.45);

        AddEmitterGlintFrame(
            glintOpacity,
            value: 0.82,
            seconds: 8.62);

        AddEmitterGlintFrame(
            glintOpacity,
            value: 0.46,
            seconds: 8.84);

        AddEmitterGlintFrame(
            glintOpacity,
            value: 0.0,
            seconds: 9.18);


        AddEmitterGlintFrame(
            glintOpacity,
            value: 0.0,
            seconds: 26.72);

        AddEmitterGlintFrame(
            glintOpacity,
            value: 1.00,
            seconds: 26.90);

        AddEmitterGlintFrame(
            glintOpacity,
            value: 0.58,
            seconds: 27.16);

        AddEmitterGlintFrame(
            glintOpacity,
            value: 0.0,
            seconds: 27.52);


        AddEmitterGlintFrame(
            glintOpacity,
            value: 0.0,
            seconds: cycleSeconds);


        // -----------------------------------------------------------------
        // GLINT SCALE
        //
        // Tightens first, then snaps outward slightly.
        // -----------------------------------------------------------------

        var glintScale =
            new DoubleAnimationUsingKeyFrames
            {
                Duration =
                    TimeSpan.FromSeconds(
                        cycleSeconds),

                RepeatBehavior =
                    RepeatBehavior.Forever
            };


        AddEmitterGlintFrame(
            glintScale,
            value: 0.84,
            seconds: 0.0);

        AddEmitterGlintFrame(
            glintScale,
            value: 0.84,
            seconds: 8.45);

        AddEmitterGlintFrame(
            glintScale,
            value: 1.08,
            seconds: 8.62);

        AddEmitterGlintFrame(
            glintScale,
            value: 0.96,
            seconds: 8.84);

        AddEmitterGlintFrame(
            glintScale,
            value: 0.88,
            seconds: 9.18);


        AddEmitterGlintFrame(
            glintScale,
            value: 0.88,
            seconds: 26.72);

        AddEmitterGlintFrame(
            glintScale,
            value: 1.14,
            seconds: 26.90);

        AddEmitterGlintFrame(
            glintScale,
            value: 1.00,
            seconds: 27.16);

        AddEmitterGlintFrame(
            glintScale,
            value: 0.84,
            seconds: 27.52);


        AddEmitterGlintFrame(
            glintScale,
            value: 0.84,
            seconds: cycleSeconds);


        // -----------------------------------------------------------------
        // EXISTING AMBIENT HALO
        //
        // Very small corresponding energy rise.
        //
        // This makes the blip feel like energy passed through the existing
        // emitter rather than a separate graphic flashing on top.
        // -----------------------------------------------------------------

        var haloOpacity =
            new DoubleAnimationUsingKeyFrames
            {
                Duration =
                    TimeSpan.FromSeconds(
                        cycleSeconds),

                RepeatBehavior =
                    RepeatBehavior.Forever
            };


        AddEmitterGlintFrame(
            haloOpacity,
            value: 0.58,
            seconds: 0.0);

        AddEmitterGlintFrame(
            haloOpacity,
            value: 0.58,
            seconds: 8.45);

        AddEmitterGlintFrame(
            haloOpacity,
            value: 0.78,
            seconds: 8.62);

        AddEmitterGlintFrame(
            haloOpacity,
            value: 0.66,
            seconds: 8.90);

        AddEmitterGlintFrame(
            haloOpacity,
            value: 0.58,
            seconds: 9.28);


        AddEmitterGlintFrame(
            haloOpacity,
            value: 0.58,
            seconds: 26.72);

        AddEmitterGlintFrame(
            haloOpacity,
            value: 0.86,
            seconds: 26.90);

        AddEmitterGlintFrame(
            haloOpacity,
            value: 0.69,
            seconds: 27.20);

        AddEmitterGlintFrame(
            haloOpacity,
            value: 0.58,
            seconds: 27.62);


        AddEmitterGlintFrame(
            haloOpacity,
            value: 0.58,
            seconds: cycleSeconds);


        EmitterAcquisitionGlint.BeginAnimation(
            UIElement.OpacityProperty,
            glintOpacity,
            HandoffBehavior.SnapshotAndReplace);


        EmitterAcquisitionGlintScale.BeginAnimation(
            ScaleTransform.ScaleXProperty,
            glintScale,
            HandoffBehavior.SnapshotAndReplace);


        EmitterAcquisitionGlintScale.BeginAnimation(
            ScaleTransform.ScaleYProperty,
            glintScale.Clone(),
            HandoffBehavior.SnapshotAndReplace);


        EmitterAmbientHalo.BeginAnimation(
            UIElement.OpacityProperty,
            haloOpacity,
            HandoffBehavior.SnapshotAndReplace);
    }


    private void StopEmitterAcquisitionBlip()
    {
        EmitterAcquisitionGlint.BeginAnimation(
            UIElement.OpacityProperty,
            null);


        EmitterAcquisitionGlintScale.BeginAnimation(
            ScaleTransform.ScaleXProperty,
            null);


        EmitterAcquisitionGlintScale.BeginAnimation(
            ScaleTransform.ScaleYProperty,
            null);


        EmitterAmbientHalo.BeginAnimation(
            UIElement.OpacityProperty,
            null);


        EmitterAcquisitionGlint.Opacity =
            0.0;


        EmitterAcquisitionGlintScale.ScaleX =
            0.84;

        EmitterAcquisitionGlintScale.ScaleY =
            0.84;


        EmitterAmbientHalo.Opacity =
            0.58;
    }


    private static void AddEmitterGlintFrame(
        DoubleAnimationUsingKeyFrames animation,
        double value,
        double seconds)
    {
        animation.KeyFrames.Add(
            new EasingDoubleKeyFrame(
                value,
                KeyTime.FromTimeSpan(
                    TimeSpan.FromSeconds(
                        seconds)),
                new QuadraticEase
                {
                    EasingMode =
                        EasingMode.EaseInOut
                }));
    }

    private void StopOperationalPlasma()
    {
        if (!_operationalPlasmaActive)
        {
            return;
        }

        _operationalPlasmaActive =
            false;


        EmitterPlasmaRotationA.BeginAnimation(
            RotateTransform.AngleProperty,
            null);

        EmitterPlasmaRotationB.BeginAnimation(
            RotateTransform.AngleProperty,
            null);

        EmitterPlasmaFieldA.BeginAnimation(
            UIElement.OpacityProperty,
            null);

        EmitterPlasmaFieldB.BeginAnimation(
            UIElement.OpacityProperty,
            null);


        EmitterPlasmaRotationA.Angle =
            0.0;

        EmitterPlasmaRotationB.Angle =
            0.0;

        EmitterPlasmaFieldA.Opacity =
            0.0;

        EmitterPlasmaFieldB.Opacity =
            0.0;

        StopEmitterAcquisitionBlip();
    }


    // -------------------------------------------------------------------------
    // TRANSIENT SEMANTIC EXPRESSION
    //
    // VisualResponse already owns the renderer-facing meaning.
    //
    // This method only changes how that established meaning appears.
    //
    // Transient blooms rise FROM the persistent emitter baseline and return
    // there instead of pretending the centre was previously black.
    // -------------------------------------------------------------------------

    private void RenderVisualResponse(
        VisualResponse response)
    {
        double importance =
            response.Importance switch
            {
                VisualImportance.Low =>
                    0.72,

                VisualImportance.Normal =>
                    0.86,

                VisualImportance.High =>
                    1.0,

                VisualImportance.Critical =>
                    1.12,

                _ =>
                    0.86
            };


        switch (response.Kind)
        {
            case VisualResponseKind.AcknowledgementPulse:
                PlayExpressionBloom(
                    peakOpacity:
                        Math.Min(
                            0.38,
                            0.31 * importance),
                    peakScale:
                        0.94,
                    durationMilliseconds:
                        360);
                break;


            case VisualResponseKind.ProgressUpdate:
                {
                    double progress =
                        Math.Clamp(
                            response.Progress,
                            0.0,
                            1.0);

                    PlayExpressionBloom(
                        peakOpacity:
                            Math.Min(
                                0.46,
                                (
                                    0.22 +
                                    (0.17 * progress)
                                ) *
                                importance),
                        peakScale:
                            0.86 +
                            (0.11 * progress),
                        durationMilliseconds:
                            340);

                    break;
                }


            case VisualResponseKind.CompletionPulse:
                PlayExpressionBloom(
                    peakOpacity:
                        Math.Min(
                            0.86,
                            0.78 * importance),
                    peakScale:
                        1.12,
                    durationMilliseconds:
                        700);
                break;


            case VisualResponseKind.WarningPulse:
                PlayExpressionBloom(
                    peakOpacity:
                        Math.Min(
                            0.88,
                            0.76 * importance),
                    peakScale:
                        1.14,
                    durationMilliseconds:
                        520);
                break;


            case VisualResponseKind.CriticalSurge:
                PlayExpressionBloom(
                    peakOpacity:
                        0.98,
                    peakScale:
                        1.24,
                    durationMilliseconds:
                        760);
                break;


            case VisualResponseKind.None:
            default:
                break;
        }
    }


    private void PlayExpressionBloom(
        double peakOpacity,
        double peakScale,
        int durationMilliseconds)
    {
        double baselineOpacity =
            CenterBloom.Opacity;

        double baselineScale =
            CenterBloomScale.ScaleX;


        peakOpacity =
            Math.Max(
                baselineOpacity,
                peakOpacity);

        peakScale =
            Math.Max(
                baselineScale,
                peakScale);


        double peakTime =
            durationMilliseconds *
            0.30;

        double holdTime =
            durationMilliseconds *
            0.48;


        var opacity =
            new DoubleAnimationUsingKeyFrames
            {
                Duration =
                    TimeSpan.FromMilliseconds(
                        durationMilliseconds),

                FillBehavior =
                    FillBehavior.Stop
            };


        opacity.KeyFrames.Add(
            new LinearDoubleKeyFrame(
                baselineOpacity,
                KeyTime.FromTimeSpan(
                    TimeSpan.Zero)));


        opacity.KeyFrames.Add(
            new EasingDoubleKeyFrame(
                peakOpacity,
                KeyTime.FromTimeSpan(
                    TimeSpan.FromMilliseconds(
                        peakTime)),
                new QuadraticEase
                {
                    EasingMode =
                        EasingMode.EaseOut
                }));


        opacity.KeyFrames.Add(
            new LinearDoubleKeyFrame(
                peakOpacity,
                KeyTime.FromTimeSpan(
                    TimeSpan.FromMilliseconds(
                        holdTime))));


        opacity.KeyFrames.Add(
            new EasingDoubleKeyFrame(
                baselineOpacity,
                KeyTime.FromTimeSpan(
                    TimeSpan.FromMilliseconds(
                        durationMilliseconds)),
                new QuadraticEase
                {
                    EasingMode =
                        EasingMode.EaseIn
                }));


        var scale =
            new DoubleAnimationUsingKeyFrames
            {
                Duration =
                    TimeSpan.FromMilliseconds(
                        durationMilliseconds),

                FillBehavior =
                    FillBehavior.Stop
            };


        scale.KeyFrames.Add(
            new LinearDoubleKeyFrame(
                baselineScale,
                KeyTime.FromTimeSpan(
                    TimeSpan.Zero)));


        scale.KeyFrames.Add(
            new EasingDoubleKeyFrame(
                peakScale,
                KeyTime.FromTimeSpan(
                    TimeSpan.FromMilliseconds(
                        peakTime)),
                new QuadraticEase
                {
                    EasingMode =
                        EasingMode.EaseOut
                }));


        scale.KeyFrames.Add(
            new EasingDoubleKeyFrame(
                baselineScale,
                KeyTime.FromTimeSpan(
                    TimeSpan.FromMilliseconds(
                        durationMilliseconds)),
                new QuadraticEase
                {
                    EasingMode =
                        EasingMode.EaseInOut
                }));


        CenterBloom.BeginAnimation(
            UIElement.OpacityProperty,
            opacity,
            HandoffBehavior.SnapshotAndReplace);


        CenterBloomScale.BeginAnimation(
            ScaleTransform.ScaleXProperty,
            scale,
            HandoffBehavior.SnapshotAndReplace);


        CenterBloomScale.BeginAnimation(
            ScaleTransform.ScaleYProperty,
            scale.Clone(),
            HandoffBehavior.SnapshotAndReplace);
    }
}