namespace Argus.MissionControl.Presentation;

// -----------------------------------------------------------------------------
// Operation SEMANTICS
//
// VisualResponseKind describes a temporary visual reaction.
//
// Unlike EyeState, a response does not replace the Eye's persistent operating
// mode. It briefly modifies that mode, then allows the Eye to return home.
//
// Examples:
// - Ready + AcknowledgementPulse
// - Listening + ProgressUpdate
// - Speaking + WarningPulse
//
// This type deliberately contains no gameplay-specific concepts and no
// knowledge of XAML, storyboards, rings, bloom, or animation timing.
// -----------------------------------------------------------------------------
public enum VisualResponseKind
{
    None,

    /// <summary>
    /// Brief recognition of a minor but meaningful event.
    /// </summary>
    AcknowledgementPulse,

    /// <summary>
    /// Communicates accumulated progress in an ongoing activity.
    /// </summary>
    ProgressUpdate,

    /// <summary>
    /// Communicates successful completion of an activity.
    /// </summary>
    CompletionPulse,

    /// <summary>
    /// Strong response requiring elevated commander attention.
    /// </summary>
    WarningPulse,

    /// <summary>
    /// Maximum-intensity response reserved for critical situations.
    /// </summary>
    CriticalSurge
}