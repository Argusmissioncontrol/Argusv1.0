using Argus.Core.Cognition.Concepts;

namespace Argus.Core.Cognition.Context;

public sealed class ContextResolver
{
    public ContextResolution Resolve(
        CommanderState previousState,
        IReadOnlyList<Observation> observations,
        CommanderState currentState)
    {
        ArgumentNullException.ThrowIfNull(
            previousState);

        ArgumentNullException.ThrowIfNull(
            observations);

        ArgumentNullException.ThrowIfNull(
            currentState);

        bool embarkObserved = false;

        foreach (Observation observation in observations)
        {
            if (observation.EventName.Equals(
                    "Embark",
                    StringComparison.Ordinal))
            {
                embarkObserved = true;
                break;
            }
        }

        if (previousState.Status ==
                CommanderStatus.OnFoot &&
            embarkObserved &&
            currentState.Status ==
                CommanderStatus.InShip)
        {
            return new ContextResolution(
                SituationType.ReturnedToShip);
        }

        return new ContextResolution(
            null);
    }
}