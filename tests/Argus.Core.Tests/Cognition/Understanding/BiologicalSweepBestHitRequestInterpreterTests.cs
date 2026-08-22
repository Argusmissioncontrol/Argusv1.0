using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Understanding;
using Xunit;

namespace Argus.Core.Tests.Cognition.Understanding;

public sealed class BiologicalSweepBestHitRequestInterpreterTests
{
    [Theory]
    [InlineData("Which one looks like the best hit?")]
    [InlineData("Which one looks like the best hit")]
    [InlineData("Which looks like the best hit?")]
    [InlineData("Which looks like the best hit")]
    [InlineData("Which one looks most promising?")]
    [InlineData("Which one looks most promising")]
    public void Interpret_BestHitQuestion_ReturnsBoundedInformationSubject(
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
            InformationSubject.BiologicalSweepBestHit,
            result.InformationSubject);
    }
}