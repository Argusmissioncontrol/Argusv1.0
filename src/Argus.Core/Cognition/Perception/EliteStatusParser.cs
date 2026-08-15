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


        // Operation CODEX VII / RANGE:
        //
        // These are factual Status.json surface-position values.
        //
        // Perception retains them because live exobiology separation
        // Understanding now has a concrete need for them.
        //
        // No distance, sampling meaning, or judgement is derived here.

        double? latitude =
            TryGetDouble(
                root,
                "Latitude");

        double? longitude =
            TryGetDouble(
                root,
                "Longitude");

        double? planetRadius =
            TryGetDouble(
                root,
                "PlanetRadius");

        string? bodyName =
            TryGetString(
                root,
                "BodyName");


        // Operation MEMORY / live referent evidence:
        //
        // Destination is factual navigation-selection telemetry.
        //
        // Preserving it here does not mean the Commander is physically at the
        // destination and does not decide what a Memory request refers to.
        EliteStatusDestination? destination =
            TryGetDestination(
                root);


        return new EliteStatus(
            Timestamp: timestamp,
            SelectedWeapon: selectedWeapon,
            SelectedWeaponLocalised:
                selectedWeaponLocalised,
            Flags: flags,
            Latitude: latitude,
            Longitude: longitude,
            PlanetRadius: planetRadius,
            BodyName: bodyName,
            Destination: destination);
    }


    private static EliteStatusDestination? TryGetDestination(
        JsonElement root)
    {
        if (
            !root.TryGetProperty(
                "Destination",
                out JsonElement destinationElement) ||
            destinationElement.ValueKind !=
                JsonValueKind.Object
        )
        {
            return null;
        }


        if (
            !destinationElement.TryGetProperty(
                "System",
                out JsonElement systemElement) ||
            !systemElement.TryGetInt64(
                out long systemAddress)
        )
        {
            return null;
        }


        if (
            !destinationElement.TryGetProperty(
                "Body",
                out JsonElement bodyElement) ||
            !bodyElement.TryGetInt32(
                out int bodyId)
        )
        {
            return null;
        }


        string? name =
            TryGetString(
                destinationElement,
                "Name");


        return new EliteStatusDestination(
            SystemAddress:
                systemAddress,
            BodyId:
                bodyId,
            Name:
                name);
    }


    private static double? TryGetDouble(
        JsonElement root,
        string propertyName)
    {
        if (
            root.TryGetProperty(
                propertyName,
                out JsonElement element) &&
            element.TryGetDouble(
                out double value))
        {
            return value;
        }

        return null;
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