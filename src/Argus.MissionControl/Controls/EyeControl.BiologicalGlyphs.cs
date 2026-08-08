using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Shapes;
using Argus.MissionControl.Presentation;

namespace Argus.MissionControl.Controls;

public partial class EyeControl
{
    // Operation FIELD GUIDE:
    //
    // Core has already established confirmed biological identity.
    //
    // This file owns only the visual vocabulary used to express that identity.
    //
    // One genus -> one compact instrument glyph.
    // Unknown genus -> generic biological sigil.
    //
    // No species prediction occurs here.

    private static bool IsBiologicalVisualSymbol(
        VisualSymbol symbol)
    {
        return symbol is
            VisualSymbol.Biological or
            VisualSymbol.BiologicalAleoida or
            VisualSymbol.BiologicalBacterium or
            VisualSymbol.BiologicalCactoida or
            VisualSymbol.BiologicalClypeus or
            VisualSymbol.BiologicalConcha or
            VisualSymbol.BiologicalElectricae or
            VisualSymbol.BiologicalFonticulua or
            VisualSymbol.BiologicalFrutexa or
            VisualSymbol.BiologicalFumerola or
            VisualSymbol.BiologicalFungoida or
            VisualSymbol.BiologicalOsseus or
            VisualSymbol.BiologicalRecepta or
            VisualSymbol.BiologicalStratum or
            VisualSymbol.BiologicalTubus or
            VisualSymbol.BiologicalTussock or
            VisualSymbol.BiologicalRadicoida;
    }


    private void ApplyBiologicalGlyphSymbol(
        VisualSymbol symbol)
    {
        if (!_semanticVisualsBuilt)
        {
            return;
        }


        _semanticBiologicalGlyph.Children.Clear();


        Geometry geometry =
            BiologicalGlyphGeometry(
                symbol);


        var glyph =
            new Path
            {
                Data =
                    geometry,

                Fill =
                    Brushes.Transparent,

                Stroke =
                    new SolidColorBrush(
                        Color.FromRgb(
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

                IsHitTestVisible =
                    false,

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
                            0.94
                    }
            };


        _semanticBiologicalGlyph.Children.Add(
            glyph);
    }


    private static Geometry BiologicalGlyphGeometry(
        VisualSymbol symbol)
    {
        string data =
            symbol switch
            {
                // Upright frond / stalk.
                VisualSymbol.BiologicalAleoida =>
                    "M 18,30 L 18,9 " +
                    "M 18,20 C 14,17 11,14 8,10 " +
                    "M 18,16 C 21,13 24,10 27,7 " +
                    "M 18,25 C 14,23 11,21 9,18",

                // Cell colony cluster.
                VisualSymbol.BiologicalBacterium =>
                    "M 6,18 C 6,14 9,12 12,13 " +
                    "C 16,14 17,18 14,22 " +
                    "C 11,25 7,23 6,18 Z " +
                    "M 19,9 C 22,7 26,9 26,12 " +
                    "C 26,15 23,17 20,15 " +
                    "C 17,14 17,11 19,9 Z " +
                    "M 21,24 C 23,21 28,21 30,24 " +
                    "C 31,27 28,30 25,29 " +
                    "C 22,29 20,27 21,24 Z",

                // Lobed succulent / cactus.
                VisualSymbol.BiologicalCactoida =>
                    "M 18,30 L 18,8 " +
                    "C 18,6 20,6 21,8 " +
                    "L 21,16 L 25,13 L 25,10 " +
                    "M 18,20 L 13,17 L 13,13 " +
                    "M 14,30 L 22,30",

                // Shield / disc.
                VisualSymbol.BiologicalClypeus =>
                    "M 18,7 " +
                    "C 25,7 29,12 28,18 " +
                    "C 27,24 23,27 18,30 " +
                    "C 13,27 9,24 8,18 " +
                    "C 7,12 11,7 18,7 Z " +
                    "M 18,11 L 18,26",

                // Shell / conch.
                VisualSymbol.BiologicalConcha =>
                    "M 7,22 " +
                    "C 8,12 16,7 24,10 " +
                    "C 31,13 31,22 25,27 " +
                    "C 20,31 12,29 9,24 " +
                    "M 13,22 " +
                    "C 13,17 17,14 21,15 " +
                    "C 25,16 26,21 23,24 " +
                    "C 20,27 16,26 15,23 " +
                    "M 18,21 C 18,19 20,18 22,19",

                // Charged branching frond.
                VisualSymbol.BiologicalElectricae =>
                    "M 18,30 L 18,20 " +
                    "L 12,16 L 16,15 L 11,10 " +
                    "M 18,20 L 24,15 L 21,14 L 27,8 " +
                    "M 18,21 L 16,12 L 19,13 L 18,6",

                // Bell / hood.
                VisualSymbol.BiologicalFonticulua =>
                    "M 10,25 " +
                    "C 10,19 11,12 18,8 " +
                    "C 25,12 26,19 26,25 " +
                    "M 10,25 C 14,28 22,28 26,25 " +
                    "M 14,24 L 14,29 " +
                    "M 22,24 L 22,29",

                // Branching shrub.
                VisualSymbol.BiologicalFrutexa =>
                    "M 18,30 L 18,18 " +
                    "M 18,24 L 11,18 L 8,14 " +
                    "M 18,22 L 25,16 L 28,12 " +
                    "M 18,18 L 14,12 L 13,8 " +
                    "M 18,19 L 22,12 L 23,8",

                // Vent and plume.
                VisualSymbol.BiologicalFumerola =>
                    "M 10,29 L 13,23 L 23,23 L 26,29 Z " +
                    "M 15,22 C 12,18 16,16 14,12 " +
                    "C 13,9 16,7 17,5 " +
                    "M 21,22 C 24,18 20,16 22,12 " +
                    "C 24,9 21,7 21,5",

                // Mushroom / spore cap.
                VisualSymbol.BiologicalFungoida =>
                    "M 8,17 " +
                    "C 10,10 14,7 18,7 " +
                    "C 23,7 27,10 29,17 " +
                    "C 23,19 14,19 8,17 Z " +
                    "M 16,18 L 15,29 " +
                    "M 20,18 L 21,29 " +
                    "M 14,29 L 22,29",

                // Skeletal / coral branches.
                VisualSymbol.BiologicalOsseus =>
                    "M 18,30 L 18,20 " +
                    "M 18,22 L 12,17 L 10,11 " +
                    "M 12,17 L 7,15 " +
                    "M 18,19 L 24,14 L 27,8 " +
                    "M 24,14 L 30,13 " +
                    "M 18,16 L 17,10 L 19,6",

                // Open cup.
                VisualSymbol.BiologicalRecepta =>
                    "M 9,11 " +
                    "C 10,22 13,27 18,28 " +
                    "C 23,27 26,22 27,11 " +
                    "M 9,11 C 14,14 22,14 27,11 " +
                    "M 18,28 L 18,31",

                // Layered plates.
                VisualSymbol.BiologicalStratum =>
                    "M 7,12 C 13,9 23,9 29,12 " +
                    "M 9,17 C 14,14 22,14 27,17 " +
                    "M 10,22 C 15,20 21,20 26,22 " +
                    "M 12,27 C 16,25 20,25 24,27",

                // Rising tubes.
                VisualSymbol.BiologicalTubus =>
                    "M 10,29 L 10,15 " +
                    "C 10,12 14,12 14,15 L 14,29 " +
                    "M 17,29 L 17,9 " +
                    "C 17,6 21,6 21,9 L 21,29 " +
                    "M 24,29 L 24,18 " +
                    "C 24,15 28,15 28,18 L 28,29",

                // Grass tuft.
                VisualSymbol.BiologicalTussock =>
                    "M 18,30 C 17,23 15,16 10,9 " +
                    "M 18,30 C 18,21 18,14 18,6 " +
                    "M 18,30 C 20,21 23,15 28,9 " +
                    "M 18,30 C 14,23 11,19 7,17 " +
                    "M 18,30 C 22,24 26,20 30,18",

                // Root / tree system.
                VisualSymbol.BiologicalRadicoida =>
                    "M 18,7 L 18,20 " +
                    "M 18,13 L 12,10 " +
                    "M 18,15 L 24,11 " +
                    "M 18,20 L 13,25 L 9,29 " +
                    "M 18,20 L 18,30 " +
                    "M 18,20 L 23,25 L 28,29 " +
                    "M 15,23 L 11,22 " +
                    "M 22,24 L 26,22",

                // Generic confirmed biological life.
                _ =>
                    "M 17,29 " +
                    "C 17,24 17,19 17,12 " +
                    "M 17,21 " +
                    "C 13,15 8,11 5,13 " +
                    "C 6,18 10,21 17,21 " +
                    "M 17,17 " +
                    "C 20,11 25,8 29,11 " +
                    "C 28,16 24,19 17,19"
            };


        return Geometry.Parse(
            data);
    }
}