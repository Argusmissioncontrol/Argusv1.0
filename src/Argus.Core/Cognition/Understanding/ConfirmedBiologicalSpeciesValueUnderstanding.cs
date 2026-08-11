namespace Argus.Core.Cognition.Understanding;

/// <summary>
/// FM-032:
///
/// Semantic Understanding established when fresh Frontier ScanOrganic evidence
/// confirms exact biological species identity and ARGUS can relate that exact
/// identity to its specialist exobiology value catalogue.
///
/// Frontier establishes:
///
///     SpeciesId
///     SpeciesName
///
/// Specialist catalogue knowledge may establish:
///
///     CatalogueSpeciesName
///     CatalogueBaseValue
///
/// These remain distinct evidence domains.
///
/// Exact species identity does not establish:
///
/// - completed 3 / 3 sampling;
/// - realized sale value;
/// - First Logged status or bonus;
/// - rarity.
///
/// A null CatalogueBaseValue means the exact species is confirmed but ARGUS
/// does not possess a trusted value entry for it.
/// </summary>
public sealed record ConfirmedBiologicalSpeciesValueUnderstanding(
    string SpeciesId,
    string SpeciesName,
    string? CatalogueSpeciesName,
    int? CatalogueBaseValue,
    DateTimeOffset ObservedAtUtc)
{
    public bool HasKnownCatalogueValue =>
        CatalogueBaseValue.HasValue;
}
