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
    }
}
