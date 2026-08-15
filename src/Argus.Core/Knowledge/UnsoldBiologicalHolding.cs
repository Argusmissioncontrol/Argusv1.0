namespace Argus.Core;

/// <summary>
/// One completed biological holding reconstructed from Frontier
/// ScanOrganic:Analyse evidence.
///
/// This is unsold expedition Knowledge.
///
/// It is deliberately not:
///
/// - current Genetic Sampler progress;
/// - realized Vista Genomics transaction truth;
/// - authoritative First Logged eligibility.
///
/// Body provenance is intentionally not represented in this first capability
/// because SellOrganicData does not return originating BodyID and therefore
/// cannot always reconcile duplicate biological identities back to a body
/// without invention.
/// </summary>
public sealed record UnsoldBiologicalHolding(
    DateTimeOffset? ObservedAtUtc,
    string GenusId,
    string Genus,
    ExobiologyGenus GenusType,
    string SpeciesId,
    string Species,
    string VariantId,
    string Variant,
    int? CatalogueBaseValue);
