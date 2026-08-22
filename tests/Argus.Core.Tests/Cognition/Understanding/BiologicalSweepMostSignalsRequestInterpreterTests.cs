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
    [Theory]
    [InlineData("Which one had the most biosignals?")]
    [InlineData("Which one had the most biosignals")]
    [InlineData("Which had the most biosignals?")]
    [InlineData("Which had the most biosignals.")]
    [InlineData("Which had the most biosignals")]
    [InlineData("Which one had the most bio signals?")]
    [InlineData("Which one had the most bio signals.")]
    [InlineData("Which one had the most bio signals")]
    public void Interpret_MostBiosignalsQuestion_ReturnsSweepMostSignalsInformationRequest(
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
            InformationSubject.BiologicalSweepMostSignals,
            result.InformationSubject);

        Assert.Equal(
            CommanderMemoryRequest.Unknown,
            result.MemoryRequest);
    }


    [Fact]
    public void Interpret_MostSignalsWithoutBiologicalQualifier_RemainsUnknown()
    {
        CommanderRequestInterpretation result =
            new CommanderRequestInterpreter()
                .Interpret(
                    new CommanderUtterance(
                        "Which one had the most signals?"));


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