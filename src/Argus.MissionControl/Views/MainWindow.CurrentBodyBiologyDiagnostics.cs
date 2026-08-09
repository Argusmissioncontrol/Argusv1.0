using Argus.Core;
using Argus.Core.Cognition.Understanding;

namespace Argus.MissionControl.Views;

/// <summary>
/// Developer-only projection of current-body biological Understanding.
///
/// This file does not own biological truth.
///
/// CommanderState owns current body identity.
/// BiologicalSurveyKnowledge owns observed World Knowledge.
/// CurrentBodyBiologyResolver owns the semantic relationship.
///
/// Mission Control only displays that result for engineering inspection.
/// </summary>
public partial class MainWindow
{
    private readonly CurrentBodyBiologyResolver
        _currentBodyBiologyResolver =
            new();

    private string?
        _lastCurrentBodyBiologyDiagnostic;


    private void DiagnoseCurrentBodyBiology(
        CommanderState currentState)
    {
        CurrentBodyBiologyUnderstanding understanding =
            _currentBodyBiologyResolver.Resolve(
                currentState,
                _briefingService.BiologicalSurvey);


        string diagnostic =
            FormatCurrentBodyBiologyDiagnostic(
                understanding);


        if (
            string.Equals(
                diagnostic,
                _lastCurrentBodyBiologyDiagnostic,
                StringComparison.Ordinal)
        )
        {
            return;
        }


        _lastCurrentBodyBiologyDiagnostic =
            diagnostic;


        AddDevDiagnostic(
            "UNDERSTANDING",
            diagnostic);
    }


    private static string FormatCurrentBodyBiologyDiagnostic(
        CurrentBodyBiologyUnderstanding understanding)
    {
        if (
            !understanding.HasCurrentBodyIdentity ||
            !understanding.BodyKey.HasValue
        )
        {
            return
                "BIO | current body identity unknown";
        }


        BodyBiologyKey bodyKey =
            understanding.BodyKey.Value;


        string identity =
            $"{bodyKey.SystemAddress}/{bodyKey.BodyId}";


        if (!understanding.HasSurveyKnowledge)
        {
            return
                $"BIO | Body={identity} | survey Knowledge=none";
        }


        string bodyName =
            string.IsNullOrWhiteSpace(
                understanding.BodyName)
                ? CommanderBriefing.Unknown
                : understanding.BodyName;


        string biologicalSignals =
            understanding.BiologicalSignalCount.HasValue
                ? understanding.BiologicalSignalCount.Value
                    .ToString()
                : CommanderBriefing.Unknown;


        string surveyedGenuses =
            understanding.HasSurveyedGenusEvidence
                ? string.Join(
                    ", ",
                    understanding.SurveyedGenuses
                        .Select(
                            genus =>
                                genus.GenusType.ToString())
                        .OrderBy(
                            genus =>
                                genus,
                            StringComparer.Ordinal))
                : CommanderBriefing.Unknown;


        return
            $"BIO | Body={bodyName} [{identity}] | " +
            $"Signals={biologicalSignals} | " +
            $"SurveyedGenuses={surveyedGenuses}";
    }
}