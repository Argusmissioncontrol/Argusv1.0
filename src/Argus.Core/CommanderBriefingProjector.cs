namespace Argus.Core;

public class CommanderBriefingProjector
{
    public CommanderBriefing Project(CommanderState state)
    {
        return new CommanderBriefing
        {
            Status = FormatStatus(state.Status),

            Location =
                state.Location,

            System =
                state.CurrentSystem
                ?? CommanderBriefing.Unknown,

            Activity =
                FormatActivity(state.Activity),

            Species =
                state.Species,

            Progress =
                FormatSampleProgress(
                    state.SampleProgress)
        };
    }

    private static string FormatStatus(
        CommanderStatus status)
    {
        return status switch
        {
            CommanderStatus.OnFoot =>
                "On foot",

            CommanderStatus.InShip =>
                "In ship",

            CommanderStatus.Supercruise =>
                "Supercruise",

            CommanderStatus.Hyperspace =>
                "Hyperspace",

            CommanderStatus.Docked =>
                "Docked",

            CommanderStatus.Flying =>
                "Flying",

            CommanderStatus.Landed =>
                "Landed",

            CommanderStatus.SRV =>
                "SRV",

            _ =>
                CommanderBriefing.Unknown
        };
    }

    private static string FormatActivity(
        CommanderActivity activity)
    {
        return activity switch
        {
            CommanderActivity.BiologicalSampling =>
                "Biological sampling",

            CommanderActivity.MaterialProspecting =>
                "Material prospecting",

            CommanderActivity.Jumping =>
                "Jumping",

            CommanderActivity.InTransit =>
                "In Transit",

            CommanderActivity.Idle =>
                "Idle",

            _ =>
                CommanderBriefing.Unknown
        };
    }

    private static string FormatSampleProgress(
        ExobiologySampleProgress progress)
    {
        if (!progress.IsKnown)
        {
            return CommanderBriefing.Unknown;
        }

        return
            $"{progress.Completed} of {progress.Required}";
    }
}