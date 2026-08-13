using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Understanding;
using Xunit;

namespace Argus.Core.Tests.Cognition.Understanding;

public sealed class DssMappingPerformanceResolverTests
{
    private static readonly DateTimeOffset Timestamp =
        DateTimeOffset.Parse(
            "2026-08-12T17:19:42Z");


    [Fact]
    public void ThreeOfFour_IsAchievedWithOneProbeToSpare()
    {
        DssMappingPerformanceUnderstanding result =
            Resolve(
                probesUsed: 3,
                efficiencyTarget: 4);


        Assert.Equal(
            DssMappingPerformanceResult.Achieved,
            result.Result);

        Assert.Equal(
            1,
            result.Margin);
    }


    [Fact]
    public void FourOfFour_IsAchievedExactlyOnTarget()
    {
        DssMappingPerformanceUnderstanding result =
            Resolve(
                probesUsed: 4,
                efficiencyTarget: 4);


        Assert.Equal(
            DssMappingPerformanceResult.Achieved,
            result.Result);

        Assert.Equal(
            0,
            result.Margin);
    }


    [Fact]
    public void FiveOfFour_IsMissedByOneProbe()
    {
        DssMappingPerformanceUnderstanding result =
            Resolve(
                probesUsed: 5,
                efficiencyTarget: 4);


        Assert.Equal(
            DssMappingPerformanceResult.Missed,
            result.Result);

        Assert.Equal(
            -1,
            result.Margin);
    }


    [Fact]
    public void ZeroEfficiencyTarget_IsNotApplicableRatherThanManufacturedFailure()
    {
        DssMappingPerformanceUnderstanding result =
            Resolve(
                probesUsed: 2,
                efficiencyTarget: 0);


        Assert.Equal(
            DssMappingPerformanceResult.NotApplicable,
            result.Result);

        Assert.Null(
            result.Margin);
    }


    [Fact]
    public void MissingRequiredPerformanceField_RemainsUnknown()
    {
        var observation =
            new Observation(
                EventName:
                    "SAAScanComplete",
                Timestamp:
                    Timestamp,
                RawData:
                    """
                    {
                        "timestamp":"2026-08-12T17:19:42Z",
                        "event":"SAAScanComplete",
                        "BodyName":"ARGUS Test 4",
                        "SystemAddress":123456789,
                        "BodyID":4,
                        "ProbesUsed":3
                    }
                    """);


        DssMappingPerformanceUnderstanding result =
            Assert.Single(
                new DssMappingPerformanceResolver()
                    .Resolve(
                        new[]
                        {
                            observation
                        }));


        Assert.Equal(
            DssMappingPerformanceResult.Unknown,
            result.Result);

        Assert.Null(
            result.Margin);
    }


    [Fact]
    public void UnrelatedObservation_ProducesNoMappingUnderstanding()
    {
        var observation =
            new Observation(
                EventName:
                    "FSSBodySignals",
                Timestamp:
                    Timestamp,
                RawData:
                    """{"event":"FSSBodySignals"}""");


        Assert.Empty(
            new DssMappingPerformanceResolver()
                .Resolve(
                    new[]
                    {
                        observation
                    }));
    }


    private static DssMappingPerformanceUnderstanding Resolve(
        int probesUsed,
        int efficiencyTarget)
    {
        string raw =
            $$"""
            {
                "timestamp":"2026-08-12T17:19:42Z",
                "event":"SAAScanComplete",
                "BodyName":"Wregoe LY-H c26-0 4 d",
                "SystemAddress":84256101090,
                "BodyID":30,
                "ProbesUsed":{{probesUsed}},
                "EfficiencyTarget":{{efficiencyTarget}}
            }
            """;


        var observation =
            new Observation(
                EventName:
                    "SAAScanComplete",
                Timestamp:
                    Timestamp,
                RawData:
                    raw);


        DssMappingPerformanceUnderstanding result =
            Assert.Single(
                new DssMappingPerformanceResolver()
                    .Resolve(
                        new[]
                        {
                            observation
                        }));


        Assert.Equal(
            "Wregoe LY-H c26-0 4 d",
            result.BodyName);

        Assert.Equal(
            84256101090,
            result.SystemAddress);

        Assert.Equal(
            30,
            result.BodyId);

        Assert.Equal(
            probesUsed,
            result.ProbesUsed);

        Assert.Equal(
            efficiencyTarget,
            result.EfficiencyTarget);


        return result;
    }
}
