using System.Text.Json;
using Argus.Core.Cognition.Concepts;

namespace Argus.Core.Cognition.Understanding;

/// <summary>
/// Resolves freshly observed biological survey events against already accepted
/// biological World Knowledge.
///
/// FSSBodySignals may establish:
///
///     this body has N biological signals.
///
/// SAASignalsFound may establish:
///
///     these biological genuses are survey-confirmed for this body.
///
/// Observation is the fresh-event trigger.
///
/// BiologicalSurveyKnowledge remains the owner of the accepted biological
/// facts.
///
/// This resolver deliberately does not:
///
/// - require CurrentBodyId;
/// - claim the Commander is physically at the surveyed body;
/// - mutate State or Knowledge;
/// - treat SAASignalsFound as proof of the DSS action itself;
/// - perform Judgement;
/// - communicate.
/// </summary>
public sealed class BiologicalSurveyUpdateResolver
{
    public IReadOnlyList<BiologicalSurveyUpdateUnderstanding> Resolve(
        IReadOnlyList<Observation> observations,
        BiologicalSurveyKnowledge biologicalSurvey)
    {
        ArgumentNullException.ThrowIfNull(
            observations);

        ArgumentNullException.ThrowIfNull(
            biologicalSurvey);


        var results =
            new List<BiologicalSurveyUpdateUnderstanding>();


        foreach (Observation observation in observations)
        {
            bool isFss =
                observation.EventName.Equals(
                    "FSSBodySignals",
                    StringComparison.Ordinal);

            bool isSaaSignals =
                observation.EventName.Equals(
                    "SAASignalsFound",
                    StringComparison.Ordinal);


            if (!isFss &&
                !isSaaSignals)
            {
                continue;
            }


            if (!TryReadBodyKey(
                    observation,
                    out BodyBiologyKey bodyKey))
            {
                continue;
            }


            BodyBiologyKnowledge? bodyKnowledge =
                biologicalSurvey.Find(
                    bodyKey.SystemAddress,
                    bodyKey.BodyId);


            if (bodyKnowledge is null)
            {
                continue;
            }


            DateTimeOffset observedAtUtc =
                observation.Timestamp
                    .ToUniversalTime();


            if (isFss)
            {
                if (
                    !bodyKnowledge.HasBiologicalSignalEvidence ||
                    !bodyKnowledge
                        .BiologicalSignalObservedAtUtc
                        .HasValue ||
                    bodyKnowledge
                        .BiologicalSignalObservedAtUtc
                        .Value != observedAtUtc ||
                    !bodyKnowledge
                        .BiologicalSignalChangedAtUtc
                        .HasValue ||
                    bodyKnowledge
                        .BiologicalSignalChangedAtUtc
                        .Value != observedAtUtc
                )
                {
                    continue;
                }


                results.Add(
                    CreateUnderstanding(
                        BiologicalSurveyUpdateKind
                            .BiologicalSignalsObserved,
                        bodyKnowledge));

                continue;
            }





            if (
         !bodyKnowledge.HasSurveyedGenusEvidence ||
         !bodyKnowledge
             .SurveyedGenusesObservedAtUtc
             .HasValue ||
         bodyKnowledge
             .SurveyedGenusesObservedAtUtc
             .Value != observedAtUtc ||
         !bodyKnowledge
             .SurveyedGenusesChangedAtUtc
             .HasValue ||
         bodyKnowledge
             .SurveyedGenusesChangedAtUtc
             .Value != observedAtUtc
     )
            {
                continue;
            }


            results.Add(
                CreateUnderstanding(
                    BiologicalSurveyUpdateKind
                        .SurveyedGenusesConfirmed,
                    bodyKnowledge));
        }


        return results;
    }


    private static BiologicalSurveyUpdateUnderstanding
        CreateUnderstanding(
            BiologicalSurveyUpdateKind kind,
            BodyBiologyKnowledge bodyKnowledge)
    {
        return new BiologicalSurveyUpdateUnderstanding(
            Kind:
                kind,
            BodyKey:
                bodyKnowledge.Key,
            BodyName:
                bodyKnowledge.BodyName,
            BiologicalSignalCount:
                bodyKnowledge.BiologicalSignalCount,
            SurveyedGenuses:
                new List<SurveyedBiologicalGenus>(
                    bodyKnowledge.SurveyedGenuses));
    }


    private static bool TryReadBodyKey(
        Observation observation,
        out BodyBiologyKey bodyKey)
    {
        bodyKey =
            default;


        JsonDocument document;


        try
        {
            document =
                JsonDocument.Parse(
                    observation.RawData);
        }
        catch (JsonException)
        {
            return false;
        }


        using (document)
        {
            JsonElement root =
                document.RootElement;


            if (
                !root.TryGetProperty(
                    "SystemAddress",
                    out JsonElement systemAddressProperty) ||
                !systemAddressProperty.TryGetInt64(
                    out long systemAddress)
            )
            {
                return false;
            }


            if (
                !root.TryGetProperty(
                    "BodyID",
                    out JsonElement bodyIdProperty) ||
                !bodyIdProperty.TryGetInt32(
                    out int bodyId)
            )
            {
                return false;
            }


            bodyKey =
                new BodyBiologyKey(
                    systemAddress,
                    bodyId);


            return true;
        }
    }
}