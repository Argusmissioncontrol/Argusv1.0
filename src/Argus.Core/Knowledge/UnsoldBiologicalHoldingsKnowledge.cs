using System.Globalization;
using System.Text.Json;

namespace Argus.Core;

/// <summary>
/// Owns reconstructed completed-but-unsold biological holdings.
///
/// Frontier evidence path:
///
/// ScanOrganic:Analyse
///     -> one completed holding occurrence
///
/// Died
///     -> completed carried biological holdings are lost
///
/// SellOrganicData.BioData[]
///     -> remove one matching completed occurrence per sale row
///
/// Holdings are occurrence-based rather than species-deduplicated because the
/// same species / variant may legitimately be held more than once.
///
/// This component deliberately does not own:
///
/// - current Genetic Sampler progress;
/// - Vista realized Value / Bonus transaction Knowledge;
/// - Commander credit balance;
/// - Judgement about whether carried value deserves communication.
/// </summary>
public sealed class UnsoldBiologicalHoldingsKnowledge
{
    private readonly HashSet<string> _observedEvidence =
        new(
            StringComparer.Ordinal);


    private readonly List<UnsoldBiologicalHolding> _holdings =
        [];


    public IReadOnlyList<UnsoldBiologicalHolding> Holdings =>
        new List<UnsoldBiologicalHolding>(
            _holdings);


    public int Count =>
        _holdings.Count;


    public bool AllCatalogueValuesKnown =>
        _holdings.All(
            holding =>
                holding.CatalogueBaseValue.HasValue);


    public long KnownCatalogueBaseSubtotal
    {
        get
        {
            long total =
                0;


            foreach (UnsoldBiologicalHolding holding in
                     _holdings)
            {
                if (holding.CatalogueBaseValue.HasValue)
                {
                    total +=
                        holding.CatalogueBaseValue.Value;
                }
            }


            return total;
        }
    }


    /// <summary>
    /// Exact deterministic catalogue-base subtotal when every reconstructed
    /// holding has trusted catalogue value Knowledge.
    ///
    /// Null means at least one completed holding lacks a trusted catalogue
    /// value, so ARGUS must not present the known subtotal as the complete
    /// carried base value.
    /// </summary>
    public long? ExpectedCatalogueBaseValue =>
        AllCatalogueValuesKnown
            ? KnownCatalogueBaseSubtotal
            : null;


    /// <summary>
    /// Observe chronological Frontier journal evidence.
    ///
    /// Overlapping replay is idempotent through exact evidence deduplication.
    /// Full historical recovery should occur before subsequent bounded live
    /// replay.
    /// </summary>
    public void Observe(
        IEnumerable<string> journalLines)
    {
        foreach (string line in journalLines)
        {
            if (
                line.IndexOf(
                    "ScanOrganic",
                    StringComparison.Ordinal) < 0 &&
                line.IndexOf(
                    "SellOrganicData",
                    StringComparison.Ordinal) < 0 &&
                line.IndexOf(
                    "\"event\":\"Died\"",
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
                        out string eventName))
                {
                    continue;
                }


                switch (eventName)
                {
                    case "ScanOrganic":
                        ObserveScanOrganic(
                            root);
                        break;

                    case "SellOrganicData":
                        ReconcileSale(
                            root);
                        break;

                    case "Died":
                        _holdings.Clear();
                        break;

                    default:
                        continue;
                }


                _observedEvidence.Add(
                    line);
            }
        }
    }


    private void ObserveScanOrganic(
        JsonElement root)
    {
        if (
            !TryGetString(
                root,
                "ScanType",
                out string scanType) ||
            !string.Equals(
                scanType,
                "Analyse",
                StringComparison.Ordinal))
        {
            return;
        }


        string genusId =
            GetStringOrUnknown(
                root,
                "Genus");

        string genus =
            GetStringOrUnknown(
                root,
                "Genus_Localised");

        string speciesId =
            GetStringOrUnknown(
                root,
                "Species");

        string species =
            GetStringOrUnknown(
                root,
                "Species_Localised");

        string variantId =
            GetStringOrUnknown(
                root,
                "Variant");

        string variant =
            GetStringOrUnknown(
                root,
                "Variant_Localised");


        ExobiologyValueEntry? catalogueEntry =
            speciesId == CommanderBriefing.Unknown
                ? null
                : ExobiologyValueCatalogue.Find(
                    speciesId);


        string? resolverId =
            genusId == CommanderBriefing.Unknown
                ? null
                : genusId;

        string? resolverName =
            genus == CommanderBriefing.Unknown
                ? null
                : genus;


        _holdings.Add(
            new UnsoldBiologicalHolding(
                GetObservedAtUtc(
                    root),
                genusId,
                genus,
                ExobiologyGenusResolver.Resolve(
                    resolverId,
                    resolverName),
                speciesId,
                species,
                variantId,
                variant,
                catalogueEntry?.BaseValue));
    }


    private void ReconcileSale(
        JsonElement root)
    {
        if (
            !root.TryGetProperty(
                "BioData",
                out JsonElement bioData) ||
            bioData.ValueKind !=
                JsonValueKind.Array)
        {
            return;
        }


        foreach (JsonElement soldRecord in
                 bioData.EnumerateArray())
        {
            int matchingIndex =
                FindMatchingHoldingIndex(
                    soldRecord);


            if (matchingIndex >= 0)
            {
                _holdings.RemoveAt(
                    matchingIndex);
            }
        }
    }


    private int FindMatchingHoldingIndex(
        JsonElement soldRecord)
    {
        string soldSpeciesId =
            GetStringOrUnknown(
                soldRecord,
                "Species");

        string soldSpecies =
            GetStringOrUnknown(
                soldRecord,
                "Species_Localised");

        string soldVariantId =
            GetStringOrUnknown(
                soldRecord,
                "Variant");

        string soldVariant =
            GetStringOrUnknown(
                soldRecord,
                "Variant_Localised");


        for (int index = 0;
             index < _holdings.Count;
             index++)
        {
            UnsoldBiologicalHolding holding =
                _holdings[index];


            if (
                soldSpeciesId != CommanderBriefing.Unknown)
            {
                if (
                    !Equivalent(
                        holding.SpeciesId,
                        soldSpeciesId))
                {
                    continue;
                }


                if (
                    soldVariantId != CommanderBriefing.Unknown &&
                    !Equivalent(
                        holding.VariantId,
                        soldVariantId))
                {
                    continue;
                }


                return index;
            }


            if (
                soldSpecies == CommanderBriefing.Unknown ||
                !Equivalent(
                    holding.Species,
                    soldSpecies))
            {
                continue;
            }


            if (
                soldVariant != CommanderBriefing.Unknown &&
                !Equivalent(
                    holding.Variant,
                    soldVariant))
            {
                continue;
            }


            return index;
        }


        return -1;
    }


    private static bool Equivalent(
        string left,
        string right)
    {
        return string.Equals(
            left,
            right,
            StringComparison.OrdinalIgnoreCase);
    }


    private static string GetStringOrUnknown(
        JsonElement root,
        string propertyName)
    {
        return TryGetString(
                root,
                propertyName,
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
                out string timestamp))
        {
            return null;
        }


        if (
            DateTimeOffset.TryParse(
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
