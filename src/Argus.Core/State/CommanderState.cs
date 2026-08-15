namespace Argus.Core;

public class CommanderState
{
    public CommanderStatus Status { get; set; } =
        CommanderStatus.Unknown;

    public string Location { get; set; } =
        CommanderBriefing.Unknown;


    // Operation CURRENT SYSTEM / BODY IDENTITY:
    //
    // CurrentSystemAddress is Frontier's stable identity for the current
    // star system.
    //
    // CurrentBodyId is established only by authoritative body-local
    // journal evidence inside that system.
    //
    // Null means that the corresponding identity has not been established.
    // These are factual State values, not biological inference.

    public long? CurrentSystemAddress { get; set; }

    public int? CurrentBodyId { get; set; }


    // Operation FIELD GUIDE:
    //
    // These values are confirmed ScanOrganic identity.
    //
    // They are Commander-held operational biological state.
    // They are not predictions and they are not Presentation values.

    public string Genus { get; set; } =
        CommanderBriefing.Unknown;

    // Operation CODEX:
    //
    // Preserve Frontier's locale-independent biological identifiers
    // alongside their Commander-facing localized labels.
    //
    // These identifiers are authoritative ScanOrganic evidence.
    // They are not taxonomy inference or presentation values.

    public string GenusId { get; set; } =
        CommanderBriefing.Unknown;

    public ExobiologyGenus GenusType { get; set; } =
        ExobiologyGenus.Unknown;

    public string Species { get; set; } =
        CommanderBriefing.Unknown;

    public string SpeciesId { get; set; } =
        CommanderBriefing.Unknown;

    public string Variant { get; set; } =
        CommanderBriefing.Unknown;

    public string VariantId { get; set; } =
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


    public void SetCurrentSystemAddress(
        long systemAddress)
    {
        CurrentSystemAddress =
            systemAddress;
    }


    public void SetCurrentBodyIdentity(
        long systemAddress,
        int bodyId)
    {
        CurrentSystemAddress =
            systemAddress;

        CurrentBodyId =
            bodyId;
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


    public void SetGenusId(
        string genusId)
    {
        GenusId =
            string.IsNullOrWhiteSpace(
                genusId)
                ? CommanderBriefing.Unknown
                : genusId;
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


    public void SetSpeciesId(
        string speciesId)
    {
        SpeciesId =
            string.IsNullOrWhiteSpace(
                speciesId)
                ? CommanderBriefing.Unknown
                : speciesId;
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


    public void SetVariantId(
        string variantId)
    {
        VariantId =
            string.IsNullOrWhiteSpace(
                variantId)
                ? CommanderBriefing.Unknown
                : variantId;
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

        GenusId =
            CommanderBriefing.Unknown;

        GenusType =
            ExobiologyGenus.Unknown;

        Species =
            CommanderBriefing.Unknown;

        SpeciesId =
            CommanderBriefing.Unknown;

        Variant =
            CommanderBriefing.Unknown;

        VariantId =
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
