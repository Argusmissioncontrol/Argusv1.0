namespace Argus.Core.Cognition.Understanding;

/// <summary>
/// FM-031:
///
/// Interprets a freshly changed DSS biological-genus result against accepted
/// environmental World Knowledge and ARGUS-owned specialist exobiology
/// Knowledge.
///
/// Freshness is inherited from BiologicalSurveyUpdateUnderstanding.
///
/// This resolver does not parse journal telemetry directly.
///
/// Frontier genus truth always outranks specialist prediction.
///
/// If specialist Knowledge cannot completely explain a confirmed genus, ARGUS
/// preserves uncertainty rather than rejecting Frontier evidence.
/// </summary>
public sealed class DssBiologicalOpportunityResolver
{
    private static readonly ExobiologyOccurrenceContextResolver
        OccurrenceContextResolver =
            new();


    public DssBiologicalOpportunityUnderstanding? Resolve(
        BiologicalSurveyUpdateUnderstanding surveyUpdate,
        BodyEnvironmentKnowledge bodyEnvironment)
    {
        ArgumentNullException.ThrowIfNull(
            surveyUpdate);

        ArgumentNullException.ThrowIfNull(
            bodyEnvironment);


        if (
            surveyUpdate.Kind !=
            BiologicalSurveyUpdateKind.SurveyedGenusesConfirmed
        )
        {
            return null;
        }


        if (surveyUpdate.SurveyedGenuses.Count == 0)
        {
            return null;
        }


        BodyEnvironmentFacts? environment =
            bodyEnvironment.Find(
                surveyUpdate.BodyKey.SystemAddress,
                surveyUpdate.BodyKey.BodyId);


        if (environment is null)
        {
            return null;
        }


        var genusUnderstandings =
            new List<BiologicalOpportunityGenusUnderstanding>();


        foreach (SurveyedBiologicalGenus surveyedGenus in
                 surveyUpdate.SurveyedGenuses)
        {
            genusUnderstandings.Add(
                ResolveGenus(
                    surveyedGenus,
                    environment));
        }


        bool hasKnowledgeConflict =
            genusUnderstandings.Any(
                genus =>
                    genus.HasKnowledgeConflict);


        bool bodyRangeBounded =
            genusUnderstandings.Count > 0 &&
            !hasKnowledgeConflict &&
            genusUnderstandings.All(
                genus =>
                    genus.SpecialistCoverageComplete &&
                    genus.MinimumCatalogueBaseValue.HasValue &&
                    genus.MaximumCatalogueBaseValue.HasValue);


        int? bodyMinimum =
            bodyRangeBounded
                ? genusUnderstandings.Sum(
                    genus =>
                        genus.MinimumCatalogueBaseValue!.Value)
                : null;


        int? bodyMaximum =
            bodyRangeBounded
                ? genusUnderstandings.Sum(
                    genus =>
                        genus.MaximumCatalogueBaseValue!.Value)
                : null;


        return new DssBiologicalOpportunityUnderstanding(
            BodyKey:
                surveyUpdate.BodyKey,
            BodyName:
                surveyUpdate.BodyName,
            BiologicalSignalCount:
                surveyUpdate.BiologicalSignalCount,
            Genuses:
                genusUnderstandings,
            IsBodyValueRangeBounded:
                bodyRangeBounded,
            HasKnowledgeConflict:
                hasKnowledgeConflict,
            MinimumCatalogueBaseValue:
                bodyMinimum,
            MaximumCatalogueBaseValue:
                bodyMaximum);
    }


    private static BiologicalOpportunityGenusUnderstanding ResolveGenus(
        SurveyedBiologicalGenus surveyedGenus,
        BodyEnvironmentFacts environment)
    {
        if (
            surveyedGenus.GenusType ==
            ExobiologyGenus.Unknown
        )
        {
            return new BiologicalOpportunityGenusUnderstanding(
                GenusId:
                    surveyedGenus.GenusId,
                GenusName:
                    surveyedGenus.Genus,
                Genus:
                    surveyedGenus.GenusType,
                KnownCandidates:
                    Array.Empty<BiologicalOpportunitySpeciesCandidate>(),
                SpecialistCoverageComplete:
                    false,
                HasKnowledgeConflict:
                    false,
                MinimumCatalogueBaseValue:
                    null,
                MaximumCatalogueBaseValue:
                    null);
        }


        ExobiologyOccurrenceContext occurrenceContext =
            OccurrenceContextResolver.Resolve(
                environment);


        IReadOnlyList<ExobiologyOccurrenceMatch> matches =
            ExobiologyOccurrenceCatalogue.Evaluate(
                occurrenceContext,
                surveyedGenus.GenusType);


        BiologicalOpportunitySpeciesCandidate[] candidates =
            matches
                .Where(
                    match =>
                        match.Status ==
                            ExobiologyOccurrenceMatchStatus.Eligible ||
                        (
                            match.Status ==
                                ExobiologyOccurrenceMatchStatus.Indeterminate &&
                            match.MissingFacts.Count > 0
                        ))
                .Select(
                    match =>
                    {
                        ExobiologyValueEntry? value =
                            ExobiologyValueCatalogue.Find(
                                match.Rule.SpeciesId);


                        return new BiologicalOpportunitySpeciesCandidate(
                            Genus:
                                match.Rule.Genus,
                            SpeciesId:
                                match.Rule.SpeciesId,
                            SpeciesName:
                                match.Rule.SpeciesName,
                            MatchStatus:
                                match.Status,
                            Confidence:
                                match.Rule.Confidence,
                            CatalogueBaseValue:
                                value?.BaseValue);
                    })
                .OrderBy(
                    candidate =>
                        candidate.SpeciesName,
                    StringComparer.Ordinal)
                .ToArray();


        bool specialistCoverageComplete =
            ExobiologyOccurrenceCatalogue
                .IsGenusCoverageComplete(
                    surveyedGenus.GenusType);


        // Frontier DSS genus evidence is authoritative.
        //
        // If a future COMPLETE specialist catalogue eliminates every species
        // for a genus Frontier has directly confirmed, that is a Knowledge
        // conflict.
        //
        // ARGUS must surface uncertainty rather than allowing prediction to
        // overrule the game.

        bool hasKnowledgeConflict =
            specialistCoverageComplete &&
            candidates.Length == 0;


        bool valuesBounded =
            specialistCoverageComplete &&
            !hasKnowledgeConflict &&
            candidates.Length > 0 &&
            candidates.All(
                candidate =>
                    candidate.CatalogueBaseValue.HasValue);


        int? minimum =
            valuesBounded
                ? candidates.Min(
                    candidate =>
                        candidate.CatalogueBaseValue!.Value)
                : null;


        int? maximum =
            valuesBounded
                ? candidates.Max(
                    candidate =>
                        candidate.CatalogueBaseValue!.Value)
                : null;


        return new BiologicalOpportunityGenusUnderstanding(
            GenusId:
                surveyedGenus.GenusId,
            GenusName:
                surveyedGenus.Genus,
            Genus:
                surveyedGenus.GenusType,
            KnownCandidates:
                candidates,
            SpecialistCoverageComplete:
                specialistCoverageComplete,
            HasKnowledgeConflict:
                hasKnowledgeConflict,
            MinimumCatalogueBaseValue:
                minimum,
            MaximumCatalogueBaseValue:
                maximum);
    }
}
