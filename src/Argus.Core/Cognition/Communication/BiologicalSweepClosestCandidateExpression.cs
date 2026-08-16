using System.Globalization;
using Argus.Core;

namespace Argus.Core.Cognition.Communication;

/// <summary>
/// Expresses an already-resolved BSR-04 nearest-candidate result.
///
/// Expression owns wording only.
///
/// It does not inspect Sweep Memory, CommanderState or World Knowledge.
/// It does not calculate distance, choose winners, break ties, plan routes,
/// perform Judgement or grant navigation authority.
/// </summary>
public sealed class BiologicalSweepClosestCandidateExpression
{
    public string Express(
        BiologicalSweepClosestCandidateResolution resolution,
        IReadOnlyDictionary<BodyBiologyKey, string> bodyNames)
    {
        ArgumentNullException.ThrowIfNull(
            resolution);

        ArgumentNullException.ThrowIfNull(
            bodyNames);


        if (
            !resolution.IsAvailable ||
            !resolution.DistanceLy.HasValue ||
            resolution.Bodies.Count == 0
        )
        {
            return resolution.IsComplete
                ? "I don't have any biological sweep candidates to compare."
                : "I don't have enough system-position data to compare the sweep candidates.";
        }


        double distanceLy =
            resolution.DistanceLy.Value;

        string labels =
            JoinLabels(
                resolution.Bodies,
                bodyNames);

        bool sameSystem =
            distanceLy == 0.0;


        if (resolution.Bodies.Count == 1)
        {
            if (sameSystem)
            {
                if (!resolution.IsComplete)
                {
                    return
                        $"Of the sweep candidates with known system positions, {labels} is in our current system and is closest by system distance, but I don't have positions for every candidate.";
                }


                return
                    $"{labels} is in our current system, so it's closest by system distance.";
            }


            string distance =
                DistanceText(
                    distanceLy);


            if (!resolution.IsComplete)
            {
                return
                    $"Of the sweep candidates with known system positions, {labels} is closest by system distance at {distance}, but I don't have positions for every candidate.";
            }


            return
                $"{labels} is closest by system distance at {distance}.";
        }


        if (sameSystem)
        {
            if (!resolution.IsComplete)
            {
                return
                    $"Of the sweep candidates with known system positions, {labels} are in our current system and are tied as closest by system distance, but I don't have positions for every candidate.";
            }


            return
                $"{labels} are in our current system, so they're tied as closest by system distance.";
        }


        string tiedDistance =
            DistanceText(
                distanceLy);


        if (!resolution.IsComplete)
        {
            return
                $"Of the sweep candidates with known system positions, {labels} are tied as closest by system distance at {tiedDistance}, but I don't have positions for every candidate.";
        }


        return
            $"{labels} are tied as closest by system distance at {tiedDistance}.";
    }


    private static string Label(
        BiologicalSweepClosestCandidateBody body,
        IReadOnlyDictionary<BodyBiologyKey, string> bodyNames)
    {
        if (
            bodyNames.TryGetValue(
                body.BodyKey,
                out string? bodyName) &&
            !string.IsNullOrWhiteSpace(
                bodyName) &&
            bodyName != CommanderBriefing.Unknown
        )
        {
            return bodyName.Trim();
        }


        return
            $"body {body.BodyKey.BodyId} in system {body.BodyKey.SystemAddress}";
    }


    private static string JoinLabels(
        IReadOnlyList<BiologicalSweepClosestCandidateBody> bodies,
        IReadOnlyDictionary<BodyBiologyKey, string> bodyNames)
    {
        string[] labels =
            bodies
                .Select(
                    body =>
                        Label(
                            body,
                            bodyNames))
                .ToArray();


        if (labels.Length == 1)
        {
            return labels[0];
        }


        if (labels.Length == 2)
        {
            return
                $"{labels[0]} and {labels[1]}";
        }


        return
            string.Join(
                ", ",
                labels.Take(
                    labels.Length - 1)) +
            $", and {labels[^1]}";
    }


    private static string DistanceText(
        double distanceLy)
    {
        string value =
            distanceLy.ToString(
                "0.###",
                CultureInfo.InvariantCulture);


        return
            $"{value} ly";
    }
}
