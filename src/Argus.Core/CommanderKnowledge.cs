namespace Argus.Core;

public class CommanderKnowledge
{
    private string _rememberedGenus =
        CommanderBriefing.Unknown;

    private string _rememberedGenusId =
        CommanderBriefing.Unknown;

    private ExobiologyGenus _rememberedGenusType =
        ExobiologyGenus.Unknown;

    private string _rememberedSpecies =
        CommanderBriefing.Unknown;

    private string _rememberedSpeciesId =
        CommanderBriefing.Unknown;

    private string _rememberedVariant =
        CommanderBriefing.Unknown;

    private string _rememberedVariantId =
        CommanderBriefing.Unknown;

    private ExobiologySampleProgress _rememberedSampleProgress =
        ExobiologySampleProgress.Unknown;


    public void PreserveAndRestore(
        CommanderState state)
    {
        if (state.Genus !=
            CommanderBriefing.Unknown)
        {
            _rememberedGenus =
                state.Genus;
        }
        else if (_rememberedGenus !=
                 CommanderBriefing.Unknown)
        {
            state.SetGenus(
                _rememberedGenus);
        }


        if (state.GenusId !=
            CommanderBriefing.Unknown)
        {
            _rememberedGenusId =
                state.GenusId;
        }
        else if (_rememberedGenusId !=
                 CommanderBriefing.Unknown)
        {
            state.SetGenusId(
                _rememberedGenusId);
        }


        if (state.GenusType !=
            ExobiologyGenus.Unknown)
        {
            _rememberedGenusType =
                state.GenusType;
        }
        else if (_rememberedGenusType !=
                 ExobiologyGenus.Unknown)
        {
            state.SetGenusType(
                _rememberedGenusType);
        }


        if (state.Species !=
            CommanderBriefing.Unknown)
        {
            _rememberedSpecies =
                state.Species;
        }
        else if (_rememberedSpecies !=
                 CommanderBriefing.Unknown)
        {
            state.SetSpecies(
                _rememberedSpecies);
        }


        if (state.SpeciesId !=
            CommanderBriefing.Unknown)
        {
            _rememberedSpeciesId =
                state.SpeciesId;
        }
        else if (_rememberedSpeciesId !=
                 CommanderBriefing.Unknown)
        {
            state.SetSpeciesId(
                _rememberedSpeciesId);
        }


        if (state.Variant !=
            CommanderBriefing.Unknown)
        {
            _rememberedVariant =
                state.Variant;
        }
        else if (_rememberedVariant !=
                 CommanderBriefing.Unknown)
        {
            state.SetVariant(
                _rememberedVariant);
        }


        if (state.VariantId !=
            CommanderBriefing.Unknown)
        {
            _rememberedVariantId =
                state.VariantId;
        }
        else if (_rememberedVariantId !=
                 CommanderBriefing.Unknown)
        {
            state.SetVariantId(
                _rememberedVariantId);
        }


        if (state.SampleProgress.IsKnown)
        {
            _rememberedSampleProgress =
                state.SampleProgress;
        }
        else if (_rememberedSampleProgress.IsKnown)
        {
            state.SetSampleProgress(
                _rememberedSampleProgress);
        }
    }


    /// <summary>
    /// Operation SECOND CHANCE:
    ///
    /// Death invalidates Commander-held volatile biological state.
    ///
    /// World knowledge is deliberately outside this method.
    /// Future body/system biological knowledge must survive this boundary.
    /// </summary>
    public void InvalidateVolatileExobiology()
    {
        _rememberedGenus =
            CommanderBriefing.Unknown;

        _rememberedGenusId =
            CommanderBriefing.Unknown;

        _rememberedGenusType =
            ExobiologyGenus.Unknown;

        _rememberedSpecies =
            CommanderBriefing.Unknown;

        _rememberedSpeciesId =
            CommanderBriefing.Unknown;

        _rememberedVariant =
            CommanderBriefing.Unknown;

        _rememberedVariantId =
            CommanderBriefing.Unknown;

        _rememberedSampleProgress =
            ExobiologySampleProgress.Unknown;
    }
}