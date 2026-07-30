// Placeholder.
//
// Introduced during Operation GHOST.
// Activated during Operation AWAKENING.
//
// Represents the visual state of the ARGUS Eye.
// This enum intentionally contains presentation state only.
// It does not describe commander state or AI behaviour.



namespace Argus.MissionControl.Models;

public enum EyeState
{
    Offline,
    Initializing,
    Ready,
    Listening,
    SignalDetected,
    Speaking,
    Alert
}