using System;
using System.Numerics;
using Windows.UI.Composition;

namespace Argus_EyePrototype.Rendering;

// =============================================================================
// OPERATION NEW EYES ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Â OPTICAL ASCENSION
//
// Composition-native optical polish.
//
// FACEPLATE owns the canonical instrument structure.
//
// This partial owns renderer-specific depth, emitted light, optical caustics,
// micro-parallax and compositor-native visual polish.
//
// It has zero authority over semantic meaning.
// =============================================================================

public sealed partial class SystemCompositionEyeRenderer
{
    private SpriteVisual _opticalInstrumentHalo =
        null!;

    private SpriteVisual _opticalCoreAtmosphere =
        null!;

    private ShapeVisual _e2FineFieldA =
        null!;

    private ShapeVisual _e2FineFieldB =
        null!;


    // =========================================================================
    // BUILD
    // =========================================================================

    private void BuildOpticalUpgrade()
    {
        BuildAmbientOptics();

        BuildAssemblySpeculars();

        BuildE2Caustics();
    }


    // =========================================================================
    // AMBIENT OPTICAL DEPTH
    // =========================================================================

    private void BuildAmbientOptics()
    {
        // Faint lens atmosphere around the full instrument.
        //
        // This should be sensed more than consciously noticed.

        _opticalInstrumentHalo =
            CreateRadialSprite(
                size:
                    214.0f,
                [
                    (
                        0.00f,
                        C(
                            0,
                            56,
                            190,
                            230)
                    ),
                    (
                        0.66f,
                        C(
                            0,
                            56,
                            190,
                            230)
                    ),
                    (
                        0.82f,
                        C(
                            13,
                            60,
                            198,
                            237)
                    ),
                    (
                        0.90f,
                        C(
                            27,
                            76,
                            214,
                            246)
                    ),
                    (
                        0.96f,
                        C(
                            9,
                            62,
                            196,
                            230)
                    ),
                    (
                        1.00f,
                        C(
                            0,
                            62,
                            196,
                            230)
                    )
                ]);


        _opticalInstrumentHalo.Opacity =
            0.54f;


        // Local optical atmosphere gives E2 depth without turning
        // the centre into a large glowing ball.

        _opticalCoreAtmosphere =
            CreateRadialSprite(
                size:
                    92.0f,
                [
                    (
                        0.00f,
                        C(
                            24,
                            173,
                            242,
                            255)
                    ),
                    (
                        0.16f,
                        C(
                            19,
                            103,
                            222,
                            250)
                    ),
                    (
                        0.42f,
                        C(
                            10,
                            56,
                            181,
                            235)
                    ),
                    (
                        0.72f,
                        C(
                            4,
                            43,
                            145,
                            201)
                    ),
                    (
                        1.00f,
                        C(
                            0,
                            43,
                            145,
                            201)
                    )
                ]);


        _opticalCoreAtmosphere.Opacity =
            0.74f;


        // Bottom insertion means these remain emitted atmosphere,
        // never foreground geometry.

        _root.Children.InsertAtBottom(
            _opticalInstrumentHalo);

        _root.Children.InsertAtBottom(
            _opticalCoreAtmosphere);
    }


    // =========================================================================
    // STRUCTURAL SPECULAR DEPTH
    //
    // Small bright regions suggest curved illuminated material.
    //
    // We deliberately do NOT highlight every segment.
    //
    // Repetition would flatten the instrument again.
    // =========================================================================

    private void BuildAssemblySpeculars()
    {
        InstallSpecularLayer(
            _outerAssembly,
            _semanticOuter,
            radius:
                98.0f,
            [
                (45.0f, 61.0f),
                (133.0f, 147.0f),
                (259.0f, 284.0f)
            ]);


        InstallSpecularLayer(
            _primaryAssembly,
            _semanticMiddle,
            radius:
                69.0f,
            [
                (38.0f, 59.0f),
                (160.0f, 173.0f),
                (286.0f, 310.0f)
            ]);


        InstallSpecularLayer(
            _secondaryAssembly,
            _semanticInner,
            radius:
                47.0f,
            [
                (72.0f, 95.0f),
                (248.0f, 273.0f)
            ]);
    }


    private void InstallSpecularLayer(
        ContainerVisual assembly,
        ShapeVisual semanticLayer,
        float radius,
        (float Start, float End)[] fragments)
    {
        ShapeVisual highlights =
            CreateShapeVisual();


        foreach (
            (float Start, float End) fragment
            in fragments)
        {
            AddSpecularArc(
                highlights,
                radius,
                fragment.Start,
                fragment.End);
        }


        // Preserve semantic dominance.
        //
        // Cyan optical highlights are allowed to enrich normal presence,
        // but established green meaning must remain visually on top.

        assembly.Children.Remove(
            semanticLayer);

        assembly.Children.InsertAtTop(
            highlights);

        assembly.Children.InsertAtTop(
            semanticLayer);
    }


    private void AddSpecularArc(
        ShapeVisual target,
        float radius,
        float start,
        float end)
    {
        // Wide, barely-visible scatter.

        AddArc(
            target,
            radius,
            start,
            end,
            thickness:
                4.6f,
            color:
                C(
                    24,
                    107,
                    224,
                    255));


        // Near glow.

        AddArc(
            target,
            radius,
            start,
            end,
            thickness:
                2.15f,
            color:
                C(
                    82,
                    126,
                    232,
                    255));


        // Tiny high-energy reflection.

        AddArc(
            target,
            radius,
            start,
            end,
            thickness:
                0.58f,
            color:
                C(
                    232,
                    211,
                    250,
                    255));
    }


    // =========================================================================
    // E2 OPTICAL CAUSTICS
    //
    // Two independent diffraction fields.
    //
    // They do not form complete circles and therefore avoid turning E2 into
    // a generic loading indicator.
    // =========================================================================

    private void BuildE2Caustics()
    {
        _e2FineFieldA =
            CreateShapeVisual();


        AddArc(
            _e2FineFieldA,
            radius:
                18.0f,
            startDegrees:
                18.0f,
            endDegrees:
                88.0f,
            thickness:
                0.72f,
            color:
                C(
                    176,
                    170,
                    239,
                    255));


        AddArc(
            _e2FineFieldA,
            radius:
                18.0f,
            startDegrees:
                194.0f,
            endDegrees:
                246.0f,
            thickness:
                0.58f,
            color:
                C(
                    108,
                    102,
                    221,
                    249));


        AddArc(
            _e2FineFieldA,
            radius:
                22.0f,
            startDegrees:
                111.0f,
            endDegrees:
                143.0f,
            thickness:
                0.44f,
            color:
                C(
                    94,
                    116,
                    229,
                    255));


        AddPolarDot(
            _e2FineFieldA,
            radius:
                20.5f,
            angle:
                311.0f,
            diameter:
                1.15f,
            alpha:
                190);


        _e2FineFieldA.CenterPoint =
            new Vector3(
                Centre,
                Centre,
                0.0f);


        _e2FineFieldA.Opacity =
            0.72f;


        _e2FineFieldB =
            CreateShapeVisual();


        AddArc(
            _e2FineFieldB,
            radius:
                14.2f,
            startDegrees:
                46.0f,
            endDegrees:
                112.0f,
            thickness:
                0.48f,
            color:
                C(
                    138,
                    207,
                    247,
                    255));


        AddArc(
            _e2FineFieldB,
            radius:
                14.2f,
            startDegrees:
                218.0f,
            endDegrees:
                287.0f,
            thickness:
                0.62f,
            color:
                C(
                    154,
                    141,
                    236,
                    255));


        AddArc(
            _e2FineFieldB,
            radius:
                19.4f,
            startDegrees:
                308.0f,
            endDegrees:
                332.0f,
            thickness:
                0.42f,
            color:
                C(
                    88,
                    95,
                    218,
                    250));


        AddPolarDot(
            _e2FineFieldB,
            radius:
                16.8f,
            angle:
                168.0f,
            diameter:
                0.95f,
            alpha:
                160);


        _e2FineFieldB.CenterPoint =
            new Vector3(
                Centre,
                Centre,
                0.0f);


        _e2FineFieldB.Opacity =
            0.66f;


        _e2Root.Children.InsertAtTop(
            _e2FineFieldA);

        _e2Root.Children.InsertAtTop(
            _e2FineFieldB);
    }


    // =========================================================================
    // COMPOSITOR MOTION
    // =========================================================================

    private void StartOpticalUpgradeAnimations()
    {
        // Independent microscopic lens accommodation.
        //
        // These offsets are intentionally below one ARGUS logical unit.
        //
        // The effect should read as depth rather than wobble.

        StartAssemblyDrift(
            _outerAssembly,
            x:
                0.72f,
            y:
                0.46f,
            durationSeconds:
                18.7);


        StartAssemblyDrift(
            _primaryAssembly,
            x:
                -0.48f,
            y:
                0.62f,
            durationSeconds:
                15.4);


        StartAssemblyDrift(
            _secondaryAssembly,
            x:
                0.33f,
            y:
                -0.42f,
            durationSeconds:
                22.8);


        // Fine E2 fields counter-rotate independently from the existing
        // interference rotors.

        StartContinuousRotation(
            _e2FineFieldA,
            initialAngle:
                9.0f,
            durationSeconds:
                9.8);


        StartContinuousRotation(
            _e2FineFieldB,
            initialAngle:
                217.0f,
            durationSeconds:
                -14.6);


        // E2 is alive, not bouncing.
        //
        // Very small focal breathing creates optical depth while keeping
        // the nucleus visually contained.

        StartScaleBreath(
            _e2Core,
            minimum:
                0.975f,
            maximum:
                1.055f,
            durationSeconds:
                5.8);


        StartScaleBreath(
            _opticalCoreAtmosphere,
            minimum:
                0.965f,
            maximum:
                1.045f,
            durationSeconds:
                7.2);


        StartOpacityBreath(
            _opticalInstrumentHalo,
            minimum:
                0.40f,
            maximum:
                0.62f,
            durationSeconds:
                10.6);

        StartOpacityBreath(
            _e2FineFieldA,
            minimum:
                0.58f,
            maximum:
                0.80f,
            durationSeconds:
                6.9);

        StartOpacityBreath(
            _e2FineFieldB,
            minimum:
                0.52f,
            maximum:
                0.74f,
            durationSeconds:
                8.1);
    }


    private void StartAssemblyDrift(
        ContainerVisual visual,
        float x,
        float y,
        double durationSeconds)
    {
        Vector3KeyFrameAnimation animation =
            _compositor
                .CreateVector3KeyFrameAnimation();


        animation.Duration =
            TimeSpan.FromSeconds(
                durationSeconds);


        animation.IterationBehavior =
            AnimationIterationBehavior.Forever;


        CubicBezierEasingFunction easing =
            _compositor
                .CreateCubicBezierEasingFunction(
                    new Vector2(
                        0.37f,
                        0.0f),
                    new Vector2(
                        0.63f,
                        1.0f));


        animation.InsertKeyFrame(
            0.00f,
            Vector3.Zero);


        animation.InsertKeyFrame(
            0.29f,
            new Vector3(
                x,
                y,
                0.0f),
            easing);


        animation.InsertKeyFrame(
            0.68f,
            new Vector3(
                -x * 0.72f,
                -y * 0.78f,
                0.0f),
            easing);


        animation.InsertKeyFrame(
            1.00f,
            Vector3.Zero,
            easing);


        visual.StartAnimation(
            "Offset",
            animation);
    }


    private void StartScaleBreath(
        Visual visual,
        float minimum,
        float maximum,
        double durationSeconds)
    {
        Vector3KeyFrameAnimation animation =
            _compositor
                .CreateVector3KeyFrameAnimation();


        animation.Duration =
            TimeSpan.FromSeconds(
                durationSeconds);


        animation.IterationBehavior =
            AnimationIterationBehavior.Forever;


        CubicBezierEasingFunction easing =
            _compositor
                .CreateCubicBezierEasingFunction(
                    new Vector2(
                        0.37f,
                        0.0f),
                    new Vector2(
                        0.63f,
                        1.0f));


        animation.InsertKeyFrame(
            0.00f,
            new Vector3(
                minimum,
                minimum,
                1.0f));


        animation.InsertKeyFrame(
            0.47f,
            new Vector3(
                maximum,
                maximum,
                1.0f),
            easing);


        animation.InsertKeyFrame(
            1.00f,
            new Vector3(
                minimum,
                minimum,
                1.0f),
            easing);


        visual.StartAnimation(
            "Scale",
            animation);
    }


    private void StartOpacityBreath(
        Visual visual,
        float minimum,
        float maximum,
        double durationSeconds)
    {
        ScalarKeyFrameAnimation animation =
            _compositor
                .CreateScalarKeyFrameAnimation();


        animation.Duration =
            TimeSpan.FromSeconds(
                durationSeconds);


        animation.IterationBehavior =
            AnimationIterationBehavior.Forever;


        animation.InsertKeyFrame(
            0.00f,
            minimum);


        animation.InsertKeyFrame(
            0.48f,
            maximum);


        animation.InsertKeyFrame(
            1.00f,
            minimum);


        visual.StartAnimation(
            "Opacity",
            animation);
    }
}