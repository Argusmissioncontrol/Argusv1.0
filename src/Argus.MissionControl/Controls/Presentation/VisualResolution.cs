using Argus.MissionControl.Models;

namespace Argus.MissionControl.Presentation;

/// <summary>
/// The complete visual decision produced from a VisualRequest.
///
/// A VisualResolution contains both the persistent operating state of the Eye
/// and any transient response that should be layered on top.
/// </summary>
public sealed record VisualResolution(
    EyeState State,
    VisualResponse Response)
{
    public static VisualResolution Default { get; } =
        new(
            EyeState.Ready,
            VisualResponse.None);
}