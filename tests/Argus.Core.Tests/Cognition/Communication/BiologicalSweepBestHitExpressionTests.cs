using Argus.Core;
using Argus.Core.Cognition.Communication;
using Argus.Core.Cognition.Judgement;
using Xunit;

namespace Argus.Core.Tests.Cognition.Communication;

public sealed class BiologicalSweepBestHitExpressionTests
{
    private readonly BiologicalSweepBestHitExpression
        _expression =
            new();


    [Fact]
    public void KnownEmptySweep_SaysThereAreNoCandidates()
    {
        string result =
            _expression.Express(
                new BiologicalSweepOpportunityJudgement(
                    IsAvailable:
                        false,

                    IsComplete:
                        true,

                    Basis:
                        BiologicalSweepOpportunityJudgementBasis.None,

                    LeadingCandidates:
                        Array.Empty<
                            BiologicalSweepOpportunityJudgementCandidate>()));


        Assert.Equal(
            "I don't have any biological sweep candidates to compare.",
            result);
    }


    [Fact]
    public void MissingSweepContext_FailsClosed()
    {
        string result =
            _expression.Express(
                new BiologicalSweepOpportunityJudgement(
                    IsAvailable:
                        false,

                    IsComplete:
                        false,

                    Basis:
                        BiologicalSweepOpportunityJudgementBasis.None,

                    LeadingCandidates:
                        Array.Empty<
                            BiologicalSweepOpportunityJudgementCandidate>()));


        Assert.Equal(
            "I don't have enough Biological Sweep context to compare the candidates.",
            result);
    }


    [Fact]
    public void OnlyIncompleteCandidate_DoesNotPretendQualityWasCompared()
    {
        string result =
            _expression.Express(
                Judgement(
                    isComplete:
                        false,

                    basis:
                        BiologicalSweepOpportunityJudgementBasis
                            .OnlyCandidate,

                    Candidate(
                        10,
                        1,
                        "Only Body",
                        4)));


        Assert.Equal(
            "Only Body is the only sweep candidate I have, but its opportunity evidence is incomplete.",
            result);
    }


    [Fact]
    public void SignalRichness_IsExpressedAsProvisionalNotCertain()
    {
        string result =
            _expression.Express(
                Judgement(
                    isComplete:
                        false,

                    basis:
                        BiologicalSweepOpportunityJudgementBasis
                            .SignalRichness,

                    Candidate(
                        10,
                        1,
                        "Signal Leader",
                        6)));


        Assert.Equal(
            "Signal Leader looks like the strongest hit on the evidence I have with 6 known biological signals, but the value side of the comparison is still incomplete.",
            result);
    }


    [Fact]
    public void DominantKnownEvidence_ExpressesAlreadyDecidedLeader()
    {
        string result =
            _expression.Express(
                Judgement(
                    isComplete:
                        true,

                    basis:
                        BiologicalSweepOpportunityJudgementBasis
                            .DominantKnownEvidence,

                    Candidate(
                        10,
                        1,
                        "Evidence Leader",
                        6,
                        bounded:
                            true,
                        minimum:
                            20_000_000,
                        maximum:
                            25_000_000)));


        Assert.Equal(
            "Evidence Leader looks like the best hit on the evidence I can compare.",
            result);
    }


    [Fact]
    public void CompleteTie_PreservesTie()
    {
        string result =
            _expression.Express(
                Judgement(
                    isComplete:
                        true,

                    basis:
                        BiologicalSweepOpportunityJudgementBasis
                            .Tie,

                    Candidate(
                        10,
                        1,
                        "First",
                        5,
                        true,
                        10_000_000,
                        10_000_000),

                    Candidate(
                        20,
                        2,
                        "Second",
                        5,
                        true,
                        10_000_000,
                        10_000_000)));


        Assert.Equal(
            "First and Second are tied on the opportunity evidence I can compare.",
            result);
    }


    [Fact]
    public void CompleteTradeoff_DoesNotInventWinner()
    {
        string result =
            _expression.Express(
                Judgement(
                    isComplete:
                        true,

                    basis:
                        BiologicalSweepOpportunityJudgementBasis
                            .Tradeoff,

                    Candidate(
                        10,
                        1,
                        "Signals",
                        6,
                        true,
                        10_000_000,
                        12_000_000),

                    Candidate(
                        20,
                        2,
                        "Value",
                        3,
                        true,
                        20_000_000,
                        25_000_000)));


        Assert.Equal(
            "I can't call a unique best hit. Signals and Value trade advantages on the opportunity evidence I can compare.",
            result);
    }


    [Fact]
    public void IncompleteMultipleLeaders_RemainViable()
    {
        string result =
            _expression.Express(
                Judgement(
                    isComplete:
                        false,

                    basis:
                        BiologicalSweepOpportunityJudgementBasis
                            .IncompleteEvidence,

                    Candidate(
                        10,
                        1,
                        "Known Body",
                        6),

                    Candidate(
                        20,
                        2,
                        CommanderBriefing.Unknown,
                        null)));


        Assert.Equal(
            "I can't call a unique best hit yet. The opportunity comparison is incomplete, and Known Body and body 2 in system 20 remain viable leaders.",
            result);
    }


    [Fact]
    public void IncompleteUniqueLeader_IsExplicitlyProvisional()
    {
        string result =
            _expression.Express(
                Judgement(
                    isComplete:
                        false,

                    basis:
                        BiologicalSweepOpportunityJudgementBasis
                            .IncompleteEvidence,

                    Candidate(
                        10,
                        1,
                        "Provisional",
                        6)));


        Assert.Equal(
            "Provisional is the provisional leader, but missing opportunity evidence prevents a complete comparison.",
            result);
    }


    [Fact]
    public void KnowledgeConflict_CannotBeVerbalisedAsWinner()
    {
        string result =
            _expression.Express(
                Judgement(
                    isComplete:
                        false,

                    basis:
                        BiologicalSweepOpportunityJudgementBasis
                            .KnowledgeConflict,

                    Candidate(
                        10,
                        1,
                        "First",
                        6),

                    Candidate(
                        20,
                        2,
                        "Second",
                        4)));


        Assert.Equal(
            "I can't rank the sweep reliably because the biological knowledge conflicts; First and Second remain unresolved.",
            result);
    }


    private static BiologicalSweepOpportunityJudgement Judgement(
        bool isComplete,
        BiologicalSweepOpportunityJudgementBasis basis,
        params BiologicalSweepOpportunityJudgementCandidate[] candidates)
    {
        return new BiologicalSweepOpportunityJudgement(
            IsAvailable:
                candidates.Length > 0,

            IsComplete:
                isComplete,

            Basis:
                basis,

            LeadingCandidates:
                candidates);
    }


    private static BiologicalSweepOpportunityJudgementCandidate Candidate(
        long systemAddress,
        int bodyId,
        string bodyName,
        int? signals,
        bool bounded = false,
        int? minimum = null,
        int? maximum = null)
    {
        return new BiologicalSweepOpportunityJudgementCandidate(
            BodyKey:
                new BodyBiologyKey(
                    systemAddress,
                    bodyId),

            BodyName:
                bodyName,

            BiologicalSignalCount:
                signals,

            HasKnowledgeConflict:
                false,

            IsBodyValueRangeBounded:
                bounded,

            MinimumCatalogueBaseValue:
                minimum,

            MaximumCatalogueBaseValue:
                maximum);
    }
}