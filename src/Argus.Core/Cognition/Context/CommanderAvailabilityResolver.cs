using Argus.Core.Cognition.Context;

namespace Argus.Core.Cognition.Context;

// -----------------------------------------------------------------------------
// Operation COGNITION
//
// Resolves Commander availability from currently understood activity.
//
// This is not judgement.
// This does not decide whether ARGUS should communicate.
//
// It only provides contextual understanding consumed by judgement.
//
// Future revisions may incorporate richer situational evidence.
// -----------------------------------------------------------------------------

public sealed class CommanderAvailabilityResolver
{
    public CommanderAvailability Resolve(
        CommanderActivity activity)
    {
        return activity switch
        {
            CommanderActivity.BiologicalSampling =>
                CommanderAvailability.Limited,

            CommanderActivity.MaterialProspecting =>
                CommanderAvailability.Limited,

            CommanderActivity.Jumping =>
                CommanderAvailability.Available,

            CommanderActivity.InTransit =>
                CommanderAvailability.Available,

            CommanderActivity.Idle =>
                CommanderAvailability.Available,

            _ =>
                CommanderAvailability.Limited
        };
    }
}