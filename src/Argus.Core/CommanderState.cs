namespace Argus.Core;

public class CommanderState
{
    public CommanderStatus Status { get; set; } = CommanderStatus.Unknown;

    public string Location { get; set; } = CommanderBriefing.Unknown;

    public string Species { get; set; } = CommanderBriefing.Unknown;


    public ExobiologySampleProgress SampleProgress { get; set; } =
     ExobiologySampleProgress.Unknown;

    public string CurrentSystem { get; set; } = CommanderBriefing.Unknown;

    public CommanderActivity Activity { get; set; } = CommanderActivity.Unknown;


    public void SetLocation(string location)
    {
        Location = string.IsNullOrWhiteSpace(location)
            ? CommanderBriefing.Unknown
            : location;
    }

    public void SetSpecies(string species)
    {
        Species = string.IsNullOrWhiteSpace(species)
            ? CommanderBriefing.Unknown
            : species;
    }

    public void SetSampleProgress(
    ExobiologySampleProgress progress)
    {
        SampleProgress =
            progress ?? ExobiologySampleProgress.Unknown;
    }

    public void SetStatus(CommanderStatus status)
    {
        Status = status;

    }

    public void SetCurrentSystem(string system)
    {
        CurrentSystem = string.IsNullOrWhiteSpace(system)
            ? CommanderBriefing.Unknown
            : system;


    }

    public void SetActivity(CommanderActivity activity)
    {
        Activity = activity;

    }
}