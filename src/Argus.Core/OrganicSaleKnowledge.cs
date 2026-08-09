using System.Globalization;
using System.Text.Json;

namespace Argus.Core;

/// <summary>
/// Operation CODEX V:
///
/// Owns realized biological sale transaction Knowledge reconstructed directly
/// from Frontier SellOrganicData journal evidence.
///
/// This component preserves:
///
/// - raw biological identity;
/// - localized biological labels;
/// - semantic Odyssey genus where known;
/// - Frontier Value;
/// - Frontier Bonus;
/// - realized payout;
/// - market;
/// - observation time.
///
/// It deliberately does not:
///
/// - replace the specialist value catalogue;
/// - infer missing monetary values;
/// - mutate CommanderState;
/// - treat estimated value as realized value.
///
/// Exact journal evidence is deduplicated so overlapping history replay is
/// idempotent.
/// </summary>
public sealed class OrganicSaleKnowledge
{
    private readonly HashSet<string> _observedEvidence =
        new(
            StringComparer.Ordinal);


    private readonly List<OrganicSaleTransaction> _transactions =
        [];


    public IReadOnlyList<OrganicSaleTransaction> Transactions =>
        new List<OrganicSaleTransaction>(
            _transactions);


    public void Observe(
        IEnumerable<string> journalLines)
    {
        foreach (string line in journalLines)
        {
            if (
                line.IndexOf(
                    "SellOrganicData",
                    StringComparison.Ordinal) < 0)
            {
                continue;
            }


            if (_observedEvidence.Contains(
                    line))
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
                    eventName != "SellOrganicData")
                {
                    continue;
                }


                IReadOnlyList<OrganicSaleRecord> records =
                    ReadRecords(
                        root);


                if (records.Count == 0)
                {
                    continue;
                }


                _transactions.Add(
                    new OrganicSaleTransaction(
                        GetObservedAtUtc(
                            root),
                        GetMarketId(
                            root),
                        records));


                _observedEvidence.Add(
                    line);
            }
        }
    }


    private static IReadOnlyList<OrganicSaleRecord> ReadRecords(
        JsonElement root)
    {
        if (
            !root.TryGetProperty(
                "BioData",
                out JsonElement bioData) ||
            bioData.ValueKind !=
                JsonValueKind.Array)
        {
            return Array.Empty<OrganicSaleRecord>();
        }


        var records =
            new List<OrganicSaleRecord>();


        foreach (JsonElement biological in
                 bioData.EnumerateArray())
        {
            string genusId =
                GetStringOrUnknown(
                    biological,
                    "Genus");

            string genus =
                GetStringOrUnknown(
                    biological,
                    "Genus_Localised");

            string speciesId =
                GetStringOrUnknown(
                    biological,
                    "Species");

            string species =
                GetStringOrUnknown(
                    biological,
                    "Species_Localised");

            string variantId =
                GetStringOrUnknown(
                    biological,
                    "Variant");

            string variant =
                GetStringOrUnknown(
                    biological,
                    "Variant_Localised");


            string? resolverId =
                genusId == CommanderBriefing.Unknown
                    ? null
                    : genusId;

            string? resolverName =
                genus == CommanderBriefing.Unknown
                    ? null
                    : genus;


            records.Add(
                new OrganicSaleRecord(
                    genusId,
                    genus,
                    ExobiologyGenusResolver.Resolve(
                        resolverId,
                        resolverName),
                    speciesId,
                    species,
                    variantId,
                    variant,
                    GetInt64(
                        biological,
                        "Value"),
                    GetInt64(
                        biological,
                        "Bonus")));
        }


        return records;
    }


    private static string GetStringOrUnknown(
        JsonElement root,
        string propertyName)
    {
        if (TryGetString(
                root,
                propertyName,
                out string value))
        {
            return value;
        }


        return CommanderBriefing.Unknown;
    }


    private static long? GetInt64(
        JsonElement root,
        string propertyName)
    {
        if (
            root.TryGetProperty(
                propertyName,
                out JsonElement property) &&
            property.TryGetInt64(
                out long value))
        {
            return value;
        }


        return null;
    }


    private static long? GetMarketId(
        JsonElement root)
    {
        return GetInt64(
            root,
            "MarketID");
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
                out DateTimeOffset result))
        {
            return result;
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