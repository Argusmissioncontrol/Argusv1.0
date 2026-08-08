namespace Argus.MissionControl.Presentation;

// -----------------------------------------------------------------------------
// Operation FIELD GUIDE
//
// VisualSymbol carries bounded semantic identity into Presentation.
//
// Core already owns confirmed biological truth.
// These values merely let the renderer select an appropriate visual glyph.
//
// Unknown / unsupported biological identity falls back to Biological.
// -----------------------------------------------------------------------------
public enum VisualSymbol
{
    None,

    Biological,

    BiologicalAleoida,
    BiologicalBacterium,
    BiologicalCactoida,
    BiologicalClypeus,
    BiologicalConcha,
    BiologicalElectricae,
    BiologicalFonticulua,
    BiologicalFrutexa,
    BiologicalFumerola,
    BiologicalFungoida,
    BiologicalOsseus,
    BiologicalRecepta,
    BiologicalStratum,
    BiologicalTubus,
    BiologicalTussock,
    BiologicalRadicoida
}