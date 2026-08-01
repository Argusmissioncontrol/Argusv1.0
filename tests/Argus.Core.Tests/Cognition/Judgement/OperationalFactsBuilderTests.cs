using Argus.Core;
using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Judgement;

namespace Argus.Core.Tests.Cognition;

public sealed class OperationalFactsBuilderTests
{
    [Fact]
    public void Dock_WhenCommanderIsOnFoot_IsUnavailableWithUnknownSafety()
    {
        var state =
            new CommanderState();

        state.SetStatus(
            CommanderStatus.OnFoot);

        var builder =
            new OperationalFactsBuilder();

        OperationalFacts facts =
            builder.Build(
                CommanderIntent.Dock,
                state);

        Assert.Equal(
            ProcedureAvailability.Unavailable,
            facts.ProcedureAvailability);

        Assert.Equal(
            OperationalSafety.Unknown,
            facts.OperationalSafety);
    }
}