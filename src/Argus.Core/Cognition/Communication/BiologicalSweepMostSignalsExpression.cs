using Argus.Core.Cognition.Information;

namespace Argus.Core.Cognition.Communication;

/// <summary>
/// Expresses an already-resolved Biological Sweep most-signals result.
///
/// Expression owns wording only.
///
/// It does not:
///
/// - inspect Sweep Memory;
/// - access Biological World Knowledge;
/// - compare signal counts;
/// - break factual ties;
/// - perform Judgement;
/// - grant navigation authority.
/// </summary>
public sealed class BiologicalSweepMostSignalsExpression
{
    public string Express(
        BiologicalSweepMostSignalsResolution resolution)
    {
        ArgumentNullException.ThrowIfNull(
            resolution);


        if (
            !resolution.IsAvailable ||
            !resolution.BiologicalSignalCount.HasValue ||
            resolution.Bodies.Count == 0
        )
        {
            return resolution.IsComplete
                ? "I don't have any biological sweep candidates to compare."
                : "I don't have enough biological signal-count data to compare the sweep candidates.";
        }


        int count =
            resolution.BiologicalSignalCount.Value;


        if (resolution.Bodies.Count == 1)
        {
            string body =
                Label(
                    resolution.Bodies[0]);


            if (!resolution.IsComplete)
            {
                return
                    $"Of the sweep candidates with known counts, {body} had " +
                    $"{CountText(count)}, but I don't have counts for every candidate.";
            }


            return
                $"{body} had {CountText(count)}.";
        }


        string tiedBodies =
            JoinLabels(
                resolution.Bodies);


        if (!resolution.IsComplete)
        {
            return
                $"Of the sweep candidates with known counts, {tiedBodies} were tied at " +
                $"{CountText(count)}, but I don't have counts for every candidate.";
        }


        return
            $"{tiedBodies} were tied at {CountText(count)}.";
    }


    private static string Label(
        BiologicalSweepMostSignalsBody body)
    {
        if (!string.IsNullOrWhiteSpace(
                body.BodyName))
        {
            return body.BodyName.Trim();
        }


        return
            $"body {body.BodyKey.BodyId} in system {body.BodyKey.SystemAddress}";
    }


    private static string CountText(
        int count)
    {
        return count == 1
            ? "1 biological signal"
            : $"{count} biological signals";
    }


    private static string JoinLabels(
        IReadOnlyList<BiologicalSweepMostSignalsBody> bodies)
    {
        string[] labels =
            bodies
                .Select(
                    Label)
                .ToArray();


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
}