using Argus.Core.Cognition.Concepts;

namespace Argus.Core.Cognition.Context;

/// <summary>
/// Session-scoped contextual understanding of the Commander's current
/// continuing objective.
///
/// This does not grant operational authority and does not describe current
/// Activity.
///
/// Persistence beyond the current ARGUS process is deliberately not owned here.
/// </summary>
public sealed record CommanderObjectiveContext(
    CommanderObjective Objective)
{
    public static CommanderObjectiveContext Unknown { get; } =
        new(
            CommanderObjective.Unknown);
}
