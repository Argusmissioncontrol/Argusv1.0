using System.Text.Json;

namespace Argus.Core.Cognition.Perception;

/// <summary>
/// Parses authoritative live facts from Elite Dangerous Status.json.
///
/// Adapted conceptually from the Status.json handling patterns examined
/// during Operation SCAVENGER. The ARGUS implementation deliberately
/// exposes only facts currently required by ARGUS.
///
/// This parser performs no interpretation or judgement.
/// </summary>
public sealed class EliteStatusParser
{
    public EliteStatus Parse(
        string statusJson)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(
            statusJson);

        using JsonDocument document =
            JsonDocument.Parse(
                statusJson);

        JsonElement root =
            document.RootElement;

        DateTimeOffset timestamp =
            root.TryGetProperty(
                "timestamp",
                out JsonElement timestampElement) &&
            timestampElement.ValueKind == JsonValueKind.String &&
            DateTimeOffset.TryParse(
                timestampElement.GetString(),
                out DateTimeOffset parsedTimestamp)
                ? parsedTimestamp
                : DateTimeOffset.MinValue;

        string? selectedWeapon =
            TryGetString(
                root,
                "SelectedWeapon");

        string? selectedWeaponLocalised =
            TryGetString(
                root,
                "SelectedWeapon_Localised");

        long flags =
            root.TryGetProperty(
                "Flags",
                out JsonElement flagsElement) &&
            flagsElement.TryGetInt64(
                out long parsedFlags)
                ? parsedFlags
                : 0;

        return new EliteStatus(
            Timestamp: timestamp,
            SelectedWeapon: selectedWeapon,
            SelectedWeaponLocalised:
                selectedWeaponLocalised,
            Flags: flags);
    }

    private static string? TryGetString(
        JsonElement root,
        string propertyName)
    {
        if (!root.TryGetProperty(
                propertyName,
                out JsonElement element))
        {
            return null;
        }

        return element.ValueKind == JsonValueKind.String
            ? element.GetString()
            : null;
    }
}