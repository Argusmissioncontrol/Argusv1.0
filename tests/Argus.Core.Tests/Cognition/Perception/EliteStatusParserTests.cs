using Argus.Core.Cognition.Perception;

namespace Argus.Core.Tests;

public class EliteStatusParserTests
{
    [Fact]
    public void Parse_OnFootUnarmed_ReturnsSelectedWeapon()
    {
        const string statusJson =
            """
            {
                "timestamp":"2026-08-02T18:34:22Z",
                "event":"Status",
                "SelectedWeapon":"$humanoid_fists_name;",
                "SelectedWeapon_Localised":"Unarmed"
            }
            """;

        var parser =
            new EliteStatusParser();

        EliteStatus status =
            parser.Parse(
                statusJson);

        Assert.Equal(
            "$humanoid_fists_name;",
            status.SelectedWeapon);

        Assert.Equal(
            "Unarmed",
            status.SelectedWeaponLocalised);
    }

    [Fact]
    public void Parse_GeneticSamplerSelected_ReturnsSampler()
    {
        const string statusJson =
            """
            {
                "timestamp":"2026-08-02T18:36:30Z",
                "event":"Status",
                "SelectedWeapon":"$humanoid_sampletool_name;",
                "SelectedWeapon_Localised":"Genetic Sampler"
            }
            """;

        var parser =
            new EliteStatusParser();

        EliteStatus status =
            parser.Parse(
                statusJson);

        Assert.Equal(
            "$humanoid_sampletool_name;",
            status.SelectedWeapon);

        Assert.Equal(
            "Genetic Sampler",
            status.SelectedWeaponLocalised);
    }

    [Fact]
    public void Parse_StatusWithoutSelectedWeapon_ReturnsNull()
    {
        const string statusJson =
            """
            {
                "timestamp":"2026-08-02T18:33:00Z",
                "event":"Status",
                "Flags":153157646
            }
            """;

        var parser =
            new EliteStatusParser();

        EliteStatus status =
            parser.Parse(
                statusJson);

        Assert.Null(
            status.SelectedWeapon);

        Assert.Null(
            status.SelectedWeaponLocalised);
    }


    [Fact]
    public void Parse_BeingInterdictedFlag_ReportsBeingInterdictedActive()
    {
        const string statusJson =
            """
            {
                "timestamp":"2026-08-23T20:00:00Z",
                "event":"Status",
                "Flags":8388608
            }
            """;


        EliteStatus status =
            new EliteStatusParser()
                .Parse(
                    statusJson);


        Assert.True(
            status.BeingInterdictedActive);
    }


    [Fact]
    public void Parse_WithoutBeingInterdictedFlag_DoesNotClaimInterdiction()
    {
        const string statusJson =
            """
            {
                "timestamp":"2026-08-23T20:00:00Z",
                "event":"Status",
                "Flags":0
            }
            """;


        EliteStatus status =
            new EliteStatusParser()
                .Parse(
                    statusJson);


        Assert.False(
            status.BeingInterdictedActive);
    }
}
