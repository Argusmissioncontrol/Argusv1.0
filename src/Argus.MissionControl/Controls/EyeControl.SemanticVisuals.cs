using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Shapes;
using Argus.MissionControl.Presentation;

namespace Argus.MissionControl.Controls;

public partial class EyeControl
{
    private bool _semanticVisualsBuilt;


    private Canvas _semanticProcessInner =
        null!;

    private Canvas _semanticProcessMiddle =
        null!;

    private Canvas _semanticProcessOuter =
        null!;

    private Grid _semanticBiologicalGlyph =
        null!;

    private int _semanticVisualGeneration;

    private bool _semanticEmitterOverrideActive;

    // Operation LONG MEMORY:
    //
    // Persistent exobiology sample state may remain visible even when no
    // sampling activity is currently occurring.
    //
    // This is visual memory, not activity.
    private int _semanticRetainedBiologicalStageCount;


    // =========================================================================
    // RETAINED BIOLOGICAL PROCESS STATE
    //
    // Persistent CommanderState may truthfully remember:
    //
    //     1 / 3
    //     2 / 3
    //
    // without implying that a sample is being taken right now.
    //
    // Retained rings therefore remain quiet and continuously visible.
    //
    // Fresh ScanOrganic events may temporarily energize these same visual
    // process rings through RenderSemanticVisualResponse().
    // =========================================================================

    public void SetRetainedBiologicalProgress(
        double progress)
    {
        EnsureSemanticVisuals();


        double normalized =
            Math.Clamp(
                progress,
                0.0,
                1.0);


        int stageCount =
            normalized <= 0.0
                ? 0
                : Math.Clamp(
                    (int)Math.Round(
                        normalized * 3.0,
                        MidpointRounding.AwayFromZero),
                    1,
                    3);


        if (
            _semanticRetainedBiologicalStageCount ==
            stageCount)
        {
            return;
        }


        _semanticRetainedBiologicalStageCount =
            stageCount;


        ApplySemanticRetainedProcessBase();
    }


    private void ApplySemanticRetainedProcessBase()
    {
        EnsureSemanticVisuals();


        Canvas[] stages =
        [
            _semanticProcessOuter,
            _semanticProcessMiddle,
            _semanticProcessInner
        ];


        for (
            int index = 0;
            index < stages.Length;
            index++)
        {
            Canvas stage =
                stages[index];


            stage.BeginAnimation(
                UIElement.OpacityProperty,
                null);


            stage.Opacity =
                SemanticRetainedProcessOpacity(
                    index);
        }
    }


    private double SemanticRetainedProcessOpacity(
        int stageIndex)
    {
        if (
            stageIndex >=
            _semanticRetainedBiologicalStageCount)
        {
            return 0.0;
        }


        // Quiet enough not to look like current activity.
        //
        // Bright enough to remain readable as retained progress.

        return stageIndex switch
        {
            0 => 0.76,
            1 => 0.74,
            _ => 0.72
        };
    }


    // -------------------------------------------------------------------------
    // SEMANTIC RESPONSE ENTRY POINT
    //
    // Generic responses continue through the established Presence renderer.
    //
    // Biological responses have earned a specific visual grammar:
    //
    //     progress
    //         -> staged machinery-aligned process rings
    //
    //     completion
    //         -> all process rings
    //         -> E2 energy compression
    //         -> brief biological sigil
    //
    // No gameplay interpretation occurs here.
    // -------------------------------------------------------------------------

    private void RenderSemanticVisualResponse(
        VisualResponse response)
    {
        EnsureSemanticVisuals();

        if (!IsBiologicalVisualSymbol(
                response.Symbol))
        {
            ++_semanticVisualGeneration;

            SemanticRestoreEmitterIfNeeded();
            SemanticHideBiologicalGlyphImmediate();

            RenderVisualResponse(
                response);

            return;
        }


        switch (response.Kind)
        {
            case VisualResponseKind.ProgressUpdate:
            {
                ++_semanticVisualGeneration;

                SemanticRestoreEmitterIfNeeded();
                SemanticHideBiologicalGlyphImmediate();

                double progress =
                    Math.Clamp(
                        response.Progress,
                        0.0,
                        1.0);

                int stageCount =
                    Math.Clamp(
                        (int)Math.Round(
                            progress * 3.0,
                            MidpointRounding.AwayFromZero),
                        1,
                        3);

                PlaySemanticProcessRings(
                    stageCount,
                    completion: false);

                return;
            }


            case VisualResponseKind.CompletionPulse:
            {
                int generation =
                    ++_semanticVisualGeneration;

                SemanticRestoreEmitterIfNeeded();
                SemanticHideBiologicalGlyphImmediate();


                ApplyBiologicalGlyphSymbol(
                    response.Symbol);


                PlaySemanticProcessRings(
                    stageCount: 3,
                    completion: true);

                _ =
                    PlayBiologicalCompletionAsync(
                        generation);

                return;
            }


            default:
                ++_semanticVisualGeneration;

                SemanticRestoreEmitterIfNeeded();
                SemanticHideBiologicalGlyphImmediate();

                RenderVisualResponse(
                    response);

                return;
        }
    }


    // =========================================================================
    // BUILD
    // =========================================================================

    private void EnsureSemanticVisuals()
    {
        if (_semanticVisualsBuilt)
        {
            return;
        }

        // Operation RIDING SHOTGUN:
        //
        // Semantic energy belongs to the same optical assembly whose
        // progress it represents.
        //
        // Machinery owns movement.
        // Semantic energy inherits that movement.
        //
        // No duplicate rotation clocks.
        // No visual synchronization problem.

        EnsureAccommodationLayers();


        _semanticVisualsBuilt =
            true;


        // Resolve inward toward the emitter:
        //
        // 1 / 3 -> outer companion assembly
        // 2 / 3 -> + primary middle assembly
        // 3 / 3 -> + inner secondary assembly
        //
        // Completion therefore closes visually toward E2 before the emitter
        // communicates the biological meaning.
        //
        // These are presentation overlays aligned to the accepted ring geometry.
        // The accepted machinery itself is untouched.

        _semanticProcessInner =
            CreateSemanticProcessRing(
                radius:
                    63.0,

                thickness:
                    2.2,

                segments:
                [
                    (36.57, 153.43),
                    (181.24, 326.76)
                ]);


        _semanticProcessMiddle =
            CreateSemanticProcessRing(
                radius:
                    69.0,

                thickness:
                    2.4,

                segments:
                [
                    (13.29, 114.71),
                    (142.29, 200.71),
                    (222.37, 343.63)
                ]);


        _semanticProcessOuter =
            CreateSemanticProcessRing(
                radius:
                    98.0,

                thickness:
                    1.8,

                segments:
                [
                    (14.72, 85.28),
                    (109.03, 172.97),
                    (205.96, 336.04)
                ]);


        // Semantic energy sits visually above its cyan machinery while
        // inheriting exactly the same cached assembly transform.

        Panel.SetZIndex(
            _semanticProcessOuter,
            100);

        Panel.SetZIndex(
            _semanticProcessMiddle,
            100);

        Panel.SetZIndex(
            _semanticProcessInner,
            100);


        _outerAccommodationLayer!.Children.Add(
            _semanticProcessOuter);

        _primaryAccommodationLayer!.Children.Add(
            _semanticProcessMiddle);

        _secondaryAccommodationLayer!.Children.Add(
            _semanticProcessInner);


        _semanticBiologicalGlyph =
            CreateBiologicalGlyph();


        Panel.SetZIndex(
            _semanticBiologicalGlyph,
            120);


        EyeVisualRoot.Children.Add(
            _semanticBiologicalGlyph);
    }


    private static Canvas CreateSemanticProcessRing(
        double radius,
        double thickness,
        (double Start, double End)[] segments)
    {
        var layer =
            new Canvas
            {
                Width =
                    220.0,

                Height =
                    220.0,

                HorizontalAlignment =
                    HorizontalAlignment.Center,

                VerticalAlignment =
                    VerticalAlignment.Center,

                IsHitTestVisible =
                    false,

                Opacity =
                    0.0,

                CacheMode =
                    new BitmapCache
                    {
                        RenderAtScale =
                            2.0
                    }
            };


        foreach (
            (double start, double end)
            in segments)
        {
            // Operation BIOCHARGE:
            //
            // Semantic progress needs to remain readable when the Eye is
            // eventually floating directly over Elite rather than benefiting
            // from Mission Control's dark window.
            //
            // A broad energy field establishes unmistakable green presence.
            // The narrow core above it keeps the mechanical arc precise.

            layer.Children.Add(
                CreateSemanticGlowArc(
                    radius,
                    start,
                    end,
                    thickness));

            layer.Children.Add(
                CreateSemanticArc(
                    radius,
                    start,
                    end,
                    thickness));
        }


        return layer;
    }


    private static Path CreateSemanticGlowArc(
        double radius,
        double startDegrees,
        double endDegrees,
        double thickness)
    {
        const double centre =
            110.0;


        Point start =
            SemanticPointOnCircle(
                centre,
                radius,
                startDegrees);


        Point end =
            SemanticPointOnCircle(
                centre,
                radius,
                endDegrees);


        double span =
            endDegrees -
            startDegrees;


        if (span < 0.0)
        {
            span +=
                360.0;
        }


        var figure =
            new PathFigure
            {
                StartPoint =
                    start,

                IsClosed =
                    false,

                IsFilled =
                    false
            };


        figure.Segments.Add(
            new ArcSegment
            {
                Point =
                    end,

                Size =
                    new Size(
                        radius,
                        radius),

                RotationAngle =
                    0.0,

                IsLargeArc =
                    span > 180.0,

                SweepDirection =
                    SweepDirection.Clockwise,

                IsStroked =
                    true
            });


        var geometry =
            new PathGeometry();


        geometry.Figures.Add(
            figure);


        return new Path
        {
            Data =
                geometry,

            // Deliberately much greener than ARGUS's canonical cyan.
            //
            // This is semantic colour, not merely a brighter version of
            // normal machinery.

            Stroke =
                new SolidColorBrush(
                    Color.FromArgb(
                        178,
                        0,
                        255,
                        76)),

            StrokeThickness =
                thickness +
                3.2,

            StrokeStartLineCap =
                PenLineCap.Round,

            StrokeEndLineCap =
                PenLineCap.Round,

            IsHitTestVisible =
                false,

            Effect =
                new DropShadowEffect
                {
                    Color =
                        Color.FromRgb(
                            0,
                            255,
                            72),

                    BlurRadius =
                        15.0,

                    ShadowDepth =
                        0.0,

                    Opacity =
                        0.96
                }
        };
    }

    private static Path CreateSemanticArc(
        double radius,
        double startDegrees,
        double endDegrees,
        double thickness)
    {
        const double centre =
            110.0;


        Point start =
            SemanticPointOnCircle(
                centre,
                radius,
                startDegrees);

        Point end =
            SemanticPointOnCircle(
                centre,
                radius,
                endDegrees);


        double span =
            endDegrees -
            startDegrees;

        if (span < 0.0)
        {
            span +=
                360.0;
        }


        var figure =
            new PathFigure
            {
                StartPoint =
                    start,

                IsClosed =
                    false,

                IsFilled =
                    false
            };


        figure.Segments.Add(
            new ArcSegment
            {
                Point =
                    end,

                Size =
                    new Size(
                        radius,
                        radius),

                RotationAngle =
                    0.0,

                IsLargeArc =
                    span > 180.0,

                SweepDirection =
                    SweepDirection.Clockwise,

                IsStroked =
                    true
            });


        var geometry =
            new PathGeometry();

        geometry.Figures.Add(
            figure);


        return new Path
        {
            Data =
                geometry,

            Stroke =
                new SolidColorBrush(
                    Color.FromArgb(
                        255,
                        54,
                        255,
                        108)),

            StrokeThickness =
                thickness +
                0.35,

            StrokeStartLineCap =
                PenLineCap.Round,

            StrokeEndLineCap =
                PenLineCap.Round,

            IsHitTestVisible =
                false,

            Effect =
                new DropShadowEffect
                {
                    Color =
                        Color.FromRgb(
                            28,
                            255,
                            92),

                    BlurRadius =
                        10.5,

                    ShadowDepth =
                        0.0,

                    Opacity =
                        1.00
                }
        };
    }


    private static Point SemanticPointOnCircle(
        double centre,
        double radius,
        double degrees)
    {
        double radians =
            degrees *
            Math.PI /
            180.0;


        return new Point(
            centre +
            radius *
            Math.Cos(
                radians),

            centre +
            radius *
            Math.Sin(
                radians));
    }


    private static Grid CreateBiologicalGlyph()
    {
        var root =
            new Grid
            {
                Width =
                    36.0,

                Height =
                    36.0,

                HorizontalAlignment =
                    HorizontalAlignment.Center,

                VerticalAlignment =
                    VerticalAlignment.Center,

                IsHitTestVisible =
                    false,

                Opacity =
                    0.0,

                RenderTransformOrigin =
                    new Point(
                        0.5,
                        0.5),

                RenderTransform =
                    new ScaleTransform(
                        0.64,
                        0.64),

                CacheMode =
                    new BitmapCache
                    {
                        RenderAtScale =
                            2.0
                    }
            };


        // A deliberately minimal biological sigil:
        //
        // one rising stem
        // two asymmetric leaves
        //
        // It is not an emoji and not a literal plant illustration.
        // It reads as "biological life resolved" inside ARGUS's instrument
        // language.

        Geometry glyphGeometry =
            Geometry.Parse(
                "M 17,29 " +
                "C 17,24 17,19 17,12 " +
                "M 17,21 " +
                "C 13,15 8,11 5,13 " +
                "C 6,18 10,21 17,21 " +
                "M 17,17 " +
                "C 20,11 25,8 29,11 " +
                "C 28,16 24,19 17,19");


        var glyph =
            new Path
            {
                Data =
                    glyphGeometry,

                Fill =
                    Brushes.Transparent,

                Stroke =
                    new SolidColorBrush(
                        Color.FromArgb(
                            255,
                            126,
                            255,
                            190)),

                StrokeThickness =
                    1.55,

                StrokeStartLineCap =
                    PenLineCap.Round,

                StrokeEndLineCap =
                    PenLineCap.Round,

                StrokeLineJoin =
                    PenLineJoin.Round,

                Effect =
                    new DropShadowEffect
                    {
                        Color =
                            Color.FromRgb(
                                83,
                                255,
                                166),

                        BlurRadius =
                            8.5,

                        ShadowDepth =
                            0.0,

                        Opacity =
                            0.92
                    }
            };


        var seed =
            new Ellipse
            {
                Width =
                    2.8,

                Height =
                    2.8,

                HorizontalAlignment =
                    HorizontalAlignment.Center,

                VerticalAlignment =
                    VerticalAlignment.Center,

                Margin =
                    new Thickness(
                        0,
                        7,
                        0,
                        0),

                Fill =
                    new SolidColorBrush(
                        Color.FromRgb(
                            220,
                            255,
                            236)),

                Effect =
                    new DropShadowEffect
                    {
                        Color =
                            Color.FromRgb(
                                90,
                                255,
                                176),

                        BlurRadius =
                            6.0,

                        ShadowDepth =
                            0.0,

                        Opacity =
                            0.95
                    }
            };


        root.Children.Add(
            glyph);

        root.Children.Add(
            seed);


        return root;
    }


    // =========================================================================
    // PROCESS RINGS
    // =========================================================================

    private void PlaySemanticProcessRings(
        int stageCount,
        bool completion)
    {
        EnsureSemanticVisuals();


        Canvas[] stages =
        [
            _semanticProcessOuter,
            _semanticProcessMiddle,
            _semanticProcessInner
        ];


        for (
            int index = 0;
            index < stages.Length;
            index++)
        {
            Canvas stage =
                stages[index];


            double retainedOpacity =
                SemanticRetainedProcessOpacity(
                    index);


            stage.BeginAnimation(
                UIElement.OpacityProperty,
                null);


            stage.Opacity =
                retainedOpacity;


            if (index >=
                stageCount)
            {
                continue;
            }


            int stagger =
                index *
                85;


            int fadeStart =
                completion
                    ? 1380
                    : 1000;


            int end =
                completion
                    ? 1810
                    : 1430;


            var opacity =
                new DoubleAnimationUsingKeyFrames
                {
                    Duration =
                        TimeSpan.FromMilliseconds(
                            end),

                    FillBehavior =
                        FillBehavior.Stop
                };


            SemanticAddFrame(
                opacity,
                retainedOpacity,
                0);

            SemanticAddFrame(
                opacity,
                retainedOpacity,
                stagger);

            SemanticAddFrame(
                opacity,
                completion
                    ? 1.00
                    : 0.92,
                stagger + 145);

            SemanticAddFrame(
                opacity,
                completion
                    ? 0.94
                    : 0.82,
                fadeStart);

            SemanticAddFrame(
                opacity,
                retainedOpacity,
                end);


            stage.BeginAnimation(
                UIElement.OpacityProperty,
                opacity,
                HandoffBehavior.SnapshotAndReplace);
        }
    }


    // =========================================================================
    // BIOLOGICAL COMPLETION
    // =========================================================================

    private async Task PlayBiologicalCompletionAsync(
        int generation)
    {
        EnsureSemanticVisuals();


        _semanticEmitterOverrideActive =
            true;


        // Suspend Ready's occasional autonomous blip while the emitter is
        // communicating a specific accepted meaning.

        CanonicalE2StopIdleBlip();
        CanonicalE2PrepareBaseVisual();


        // Energy compresses toward the centre before the sigil resolves.

        SemanticAnimateOpacity(
            _canonicalE2Root,
            0.96,
            210);

        SemanticAnimateOpacity(
            _canonicalE2BurstShell,
            0.72,
            240);

        SemanticAnimateScale(
            _canonicalE2BurstShell,
            1.30,
            240);

        SemanticAnimateScale(
            _canonicalE2Core,
            1.16,
            240);

        SemanticAnimateOpacity(
            _canonicalE2InterferenceA,
            0.34,
            220);

        SemanticAnimateOpacity(
            _canonicalE2InterferenceB,
            0.24,
            220);


        await Task.Delay(
            330);


        if (generation !=
            _semanticVisualGeneration)
        {
            return;
        }


        // The canonical E2 energy remains physically present behind the sigil.
        // Meaning appears THROUGH the emitter instead of replacing its identity.

        SemanticAnimateOpacity(
            _semanticBiologicalGlyph,
            1.00,
            190);

        SemanticAnimateScale(
            _semanticBiologicalGlyph,
            1.00,
            210);


        SemanticAnimateOpacity(
            _canonicalE2Core,
            0.62,
            180);

        SemanticAnimateOpacity(
            _canonicalE2BurstShell,
            0.42,
            180);


        await Task.Delay(
            870);


        if (generation !=
            _semanticVisualGeneration)
        {
            return;
        }


        SemanticAnimateOpacity(
            _semanticBiologicalGlyph,
            0.00,
            300);

        SemanticAnimateScale(
            _semanticBiologicalGlyph,
            0.88,
            300);


        SemanticAnimateOpacity(
            _canonicalE2Core,
            1.00,
            280);

        SemanticAnimateOpacity(
            _canonicalE2InterferenceA,
            1.00,
            280);

        SemanticAnimateOpacity(
            _canonicalE2InterferenceB,
            1.00,
            280);

        SemanticAnimateOpacity(
            _canonicalE2BurstShell,
            0.07,
            280);

        SemanticAnimateScale(
            _canonicalE2BurstShell,
            1.00,
            280);

        SemanticAnimateScale(
            _canonicalE2Core,
            1.00,
            280);


        await Task.Delay(
            330);


        if (generation !=
            _semanticVisualGeneration)
        {
            return;
        }


        SemanticHideBiologicalGlyphImmediate();


        // The sampling cycle has now resolved.
        //
        // Retained progress belongs to an unfinished biological process,
        // therefore completion clears it.

        _semanticRetainedBiologicalStageCount =
            0;


        ApplySemanticRetainedProcessBase();


        _semanticEmitterOverrideActive =
            false;


        // Return to whatever persistent Eye state currently owns the emitter.
        // No fake Ready assumption is made here.

        ApplyCanonicalE2EmitterState(
            State);
    }


    private void SemanticRestoreEmitterIfNeeded()
    {
        if (!_semanticEmitterOverrideActive)
        {
            return;
        }


        _semanticEmitterOverrideActive =
            false;


        SemanticHideBiologicalGlyphImmediate();


        ApplyCanonicalE2EmitterState(
            State);
    }


    private void SemanticHideBiologicalGlyphImmediate()
    {
        if (!_semanticVisualsBuilt)
        {
            return;
        }


        _semanticBiologicalGlyph.BeginAnimation(
            UIElement.OpacityProperty,
            null);


        _semanticBiologicalGlyph.Opacity =
            0.0;


        if (
            _semanticBiologicalGlyph.RenderTransform
            is ScaleTransform transform)
        {
            transform.BeginAnimation(
                ScaleTransform.ScaleXProperty,
                null);

            transform.BeginAnimation(
                ScaleTransform.ScaleYProperty,
                null);


            transform.ScaleX =
                0.64;

            transform.ScaleY =
                0.64;
        }
    }


    // =========================================================================
    // LOCAL ANIMATION HELPERS
    //
    // Semantic-prefixed to avoid inviting Moses back for duplicate-method
    // litigation.
    // =========================================================================

    private static void SemanticAnimateOpacity(
        UIElement element,
        double target,
        int milliseconds)
    {
        var animation =
            new DoubleAnimation
            {
                To =
                    target,

                Duration =
                    TimeSpan.FromMilliseconds(
                        milliseconds),

                EasingFunction =
                    new SineEase
                    {
                        EasingMode =
                            EasingMode.EaseInOut
                    },

                FillBehavior =
                    FillBehavior.HoldEnd
            };


        element.BeginAnimation(
            UIElement.OpacityProperty,
            animation,
            HandoffBehavior.SnapshotAndReplace);
    }


    private static void SemanticAnimateScale(
        UIElement element,
        double target,
        int milliseconds)
    {
        if (
            element.RenderTransform
            is not ScaleTransform transform)
        {
            return;
        }


        var animation =
            new DoubleAnimation
            {
                To =
                    target,

                Duration =
                    TimeSpan.FromMilliseconds(
                        milliseconds),

                EasingFunction =
                    new SineEase
                    {
                        EasingMode =
                            EasingMode.EaseInOut
                    },

                FillBehavior =
                    FillBehavior.HoldEnd
            };


        transform.BeginAnimation(
            ScaleTransform.ScaleXProperty,
            animation,
            HandoffBehavior.SnapshotAndReplace);

        transform.BeginAnimation(
            ScaleTransform.ScaleYProperty,
            animation.Clone(),
            HandoffBehavior.SnapshotAndReplace);
    }


    private static void SemanticAddFrame(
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
}