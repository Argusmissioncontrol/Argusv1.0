using Argus.Core;
using Argus.Core.Cognition.Information;
using Argus.Core.Memory;

namespace Argus.Core.Tests.Cognition.Information;

public sealed class BiologicalSweepMostSignalsResolverTests
{
    private static readonly DateTimeOffset SweepStartedAt =
        DateTimeOffset.Parse(
            "2026-08-16T12:00:00Z");


    [Fact]
    public void Resolve_KnownCandidateCounts_ReturnsHighestSweepCandidateOnly()
    {
        var memory =
            new BiologicalSweepMemory();

        Assert.True(
            memory.TryStart(
                SweepStartedAt));


        var lower =
            new BodyBiologyKey(
                111,
                4);

        var highest =
            new BodyBiologyKey(
                222,
                5);

        var notInSweep =
            new BodyBiologyKey(
                333,
                6);


        Assert.True(
            memory.TryAddCandidate(
                lower));

        Assert.True(
            memory.TryAddCandidate(
                highest));


        var knowledge =
            new BiologicalSurveyKnowledge();

        knowledge.Observe(
            new[]
            {
                Fss(
                    lower,
                    "Lower Candidate",
                    biologicalSignalCount:
                        3),

                Fss(
                    highest,
                    "Highest Candidate",
                    biologicalSignalCount:
                        5),

                Fss(
                    notInSweep,
                    "Not In Sweep",
                    biologicalSignalCount:
                        9)
            });


        BiologicalSweepMostSignalsResolution result =
            new BiologicalSweepMostSignalsResolver()
                .Resolve(
                    memory.CandidateBodyKeys,
                    knowledge);


        Assert.True(
            result.IsAvailable);

        Assert.True(
            result.IsComplete);

        Assert.Equal(
            5,
            result.BiologicalSignalCount);


        BiologicalSweepMostSignalsBody body =
            Assert.Single(
                result.Bodies);


        Assert.Equal(
            highest,
            body.BodyKey);

        Assert.Equal(
            "Highest Candidate",
            body.BodyName);

        Assert.Equal(
            5,
            body.BiologicalSignalCount);
    }


    [Fact]
    public void Resolve_EqualMaximumCounts_PreservesTie()
    {
        var memory =
            new BiologicalSweepMemory();

        Assert.True(
            memory.TryStart(
                SweepStartedAt));


        var first =
            new BodyBiologyKey(
                444,
                7);

        var second =
            new BodyBiologyKey(
                555,
                8);

        var lower =
            new BodyBiologyKey(
                666,
                9);


        Assert.True(
            memory.TryAddCandidate(
                first));

        Assert.True(
            memory.TryAddCandidate(
                second));

        Assert.True(
            memory.TryAddCandidate(
                lower));


        var knowledge =
            new BiologicalSurveyKnowledge();

        knowledge.Observe(
            new[]
            {
                Fss(
                    first,
                    "First Maximum",
                    biologicalSignalCount:
                        6),

                Fss(
                    second,
                    "Second Maximum",
                    biologicalSignalCount:
                        6),

                Fss(
                    lower,
                    "Lower Candidate",
                    biologicalSignalCount:
                        2)
            });


        BiologicalSweepMostSignalsResolution result =
            new BiologicalSweepMostSignalsResolver()
                .Resolve(
                    memory.CandidateBodyKeys,
                    knowledge);


        Assert.True(
            result.IsAvailable);

        Assert.True(
            result.IsComplete);

        Assert.Equal(
            6,
            result.BiologicalSignalCount);

        Assert.Equal(
            2,
            result.Bodies.Count);

        Assert.Contains(
            result.Bodies,
            body =>
                body.BodyKey == first &&
                body.BiologicalSignalCount == 6);

        Assert.Contains(
            result.Bodies,
            body =>
                body.BodyKey == second &&
                body.BiologicalSignalCount == 6);
    }


    private static string Fss(
        BodyBiologyKey bodyKey,
        string bodyName,
        int biologicalSignalCount)
    {
        return
            $$"""
            {
                "timestamp":"2026-08-16T12:10:00Z",
                "event":"FSSBodySignals",
                "BodyName":"{{bodyName}}",
                "BodyID":{{bodyKey.BodyId}},
                "SystemAddress":{{bodyKey.SystemAddress}},
                "Signals":[
                    {
                        "Type":"$SAA_SignalType_Biological;",
                        "Count":{{biologicalSignalCount}}
                    }
                ]
            }
            """;
    }
}