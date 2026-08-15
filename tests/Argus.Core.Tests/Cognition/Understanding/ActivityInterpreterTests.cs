using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Perception;
using Argus.Core.Cognition.Understanding;

namespace Argus.Core.Tests;

public class ActivityInterpreterTests
{
    [Fact]
    public void Interpret_GeneticSamplerSelected_ReturnsBiologicalSampling()
    {
        var observation =
            new Observation(
                EventName: "SelectedWeaponChanged",
                Timestamp:
                    DateTimeOffset.Parse(
                        "2026-08-02T18:36:30Z"),
                RawData:
                    """
                    {
                        "SelectedWeapon":"$humanoid_sampletool_name;",
                        "SelectedWeaponLocalised":"Genetic Sampler"
                    }
                    """);

        var interpreter =
            new ActivityInterpreter();

        CommanderActivity activity =
            interpreter.Interpret(
                observation);

        Assert.Equal(
            CommanderActivity.BiologicalSampling,
            activity);
    }

    [Fact]
    public void Interpret_UnarmedSelected_ReturnsUnknown()
    {
        var observation =
            new Observation(
                EventName: "SelectedWeaponChanged",
                Timestamp:
                    DateTimeOffset.Parse(
                        "2026-08-02T18:34:22Z"),
                RawData:
                    """
                    {
                        "SelectedWeapon":"$humanoid_fists_name;",
                        "SelectedWeaponLocalised":"Unarmed"
                    }
                    """);

        var interpreter =
            new ActivityInterpreter();

        CommanderActivity activity =
            interpreter.Interpret(
                observation);

        Assert.Equal(
            CommanderActivity.Unknown,
            activity);
    }

    [Fact]
    public void Interpret_UnrelatedObservation_ReturnsUnknown()
    {
        var observation =
            new Observation(
                EventName: "Embark",
                Timestamp:
                    DateTimeOffset.UtcNow,
                RawData:
                    """{"event":"Embark"}""");

        var interpreter =
            new ActivityInterpreter();

        CommanderActivity activity =
            interpreter.Interpret(
                observation);

        Assert.Equal(
            CommanderActivity.Unknown,
            activity);
    }
    [Fact]
    public void Interpret_StatusWithGeneticSampler_ReturnsBiologicalSampling()
    {
        var status =
            new EliteStatus(
                Timestamp:
                    DateTimeOffset.Parse(
                        "2026-08-02T18:36:30Z"),
                SelectedWeapon:
                    "$humanoid_sampletool_name;",
                SelectedWeaponLocalised:
                    "Genetic Sampler");

        var interpreter =
            new ActivityInterpreter();

        CommanderActivity activity =
            interpreter.Interpret(
                status);

        Assert.Equal(
            CommanderActivity.BiologicalSampling,
            activity);
    }

    [Fact]
    public void Interpret_StatusWithUnarmed_ReturnsUnknown()
    {
        var status =
            new EliteStatus(
                Timestamp:
                    DateTimeOffset.Parse(
                        "2026-08-02T18:34:22Z"),
                SelectedWeapon:
                    "$humanoid_fists_name;",
                SelectedWeaponLocalised:
                    "Unarmed");

        var interpreter =
            new ActivityInterpreter();

        CommanderActivity activity =
            interpreter.Interpret(
                status);

        Assert.Equal(
            CommanderActivity.Unknown,
            activity);
    }

}