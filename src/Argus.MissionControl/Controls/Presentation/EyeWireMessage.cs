namespace Argus.MissionControl.Presentation;

// =============================================================================
// OPERATION NEW EYES - PRESENTATION WIRE
//
// Renderer process protocol.
//
// This contract carries already-established presentation meaning from
// Mission Control to the external Composition Eye.
//
// It does not carry raw Elite telemetry.
// It does not establish State.
// It does not perform Context, Judgement, or Expression.
// =============================================================================

public enum EyeWireCommand
{
    VisualRequest,
    RetainedBiologicalProgress,
    Visibility,
    Bounds,
    Shutdown
}


public sealed class EyeWireMessage
{
    public EyeWireCommand Command { get; set; }


    public VisualIntent Intent { get; set; } =
        VisualIntent.None;


    public VisualImportance Importance { get; set; } =
        VisualImportance.Low;


    public double Progress { get; set; }


    // Presentation meaning only.
    //
    // For RetainedBiologicalProgress this means ARGUS still has retained
    // unfinished progress, but its physical sampling process has not been
    // recently reconfirmed.
    //
    // It does NOT mean the sampler is empty.
    public bool Dormant { get; set; }


    public VisualSymbol Symbol { get; set; } =
        VisualSymbol.None;


    public bool Visible { get; set; } =
        true;


    public int X { get; set; }

    public int Y { get; set; }


    public int Width { get; set; } =
        316;

    public int Height { get; set; } =
        316;
}