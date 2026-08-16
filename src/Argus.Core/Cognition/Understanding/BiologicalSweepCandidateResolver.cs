using Argus.Core.Memory;

namespace Argus.Core.Cognition.Understanding;

/// <summary>
/// BSR-02.
///
/// Resolves which authoritative biological body identities qualify as members
/// of one active Biological Sweep.
///
/// BiologicalSurveyKnowledge remains the owner of biological World Knowledge.
///
/// This resolver asks only:
///
///     Was legitimate biological evidence for this body observed on or after
///     this sweep began?
///
/// It deliberately uses evidence observation time rather than knowledge-change
/// time.
///
/// Re-observing an already-known biological fact during the active sweep may
/// therefore qualify that body for sweep membership without pretending the
/// World Knowledge itself became newly true.
///
/// This resolver does not:
///
/// - mutate Biological Sweep Memory;
/// - mutate Biological World Knowledge;
/// - parse journal files;
/// - rank candidates;
/// - perform Judgement;
/// - communicate;
/// - grant navigation authority.
/// </summary>
public sealed class BiologicalSweepCandidateResolver
{
    public IReadOnlyList<BodyBiologyKey> Resolve(
        BiologicalSweep sweep,
        BiologicalSurveyKnowledge biologicalSurvey)
    {
        ArgumentNullException.ThrowIfNull(
            sweep);

        ArgumentNullException.ThrowIfNull(
            biologicalSurvey);


        DateTimeOffset startedAtUtc =
            sweep
                .StartedAtUtc
                .ToUniversalTime();


        var candidates =
            new List<BodyBiologyKey>();


        foreach (BodyBiologyKnowledge body in
                 biologicalSurvey.Bodies)
        {
            bool signalObservedDuringSweep =
                body.HasBiologicalSignalEvidence &&
                body.BiologicalSignalObservedAtUtc.HasValue &&
                body
                    .BiologicalSignalObservedAtUtc
                    .Value
                    .ToUniversalTime() >=
                startedAtUtc;


            bool genusObservedDuringSweep =
                body.HasSurveyedGenusEvidence &&
                body.SurveyedGenusesObservedAtUtc.HasValue &&
                body
                    .SurveyedGenusesObservedAtUtc
                    .Value
                    .ToUniversalTime() >=
                startedAtUtc;


            if (
                !signalObservedDuringSweep &&
                !genusObservedDuringSweep
            )
            {
                continue;
            }


            candidates.Add(
                body.Key);
        }


        // Membership itself has no semantic ordering yet.
        //
        // Stable deterministic ordering prevents dictionary enumeration order
        // from leaking into later cognition or tests.

        return
            candidates
                .OrderBy(
                    candidate =>
                        candidate.SystemAddress)
                .ThenBy(
                    candidate =>
                        candidate.BodyId)
                .ToArray();
    }
}