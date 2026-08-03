using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Perception;

namespace Argus.Core.Tests;

public class StatusPerceptionTests
{
    [Fact]
    public void PerceiveSelectedWeaponChange_UnarmedToSampler_ReturnsObservation()
    {
        var previous =
            new EliteStatus(
                Timestamp:
                    DateTimeOffset.Parse(
                        "2026-08-02T18:34:22Z"),
                SelectedWeapon:
                    "$humanoid_fists_name;",
                SelectedWeaponLocalised:
                    "Unarmed");

        var current =
            new EliteStatus(
                Timestamp:
                    DateTimeOffset.Parse(
                        "2026-08-02T18:36:30Z"),
                SelectedWeapon:
                    "$humanoid_sampletool_name;",
                SelectedWeaponLocalised:
                    "Genetic Sampler");

        var perception =
            new StatusPerception();

        Observation? observation =
            perception.PerceiveSelectedWeaponChange(
                previous,
                current);

        Assert.NotNull(
            observation);

        Assert.Equal(
            "SelectedWeaponChanged",
            observation.EventName);

        Assert.Equal(
            current.Timestamp,
            observation.Timestamp);
    }

    [Fact]
    public void PerceiveSelectedWeaponChange_SameWeapon_ReturnsNull()
    {
        var previous =
            new EliteStatus(
                Timestamp:
                    DateTimeOffset.Parse(
                        "2026-08-02T18:36:29Z"),
                SelectedWeapon:
                    "$humanoid_sampletool_name;",
                SelectedWeaponLocalised:
                    "Genetic Sampler");

        var current =
            new EliteStatus(
                Timestamp:
                    DateTimeOffset.Parse(
                        "2026-08-02T18:36:30Z"),
                SelectedWeapon:
                    "$humanoid_sampletool_name;",
                SelectedWeaponLocalised:
                    "Genetic Sampler");

        var perception =
            new StatusPerception();

        Observation? observation =
            perception.PerceiveSelectedWeaponChange(
                previous,
                current);

        Assert.Null(
            observation);
    }

    [Fact]
    public void PerceiveSelectedWeaponChange_SamplerToUnarmed_ReturnsObservation()
    {
        var previous =
            new EliteStatus(
                Timestamp:
                    DateTimeOffset.Parse(
                        "2026-08-02T18:36:30Z"),
                SelectedWeapon:
                    "$humanoid_sampletool_name;",
                SelectedWeaponLocalised:
                    "Genetic Sampler");

        var current =
            new EliteStatus(
                Timestamp:
                    DateTimeOffset.Parse(
                        "2026-08-02T18:37:00Z"),
                SelectedWeapon:
                    "$humanoid_fists_name;",
                SelectedWeaponLocalised:
                    "Unarmed");

        var perception =
            new StatusPerception();

        Observation? observation =
            perception.PerceiveSelectedWeaponChange(
                previous,
                current);

        Assert.NotNull(
            observation);

        Assert.Equal(
            "SelectedWeaponChanged",
            observation.EventName);
    }
}