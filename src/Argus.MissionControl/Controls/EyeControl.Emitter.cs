using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Shapes;
using Argus.MissionControl.Models;

namespace Argus.MissionControl.Controls;

// -----------------------------------------------------------------------------
// CANONICAL ARGUS EMITTER — E2 RADIAL ENERGY KERNEL
//
// E2 is the persistent central energy system of the ARGUS Eye.
//
// The same emitter exists through:
//
//     Initializing
//         staged ignition and containment acquisition
//
//     Ready
//         continuously powered, restrained operational presence
//
//     Listening / SignalDetected
//         bounded increases in visual attention
//
//     Speaking
//         energized baseline; future real speech lifecycle may provide cadence
//
//     Alert
//         stronger contained energy without changing emitter identity
//
// The emitter belongs to Presentation.
//
// It does not determine game truth, Understanding, Judgement or Expression.
//
// Mechanical rings and calibration instrumentation remain independently owned.
// -----------------------------------------------------------------------------
public partial class EyeControl
{

    private bool _canonicalE2Built;

    private bool _canonicalE2RotorsRunning;


    private Grid _canonicalE2Root =
        null!;

    private Ellipse _canonicalE2Atmosphere =
        null!;

    private Ellipse _canonicalE2BurstShell =
        null!;

    private Ellipse _canonicalE2Core =
        null!;

    private Ellipse _canonicalE2InterferenceA =
        null!;

    private Ellipse _canonicalE2InterferenceB =
        null!;

    private Ellipse _canonicalE2InnerContainment =
        null!;

    private Ellipse _canonicalE2Nucleus =
        null!;


    private readonly List<CanonicalE2Rotor>
        _canonicalE2Rotors =
            [];


    private static readonly Point CanonicalE2Centre =
        new(
            0.5,
            0.5);


    // =========================================================================
    // STATE ENTRY POINT
    //
    // Called once, at the END of EyeControl.ApplyState().
    //
    // Ring behaviour has already completed its own state work before this
    // method receives control.
    // =========================================================================

    private void ApplyCanonicalE2EmitterState(
        EyeState state)
    {
        EnsureCanonicalE2Emitter();


        // The old #849 / CenterBloom implementation remains in source during
        // this acceptance pass, but it is no longer the visible emitter.
        //
        // Keeping it temporarily preserves an easy rollback while preventing
        // two emitters from appearing at once.

        CenterBloom.Visibility =
            Visibility.Collapsed;


        StopEmitterAcquisitionBlip();
        StopOperationalPlasma();


        switch (state)
        {
            case EyeState.Offline:

                CanonicalE2StopIdleBlip();
                CanonicalE2ClearTransientAnimations();

                _canonicalE2Root.Visibility =
                    Visibility.Collapsed;

                break;


            case EyeState.Initializing:

                CanonicalE2StopIdleBlip();
                CanonicalE2RunBootSequence();

                break;


            case EyeState.Ready:

                CanonicalE2StartIdleBlip();

                break;


            case EyeState.Listening:

                CanonicalE2PrepareBaseVisual();

                _canonicalE2Root.Opacity =
                    0.82;

                CanonicalE2SetScale(
                    _canonicalE2Core,
                    1.035);

                _canonicalE2BurstShell.Opacity =
                    0.11;

                break;


            case EyeState.SignalDetected:

                CanonicalE2PrepareBaseVisual();

                _canonicalE2Root.Opacity =
                    0.88;

                CanonicalE2SetScale(
                    _canonicalE2Core,
                    1.055);

                _canonicalE2BurstShell.Opacity =
                    0.18;

                break;


            case EyeState.Speaking:

                // Real Speaking currently receives only a conservative
                // baseline.
                //
                // Future voice-output lifecycle will drive cadence rather than
                // this static state doing fake phoneme work.

                CanonicalE2PrepareBaseVisual();

                _canonicalE2Root.Opacity =
                    0.93;

                CanonicalE2SetScale(
                    _canonicalE2Root,
                    1.035);

                CanonicalE2SetScale(
                    _canonicalE2Core,
                    1.08);

                _canonicalE2BurstShell.Opacity =
                    0.24;

                break;


            case EyeState.Alert:

                CanonicalE2PrepareBaseVisual();

                _canonicalE2Root.Opacity =
                    1.00;

                CanonicalE2SetScale(
                    _canonicalE2Core,
                    1.10);

                _canonicalE2BurstShell.Opacity =
                    0.36;

                break;


            default:

                CanonicalE2StartIdleBlip();

                break;
        }
    }


    // =========================================================================
    // BUILD THE CANONICAL E2 OBJECT
    // =========================================================================

    private void EnsureCanonicalE2Emitter()
    {
        if (_canonicalE2Built)
        {
            return;
        }


        _canonicalE2Built =
            true;


        _canonicalE2Root =
            new Grid
            {
                Width =
                    46.0,

                Height =
                    46.0,

                HorizontalAlignment =
                    HorizontalAlignment.Center,

                VerticalAlignment =
                    VerticalAlignment.Center,

                Visibility =
                    Visibility.Collapsed,

                IsHitTestVisible =
                    false,

                Opacity =
                    0.74,

                RenderTransformOrigin =
                    CanonicalE2Centre,

                RenderTransform =
                    new ScaleTransform(
                        1.0,
                        1.0),

                CacheMode =
                    new BitmapCache
                    {
                        RenderAtScale =
                            2.0
                    }
            };


        Panel.SetZIndex(
            _canonicalE2Root,
            110);


        // -----------------------------------------------------------------
        // Diffuse atmosphere.
        //
        // There is deliberately no clean outer silhouette here.
        // -----------------------------------------------------------------

        _canonicalE2Atmosphere =
            new Ellipse
            {
                Width =
                    34.0,

                Height =
                    34.0,

                Fill =
                    CanonicalE2CreateRadialBrush(
                        centreAlpha: 72,
                        midAlpha: 36,
                        edgeAlpha: 0,
                        red: 72,
                        green: 210,
                        blue: 255),

                Effect =
                    CanonicalE2Glow(
                        radius: 10.0,
                        opacity: 0.32)
            };


        // -----------------------------------------------------------------
        // Outward energy compression shell.
        //
        // Nearly invisible at rest.
        // -----------------------------------------------------------------

        _canonicalE2BurstShell =
            new Ellipse
            {
                Width =
                    29.0,

                Height =
                    29.0,

                Fill =
                    Brushes.Transparent,

                Stroke =
                    CanonicalE2Brush(
                        alpha: 190,
                        red: 94,
                        green: 228,
                        blue: 255),

                StrokeThickness =
                    1.15,

                Opacity =
                    0.07,

                RenderTransformOrigin =
                    CanonicalE2Centre,

                RenderTransform =
                    new ScaleTransform(
                        1.0,
                        1.0),

                Effect =
                    CanonicalE2Glow(
                        radius: 7.0,
                        opacity: 0.48)
            };


        // -----------------------------------------------------------------
        // Filled energy volume.
        //
        // This is why E2 reads as an emitter rather than an empty HUD ring.
        // -----------------------------------------------------------------

        _canonicalE2Core =
            new Ellipse
            {
                Width =
                    19.5,

                Height =
                    19.5,

                Fill =
                    CanonicalE2CreateEnergyBodyBrush(),

                Opacity =
                    1.0,

                RenderTransformOrigin =
                    CanonicalE2Centre,

                RenderTransform =
                    new ScaleTransform(
                        1.0,
                        1.0),

                Effect =
                    CanonicalE2Glow(
                        radius: 9.0,
                        opacity: 0.62)
            };


        // -----------------------------------------------------------------
        // Radial interference A.
        //
        // Irregular segmentation prevents a sterile targeting-reticle read.
        // -----------------------------------------------------------------

        _canonicalE2InterferenceA =
            new Ellipse
            {
                Width =
                    24.0,

                Height =
                    24.0,

                Fill =
                    Brushes.Transparent,

                Stroke =
                    CanonicalE2Brush(
                        alpha: 188,
                        red: 91,
                        green: 229,
                        blue: 255),

                StrokeThickness =
                    1.15,

                StrokeDashArray =
                    new DoubleCollection
                    {
                        4.8,
                        1.6,
                        1.0,
                        1.4,
                        2.1,
                        1.8
                    },

                RenderTransformOrigin =
                    CanonicalE2Centre
            };


        CanonicalE2AttachRotor(
            _canonicalE2InterferenceA,
            initialAngle: 7.0,
            durationSeconds: 13.8);


        // -----------------------------------------------------------------
        // Radial interference B.
        //
        // Smaller counter-moving field.
        // -----------------------------------------------------------------

        _canonicalE2InterferenceB =
            new Ellipse
            {
                Width =
                    15.0,

                Height =
                    15.0,

                Fill =
                    Brushes.Transparent,

                Stroke =
                    CanonicalE2Brush(
                        alpha: 174,
                        red: 135,
                        green: 241,
                        blue: 255),

                StrokeThickness =
                    0.90,

                StrokeDashArray =
                    new DoubleCollection
                    {
                        1.1,
                        1.0,
                        2.6,
                        1.3,
                        0.7,
                        1.2
                    },

                RenderTransformOrigin =
                    CanonicalE2Centre
            };


        CanonicalE2AttachRotor(
            _canonicalE2InterferenceB,
            initialAngle: 31.0,
            durationSeconds: -18.4);


        // -----------------------------------------------------------------
        // Inner containment.
        // -----------------------------------------------------------------

        _canonicalE2InnerContainment =
            new Ellipse
            {
                Width =
                    12.0,

                Height =
                    12.0,

                Fill =
                    Brushes.Transparent,

                Stroke =
                    CanonicalE2Brush(
                        alpha: 120,
                        red: 175,
                        green: 246,
                        blue: 255),

                StrokeThickness =
                    0.75
            };


        // -----------------------------------------------------------------
        // Hot focal nucleus.
        //
        // Tiny enough not to become a literal pupil.
        // -----------------------------------------------------------------

        _canonicalE2Nucleus =
            new Ellipse
            {
                Width =
                    3.2,

                Height =
                    3.2,

                Fill =
                    CanonicalE2CreateNucleusBrush(),

                Effect =
                    CanonicalE2Glow(
                        radius: 6.0,
                        opacity: 0.78)
            };


        _canonicalE2Root.Children.Add(
            _canonicalE2Atmosphere);

        _canonicalE2Root.Children.Add(
            _canonicalE2BurstShell);

        _canonicalE2Root.Children.Add(
            _canonicalE2InterferenceA);

        _canonicalE2Root.Children.Add(
            _canonicalE2Core);

        _canonicalE2Root.Children.Add(
            _canonicalE2InterferenceB);

        _canonicalE2Root.Children.Add(
            _canonicalE2InnerContainment);

        _canonicalE2Root.Children.Add(
            _canonicalE2Nucleus);


        EyeVisualRoot.Children.Add(
            _canonicalE2Root);


        // Legacy emitter stays physically present for rollback but invisible.

        CenterBloom.Visibility =
            Visibility.Collapsed;


        CanonicalE2StartRotors();
    }


    // =========================================================================
    // BOOT
    //
    // SAME E2 OBJECT:
    //
    //     0.00  dark
    //
    //     0.15  nucleus begins ignition
    //
    //     0.34  energy volume begins forming
    //
    //     0.60  interference becomes visible
    //
    //     0.90  containment acquires
    //
    //     1.08  brief energy surge
    //
    //     1.50  settled E2
    //
    // Ring boot code is untouched.
    // =========================================================================

    private void CanonicalE2RunBootSequence()
    {
        CanonicalE2ClearTransientAnimations();


        _canonicalE2Root.Visibility =
            Visibility.Visible;


        CanonicalE2SetScale(
            _canonicalE2Root,
            0.92);

        CanonicalE2SetScale(
            _canonicalE2Core,
            0.30);

        CanonicalE2SetScale(
            _canonicalE2BurstShell,
            0.78);


        _canonicalE2Root.Opacity =
            0.0;

        _canonicalE2Atmosphere.Opacity =
            0.05;

        _canonicalE2Core.Opacity =
            0.0;

        _canonicalE2InterferenceA.Opacity =
            0.0;

        _canonicalE2InterferenceB.Opacity =
            0.0;

        _canonicalE2InnerContainment.Opacity =
            0.0;

        _canonicalE2Nucleus.Opacity =
            0.0;

        _canonicalE2BurstShell.Opacity =
            0.0;


        // -----------------------------------------------------------------
        // ROOT / overall power.
        // -----------------------------------------------------------------

        var rootOpacity =
            new DoubleAnimationUsingKeyFrames
            {
                Duration =
                    TimeSpan.FromMilliseconds(
                        1500),

                FillBehavior =
                    FillBehavior.HoldEnd
            };


        CanonicalE2AddFrame(
            rootOpacity,
            0.00,
            0);

        CanonicalE2AddFrame(
            rootOpacity,
            0.08,
            220);

        CanonicalE2AddFrame(
            rootOpacity,
            0.28,
            450);

        CanonicalE2AddFrame(
            rootOpacity,
            0.66,
            800);

        CanonicalE2AddFrame(
            rootOpacity,
            0.86,
            1150);

        CanonicalE2AddFrame(
            rootOpacity,
            0.74,
            1500);


        _canonicalE2Root.BeginAnimation(
            UIElement.OpacityProperty,
            rootOpacity,
            HandoffBehavior.SnapshotAndReplace);


        // -----------------------------------------------------------------
        // Ambient field.
        // -----------------------------------------------------------------

        var atmosphereOpacity =
            new DoubleAnimationUsingKeyFrames
            {
                Duration =
                    TimeSpan.FromMilliseconds(
                        1500),

                FillBehavior =
                    FillBehavior.HoldEnd
            };


        CanonicalE2AddFrame(
            atmosphereOpacity,
            0.05,
            0);

        CanonicalE2AddFrame(
            atmosphereOpacity,
            0.18,
            300);

        CanonicalE2AddFrame(
            atmosphereOpacity,
            0.56,
            700);

        CanonicalE2AddFrame(
            atmosphereOpacity,
            1.00,
            1100);

        CanonicalE2AddFrame(
            atmosphereOpacity,
            1.00,
            1500);


        _canonicalE2Atmosphere.BeginAnimation(
            UIElement.OpacityProperty,
            atmosphereOpacity,
            HandoffBehavior.SnapshotAndReplace);


        // -----------------------------------------------------------------
        // Nucleus ignition.
        // -----------------------------------------------------------------

        var nucleusOpacity =
            new DoubleAnimationUsingKeyFrames
            {
                Duration =
                    TimeSpan.FromMilliseconds(
                        1500),

                FillBehavior =
                    FillBehavior.HoldEnd
            };


        CanonicalE2AddFrame(
            nucleusOpacity,
            0.00,
            0);

        CanonicalE2AddFrame(
            nucleusOpacity,
            0.00,
            150);

        CanonicalE2AddFrame(
            nucleusOpacity,
            0.35,
            300);

        CanonicalE2AddFrame(
            nucleusOpacity,
            1.00,
            470);

        CanonicalE2AddFrame(
            nucleusOpacity,
            0.90,
            700);

        CanonicalE2AddFrame(
            nucleusOpacity,
            1.00,
            1500);


        _canonicalE2Nucleus.BeginAnimation(
            UIElement.OpacityProperty,
            nucleusOpacity,
            HandoffBehavior.SnapshotAndReplace);


        // -----------------------------------------------------------------
        // Core energy volume.
        // -----------------------------------------------------------------

        var coreOpacity =
            new DoubleAnimationUsingKeyFrames
            {
                Duration =
                    TimeSpan.FromMilliseconds(
                        1500),

                FillBehavior =
                    FillBehavior.HoldEnd
            };


        CanonicalE2AddFrame(
            coreOpacity,
            0.00,
            0);

        CanonicalE2AddFrame(
            coreOpacity,
            0.00,
            340);

        CanonicalE2AddFrame(
            coreOpacity,
            0.32,
            520);

        CanonicalE2AddFrame(
            coreOpacity,
            0.86,
            830);

        CanonicalE2AddFrame(
            coreOpacity,
            1.00,
            1120);

        CanonicalE2AddFrame(
            coreOpacity,
            1.00,
            1500);


        _canonicalE2Core.BeginAnimation(
            UIElement.OpacityProperty,
            coreOpacity,
            HandoffBehavior.SnapshotAndReplace);


        var coreScale =
            new DoubleAnimationUsingKeyFrames
            {
                Duration =
                    TimeSpan.FromMilliseconds(
                        1500),

                FillBehavior =
                    FillBehavior.HoldEnd
            };


        CanonicalE2AddFrame(
            coreScale,
            0.30,
            0);

        CanonicalE2AddFrame(
            coreScale,
            0.30,
            340);

        CanonicalE2AddFrame(
            coreScale,
            0.55,
            520);

        CanonicalE2AddFrame(
            coreScale,
            0.90,
            780);

        CanonicalE2AddFrame(
            coreScale,
            1.10,
            1020);

        CanonicalE2AddFrame(
            coreScale,
            1.00,
            1350);

        CanonicalE2AddFrame(
            coreScale,
            1.00,
            1500);


        if (
            _canonicalE2Core.RenderTransform
            is ScaleTransform coreTransform)
        {
            coreTransform.BeginAnimation(
                ScaleTransform.ScaleXProperty,
                coreScale,
                HandoffBehavior.SnapshotAndReplace);

            coreTransform.BeginAnimation(
                ScaleTransform.ScaleYProperty,
                coreScale.Clone(),
                HandoffBehavior.SnapshotAndReplace);
        }


        // -----------------------------------------------------------------
        // Circular interference acquisition.
        // -----------------------------------------------------------------

        DoubleAnimationUsingKeyFrames interferenceOpacity =
            new()
            {
                Duration =
                    TimeSpan.FromMilliseconds(
                        1500),

                FillBehavior =
                    FillBehavior.HoldEnd
            };


        CanonicalE2AddFrame(
            interferenceOpacity,
            0.00,
            0);

        CanonicalE2AddFrame(
            interferenceOpacity,
            0.00,
            600);

        CanonicalE2AddFrame(
            interferenceOpacity,
            0.25,
            760);

        CanonicalE2AddFrame(
            interferenceOpacity,
            0.75,
            1050);

        CanonicalE2AddFrame(
            interferenceOpacity,
            1.00,
            1350);

        CanonicalE2AddFrame(
            interferenceOpacity,
            1.00,
            1500);


        _canonicalE2InterferenceA.BeginAnimation(
            UIElement.OpacityProperty,
            interferenceOpacity,
            HandoffBehavior.SnapshotAndReplace);


        var secondaryInterferenceOpacity =
            interferenceOpacity.Clone();


        secondaryInterferenceOpacity.BeginTime =
            TimeSpan.FromMilliseconds(
                80);


        _canonicalE2InterferenceB.BeginAnimation(
            UIElement.OpacityProperty,
            secondaryInterferenceOpacity,
            HandoffBehavior.SnapshotAndReplace);


        // -----------------------------------------------------------------
        // Inner containment.
        // -----------------------------------------------------------------

        DoubleAnimationUsingKeyFrames containmentOpacity =
            new()
            {
                Duration =
                    TimeSpan.FromMilliseconds(
                        1500),

                FillBehavior =
                    FillBehavior.HoldEnd
            };


        CanonicalE2AddFrame(
            containmentOpacity,
            0.00,
            0);

        CanonicalE2AddFrame(
            containmentOpacity,
            0.00,
            720);

        CanonicalE2AddFrame(
            containmentOpacity,
            0.48,
            980);

        CanonicalE2AddFrame(
            containmentOpacity,
            1.00,
            1280);

        CanonicalE2AddFrame(
            containmentOpacity,
            1.00,
            1500);


        _canonicalE2InnerContainment.BeginAnimation(
            UIElement.OpacityProperty,
            containmentOpacity,
            HandoffBehavior.SnapshotAndReplace);


        // -----------------------------------------------------------------
        // Final containment surge.
        //
        // Same emitter.
        // No swapped boot lightbulb.
        // -----------------------------------------------------------------

        DoubleAnimationUsingKeyFrames shellOpacity =
            new()
            {
                Duration =
                    TimeSpan.FromMilliseconds(
                        1500),

                FillBehavior =
                    FillBehavior.HoldEnd
            };


        CanonicalE2AddFrame(
            shellOpacity,
            0.00,
            0);

        CanonicalE2AddFrame(
            shellOpacity,
            0.00,
            900);

        CanonicalE2AddFrame(
            shellOpacity,
            0.58,
            1080);

        CanonicalE2AddFrame(
            shellOpacity,
            0.20,
            1260);

        CanonicalE2AddFrame(
            shellOpacity,
            0.07,
            1500);


        _canonicalE2BurstShell.BeginAnimation(
            UIElement.OpacityProperty,
            shellOpacity,
            HandoffBehavior.SnapshotAndReplace);


        DoubleAnimationUsingKeyFrames shellScale =
            new()
            {
                Duration =
                    TimeSpan.FromMilliseconds(
                        1500),

                FillBehavior =
                    FillBehavior.HoldEnd
            };


        CanonicalE2AddFrame(
            shellScale,
            0.78,
            0);

        CanonicalE2AddFrame(
            shellScale,
            0.78,
            900);

        CanonicalE2AddFrame(
            shellScale,
            1.18,
            1080);

        CanonicalE2AddFrame(
            shellScale,
            1.05,
            1260);

        CanonicalE2AddFrame(
            shellScale,
            1.00,
            1500);


        if (
            _canonicalE2BurstShell.RenderTransform
            is ScaleTransform shellTransform)
        {
            shellTransform.BeginAnimation(
                ScaleTransform.ScaleXProperty,
                shellScale,
                HandoffBehavior.SnapshotAndReplace);

            shellTransform.BeginAnimation(
                ScaleTransform.ScaleYProperty,
                shellScale.Clone(),
                HandoffBehavior.SnapshotAndReplace);
        }
    }


    // =========================================================================
    // READY / OCCASIONAL SIGN OF LIFE
    // =========================================================================

    private void CanonicalE2StartIdleBlip()
    {
        CanonicalE2PrepareBaseVisual();


        const double cycleSeconds =
            18.0;


        // -----------------------------------------------------------------
        // Root energy.
        // -----------------------------------------------------------------

        var rootOpacity =
            new DoubleAnimationUsingKeyFrames
            {
                Duration =
                    TimeSpan.FromSeconds(
                        cycleSeconds),

                RepeatBehavior =
                    RepeatBehavior.Forever
            };


        CanonicalE2AddFrameSeconds(
            rootOpacity,
            0.74,
            0.0);

        CanonicalE2AddFrameSeconds(
            rootOpacity,
            0.74,
            5.55);

        CanonicalE2AddFrameSeconds(
            rootOpacity,
            0.98,
            5.82);

        CanonicalE2AddFrameSeconds(
            rootOpacity,
            0.82,
            6.17);

        CanonicalE2AddFrameSeconds(
            rootOpacity,
            0.74,
            6.70);


        CanonicalE2AddFrameSeconds(
            rootOpacity,
            0.74,
            12.45);

        CanonicalE2AddFrameSeconds(
            rootOpacity,
            1.00,
            12.72);

        CanonicalE2AddFrameSeconds(
            rootOpacity,
            0.84,
            13.10);

        CanonicalE2AddFrameSeconds(
            rootOpacity,
            0.74,
            13.66);


        CanonicalE2AddFrameSeconds(
            rootOpacity,
            0.74,
            cycleSeconds);


        _canonicalE2Root.BeginAnimation(
            UIElement.OpacityProperty,
            rootOpacity,
            HandoffBehavior.SnapshotAndReplace);


        // -----------------------------------------------------------------
        // Core compression.
        // -----------------------------------------------------------------

        var coreScale =
            new DoubleAnimationUsingKeyFrames
            {
                Duration =
                    TimeSpan.FromSeconds(
                        cycleSeconds),

                RepeatBehavior =
                    RepeatBehavior.Forever
            };


        CanonicalE2AddFrameSeconds(
            coreScale,
            1.00,
            0.0);

        CanonicalE2AddFrameSeconds(
            coreScale,
            1.00,
            5.55);

        CanonicalE2AddFrameSeconds(
            coreScale,
            1.09,
            5.82);

        CanonicalE2AddFrameSeconds(
            coreScale,
            1.035,
            6.17);

        CanonicalE2AddFrameSeconds(
            coreScale,
            1.00,
            6.70);


        CanonicalE2AddFrameSeconds(
            coreScale,
            1.00,
            12.45);

        CanonicalE2AddFrameSeconds(
            coreScale,
            1.12,
            12.72);

        CanonicalE2AddFrameSeconds(
            coreScale,
            1.045,
            13.10);

        CanonicalE2AddFrameSeconds(
            coreScale,
            1.00,
            13.66);


        CanonicalE2AddFrameSeconds(
            coreScale,
            1.00,
            cycleSeconds);


        if (
            _canonicalE2Core.RenderTransform
            is ScaleTransform coreTransform)
        {
            coreTransform.BeginAnimation(
                ScaleTransform.ScaleXProperty,
                coreScale,
                HandoffBehavior.SnapshotAndReplace);

            coreTransform.BeginAnimation(
                ScaleTransform.ScaleYProperty,
                coreScale.Clone(),
                HandoffBehavior.SnapshotAndReplace);
        }


        // -----------------------------------------------------------------
        // Containment glint.
        // -----------------------------------------------------------------

        var shellOpacity =
            new DoubleAnimationUsingKeyFrames
            {
                Duration =
                    TimeSpan.FromSeconds(
                        cycleSeconds),

                RepeatBehavior =
                    RepeatBehavior.Forever
            };


        CanonicalE2AddFrameSeconds(
            shellOpacity,
            0.07,
            0.0);

        CanonicalE2AddFrameSeconds(
            shellOpacity,
            0.07,
            5.55);

        CanonicalE2AddFrameSeconds(
            shellOpacity,
            0.44,
            5.82);

        CanonicalE2AddFrameSeconds(
            shellOpacity,
            0.18,
            6.17);

        CanonicalE2AddFrameSeconds(
            shellOpacity,
            0.07,
            6.70);


        CanonicalE2AddFrameSeconds(
            shellOpacity,
            0.07,
            12.45);

        CanonicalE2AddFrameSeconds(
            shellOpacity,
            0.58,
            12.72);

        CanonicalE2AddFrameSeconds(
            shellOpacity,
            0.22,
            13.10);

        CanonicalE2AddFrameSeconds(
            shellOpacity,
            0.07,
            13.66);


        CanonicalE2AddFrameSeconds(
            shellOpacity,
            0.07,
            cycleSeconds);


        _canonicalE2BurstShell.BeginAnimation(
            UIElement.OpacityProperty,
            shellOpacity,
            HandoffBehavior.SnapshotAndReplace);
    }


    private void CanonicalE2StopIdleBlip()
    {
        if (!_canonicalE2Built)
        {
            return;
        }


        _canonicalE2Root.BeginAnimation(
            UIElement.OpacityProperty,
            null);


        _canonicalE2BurstShell.BeginAnimation(
            UIElement.OpacityProperty,
            null);


        if (
            _canonicalE2Core.RenderTransform
            is ScaleTransform coreTransform)
        {
            coreTransform.BeginAnimation(
                ScaleTransform.ScaleXProperty,
                null);

            coreTransform.BeginAnimation(
                ScaleTransform.ScaleYProperty,
                null);
        }
    }


    // =========================================================================
    // BASE VISUAL / CLOCK CONTROL
    // =========================================================================

    private void CanonicalE2PrepareBaseVisual()
    {
        EnsureCanonicalE2Emitter();


        CanonicalE2ClearTransientAnimations();


        _canonicalE2Root.Visibility =
            Visibility.Visible;


        CenterBloom.Visibility =
            Visibility.Collapsed;


        _canonicalE2Root.Opacity =
            0.74;

        _canonicalE2Atmosphere.Opacity =
            1.0;

        _canonicalE2Core.Opacity =
            1.0;

        _canonicalE2InterferenceA.Opacity =
            1.0;

        _canonicalE2InterferenceB.Opacity =
            1.0;

        _canonicalE2InnerContainment.Opacity =
            1.0;

        _canonicalE2Nucleus.Opacity =
            1.0;

        _canonicalE2BurstShell.Opacity =
            0.07;


        CanonicalE2SetScale(
            _canonicalE2Root,
            1.0);

        CanonicalE2SetScale(
            _canonicalE2Core,
            1.0);

        CanonicalE2SetScale(
            _canonicalE2BurstShell,
            1.0);


        CanonicalE2StartRotors();
    }


    private void CanonicalE2ClearTransientAnimations()
    {
        if (!_canonicalE2Built)
        {
            return;
        }


        FrameworkElement[] opacityElements =
        [
            _canonicalE2Root,
            _canonicalE2Atmosphere,
            _canonicalE2Core,
            _canonicalE2InterferenceA,
            _canonicalE2InterferenceB,
            _canonicalE2InnerContainment,
            _canonicalE2Nucleus,
            _canonicalE2BurstShell
        ];


        foreach (
            FrameworkElement element
            in opacityElements)
        {
            element.BeginAnimation(
                UIElement.OpacityProperty,
                null);
        }


        CanonicalE2ClearScaleAnimations(
            _canonicalE2Root);

        CanonicalE2ClearScaleAnimations(
            _canonicalE2Core);

        CanonicalE2ClearScaleAnimations(
            _canonicalE2BurstShell);
    }


    private static void CanonicalE2ClearScaleAnimations(
        UIElement element)
    {
        if (
            element.RenderTransform
            is not ScaleTransform transform)
        {
            return;
        }


        transform.BeginAnimation(
            ScaleTransform.ScaleXProperty,
            null);


        transform.BeginAnimation(
            ScaleTransform.ScaleYProperty,
            null);
    }


    private static void CanonicalE2SetScale(
        UIElement element,
        double scale)
    {
        if (
            element.RenderTransform
            is not ScaleTransform transform)
        {
            return;
        }


        transform.BeginAnimation(
            ScaleTransform.ScaleXProperty,
            null);


        transform.BeginAnimation(
            ScaleTransform.ScaleYProperty,
            null);


        transform.ScaleX =
            scale;

        transform.ScaleY =
            scale;
    }


    // =========================================================================
    // INTERNAL ROTATION
    // =========================================================================

    private void CanonicalE2AttachRotor(
        UIElement element,
        double initialAngle,
        double durationSeconds)
    {
        var rotation =
            new RotateTransform
            {
                Angle =
                    initialAngle
            };


        element.RenderTransform =
            rotation;


        _canonicalE2Rotors.Add(
            new CanonicalE2Rotor(
                Rotation:
                    rotation,

                InitialAngle:
                    initialAngle,

                DurationSeconds:
                    durationSeconds));
    }


    private void CanonicalE2StartRotors()
    {
        if (_canonicalE2RotorsRunning)
        {
            return;
        }


        _canonicalE2RotorsRunning =
            true;


        foreach (
            CanonicalE2Rotor rotor
            in _canonicalE2Rotors)
        {
            double direction =
                rotor.DurationSeconds >= 0.0
                    ? 360.0
                    : -360.0;


            double duration =
                Math.Abs(
                    rotor.DurationSeconds);


            var animation =
                new DoubleAnimation
                {
                    From =
                        rotor.InitialAngle,

                    To =
                        rotor.InitialAngle +
                        direction,

                    Duration =
                        TimeSpan.FromSeconds(
                            duration),

                    RepeatBehavior =
                        RepeatBehavior.Forever
                };


            rotor.Rotation.BeginAnimation(
                RotateTransform.AngleProperty,
                animation,
                HandoffBehavior.SnapshotAndReplace);
        }
    }


    // =========================================================================
    // LOCAL ANIMATION HELPERS
    //
    // Deliberately E2-prefixed so Moses has fewer opportunities to become
    // involved in method-name litigation.
    // =========================================================================

    private static void CanonicalE2AddFrame(
        DoubleAnimationUsingKeyFrames animation,
        double value,
        int milliseconds)
    {
        animation.KeyFrames.Add(
            new EasingDoubleKeyFrame(
                value,
                KeyTime.FromTimeSpan(
                    TimeSpan.FromMilliseconds(
                        milliseconds)),
                new SineEase
                {
                    EasingMode =
                        EasingMode.EaseInOut
                }));
    }


    private static void CanonicalE2AddFrameSeconds(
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
                new SineEase
                {
                    EasingMode =
                        EasingMode.EaseInOut
                }));
    }


    // =========================================================================
    // PAINT
    // =========================================================================

    private static SolidColorBrush CanonicalE2Brush(
        byte alpha,
        byte red,
        byte green,
        byte blue)
    {
        return new SolidColorBrush(
            Color.FromArgb(
                alpha,
                red,
                green,
                blue));
    }


    private static DropShadowEffect CanonicalE2Glow(
        double radius,
        double opacity)
    {
        return new DropShadowEffect
        {
            Color =
                Color.FromRgb(
                    92,
                    228,
                    255),

            BlurRadius =
                radius,

            ShadowDepth =
                0.0,

            Opacity =
                opacity
        };
    }


    private static RadialGradientBrush CanonicalE2CreateRadialBrush(
        byte centreAlpha,
        byte midAlpha,
        byte edgeAlpha,
        byte red,
        byte green,
        byte blue)
    {
        var brush =
            new RadialGradientBrush
            {
                Center =
                    CanonicalE2Centre,

                GradientOrigin =
                    CanonicalE2Centre,

                RadiusX =
                    0.5,

                RadiusY =
                    0.5
            };


        brush.GradientStops.Add(
            new GradientStop(
                Color.FromArgb(
                    centreAlpha,
                    red,
                    green,
                    blue),
                0.0));


        brush.GradientStops.Add(
            new GradientStop(
                Color.FromArgb(
                    midAlpha,
                    red,
                    green,
                    blue),
                0.56));


        brush.GradientStops.Add(
            new GradientStop(
                Color.FromArgb(
                    edgeAlpha,
                    red,
                    green,
                    blue),
                1.0));


        return brush;
    }


    private static RadialGradientBrush CanonicalE2CreateEnergyBodyBrush()
    {
        var brush =
            new RadialGradientBrush
            {
                Center =
                    new Point(
                        0.48,
                        0.47),

                GradientOrigin =
                    new Point(
                        0.45,
                        0.43),

                RadiusX =
                    0.52,

                RadiusY =
                    0.52
            };


        brush.GradientStops.Add(
            new GradientStop(
                Color.FromArgb(
                    236,
                    232,
                    253,
                    255),
                0.00));


        brush.GradientStops.Add(
            new GradientStop(
                Color.FromArgb(
                    190,
                    111,
                    231,
                    255),
                0.24));


        brush.GradientStops.Add(
            new GradientStop(
                Color.FromArgb(
                    142,
                    54,
                    190,
                    255),
                0.52));


        brush.GradientStops.Add(
            new GradientStop(
                Color.FromArgb(
                    78,
                    36,
                    119,
                    223),
                0.76));


        brush.GradientStops.Add(
            new GradientStop(
                Color.FromArgb(
                    0,
                    23,
                    88,
                    180),
                1.00));


        return brush;
    }


    private static RadialGradientBrush CanonicalE2CreateNucleusBrush()
    {
        var brush =
            new RadialGradientBrush
            {
                Center =
                    CanonicalE2Centre,

                GradientOrigin =
                    CanonicalE2Centre
            };


        brush.GradientStops.Add(
            new GradientStop(
                Color.FromArgb(
                    252,
                    255,
                    255,
                    255),
                0.0));


        brush.GradientStops.Add(
            new GradientStop(
                Color.FromArgb(
                    230,
                    153,
                    242,
                    255),
                0.35));


        brush.GradientStops.Add(
            new GradientStop(
                Color.FromArgb(
                    0,
                    92,
                    224,
                    255),
                1.0));


        return brush;
    }


    // =========================================================================
    // LOCAL RECORDS
    // =========================================================================

    private readonly record struct CanonicalE2Rotor(
        RotateTransform Rotation,
        double InitialAngle,
        double DurationSeconds);


}