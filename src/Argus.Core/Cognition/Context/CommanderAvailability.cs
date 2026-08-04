namespace Argus.Core.Cognition.Context;

// -----------------------------------------------------------------------------
// Operation COGNITION
//
// Represents ARGUS's understanding of whether the Commander is currently
// available for non-critical communication.
//
// This is not a judgement result.
// This is contextual understanding consumed by Judgement.
//
// Values describe communication availability, not Commander skill,
// attention ability, or importance of the current activity.
//
// Future revisions may derive this from richer situational awareness.
// -----------------------------------------------------------------------------

public enum CommanderAvailability
{
    Unavailable,

    Limited,

    Available
}