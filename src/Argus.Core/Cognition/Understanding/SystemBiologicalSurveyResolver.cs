using System.Text.Json;
using Argus.Core.Cognition.Concepts;

namespace Argus.Core.Cognition.Understanding;

/// <summary>
/// Resolves freshly established system-survey completion against accepted
/// biological World Knowledge.
///
/// FSSAllBodiesFound supplies the fresh Observation trigger.
///
/// SystemSurveyKnowledge owns authoritative system-completion Knowledge.
///
/// BiologicalSurveyKnowledge owns authoritative body-level biological
/// Knowledge.
///
/// This resolver deliberately does not:
///
/// - require the Commander to remain in FSS;
/// - require biological evidence to have arrived at system completion time;
/// - infer Commander intent;
/// - assign biological importance;
/// - perform Judgement;
/// - communicate.
/// </summary>
public sealed class SystemBiologicalSurveyResolver
{
    private readonly HashSet<
    (long SystemAddress,
     DateTimeOffset ChangedAtUtc,
     int BodyCount)> _emittedCompletionChanges =
        new();
    public IReadOnlyList<SystemBiologicalSurveyUnderstanding> Resolve(
        IReadOnlyList<Observation> observations,
        SystemSurveyKnowledge systemSurvey,
        BiologicalSurveyKnowledge biologicalSurvey)
    {
        ArgumentNullException.ThrowIfNull(
            observations);

        ArgumentNullException.ThrowIfNull(
            systemSurvey);

        ArgumentNullException.ThrowIfNull(
            biologicalSurvey);


        var results =
            new List<SystemBiologicalSurveyUnderstanding>();


        foreach (Observation observation in observations)
        {
            if (!observation.EventName.Equals(
                    "FSSAllBodiesFound",
                    StringComparison.Ordinal))
            {
                continue;
            }


            if (!TryReadSystemAddress(
                    observation,
                    out long systemAddress))
            {
                continue;
            }


            SystemSurveyCompletionKnowledge? completion =
                systemSurvey.Find(
                    systemAddress);


            if (completion is null)
            {
                continue;
            }


            DateTimeOffset observedAtUtc =
                observation.Timestamp
                    .ToUniversalTime();


            // The Observation must be both:
            //
            // - the newest accepted completion evidence; and
            // - the evidence that semantically changed completion Knowledge.
            //
            // A repeated FSSAllBodiesFound event therefore does not produce
            // another Understanding.

            if (
                !completion.CompletedObservedAtUtc.HasValue ||
                completion.CompletedObservedAtUtc.Value !=
                    observedAtUtc ||
                !completion.CompletedChangedAtUtc.HasValue ||
                completion.CompletedChangedAtUtc.Value !=
                    observedAtUtc
            )
            {
                continue;
            }

            var completionChange =
                (
                    completion.SystemAddress,
                    completion.CompletedChangedAtUtc.Value,
                    completion.BodyCount
                );


            if (!_emittedCompletionChanges.Add(
                    completionChange))
            {
                continue;
            }
            IReadOnlyList<SystemBiologicalBodyUnderstanding>
                biologicalBodies =
                    biologicalSurvey
                        .Bodies
                        .Where(
                            body =>
                                body.Key.SystemAddress ==
                                systemAddress)
                        .Where(
                            body =>
                                body.HasBiologicalSignalEvidence ||
                                body.HasSurveyedGenusEvidence)
                        .OrderBy(
                            body =>
                                body.Key.BodyId)
                        .Select(
                            body =>
                                new SystemBiologicalBodyUnderstanding(
                                    BodyKey:
                                        body.Key,
                                    BodyName:
                                        body.BodyName,
                                    BiologicalSignalCount:
                                        body.BiologicalSignalCount,
                                    SurveyedGenuses:
                                        new List<SurveyedBiologicalGenus>(
                                            body.SurveyedGenuses)))
                        .ToList();


            results.Add(
                new SystemBiologicalSurveyUnderstanding(
                    SystemAddress:
                        completion.SystemAddress,
                    SystemName:
                        completion.SystemName,
                    BodyCount:
                        completion.BodyCount,
                    BiologicalBodies:
                        biologicalBodies));
        }


        return results;
    }


    private static bool TryReadSystemAddress(
        Observation observation,
        out long systemAddress)
    {
        systemAddress =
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
                    out systemAddress)
            )
            {
                return false;
            }


            return true;
        }
    }
}