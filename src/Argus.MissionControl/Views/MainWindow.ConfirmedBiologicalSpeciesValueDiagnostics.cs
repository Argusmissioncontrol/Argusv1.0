using Argus.Core;
using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Judgement;
using Argus.Core.Cognition.Understanding;

namespace Argus.MissionControl.Views;

/// <summary>
/// FM-032 developer projection.
///
/// Mission Control supplies fresh Observations to the Core-owned
/// ConfirmedBiologicalSpeciesValueResolver.
///
/// Core establishes exact species/value Understanding.
///
/// Core-owned value classification is also projected here so the developer
/// console can explain why a known exact find did or did not become an
/// autonomous Judgement candidate.
///
/// Mission Control does not:
///
/// - parse ScanOrganic biological identity;
/// - look up biological value;
/// - invent value thresholds;
/// - decide whether ARGUS should communicate;
/// - generate the final reaction.
///
/// A Routine value result deliberately stops before Judgement.
///
/// Therefore the diagnostic must not manufacture an Observer JudgementResult
/// that never existed. It reports that the value path was silent before
/// Judgement instead.
/// </summary>
public partial class MainWindow
{
    private readonly ConfirmedBiologicalSpeciesValueResolver
        _confirmedBiologicalSpeciesValueResolver =
            new();


    private ConfirmedBiologicalSpeciesValueUnderstanding?
        DiagnoseFreshConfirmedBiologicalSpeciesValue(
            IReadOnlyList<Observation> observations)
    {
        ConfirmedBiologicalSpeciesValueUnderstanding? understanding =
            _confirmedBiologicalSpeciesValueResolver.Resolve(
                observations);


        if (understanding is null)
        {
            return null;
        }


        string catalogueValue =
            understanding.CatalogueBaseValue.HasValue
                ? $"{understanding.CatalogueBaseValue.Value:N0} Cr"
                : CommanderBriefing.Unknown;


        AddDevDiagnostic(
            "UNDERSTANDING",
            $"BIO EXACT | " +
            $"Species={understanding.SpeciesName} | " +
            $"SpeciesId={understanding.SpeciesId} | " +
            $"CatalogueBase={catalogueValue}");


        DiagnoseConfirmedBiologicalValueDecision(
            understanding);


        return understanding;
    }


    private void DiagnoseConfirmedBiologicalValueDecision(
        ConfirmedBiologicalSpeciesValueUnderstanding understanding)
    {
        if (!understanding.CatalogueBaseValue.HasValue)
        {
            AddDevDiagnostic(
                "VALUE",
                "Band=Unknown | " +
                "AutonomousCandidate=False | " +
                "ValuePath=SilentBeforeJudgement");

            return;
        }


        int baseValue =
            understanding.CatalogueBaseValue.Value;


        ExobiologyValueBand band =
            ExobiologyValueBandClassifier.Classify(
                baseValue);


        ExobiologyValueThresholds thresholds =
            ExobiologyValueBandClassifier.Thresholds;


        bool autonomousCandidate =
            band !=
            ExobiologyValueBand.Routine;


        AddDevDiagnostic(
            "VALUE",
            $"Band={band} | " +
            $"AutonomousCandidate={autonomousCandidate} | " +
            $"NoteworthyAt={thresholds.NoteworthyMinimumBaseValue:N0} Cr | " +
            $"HighAt={thresholds.HighMinimumBaseValue:N0} Cr | " +
            (
                autonomousCandidate
                    ? "ValuePath=SubmittedToAutonomousJudgement"
                    : "ValuePath=SilentBeforeJudgement"
            ));
    }
}
