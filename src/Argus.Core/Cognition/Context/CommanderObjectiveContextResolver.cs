using Argus.Core.Cognition.Concepts;

namespace Argus.Core.Cognition.Context;

/// <summary>
/// Owns the current process-local continuing Commander objective.
///
/// Explicit objective evidence may establish or replace the current objective.
///
/// Clearing is a separate operation.
///
/// Unknown may not be passed through Establish because lack of understanding
/// must not silently erase previously established Commander context.
/// </summary>
public sealed class CommanderObjectiveContextResolver
{
    public CommanderObjectiveContext Current { get; private set; } =
        CommanderObjectiveContext.Unknown;


    public CommanderObjectiveContext Establish(
        CommanderObjective objective)
    {
        if (objective == CommanderObjective.Unknown)
        {
            throw new ArgumentOutOfRangeException(
                nameof(objective),
                objective,
                "Unknown cannot establish or clear a Commander objective.");
        }


        Current =
            new CommanderObjectiveContext(
                objective);

        return Current;
    }


    public CommanderObjectiveContext Clear()
    {
        Current =
            CommanderObjectiveContext.Unknown;

        return Current;
    }
}
