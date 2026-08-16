using System.Text.Json;
using Argus.Core.Cognition.Concepts;


namespace Argus.Core.Cognition.Guidance;


/// <summary>
/// BSR-07D.
///
/// Authoritative system-arrival Understanding derived from one fresh Frontier
/// FSDJump Observation.
///
/// SystemAddress is the stable system identity.
///
/// The original Observation remains attached as evidence.
///
/// This is factual procedure input only. It does not establish a route,
/// advance guidance by itself, perform Judgement, communicate, use NavRoute,
/// or grant navigation authority.
/// </summary>
public sealed record KnownRouteGuidanceArrival(
    long SystemAddress,
    string? SystemName,
    DateTimeOffset ObservedAtUtc,
    Observation Evidence);


/// <summary>
/// BSR-07D.
///
/// Resolves authoritative FSDJump arrival evidence for known-route guidance.
///
/// JournalPerception already establishes that an Observation occurred and
/// preserves its raw Frontier evidence.
///
/// This resolver extracts only the stable arrived-system identity required by
/// the guidance procedure.
///
/// Malformed, incomplete, or unrelated evidence remains Unknown.
/// </summary>
public sealed class KnownRouteGuidanceArrivalResolver
{
    public KnownRouteGuidanceArrival? Resolve(
        Observation? observation)
    {
        if (
            observation is null ||
            !observation.EventName.Equals(
                "FSDJump",
                StringComparison.Ordinal)
        )
        {
            return null;
        }


        try
        {
            using JsonDocument document =
                JsonDocument.Parse(
                    observation.RawData);

            JsonElement root =
                document.RootElement;


            if (
                root.ValueKind !=
                    JsonValueKind.Object ||
                !root.TryGetProperty(
                    "SystemAddress",
                    out JsonElement systemAddressProperty) ||
                systemAddressProperty.ValueKind !=
                    JsonValueKind.Number ||
                !systemAddressProperty.TryGetInt64(
                    out long systemAddress)
            )
            {
                return null;
            }


            string? systemName =
                null;


            if (
                root.TryGetProperty(
                    "StarSystem",
                    out JsonElement systemNameProperty) &&
                systemNameProperty.ValueKind ==
                    JsonValueKind.String
            )
            {
                systemName =
                    systemNameProperty.GetString();
            }


            return new KnownRouteGuidanceArrival(
                SystemAddress:
                    systemAddress,
                SystemName:
                    systemName,
                ObservedAtUtc:
                    observation.Timestamp,
                Evidence:
                    observation);
        }
        catch (JsonException)
        {
            return null;
        }
    }
}