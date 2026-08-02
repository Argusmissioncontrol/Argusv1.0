namespace Argus.Core;

public class CommanderKnowledge
{
    private string _rememberedSpecies =
        CommanderBriefing.Unknown;

    private ExobiologySampleProgress _rememberedSampleProgress =
        ExobiologySampleProgress.Unknown;

    public void PreserveAndRestore(
        CommanderState state)
    {
        if (state.Species != CommanderBriefing.Unknown)
        {
            _rememberedSpecies =
                state.Species;
        }
        else if (_rememberedSpecies != CommanderBriefing.Unknown)
        {
            state.SetSpecies(
                _rememberedSpecies);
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
}