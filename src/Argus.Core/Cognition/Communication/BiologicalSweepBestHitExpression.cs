using Argus.Core;
using Argus.Core.Cognition.Judgement;

namespace Argus.Core.Cognition.Communication;


/// <summary>
/// BSR-08C.
///
/// Expresses an already-decided Biological Sweep opportunity Judgement.
///
/// Expression owns wording only.
///
/// It does not:
///
/// - inspect Sweep Memory;
/// - access World Knowledge;
/// - assemble opportunity evidence;
/// - compare candidates;
/// - calculate a score;
/// - manufacture probability;
/// - choose or alter the leader set;
/// - grant navigation authority.
/// </summary>
public sealed class BiologicalSweepBestHitExpression
{
    public string Express(
        BiologicalSweepOpportunityJudgement judgement)
    {
        ArgumentNullException.ThrowIfNull(
            judgement);


        if (!judgement.IsAvailable)
        {
            return judgement.IsComplete
                ? "I don't have any biological sweep candidates to compare."
                : "I don't have enough Biological Sweep context to compare the candidates.";
        }


        if (judgement.LeadingCandidates.Count == 0)
        {
            return
                "I don't have enough opportunity evidence to compare the sweep candidates.";
        }


        string leaders =
            JoinLabels(
                judgement.LeadingCandidates);


        string primary =
            judgement.Basis switch
        {
            BiologicalSweepOpportunityJudgementBasis.OnlyCandidate =>
                judgement.IsComplete
                    ? string.Concat(
                        leaders,
                        " is the only sweep candidate I have, so there isn't a meaningful comparison to make.")
                    : string.Concat(
                        leaders,
                        " is the only sweep candidate I have, but its opportunity evidence is incomplete."),

            BiologicalSweepOpportunityJudgementBasis.SignalRichness =>
                ExpressSignalRichness(
                    judgement.LeadingCandidates[0]),

            BiologicalSweepOpportunityJudgementBasis.DominantKnownEvidence =>
                string.Concat(
                    leaders,
                    " looks like the best hit on the evidence I can compare."),

            BiologicalSweepOpportunityJudgementBasis.Tie =>
                string.Concat(
                    leaders,
                    " are tied on the opportunity evidence I can compare."),

            BiologicalSweepOpportunityJudgementBasis.Tradeoff =>
                string.Concat(
                    "I can't call a unique best hit. ",
                    leaders,
                    " trade advantages on the opportunity evidence I can compare."),

            BiologicalSweepOpportunityJudgementBasis.IncompleteEvidence =>
                judgement.LeadingCandidates.Count == 1
                    ? string.Concat(
                        leaders,
                        " is the provisional leader, but missing opportunity evidence prevents a complete comparison.")
                    : string.Concat(
                        "I can't call a unique best hit yet. The opportunity comparison is incomplete, and ",
                        leaders,
                        " remain viable leaders."),

            BiologicalSweepOpportunityJudgementBasis.KnowledgeConflict =>
                string.Concat(
                    "I can't rank the sweep reliably because the biological knowledge conflicts; ",
                    leaders,
                    " remain unresolved."),

            _ =>
                "I don't have enough opportunity evidence to compare the sweep candidates."
        };
        return
            AppendKnownValueUpside(
                primary,
                judgement);
    }


    private static string AppendKnownValueUpside(
        string primary,
        BiologicalSweepOpportunityJudgement judgement)
    {
        if (judgement.KnownValueUpsideCandidates.Count == 0)
        {
            return primary;
        }


        string alternatives =
            JoinLabels(
                judgement.KnownValueUpsideCandidates);


        string acknowledgement =
            judgement.KnownValueUpsideCandidates.Count == 1
                ? string.Concat(
                    alternatives,
                    " does have a higher-value known species possibility than the leader among the catalogue matches I currently know, but that partial evidence does not overturn the comparison.")
                : string.Concat(
                    alternatives,
                    " do have higher-value known species possibilities than the leader among the catalogue matches I currently know, but that partial evidence does not overturn the comparison.");


        return
            string.Concat(
                primary,
                " ",
                acknowledgement);
    }

    private static string ExpressSignalRichness(
        BiologicalSweepOpportunityJudgementCandidate candidate)
    {
        string label =
            Label(
                candidate);


        if (!candidate.BiologicalSignalCount.HasValue)
        {
            return string.Concat(
                label,
                " is the provisional leader, but the opportunity comparison is incomplete.");
        }


        string signalText =
            candidate.BiologicalSignalCount.Value == 1
                ? "1 known biological signal"
                : string.Concat(
                    candidate.BiologicalSignalCount.Value,
                    " known biological signals");


        return string.Concat(
            label,
            " looks like the strongest hit on the evidence I have with ",
            signalText,
            ", but the value side of the comparison is still incomplete.");
    }


    private static string Label(
        BiologicalSweepOpportunityJudgementCandidate candidate)
    {
        if (
            !string.IsNullOrWhiteSpace(
                candidate.BodyName) &&
            candidate.BodyName !=
                CommanderBriefing.Unknown
        )
        {
            return candidate.BodyName.Trim();
        }


        return string.Concat(
            "body ",
            candidate.BodyKey.BodyId,
            " in system ",
            candidate.BodyKey.SystemAddress);
    }


    private static string JoinLabels(
        IReadOnlyList<
            BiologicalSweepOpportunityJudgementCandidate> candidates)
    {
        string[] labels =
            candidates
                .Select(
                    Label)
                .ToArray();


        if (labels.Length == 1)
        {
            return labels[0];
        }


        if (labels.Length == 2)
        {
            return string.Concat(
                labels[0],
                " and ",
                labels[1]);
        }


        return string.Concat(
            string.Join(
                ", ",
                labels.Take(
                    labels.Length - 1)),
            ", and ",
            labels[^1]);
    }
}