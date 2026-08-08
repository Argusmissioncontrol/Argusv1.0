namespace Argus.MissionControl.Presentation;

// -----------------------------------------------------------------------------
// Operation SEMANTICS
//
// VisualResponse is the renderer-facing description of a temporary reaction.
//
// It carries meaning and intensity, but deliberately avoids prescribing how
// that meaning must be rendered. EyeControl will eventually decide whether a
// response uses ring emphasis, bloom, hue, motion, or another visual technique.
//
// Progress is normalized from 0.0 to 1.0 when relevant.
// Validation and clamping will be handled by the resolver.
// -----------------------------------------------------------------------------
public sealed record VisualResponse(
    VisualResponseKind Kind,
    VisualImportance Importance,
    double Progress = 0.0,
    VisualSymbol Symbol = VisualSymbol.None)
{
    public static VisualResponse None { get; } =
        new(
            VisualResponseKind.None,
            VisualImportance.Low);
}