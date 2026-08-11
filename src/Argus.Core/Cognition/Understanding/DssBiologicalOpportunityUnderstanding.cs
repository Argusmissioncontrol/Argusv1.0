namespace Argus.Core.Cognition.Understanding;

/// <summary>
/// One known specialist species candidate for a DSS-confirmed biological genus.
///
/// Candidate status is prediction Understanding.
///
/// It is not Frontier proof that this species is present.
///
/// CatalogueBaseValue is trusted specialist base-value knowledge when ARGUS
/// possesses it. It is not a realized Vista Genomics transaction value.
/// </summary>
public sealed record BiologicalOpportunitySpeciesCandidate(
    ExobiologyGenus Genus,
    string SpeciesId,
    string SpeciesName,
    ExobiologyOccurrenceMatchStatus MatchStatus,
    ExobiologyOccurrenceConfidence Confidence,
    int? CatalogueBaseValue);


/// <summary>
/// ARGUS's bounded-or-partial species opportunity Understanding for one
/// DSS-confirmed genus.
///
/// DSS establishes the genus.
///
/// Specialist occurrence Knowledge proposes possible species.
///
/// SpecialistCoverageComplete answers whether ARGUS may treat the known species
/// set as exhaustive.
///
/// Minimum/MaximumCatalogueBaseValue remain null whenever the candidate set is
/// not genuinely bounded.
/// </summary>
public sealed record BiologicalOpportunityGenusUnderstanding(
    string GenusId,
    string GenusName,
    ExobiologyGenus Genus,
    IReadOnlyList<BiologicalOpportunitySpeciesCandidate> KnownCandidates,
    bool SpecialistCoverageComplete,
    bool HasKnowledgeConflict,
    int? MinimumCatalogueBaseValue,
    int? MaximumCatalogueBaseValue);


/// <summary>
/// FM-031 DSS Biological Opportunity Understanding.
///
/// A fresh DSS genus change supplies the semantic trigger.
///
/// BiologicalSurveyKnowledge supplies confirmed genus truth.
///
/// BodyEnvironmentKnowledge supplies accepted Frontier environmental facts.
///
/// ExobiologyOccurrenceCatalogue supplies specialist predictive Knowledge.
///
/// ExobiologyValueCatalogue supplies trusted catalogue base values.
///
/// This record deliberately does not:
///
/// - claim DSS confirmed a species;
/// - invent a species from an incomplete catalogue;
/// - invent rarity or First Logged status;
/// - claim a completed sample;
/// - claim a sale payout;
/// - infer Commander landing intent;
/// - perform Judgement;
/// - decide whether ARGUS should speak.
///
/// A body-level min/max is emitted only when EVERY confirmed genus has a
/// complete, non-conflicting, valued candidate set.
/// </summary>
public sealed record DssBiologicalOpportunityUnderstanding(
    BodyBiologyKey BodyKey,
    string BodyName,
    int? BiologicalSignalCount,
    IReadOnlyList<BiologicalOpportunityGenusUnderstanding> Genuses,
    bool IsBodyValueRangeBounded,
    bool HasKnowledgeConflict,
    int? MinimumCatalogueBaseValue,
    int? MaximumCatalogueBaseValue);
