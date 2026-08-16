namespace Argus.Core.Cognition.Information;

/// <summary>
/// One Biological Sweep candidate whose authoritative biological signal count
/// participates in a "most biosignals" comparison.
///
/// This is resolved semantic information.
///
/// It is not durable Memory and it does not own biological World Knowledge.
/// </summary>
public sealed record BiologicalSweepMostSignalsBody(
    BodyBiologyKey BodyKey,
    string BodyName,
    int BiologicalSignalCount);


/// <summary>
/// Semantic result of comparing known biological signal counts across retained
/// Biological Sweep candidates.
///
/// IsAvailable means at least one retained candidate has an authoritative known
/// biological signal count.
///
/// IsComplete means every distinct retained candidate could be resolved to an
/// authoritative known biological signal count.
///
/// A result may therefore be available but incomplete.
///
/// Bodies contains every candidate tied for the highest known count.
/// Ties are deliberately preserved.
/// </summary>
public sealed record BiologicalSweepMostSignalsResolution(
    bool IsAvailable,
    bool IsComplete,
    int? BiologicalSignalCount,
    IReadOnlyList<BiologicalSweepMostSignalsBody> Bodies);


/// <summary>
/// Resolves the factual answer to:
///
///     which retained Biological Sweep candidate has the most known
///     biological signals?
///
/// Biological Sweep Memory supplies candidate identity only.
///
/// BiologicalSurveyKnowledge remains authoritative for:
///
/// - body name;
/// - biological signal count;
/// - whether signal-count truth is known at all.
///
/// This resolver does not:
///
/// - mutate Memory;
/// - copy World Knowledge into Memory;
/// - interpret Commander language;
/// - perform value, rarity or probability Judgement;
/// - break equal-count ties;
/// - produce Commander-facing wording.
/// </summary>
public sealed class BiologicalSweepMostSignalsResolver
{
    public BiologicalSweepMostSignalsResolution Resolve(
        IReadOnlyList<BodyBiologyKey> candidateBodyKeys,
        BiologicalSurveyKnowledge biologicalSurvey)
    {
        ArgumentNullException.ThrowIfNull(
            candidateBodyKeys);

        ArgumentNullException.ThrowIfNull(
            biologicalSurvey);


        BodyBiologyKey[] distinctCandidates =
            candidateBodyKeys
                .Distinct()
                .ToArray();


        if (distinctCandidates.Length == 0)
        {
            return new BiologicalSweepMostSignalsResolution(
                IsAvailable: false,
                IsComplete: true,
                BiologicalSignalCount: null,
                Bodies:
                    Array.Empty<BiologicalSweepMostSignalsBody>());
        }


        bool isComplete =
            true;

        var knownBodies =
            new List<BiologicalSweepMostSignalsBody>();


        foreach (BodyBiologyKey bodyKey in distinctCandidates)
        {
            BodyBiologyKnowledge? knowledge =
                biologicalSurvey.Find(
                    bodyKey.SystemAddress,
                    bodyKey.BodyId);


            if (
                knowledge is null ||
                !knowledge.BiologicalSignalCount.HasValue
            )
            {
                // Unknown is not zero.
                //
                // This candidate cannot participate in factual ranking yet,
                // and its absence means the overall comparison is incomplete.

                isComplete =
                    false;

                continue;
            }


            knownBodies.Add(
                new BiologicalSweepMostSignalsBody(
                    BodyKey:
                        knowledge.Key,
                    BodyName:
                        knowledge.BodyName,
                    BiologicalSignalCount:
                        knowledge.BiologicalSignalCount.Value));
        }


        if (knownBodies.Count == 0)
        {
            return new BiologicalSweepMostSignalsResolution(
                IsAvailable: false,
                IsComplete:
                    isComplete,
                BiologicalSignalCount: null,
                Bodies:
                    Array.Empty<BiologicalSweepMostSignalsBody>());
        }


        int highestCount =
            knownBodies.Max(
                body =>
                    body.BiologicalSignalCount);


        BiologicalSweepMostSignalsBody[] highestBodies =
            knownBodies
                .Where(
                    body =>
                        body.BiologicalSignalCount == highestCount)
                .OrderBy(
                    body =>
                        body.BodyKey.SystemAddress)
                .ThenBy(
                    body =>
                        body.BodyKey.BodyId)
                .ToArray();


        return new BiologicalSweepMostSignalsResolution(
            IsAvailable: true,
            IsComplete:
                isComplete,
            BiologicalSignalCount:
                highestCount,
            Bodies:
                highestBodies);
    }
}