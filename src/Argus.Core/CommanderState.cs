namespace Argus.Core;

public class CommanderState
{
    public CommanderStatus Status { get; set; } =
        CommanderStatus.Unknown;

    public string Location { get; set; } =
        CommanderBriefing.Unknown;


    // Operation FIELD GUIDE:
    //
    // These values are confirmed ScanOrganic identity.
    //
    // They are Commander-held operational biological state.
    // They are not predictions and they are not Presentation values.

    public string Genus { get; set; } =
        CommanderBriefing.Unknown;

    public ExobiologyGenus GenusType { get; set; } =
        ExobiologyGenus.Unknown;

    public string Species { get; set; } =
        CommanderBriefing.Unknown;

    public string Variant { get; set; } =
        CommanderBriefing.Unknown;


    public ExobiologySampleProgress SampleProgress { get; set; } =
        ExobiologySampleProgress.Unknown;


    public string CurrentSystem { get; set; } =
        CommanderBriefing.Unknown;

    public CommanderActivity Activity { get; set; } =
        CommanderActivity.Unknown;


    public void SetLocation(
        string location)
    {
        Location =
            string.IsNullOrWhiteSpace(
                location)
                ? CommanderBriefing.Unknown
                : location;
    }


    public void SetGenus(
        string genus)
    {
        Genus =
            string.IsNullOrWhiteSpace(
                genus)
                ? CommanderBriefing.Unknown
                : genus;
    }


    public void SetGenusType(
        ExobiologyGenus genusType)
    {
        GenusType =
            genusType;
    }


    public void SetSpecies(
        string species)
    {
        Species =
            string.IsNullOrWhiteSpace(
                species)
                ? CommanderBriefing.Unknown
                : species;
    }


    public void SetVariant(
        string variant)
    {
        Variant =
            string.IsNullOrWhiteSpace(
                variant)
                ? CommanderBriefing.Unknown
                : variant;
    }


    public void SetSampleProgress(
        ExobiologySampleProgress progress)
    {
        SampleProgress =
            progress ??
            ExobiologySampleProgress.Unknown;
    }


    public void ClearVolatileExobiology()
    {
        Genus =
            CommanderBriefing.Unknown;

        GenusType =
            ExobiologyGenus.Unknown;

        Species =
            CommanderBriefing.Unknown;

        Variant =
            CommanderBriefing.Unknown;

        SampleProgress =
            ExobiologySampleProgress.Unknown;
    }


    public void SetStatus(
        CommanderStatus status)
    {
        Status =
            status;
    }


    public void SetCurrentSystem(
        string system)
    {
        CurrentSystem =
            string.IsNullOrWhiteSpace(
                system)
                ? CommanderBriefing.Unknown
                : system;
    }


    public void SetActivity(
        CommanderActivity activity)
    {
        Activity =
            activity;
    }
}