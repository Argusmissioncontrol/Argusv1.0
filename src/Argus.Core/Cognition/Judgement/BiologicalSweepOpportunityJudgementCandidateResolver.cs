using Argus.Core;
using Argus.Core.Cognition.Understanding;

namespace Argus.Core.Cognition.Judgement;


/// <summary>
/// BSR-08B.
///
/// Constructs the evidence records consumed by
/// BiologicalSweepOpportunityJudgementResolver.
///
/// Retained Biological Sweep membership is supplied as body identity only.
///
/// BiologicalSurveyKnowledge remains authoritative for:
///
/// - body name;
/// - biological signal count;
/// - DSS-confirmed genus World Knowledge.
///
/// BodyEnvironmentKnowledge remains authoritative for body environment.
///
/// DssBiologicalOpportunityResolver supplies the existing specialist
/// opportunity interpretation from stable World Knowledge.
///
/// This resolver does not:
///
/// - mutate Biological Sweep Memory;
/// - copy World Knowledge into Memory;
/// - fabricate a fresh DSS event;
/// - rank candidates;
/// - calculate a numeric opportunity score;
/// - manufacture probability;
/// - treat missing Knowledge as zero;
/// - produce Commander-facing wording.
/// </summary>
public sealed class BiologicalSweepOpportunityJudgementCandidateResolver
{
    private readonly DssBiologicalOpportunityResolver
        _dssOpportunityResolver =
            new();


    public IReadOnlyList<BiologicalSweepOpportunityJudgementCandidate> Resolve(
        IReadOnlyList<BodyBiologyKey> candidateBodyKeys,
        BiologicalSurveyKnowledge biologicalSurvey,
        BodyEnvironmentKnowledge bodyEnvironment)
    {
        ArgumentNullException.ThrowIfNull(
            candidateBodyKeys);

        ArgumentNullException.ThrowIfNull(
            biologicalSurvey);

        ArgumentNullException.ThrowIfNull(
            bodyEnvironment);


        BodyBiologyKey[] retained =
            candidateBodyKeys
                .Distinct()
                .OrderBy(
                    bodyKey =>
                        bodyKey.SystemAddress)
                .ThenBy(
                    bodyKey =>
                        bodyKey.BodyId)
                .ToArray();


        var results =
            new List<BiologicalSweepOpportunityJudgementCandidate>(
                retained.Length);


        foreach (BodyBiologyKey bodyKey in retained)
        {
            BodyBiologyKnowledge? biologicalKnowledge =
                biologicalSurvey.Find(
                    bodyKey.SystemAddress,
                    bodyKey.BodyId);


            if (biologicalKnowledge is null)
            {
                results.Add(
                    new BiologicalSweepOpportunityJudgementCandidate(
                        BodyKey:
                            bodyKey,

                        BodyName:
                            CommanderBriefing.Unknown,

                        BiologicalSignalCount:
                            null,

                        HasKnowledgeConflict:
                            false,

                        IsBodyValueRangeBounded:
                            false,

                        MinimumCatalogueBaseValue:
                            null,

                        MaximumCatalogueBaseValue:
                            null));

                continue;
            }


            DssBiologicalOpportunityUnderstanding? opportunity =
                _dssOpportunityResolver.ResolveKnownBody(
                    biologicalKnowledge,
                    bodyEnvironment);


            int? highestKnownEligibleSpeciesCatalogueBaseValue =
                null;


            if (opportunity is not null)
            {
                int[] knownEligibleValues =
                    opportunity.Genuses
                        .SelectMany(
                            genus =>
                                genus.KnownCandidates)
                        .Where(
                            candidate =>
                                candidate.MatchStatus ==
                                    ExobiologyOccurrenceMatchStatus.Eligible &&
                                candidate.CatalogueBaseValue.HasValue)
                        .Select(
                            candidate =>
                                candidate.CatalogueBaseValue!.Value)
                        .ToArray();


                if (knownEligibleValues.Length > 0)
                {
                    highestKnownEligibleSpeciesCatalogueBaseValue =
                        knownEligibleValues.Max();
                }
            }

            string bodyName =
                string.IsNullOrWhiteSpace(
                    biologicalKnowledge.BodyName)
                    ? CommanderBriefing.Unknown
                    : biologicalKnowledge.BodyName;


            results.Add(
                new BiologicalSweepOpportunityJudgementCandidate(
                    BodyKey:
                        bodyKey,

                    BodyName:
                        bodyName,

                    BiologicalSignalCount:
                        biologicalKnowledge.BiologicalSignalCount,

                    HasKnowledgeConflict:
                        opportunity?.HasKnowledgeConflict ??
                        false,

                    IsBodyValueRangeBounded:
                        opportunity?.IsBodyValueRangeBounded ??
                        false,

                    MinimumCatalogueBaseValue:
                        opportunity?.MinimumCatalogueBaseValue,

                    MaximumCatalogueBaseValue:
                        opportunity?.MaximumCatalogueBaseValue)
                {
                    HighestKnownEligibleSpeciesCatalogueBaseValue =
                        highestKnownEligibleSpeciesCatalogueBaseValue
                });
        }


        return results.ToArray();
    }
}