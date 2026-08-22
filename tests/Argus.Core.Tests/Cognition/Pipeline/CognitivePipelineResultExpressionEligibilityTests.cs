using Argus.Core.Cognition.Concepts;
using Xunit;

namespace Argus.Core.Tests.Cognition.Pipeline;

/// <summary>
/// VOICE-00B2A:
///
/// Verifies that downstream Expression eligibility is an explicit,
/// ARGUS-owned and fail-closed cognitive result constraint.
///
/// These tests do not validate language-model output.
///
/// They prove only the contract that determines whether natural wording may
/// even be considered by downstream Expression.
/// </summary>
public sealed class CognitivePipelineResultExpressionEligibilityTests
{
    [Fact]
    public void Constructor_OmittedEligibility_DefaultsToDeterministicOnly()
    {
        var result =
            new CognitivePipelineResult(
                Communication:
                    "Authoritative ARGUS Communication.",
                Judgement:
                    null);


        Assert.Equal(
            CommunicationExpressionEligibility.DeterministicOnly,
            result.ExpressionEligibility);
    }


    [Fact]
    public void ExplicitCandidateForNaturalVariation_IsPreserved()
    {
        var result =
            new CognitivePipelineResult(
                Communication:
                    "Authoritative ARGUS Communication.",
                Judgement:
                    null)
            {
                ExpressionEligibility =
                    CommunicationExpressionEligibility
                        .CandidateForNaturalVariation
            };


        Assert.Equal(
            CommunicationExpressionEligibility
                .CandidateForNaturalVariation,
            result.ExpressionEligibility);

        Assert.Equal(
            "Authoritative ARGUS Communication.",
            result.Communication);

        Assert.Null(
            result.Judgement);
    }


    [Fact]
    public void DeterministicOnly_IsFailClosedZeroValue()
    {
        Assert.Equal(
            0,
            (int)CommunicationExpressionEligibility
                .DeterministicOnly);
    }
}
