using Argus.Core;
using Argus.Core.Cognition.Understanding;

namespace Argus.MissionControl.Views;

/// <summary>
/// Developer-only projection of freshly understood completed-system
/// biological survey context.
///
/// The Understanding is resolved elsewhere and supplied here.
///
/// Mission Control diagnostics do not establish State, Knowledge,
/// significance, Judgement or communication.
/// </summary>
public partial class MainWindow
{
    private void DiagnoseSystemBiologicalSurvey(
        IReadOnlyList<SystemBiologicalSurveyUnderstanding> updates)
    {
        ArgumentNullException.ThrowIfNull(
            updates);


        foreach (SystemBiologicalSurveyUnderstanding update in updates)
        {
            AddDevDiagnostic(
                "UNDERSTANDING",
                FormatSystemBiologicalSurvey(
                    update));
        }
    }


    private static string FormatSystemBiologicalSurvey(
        SystemBiologicalSurveyUnderstanding update)
    {
        string systemName =
            string.IsNullOrWhiteSpace(
                update.SystemName)
                ? CommanderBriefing.Unknown
                : update.SystemName;


        if (update.BiologicalBodies.Count == 0)
        {
            return
                $"SYSTEM SURVEY | FSS COMPLETE | " +
                $"System={systemName} [{update.SystemAddress}] | " +
                $"Bodies={update.BodyCount} | " +
                $"KnownBiologicalBodies=0";
        }


        string biologicalBodies =
            string.Join(
                "; ",
                update.BiologicalBodies
                    .Select(
                        body =>
                        {
                            string bodyName =
                                string.IsNullOrWhiteSpace(
                                    body.BodyName)
                                    ? CommanderBriefing.Unknown
                                    : body.BodyName;

                            string signals =
                                body.BiologicalSignalCount.HasValue
                                    ? body.BiologicalSignalCount.Value
                                        .ToString()
                                    : CommanderBriefing.Unknown;

                            return
                                $"{bodyName} " +
                                $"[{body.BodyKey.BodyId}] " +
                                $"Signals={signals}";
                        }));


        return
            $"SYSTEM SURVEY | FSS COMPLETE | " +
            $"System={systemName} [{update.SystemAddress}] | " +
            $"Bodies={update.BodyCount} | " +
            $"KnownBiologicalBodies={update.BiologicalBodies.Count} | " +
            $"Biology={biologicalBodies}";
    }
}