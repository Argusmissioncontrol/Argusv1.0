using System.Text.Json;
using Argus.Core.Cognition.Concepts;

namespace Argus.Core.Cognition.Understanding;

/// <summary>
/// FM-032:
///
/// Converts fresh first-stage ScanOrganic evidence into exact biological
/// species/value Understanding.
///
/// Only ScanType=Log establishes the confirmation transition handled here.
///
/// Sample and Analyse are later sampling-progress evidence. Reinterpreting them
/// as fresh species confirmation would allow ARGUS to repeat the same semantic
/// discovery at 2 / 3 and 3 / 3.
///
/// This resolver:
///
/// - reads only supplied fresh Observations;
/// - preserves Frontier raw species identity;
/// - uses ExobiologyValueCatalogue only as specialist value knowledge;
/// - does not perform Judgement;
/// - does not decide whether to communicate;
/// - does not claim completed sampling or sale value.
/// </summary>
public sealed class ConfirmedBiologicalSpeciesValueResolver
{
    public ConfirmedBiologicalSpeciesValueUnderstanding? Resolve(
        IReadOnlyList<Observation> observations)
    {
        ArgumentNullException.ThrowIfNull(
            observations);


        ConfirmedBiologicalSpeciesValueUnderstanding? latest =
            null;


        foreach (Observation observation in observations)
        {
            if (!observation.EventName.Equals(
                    "ScanOrganic",
                    StringComparison.Ordinal))
            {
                continue;
            }


            ConfirmedBiologicalSpeciesValueUnderstanding? candidate =
                ResolveObservation(
                    observation);


            if (candidate is null)
            {
                continue;
            }


            if (
                latest is null ||
                candidate.ObservedAtUtc >
                    latest.ObservedAtUtc
            )
            {
                latest =
                    candidate;
            }
        }


        return latest;
    }


    private static ConfirmedBiologicalSpeciesValueUnderstanding?
        ResolveObservation(
            Observation observation)
    {
        JsonDocument document;


        try
        {
            document =
                JsonDocument.Parse(
                    observation.RawData);
        }
        catch (JsonException)
        {
            return null;
        }


        using (document)
        {
            JsonElement root =
                document.RootElement;


            if (
                !TryGetString(
                    root,
                    "ScanType",
                    out string scanType) ||
                !scanType.Equals(
                    "Log",
                    StringComparison.OrdinalIgnoreCase)
            )
            {
                return null;
            }


            if (!TryGetString(
                    root,
                    "Species",
                    out string speciesId))
            {
                return null;
            }


            string speciesName =
                CommanderBriefing.Unknown;


            if (TryGetString(
                    root,
                    "Species_Localised",
                    out string localizedSpecies))
            {
                speciesName =
                    localizedSpecies;
            }


            ExobiologyValueEntry? catalogueEntry =
                ExobiologyValueCatalogue.Find(
                    speciesId);


            return new ConfirmedBiologicalSpeciesValueUnderstanding(
                SpeciesId:
                    speciesId,
                SpeciesName:
                    speciesName,
                CatalogueSpeciesName:
                    catalogueEntry?.SpeciesName,
                CatalogueBaseValue:
                    catalogueEntry?.BaseValue,
                ObservedAtUtc:
                    observation.Timestamp);
        }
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
                JsonValueKind.String
        )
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
