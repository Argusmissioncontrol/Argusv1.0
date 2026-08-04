// -----------------------------------------------------------------------------
// Operation COGNITION
//
// Commander availability interpretation tests.
//
// This test suite validates the boundary where ARGUS converts understood
// Commander activity into communication availability context.
//
// This is intentionally separate from Judgement tests.
//
// Resolver responsibility:
// - interpret context;
// - provide availability state.
//
// Non-responsibility:
// - deciding whether ARGUS communicates.
//
// Judgement consumes this information.
//
// Future revisions may incorporate richer situational evidence.
// -----------------------------------------------------------------------------
using Argus.Core;
using Argus.Core.Cognition.Context;

namespace Argus.Core.Tests.Cognition;

public sealed class CommanderAvailabilityResolverTests
{
    [Fact]
    public void BiologicalSampling_ShouldProduceLimitedAvailability()
    {
        var resolver =
            new CommanderAvailabilityResolver();

        CommanderAvailability result =
            resolver.Resolve(
                CommanderActivity.BiologicalSampling);

        Assert.Equal(
            CommanderAvailability.Limited,
            result);
    }
    [Fact]
    public void InTransit_ShouldProduceAvailableAvailability()
    {
        var resolver =
            new CommanderAvailabilityResolver();

        CommanderAvailability result =
            resolver.Resolve(
                CommanderActivity.InTransit);

        Assert.Equal(
            CommanderAvailability.Available,
            result);
    }

}

