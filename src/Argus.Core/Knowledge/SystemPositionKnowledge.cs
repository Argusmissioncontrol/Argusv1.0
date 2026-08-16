using System.Globalization;
using System.Text.Json;

namespace Argus.Core;

/// <summary>
/// Process-local World Knowledge reconstructed from authoritative Frontier
/// Location and FSDJump StarPos journal evidence.
///
/// Frontier journals remain the durable source of truth.
///
/// SystemAddress is the stable identity.
///
/// Newer timestamped evidence outranks older evidence. Repeated identical
/// evidence may advance ObservedAtUtc without advancing ChangedAtUtc.
///
/// This component does not own Commander current-location State, Biological
/// Sweep membership, candidate ranking, routing, jump count, ship capability,
/// Judgement or communication.
/// </summary>
public sealed class SystemPositionKnowledge
{
    private readonly Dictionary<long, SystemPositionFact> _systems =
        new();


    public IReadOnlyCollection<SystemPositionFact> Systems =>
        new List<SystemPositionFact>(
            _systems.Values);


    public SystemPositionFact? Find(
        long systemAddress)
    {
        return _systems.TryGetValue(
            systemAddress,
            out SystemPositionFact? fact)
                ? fact
                : null;
    }


    public void Observe(
        IEnumerable<string> journalLines)
    {
        ArgumentNullException.ThrowIfNull(
            journalLines);


        foreach (string line in journalLines)
        {
            if (
                line.IndexOf(
                    "Location",
                    StringComparison.Ordinal) < 0 &&
                line.IndexOf(
                    "FSDJump",
                    StringComparison.Ordinal) < 0
            )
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


                if (
                    !TryGetString(
                        root,
                        "event",
                        out string eventName) ||
                    (
                        eventName != "Location" &&
                        eventName != "FSDJump"
                    )
                )
                {
                    continue;
                }


                if (
                    !root.TryGetProperty(
                        "SystemAddress",
                        out JsonElement addressProperty) ||
                    !addressProperty.TryGetInt64(
                        out long systemAddress)
                )
                {
                    continue;
                }


                if (!TryGetStarPos(
                        root,
                        out double x,
                        out double y,
                        out double z))
                {
                    continue;
                }


                Upsert(
                    systemAddress,
                    GetSystemName(
                        root),
                    x,
                    y,
                    z,
                    GetObservedAtUtc(
                        root));
            }
        }
    }


    private void Upsert(
        long systemAddress,
        string systemName,
        double x,
        double y,
        double z,
        DateTimeOffset? observedAtUtc)
    {
        if (!_systems.TryGetValue(
                systemAddress,
                out SystemPositionFact? existing))
        {
            _systems[systemAddress] =
                new SystemPositionFact(
                    SystemAddress:
                        systemAddress,
                    SystemName:
                        systemName,
                    X:
                        x,
                    Y:
                        y,
                    Z:
                        z,
                    ObservedAtUtc:
                        observedAtUtc,
                    ChangedAtUtc:
                        observedAtUtc);

            return;
        }


        if (!ShouldAccept(
                existing.ObservedAtUtc,
                observedAtUtc))
        {
            return;
        }


        string resolvedSystemName =
            systemName != CommanderBriefing.Unknown
                ? systemName
                : existing.SystemName;


        bool meaningChanged =
            existing.X != x ||
            existing.Y != y ||
            existing.Z != z ||
            !string.Equals(
                existing.SystemName,
                resolvedSystemName,
                StringComparison.Ordinal);


        _systems[systemAddress] =
            new SystemPositionFact(
                SystemAddress:
                    systemAddress,
                SystemName:
                    resolvedSystemName,
                X:
                    x,
                Y:
                    y,
                Z:
                    z,
                ObservedAtUtc:
                    observedAtUtc,
                ChangedAtUtc:
                    meaningChanged
                        ? observedAtUtc
                        : existing.ChangedAtUtc);
    }


    private static bool ShouldAccept(
        DateTimeOffset? existingObservedAtUtc,
        DateTimeOffset? incomingObservedAtUtc)
    {
        if (!existingObservedAtUtc.HasValue)
        {
            return true;
        }


        if (!incomingObservedAtUtc.HasValue)
        {
            return false;
        }


        return
            incomingObservedAtUtc.Value >=
            existingObservedAtUtc.Value;
    }


    private static bool TryGetStarPos(
        JsonElement root,
        out double x,
        out double y,
        out double z)
    {
        x = default;
        y = default;
        z = default;


        if (
            !root.TryGetProperty(
                "StarPos",
                out JsonElement starPos) ||
            starPos.ValueKind != JsonValueKind.Array ||
            starPos.GetArrayLength() != 3
        )
        {
            return false;
        }


        JsonElement[] values =
            starPos
                .EnumerateArray()
                .ToArray();


        if (
            !values[0].TryGetDouble(out x) ||
            !values[1].TryGetDouble(out y) ||
            !values[2].TryGetDouble(out z)
        )
        {
            return false;
        }


        return
            double.IsFinite(x) &&
            double.IsFinite(y) &&
            double.IsFinite(z);
    }


    private static string GetSystemName(
        JsonElement root)
    {
        return TryGetString(
            root,
            "StarSystem",
            out string value)
                ? value
                : CommanderBriefing.Unknown;
    }


    private static DateTimeOffset? GetObservedAtUtc(
        JsonElement root)
    {
        if (
            !TryGetString(
                root,
                "timestamp",
                out string text) ||
            !DateTimeOffset.TryParse(
                text,
                CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal |
                DateTimeStyles.AdjustToUniversal,
                out DateTimeOffset value)
        )
        {
            return null;
        }


        return value;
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
            property.ValueKind != JsonValueKind.String
        )
        {
            return false;
        }


        string? parsed =
            property.GetString();


        if (string.IsNullOrWhiteSpace(
                parsed))
        {
            return false;
        }


        value =
            parsed;

        return true;
    }
}