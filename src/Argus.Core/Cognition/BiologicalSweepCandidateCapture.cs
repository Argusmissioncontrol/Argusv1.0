using Argus.Core.Cognition.Understanding;
using Argus.Core.Memory;

namespace Argus.Core.Cognition;

/// <summary>
/// BSR-02.
///
/// Coordinates capture of biological body identities into one active
/// Biological Sweep.
///
/// BiologicalSurveyKnowledge remains authoritative for biological World
/// Knowledge.
///
/// BiologicalSweepCandidateResolver owns the temporal membership rule.
///
/// DurableBiologicalSweepMemory owns durable operation membership.
///
/// This coordinator connects those already-established responsibilities.
///
/// It does not:
///
/// - parse journal evidence;
/// - copy biological facts into Memory;
/// - decide biological value;
/// - rank candidates;
/// - perform Judgement;
/// - communicate;
/// - plan routes;
/// - grant navigation authority.
/// </summary>
public sealed class BiologicalSweepCandidateCapture
{
    private readonly BiologicalSweepCandidateResolver
        _candidateResolver =
            new();


    /// <summary>
    /// Reconciles authoritative biological World Knowledge against the active
    /// Biological Sweep.
    ///
    /// Returns only candidate identities newly retained during this call.
    ///
    /// Existing candidate membership is idempotent and therefore does not
    /// produce another result or durable rewrite.
    /// </summary>
    public IReadOnlyList<BodyBiologyKey> Capture(
        DurableBiologicalSweepMemory memory,
        BiologicalSurveyKnowledge biologicalSurvey)
    {
        ArgumentNullException.ThrowIfNull(
            memory);

        ArgumentNullException.ThrowIfNull(
            biologicalSurvey);


        BiologicalSweep? sweep =
            memory.ActiveSweep;


        if (sweep is null)
        {
            return
                Array.Empty<BodyBiologyKey>();
        }


        IReadOnlyList<BodyBiologyKey> eligible =
            _candidateResolver.Resolve(
                sweep,
                biologicalSurvey);


        var captured =
            new List<BodyBiologyKey>();


        foreach (BodyBiologyKey bodyKey in
                 eligible)
        {
            bool added =
                memory.TryAddCandidate(
                    bodyKey);


            if (!added)
            {
                continue;
            }


            captured.Add(
                bodyKey);
        }


        return
            captured.ToArray();
    }
}