using System.Text.Json;
using Argus.Core.Cognition.Concepts;

namespace Argus.Core.Cognition.Understanding;

// -----------------------------------------------------------------------------
// FM-033.
//
// Converts authoritative SAAScanComplete observations into deterministic
// mapping-performance Understanding.
//
// Proven rule for an applicable positive target:
//
//     ProbesUsed <= EfficiencyTarget -> Achieved
//     ProbesUsed >  EfficiencyTarget -> Missed
//
// A non-positive target does not become a manufactured failure.
//
// Missing or malformed required performance evidence remains Unknown.
//
// This resolver does not:
// - inspect biological survey Knowledge;
// - infer the efficiency bonus amount;
// - perform Judgement;
// - decide communication;
// - maintain a streak;
// - generate wording.
// -----------------------------------------------------------------------------

public sealed class DssMappingPerformanceResolver
{
    public IReadOnlyList<DssMappingPerformanceUnderstanding> Resolve(
        IEnumerable<Observation> observations)
    {
        ArgumentNullException.ThrowIfNull(
            observations);


        var results =
            new List<DssMappingPerformanceUnderstanding>();


        foreach (Observation observation in observations)
        {
            if (!string.Equals(
                    observation.EventName,
                    "SAAScanComplete",
                    StringComparison.Ordinal))
            {
                continue;
            }


            results.Add(
                ResolveObservation(
                    observation));
        }


        return results;
    }


    private static DssMappingPerformanceUnderstanding ResolveObservation(
        Observation observation)
    {
        string? bodyName =
            null;

        long? systemAddress =
            null;

        int? bodyId =
            null;

        int? probesUsed =
            null;

        int? efficiencyTarget =
            null;


        try
        {
            using JsonDocument document =
                JsonDocument.Parse(
                    observation.RawData);

            JsonElement root =
                document.RootElement;


            bodyName =
                TryGetString(
                    root,
                    "BodyName");

            systemAddress =
                TryGetInt64(
                    root,
                    "SystemAddress");

            bodyId =
                TryGetInt32(
                    root,
                    "BodyID");

            probesUsed =
                TryGetInt32(
                    root,
                    "ProbesUsed");

            efficiencyTarget =
                TryGetInt32(
                    root,
                    "EfficiencyTarget");
        }
        catch (JsonException)
        {
            return Unknown(
                observation,
                bodyName,
                systemAddress,
                bodyId,
                probesUsed,
                efficiencyTarget);
        }


        if (
            !probesUsed.HasValue ||
            !efficiencyTarget.HasValue ||
            probesUsed.Value < 0)
        {
            return Unknown(
                observation,
                bodyName,
                systemAddress,
                bodyId,
                probesUsed,
                efficiencyTarget);
        }


        if (efficiencyTarget.Value <= 0)
        {
            return new DssMappingPerformanceUnderstanding(
                BodyName:
                    bodyName,
                SystemAddress:
                    systemAddress,
                BodyId:
                    bodyId,
                ProbesUsed:
                    probesUsed,
                EfficiencyTarget:
                    efficiencyTarget,
                Margin:
                    null,
                Result:
                    DssMappingPerformanceResult.NotApplicable,
                ObservedAtUtc:
                    observation.Timestamp);
        }


        int margin =
            efficiencyTarget.Value -
            probesUsed.Value;


        DssMappingPerformanceResult result =
            probesUsed.Value <=
                efficiencyTarget.Value
                ? DssMappingPerformanceResult.Achieved
                : DssMappingPerformanceResult.Missed;


        return new DssMappingPerformanceUnderstanding(
            BodyName:
                bodyName,
            SystemAddress:
                systemAddress,
            BodyId:
                bodyId,
            ProbesUsed:
                probesUsed,
            EfficiencyTarget:
                efficiencyTarget,
            Margin:
                margin,
            Result:
                result,
            ObservedAtUtc:
                observation.Timestamp);
    }


    private static DssMappingPerformanceUnderstanding Unknown(
        Observation observation,
        string? bodyName,
        long? systemAddress,
        int? bodyId,
        int? probesUsed,
        int? efficiencyTarget)
    {
        return new DssMappingPerformanceUnderstanding(
            BodyName:
                bodyName,
            SystemAddress:
                systemAddress,
            BodyId:
                bodyId,
            ProbesUsed:
                probesUsed,
            EfficiencyTarget:
                efficiencyTarget,
            Margin:
                null,
            Result:
                DssMappingPerformanceResult.Unknown,
            ObservedAtUtc:
                observation.Timestamp);
    }


    private static string? TryGetString(
        JsonElement root,
        string propertyName)
    {
        if (
            !root.TryGetProperty(
                propertyName,
                out JsonElement element) ||
            element.ValueKind !=
                JsonValueKind.String)
        {
            return null;
        }


        return element.GetString();
    }


    private static int? TryGetInt32(
        JsonElement root,
        string propertyName)
    {
        if (
            !root.TryGetProperty(
                propertyName,
                out JsonElement element) ||
            element.ValueKind !=
                JsonValueKind.Number ||
            !element.TryGetInt32(
                out int value))
        {
            return null;
        }


        return value;
    }


    private static long? TryGetInt64(
        JsonElement root,
        string propertyName)
    {
        if (
            !root.TryGetProperty(
                propertyName,
                out JsonElement element) ||
            element.ValueKind !=
                JsonValueKind.Number ||
            !element.TryGetInt64(
                out long value))
        {
            return null;
        }


        return value;
    }
}
