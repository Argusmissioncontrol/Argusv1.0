using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Understanding;

namespace Argus.Core.Tests.Cognition.Understanding;

/// <summary>
/// BSR-03.
///
/// Proves only the Commander's requested information meaning.
///
/// This test does not:
///
/// - resolve sweep candidates;
/// - compare biological counts;
/// - generate Commander-facing wording;
/// - perform Judgement;
/// - grant navigation authority.
/// </summary>
public sealed class BiologicalSweepMostSignalsRequestInterpreterTests
{
    [Fact]
    public void Interpret_WhichOneHadMostBiosignals_ReturnsSweepMostSignalsInformationRequest()
    {
        CommanderRequestInterpretation result =
            new CommanderRequestInterpreter()
                .Interpret(
                    new CommanderUtterance(
                        "Which one had the most biosignals?"));


        Assert.Equal(
            CommanderRequestKind.InformationRequest,
            result.Kind);

        Assert.Equal(
            InformationSubject.BiologicalSweepMostSignals,
            result.InformationSubject);

        Assert.Equal(
            CommanderMemoryRequest.Unknown,
            result.MemoryRequest);
    }
}