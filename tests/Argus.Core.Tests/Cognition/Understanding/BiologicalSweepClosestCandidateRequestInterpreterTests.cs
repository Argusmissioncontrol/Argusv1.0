using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Understanding;

namespace Argus.Core.Tests.Cognition.Understanding;

/// <summary>
/// BSR-04.
///
/// Proves only the Commander's requested information meaning.
///
/// "Closest" / "nearest" here is a factual Biological Sweep query.
///
/// It does not:
///
/// - calculate spatial distance;
/// - calculate routes or jump counts;
/// - inspect ship capability;
/// - perform Judgement;
/// - grant navigation authority.
///
/// Accepted language must preserve biological Sweep scope.
///
/// Language that changes the referent, distance metric or spatial scale remains
/// Unknown.
/// </summary>
public sealed class BiologicalSweepClosestCandidateRequestInterpreterTests
{
    [Theory]
    [InlineData("Which bio is closest to us?")]
    [InlineData("Which bio is nearest to us?")]
    public void Interpret_BoundedClosestBioLanguage_ReturnsSweepClosestCandidateInformationRequest(
        string text)
    {
        CommanderRequestInterpretation result =
            new CommanderRequestInterpreter()
                .Interpret(
                    new CommanderUtterance(
                        text));


        Assert.Equal(
            CommanderRequestKind.InformationRequest,
            result.Kind);

        Assert.Equal(
            InformationSubject.BiologicalSweepClosestCandidate,
            result.InformationSubject);

        Assert.Equal(
            CommanderMemoryRequest.Unknown,
            result.MemoryRequest);
    }


    [Theory]
    [InlineData("Which one is closest to us?")]
    [InlineData("Which biological is closest to us?")]
    [InlineData("Which system is closest to us?")]
    [InlineData("Which bio is nearest to me?")]
    [InlineData("Which bio is closest by jumps?")]
    [InlineData("Which bio is closest on the surface?")]
    public void Interpret_AmbiguousOrDifferentClosestMeaning_RemainsUnknown(
        string text)
    {
        CommanderRequestInterpretation result =
            new CommanderRequestInterpreter()
                .Interpret(
                    new CommanderUtterance(
                        text));


        Assert.Equal(
            CommanderRequestKind.Unknown,
            result.Kind);

        Assert.Equal(
            InformationSubject.Unknown,
            result.InformationSubject);

        Assert.Equal(
            CommanderMemoryRequest.Unknown,
            result.MemoryRequest);
    }
}
