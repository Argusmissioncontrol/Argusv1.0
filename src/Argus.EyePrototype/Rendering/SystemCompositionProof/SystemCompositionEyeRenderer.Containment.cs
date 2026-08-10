using System;
using System.Numerics;
using System.Threading.Tasks;
using Windows.UI.Composition;

namespace Argus_EyePrototype.Rendering;

// =============================================================================
// OPERATION NEW EYES ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â PRESSURIZATION
//
// The boot no longer draws literal transfers between containment systems.
//
// Instead:
//
//     dormant structure
//         ->
//     rising containment pressure
//         ->
//     capture
//         ->
//     mechanical life
//         ->
//     next inner containment system
//         ->
//     emitter ignition
//         ->
//     ARGUS
//
// The visual implication is inward energy transfer without drawing fake wires,
// lightning bolts, or a second visual language.
//
// Presentation only.
// =============================================================================

public sealed partial class SystemCompositionEyeRenderer
{
    // -------------------------------------------------------------------------
    // Temporary pressure fields.
    //
    // These sit on the REAL mechanical assemblies.
    //
    // They have no independent operational motion.
    // -------------------------------------------------------------------------

    private ShapeVisual _bootOuterPressure =
        null!;

    private ShapeVisual _bootPrimaryPressure =
        null!;

    private ShapeVisual _bootSecondaryPressure =
        null!;


    // -------------------------------------------------------------------------
    // Final uncontained emitter event.
    //
    // Kept deliberately close to the accepted II-D BOOM.
    // -------------------------------------------------------------------------

    private SpriteVisual _bootEmitterBlast =
        null!;


    // =========================================================================
    // BUILD
    // =========================================================================

    private void BuildContainmentBootVisuals()
    {
        _bootOuterPressure =
            CreatePressureRing(
                radius:
                    98.0f,
                segments:
                [
                    (14.72f, 85.28f),
                    (109.03f, 172.97f),
                    (205.96f, 336.04f)
                ]);


        _bootPrimaryPressure =
            CreatePressureRing(
                radius:
                    69.0f,
                segments:
                [
                    (13.29f, 114.71f),
                    (142.29f, 200.71f),
                    (222.37f, 343.63f)
                ]);


        _bootSecondaryPressure =
            CreatePressureRing(
                radius:
                    47.0f,
                segments:
                [
                    (36.57f, 153.43f),
                    (181.24f, 326.76f)
                ]);


        _outerAssembly.Children.InsertAtTop(
            _bootOuterPressure);


        _primaryAssembly.Children.InsertAtTop(
            _bootPrimaryPressure);


        _secondaryAssembly.Children.InsertAtTop(
            _bootSecondaryPressure);


        // Preserve the accepted II-D blast character.

        _bootEmitterBlast =
            CreateRadialSprite(
                size:
                    82.0f,
                [
                    (
                        0.00f,
                        C(
                            255,
                            245,
                            253,
                            255)
                    ),
                    (
                        0.10f,
                        C(
                            250,
                            194,
                            238,
                            255)
                    ),
                    (
                        0.28f,
                        C(
                            220,
                            92,
                            219,
                            255)
                    ),
                    (
                        0.52f,
                        C(
                            128,
                            54,
                            176,
                            248)
                    ),
                    (
                        0.78f,
                        C(
                            45,
                            48,
                            140,
                            222)
                    ),
                    (
                        1.00f,
                        C(
                            0,
                            42,
                            122,
                            196)
                    )
                ]);


        _bootEmitterBlast.Opacity =
            0.0f;


        _root.Children.InsertAtTop(
            _bootEmitterBlast);
    }


    private ShapeVisual CreatePressureRing(
        float radius,
        (float Start, float End)[] segments)
    {
        ShapeVisual visual =
            CreateShapeVisual();


        foreach (
            (float Start, float End) segment
            in segments)
        {
            // Broad pressure atmosphere.
            //
            // At low opacity this is almost invisible.
            // Near containment limit it makes the line appear physically
            // thicker without changing canonical geometry.

            AddArc(
                visual,
                radius,
                segment.Start,
                segment.End,
                thickness:
                    10.5f,
                color:
                    C(
                        20,
                        69,
                        207,
                        255));


            AddArc(
                visual,
                radius,
                segment.Start,
                segment.End,
                thickness:
                    6.2f,
                color:
                    C(
                        55,
                        83,
                        224,
                        255));


            AddArc(
                visual,
                radius,
                segment.Start,
                segment.End,
                thickness:
                    3.4f,
                color:
                    C(
                        142,
                        110,
                        233,
                        255));


            // White-cyan pressure core.

            AddArc(
                visual,
                radius,
                segment.Start,
                segment.End,
                thickness:
                    1.15f,
                color:
                    C(
                        248,
                        205,
                        248,
                        255));
        }


        visual.Opacity =
            0.0f;


        return visual;
    }


    // =========================================================================
    // DORMANT
    // =========================================================================

    private void PrepareContainmentDormantState()
    {
        StopOperationalMotionForBoot();


        _root.StopAnimation(
            "Opacity");

        _root.Opacity =
            1.0f;


        // The machine exists.
        //
        // It does not yet have life.

        _structureVisual.StopAnimation(
            "Opacity");

        _structureVisual.Opacity =
            0.12f;


        SetDormantAssembly(
            _outerAssembly,
            opacity:
                0.075f);


        SetDormantAssembly(
            _primaryAssembly,
            opacity:
                0.055f);


        SetDormantAssembly(
            _secondaryAssembly,
            opacity:
                0.040f);


        StopAndSetOpacity(
            _bootOuterPressure,
            0.0f);

        StopAndSetOpacity(
            _bootPrimaryPressure,
            0.0f);

        StopAndSetOpacity(
            _bootSecondaryPressure,
            0.0f);


        StopAndSetOpacity(
            _bootEmitterBlast,
            0.0f);


        _bootEmitterBlast.StopAnimation(
            "Scale");

        _bootEmitterBlast.Scale =
            Vector3.One;


        StopAndSetOpacity(
            _e2Root,
            0.0f);


        _e2Root.StopAnimation(
            "Scale");

        _e2Root.Scale =
            Vector3.One;


        StopAndSetOpacity(
            _e2BurstShell,
            0.0f);


        StopAndSetOpacity(
            _e2FineFieldA,
            0.0f);

        StopAndSetOpacity(
            _e2FineFieldB,
            0.0f);


        // Put fine optical geometry at its eventual operational start
        // orientation while it is invisible.
        //
        // That means READY never needs an orientation swap.

        _e2FineFieldA.RotationAngleInDegrees =
            9.0f;

        _e2FineFieldB.RotationAngleInDegrees =
            217.0f;


        StopAndSetOpacity(
            _opticalCoreAtmosphere,
            0.0f);


        StopAndSetOpacity(
            _opticalInstrumentHalo,
            0.030f);


        StopAndSetOpacity(
            _semanticOuter,
            0.0f);

        StopAndSetOpacity(
            _semanticMiddle,
            0.0f);

        StopAndSetOpacity(
            _semanticInner,
            0.0f);


        StopAndSetOpacity(
            _biologicalGlyph,
            0.0f);

        StopAndSetOpacity(
            _biologicalCorePulse,
            0.0f);

        StopAndSetOpacity(
            _genericCorePulse,
            0.0f);


        // Dash patterns begin from a deterministic invisible baseline.

        CompositionSpriteShape dashA =
            GetEmitterDashShape(
                _e2InterferenceA);


        CompositionSpriteShape dashB =
            GetEmitterDashShape(
                _e2InterferenceB);


        dashA.StopAnimation(
            "StrokeDashOffset");

        dashB.StopAnimation(
            "StrokeDashOffset");


        dashA.StopAnimation(
            "RotationAngleInDegrees");

        dashB.StopAnimation(
            "RotationAngleInDegrees");


        dashA.StrokeDashOffset =
            0.0f;

        dashB.StrokeDashOffset =
            0.0f;


        dashA.RotationAngleInDegrees =
            0.0f;

        dashB.RotationAngleInDegrees =
            0.0f;
    }


    private static void SetDormantAssembly(
        ContainerVisual assembly,
        float opacity)
    {
        assembly.StopAnimation(
            "Opacity");

        assembly.StopAnimation(
            "Scale");

        assembly.StopAnimation(
            "Offset");

        assembly.StopAnimation(
            "RotationAngleInDegrees");


        assembly.Opacity =
            opacity;

        assembly.Scale =
            Vector3.One;

        assembly.Offset =
            Vector3.Zero;

        assembly.RotationAngleInDegrees =
            0.0f;
    }


    // =========================================================================
    // BOOT
    // =========================================================================

    private async Task PlayContainmentBootAsync(
        Action<string>? statusUpdate)
    {
        PrepareContainmentDormantState();


        statusUpdate?.Invoke(
            "BOOT // DORMANT");


        // Dead-machine beat.

        await Task.Delay(
            720);


        // ---------------------------------------------------------------------
        // OUTER PRESSURIZATION
        // ---------------------------------------------------------------------

        statusUpdate?.Invoke(
            "BOOT // OUTER PRESSURE");


        await PressurizeAssemblyAsync(
            assembly:
                _outerAssembly,

            pressure:
                _bootOuterPressure,

            dormantOpacity:
                0.075f,

            pressureScale:
                1.018f,

            durationMilliseconds:
                1540,

            structureTarget:
                0.36f,

            stage:
                0);


        await Task.Delay(
            130);


        // ---------------------------------------------------------------------
        // PRIMARY PRESSURIZATION
        // ---------------------------------------------------------------------

        statusUpdate?.Invoke(
            "BOOT // PRIMARY PRESSURE");


        await PressurizeAssemblyAsync(
            assembly:
                _primaryAssembly,

            pressure:
                _bootPrimaryPressure,

            dormantOpacity:
                0.055f,

            pressureScale:
                1.028f,

            durationMilliseconds:
                1390,

            structureTarget:
                0.58f,

            stage:
                1);


        await Task.Delay(
            120);


        // ---------------------------------------------------------------------
        // SECONDARY PRESSURIZATION
        //
        // Same power.
        // Smaller containment volume.
        // Strongest visible pressure.
        // ---------------------------------------------------------------------

        statusUpdate?.Invoke(
            "BOOT // SECONDARY PRESSURE");


        await PressurizeAssemblyAsync(
            assembly:
                _secondaryAssembly,

            pressure:
                _bootSecondaryPressure,

            dormantOpacity:
                0.040f,

            pressureScale:
                1.039f,

            durationMilliseconds:
                1260,

            structureTarget:
                0.78f,

            stage:
                2);


        // The machine is alive around an EMPTY centre.
        //
        // Hold this long enough for the absence to register.

        statusUpdate?.Invoke(
            "BOOT // CORE ARMED");


        await Task.Delay(
            310);


        // ---------------------------------------------------------------------
        // BOOM
        // ---------------------------------------------------------------------

        statusUpdate?.Invoke(
            "BOOT // CONTAINMENT");


        await IgniteContainedEmitterAsync();


        ResetToReady();


        statusUpdate?.Invoke(
            "READY");
    }


    // =========================================================================
    // PRESSURIZATION
    // =========================================================================

    private async Task PressurizeAssemblyAsync(
        ContainerVisual assembly,
        ShapeVisual pressure,
        float dormantOpacity,
        float pressureScale,
        int durationMilliseconds,
        float structureTarget,
        int stage)
    {
        float structureStart =
            _structureVisual.Opacity;


        // ---------------------------------------------------------------------
        // PRESSURE FIELD
        //
        // Not a simple linear fade.
        //
        // Near the end it briefly loses perfect uniformity:
        //
        //      rising
        //          ->
        //      near limit
        //          ->
        //      tiny sag
        //          ->
        //      final push
        //
        // That gives us strain without random jitter.
        // ---------------------------------------------------------------------

        ScalarKeyFrameAnimation pressureEnergy =
            _compositor
                .CreateScalarKeyFrameAnimation();


        pressureEnergy.Duration =
            TimeSpan.FromMilliseconds(
                durationMilliseconds);


        CubicBezierEasingFunction build =
            _compositor
                .CreateCubicBezierEasingFunction(
                    new Vector2(
                        0.22f,
                        0.05f),
                    new Vector2(
                        0.48f,
                        1.0f));


        pressureEnergy.InsertKeyFrame(
            0.00f,
            0.0f);


        pressureEnergy.InsertKeyFrame(
            0.22f,
            0.12f,
            build);


        pressureEnergy.InsertKeyFrame(
            0.48f,
            0.34f,
            build);


        pressureEnergy.InsertKeyFrame(
            0.71f,
            0.66f,
            build);


        pressureEnergy.InsertKeyFrame(
            0.87f,
            0.93f,
            build);


        pressureEnergy.InsertKeyFrame(
            0.925f,
            0.76f);


        pressureEnergy.InsertKeyFrame(
            0.975f,
            1.0f);


        pressureEnergy.InsertKeyFrame(
            1.0f,
            0.96f);


        pressure.StartAnimation(
            "Opacity",
            pressureEnergy);


        // ---------------------------------------------------------------------
        // REAL HARDWARE WAKES UNDER THE PRESSURE FIELD
        // ---------------------------------------------------------------------

        ScalarKeyFrameAnimation hardwareWake =
            _compositor
                .CreateScalarKeyFrameAnimation();


        hardwareWake.Duration =
            TimeSpan.FromMilliseconds(
                durationMilliseconds);


        hardwareWake.InsertKeyFrame(
            0.0f,
            dormantOpacity);


        hardwareWake.InsertKeyFrame(
            0.32f,
            dormantOpacity +
            0.08f);


        hardwareWake.InsertKeyFrame(
            0.62f,
            0.38f);


        hardwareWake.InsertKeyFrame(
            0.84f,
            0.67f);


        hardwareWake.InsertKeyFrame(
            1.0f,
            1.0f);


        assembly.StartAnimation(
            "Opacity",
            hardwareWake);


        // ---------------------------------------------------------------------
        // CONTAINMENT PRESSURE
        //
        // Smaller rings physically strain more.
        // ---------------------------------------------------------------------

        Vector3KeyFrameAnimation expansion =
            _compositor
                .CreateVector3KeyFrameAnimation();


        expansion.Duration =
            TimeSpan.FromMilliseconds(
                durationMilliseconds);


        expansion.InsertKeyFrame(
            0.00f,
            Vector3.One);


        expansion.InsertKeyFrame(
            0.52f,
            new Vector3(
                1.004f,
                1.004f,
                1.0f));


        expansion.InsertKeyFrame(
            0.79f,
            new Vector3(
                1.010f,
                1.010f,
                1.0f));


        expansion.InsertKeyFrame(
            0.91f,
            new Vector3(
                pressureScale,
                pressureScale,
                1.0f));


        expansion.InsertKeyFrame(
            0.955f,
            new Vector3(
                pressureScale * 0.997f,
                pressureScale * 0.997f,
                1.0f));


        expansion.InsertKeyFrame(
            1.0f,
            new Vector3(
                pressureScale,
                pressureScale,
                1.0f));


        assembly.StartAnimation(
            "Scale",
            expansion);


        // More infrastructure emerges as power propagates inward.

        ScalarKeyFrameAnimation structureWake =
            _compositor
                .CreateScalarKeyFrameAnimation();


        structureWake.Duration =
            TimeSpan.FromMilliseconds(
                durationMilliseconds);


        structureWake.InsertKeyFrame(
            0.0f,
            structureStart);


        structureWake.InsertKeyFrame(
            1.0f,
            structureTarget);


        _structureVisual.StartAnimation(
            "Opacity",
            structureWake);


        await Task.Delay(
            durationMilliseconds);


        // ---------------------------------------------------------------------
        // CAPTURE
        //
        // Pressure was climbing.
        //
        // Hardware suddenly TAKES it.
        //
        // Energy field collapses into a normal powered structure.
        // ---------------------------------------------------------------------

        ScalarKeyFrameAnimation captureEnergy =
            _compositor
                .CreateScalarKeyFrameAnimation();


        captureEnergy.Duration =
            TimeSpan.FromMilliseconds(
                250);


        captureEnergy.InsertKeyFrame(
            0.0f,
            0.96f);


        captureEnergy.InsertKeyFrame(
            0.16f,
            1.0f);


        captureEnergy.InsertKeyFrame(
            0.44f,
            0.38f);


        captureEnergy.InsertKeyFrame(
            1.0f,
            0.0f);


        pressure.StartAnimation(
            "Opacity",
            captureEnergy);


        Vector3KeyFrameAnimation captureScale =
            _compositor
                .CreateVector3KeyFrameAnimation();


        captureScale.Duration =
            TimeSpan.FromMilliseconds(
                250);


        captureScale.InsertKeyFrame(
            0.0f,
            new Vector3(
                pressureScale,
                pressureScale,
                1.0f));


        captureScale.InsertKeyFrame(
            0.38f,
            new Vector3(
                0.992f,
                0.992f,
                1.0f));


        captureScale.InsertKeyFrame(
            0.72f,
            new Vector3(
                1.004f,
                1.004f,
                1.0f));


        captureScale.InsertKeyFrame(
            1.0f,
            Vector3.One);


        assembly.StartAnimation(
            "Scale",
            captureScale);


        await Task.Delay(
            250);


        // Establish stable backing values WHILE the completed animations are
        // still visually in control.
        //
        // Stopping them therefore cannot produce a one-frame state swap.

        pressure.Opacity =
            0.0f;


        assembly.Opacity =
            1.0f;

        assembly.Scale =
            Vector3.One;


        _structureVisual.Opacity =
            structureTarget;


        pressure.StopAnimation(
            "Opacity");


        assembly.StopAnimation(
            "Opacity");

        assembly.StopAnimation(
            "Scale");


        _structureVisual.StopAnimation(
            "Opacity");


        // The mechanism earns motion only after containment succeeds.

        StartCapturedAssemblyMotion(
            stage);
    }


    private void StartCapturedAssemblyMotion(
        int stage)
    {
        switch (stage)
        {
            case 0:
                StartAccommodation(
                    _outerAssembly,
                    durationSeconds:
                        21.8,
                    positiveAngle:
                        17.0f,
                    negativeAngle:
                        -15.0f,
                    positivePeak:
                        0.27f,
                    negativePeak:
                        0.72f);


                StartAssemblyDrift(
                    _outerAssembly,
                    x:
                        0.72f,
                    y:
                        0.46f,
                    durationSeconds:
                        18.7);

                return;


            case 1:
                StartAccommodation(
                    _primaryAssembly,
                    durationSeconds:
                        17.6,
                    positiveAngle:
                        14.0f,
                    negativeAngle:
                        -13.0f,
                    positivePeak:
                        0.23f,
                    negativePeak:
                        0.67f);


                StartAssemblyDrift(
                    _primaryAssembly,
                    x:
                        -0.48f,
                    y:
                        0.62f,
                    durationSeconds:
                        15.4);

                return;


            default:
                StartAccommodation(
                    _secondaryAssembly,
                    durationSeconds:
                        25.4,
                    positiveAngle:
                        19.0f,
                    negativeAngle:
                        -18.0f,
                    positivePeak:
                        0.31f,
                    negativePeak:
                        0.77f);


                StartAssemblyDrift(
                    _secondaryAssembly,
                    x:
                        0.33f,
                    y:
                        -0.42f,
                    durationSeconds:
                        22.8);

                return;
        }
    }


    // =========================================================================
    // EMITTER
    // =========================================================================

    private async Task IgniteContainedEmitterAsync()
    {
        _bootEmitterBlast.CenterPoint =
            new Vector3(
                41.0f,
                41.0f,
                0.0f);


        _e2Root.CenterPoint =
            new Vector3(
                Centre,
                Centre,
                0.0f);


        // ---------------------------------------------------------------------
        // IMPORTANT CONTINUITY FIX
        //
        // Before starting transient animations, establish the REAL READY state
        // underneath them.
        //
        // The transient compositor animations temporarily override these
        // properties.
        //
        // When they finish, there is therefore NOTHING different to swap to.
        // ---------------------------------------------------------------------

        _e2Root.Opacity =
            0.74f;

        _e2Root.Scale =
            Vector3.One;


        _e2BurstShell.Opacity =
            0.07f;


        _e2FineFieldA.Opacity =
            0.72f;

        _e2FineFieldB.Opacity =
            0.66f;


        _e2FineFieldA.RotationAngleInDegrees =
            9.0f;

        _e2FineFieldB.RotationAngleInDegrees =
            217.0f;


        _opticalCoreAtmosphere.Opacity =
            0.74f;


        _opticalInstrumentHalo.Opacity =
            0.54f;


        _structureVisual.Opacity =
            1.0f;


        // ---------------------------------------------------------------------
        // RAW ENERGY
        //
        // Keep the II-D BOOM.
        // ---------------------------------------------------------------------

        Vector3KeyFrameAnimation blastScale =
            _compositor
                .CreateVector3KeyFrameAnimation();


        blastScale.Duration =
            TimeSpan.FromMilliseconds(
                1050);


        blastScale.InsertKeyFrame(
            0.0f,
            new Vector3(
                0.14f,
                0.14f,
                1.0f));


        blastScale.InsertKeyFrame(
            0.18f,
            new Vector3(
                0.72f,
                0.72f,
                1.0f));


        blastScale.InsertKeyFrame(
            0.34f,
            new Vector3(
                1.48f,
                1.48f,
                1.0f));


        blastScale.InsertKeyFrame(
            0.50f,
            new Vector3(
                1.26f,
                1.26f,
                1.0f));


        blastScale.InsertKeyFrame(
            0.72f,
            new Vector3(
                0.72f,
                0.72f,
                1.0f));


        blastScale.InsertKeyFrame(
            1.0f,
            new Vector3(
                0.34f,
                0.34f,
                1.0f));


        _bootEmitterBlast.StartAnimation(
            "Scale",
            blastScale);


        ScalarKeyFrameAnimation blastOpacity =
            _compositor
                .CreateScalarKeyFrameAnimation();


        blastOpacity.Duration =
            TimeSpan.FromMilliseconds(
                1050);


        blastOpacity.InsertKeyFrame(
            0.0f,
            0.0f);


        blastOpacity.InsertKeyFrame(
            0.10f,
            0.72f);


        blastOpacity.InsertKeyFrame(
            0.24f,
            1.0f);


        blastOpacity.InsertKeyFrame(
            0.42f,
            0.96f);


        blastOpacity.InsertKeyFrame(
            0.68f,
            0.42f);


        blastOpacity.InsertKeyFrame(
            1.0f,
            0.0f);


        _bootEmitterBlast.StartAnimation(
            "Opacity",
            blastOpacity);


        await Task.Delay(
            170);


        // ---------------------------------------------------------------------
        // CONTAINMENT CATCH
        // ---------------------------------------------------------------------

        Vector3KeyFrameAnimation e2Scale =
            _compositor
                .CreateVector3KeyFrameAnimation();


        e2Scale.Duration =
            TimeSpan.FromMilliseconds(
                880);


        e2Scale.InsertKeyFrame(
            0.0f,
            new Vector3(
                1.36f,
                1.36f,
                1.0f));


        e2Scale.InsertKeyFrame(
            0.30f,
            new Vector3(
                0.88f,
                0.88f,
                1.0f));


        e2Scale.InsertKeyFrame(
            0.48f,
            new Vector3(
                1.06f,
                1.06f,
                1.0f));


        e2Scale.InsertKeyFrame(
            0.68f,
            new Vector3(
                0.975f,
                0.975f,
                1.0f));


        e2Scale.InsertKeyFrame(
            1.0f,
            Vector3.One);


        _e2Root.StartAnimation(
            "Scale",
            e2Scale);


        ScalarKeyFrameAnimation e2Opacity =
            _compositor
                .CreateScalarKeyFrameAnimation();


        e2Opacity.Duration =
            TimeSpan.FromMilliseconds(
                880);


        e2Opacity.InsertKeyFrame(
            0.0f,
            0.0f);


        e2Opacity.InsertKeyFrame(
            0.16f,
            0.72f);


        e2Opacity.InsertKeyFrame(
            0.30f,
            1.0f);


        e2Opacity.InsertKeyFrame(
            0.60f,
            0.90f);


        e2Opacity.InsertKeyFrame(
            1.0f,
            0.74f);


        _e2Root.StartAnimation(
            "Opacity",
            e2Opacity);


        ScalarKeyFrameAnimation shell =
            _compositor
                .CreateScalarKeyFrameAnimation();


        shell.Duration =
            TimeSpan.FromMilliseconds(
                880);


        shell.InsertKeyFrame(
            0.0f,
            0.0f);


        shell.InsertKeyFrame(
            0.12f,
            0.34f);


        shell.InsertKeyFrame(
            0.24f,
            1.0f);


        shell.InsertKeyFrame(
            0.42f,
            0.62f);


        shell.InsertKeyFrame(
            0.70f,
            0.20f);


        shell.InsertKeyFrame(
            1.0f,
            0.07f);


        _e2BurstShell.StartAnimation(
            "Opacity",
            shell);


        // Stabilisation optics appear after containment has begun.

        ScalarKeyFrameAnimation fineA =
            _compositor
                .CreateScalarKeyFrameAnimation();


        fineA.Duration =
            TimeSpan.FromMilliseconds(
                880);


        fineA.InsertKeyFrame(
            0.0f,
            0.0f);


        fineA.InsertKeyFrame(
            0.34f,
            0.0f);


        fineA.InsertKeyFrame(
            0.56f,
            0.92f);


        fineA.InsertKeyFrame(
            1.0f,
            0.72f);


        _e2FineFieldA.StartAnimation(
            "Opacity",
            fineA);


        ScalarKeyFrameAnimation fineB =
            _compositor
                .CreateScalarKeyFrameAnimation();


        fineB.Duration =
            TimeSpan.FromMilliseconds(
                880);


        fineB.InsertKeyFrame(
            0.0f,
            0.0f);


        fineB.InsertKeyFrame(
            0.42f,
            0.0f);


        fineB.InsertKeyFrame(
            0.68f,
            0.84f);


        fineB.InsertKeyFrame(
            1.0f,
            0.66f);


        _e2FineFieldB.StartAnimation(
            "Opacity",
            fineB);


        ScalarKeyFrameAnimation atmosphere =
            _compositor
                .CreateScalarKeyFrameAnimation();


        atmosphere.Duration =
            TimeSpan.FromMilliseconds(
                880);


        atmosphere.InsertKeyFrame(
            0.0f,
            0.0f);


        atmosphere.InsertKeyFrame(
            0.20f,
            0.28f);


        atmosphere.InsertKeyFrame(
            0.44f,
            1.0f);


        atmosphere.InsertKeyFrame(
            1.0f,
            0.74f);


        _opticalCoreAtmosphere.StartAnimation(
            "Opacity",
            atmosphere);


        ScalarKeyFrameAnimation halo =
            _compositor
                .CreateScalarKeyFrameAnimation();


        halo.Duration =
            TimeSpan.FromMilliseconds(
                880);


        halo.InsertKeyFrame(
            0.0f,
            0.030f);


        halo.InsertKeyFrame(
            0.34f,
            0.78f);


        halo.InsertKeyFrame(
            0.58f,
            0.44f);


        halo.InsertKeyFrame(
            1.0f,
            0.54f);


        _opticalInstrumentHalo.StartAnimation(
            "Opacity",
            halo);


        ScalarKeyFrameAnimation structureLock =
            _compositor
                .CreateScalarKeyFrameAnimation();


        structureLock.Duration =
            TimeSpan.FromMilliseconds(
                880);


        structureLock.InsertKeyFrame(
            0.0f,
            0.78f);


        structureLock.InsertKeyFrame(
            0.36f,
            1.0f);


        structureLock.InsertKeyFrame(
            1.0f,
            1.0f);


        _structureVisual.StartAnimation(
            "Opacity",
            structureLock);


        await Task.Delay(
            880);


        // ---------------------------------------------------------------------
        // CONTINUITY HANDOFF
        //
        // The backing properties were already READY values before these
        // transient animations began.
        //
        // Stopping them now reveals the SAME frame.
        // ---------------------------------------------------------------------

        _e2Root.StopAnimation(
            "Scale");

        _e2Root.StopAnimation(
            "Opacity");


        _e2BurstShell.StopAnimation(
            "Opacity");


        _e2FineFieldA.StopAnimation(
            "Opacity");

        _e2FineFieldB.StopAnimation(
            "Opacity");


        _opticalCoreAtmosphere.StopAnimation(
            "Opacity");


        _opticalInstrumentHalo.StopAnimation(
            "Opacity");


        _structureVisual.StopAnimation(
            "Opacity");


        _bootEmitterBlast.StopAnimation(
            "Opacity");

        _bootEmitterBlast.StopAnimation(
            "Scale");


        // Give Composition one ordinary presentation beat with the stable
        // backing frame before idle motion starts.
        //
        // Visually this should be indistinguishable, not a new frame.

        await Task.Delay(
            34);


        StartContainedEmitterOperationalMotion();
    }


    // =========================================================================
    // NORMAL E2 OPERATION
    // =========================================================================

    private void StartContainedEmitterOperationalMotion()
    {
        // ---------------------------------------------------------------------
        // DASHED INTERFERENCE
        //
        // Do NOT rotate a visually circular object and hope it looks alive.
        //
        // Animate the dash pattern itself.
        //
        // Distances equal one complete dash-pattern cycle so each animation
        // loops continuously without a seam.
        // ---------------------------------------------------------------------

        // Final audition for the dashed E2 interference field.
        //
        // The dash PHASE moves substantially faster than before, while the
        // irregular pattern itself also orbits around E2.
        //
        // The two layers counter-circulate.

        StartDashFlow(
            GetEmitterDashShape(
                _e2InterferenceA),

            distance:
                38.1f,

            durationSeconds:
                3.6);


        StartDashFlow(
            GetEmitterDashShape(
                _e2InterferenceB),

            distance:
                -23.7f,

            durationSeconds:
                4.4);


        // Fine asymmetrical optical fields continue to counter-rotate.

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


        StartE2IdlePresence();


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


    private void StartDashFlow(
        CompositionSpriteShape shape,
        float distance,
        double durationSeconds)
    {
        // -------------------------------------------------------------
        // DASH PHASE
        //
        // Move the pattern itself through the circumference.
        // -------------------------------------------------------------

        shape.StrokeDashOffset =
            0.0f;


        ScalarKeyFrameAnimation phase =
            _compositor
                .CreateScalarKeyFrameAnimation();


        phase.Duration =
            TimeSpan.FromSeconds(
                durationSeconds);


        phase.IterationBehavior =
            AnimationIterationBehavior.Forever;


        phase.InsertKeyFrame(
            0.0f,
            0.0f);


        phase.InsertKeyFrame(
            1.0f,
            distance);


        shape.StartAnimation(
            "StrokeDashOffset",
            phase);


        // -------------------------------------------------------------
        // PHYSICAL ORBIT
        //
        // CompositionShape itself is independently rotatable.
        //
        // Because the dash pattern is irregular, this makes movement
        // visually obvious even if the phase crawl is subtle at a
        // particular scale.
        // -------------------------------------------------------------

        shape.CenterPoint =
            new Vector2(
                Centre,
                Centre);


        shape.RotationAngleInDegrees =
            0.0f;


        ScalarKeyFrameAnimation orbit =
            _compositor
                .CreateScalarKeyFrameAnimation();


        orbit.Duration =
            TimeSpan.FromSeconds(
                durationSeconds * 2.35);


        orbit.IterationBehavior =
            AnimationIterationBehavior.Forever;


        float orbitDegrees =
            distance >= 0.0f
                ? 360.0f
                : -360.0f;


        orbit.InsertKeyFrame(
            0.0f,
            0.0f);


        orbit.InsertKeyFrame(
            1.0f,
            orbitDegrees);


        shape.StartAnimation(
            "RotationAngleInDegrees",
            orbit);
    }


    private static CompositionSpriteShape GetEmitterDashShape(
        ShapeVisual visual)
    {
        return
            (CompositionSpriteShape)
            visual.Shapes[0];
    }


    // =========================================================================
    // PROTOTYPE REPLAY
    // =========================================================================

    private async Task PowerDownForReplayAsync(
        Action<string>? statusUpdate)
    {
        statusUpdate?.Invoke(
            "LOOP // POWER DOWN");


        ScalarKeyFrameAnimation fade =
            _compositor
                .CreateScalarKeyFrameAnimation();


        fade.Duration =
            TimeSpan.FromMilliseconds(
                520);


        fade.InsertKeyFrame(
            0.0f,
            1.0f);


        fade.InsertKeyFrame(
            1.0f,
            0.04f);


        _root.StartAnimation(
            "Opacity",
            fade);


        await Task.Delay(
            520);


        PrepareContainmentDormantState();


        await Task.Delay(
            650);
    }


    // =========================================================================
    // STOP OPERATIONAL MOTION
    // =========================================================================

    private void StopOperationalMotionForBoot()
    {
        foreach (
            ContainerVisual assembly
            in new[]
            {
                _outerAssembly,
                _primaryAssembly,
                _secondaryAssembly
            })
        {
            assembly.StopAnimation(
                "RotationAngleInDegrees");

            assembly.StopAnimation(
                "Offset");

            assembly.StopAnimation(
                "Scale");

            assembly.StopAnimation(
                "Opacity");
        }


        // Legacy whole-visual rotations are stopped even though
        // PRESSURIZATION no longer uses them operationally.

        _e2InterferenceA.StopAnimation(
            "RotationAngleInDegrees");

        _e2InterferenceB.StopAnimation(
            "RotationAngleInDegrees");


        CompositionSpriteShape dashA =
            GetEmitterDashShape(
                _e2InterferenceA);


        CompositionSpriteShape dashB =
            GetEmitterDashShape(
                _e2InterferenceB);


        dashA.StopAnimation(
            "StrokeDashOffset");

        dashB.StopAnimation(
            "StrokeDashOffset");


        dashA.StopAnimation(
            "RotationAngleInDegrees");

        dashB.StopAnimation(
            "RotationAngleInDegrees");


        _e2FineFieldA.StopAnimation(
            "RotationAngleInDegrees");

        _e2FineFieldB.StopAnimation(
            "RotationAngleInDegrees");


        _e2FineFieldA.StopAnimation(
            "Opacity");

        _e2FineFieldB.StopAnimation(
            "Opacity");


        _e2Root.StopAnimation(
            "Opacity");

        _e2Root.StopAnimation(
            "Scale");


        _e2Core.StopAnimation(
            "Scale");


        _opticalCoreAtmosphere.StopAnimation(
            "Scale");

        _opticalCoreAtmosphere.StopAnimation(
            "Opacity");


        _opticalInstrumentHalo.StopAnimation(
            "Opacity");


        _e2BurstShell.StopAnimation(
            "Opacity");


        _bootEmitterBlast.StopAnimation(
            "Opacity");

        _bootEmitterBlast.StopAnimation(
            "Scale");


        if (_bootOuterPressure is not null)
        {
            _bootOuterPressure.StopAnimation(
                "Opacity");
        }


        if (_bootPrimaryPressure is not null)
        {
            _bootPrimaryPressure.StopAnimation(
                "Opacity");
        }


        if (_bootSecondaryPressure is not null)
        {
            _bootSecondaryPressure.StopAnimation(
                "Opacity");
        }
    }
}