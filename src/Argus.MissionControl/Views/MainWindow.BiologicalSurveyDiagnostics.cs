using Argus.Core;
using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Understanding;

namespace Argus.MissionControl.Views;

/// <summary>
/// Developer-only projection of freshly understood biological survey updates.
///
/// Mission Control does not own the facts or decide their significance.
///
/// Observation supplies freshness.
/// BiologicalSurveyKnowledge supplies accepted World Knowledge.
/// BiologicalSurveyUpdateResolver supplies semantic meaning.
///
/// Judgement and communication remain downstream.
/// </summary>
public partial class MainWindow
{
    private readonly BiologicalSurveyUpdateResolver
        _biologicalSurveyUpdateResolver =
            new();


    private IReadOnlyList<BiologicalSurveyUpdateUnderstanding>
        DiagnoseFreshBiologicalSurvey(
            IReadOnlyList<Observation> observations)
    {
        IReadOnlyList<BiologicalSurveyUpdateUnderstanding> updates =
            _biologicalSurveyUpdateResolver.Resolve(
                observations,
                _briefingService.BiologicalSurvey);


        foreach (BiologicalSurveyUpdateUnderstanding update in updates)
        {
            AddDevDiagnostic(
                "UNDERSTANDING",
                FormatBiologicalSurveyUpdate(
                    update));
        }


        return updates;
    }


    private static string FormatBiologicalSurveyUpdate(
        BiologicalSurveyUpdateUnderstanding update)
    {
        string bodyName =
            string.IsNullOrWhiteSpace(
                update.BodyName)
                ? CommanderBriefing.Unknown
                : update.BodyName;


        string identity =
            $"{update.BodyKey.SystemAddress}/{update.BodyKey.BodyId}";


        string biologicalSignals =
            update.BiologicalSignalCount.HasValue
                ? update.BiologicalSignalCount.Value
                    .ToString()
                : CommanderBriefing.Unknown;


        if (
            update.Kind ==
            BiologicalSurveyUpdateKind.BiologicalSignalsObserved
        )
        {
            return
                $"SURVEY | FSSBodySignals | " +
                $"Body={bodyName} [{identity}] | " +
                $"BiologicalSignals={biologicalSignals}";
        }


        string confirmedGenuses =
            update.SurveyedGenuses.Count > 0
                ? string.Join(
                    ", ",
                    update.SurveyedGenuses
                        .Select(
                            FormatSurveyedGenus)
                        .OrderBy(
                            genus =>
                                genus,
                            StringComparer.Ordinal))
                : CommanderBriefing.Unknown;


        return
            $"SURVEY | SAASignalsFound | " +
            $"Body={bodyName} [{identity}] | " +
            $"BiologicalSignals={biologicalSignals} | " +
            $"ConfirmedGenuses={confirmedGenuses}";
    }


    private static string FormatSurveyedGenus(
        SurveyedBiologicalGenus genus)
    {
        if (
            genus.GenusType !=
            ExobiologyGenus.Unknown
        )
        {
            return
                genus.GenusType.ToString();
        }


        return
            string.IsNullOrWhiteSpace(
                genus.Genus)
                ? CommanderBriefing.Unknown
                : genus.Genus;
    }
}