namespace Argus.Core.Cognition.Understanding;

/// <summary>
/// Resolves which existing biological World Knowledge is relevant to the
/// Commander's currently established Elite body.
///
/// This component performs Understanding.
///
/// It does not:
///
/// - parse journal events;
/// - mutate Commander State;
/// - mutate BiologicalSurveyKnowledge;
/// - infer biological presence;
/// - infer species or variants;
/// - associate persistent Genetic Sampler progress with a body;
/// - perform Judgement;
/// - communicate.
///
/// Current body identity comes from authoritative Commander State.
///
/// Biological facts come from BiologicalSurveyKnowledge.
///
/// If either source cannot establish a fact, that fact remains unknown.
/// </summary>
public sealed class CurrentBodyBiologyResolver
{
    public CurrentBodyBiologyUnderstanding Resolve(
        CommanderState state,
        BiologicalSurveyKnowledge biologicalSurvey)
    {
        ArgumentNullException.ThrowIfNull(
            state);

        ArgumentNullException.ThrowIfNull(
            biologicalSurvey);


        if (
            !state.CurrentSystemAddress.HasValue ||
            !state.CurrentBodyId.HasValue
        )
        {
            return
                CurrentBodyBiologyUnderstanding
                    .UnknownCurrentBody();
        }


        var bodyKey =
            new BodyBiologyKey(
                state.CurrentSystemAddress.Value,
                state.CurrentBodyId.Value);


        BodyBiologyKnowledge? bodyKnowledge =
            biologicalSurvey.Find(
                bodyKey.SystemAddress,
                bodyKey.BodyId);


        if (bodyKnowledge is null)
        {
            return
                CurrentBodyBiologyUnderstanding
                    .KnownBodyWithoutSurvey(
                        bodyKey);
        }


        return new CurrentBodyBiologyUnderstanding(
            BodyKey:
                bodyKey,
            HasSurveyKnowledge:
                true,
            BodyName:
                bodyKnowledge.BodyName,
            BiologicalSignalCount:
                bodyKnowledge.BiologicalSignalCount,
            SurveyedGenuses:
                new List<SurveyedBiologicalGenus>(
                    bodyKnowledge.SurveyedGenuses));
    }
}