using System.Globalization;
using System.Text.Json;

namespace Argus.Core;

/// <summary>
/// Operation CODEX III:
///
/// Owns authoritative body-level biological survey Knowledge reconstructed from
/// Elite journal evidence.
///
/// Supported evidence:
///
/// FSSBodySignals
///     -> explicit biological signal count.
///
/// SAASignalsFound
///     -> explicit biological signal count;
///     -> survey-confirmed raw genus identities.
///
/// This component deliberately does not:
///
/// - infer biological presence from environmental conditions;
/// - treat SAASignalsFound as proof that a DSS action just occurred;
/// - mutate CommanderState;
/// - own current Genetic Sampler progress;
/// - clear World Knowledge on Commander death.
///
/// Bodies are keyed by SystemAddress + BodyID.
///
/// Evidence freshness is tracked per fact so stale or out-of-order journal
/// replay cannot overwrite newer biological truth.
/// </summary>
public sealed class BiologicalSurveyKnowledge
{
    private const string BiologicalSignalType =
        "$SAA_SignalType_Biological;";


    private readonly Dictionary<
        BodyBiologyKey,
        BodyBiologyKnowledge> _bodies =
            new();


    public IReadOnlyCollection<BodyBiologyKnowledge> Bodies =>
        new List<BodyBiologyKnowledge>(
            _bodies.Values);


    public BodyBiologyKnowledge? Find(
        long systemAddress,
        int bodyId)
    {
        var key =
            new BodyBiologyKey(
                systemAddress,
                bodyId);


        if (_bodies.TryGetValue(
                key,
                out BodyBiologyKnowledge? knowledge))
        {
            return knowledge;
        }


        return null;
    }


    /// <summary>
    /// Observe journal evidence.
    ///
    /// Chronological input remains normal, but correctness does not depend on
    /// every Observe call arriving in perfect historical order.
    ///
    /// Timestamped newer evidence outranks older evidence.
    ///
    /// Untimestamped evidence may establish a missing fact but may not replace
    /// an already timestamped fact.
    /// </summary>
    public void Observe(
        IEnumerable<string> journalLines)
    {
        foreach (string line in journalLines)
        {
            // Operation CODEX IV:
            //
            // Startup recovery may receive the complete available Elite
            // journal corpus.
            //
            // Survey Knowledge supports only these two event families, so
            // reject obviously irrelevant lines before paying the JSON parse
            // cost.
            //
            // This is only a performance gate. The parsed event name remains
            // authoritative below.

            if (
                line.IndexOf(
                    "FSSBodySignals",
                    StringComparison.Ordinal) < 0 &&
                line.IndexOf(
                    "SAASignalsFound",
                    StringComparison.Ordinal) < 0)
            {
                continue;
            }


            JsonDocument document;


            try
            {
                document =
                    JsonDocument.Parse(
                        line);
            }
            catch (JsonException)
            {
                continue;
            }


            using (document)
            {
                JsonElement root =
                    document.RootElement;


                if (!TryGetString(
                        root,
                        "event",
                        out string eventName))
                {
                    continue;
                }


                if (eventName == "FSSBodySignals")
                {
                    ProcessFssBodySignals(
                        root);

                    continue;
                }


                if (eventName == "SAASignalsFound")
                {
                    ProcessSaaSignalsFound(
                        root);
                }
            }
        }
    }


    private void ProcessFssBodySignals(
        JsonElement root)
    {
        if (!TryGetBodyKey(
                root,
                out BodyBiologyKey key))
        {
            return;
        }


        if (!TryGetBiologicalSignalCount(
                root,
                out int biologicalSignalCount))
        {
            // Absence of a biological signal entry is not authoritative zero.
            return;
        }


        Upsert(
            key,
            GetBodyName(
                root),
            biologicalSignalCount,
            GetObservedAtUtc(
                root),
            surveyedGenuses: null,
            surveyedGenusesObservedAtUtc: null);
    }


    private void ProcessSaaSignalsFound(
        JsonElement root)
    {
        if (!TryGetBodyKey(
                root,
                out BodyBiologyKey key))
        {
            return;
        }


        int? biologicalSignalCount =
            null;


        if (TryGetBiologicalSignalCount(
                root,
                out int count))
        {
            biologicalSignalCount =
                count;
        }


        IReadOnlyList<SurveyedBiologicalGenus> genuses =
            ReadSurveyedGenuses(
                root);


        if (
            !biologicalSignalCount.HasValue &&
            genuses.Count == 0)
        {
            return;
        }


        DateTimeOffset? observedAtUtc =
            GetObservedAtUtc(
                root);


        Upsert(
            key,
            GetBodyName(
                root),
            biologicalSignalCount,
            biologicalSignalCount.HasValue
                ? observedAtUtc
                : null,
            genuses.Count > 0
                ? genuses
                : null,
            genuses.Count > 0
                ? observedAtUtc
                : null);
    }


    private void Upsert(
        BodyBiologyKey key,
        string bodyName,
        int? biologicalSignalCount,
        DateTimeOffset? biologicalSignalObservedAtUtc,
        IReadOnlyList<SurveyedBiologicalGenus>? surveyedGenuses,
        DateTimeOffset? surveyedGenusesObservedAtUtc)
    {
        if (!_bodies.TryGetValue(
                key,
                out BodyBiologyKnowledge? existing))
        {
            existing =
    new BodyBiologyKnowledge(
        key,
        CommanderBriefing.Unknown,
        BiologicalSignalCount: null,
        BiologicalSignalObservedAtUtc: null,
        BiologicalSignalChangedAtUtc: null,
        SurveyedGenuses:
            Array.Empty<SurveyedBiologicalGenus>(),
        SurveyedGenusesObservedAtUtc: null,
        SurveyedGenusesChangedAtUtc: null);
        }


        bool replaceSignal =
            biologicalSignalCount.HasValue &&
            ShouldAccept(
                existing.BiologicalSignalCount.HasValue,
                existing.BiologicalSignalObservedAtUtc,
                biologicalSignalObservedAtUtc);


        bool replaceGenuses =
            surveyedGenuses is not null &&
            ShouldAccept(
                existing.SurveyedGenuses.Count > 0,
                existing.SurveyedGenusesObservedAtUtc,
                surveyedGenusesObservedAtUtc);

        bool signalMeaningChanged =
            replaceSignal &&
            (
                !existing.BiologicalSignalCount.HasValue ||
                existing.BiologicalSignalCount.Value !=
                    biologicalSignalCount!.Value
            );


        bool genusMeaningChanged =
            replaceGenuses &&
            !HaveSameGenuses(
                existing.SurveyedGenuses,
                surveyedGenuses!);
        int? resolvedSignalCount =
            replaceSignal
                ? biologicalSignalCount
                : existing.BiologicalSignalCount;


        DateTimeOffset? resolvedSignalObservedAtUtc =
            replaceSignal
                ? biologicalSignalObservedAtUtc
                : existing.BiologicalSignalObservedAtUtc;

        DateTimeOffset? resolvedSignalChangedAtUtc =
            signalMeaningChanged
                ? biologicalSignalObservedAtUtc
                : existing.BiologicalSignalChangedAtUtc;

        IReadOnlyList<SurveyedBiologicalGenus> resolvedGenuses =
            replaceGenuses
                ? surveyedGenuses!
                : existing.SurveyedGenuses;


        DateTimeOffset? resolvedGenusesObservedAtUtc =
            replaceGenuses
                ? surveyedGenusesObservedAtUtc
                : existing.SurveyedGenusesObservedAtUtc;

        DateTimeOffset? resolvedGenusesChangedAtUtc =
genusMeaningChanged
? surveyedGenusesObservedAtUtc
: existing.SurveyedGenusesChangedAtUtc;


        bool incomingEvidenceAccepted =
            replaceSignal ||
            replaceGenuses;


        string resolvedBodyName =
            existing.BodyName;


        if (
            bodyName != CommanderBriefing.Unknown &&
            (
                existing.BodyName == CommanderBriefing.Unknown ||
                incomingEvidenceAccepted
            ))
        {
            resolvedBodyName =
                bodyName;
        }


        _bodies[key] =
    new BodyBiologyKnowledge(
        key,
        resolvedBodyName,
        resolvedSignalCount,
        resolvedSignalObservedAtUtc,
        resolvedSignalChangedAtUtc,
        resolvedGenuses,
        resolvedGenusesObservedAtUtc,
        resolvedGenusesChangedAtUtc);
    }


    /// <summary>
    /// A missing fact may always be established.
    ///
    /// Timestamped evidence may replace untimestamped evidence.
    ///
    /// Untimestamped evidence may not replace timestamped evidence.
    ///
    /// Between two timestamped facts, newest wins.
    ///
    /// Equal timestamps are safe to replay idempotently.
    /// </summary>
    private static bool HaveSameGenuses(
     IReadOnlyList<SurveyedBiologicalGenus> left,
     IReadOnlyList<SurveyedBiologicalGenus> right)
    {
        if (left.Count != right.Count)
        {
            return false;
        }


        var leftIdentities =
            new HashSet<string>(
                left.Select(
                    genus =>
                        genus.GenusId != CommanderBriefing.Unknown
                            ? "id:" + genus.GenusId
                            : "name:" + genus.Genus),
                StringComparer.Ordinal);


        foreach (SurveyedBiologicalGenus genus in right)
        {
            string identity =
                genus.GenusId != CommanderBriefing.Unknown
                    ? "id:" + genus.GenusId
                    : "name:" + genus.Genus;


            if (!leftIdentities.Contains(
                    identity))
            {
                return false;
            }
        }


        return true;
    }
    private static bool ShouldAccept(
        bool existingFactPresent,
        DateTimeOffset? existingObservedAtUtc,
        DateTimeOffset? incomingObservedAtUtc)
    {
        if (!existingFactPresent)
        {
            return true;
        }


        if (
            incomingObservedAtUtc.HasValue &&
            !existingObservedAtUtc.HasValue)
        {
            return true;
        }


        if (!incomingObservedAtUtc.HasValue)
        {
            return false;
        }


        return
            incomingObservedAtUtc.Value >=
            existingObservedAtUtc!.Value;
    }


    private static IReadOnlyList<SurveyedBiologicalGenus>
        ReadSurveyedGenuses(
            JsonElement root)
    {
        if (
            !root.TryGetProperty(
                "Genuses",
                out JsonElement genusesProperty) ||
            genusesProperty.ValueKind !=
                JsonValueKind.Array)
        {
            return Array.Empty<SurveyedBiologicalGenus>();
        }


        var results =
            new List<SurveyedBiologicalGenus>();


        var seen =
            new HashSet<string>(
                StringComparer.Ordinal);


        foreach (JsonElement genusElement in
                 genusesProperty.EnumerateArray())
        {
            string genusId =
                CommanderBriefing.Unknown;

            string genus =
                CommanderBriefing.Unknown;


            if (TryGetString(
                    genusElement,
                    "Genus",
                    out string rawGenusId))
            {
                genusId =
                    rawGenusId;
            }


            if (TryGetString(
                    genusElement,
                    "Genus_Localised",
                    out string localizedGenus))
            {
                genus =
                    localizedGenus;
            }


            if (
                genusId == CommanderBriefing.Unknown &&
                genus == CommanderBriefing.Unknown)
            {
                continue;
            }


            string identityKey =
                genusId != CommanderBriefing.Unknown
                    ? "id:" + genusId
                    : "name:" + genus;


            if (!seen.Add(
                    identityKey))
            {
                continue;
            }


            string? resolverId =
                genusId == CommanderBriefing.Unknown
                    ? null
                    : genusId;


            string? resolverName =
                genus == CommanderBriefing.Unknown
                    ? null
                    : genus;


            ExobiologyGenus genusType =
                ExobiologyGenusResolver.Resolve(
                    resolverId,
                    resolverName);


            results.Add(
                new SurveyedBiologicalGenus(
                    genusId,
                    genus,
                    genusType));
        }


        return results;
    }


    private static bool TryGetBiologicalSignalCount(
        JsonElement root,
        out int count)
    {
        count =
            0;


        if (
            !root.TryGetProperty(
                "Signals",
                out JsonElement signalsProperty) ||
            signalsProperty.ValueKind !=
                JsonValueKind.Array)
        {
            return false;
        }


        foreach (JsonElement signal in
                 signalsProperty.EnumerateArray())
        {
            if (!TryGetString(
                    signal,
                    "Type",
                    out string signalType))
            {
                continue;
            }


            if (!string.Equals(
                    signalType,
                    BiologicalSignalType,
                    StringComparison.Ordinal))
            {
                continue;
            }


            if (
                !signal.TryGetProperty(
                    "Count",
                    out JsonElement countProperty) ||
                !countProperty.TryGetInt32(
                    out count))
            {
                return false;
            }


            return true;
        }


        return false;
    }


    private static bool TryGetBodyKey(
        JsonElement root,
        out BodyBiologyKey key)
    {
        key =
            default;


        if (
            !root.TryGetProperty(
                "SystemAddress",
                out JsonElement systemAddressProperty) ||
            !systemAddressProperty.TryGetInt64(
                out long systemAddress))
        {
            return false;
        }


        if (
            !root.TryGetProperty(
                "BodyID",
                out JsonElement bodyIdProperty) ||
            !bodyIdProperty.TryGetInt32(
                out int bodyId))
        {
            return false;
        }


        key =
            new BodyBiologyKey(
                systemAddress,
                bodyId);


        return true;
    }


    private static string GetBodyName(
        JsonElement root)
    {
        if (TryGetString(
                root,
                "BodyName",
                out string bodyName))
        {
            return bodyName;
        }


        return CommanderBriefing.Unknown;
    }


    private static DateTimeOffset? GetObservedAtUtc(
        JsonElement root)
    {
        if (!TryGetString(
                root,
                "timestamp",
                out string timestamp))
        {
            return null;
        }


        if (DateTimeOffset.TryParse(
                timestamp,
                CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal |
                DateTimeStyles.AdjustToUniversal,
                out DateTimeOffset observedAtUtc))
        {
            return observedAtUtc;
        }


        return null;
    }


    private static bool TryGetString(
        JsonElement root,
        string propertyName,
        out string value)
    {
        value =
            string.Empty;


        if (
            !root.TryGetProperty(
                propertyName,
                out JsonElement property) ||
            property.ValueKind !=
                JsonValueKind.String)
        {
            return false;
        }


        string? text =
            property.GetString();


        if (string.IsNullOrWhiteSpace(
                text))
        {
            return false;
        }


        value =
            text;


        return true;
    }
}