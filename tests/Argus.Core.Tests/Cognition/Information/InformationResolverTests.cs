using Argus.Core;
using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Information;
using Xunit;

namespace Argus.Core.Tests.Cognition.Information;

/// <summary>
/// Operation INFORMATION RESOLUTION:
///
/// Verifies that understood information requests are resolved
/// against authoritative ARGUS state without generating dialogue.
///
/// C-001 proves that ARGUS can resolve the Commander's current
/// exobiology sampling progress as structured factual information.
/// </summary>
public sealed class InformationResolverTests
{
    [Fact]
    public void Resolve_ExobiologySampleProgress_ReturnsAuthoritativeProgress()
    {
        var state =
            new CommanderState();

        state.SetSampleProgress(
            new ExobiologySampleProgress(
                Completed: 2,
                Required: 3));

        var resolver =
            new InformationResolver();

        InformationResolution result =
            resolver.Resolve(
                InformationSubject.ExobiologySampleProgress,
                state);

        Assert.True(
            result.IsAvailable);

        Assert.Equal(
            InformationSubject.ExobiologySampleProgress,
            result.Subject);

        Assert.Equal(
            2,
            result.Completed);

        Assert.Equal(
            3,
            result.Required);

        Assert.Equal(
            1,
            result.Remaining);
    }
}