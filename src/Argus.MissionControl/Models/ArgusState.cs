// Placeholder.
//
// Introduced during Operation GHOST.
// Reserved for Operation AWAKENING.
//
// This enum currently groups boot/runtime concepts.
// It will likely be split into BootState and EyeState
// once the Eye Engine is implemented.

namespace Argus.MissionControl.Models;

public enum ArgusState
{
    Listening,
    SignalDetected,
    Initializing,
    Ready,
    Speaking,
    Alert
}