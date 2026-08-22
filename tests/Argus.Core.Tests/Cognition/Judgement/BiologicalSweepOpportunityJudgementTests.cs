using Argus.Core;
using Argus.Core.Cognition.Judgement;
using Xunit;

namespace Argus.Core.Tests.Cognition.Judgement;

public sealed class BiologicalSweepOpportunityJudgementTests
{
    private readonly BiologicalSweepOpportunityJudgementResolver
        _resolver =
            new();


    [Fact]
    public void NoCandidates_IsKnownEmptyCompleteComparison()
    {
        BiologicalSweepOpportunityJudgement result =
            _resolver.Resolve(
                Array.Empty<
                    BiologicalSweepOpportunityJudgementCandidate>());


        Assert.False(
            result.IsAvailable);

        Assert.True(
            result.IsComplete);

        Assert.Equal(
            BiologicalSweepOpportunityJudgementBasis.None,
            result.Basis);

        Assert.Empty(
            result.LeadingCandidates);
    }


    [Fact]
    public void SingleIncompleteCandidate_IsSoleLeaderWithoutInventingCompleteness()
    {
        BiologicalSweepOpportunityJudgement result =
            _resolver.Resolve(
                new[]
                {
                    Candidate(
                        1,
                        5,
                        signals:
                            4)
                });


        BiologicalSweepOpportunityJudgementCandidate leader =
            Assert.Single(
                result.LeadingCandidates);


        Assert.True(
            result.IsAvailable);

        Assert.False(
            result.IsComplete);

        Assert.Equal(
            BiologicalSweepOpportunityJudgementBasis.OnlyCandidate,
            result.Basis);

        Assert.Equal(
            new BodyBiologyKey(
                1,
                5),
            leader.BodyKey);
    }


    [Fact]
    public void HigherSignals_WithEquallyUnknownValue_IsProvisionalLeader()
    {
        BiologicalSweepOpportunityJudgement result =
            _resolver.Resolve(
                new[]
                {
                    Candidate(
                        10,
                        1,
                        signals:
                            6),

                    Candidate(
                        20,
                        2,
                        signals:
                            3)
                });


        BiologicalSweepOpportunityJudgementCandidate leader =
            Assert.Single(
                result.LeadingCandidates);


        Assert.Equal(
            new BodyBiologyKey(
                10,
                1),
            leader.BodyKey);

        Assert.False(
            result.IsComplete);

        Assert.Equal(
            BiologicalSweepOpportunityJudgementBasis.SignalRichness,
            result.Basis);
    }


    [Fact]
    public void UnknownSignalCount_CannotBeTreatedAsZeroOrEliminated()
    {
        BiologicalSweepOpportunityJudgement result =
            _resolver.Resolve(
                new[]
                {
                    Candidate(
                        10,
                        1,
                        signals:
                            6),

                    Candidate(
                        20,
                        2,
                        signals:
                            null)
                });


        Assert.False(
            result.IsComplete);

        Assert.Equal(
            BiologicalSweepOpportunityJudgementBasis.IncompleteEvidence,
            result.Basis);

        Assert.Equal(
            2,
            result.LeadingCandidates.Count);

        Assert.Contains(
            result.LeadingCandidates,
            candidate =>
                candidate.BodyKey ==
                    new BodyBiologyKey(
                        20,
                        2));
    }


    [Fact]
    public void EqualSignals_WithEquallyUnknownValue_RemainJointLeaders()
    {
        BiologicalSweepOpportunityJudgement result =
            _resolver.Resolve(
                new[]
                {
                    Candidate(
                        10,
                        1,
                        signals:
                            5),

                    Candidate(
                        20,
                        2,
                        signals:
                            5)
                });


        Assert.False(
            result.IsComplete);

        Assert.Equal(
            BiologicalSweepOpportunityJudgementBasis.IncompleteEvidence,
            result.Basis);

        Assert.Equal(
            2,
            result.LeadingCandidates.Count);
    }


    [Fact]
    public void BoundedVersusUnboundedValue_PreventsFalseDominance()
    {
        BiologicalSweepOpportunityJudgement result =
            _resolver.Resolve(
                new[]
                {
                    Candidate(
                        10,
                        1,
                        signals:
                            6,
                        bounded:
                            true,
                        minimum:
                            10_000_000,
                        maximum:
                            20_000_000),

                    Candidate(
                        20,
                        2,
                        signals:
                            4)
                });


        Assert.False(
            result.IsComplete);

        Assert.Equal(
            BiologicalSweepOpportunityJudgementBasis.IncompleteEvidence,
            result.Basis);

        Assert.Equal(
            2,
            result.LeadingCandidates.Count);
    }


    [Fact]
    public void FullyBoundedNonOverlappingValue_WithNoWorseSignals_EarnsUniqueBest()
    {
        BiologicalSweepOpportunityJudgement result =
            _resolver.Resolve(
                new[]
                {
                    Candidate(
                        10,
                        1,
                        signals:
                            6,
                        bounded:
                            true,
                        minimum:
                            21_000_000,
                        maximum:
                            25_000_000),

                    Candidate(
                        20,
                        2,
                        signals:
                            5,
                        bounded:
                            true,
                        minimum:
                            10_000_000,
                        maximum:
                            20_000_000)
                });


        BiologicalSweepOpportunityJudgementCandidate leader =
            Assert.Single(
                result.LeadingCandidates);


        Assert.True(
            result.IsComplete);

        Assert.Equal(
            BiologicalSweepOpportunityJudgementBasis.DominantKnownEvidence,
            result.Basis);

        Assert.Equal(
            new BodyBiologyKey(
                10,
                1),
            leader.BodyKey);
    }


    [Fact]
    public void ValueAdvantageButSignalDisadvantage_RemainsTradeoff()
    {
        BiologicalSweepOpportunityJudgement result =
            _resolver.Resolve(
                new[]
                {
                    Candidate(
                        10,
                        1,
                        signals:
                            3,
                        bounded:
                            true,
                        minimum:
                            21_000_000,
                        maximum:
                            25_000_000),

                    Candidate(
                        20,
                        2,
                        signals:
                            6,
                        bounded:
                            true,
                        minimum:
                            10_000_000,
                        maximum:
                            20_000_000)
                });


        Assert.True(
            result.IsComplete);

        Assert.Equal(
            BiologicalSweepOpportunityJudgementBasis.Tradeoff,
            result.Basis);

        Assert.Equal(
            2,
            result.LeadingCandidates.Count);
    }


    [Fact]
    public void EqualBoundedValue_HigherSignalCount_EarnsUniqueBest()
    {
        BiologicalSweepOpportunityJudgement result =
            _resolver.Resolve(
                new[]
                {
                    Candidate(
                        10,
                        1,
                        signals:
                            6,
                        bounded:
                            true,
                        minimum:
                            15_000_000,
                        maximum:
                            15_000_000),

                    Candidate(
                        20,
                        2,
                        signals:
                            4,
                        bounded:
                            true,
                        minimum:
                            15_000_000,
                        maximum:
                            15_000_000)
                });


        BiologicalSweepOpportunityJudgementCandidate leader =
            Assert.Single(
                result.LeadingCandidates);


        Assert.True(
            result.IsComplete);

        Assert.Equal(
            BiologicalSweepOpportunityJudgementBasis.DominantKnownEvidence,
            result.Basis);

        Assert.Equal(
            new BodyBiologyKey(
                10,
                1),
            leader.BodyKey);
    }


    [Fact]
    public void KnowledgeConflict_CannotBeRankedAway()
    {
        BiologicalSweepOpportunityJudgement result =
            _resolver.Resolve(
                new[]
                {
                    Candidate(
                        10,
                        1,
                        signals:
                            6,
                        bounded:
                            true,
                        minimum:
                            20_000_000,
                        maximum:
                            25_000_000),

                    Candidate(
                        20,
                        2,
                        signals:
                            2,
                        conflict:
                            true)
                });


        Assert.False(
            result.IsComplete);

        Assert.Equal(
            BiologicalSweepOpportunityJudgementBasis.KnowledgeConflict,
            result.Basis);

        Assert.Equal(
            2,
            result.LeadingCandidates.Count);
    }


    [Fact]
    public void DuplicateBodyIdentity_IsRejectedRatherThanSilentlyMerged()
    {
        Assert.Throws<ArgumentException>(
            () =>
                _resolver.Resolve(
                    new[]
                    {
                        Candidate(
                            10,
                            1,
                            signals:
                                6),

                        Candidate(
                            10,
                            1,
                            signals:
                                3)
                    }));
    }


    [Fact]
    public void InputOrder_DoesNotChangeDeterministicLeaderOrdering()
    {
        BiologicalSweepOpportunityJudgement first =
            _resolver.Resolve(
                new[]
                {
                    Candidate(
                        30,
                        3,
                        signals:
                            5),

                    Candidate(
                        10,
                        1,
                        signals:
                            5),

                    Candidate(
                        20,
                        2,
                        signals:
                            5)
                });


        BiologicalSweepOpportunityJudgement second =
            _resolver.Resolve(
                new[]
                {
                    Candidate(
                        20,
                        2,
                        signals:
                            5),

                    Candidate(
                        30,
                        3,
                        signals:
                            5),

                    Candidate(
                        10,
                        1,
                        signals:
                            5)
                });


        BodyBiologyKey[] expected =
        [
            new BodyBiologyKey(
                10,
                1),

            new BodyBiologyKey(
                20,
                2),

            new BodyBiologyKey(
                30,
                3)
        ];


        Assert.Equal(
            expected,
            first.LeadingCandidates
                .Select(
                    candidate =>
                        candidate.BodyKey)
                .ToArray());

        Assert.Equal(
            expected,
            second.LeadingCandidates
                .Select(
                    candidate =>
                        candidate.BodyKey)
                .ToArray());
    }


    private static BiologicalSweepOpportunityJudgementCandidate Candidate(
        long systemAddress,
        int bodyId,
        int? signals,
        bool bounded = false,
        int? minimum = null,
        int? maximum = null,
        bool conflict = false)
    {
        return new BiologicalSweepOpportunityJudgementCandidate(
            BodyKey:
                new BodyBiologyKey(
                    systemAddress,
                    bodyId),

            BodyName:
                string.Concat(
                    "ARGUS Candidate ",
                    systemAddress,
                    "-",
                    bodyId),

            BiologicalSignalCount:
                signals,

            HasKnowledgeConflict:
                conflict,

            IsBodyValueRangeBounded:
                bounded,

            MinimumCatalogueBaseValue:
                minimum,

            MaximumCatalogueBaseValue:
                maximum);
    }
}