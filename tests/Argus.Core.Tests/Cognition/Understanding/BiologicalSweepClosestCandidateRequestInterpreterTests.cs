using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Understanding;

namespace Argus.Core.Tests.Cognition.Understanding;

/// <summary>
/// BSR-04.
///
/// Proves only the Commander's requested information meaning.
///
/// "Closest" here is a factual Biological Sweep query.
///
/// It does not:
///
/// - calculate spatial distance;
/// - calculate routes or jump counts;
/// - inspect ship capability;
/// - perform Judgement;
/// - grant navigation authority.
/// </summary>
public sealed class BiologicalSweepClosestCandidateRequestInterpreterTests
{
    [Fact]
    public void Interpret_WhichBioIsClosestToUs_ReturnsSweepClosestCandidateInformationRequest()
    {
        CommanderRequestInterpretation result =
            new CommanderRequestInterpreter()
                .Interpret(
                    new CommanderUtterance(
                        "Which bio is closest to us?"));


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
}