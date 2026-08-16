using Argus.Core;
using Argus.Core.Cognition;

namespace Argus.MissionControl.Views;

/// <summary>
/// BSR-02 Mission Control orchestration.
///
/// Mission Control supplies:
///
/// - the application-lifetime durable Biological Sweep Memory;
/// - authoritative BiologicalSurveyKnowledge already owned by Core.
///
/// BiologicalSweepCandidateCapture owns reconciliation semantics.
///
/// Mission Control does not:
///
/// - parse FSSBodySignals or SAASignalsFound for sweep membership;
/// - compare sweep timestamps;
/// - decide which body qualifies;
/// - copy biological World Knowledge into Memory;
/// - rank candidates;
/// - perform Judgement;
/// - communicate;
/// - grant navigation authority.
/// </summary>
public partial class MainWindow
{
    private readonly BiologicalSweepCandidateCapture
        _biologicalSweepCandidateCapture =
            new();


    private void CaptureBiologicalSweepCandidates()
    {
        if (_biologicalSweepMemory is null)
        {
            return;
        }


        try
        {
            IReadOnlyList<BodyBiologyKey> captured =
                _biologicalSweepCandidateCapture.Capture(
                    _biologicalSweepMemory,
                    _briefingService.BiologicalSurvey);


            foreach (BodyBiologyKey bodyKey in captured)
            {
                AddDevDiagnostic(
                    "MEM",
                    $"BIO SWEEP | Candidate=" +
                    $"{bodyKey.SystemAddress}/{bodyKey.BodyId} | " +
                    $"Candidates=" +
                    $"{_biologicalSweepMemory.CandidateBodyKeys.Count}");
            }
        }
        catch (Exception exception)
            when (
                exception is System.IO.IOException ||
                exception is UnauthorizedAccessException)
        {
            // The durable Memory owner already rolls the failed candidate
            // mutation back.
            //
            // Mission Control contains the persistence failure and exposes
            // diagnostic evidence without inventing successful Memory.

            AddDevDiagnostic(
                "MEM",
                "Biological Sweep candidate persistence failed: " +
                exception.Message);
        }
    }
}