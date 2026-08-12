using Argus.Core;
using Argus.Core.Cognition.Understanding;

namespace Argus.MissionControl.Views;

/// <summary>
/// FM-031 runtime projection.
///
/// Mission Control supplies already-resolved fresh biological survey
/// Understanding and authoritative environmental World Knowledge to the
/// Core-owned DssBiologicalOpportunityResolver.
///
/// Core owns:
///
/// - environmental/species occurrence interpretation;
/// - DSS genus narrowing;
/// - candidate certainty;
/// - catalogue-value joins;
/// - bounded/unbounded value semantics.
///
/// Mission Control only orchestrates and exposes developer diagnostics.
///
/// This component deliberately does not:
///
/// - parse SAASignalsFound;
/// - infer organism presence;
/// - decide that a body is worth visiting;
/// - perform Judgement;
/// - communicate.
/// </summary>
public partial class MainWindow
{
    private readonly DssBiologicalOpportunityResolver
        _dssBiologicalOpportunityResolver =
            new();


    private void DiagnoseFreshDssBiologicalOpportunity(
        IReadOnlyList<BiologicalSurveyUpdateUnderstanding>
            biologicalSurveyUpdates)
    {
        foreach (
            BiologicalSurveyUpdateUnderstanding surveyUpdate
            in biologicalSurveyUpdates)
        {
            DssBiologicalOpportunityUnderstanding? understanding =
                _dssBiologicalOpportunityResolver.Resolve(
                    surveyUpdate,
                    _briefingService.BodyEnvironment);


            if (understanding is null)
            {
                continue;
            }


            AddDevDiagnostic(
                "UNDERSTANDING",
                FormatDssBiologicalOpportunity(
                    understanding));


            foreach (
                BiologicalOpportunityGenusUnderstanding genus
                in understanding.Genuses)
            {
                AddDevDiagnostic(
                    "BIO DSS",
                    FormatDssBiologicalGenusOpportunity(
                        genus));
            }
        }
    }


    private static string FormatDssBiologicalOpportunity(
        DssBiologicalOpportunityUnderstanding understanding)
    {
        string bodyName =
            string.IsNullOrWhiteSpace(
                understanding.BodyName)
                ? CommanderBriefing.Unknown
                : understanding.BodyName;


        string identity =
            $"{understanding.BodyKey.SystemAddress}/" +
            $"{understanding.BodyKey.BodyId}";


        string signals =
            understanding.BiologicalSignalCount.HasValue
                ? understanding
                    .BiologicalSignalCount
                    .Value
                    .ToString()
                : CommanderBriefing.Unknown;


        string valueRange =
            understanding.IsBodyValueRangeBounded &&
            understanding.MinimumCatalogueBaseValue.HasValue &&
            understanding.MaximumCatalogueBaseValue.HasValue
                ? understanding.MinimumCatalogueBaseValue.Value ==
                  understanding.MaximumCatalogueBaseValue.Value
                    ? $"{understanding.MinimumCatalogueBaseValue.Value:N0} Cr"
                    : $"{understanding.MinimumCatalogueBaseValue.Value:N0}" +
                      $" - " +
                      $"{understanding.MaximumCatalogueBaseValue.Value:N0} Cr"
                : "Unbounded";


        return
            $"BIO OPPORTUNITY | " +
            $"Body={bodyName} [{identity}] | " +
            $"Signals={signals} | " +
            $"ConfirmedGenuses={understanding.Genuses.Count} | " +
            $"ValueRange={valueRange} | " +
            $"Bounded={understanding.IsBodyValueRangeBounded} | " +
            $"KnowledgeConflict={understanding.HasKnowledgeConflict}";
    }


    private static string FormatDssBiologicalGenusOpportunity(
        BiologicalOpportunityGenusUnderstanding genus)
    {
        string genusName =
            string.IsNullOrWhiteSpace(
                genus.GenusName)
                ? genus.Genus.ToString()
                : genus.GenusName;


        string candidates =
            genus.KnownCandidates.Count == 0
                ? CommanderBriefing.Unknown
                : string.Join(
                    ", ",
                    genus.KnownCandidates.Select(
                        candidate =>
                        {
                            string value =
                                candidate.CatalogueBaseValue.HasValue
                                    ? $"{candidate.CatalogueBaseValue.Value:N0} Cr"
                                    : CommanderBriefing.Unknown;


                            return
                                $"{candidate.SpeciesName} " +
                                $"[{candidate.MatchStatus}, {value}]";
                        }));


        string genusRange =
            genus.SpecialistCoverageComplete &&
            genus.MinimumCatalogueBaseValue.HasValue &&
            genus.MaximumCatalogueBaseValue.HasValue
                ? genus.MinimumCatalogueBaseValue.Value ==
                  genus.MaximumCatalogueBaseValue.Value
                    ? $"{genus.MinimumCatalogueBaseValue.Value:N0} Cr"
                    : $"{genus.MinimumCatalogueBaseValue.Value:N0}" +
                      $" - " +
                      $"{genus.MaximumCatalogueBaseValue.Value:N0} Cr"
                : "Unbounded";


        return
            $"Genus={genusName} | " +
            $"Candidates={candidates} | " +
            $"CoverageComplete={genus.SpecialistCoverageComplete} | " +
            $"ValueRange={genusRange} | " +
            $"KnowledgeConflict={genus.HasKnowledgeConflict}";
    }
}
