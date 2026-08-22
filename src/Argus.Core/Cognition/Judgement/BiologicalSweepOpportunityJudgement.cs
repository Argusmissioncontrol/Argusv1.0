using Argus.Core;

namespace Argus.Core.Cognition.Judgement;


/// <summary>
/// Why the current Biological Sweep opportunity comparison produced the
/// leading set it did.
///
/// These are semantic Judgement reasons.
///
/// They are not Commander-facing wording.
/// </summary>
public enum BiologicalSweepOpportunityJudgementBasis
{
    None,

    OnlyCandidate,

    SignalRichness,

    DominantKnownEvidence,

    Tie,

    Tradeoff,

    IncompleteEvidence,

    KnowledgeConflict
}


/// <summary>
/// One retained Biological Sweep candidate after factual / Understanding
/// layers have established the evidence Judgement is allowed to compare.
///
/// BiologicalSignalCount is authoritative Frontier biological-signal truth
/// when known.
///
/// A bounded catalogue-value range is allowed only when upstream Understanding
/// has actually established both bounds.
///
/// Unknown is represented by null / false.
///
/// Unknown is never converted to zero.
///
/// This type does not own Memory, World Knowledge, occurrence prediction,
/// telemetry parsing or Expression.
/// </summary>
public sealed record BiologicalSweepOpportunityJudgementCandidate(
    BodyBiologyKey BodyKey,
    string BodyName,
    int? BiologicalSignalCount,
    bool HasKnowledgeConflict,
    bool IsBodyValueRangeBounded,
    int? MinimumCatalogueBaseValue,
    int? MaximumCatalogueBaseValue)
{
    /// <summary>
    /// Highest catalogue base value among species candidates that current
    /// specialist Understanding positively marks Eligible.
    ///
    /// This is non-ranking partial evidence.
    ///
    /// It is not:
    /// - a bounded body value;
    /// - expected payout;
    /// - probability;
    /// - confirmed species presence.
    ///
    /// Null means ARGUS does not currently own a valued Eligible species
    /// possibility for this candidate.
    /// </summary>
    public int? HighestKnownEligibleSpeciesCatalogueBaseValue
    {
        get;
        init;
    }
}


/// <summary>
/// Deterministic BSR-08 comparative Judgement.
///
/// IsAvailable means at least one retained candidate exists.
///
/// IsComplete means all candidates supplied the currently accepted comparable
/// evidence dimensions without Knowledge conflict.
///
/// A complete result may still contain multiple leaders because a genuine tie
/// or evidence tradeoff is a valid result.
///
/// LeadingCandidates is the Pareto-style non-dominated set.
///
/// A single leader in an incomplete result is therefore a provisional
/// evidence-supported leader, not a claim of calibrated probability or
/// guaranteed biological superiority.
/// </summary>
public sealed record BiologicalSweepOpportunityJudgement(
    bool IsAvailable,
    bool IsComplete,
    BiologicalSweepOpportunityJudgementBasis Basis,
    IReadOnlyList<
        BiologicalSweepOpportunityJudgementCandidate> LeadingCandidates)
{
    /// <summary>
    /// Non-leading candidates whose highest currently known Eligible
    /// catalogue possibility exceeds the unique provisional leader's
    /// corresponding known possibility.
    ///
    /// This is an ARGUS Judgement about information worth acknowledging.
    ///
    /// It does not alter LeadingCandidates, Basis, IsComplete or dominance.
    /// </summary>
    public IReadOnlyList<
        BiologicalSweepOpportunityJudgementCandidate>
            KnownValueUpsideCandidates
    {
        get;
        init;
    } =
        Array.Empty<
            BiologicalSweepOpportunityJudgementCandidate>();
}


/// <summary>
/// BSR-08A.
///
/// Owns the smallest deterministic comparative biological-opportunity
/// Judgement.
///
/// It deliberately does not calculate a scalar score.
///
/// Candidate A may eliminate Candidate B only when the accepted evidence proves
/// A is no worse on every comparable dimension and strictly better on at least
/// one.
///
/// Current dimensions:
///
/// - authoritative biological signal count;
/// - genuinely bounded catalogue-value range.
///
/// Missing evidence is not zero.
///
/// Unbounded value knowledge is not a low value.
///
/// Knowledge conflict cannot be ranked away.
///
/// This resolver does not:
///
/// - inspect telemetry;
/// - read or mutate Biological Sweep Memory;
/// - establish biological World Knowledge;
/// - perform occurrence prediction;
/// - manufacture probability;
/// - apply arbitrary signal-versus-value weights;
/// - use distance or route convenience as biological quality;
/// - generate Commander-facing wording;
/// - choose a destination for the Commander.
/// </summary>
public sealed class BiologicalSweepOpportunityJudgementResolver
{
    public BiologicalSweepOpportunityJudgement Resolve(
        IEnumerable<
            BiologicalSweepOpportunityJudgementCandidate> candidates)
    {
        ArgumentNullException.ThrowIfNull(
            candidates);


        BiologicalSweepOpportunityJudgementCandidate[] ordered =
            candidates
                .OrderBy(
                    candidate =>
                        candidate.BodyKey.SystemAddress)
                .ThenBy(
                    candidate =>
                        candidate.BodyKey.BodyId)
                .ToArray();


        Validate(
            ordered);


        if (ordered.Length == 0)
        {
            return new BiologicalSweepOpportunityJudgement(
                IsAvailable:
                    false,

                IsComplete:
                    true,

                Basis:
                    BiologicalSweepOpportunityJudgementBasis.None,

                LeadingCandidates:
                    Array.Empty<
                        BiologicalSweepOpportunityJudgementCandidate>());
        }


        if (ordered.Length == 1)
        {
            BiologicalSweepOpportunityJudgementCandidate only =
                ordered[0];


            return new BiologicalSweepOpportunityJudgement(
                IsAvailable:
                    true,

                IsComplete:
                    HasCompleteEvidence(
                        only),

                Basis:
                    BiologicalSweepOpportunityJudgementBasis
                        .OnlyCandidate,

                LeadingCandidates:
                    ordered);
        }


        if (
            ordered.Any(
                candidate =>
                    candidate.HasKnowledgeConflict)
        )
        {
            return new BiologicalSweepOpportunityJudgement(
                IsAvailable:
                    true,

                IsComplete:
                    false,

                Basis:
                    BiologicalSweepOpportunityJudgementBasis
                        .KnowledgeConflict,

                LeadingCandidates:
                    ordered);
        }


        BiologicalSweepOpportunityJudgementCandidate[] leaders =
            ordered
                .Where(
                    candidate =>
                        !ordered.Any(
                            other =>
                                other.BodyKey !=
                                    candidate.BodyKey &&
                                Dominates(
                                    other,
                                    candidate)))
                .ToArray();


        bool isComplete =
            ordered.All(
                HasCompleteEvidence);


        BiologicalSweepOpportunityJudgementBasis basis =
            ResolveBasis(
                ordered,
                leaders,
                isComplete);


        return new BiologicalSweepOpportunityJudgement(
            IsAvailable:
                true,

            IsComplete:
                isComplete,

            Basis:
                basis,

            LeadingCandidates:
                leaders)
        {
            KnownValueUpsideCandidates =
                ResolveKnownValueUpsideCandidates(
                    ordered,
                    leaders,
                    isComplete)
        };
    }


    private static bool Dominates(
        BiologicalSweepOpportunityJudgementCandidate challenger,
        BiologicalSweepOpportunityJudgementCandidate incumbent)
    {
        bool strictlyBetter =
            false;


        // Signal-count evidence.
        //
        // Both unknown:
        // neither gets an advantage.
        //
        // Only one unknown:
        // the unknown candidate cannot safely lose this comparison.
        if (
            challenger.BiologicalSignalCount.HasValue !=
            incumbent.BiologicalSignalCount.HasValue
        )
        {
            return false;
        }


        if (
            challenger.BiologicalSignalCount.HasValue &&
            incumbent.BiologicalSignalCount.HasValue
        )
        {
            if (
                challenger.BiologicalSignalCount.Value <
                incumbent.BiologicalSignalCount.Value
            )
            {
                return false;
            }


            if (
                challenger.BiologicalSignalCount.Value >
                incumbent.BiologicalSignalCount.Value
            )
            {
                strictlyBetter =
                    true;
            }
        }


        // Catalogue-value evidence.
        //
        // Both unbounded:
        // neither gets a value advantage.
        //
        // One bounded and one unbounded:
        // Unknown / Partial cannot be treated as a low value.
        if (
            challenger.IsBodyValueRangeBounded !=
            incumbent.IsBodyValueRangeBounded
        )
        {
            return false;
        }


        if (
            challenger.IsBodyValueRangeBounded &&
            incumbent.IsBodyValueRangeBounded
        )
        {
            int challengerMinimum =
                challenger
                    .MinimumCatalogueBaseValue!
                    .Value;

            int challengerMaximum =
                challenger
                    .MaximumCatalogueBaseValue!
                    .Value;

            int incumbentMinimum =
                incumbent
                    .MinimumCatalogueBaseValue!
                    .Value;

            int incumbentMaximum =
                incumbent
                    .MaximumCatalogueBaseValue!
                    .Value;


            bool identicalRange =
                challengerMinimum ==
                    incumbentMinimum &&
                challengerMaximum ==
                    incumbentMaximum;


            if (!identicalRange)
            {
                // To prove the challenger no worse on value,
                // its worst bounded case must be at least the
                // incumbent's best bounded case.
                if (
                    challengerMinimum <
                    incumbentMaximum
                )
                {
                    return false;
                }


                if (
                    challengerMinimum >
                    incumbentMaximum
                )
                {
                    strictlyBetter =
                        true;
                }
            }
        }


        return strictlyBetter;
    }


    private static IReadOnlyList<
        BiologicalSweepOpportunityJudgementCandidate>
            ResolveKnownValueUpsideCandidates(
                IReadOnlyList<
                    BiologicalSweepOpportunityJudgementCandidate> all,
                IReadOnlyList<
                    BiologicalSweepOpportunityJudgementCandidate> leaders,
                bool isComplete)
    {
        // BSR-08R1:
        //
        // Partial catalogue-value evidence may deserve acknowledgement,
        // but it must never become another ranking dimension.
        //
        // Only a unique incomplete leader is eligible for this refinement.
        //
        // If the leader's own known eligible value is Unknown, ARGUS cannot
        // truthfully claim that another candidate's known possibility is
        // higher.
        //
        // Knowledge conflict suppresses this secondary acknowledgement.

        if (
            isComplete ||
            leaders.Count != 1 ||
            all.Any(
                candidate =>
                    candidate.HasKnowledgeConflict)
        )
        {
            return
                Array.Empty<
                    BiologicalSweepOpportunityJudgementCandidate>();
        }


        BiologicalSweepOpportunityJudgementCandidate leader =
            leaders[0];


        if (
            !leader
                .HighestKnownEligibleSpeciesCatalogueBaseValue
                .HasValue
        )
        {
            return
                Array.Empty<
                    BiologicalSweepOpportunityJudgementCandidate>();
        }


        BiologicalSweepOpportunityJudgementCandidate[] strongerKnownValue =
            all
                .Where(
                    candidate =>
                        !candidate.BodyKey.Equals(
                            leader.BodyKey) &&
                        candidate
                            .HighestKnownEligibleSpeciesCatalogueBaseValue
                            .HasValue &&
                        candidate
                            .HighestKnownEligibleSpeciesCatalogueBaseValue!
                            .Value >
                        leader
                            .HighestKnownEligibleSpeciesCatalogueBaseValue
                            .Value)
                .ToArray();


        if (strongerKnownValue.Length == 0)
        {
            return
                Array.Empty<
                    BiologicalSweepOpportunityJudgementCandidate>();
        }


        int highestKnownAlternative =
            strongerKnownValue.Max(
                candidate =>
                    candidate
                        .HighestKnownEligibleSpeciesCatalogueBaseValue!
                        .Value);


        return
            strongerKnownValue
                .Where(
                    candidate =>
                        candidate
                            .HighestKnownEligibleSpeciesCatalogueBaseValue ==
                        highestKnownAlternative)
                .OrderBy(
                    candidate =>
                        candidate.BodyKey.SystemAddress)
                .ThenBy(
                    candidate =>
                        candidate.BodyKey.BodyId)
                .ToArray();
    }

    private static BiologicalSweepOpportunityJudgementBasis
        ResolveBasis(
            IReadOnlyList<
                BiologicalSweepOpportunityJudgementCandidate> all,
            IReadOnlyList<
                BiologicalSweepOpportunityJudgementCandidate> leaders,
            bool isComplete)
    {
        if (leaders.Count == 1)
        {
            if (isComplete)
            {
                return
                    BiologicalSweepOpportunityJudgementBasis
                        .DominantKnownEvidence;
            }


            bool allSignalsKnown =
                all.All(
                    candidate =>
                        candidate
                            .BiologicalSignalCount
                            .HasValue);

            bool allValuesUnbounded =
                all.All(
                    candidate =>
                        !candidate
                            .IsBodyValueRangeBounded);


            if (
                allSignalsKnown &&
                allValuesUnbounded
            )
            {
                return
                    BiologicalSweepOpportunityJudgementBasis
                        .SignalRichness;
            }


            return
                BiologicalSweepOpportunityJudgementBasis
                    .IncompleteEvidence;
        }


        if (!isComplete)
        {
            return
                BiologicalSweepOpportunityJudgementBasis
                    .IncompleteEvidence;
        }


        if (AreEquivalent(
                leaders))
        {
            return
                BiologicalSweepOpportunityJudgementBasis
                    .Tie;
        }


        return
            BiologicalSweepOpportunityJudgementBasis
                .Tradeoff;
    }


    private static bool AreEquivalent(
        IReadOnlyList<
            BiologicalSweepOpportunityJudgementCandidate> candidates)
    {
        if (candidates.Count <= 1)
        {
            return true;
        }


        BiologicalSweepOpportunityJudgementCandidate first =
            candidates[0];


        for (
            int index = 1;
            index < candidates.Count;
            index++)
        {
            BiologicalSweepOpportunityJudgementCandidate current =
                candidates[index];


            if (
                first.BiologicalSignalCount !=
                    current.BiologicalSignalCount ||
                first.IsBodyValueRangeBounded !=
                    current.IsBodyValueRangeBounded
            )
            {
                return false;
            }


            if (
                first.IsBodyValueRangeBounded &&
                (
                    first.MinimumCatalogueBaseValue !=
                        current.MinimumCatalogueBaseValue ||
                    first.MaximumCatalogueBaseValue !=
                        current.MaximumCatalogueBaseValue
                )
            )
            {
                return false;
            }
        }


        return true;
    }


    private static bool HasCompleteEvidence(
        BiologicalSweepOpportunityJudgementCandidate candidate)
    {
        return
            !candidate.HasKnowledgeConflict &&
            candidate.BiologicalSignalCount.HasValue &&
            candidate.IsBodyValueRangeBounded &&
            candidate.MinimumCatalogueBaseValue.HasValue &&
            candidate.MaximumCatalogueBaseValue.HasValue;
    }


    private static void Validate(
        IReadOnlyList<
            BiologicalSweepOpportunityJudgementCandidate> candidates)
    {
        var identities =
            new HashSet<BodyBiologyKey>();


        foreach (
            BiologicalSweepOpportunityJudgementCandidate candidate
            in candidates)
        {
            ArgumentNullException.ThrowIfNull(
                candidate);


            if (
                !identities.Add(
                    candidate.BodyKey)
            )
            {
                throw new ArgumentException(
                    "Biological Sweep opportunity Judgement received duplicate body identity.",
                    nameof(candidates));
            }


            if (
                string.IsNullOrWhiteSpace(
                    candidate.BodyName)
            )
            {
                throw new ArgumentException(
                    "Biological Sweep opportunity candidate requires a body name.",
                    nameof(candidates));
            }


            if (
                candidate.BiologicalSignalCount.HasValue &&
                candidate.BiologicalSignalCount.Value < 0
            )
            {
                throw new ArgumentOutOfRangeException(
                    nameof(candidates),
                    "Biological signal count cannot be negative.");
            }


            if (candidate.IsBodyValueRangeBounded)
            {
                if (
                    !candidate.MinimumCatalogueBaseValue.HasValue ||
                    !candidate.MaximumCatalogueBaseValue.HasValue
                )
                {
                    throw new ArgumentException(
                        "A bounded body-value range requires both minimum and maximum values.",
                        nameof(candidates));
                }


                if (
                    candidate.MinimumCatalogueBaseValue.Value >
                    candidate.MaximumCatalogueBaseValue.Value
                )
                {
                    throw new ArgumentException(
                        "A bounded body-value range cannot have minimum above maximum.",
                        nameof(candidates));
                }
            }
            else
            {
                if (
                    candidate.MinimumCatalogueBaseValue.HasValue ||
                    candidate.MaximumCatalogueBaseValue.HasValue
                )
                {
                    throw new ArgumentException(
                        "Unbounded body-value Knowledge must not carry invented bounds.",
                        nameof(candidates));
                }
            }
        }
    }
}