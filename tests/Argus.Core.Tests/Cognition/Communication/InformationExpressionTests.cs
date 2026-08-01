using Argus.Core.Cognition.Communication;
using Argus.Core.Cognition.Concepts;
using Xunit;

namespace Argus.Core.Tests.Cognition.Communication;

/// <summary>
/// Operation COMMUNICATION:
///
/// Verifies that resolved factual information can be expressed
/// for the Commander without Communication reaching back into
/// authoritative state.
///
/// C-001 proves expression of current exobiology sample progress.
/// </summary>
public sealed class InformationExpressionTests
{
    [Fact]
    public void Express_OneExobiologySampleRemaining_ReturnsExpectedText()
    {
        var resolution =
            new InformationResolution(
                Subject:
                    InformationSubject.ExobiologySampleProgress,
                IsAvailable: true,
                Completed: 2,
                Required: 3,
                Remaining: 1);

        var expression =
            new InformationExpression();

        string result =
            expression.Express(resolution);

        Assert.Equal(
            "One sample remaining.",
            result);
    }
}