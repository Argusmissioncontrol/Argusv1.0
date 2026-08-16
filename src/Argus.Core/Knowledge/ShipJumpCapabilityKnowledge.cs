using System.Globalization;
using System.Text.Json;

namespace Argus.Core;


/// <summary>
/// BSR-05.
///
/// Owns the latest authoritative ordinary ship jump-capability fact supplied
/// directly by Frontier Loadout journal evidence.
///
/// Accepted evidence:
///
/// Loadout
///     -> ShipID
///     -> Ship
///     -> MaxJumpRange
///
/// The latest accepted Loadout establishes Current.
///
/// This component deliberately does not:
///
/// - calculate jump range from FSD modules;
/// - calculate jump range from mass, cargo or fuel;
/// - infer ordinary range from historical FSDJump distance;
/// - fold JetConeBoost into ordinary reported capability;
/// - model current fuel-limited reachability;
/// - perform route planning;
/// - perform Judgement;
/// - grant navigation authority.
///
/// Frontier journal replay remains the authoritative recovery source.
///
/// Evidence freshness and semantic-change freshness remain separate:
///
/// - repeated identical newer Loadout evidence advances ObservedAtUtc;
/// - ChangedAtUtc advances only when ship identity/type or reported range
///   changes;
/// - stale Loadout evidence cannot overwrite newer accepted truth.
///
/// A usable timestamp is required because this Knowledge specifically owns the
/// latest authoritative Loadout capability. Without temporal evidence ARGUS
/// cannot truthfully decide that a Loadout is current.
/// </summary>
public sealed class ShipJumpCapabilityKnowledge
{
    public ShipJumpCapabilityFact? Current
    {
        get;
        private set;
    }


    /// <summary>
    /// Observe Frontier journal evidence.
    ///
    /// Only complete, timestamped Loadout capability evidence is accepted.
    ///
    /// Missing or malformed evidence remains Unknown and does not erase an
    /// already established capability fact.
    /// </summary>
    public void Observe(
        IEnumerable<string> journalLines)
    {
        foreach (string line in journalLines)
        {
            // This is a performance gate only.
            //
            // The parsed event field remains authoritative below.

            if (
                line.IndexOf(
                    "Loadout",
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


                if (
                    !TryGetString(
                        root,
                        "event",
                        out string eventName) ||
                    !eventName.Equals(
                        "Loadout",
                        StringComparison.Ordinal)
                )
                {
                    continue;
                }


                if (
                    !root.TryGetProperty(
                        "ShipID",
                        out JsonElement shipIdProperty) ||
                    !shipIdProperty.TryGetInt64(
                        out long shipId)
                )
                {
                    continue;
                }


                // ShipID zero is legitimate Frontier ship identity evidence.
                //
                // Do not reject it as an unset/default value.


                if (!TryGetString(
                        root,
                        "Ship",
                        out string shipType))
                {
                    continue;
                }


                if (!TryGetFinitePositiveDouble(
                        root,
                        "MaxJumpRange",
                        out double reportedMaxJumpRangeLy))
                {
                    continue;
                }


                if (!TryGetObservedAtUtc(
                        root,
                        out DateTimeOffset observedAtUtc))
                {
                    continue;
                }


                ProcessLoadout(
                    shipId,
                    shipType,
                    reportedMaxJumpRangeLy,
                    observedAtUtc);
            }
        }
    }


    private void ProcessLoadout(
        long shipId,
        string shipType,
        double reportedMaxJumpRangeLy,
        DateTimeOffset observedAtUtc)
    {
        if (Current is null)
        {
            Current =
                new ShipJumpCapabilityFact(
                    ShipId:
                        shipId,
                    ShipType:
                        shipType,
                    ReportedMaxJumpRangeLy:
                        reportedMaxJumpRangeLy,
                    ObservedAtUtc:
                        observedAtUtc,
                    ChangedAtUtc:
                        observedAtUtc);

            return;
        }


        if (observedAtUtc < Current.ObservedAtUtc)
        {
            return;
        }


        bool meaningChanged =
            Current.ShipId !=
                shipId ||
            !Current.ShipType.Equals(
                shipType,
                StringComparison.Ordinal) ||
            Current.ReportedMaxJumpRangeLy !=
                reportedMaxJumpRangeLy;


        DateTimeOffset changedAtUtc =
            meaningChanged
                ? observedAtUtc
                : Current.ChangedAtUtc;


        Current =
            new ShipJumpCapabilityFact(
                ShipId:
                    shipId,
                ShipType:
                    shipType,
                ReportedMaxJumpRangeLy:
                    reportedMaxJumpRangeLy,
                ObservedAtUtc:
                    observedAtUtc,
                ChangedAtUtc:
                    changedAtUtc);
    }


    private static bool TryGetObservedAtUtc(
        JsonElement root,
        out DateTimeOffset observedAtUtc)
    {
        observedAtUtc =
            default;


        if (!TryGetString(
                root,
                "timestamp",
                out string timestamp))
        {
            return false;
        }


        return DateTimeOffset.TryParse(
            timestamp,
            CultureInfo.InvariantCulture,
            DateTimeStyles.AssumeUniversal |
            DateTimeStyles.AdjustToUniversal,
            out observedAtUtc);
    }


    private static bool TryGetFinitePositiveDouble(
        JsonElement root,
        string propertyName,
        out double value)
    {
        value =
            default;


        if (
            !root.TryGetProperty(
                propertyName,
                out JsonElement property) ||
            property.ValueKind !=
                JsonValueKind.Number ||
            !property.TryGetDouble(
                out value)
        )
        {
            return false;
        }


        return
            double.IsFinite(
                value) &&
            value > 0.0;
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