using System;
using System.Numerics;
using System.Threading.Tasks;
using Argus.MissionControl.Presentation;
using Microsoft.UI.Composition;

namespace Argus_EyePrototype.Rendering;

// =============================================================================
// OPERATION FIELD GUIDE — COMPOSITION CATALOGUE
//
// Presentation vocabulary only.
//
// Semantic genus identity already belongs upstream.
// This file does not infer biological truth and does not predict species.
//
// The shapes deliberately favour recognisable genus fingerprints over literal
// botanical illustration because the Eye must remain readable at instrument
// scale.
// =============================================================================

public sealed partial class CompositionEyeRenderer
{
    private ContainerVisual _conchaGlyph =
        null!;

    private ContainerVisual _frutexaGlyph =
        null!;

    private ContainerVisual _fumerolaGlyph =
        null!;

    private ContainerVisual _fungoidaGlyph =
        null!;

    private ContainerVisual _osseusGlyph =
        null!;

    private ContainerVisual _receptaGlyph =
        null!;

    private ContainerVisual _stratumGlyph =
        null!;

    private ContainerVisual _tubusGlyph =
        null!;

    private ContainerVisual _tussockGlyph =
        null!;

    private ContainerVisual _radicoidaGlyph =
        null!;


    // =========================================================================
    // BUILD / ROUTING
    // =========================================================================

    private void BuildFieldGuideCatalogueGlyphs()
    {
        _conchaGlyph =
            CreateConchaGlyph();

        _frutexaGlyph =
            CreateFrutexaGlyph();

        _fumerolaGlyph =
            CreateFumerolaGlyph();

        _fungoidaGlyph =
            CreateFungoidaGlyph();

        _osseusGlyph =
            CreateOsseusGlyph();

        _receptaGlyph =
            CreateReceptaGlyph();

        _stratumGlyph =
            CreateStratumGlyph();

        _tubusGlyph =
            CreateTubusGlyph();

        _tussockGlyph =
            CreateTussockGlyph();

        _radicoidaGlyph =
            CreateRadicoidaGlyph();


        _root.Children.InsertAtTop(
            _conchaGlyph);

        _root.Children.InsertAtTop(
            _frutexaGlyph);

        _root.Children.InsertAtTop(
            _fumerolaGlyph);

        _root.Children.InsertAtTop(
            _fungoidaGlyph);

        _root.Children.InsertAtTop(
            _osseusGlyph);

        _root.Children.InsertAtTop(
            _receptaGlyph);

        _root.Children.InsertAtTop(
            _stratumGlyph);

        _root.Children.InsertAtTop(
            _tubusGlyph);

        _root.Children.InsertAtTop(
            _tussockGlyph);

        _root.Children.InsertAtTop(
            _radicoidaGlyph);
    }


    private void HideFieldGuideCatalogueGlyphs()
    {
        HideFieldGuideGlyph(
            _conchaGlyph);

        HideFieldGuideGlyph(
            _frutexaGlyph);

        HideFieldGuideGlyph(
            _fumerolaGlyph);

        HideFieldGuideGlyph(
            _fungoidaGlyph);

        HideFieldGuideGlyph(
            _osseusGlyph);

        HideFieldGuideGlyph(
            _receptaGlyph);

        HideFieldGuideGlyph(
            _stratumGlyph);

        HideFieldGuideGlyph(
            _tubusGlyph);

        HideFieldGuideGlyph(
            _tussockGlyph);

        HideFieldGuideGlyph(
            _radicoidaGlyph);
    }


    private ContainerVisual ResolveFieldGuideCatalogueGlyph(
        VisualSymbol symbol)
    {
        return symbol switch
        {
            VisualSymbol.BiologicalConcha =>
                _conchaGlyph,

            VisualSymbol.BiologicalFrutexa =>
                _frutexaGlyph,

            VisualSymbol.BiologicalFumerola =>
                _fumerolaGlyph,

            VisualSymbol.BiologicalFungoida =>
                _fungoidaGlyph,

            VisualSymbol.BiologicalOsseus =>
                _osseusGlyph,

            VisualSymbol.BiologicalRecepta =>
                _receptaGlyph,

            VisualSymbol.BiologicalStratum =>
                _stratumGlyph,

            VisualSymbol.BiologicalTubus =>
                _tubusGlyph,

            VisualSymbol.BiologicalTussock =>
                _tussockGlyph,

            VisualSymbol.BiologicalRadicoida =>
                _radicoidaGlyph,

            _ =>
                _genericBiologicalGlyph
        };
    }


    // =========================================================================
    // DEVELOPMENT CATALOGUE PREVIEW
    //
    // Explicit harness only.
    //
    // Every genus travels through the SAME real Completion request used by
    // ARGUS after a 3/3 biological sample.
    // =========================================================================

    public async Task PlayFieldGuideCataloguePreviewAsync(
        Action<string>? statusUpdate = null)
    {
        VisualSymbol[] symbols =
        [
            VisualSymbol.BiologicalConcha,
            VisualSymbol.BiologicalFrutexa,
            VisualSymbol.BiologicalOsseus
        ];


        int previewIndex = 0;

        foreach (
            VisualSymbol symbol
            in symbols)
        {
            previewIndex++;

            string symbolName =
                symbol.ToString();

            string genusName =
                symbolName.StartsWith(
                    "Biological",
                    StringComparison.Ordinal)
                    ? symbolName["Biological".Length..]
                    : symbolName;

            statusUpdate?.Invoke(
                $"{previewIndex:00}/{symbols.Length:00} // {genusName.ToUpperInvariant()}");

            Apply(
                new VisualRequest(
                    VisualIntent.Completion,
                    VisualImportance.High,
                    1.0,
                    symbol));


            // The accepted biological resolution choreography runs for
            // approximately 2.1 seconds. Give each glyph a small visual hold.
            await Task.Delay(
                2600);


            ResetToReady();


            await Task.Delay(
                350);
        }
    }


    // =========================================================================
    // SHARED GLYPH MACHINERY
    // =========================================================================

    private ContainerVisual CreateFieldGuideCatalogueGlyph(
        Action<ShapeVisual> draw)
    {
        ContainerVisual root =
            CreateContainer();


        root.CenterPoint =
            new Vector3(
                Centre,
                Centre,
                0.0f);


        ShapeVisual visual =
            CreateShapeVisual();


        draw(
            visual);


        root.Children.InsertAtTop(
            visual);


        root.Opacity =
            0.0f;


        return root;
    }


    private void AddFieldGuideLine(
        ShapeVisual visual,
        float x1,
        float y1,
        float x2,
        float y2,
        float thickness = 1.0f,
        byte alpha = 225)
    {
        AddLine(
            visual,
            new Vector2(
                Centre + x1,
                Centre + y1),
            new Vector2(
                Centre + x2,
                Centre + y2),
            thickness,
            C(
                alpha,
                126,
                255,
                190));
    }


    private void AddFieldGuideAccentLine(
        ShapeVisual visual,
        float x1,
        float y1,
        float x2,
        float y2,
        float thickness = 0.8f)
    {
        AddLine(
            visual,
            new Vector2(
                Centre + x1,
                Centre + y1),
            new Vector2(
                Centre + x2,
                Centre + y2),
            thickness,
            C(
                235,
                220,
                255,
                236));
    }


    private void AddFieldGuideDot(
        ShapeVisual visual,
        float x,
        float y,
        float radius,
        bool accent = false)
    {
        AddFilledDotAt(
            visual,
            Centre + x,
            Centre + y,
            radius,
            accent
                ? C(
                    235,
                    220,
                    255,
                    236)
                : C(
                    225,
                    126,
                    255,
                    190));
    }


    private void AddFieldGuidePolyline(
        ShapeVisual visual,
        Vector2[] points,
        float thickness = 1.0f,
        byte alpha = 225)
    {
        for (
            int index = 0;
            index < points.Length - 1;
            index++)
        {
            AddFieldGuideLine(
                visual,
                points[index].X,
                points[index].Y,
                points[index + 1].X,
                points[index + 1].Y,
                thickness,
                alpha);
        }
    }


    // =========================================================================
    // CONCHA
    //
    // Compact asymmetric shell with a visible internal spiral.
    // =========================================================================

    private ContainerVisual CreateConchaGlyph()
    {
        return CreateFieldGuideCatalogueGlyph(
            visual =>
            {
                // Bulbous lower shell.
                //
                // Two cupped halves create the broad organic base without
                // allowing the whole glyph to collapse into a plain oval.

                AddFieldGuidePolyline(
                    visual,
                    [
                        new(0.0f, 8.0f),
                        new(-4.0f, 10.0f),
                        new(-8.5f, 8.0f),
                        new(-10.0f, 3.0f),
                        new(-7.0f, -0.5f),
                        new(-3.0f, 2.0f),
                        new(0.0f, 8.0f)
                    ],
                    1.25f,
                    235);

                AddFieldGuidePolyline(
                    visual,
                    [
                        new(0.0f, 8.0f),
                        new(4.0f, 10.0f),
                        new(8.5f, 8.0f),
                        new(10.0f, 3.0f),
                        new(7.0f, -0.5f),
                        new(3.0f, 2.0f),
                        new(0.0f, 8.0f)
                    ],
                    1.25f,
                    235);


                // Shell ribs.

                AddFieldGuideLine(
                    visual,
                    -7.5f,
                    7.0f,
                    -3.0f,
                    2.0f,
                    0.75f,
                    190);

                AddFieldGuideLine(
                    visual,
                    -4.0f,
                    9.0f,
                    -1.0f,
                    2.5f,
                    0.75f,
                    190);

                AddFieldGuideLine(
                    visual,
                    4.0f,
                    9.0f,
                    1.0f,
                    2.5f,
                    0.75f,
                    190);

                AddFieldGuideLine(
                    visual,
                    7.5f,
                    7.0f,
                    3.0f,
                    2.0f,
                    0.75f,
                    190);


                // Tall flowering stem.

                AddFieldGuideLine(
                    visual,
                    0.0f,
                    4.0f,
                    0.0f,
                    -11.0f,
                    1.30f,
                    245);


                // Side stems.

                AddFieldGuideLine(
                    visual,
                    0.0f,
                    -1.0f,
                    -4.5f,
                    -4.0f,
                    0.85f);

                AddFieldGuideLine(
                    visual,
                    0.0f,
                    -3.0f,
                    4.5f,
                    -5.5f,
                    0.85f);

                AddFieldGuideLine(
                    visual,
                    0.0f,
                    -6.0f,
                    -4.0f,
                    -8.0f,
                    0.80f);

                AddFieldGuideLine(
                    visual,
                    0.0f,
                    -7.0f,
                    4.0f,
                    -9.0f,
                    0.80f);


                // Flower / disc bodies.

                AddFieldGuideDot(
                    visual,
                    -5.0f,
                    -4.5f,
                    1.55f,
                    true);

                AddFieldGuideDot(
                    visual,
                    5.0f,
                    -6.0f,
                    1.55f,
                    true);

                AddFieldGuideDot(
                    visual,
                    -4.5f,
                    -8.5f,
                    1.45f,
                    true);

                AddFieldGuideDot(
                    visual,
                    4.5f,
                    -9.5f,
                    1.45f,
                    true);

                AddFieldGuideDot(
                    visual,
                    0.0f,
                    -12.0f,
                    1.65f,
                    true);
            });
    }


    // =========================================================================
    // FRUTEXA
    //
    // Dense central growth with flame-like branching fronds.
    // =========================================================================

    private ContainerVisual CreateFrutexaGlyph()
    {
        return CreateFieldGuideCatalogueGlyph(
            visual =>
            {
                // Low grounding line.

                AddFieldGuideLine(
                    visual,
                    -11.5f,
                    10.0f,
                    11.5f,
                    10.0f,
                    0.70f,
                    175);


                // Dense fan of independent scrub fronds.
                //
                // None owns the silhouette.
                // The genus should read as a patch, not a tree.

                AddFieldGuideLine(
                    visual,
                    -9.0f,
                    10.0f,
                    -12.0f,
                    -1.0f,
                    0.85f);

                AddFieldGuideLine(
                    visual,
                    -7.0f,
                    10.0f,
                    -9.0f,
                    -6.0f,
                    0.90f);

                AddFieldGuideLine(
                    visual,
                    -5.0f,
                    10.0f,
                    -5.5f,
                    -9.0f,
                    0.95f);

                AddFieldGuideLine(
                    visual,
                    -3.0f,
                    10.0f,
                    -1.5f,
                    -6.5f,
                    0.90f);

                AddFieldGuideLine(
                    visual,
                    -1.0f,
                    10.0f,
                    1.0f,
                    -8.5f,
                    0.95f);

                AddFieldGuideLine(
                    visual,
                    1.0f,
                    10.0f,
                    4.0f,
                    -6.5f,
                    0.90f);

                AddFieldGuideLine(
                    visual,
                    3.0f,
                    10.0f,
                    6.0f,
                    -9.0f,
                    0.95f);

                AddFieldGuideLine(
                    visual,
                    5.0f,
                    10.0f,
                    9.0f,
                    -6.0f,
                    0.90f);

                AddFieldGuideLine(
                    visual,
                    8.0f,
                    10.0f,
                    12.0f,
                    -1.5f,
                    0.85f);


                // Branching tips create the ragged bush fingerprint.

                AddFieldGuideLine(
                    visual,
                    -9.0f,
                    -6.0f,
                    -12.0f,
                    -8.0f,
                    0.70f,
                    195);

                AddFieldGuideLine(
                    visual,
                    -9.0f,
                    -6.0f,
                    -7.0f,
                    -9.0f,
                    0.70f,
                    195);

                AddFieldGuideLine(
                    visual,
                    -5.5f,
                    -9.0f,
                    -8.0f,
                    -11.0f,
                    0.70f,
                    195);

                AddFieldGuideLine(
                    visual,
                    -5.5f,
                    -9.0f,
                    -3.0f,
                    -11.0f,
                    0.70f,
                    195);

                AddFieldGuideLine(
                    visual,
                    1.0f,
                    -8.5f,
                    -1.0f,
                    -11.0f,
                    0.70f,
                    195);

                AddFieldGuideLine(
                    visual,
                    1.0f,
                    -8.5f,
                    3.5f,
                    -10.5f,
                    0.70f,
                    195);

                AddFieldGuideLine(
                    visual,
                    6.0f,
                    -9.0f,
                    4.0f,
                    -11.0f,
                    0.70f,
                    195);

                AddFieldGuideLine(
                    visual,
                    6.0f,
                    -9.0f,
                    9.0f,
                    -10.5f,
                    0.70f,
                    195);


                // A few low cross-fronds make the centre dense instead of
                // exposing an accidental trunk.

                AddFieldGuideLine(
                    visual,
                    -9.0f,
                    5.0f,
                    7.0f,
                    2.0f,
                    0.75f,
                    185);

                AddFieldGuideLine(
                    visual,
                    -7.0f,
                    2.0f,
                    9.0f,
                    5.0f,
                    0.75f,
                    185);
            });
    }


    // =========================================================================
    // FUMEROLA
    //
    // Low dark-cluster fingerprint expressed as folded vent ridges.
    // =========================================================================

    private ContainerVisual CreateFumerolaGlyph()
    {
        return CreateFieldGuideCatalogueGlyph(
            visual =>
            {
                AddFieldGuidePolyline(
                    visual,
                    [
                        new(-11.0f, 7.0f),
                        new(-9.0f, 1.0f),
                        new(-5.5f, -2.0f),
                        new(-2.0f, 6.5f)
                    ],
                    1.25f);

                AddFieldGuidePolyline(
                    visual,
                    [
                        new(-4.0f, 7.5f),
                        new(-1.0f, -4.5f),
                        new(2.0f, -6.0f),
                        new(5.0f, 7.0f)
                    ],
                    1.35f,
                    240);

                AddFieldGuidePolyline(
                    visual,
                    [
                        new(3.0f, 7.0f),
                        new(6.0f, 0.5f),
                        new(9.0f, -2.0f),
                        new(11.0f, 6.0f)
                    ],
                    1.20f);


                AddFieldGuideAccentLine(
                    visual,
                    -7.0f,
                    4.0f,
                    -5.5f,
                    0.0f);

                AddFieldGuideAccentLine(
                    visual,
                    0.0f,
                    3.5f,
                    1.5f,
                    -3.0f);

                AddFieldGuideAccentLine(
                    visual,
                    6.0f,
                    4.0f,
                    8.0f,
                    0.0f);


                AddFieldGuideLine(
                    visual,
                    -12.0f,
                    8.0f,
                    12.0f,
                    8.0f,
                    0.80f,
                    180);
            });
    }


    // =========================================================================
    // FUNGOIDA
    //
    // Small clustered fungal bodies, deliberately distinct from Fonticulua's
    // large flared shelf.
    // =========================================================================

    private ContainerVisual CreateFungoidaGlyph()
    {
        return CreateFieldGuideCatalogueGlyph(
            visual =>
            {
                // Central body.

                AddFieldGuideLine(
                    visual,
                    0.0f,
                    10.0f,
                    0.0f,
                    -3.0f,
                    1.25f,
                    240);

                AddFieldGuidePolyline(
                    visual,
                    [
                        new(-6.0f, -3.0f),
                        new(-3.0f, -7.0f),
                        new(1.0f, -8.5f),
                        new(6.0f, -5.0f),
                        new(5.0f, -2.0f),
                        new(-6.0f, -3.0f)
                    ],
                    1.05f);


                // Left secondary cap.

                AddFieldGuideLine(
                    visual,
                    -6.0f,
                    10.0f,
                    -6.0f,
                    3.0f,
                    0.95f);

                AddFieldGuidePolyline(
                    visual,
                    [
                        new(-10.0f, 3.0f),
                        new(-8.0f, 0.0f),
                        new(-5.0f, -0.8f),
                        new(-2.5f, 2.5f)
                    ],
                    0.85f,
                    205);


                // Right tertiary cap.

                AddFieldGuideLine(
                    visual,
                    6.5f,
                    10.0f,
                    6.5f,
                    4.0f,
                    0.90f);

                AddFieldGuidePolyline(
                    visual,
                    [
                        new(3.0f, 4.0f),
                        new(5.0f, 1.5f),
                        new(8.0f, 1.0f),
                        new(10.0f, 4.0f)
                    ],
                    0.85f,
                    205);
            });
    }


    // =========================================================================
    // OSSEUS
    //
    // Heavy bone-like central stalk with broad ridged side frills.
    // =========================================================================

    private ContainerVisual CreateOsseusGlyph()
    {
        return CreateFieldGuideCatalogueGlyph(
            visual =>
            {
                // Short supporting stalk.

                AddFieldGuideLine(
                    visual,
                    0.0f,
                    11.5f,
                    0.0f,
                    7.0f,
                    1.45f,
                    240);


                // Broad calcified fan / leaf slab.

                AddFieldGuidePolyline(
                    visual,
                    [
                        new(0.0f, 7.0f),
                        new(-5.0f, 5.0f),
                        new(-9.0f, 1.0f),
                        new(-11.0f, -4.0f),
                        new(-8.0f, -9.0f),
                        new(-3.0f, -12.0f),
                        new(2.0f, -12.0f),
                        new(7.0f, -9.0f),
                        new(10.0f, -4.0f),
                        new(9.0f, 1.0f),
                        new(5.0f, 5.0f),
                        new(0.0f, 7.0f)
                    ],
                    1.35f,
                    245);


                // Central bone rib.

                AddFieldGuideLine(
                    visual,
                    0.0f,
                    7.0f,
                    0.0f,
                    -10.5f,
                    0.85f,
                    195);


                // Perforated skeletal voids.
                //
                // Closed angular loops read as holes without needing filled
                // geometry or masking support.

                AddFieldGuidePolyline(
                    visual,
                    [
                        new(-6.5f, -5.5f),
                        new(-4.5f, -7.5f),
                        new(-2.5f, -6.0f),
                        new(-3.5f, -3.5f),
                        new(-6.0f, -3.5f),
                        new(-6.5f, -5.5f)
                    ],
                    0.75f,
                    220);

                AddFieldGuidePolyline(
                    visual,
                    [
                        new(2.0f, -7.5f),
                        new(4.5f, -8.0f),
                        new(6.0f, -6.0f),
                        new(4.5f, -4.0f),
                        new(2.0f, -5.0f),
                        new(2.0f, -7.5f)
                    ],
                    0.75f,
                    220);

                AddFieldGuidePolyline(
                    visual,
                    [
                        new(-7.0f, 0.0f),
                        new(-5.0f, -2.0f),
                        new(-2.5f, -1.0f),
                        new(-3.0f, 1.5f),
                        new(-5.5f, 2.0f),
                        new(-7.0f, 0.0f)
                    ],
                    0.75f,
                    215);

                AddFieldGuidePolyline(
                    visual,
                    [
                        new(2.5f, -1.5f),
                        new(5.0f, -2.5f),
                        new(7.0f, -0.5f),
                        new(5.5f, 2.0f),
                        new(3.0f, 1.0f),
                        new(2.5f, -1.5f)
                    ],
                    0.75f,
                    215);

                AddFieldGuidePolyline(
                    visual,
                    [
                        new(-2.0f, 3.0f),
                        new(0.0f, 1.0f),
                        new(2.0f, 3.0f),
                        new(1.0f, 5.0f),
                        new(-1.0f, 5.0f),
                        new(-2.0f, 3.0f)
                    ],
                    0.70f,
                    205);


                // Small radial ribs reinforce the bone-slice read.

                AddFieldGuideLine(
                    visual,
                    0.0f,
                    -1.0f,
                    -8.0f,
                    -4.0f,
                    0.60f,
                    175);

                AddFieldGuideLine(
                    visual,
                    0.0f,
                    -2.0f,
                    8.0f,
                    -5.0f,
                    0.60f,
                    175);

                AddFieldGuideLine(
                    visual,
                    0.0f,
                    2.0f,
                    -7.0f,
                    3.0f,
                    0.60f,
                    175);

                AddFieldGuideLine(
                    visual,
                    0.0f,
                    2.0f,
                    7.0f,
                    3.0f,
                    0.60f,
                    175);
            });
    }


    // =========================================================================
    // RECEPTA
    //
    // Organism suspended inside a spherical membrane with visible roots.
    // =========================================================================

    private ContainerVisual CreateReceptaGlyph()
    {
        return CreateFieldGuideCatalogueGlyph(
            visual =>
            {
                AddFieldGuidePolyline(
                    visual,
                    [
                        new(0.0f, -11.0f),
                        new(5.5f, -9.0f),
                        new(9.0f, -5.0f),
                        new(10.5f, 0.0f),
                        new(8.5f, 5.0f),
                        new(4.5f, 8.5f),
                        new(0.0f, 9.5f),
                        new(-4.5f, 8.5f),
                        new(-8.5f, 5.0f),
                        new(-10.5f, 0.0f),
                        new(-9.0f, -5.0f),
                        new(-5.5f, -9.0f),
                        new(0.0f, -11.0f)
                    ],
                    0.95f,
                    200);


                AddFieldGuideDot(
                    visual,
                    0.0f,
                    -0.5f,
                    3.0f,
                    true);


                AddFieldGuideLine(
                    visual,
                    0.0f,
                    2.5f,
                    0.0f,
                    8.5f,
                    1.15f);

                AddFieldGuideLine(
                    visual,
                    0.0f,
                    6.0f,
                    -5.0f,
                    11.0f,
                    0.90f);

                AddFieldGuideLine(
                    visual,
                    0.0f,
                    6.0f,
                    5.0f,
                    11.0f,
                    0.90f);

                AddFieldGuideLine(
                    visual,
                    -2.0f,
                    7.0f,
                    -8.0f,
                    9.5f,
                    0.75f,
                    190);

                AddFieldGuideLine(
                    visual,
                    2.0f,
                    7.0f,
                    8.0f,
                    9.5f,
                    0.75f,
                    190);
            });
    }


    // =========================================================================
    // STRATUM
    //
    // Corrected FIELD GUIDE interpretation:
    //
    // low
    // horizontal
    // layered
    // surface-hugging
    //
    // No upright stalk.
    // =========================================================================

    private ContainerVisual CreateStratumGlyph()
    {
        return CreateFieldGuideCatalogueGlyph(
            visual =>
            {
                AddFieldGuidePolyline(
                    visual,
                    [
                        new(-12.0f, 5.0f),
                        new(-8.0f, 3.0f),
                        new(-3.0f, 4.0f),
                        new(2.0f, 2.5f),
                        new(7.0f, 3.5f),
                        new(12.0f, 2.0f)
                    ],
                    1.25f,
                    240);

                AddFieldGuidePolyline(
                    visual,
                    [
                        new(-11.0f, 7.5f),
                        new(-6.0f, 6.0f),
                        new(-1.0f, 7.0f),
                        new(4.0f, 5.5f),
                        new(10.0f, 6.0f)
                    ],
                    1.00f,
                    215);

                AddFieldGuidePolyline(
                    visual,
                    [
                        new(-9.0f, 9.5f),
                        new(-3.0f, 8.5f),
                        new(3.0f, 9.0f),
                        new(9.0f, 8.0f)
                    ],
                    0.80f,
                    190);


                AddFieldGuideAccentLine(
                    visual,
                    -7.0f,
                    3.5f,
                    -6.0f,
                    6.0f);

                AddFieldGuideAccentLine(
                    visual,
                    -1.0f,
                    3.5f,
                    0.0f,
                    6.5f);

                AddFieldGuideAccentLine(
                    visual,
                    6.0f,
                    3.2f,
                    5.0f,
                    5.8f);
            });
    }


    // =========================================================================
    // TUBUS
    //
    // Cluster of segmented upright tubes with collars and sparse side nodes.
    // =========================================================================

    private ContainerVisual CreateTubusGlyph()
    {
        return CreateFieldGuideCatalogueGlyph(
            visual =>
            {
                // Four unequal tubes.

                AddFieldGuideLine(
                    visual,
                    -8.0f,
                    10.0f,
                    -8.0f,
                    -4.0f,
                    1.25f);

                AddFieldGuideLine(
                    visual,
                    -3.0f,
                    10.0f,
                    -3.0f,
                    -11.0f,
                    1.35f,
                    245);

                AddFieldGuideLine(
                    visual,
                    3.0f,
                    10.0f,
                    3.0f,
                    -7.0f,
                    1.30f);

                AddFieldGuideLine(
                    visual,
                    8.0f,
                    10.0f,
                    8.0f,
                    -1.0f,
                    1.20f);


                // Pale segmentation collars.

                AddFieldGuideAccentLine(
                    visual,
                    -10.0f,
                    2.0f,
                    -6.0f,
                    2.0f);

                AddFieldGuideAccentLine(
                    visual,
                    -5.2f,
                    4.0f,
                    -0.8f,
                    4.0f);

                AddFieldGuideAccentLine(
                    visual,
                    -5.2f,
                    -2.0f,
                    -0.8f,
                    -2.0f);

                AddFieldGuideAccentLine(
                    visual,
                    -5.2f,
                    -7.0f,
                    -0.8f,
                    -7.0f);

                AddFieldGuideAccentLine(
                    visual,
                    0.8f,
                    2.0f,
                    5.2f,
                    2.0f);

                AddFieldGuideAccentLine(
                    visual,
                    0.8f,
                    -3.0f,
                    5.2f,
                    -3.0f);

                AddFieldGuideAccentLine(
                    visual,
                    6.0f,
                    5.0f,
                    10.0f,
                    5.0f);


                // Sparse protruding nodules.

                AddFieldGuideDot(
                    visual,
                    -5.0f,
                    -5.0f,
                    1.0f,
                    true);

                AddFieldGuideDot(
                    visual,
                    5.0f,
                    0.0f,
                    1.0f,
                    true);

                AddFieldGuideDot(
                    visual,
                    10.0f,
                    3.0f,
                    0.9f,
                    true);
            });
    }


    // =========================================================================
    // TUSSOCK
    //
    // Dense tuft of narrow blades with thicker segmented lower growth.
    // =========================================================================

    private ContainerVisual CreateTussockGlyph()
    {
        return CreateFieldGuideCatalogueGlyph(
            visual =>
            {
                AddFieldGuideLine(
                    visual,
                    -7.0f,
                    10.0f,
                    -10.0f,
                    -4.0f,
                    0.95f);

                AddFieldGuideLine(
                    visual,
                    -5.0f,
                    10.0f,
                    -5.5f,
                    -9.0f,
                    1.0f);

                AddFieldGuideLine(
                    visual,
                    -2.0f,
                    10.0f,
                    -1.0f,
                    -11.0f,
                    1.05f);

                AddFieldGuideLine(
                    visual,
                    1.0f,
                    10.0f,
                    2.0f,
                    -9.0f,
                    1.0f);

                AddFieldGuideLine(
                    visual,
                    4.0f,
                    10.0f,
                    6.0f,
                    -7.0f,
                    0.95f);

                AddFieldGuideLine(
                    visual,
                    7.0f,
                    10.0f,
                    10.0f,
                    -2.0f,
                    0.90f);


                // Forked / divided tips.

                AddFieldGuideLine(
                    visual,
                    -5.5f,
                    -9.0f,
                    -8.0f,
                    -11.0f,
                    0.70f,
                    200);

                AddFieldGuideLine(
                    visual,
                    -5.5f,
                    -9.0f,
                    -3.5f,
                    -12.0f,
                    0.70f,
                    200);

                AddFieldGuideLine(
                    visual,
                    2.0f,
                    -9.0f,
                    0.0f,
                    -11.5f,
                    0.70f,
                    200);

                AddFieldGuideLine(
                    visual,
                    2.0f,
                    -9.0f,
                    4.5f,
                    -11.0f,
                    0.70f,
                    200);


                // Segmented lower growth.

                AddFieldGuideAccentLine(
                    visual,
                    -7.0f,
                    5.0f,
                    7.0f,
                    5.0f);

                AddFieldGuideAccentLine(
                    visual,
                    -6.0f,
                    8.0f,
                    6.0f,
                    8.0f);
            });
    }


    // =========================================================================
    // RADICOIDA
    //
    // Mangrove-like aerial roots -> twisting trunk -> broad upper platform.
    // =========================================================================

    private ContainerVisual CreateRadicoidaGlyph()
    {
        return CreateFieldGuideCatalogueGlyph(
            visual =>
            {
                // Aerial roots.

                AddFieldGuideLine(
                    visual,
                    -1.5f,
                    3.0f,
                    -11.0f,
                    11.0f,
                    1.05f);

                AddFieldGuideLine(
                    visual,
                    -1.0f,
                    4.0f,
                    -5.0f,
                    12.0f,
                    1.10f);

                AddFieldGuideLine(
                    visual,
                    1.0f,
                    4.0f,
                    5.0f,
                    12.0f,
                    1.10f);

                AddFieldGuideLine(
                    visual,
                    1.5f,
                    3.0f,
                    11.0f,
                    11.0f,
                    1.05f);


                // Twisting central trunk.

                AddFieldGuidePolyline(
                    visual,
                    [
                        new(-1.5f, 4.0f),
                        new(1.5f, 0.0f),
                        new(-1.0f, -4.0f),
                        new(1.0f, -8.0f)
                    ],
                    1.35f,
                    245);

                AddFieldGuidePolyline(
                    visual,
                    [
                        new(1.5f, 4.0f),
                        new(-1.0f, 0.0f),
                        new(1.5f, -4.0f),
                        new(-1.0f, -8.0f)
                    ],
                    1.05f,
                    210);


                // Broad lily-pad-like platform.

                AddFieldGuidePolyline(
                    visual,
                    [
                        new(-10.0f, -8.0f),
                        new(-5.0f, -11.0f),
                        new(0.0f, -12.0f),
                        new(5.0f, -11.0f),
                        new(10.0f, -8.0f)
                    ],
                    1.20f,
                    240);

                AddFieldGuideLine(
                    visual,
                    -10.0f,
                    -8.0f,
                    10.0f,
                    -8.0f,
                    0.85f,
                    190);


                // Seed-pod suggestion.

                AddFieldGuideDot(
                    visual,
                    -4.0f,
                    -11.5f,
                    1.0f,
                    true);

                AddFieldGuideDot(
                    visual,
                    0.0f,
                    -12.5f,
                    1.0f,
                    true);

                AddFieldGuideDot(
                    visual,
                    4.0f,
                    -11.5f,
                    1.0f,
                    true);
            });
    }
}
