using System.Numerics;
using Argus.MissionControl.Presentation;
using Microsoft.UI.Composition;

namespace Argus_EyePrototype.Rendering;

// =============================================================================
// OPERATION FIELD GUIDE - COMPOSITION PARITY PROOF
//
// This is deliberately a bounded switching proof.
//
// Proven vocabulary in this pass:
//
//     Bacterium
//     Aleoida
//     generic Biological fallback
//
// The semantic identity is already established upstream.
//
// This renderer only selects how that identity is presented.
// =============================================================================

public sealed partial class CompositionEyeRenderer
{
    private ContainerVisual _bacteriumGlyph =
        null!;

    private ContainerVisual _aleoidaGlyph =
        null!;

    private ContainerVisual _cactoidaGlyph =
        null!;

    private ContainerVisual _clypeusGlyph =
        null!;

    private ContainerVisual _electricaeGlyph =
        null!;

    private ContainerVisual _fonticuluaGlyph =
        null!;

    private ContainerVisual _genericBiologicalGlyph =
        null!;


    private void BuildFieldGuideProofGlyphs()
    {
        // Preserve the already accepted Bacterium visual.

        _bacteriumGlyph =
            _biologicalGlyph;


        _bacteriumGlyph.CenterPoint =
            new Vector3(
                Centre,
                Centre,
                0.0f);


        _aleoidaGlyph =
            CreateAleoidaProofGlyph();


        _cactoidaGlyph =
            CreateCactoidaGlyph();


        _clypeusGlyph =
            CreateClypeusGlyph();


        _electricaeGlyph =
            CreateElectricaeGlyph();


        _fonticuluaGlyph =
            CreateFonticuluaGlyph();

        BuildFieldGuideCatalogueGlyphs();


        _genericBiologicalGlyph =
            CreateGenericBiologicalProofGlyph();


        _root.Children.InsertAtTop(
            _aleoidaGlyph);


        _root.Children.InsertAtTop(
            _cactoidaGlyph);


        _root.Children.InsertAtTop(
            _clypeusGlyph);


        _root.Children.InsertAtTop(
            _electricaeGlyph);


        _root.Children.InsertAtTop(
            _fonticuluaGlyph);


        _root.Children.InsertAtTop(
            _genericBiologicalGlyph);


        SelectBiologicalGlyph(
            VisualSymbol.BiologicalBacterium);
    }


    private ContainerVisual CreateAleoidaProofGlyph()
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


        // FIELD GUIDE Aleoida:
        //
        // upright stalk with asymmetric frond branches.
        //
        // This deliberately preserves the old glyph's visual idea without
        // importing WPF geometry machinery.

        AddLine(
            visual,
            new Vector2(
                Centre,
                Centre + 12.0f),
            new Vector2(
                Centre,
                Centre - 10.0f),
            1.15f,
            C(
                245,
                133,
                255,
                190));


        AddLine(
            visual,
            new Vector2(
                Centre,
                Centre + 2.0f),
            new Vector2(
                Centre - 5.0f,
                Centre - 3.0f),
            1.05f,
            C(
                225,
                126,
                255,
                190));


        AddLine(
            visual,
            new Vector2(
                Centre - 5.0f,
                Centre - 3.0f),
            new Vector2(
                Centre - 10.0f,
                Centre - 8.0f),
            0.90f,
            C(
                190,
                100,
                255,
                175));


        AddLine(
            visual,
            new Vector2(
                Centre,
                Centre - 2.0f),
            new Vector2(
                Centre + 5.0f,
                Centre - 7.0f),
            1.05f,
            C(
                225,
                126,
                255,
                190));


        AddLine(
            visual,
            new Vector2(
                Centre + 5.0f,
                Centre - 7.0f),
            new Vector2(
                Centre + 9.0f,
                Centre - 11.0f),
            0.90f,
            C(
                190,
                100,
                255,
                175));


        AddLine(
            visual,
            new Vector2(
                Centre,
                Centre + 7.0f),
            new Vector2(
                Centre - 8.0f,
                Centre + 1.0f),
            0.90f,
            C(
                190,
                100,
                255,
                175));


        AddFilledDotAt(
            visual,
            Centre,
            Centre - 10.5f,
            1.45f,
            C(
                235,
                220,
                255,
                236));


        root.Children.InsertAtTop(
            visual);


        root.Opacity =
            0.0f;


        return root;
    }


    private ContainerVisual CreateCactoidaGlyph()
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


        // Cactoida:
        //
        // Compact upright succulent with asymmetric lobes.
        //
        // Semantic identity comes from ARGUS State.
        // This is presentation only.

        AddLine(
            visual,
            new Vector2(
                Centre,
                Centre + 11.0f),
            new Vector2(
                Centre,
                Centre - 9.0f),
            1.20f,
            C(
                245,
                126,
                255,
                190));


        // Right lobe.

        AddLine(
            visual,
            new Vector2(
                Centre,
                Centre - 1.0f),
            new Vector2(
                Centre + 6.0f,
                Centre - 5.0f),
            1.05f,
            C(
                225,
                110,
                255,
                184));


        AddLine(
            visual,
            new Vector2(
                Centre + 6.0f,
                Centre - 5.0f),
            new Vector2(
                Centre + 6.0f,
                Centre - 9.0f),
            1.05f,
            C(
                225,
                110,
                255,
                184));


        // Left lobe.

        AddLine(
            visual,
            new Vector2(
                Centre,
                Centre + 4.0f),
            new Vector2(
                Centre - 6.0f,
                Centre + 1.0f),
            1.05f,
            C(
                215,
                100,
                255,
                176));


        AddLine(
            visual,
            new Vector2(
                Centre - 6.0f,
                Centre + 1.0f),
            new Vector2(
                Centre - 6.0f,
                Centre - 4.0f),
            1.05f,
            C(
                215,
                100,
                255,
                176));


        // Grounding foot.

        AddLine(
            visual,
            new Vector2(
                Centre - 4.5f,
                Centre + 11.0f),
            new Vector2(
                Centre + 4.5f,
                Centre + 11.0f),
            1.10f,
            C(
                235,
                126,
                255,
                190));


        root.Children.InsertAtTop(
            visual);


        root.Opacity =
            0.0f;


        return root;
    }


    private ContainerVisual CreateClypeusGlyph()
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


        // Clypeus:
        //
        // Reference-driven redesign.
        //
        // NOT a shield.
        //
        // Dominant visual fingerprint:
        //
        //     thick asymmetric half-shell
        //     open cavity
        //     smaller organic lobes inside
        //
        // The open right side is intentional.

        Vector2[] outerShell =
        [
            new(
                Centre + 6.5f,
                Centre - 10.0f),

            new(
                Centre + 1.0f,
                Centre - 12.0f),

            new(
                Centre - 5.0f,
                Centre - 9.0f),

            new(
                Centre - 9.0f,
                Centre - 3.0f),

            new(
                Centre - 10.0f,
                Centre + 4.0f),

            new(
                Centre - 7.0f,
                Centre + 9.0f),

            new(
                Centre - 2.0f,
                Centre + 11.0f),

            new(
                Centre + 5.5f,
                Centre + 7.0f)
        ];


        for (
            int index = 0;
            index < outerShell.Length - 1;
            index++)
        {
            AddLine(
                visual,
                outerShell[index],
                outerShell[index + 1],
                1.35f,
                C(
                    245,
                    126,
                    255,
                    190));
        }


        // Inner shell lip.
        //
        // This reinforces the cupped cavity without closing the silhouette.

        Vector2[] innerLip =
        [
            new(
                Centre + 3.0f,
                Centre - 7.0f),

            new(
                Centre - 2.0f,
                Centre - 8.0f),

            new(
                Centre - 6.0f,
                Centre - 3.0f),

            new(
                Centre - 6.0f,
                Centre + 3.0f),

            new(
                Centre - 3.0f,
                Centre + 6.5f)
        ];


        for (
            int index = 0;
            index < innerLip.Length - 1;
            index++)
        {
            AddLine(
                visual,
                innerLip[index],
                innerLip[index + 1],
                0.85f,
                C(
                    185,
                    92,
                    242,
                    175));
        }


        // Interior organic lobes.

        AddLine(
            visual,
            new Vector2(
                Centre - 2.5f,
                Centre + 4.5f),
            new Vector2(
                Centre + 2.0f,
                Centre - 1.0f),
            1.05f,
            C(
                225,
                119,
                255,
                190));


        AddLine(
            visual,
            new Vector2(
                Centre + 2.0f,
                Centre - 1.0f),
            new Vector2(
                Centre + 5.0f,
                Centre + 3.0f),
            1.05f,
            C(
                225,
                119,
                255,
                190));


        AddLine(
            visual,
            new Vector2(
                Centre - 1.0f,
                Centre + 5.0f),
            new Vector2(
                Centre + 3.5f,
                Centre + 7.0f),
            0.90f,
            C(
                190,
                102,
                246,
                180));


        root.Children.InsertAtTop(
            visual);


        root.Opacity =
            0.0f;


        return root;
    }


    private ContainerVisual CreateElectricaeGlyph()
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


        // Electricae:
        //
        // Reference fingerprint:
        //
        //     upright trunk
        //     antler / coral branching
        //     electrically active fringe
        //
        // We avoid drawing every luminous filament at this scale.
        // A few short edge accents imply the charged surface.

        AddLine(
            visual,
            new Vector2(
                Centre,
                Centre + 11.0f),
            new Vector2(
                Centre,
                Centre - 5.0f),
            1.30f,
            C(
                245,
                126,
                255,
                190));


        // Left upper branch.

        AddLine(
            visual,
            new Vector2(
                Centre,
                Centre - 2.0f),
            new Vector2(
                Centre - 6.0f,
                Centre - 6.0f),
            1.15f,
            C(
                235,
                126,
                255,
                190));


        AddLine(
            visual,
            new Vector2(
                Centre - 6.0f,
                Centre - 6.0f),
            new Vector2(
                Centre - 10.0f,
                Centre - 10.0f),
            1.00f,
            C(
                215,
                112,
                255,
                184));


        // Right upper branch.

        AddLine(
            visual,
            new Vector2(
                Centre,
                Centre - 4.0f),
            new Vector2(
                Centre + 6.0f,
                Centre - 7.0f),
            1.15f,
            C(
                235,
                126,
                255,
                190));


        AddLine(
            visual,
            new Vector2(
                Centre + 6.0f,
                Centre - 7.0f),
            new Vector2(
                Centre + 10.0f,
                Centre - 11.0f),
            1.00f,
            C(
                215,
                112,
                255,
                184));


        // Tall central crown.

        AddLine(
            visual,
            new Vector2(
                Centre,
                Centre - 5.0f),
            new Vector2(
                Centre + 1.5f,
                Centre - 12.0f),
            1.10f,
            C(
                238,
                135,
                255,
                196));


        // Lower fan branch.

        AddLine(
            visual,
            new Vector2(
                Centre,
                Centre + 3.0f),
            new Vector2(
                Centre - 7.0f,
                Centre + 0.5f),
            1.00f,
            C(
                215,
                112,
                255,
                184));


        // Charged fringe accents.

        AddLine(
            visual,
            new Vector2(
                Centre - 4.5f,
                Centre - 5.0f),
            new Vector2(
                Centre - 6.0f,
                Centre - 2.8f),
            0.75f,
            C(
                220,
                190,
                255,
                235));


        AddLine(
            visual,
            new Vector2(
                Centre - 7.0f,
                Centre - 7.0f),
            new Vector2(
                Centre - 8.5f,
                Centre - 5.0f),
            0.75f,
            C(
                220,
                190,
                255,
                235));


        AddLine(
            visual,
            new Vector2(
                Centre + 5.0f,
                Centre - 6.5f),
            new Vector2(
                Centre + 6.5f,
                Centre - 4.3f),
            0.75f,
            C(
                220,
                190,
                255,
                235));


        AddLine(
            visual,
            new Vector2(
                Centre + 0.7f,
                Centre - 8.5f),
            new Vector2(
                Centre + 3.0f,
                Centre - 8.0f),
            0.75f,
            C(
                220,
                190,
                255,
                235));


        root.Children.InsertAtTop(
            visual);


        root.Opacity =
            0.0f;


        return root;
    }


    private ContainerVisual CreateFonticuluaGlyph()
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


        // Fonticulua:
        //
        // Reference fingerprint:
        //
        //     giant fungal growth
        //     rooted / twisted stalk
        //     broad flared shelf or fan
        //     occasional secondary cap
        //
        // Keep it asymmetrical so it does not collapse into a terrestrial
        // mushroom emoji.

        // Twisted stalk.

        AddLine(
            visual,
            new Vector2(
                Centre - 2.0f,
                Centre + 11.0f),
            new Vector2(
                Centre - 1.0f,
                Centre + 4.0f),
            1.25f,
            C(
                240,
                126,
                255,
                190));


        AddLine(
            visual,
            new Vector2(
                Centre - 1.0f,
                Centre + 4.0f),
            new Vector2(
                Centre + 1.5f,
                Centre - 2.0f),
            1.20f,
            C(
                235,
                122,
                255,
                188));


        // Dominant flared fungal shelf.

        AddLine(
            visual,
            new Vector2(
                Centre + 1.5f,
                Centre - 2.0f),
            new Vector2(
                Centre + 5.0f,
                Centre - 8.0f),
            1.05f,
            C(
                225,
                115,
                255,
                185));


        AddLine(
            visual,
            new Vector2(
                Centre + 5.0f,
                Centre - 8.0f),
            new Vector2(
                Centre + 11.0f,
                Centre - 6.0f),
            1.15f,
            C(
                245,
                132,
                255,
                194));


        AddLine(
            visual,
            new Vector2(
                Centre + 11.0f,
                Centre - 6.0f),
            new Vector2(
                Centre + 5.0f,
                Centre - 3.0f),
            1.05f,
            C(
                225,
                115,
                255,
                185));


        AddLine(
            visual,
            new Vector2(
                Centre + 5.0f,
                Centre - 3.0f),
            new Vector2(
                Centre + 1.5f,
                Centre - 2.0f),
            0.90f,
            C(
                195,
                100,
                245,
                178));


        // Smaller secondary shelf.

        AddLine(
            visual,
            new Vector2(
                Centre - 0.5f,
                Centre + 2.5f),
            new Vector2(
                Centre - 6.0f,
                Centre - 1.0f),
            0.95f,
            C(
                215,
                108,
                255,
                182));


        AddLine(
            visual,
            new Vector2(
                Centre - 6.0f,
                Centre - 1.0f),
            new Vector2(
                Centre - 9.0f,
                Centre + 1.0f),
            0.95f,
            C(
                215,
                108,
                255,
                182));


        AddLine(
            visual,
            new Vector2(
                Centre - 9.0f,
                Centre + 1.0f),
            new Vector2(
                Centre - 2.0f,
                Centre + 4.0f),
            0.85f,
            C(
                190,
                96,
                245,
                176));


        // Root foot.

        AddLine(
            visual,
            new Vector2(
                Centre - 5.0f,
                Centre + 11.0f),
            new Vector2(
                Centre + 3.5f,
                Centre + 11.0f),
            1.05f,
            C(
                225,
                118,
                255,
                186));


        root.Children.InsertAtTop(
            visual);


        root.Opacity =
            0.0f;


        return root;
    }

    private ContainerVisual CreateGenericBiologicalProofGlyph()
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


        // Generic biological sigil.
        //
        // Deliberately does NOT resemble a known genus strongly enough to
        // imply identity that ARGUS does not actually know.

        AddLine(
            visual,
            new Vector2(
                Centre,
                Centre + 10.0f),
            new Vector2(
                Centre,
                Centre - 8.0f),
            1.10f,
            C(
                235,
                126,
                255,
                190));


        AddLine(
            visual,
            new Vector2(
                Centre,
                Centre + 1.0f),
            new Vector2(
                Centre - 7.0f,
                Centre - 4.0f),
            1.0f,
            C(
                215,
                115,
                255,
                184));


        AddLine(
            visual,
            new Vector2(
                Centre,
                Centre - 2.0f),
            new Vector2(
                Centre + 7.0f,
                Centre - 6.0f),
            1.0f,
            C(
                215,
                115,
                255,
                184));


        AddFilledDotAt(
            visual,
            Centre,
            Centre - 9.0f,
            1.8f,
            C(
                235,
                220,
                255,
                236));


        root.Children.InsertAtTop(
            visual);


        root.Opacity =
            0.0f;


        return root;
    }


    private void SelectBiologicalGlyph(
        VisualSymbol symbol)
    {
        HideFieldGuideGlyph(
            _bacteriumGlyph);

        HideFieldGuideGlyph(
            _aleoidaGlyph);

        HideFieldGuideGlyph(
            _cactoidaGlyph);

        HideFieldGuideGlyph(
            _clypeusGlyph);

        HideFieldGuideGlyph(
            _electricaeGlyph);

        HideFieldGuideGlyph(
            _fonticuluaGlyph);
        HideFieldGuideCatalogueGlyphs();


        HideFieldGuideGlyph(
            _genericBiologicalGlyph);


        _biologicalGlyph =
            symbol switch
            {
                VisualSymbol.BiologicalBacterium =>
                    _bacteriumGlyph,

                VisualSymbol.BiologicalAleoida =>
                    _aleoidaGlyph,

                VisualSymbol.BiologicalCactoida =>
                    _cactoidaGlyph,

                VisualSymbol.BiologicalClypeus =>
                    _clypeusGlyph,

                VisualSymbol.BiologicalElectricae =>
                    _electricaeGlyph,

                VisualSymbol.BiologicalFonticulua =>
                    _fonticuluaGlyph,

                _ =>
                    ResolveFieldGuideCatalogueGlyph(symbol)
            };


        _biologicalGlyph.CenterPoint =
            new Vector3(
                Centre,
                Centre,
                0.0f);


        _biologicalGlyph.Scale =
            Vector3.One;
    }


    private static void HideFieldGuideGlyph(
        ContainerVisual glyph)
    {
        glyph.StopAnimation(
            "Opacity");


        glyph.StopAnimation(
            "Scale");


        glyph.Opacity =
            0.0f;


        glyph.Scale =
            Vector3.One;
    }
}
