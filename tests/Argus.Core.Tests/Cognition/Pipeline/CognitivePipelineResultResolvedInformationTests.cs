using Argus.Core;
using Argus.Core.Cognition;
using Argus.Core.Cognition.Concepts;

namespace Argus.Core.Tests.Cognition.Pipeline;

/// <summary>
/// Verifies that already-resolved authoritative information can survive the
/// CognitivePipeline boundary without changing Commander-facing deterministic
/// Communication or granting downstream natural-expression eligibility.
///
/// This contract does not make model output authoritative.
/// </summary>
public sealed class CognitivePipelineResultResolvedInformationTests
{
    [Fact]
    public void Constructor_OmittedResolvedInformation_DefaultsToNull()
    {
        var result =
            new CognitivePipelineResult(
                Communication:
                    "Authoritative ARGUS Communication.",
                Judgement:
                    null);


        Assert.Null(
            result.ResolvedInformation);

        Assert.Equal(
            CommunicationExpressionEligibility.DeterministicOnly,
            result.ExpressionEligibility);

        Assert.Null(
            result.ApprovedConversationalCommunication);
    }


    [Fact]
    public void Process_SampleProgress_PreservesResolvedInformation()
    {
        var state =
            new CommanderState();

        state.SetSampleProgress(
            new ExobiologySampleProgress(
                Completed:
                    2,
                Required:
                    3));


        CognitivePipelineResult result =
            new CognitivePipeline()
                .Process(
                    "how many samples left?",
                    state);


        Assert.Equal(
            "One sample remaining.",
            result.Communication);

        InformationResolution resolution =
            Assert.IsType<InformationResolution>(
                result.ResolvedInformation);

        Assert.Equal(
            InformationSubject.ExobiologySampleProgress,
            resolution.Subject);

        Assert.True(
            resolution.IsAvailable);

        Assert.Equal(
            2,
            resolution.Completed);

        Assert.Equal(
            3,
            resolution.Required);

        Assert.Equal(
            1,
            resolution.Remaining);

        Assert.Equal(
            CommunicationExpressionEligibility.DeterministicOnly,
            result.ExpressionEligibility);

        Assert.Null(
            result.ApprovedConversationalCommunication);
    }


    [Fact]
    public void ProcessWithInformationKnowledge_KnownEmptyC5Ledger_PreservesResolvedInformation()
    {
        CognitivePipelineResult result =
            new CognitivePipeline()
                .ProcessWithInformationKnowledge(
                    "What's our exobiology worth before bonuses?",
                    new CommanderState(),
                    new UnsoldBiologicalHoldingsKnowledge());


        Assert.Equal(
            "We don't currently have any completed unsold exobiology data.",
            result.Communication);

        InformationResolution resolution =
            Assert.IsType<InformationResolution>(
                result.ResolvedInformation);

        Assert.Equal(
            InformationSubject.UnsoldExobiologyExpectedBaseValue,
            resolution.Subject);

        Assert.True(
            resolution.IsAvailable);

        Assert.Equal(
            0,
            resolution.HoldingCount);

        Assert.Equal(
            0L,
            resolution.ExpectedCatalogueBaseValue);

        Assert.Equal(
            CommunicationExpressionEligibility.DeterministicOnly,
            result.ExpressionEligibility);

        Assert.Null(
            result.ApprovedConversationalCommunication);
    }

    [Fact]
    public void ProcessWithInformationKnowledge_HighValueC5_PreservesApprovedConversationalEnvelope()
    {
        var holdings =
            new UnsoldBiologicalHoldingsKnowledge();

        holdings.Observe(
            new[]
            {
                """
                {
                    "timestamp":"2026-08-23T00:00:00Z",
                    "event":"ScanOrganic",
                    "ScanType":"Analyse",
                    "Genus":"$Codex_Ent_Stratum_Genus_Name;",
                    "Genus_Localised":"Stratum",
                    "Species":"$Codex_Ent_Stratum_07_Name;",
                    "Species_Localised":"Stratum Tectonicas",
                    "Variant":"$Codex_Ent_Stratum_07_Name;_Variant;",
                    "Variant_Localised":"Stratum Tectonicas - Test"
                }
                """
            });


        CognitivePipelineResult result =
            new CognitivePipeline()
                .ProcessWithInformationKnowledge(
                    "What's our exobiology worth before bonuses?",
                    new CommanderState(),
                    holdings);


        Assert.Equal(
            "We're sitting on 19,010,800 credits in catalogue base value, before bonuses.",
            result.Communication);

        InformationResolution resolution =
            Assert.IsType<InformationResolution>(
                result.ResolvedInformation);

        Assert.Equal(
            InformationSubject.UnsoldExobiologyExpectedBaseValue,
            resolution.Subject);

        Assert.True(
            resolution.IsAvailable);

        Assert.Equal(
            1,
            resolution.HoldingCount);

        Assert.Equal(
            19_010_800L,
            resolution.ExpectedCatalogueBaseValue);

        Assert.Equal(
            CommunicationExpressionEligibility
                .CandidateForNaturalVariation,
            result.ExpressionEligibility);

        Assert.Equal(
            "We're sitting on about 19 million credits in catalogue base value, before bonuses.",
            result.ApprovedConversationalCommunication);
    }
}
