using Argus.Core;
using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Understanding;
using Xunit;

namespace Argus.Core.Tests;

/// <summary>
/// Protect system-level biological survey Understanding.
///
/// A semantically new FSSAllBodiesFound observation may establish that a
/// system-level biological survey evaluation is now possible.
///
/// SystemSurveyKnowledge owns system completion truth.
///
/// BiologicalSurveyKnowledge owns accepted body-level biological truth.
///
/// This resolver must not perform Judgement or communication.
/// </summary>
public sealed class SystemBiologicalSurveyResolverTests
{
    [Fact]
    public void Resolve_CompletedSystemWithKnownBiologicalBody_ProducesUnderstanding()
    {
        const string biologicalEvidence =
            """
            {
                "timestamp":"2026-08-10T12:15:20Z",
                "event":"FSSBodySignals",
                "BodyName":"Wregoe HX-M b51-0 7 a",
                "BodyID":12,
                "SystemAddress":671493334457,
                "Signals":[
                    {
                        "Type":"$SAA_SignalType_Biological;",
                        "Count":2
                    }
                ]
            }
            """;

        const string completionEvidence =
            """
            {
                "timestamp":"2026-08-10T12:20:35Z",
                "event":"FSSAllBodiesFound",
                "SystemName":"Wregoe HX-M b51-0",
                "SystemAddress":671493334457,
                "Count":19
            }
            """;


        var biologicalSurvey =
            new BiologicalSurveyKnowledge();

        biologicalSurvey.Observe(
            new[]
            {
                biologicalEvidence
            });


        var systemSurvey =
            new SystemSurveyKnowledge();

        systemSurvey.Observe(
            new[]
            {
                completionEvidence
            });


        var observation =
            new Observation(
                EventName:
                    "FSSAllBodiesFound",
                Timestamp:
                    DateTimeOffset.Parse(
                        "2026-08-10T12:20:35Z"),
                RawData:
                    completionEvidence);


        IReadOnlyList<SystemBiologicalSurveyUnderstanding> results =
            new SystemBiologicalSurveyResolver()
                .Resolve(
                    new[]
                    {
                        observation
                    },
                    systemSurvey,
                    biologicalSurvey);


        SystemBiologicalSurveyUnderstanding result =
            Assert.Single(
                results);

        Assert.Equal(
            671493334457,
            result.SystemAddress);

        Assert.Equal(
            "Wregoe HX-M b51-0",
            result.SystemName);

        Assert.Equal(
            19,
            result.BodyCount);

        SystemBiologicalBodyUnderstanding biologicalBody =
            Assert.Single(
                result.BiologicalBodies);

        Assert.Equal(
            12,
            biologicalBody.BodyKey.BodyId);

        Assert.Equal(
            "Wregoe HX-M b51-0 7 a",
            biologicalBody.BodyName);

        Assert.Equal(
            2,
            biologicalBody.BiologicalSignalCount);
    }
    [Fact]
    public void Resolve_CompletedSystemWithoutKnownBiology_ProducesEmptyBiologicalUnderstanding()
    {
        const string completionEvidence =
            """
        {
            "timestamp":"2026-08-10T11:54:18Z",
            "event":"FSSAllBodiesFound",
            "SystemName":"Wregoe WE-K b52-0",
            "SystemAddress":671761442241,
            "Count":10
        }
        """;


        var biologicalSurvey =
            new BiologicalSurveyKnowledge();


        var systemSurvey =
            new SystemSurveyKnowledge();

        systemSurvey.Observe(
            new[]
            {
            completionEvidence
            });


        var observation =
            new Observation(
                EventName:
                    "FSSAllBodiesFound",
                Timestamp:
                    DateTimeOffset.Parse(
                        "2026-08-10T11:54:18Z"),
                RawData:
                    completionEvidence);


        IReadOnlyList<SystemBiologicalSurveyUnderstanding> results =
            new SystemBiologicalSurveyResolver()
                .Resolve(
                    new[]
                    {
                    observation
                    },
                    systemSurvey,
                    biologicalSurvey);


        SystemBiologicalSurveyUnderstanding result =
            Assert.Single(
                results);

        Assert.Equal(
            671761442241,
            result.SystemAddress);

        Assert.Equal(
            10,
            result.BodyCount);

        Assert.Empty(
            result.BiologicalBodies);
    }
    [Fact]
    public void Resolve_ExactDuplicateFssAllBodiesFound_ProducesOnlyOneUnderstanding()
    {
        const string completionEvidence =
            """
        {
            "timestamp":"2026-08-10T12:07:06Z",
            "event":"FSSAllBodiesFound",
            "SystemName":"Wregoe EB-H c25-3",
            "SystemAddress":908553818842,
            "Count":4
        }
        """;


        var biologicalSurvey =
            new BiologicalSurveyKnowledge();


        var systemSurvey =
            new SystemSurveyKnowledge();

        systemSurvey.Observe(
            new[]
            {
            completionEvidence,
            completionEvidence
            });


        var firstObservation =
            new Observation(
                EventName:
                    "FSSAllBodiesFound",
                Timestamp:
                    DateTimeOffset.Parse(
                        "2026-08-10T12:07:06Z"),
                RawData:
                    completionEvidence);

        var duplicateObservation =
            new Observation(
                EventName:
                    "FSSAllBodiesFound",
                Timestamp:
                    DateTimeOffset.Parse(
                        "2026-08-10T12:07:06Z"),
                RawData:
                    completionEvidence);


        IReadOnlyList<SystemBiologicalSurveyUnderstanding> results =
            new SystemBiologicalSurveyResolver()
                .Resolve(
                    new[]
                    {
                    firstObservation,
                    duplicateObservation
                    },
                    systemSurvey,
                    biologicalSurvey);


        Assert.Single(
            results);
    }
    [Fact]
    public void Resolve_ExactDuplicateOnLaterCall_DoesNotProduceSecondUnderstanding()
    {
        const string completionEvidence =
            """
        {
            "timestamp":"2026-08-10T12:07:06Z",
            "event":"FSSAllBodiesFound",
            "SystemName":"Wregoe EB-H c25-3",
            "SystemAddress":908553818842,
            "Count":4
        }
        """;


        var biologicalSurvey =
            new BiologicalSurveyKnowledge();


        var systemSurvey =
            new SystemSurveyKnowledge();

        systemSurvey.Observe(
            new[]
            {
            completionEvidence,
            completionEvidence
            });


        var observation =
            new Observation(
                EventName:
                    "FSSAllBodiesFound",
                Timestamp:
                    DateTimeOffset.Parse(
                        "2026-08-10T12:07:06Z"),
                RawData:
                    completionEvidence);


        var resolver =
            new SystemBiologicalSurveyResolver();


        IReadOnlyList<SystemBiologicalSurveyUnderstanding> firstResults =
            resolver.Resolve(
                new[]
                {
                observation
                },
                systemSurvey,
                biologicalSurvey);


        IReadOnlyList<SystemBiologicalSurveyUnderstanding> secondResults =
            resolver.Resolve(
                new[]
                {
                observation
                },
                systemSurvey,
                biologicalSurvey);


        Assert.Single(
            firstResults);

        Assert.Empty(
            secondResults);
    }
}