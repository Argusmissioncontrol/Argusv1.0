namespace Argus.Core;

/// <summary>
/// One retained Biological Sweep candidate participating in the resolved
/// nearest-system comparison.
///
/// DistanceLy is straight-line Euclidean distance between star-system
/// coordinates supplied by SystemPositionKnowledge.
///
/// This is not body-surface distance, route distance, jump count or
/// reachability.
/// </summary>
public sealed record BiologicalSweepClosestCandidateBody(
    BodyBiologyKey BodyKey,
    double DistanceLy);


/// <summary>
/// Semantic result of a Biological Sweep nearest-system comparison.
///
/// IsAvailable:
/// at least one candidate could be compared.
///
/// IsComplete:
/// every retained candidate had sufficient spatial truth for the comparison.
///
/// DistanceLy:
/// minimum known straight-line system-to-system distance.
///
/// Bodies:
/// every retained candidate tied at that minimum known distance.
///
/// Known partial results remain available but incomplete.
///
/// No candidates is a known-empty complete comparison.
///
/// Missing current-system spatial truth or all-unknown candidate spatial truth
/// is unavailable and incomplete.
/// </summary>
public sealed record BiologicalSweepClosestCandidateResolution(
    bool IsAvailable,
    bool IsComplete,
    double? DistanceLy,
    IReadOnlyList<BiologicalSweepClosestCandidateBody> Bodies);


/// <summary>
/// Resolves the retained Biological Sweep candidate or candidates whose star
/// systems are geometrically closest to the Commander's current star system.
///
/// Ownership boundaries:
///
/// - Biological Sweep Memory supplies candidate membership elsewhere;
/// - CommanderState supplies current SystemAddress elsewhere;
/// - SystemPositionKnowledge supplies authoritative spatial World Knowledge;
/// - this resolver owns only deterministic factual comparison.
///
/// "Closest" means Euclidean distance between Frontier StarPos system
/// coordinates expressed in light-years.
///
/// It deliberately does not calculate:
///
/// - body-to-body physical distance;
/// - body-surface distance;
/// - fewest jumps;
/// - route length;
/// - ship range;
/// - fuel cost;
/// - reachability;
/// - biological value or opportunity;
/// - navigation authority.
/// </summary>
public sealed class BiologicalSweepClosestCandidateResolver
{
    public BiologicalSweepClosestCandidateResolution Resolve(
        long? currentSystemAddress,
        IEnumerable<BodyBiologyKey>? candidateBodyKeys,
        SystemPositionKnowledge positions)
    {
        ArgumentNullException.ThrowIfNull(
            positions);


        IReadOnlyList<BodyBiologyKey> candidates =
            candidateBodyKeys?
                .Distinct()
                .OrderBy(
                    candidate =>
                        candidate.SystemAddress)
                .ThenBy(
                    candidate =>
                        candidate.BodyId)
                .ToArray()
            ??
            Array.Empty<BodyBiologyKey>();


        // Known-empty membership is a complete factual result regardless of
        // whether current spatial truth is available.
        if (candidates.Count == 0)
        {
            return new BiologicalSweepClosestCandidateResolution(
                IsAvailable:
                    false,
                IsComplete:
                    true,
                DistanceLy:
                    null,
                Bodies:
                    Array.Empty<BiologicalSweepClosestCandidateBody>());
        }


        if (!currentSystemAddress.HasValue)
        {
            return UnavailableIncomplete();
        }


        SystemPositionFact? current =
            positions.Find(
                currentSystemAddress.Value);


        if (current is null)
        {
            return UnavailableIncomplete();
        }


        var known =
            new List<CandidateDistance>();

        bool hasUnknownCandidate =
            false;


        foreach (BodyBiologyKey candidate in candidates)
        {
            SystemPositionFact? candidatePosition =
                positions.Find(
                    candidate.SystemAddress);


            if (candidatePosition is null)
            {
                hasUnknownCandidate =
                    true;

                continue;
            }


            double deltaX =
                candidatePosition.X -
                current.X;

            double deltaY =
                candidatePosition.Y -
                current.Y;

            double deltaZ =
                candidatePosition.Z -
                current.Z;


            // Compare squared distances first.
            //
            // This avoids taking square roots merely to determine ordering and
            // preserves exact ties for identical system positions.
            double squaredDistance =
                (deltaX * deltaX) +
                (deltaY * deltaY) +
                (deltaZ * deltaZ);


            known.Add(
                new CandidateDistance(
                    BodyKey:
                        candidate,
                    SquaredDistance:
                        squaredDistance));
        }


        if (known.Count == 0)
        {
            return UnavailableIncomplete();
        }


        double minimumSquaredDistance =
            known.Min(
                candidate =>
                    candidate.SquaredDistance);


        double minimumDistanceLy =
            Math.Sqrt(
                minimumSquaredDistance);


        IReadOnlyList<BiologicalSweepClosestCandidateBody> nearest =
            known
                .Where(
                    candidate =>
                        candidate.SquaredDistance ==
                        minimumSquaredDistance)
                .OrderBy(
                    candidate =>
                        candidate.BodyKey.SystemAddress)
                .ThenBy(
                    candidate =>
                        candidate.BodyKey.BodyId)
                .Select(
                    candidate =>
                        new BiologicalSweepClosestCandidateBody(
                            BodyKey:
                                candidate.BodyKey,
                            DistanceLy:
                                Math.Sqrt(
                                    candidate.SquaredDistance)))
                .ToArray();


        return new BiologicalSweepClosestCandidateResolution(
            IsAvailable:
                true,
            IsComplete:
                !hasUnknownCandidate,
            DistanceLy:
                minimumDistanceLy,
            Bodies:
                nearest);
    }


    private static BiologicalSweepClosestCandidateResolution
        UnavailableIncomplete()
    {
        return new BiologicalSweepClosestCandidateResolution(
            IsAvailable:
                false,
            IsComplete:
                false,
            DistanceLy:
                null,
            Bodies:
                Array.Empty<BiologicalSweepClosestCandidateBody>());
    }


    private sealed record CandidateDistance(
        BodyBiologyKey BodyKey,
        double SquaredDistance);
}