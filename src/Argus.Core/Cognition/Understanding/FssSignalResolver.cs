using System.Text.Json;
using Argus.Core.Cognition.Concepts;

namespace Argus.Core.Cognition.Understanding;

// -----------------------------------------------------------------------------
// FM-036.
//
// Converts fresh authoritative FSSSignalDiscovered observations into bounded
// semantic Understanding.
//
// Classification is based on raw Frontier identifiers observed in real Commander
// journal evidence.
//
// Friendly/localised text is retained for diagnostics but is not required to
// invent semantic identity.
//
// Important:
//
//     recognised
//         !=
//     noteworthy
//         !=
//     recommendation
//         !=
//     communication
//
// This resolver does not:
//
// - read historical journal files;
// - persist World Knowledge;
// - interpret Commander intent;
// - interpret numeric ThreatLevel into ARGUS danger;
// - infer USS contents, payout or material value;
// - perform Context;
// - perform Judgement;
// - generate dialogue.
// -----------------------------------------------------------------------------

public sealed class FssSignalResolver
{
    public IReadOnlyList<FssSignalUnderstanding> Resolve(
        IEnumerable<Observation> observations)
    {
        ArgumentNullException.ThrowIfNull(
            observations);


        var results =
            new List<FssSignalUnderstanding>();


        foreach (Observation observation in observations)
        {
            if (!string.Equals(
                    observation.EventName,
                    "FSSSignalDiscovered",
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


    private static FssSignalUnderstanding ResolveObservation(
        Observation observation)
    {
        long? systemAddress =
            null;

        string? signalType =
            null;

        string? signalName =
            null;

        string? signalNameLocalised =
            null;

        string? ussType =
            null;

        string? ussTypeLocalised =
            null;

        int? threatLevel =
            null;

        double? timeRemaining =
            null;

        string? spawningFaction =
            null;

        string? spawningFactionLocalised =
            null;

        string? spawningState =
            null;

        string? spawningStateLocalised =
            null;

        string? spawningPower =
            null;

        string? opposingPower =
            null;

        bool? isStation =
            null;


        try
        {
            using JsonDocument document =
                JsonDocument.Parse(
                    observation.RawData);

            JsonElement root =
                document.RootElement;


            systemAddress =
                TryGetInt64(
                    root,
                    "SystemAddress");

            signalType =
                TryGetString(
                    root,
                    "SignalType");

            signalName =
                TryGetString(
                    root,
                    "SignalName");

            signalNameLocalised =
                TryGetString(
                    root,
                    "SignalName_Localised");

            ussType =
                TryGetString(
                    root,
                    "USSType");

            ussTypeLocalised =
                TryGetString(
                    root,
                    "USSType_Localised");

            threatLevel =
                TryGetInt32(
                    root,
                    "ThreatLevel");

            timeRemaining =
                TryGetDouble(
                    root,
                    "TimeRemaining");

            spawningFaction =
                TryGetString(
                    root,
                    "SpawningFaction");

            spawningFactionLocalised =
                TryGetString(
                    root,
                    "SpawningFaction_Localised");

            spawningState =
                TryGetString(
                    root,
                    "SpawningState");

            spawningStateLocalised =
                TryGetString(
                    root,
                    "SpawningState_Localised");

            spawningPower =
                TryGetString(
                    root,
                    "SpawningPower");

            opposingPower =
                TryGetString(
                    root,
                    "OpposingPower");

            isStation =
                TryGetBoolean(
                    root,
                    "IsStation");
        }
        catch (JsonException)
        {
            // The occurrence itself remains known because Perception supplied
            // FSSSignalDiscovered.
            //
            // Malformed raw evidence cannot establish a more specific meaning.
        }


        (
            FssSignalDomain domain,
            FssSignalKind kind
        ) =
            Classify(
                signalType,
                signalName,
                ussType);


        return new FssSignalUnderstanding(
            SystemAddress:
                systemAddress,
            Domain:
                domain,
            Kind:
                kind,
            SignalType:
                signalType,
            SignalName:
                signalName,
            SignalNameLocalised:
                signalNameLocalised,
            UssType:
                ussType,
            UssTypeLocalised:
                ussTypeLocalised,
            ThreatLevel:
                threatLevel,
            TimeRemaining:
                timeRemaining,
            SpawningFaction:
                spawningFaction,
            SpawningFactionLocalised:
                spawningFactionLocalised,
            SpawningState:
                spawningState,
            SpawningStateLocalised:
                spawningStateLocalised,
            SpawningPower:
                spawningPower,
            OpposingPower:
                opposingPower,
            IsStation:
                isStation,
            ObservedAtUtc:
                observation.Timestamp);
    }


    private static (
        FssSignalDomain Domain,
        FssSignalKind Kind
    ) Classify(
        string? signalType,
        string? signalName,
        string? ussType)
    {
        if (string.IsNullOrWhiteSpace(
                signalType))
        {
            return (
                FssSignalDomain.Unknown,
                FssSignalKind.Unknown);
        }


        if (string.Equals(
                signalType,
                "FleetCarrier",
                StringComparison.Ordinal))
        {
            return (
                FssSignalDomain.Infrastructure,
                FssSignalKind.FleetCarrier);
        }


        // Frontier exposes multiple station-shape SignalType values such as:
        //
        // StationCoriolis
        // StationDodec
        // StationBernalSphere
        //
        // Preserve the exact raw type while grouping the semantic meaning.

        if (signalType.StartsWith(
                "Station",
                StringComparison.Ordinal))
        {
            return (
                FssSignalDomain.Infrastructure,
                FssSignalKind.Station);
        }


        switch (signalType)
        {
            case "Outpost":
                return (
                    FssSignalDomain.Infrastructure,
                    FssSignalKind.Outpost);

            case "Installation":
                return (
                    FssSignalDomain.Infrastructure,
                    FssSignalKind.Installation);

            case "Megaship":
                return (
                    FssSignalDomain.Infrastructure,
                    FssSignalKind.Megaship);

            case "NavBeacon":
                return (
                    FssSignalDomain.Infrastructure,
                    FssSignalKind.NavBeacon);

            case "ResourceExtraction":
                return (
                    FssSignalDomain.ActivitySite,
                    FssSignalKind.ResourceExtractionSite);

            case "Combat":
                return (
                    FssSignalDomain.ActivitySite,
                    IsKnownConflictZone(
                        signalName)
                        ? FssSignalKind.ConflictZone
                        : FssSignalKind.Unknown);

            case "USS":
                return (
                    FssSignalDomain.TransientUss,
                    ClassifyUss(
                        signalName,
                        ussType));

            case "Codex":
                return (
                    FssSignalDomain.Phenomenon,
                    string.Equals(
                        signalName,
                        "$Fixed_Event_Life_Cloud;",
                        StringComparison.Ordinal)
                        ? FssSignalKind.NotableStellarPhenomenon
                        : FssSignalKind.Unknown);

            default:
                return (
                    FssSignalDomain.Unknown,
                    FssSignalKind.Unknown);
        }
    }


    private static FssSignalKind ClassifyUss(
        string? signalName,
        string? ussType)
    {
        return ussType switch
        {
            "$USS_Type_DistressSignal;" =>
                FssSignalKind.DistressCall,

            // The Commander's journal evidence associates this raw pair with
            // Degraded emissions.
            //
            // Do not turn every hypothetical future Salvage subtype into the
            // same meaning without evidence.

            "$USS_Type_Salvage;"
                when string.Equals(
                    signalName,
                    "$USS_DegradedEmissions;",
                    StringComparison.Ordinal) =>
                        FssSignalKind.DegradedEmissions,

            // Frontier's raw SignalName may still say HighGradeEmissions for
            // Encoded emissions.
            //
            // USSType is therefore the discriminating evidence here.

            "$USS_Type_ValuableSalvage;" =>
                FssSignalKind.EncodedEmissions,

            "$USS_Type_VeryValuableSalvage;" =>
                FssSignalKind.HighGradeEmissions,

            "$USS_Type_WeaponsFire;" =>
                FssSignalKind.WeaponsFire,

            "$USS_Type_Convoy;" =>
                FssSignalKind.ConvoyDispersal,

            "$USS_Type_Ceremonial;" =>
                FssSignalKind.CeremonialComms,

            "$USS_Type_PowerEmissions;" =>
                FssSignalKind.PowerWreckage,

            "$USS_Type_PowerConvoy;" =>
                FssSignalKind.PowerConvoy,

            "$USS_Type_PowerWeaponsFire;" =>
                FssSignalKind.PowerWeaponsFire,

            "$USS_Type_PowerplayConvoyDistressSignal;" =>
                FssSignalKind.PowerConvoyDistress,

            "$USS_Type_NonHuman;" =>
                FssSignalKind.NonHumanSignal,

            _ =>
                FssSignalKind.Unknown
        };
    }


    private static bool IsKnownConflictZone(
        string? signalName)
    {
        return
            signalName?.StartsWith(
                "$Warzone_",
                StringComparison.Ordinal) ==
            true;
    }


    private static string? TryGetString(
        JsonElement root,
        string propertyName)
    {
        if (
            !root.TryGetProperty(
                propertyName,
                out JsonElement property) ||
            property.ValueKind !=
                JsonValueKind.String
        )
        {
            return null;
        }


        // Preserve explicit empty strings.
        //
        // Some real Frontier USS evidence contains fields such as:
        //
        //     "SpawningState":""
        //
        // Missing and explicitly empty evidence are not silently rewritten into
        // one another here.

        return property.GetString();
    }


    private static int? TryGetInt32(
        JsonElement root,
        string propertyName)
    {
        if (
            root.TryGetProperty(
                propertyName,
                out JsonElement property) &&
            property.TryGetInt32(
                out int value)
        )
        {
            return value;
        }


        return null;
    }


    private static long? TryGetInt64(
        JsonElement root,
        string propertyName)
    {
        if (
            root.TryGetProperty(
                propertyName,
                out JsonElement property) &&
            property.TryGetInt64(
                out long value)
        )
        {
            return value;
        }


        return null;
    }


    private static double? TryGetDouble(
        JsonElement root,
        string propertyName)
    {
        if (
            root.TryGetProperty(
                propertyName,
                out JsonElement property) &&
            property.TryGetDouble(
                out double value)
        )
        {
            return value;
        }


        return null;
    }


    private static bool? TryGetBoolean(
        JsonElement root,
        string propertyName)
    {
        if (!root.TryGetProperty(
                propertyName,
                out JsonElement property))
        {
            return null;
        }


        if (
            property.ValueKind ==
            JsonValueKind.True
        )
        {
            return true;
        }


        if (
            property.ValueKind ==
            JsonValueKind.False
        )
        {
            return false;
        }


        return null;
    }
}