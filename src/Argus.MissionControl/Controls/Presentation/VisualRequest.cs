namespace Argus.MissionControl.Presentation;
public sealed record VisualRequest
(
    VisualIntent Intent,
    VisualImportance Importance,
    double Progress = 0.0,
    VisualSymbol Symbol = VisualSymbol.None
);