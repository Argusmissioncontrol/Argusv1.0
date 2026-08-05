using Argus.Core;
using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;
using Argus.Core.Cognition.Judgement;
using Argus.Core.Cognition.Perception;

namespace Argus.Core.Tests.Cognition;

public sealed class LowFuelCognitionTests
{
    [Fact]
    public void Parse_StatusWithLowFuelFlag_PreservesFlags()
    {
        const string statusJson =
            """
            {
                "timestamp":"2026-08-04T14:00:00Z",
                "event":"Status",
                "Flags":524288
            }
            """;

        var parser =
            new EliteStatusParser();

        EliteStatus status =
            parser.Parse(
                statusJson);

        Assert.Equal(
            524288,
            status.Flags);
    }

    [Fact]
    public void PerceiveLowFuelWarning_WhenWarningBegins_ReturnsObservation()
    {
        var previous =
            new EliteStatus(
                Timestamp:
                    DateTimeOffset.Parse(
                        "2026-08-04T14:00:00Z"),
                SelectedWeapon: null,
                SelectedWeaponLocalised: null,
                Flags: 0);

        var current =
            new EliteStatus(
                Timestamp:
                    DateTimeOffset.Parse(
                        "2026-08-04T14:00:01Z"),
                SelectedWeapon: null,
                SelectedWeaponLocalised: null,
                Flags: 524288);

        var perception =
            new StatusPerception();

        Observation? observation =
            perception.PerceiveLowFuelWarning(
                previous,
                current);

        Assert.NotNull(
            observation);

        Assert.Equal(
            "LowFuelWarning",
            observation.EventName);

        Assert.Equal(
            current.Timestamp,
            observation.Timestamp);
    }

    [Fact]
    public void PerceiveLowFuelWarning_WhenWarningAlreadyActive_ReturnsNull()
    {
        var previous =
            new EliteStatus(
                Timestamp:
                    DateTimeOffset.Parse(
                        "2026-08-04T14:00:00Z"),
                SelectedWeapon: null,
                SelectedWeaponLocalised: null,
                Flags: 524288);

        var current =
            new EliteStatus(
                Timestamp:
                    DateTimeOffset.Parse(
                        "2026-08-04T14:00:01Z"),
                SelectedWeapon: null,
                SelectedWeaponLocalised: null,
                Flags: 524288);

        var perception =
            new StatusPerception();

        Observation? observation =
            perception.PerceiveLowFuelWarning(
                previous,
                current);

        Assert.Null(
            observation);
    }

    [Fact]
    public void PerceiveLowFuelWarning_WhenFirstSnapshotIsAlreadyLowFuel_ReturnsObservation()
    {
        var current =
            new EliteStatus(
                Timestamp:
                    DateTimeOffset.Parse(
                        "2026-08-04T14:00:01Z"),
                SelectedWeapon: null,
                SelectedWeaponLocalised: null,
                Flags: 524288);

        var perception =
            new StatusPerception();

        Observation? observation =
            perception.PerceiveLowFuelWarning(
                previous: null,
                current);

        Assert.NotNull(
            observation);

        Assert.Equal(
            "LowFuelWarning",
            observation.EventName);
    }

    [Fact]
    public void LowFuelWarning_WhenCommanderAvailabilityIsLimited_InterruptsAsGuardian()
    {
        var previous =
            new EliteStatus(
                Timestamp:
                    DateTimeOffset.Parse(
                        "2026-08-04T14:00:00Z"),
                SelectedWeapon: null,
                SelectedWeaponLocalised: null,
                Flags: 0);

        var current =
            new EliteStatus(
                Timestamp:
                    DateTimeOffset.Parse(
                        "2026-08-04T14:00:01Z"),
                SelectedWeapon: null,
                SelectedWeaponLocalised: null,
                Flags: 524288);

        var perception =
            new StatusPerception();

        Observation? observation =
            perception.PerceiveLowFuelWarning(
                previous,
                current);

        Assert.NotNull(
            observation);

        var attentionResolver =
            new AutonomousAttentionResolver();

        AutonomousAttentionResolution attention =
            attentionResolver.Resolve(
                new List<Observation>
                {
                    observation
                });

        Assert.Equal(
            AttentionTarget.Safety,
            attention.Attention);

        var availabilityResolver =
            new CommanderAvailabilityResolver();

        CommanderAvailability availability =
            availabilityResolver.Resolve(
                CommanderActivity.BiologicalSampling);

        Assert.Equal(
            CommanderAvailability.Limited,
            availability);

        var contextBuilder =
            new AutonomousJudgementContextBuilder();

        AutonomousJudgementContext context =
            contextBuilder.Build(
                attention,
                availability);

        var engine =
            new JudgementEngine();

        JudgementResult result =
            engine.Evaluate(
                context);

        Assert.Equal(
            JudgementOutcome.Interrupt,
            result.Outcome);

        Assert.Equal(
            BehaviourMode.Guardian,
            result.Behaviour);

        Assert.True(
            result.ShouldCommunicate);

        Assert.True(
            result.RequiresImmediateAttention);
    }
}