namespace Argus.MissionControl.Models;

/// <summary>
/// Visual presence states of the ARGUS Eye.
///
/// EyeState describes how ARGUS should present itself.
/// It does not describe commander activity, journal context,
/// speech-engine internals, or application health directly.
///
/// Other systems may request an EyeState.
/// EyeControl owns how that state is rendered.
/// </summary>
public enum EyeState
{
    /// <summary>
    /// ARGUS is unavailable or intentionally dormant.
    /// </summary>
    Offline,

    /// <summary>
    /// ARGUS is starting and has not reached operational readiness.
    /// </summary>
    Initializing,

    /// <summary>
    /// ARGUS is operational, calm, and present.
    /// This is the normal resting state.
    /// </summary>
    Ready,

    /// <summary>
    /// ARGUS is actively receiving commander input.
    /// </summary>
    Listening,

    /// <summary>
    /// ARGUS has detected something meaningful
    /// but has not yet begun responding.
    /// </summary>
    SignalDetected,

    /// <summary>
    /// ARGUS is actively communicating.
    /// </summary>
    Speaking,

    /// <summary>
    /// ARGUS requires the commander's immediate attention.
    /// This state should be used sparingly.
    /// </summary>
    Alert
}