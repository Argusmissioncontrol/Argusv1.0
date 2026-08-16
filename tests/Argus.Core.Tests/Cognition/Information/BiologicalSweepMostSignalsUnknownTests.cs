using Argus.Core;
using Argus.Core.Cognition.Information;
using Argus.Core.Memory;

namespace Argus.Core.Tests.Cognition.Information;

public sealed class BiologicalSweepMostSignalsUnknownTests
{
    private static readonly DateTimeOffset SweepStartedAt =
        DateTimeOffset.Parse(
            "2026-08-16T12:00:00Z");


    [Fact]
    public void Resolve_KnownLeaderPlusUnknownCandidate_IsAvailableButIncomplete()
    {
        var memory =
            new BiologicalSweepMemory();

        Assert.True(
            memory.TryStart(
                SweepStartedAt));


        var known =
            new BodyBiologyKey(
                111,
                5);

        var unknown =
            new BodyBiologyKey(
                222,
                6);


        Assert.True(
            memory.TryAddCandidate(
                known));

        Assert.True(
            memory.TryAddCandidate(
                unknown));


        var knowledge =
            new BiologicalSurveyKnowledge();

        knowledge.Observe(
            new[]
            {
                Fss(
                    known,
                    "Known Five",
                    biologicalSignalCount:
                        5)
            });


        BiologicalSweepMostSignalsResolution result =
            new BiologicalSweepMostSignalsResolver()
                .Resolve(
                    memory.CandidateBodyKeys,
                    knowledge);


        Assert.True(
            result.IsAvailable);

        Assert.False(
            result.IsComplete);

        Assert.Equal(
            5,
            result.BiologicalSignalCount);


        BiologicalSweepMostSignalsBody body =
            Assert.Single(
                result.Bodies);


        Assert.Equal(
            known,
            body.BodyKey);

        Assert.Equal(
            "Known Five",
            body.BodyName);

        Assert.Equal(
            5,
            body.BiologicalSignalCount);
    }


    [Fact]
    public void Resolve_AllCandidatesUnknown_IsUnavailableAndIncomplete()
    {
        var memory =
            new BiologicalSweepMemory();

        Assert.True(
            memory.TryStart(
                SweepStartedAt));


        Assert.True(
            memory.TryAddCandidate(
                new BodyBiologyKey(
                    333,
                    7)));


        BiologicalSweepMostSignalsResolution result =
            new BiologicalSweepMostSignalsResolver()
                .Resolve(
                    memory.CandidateBodyKeys,
                    new BiologicalSurveyKnowledge());


        Assert.False(
            result.IsAvailable);

        Assert.False(
            result.IsComplete);

        Assert.Null(
            result.BiologicalSignalCount);

        Assert.Empty(
            result.Bodies);
    }


    [Fact]
    public void Resolve_NoCandidates_IsUnavailableButComplete()
    {
        BiologicalSweepMostSignalsResolution result =
            new BiologicalSweepMostSignalsResolver()
                .Resolve(
                    Array.Empty<BodyBiologyKey>(),
                    new BiologicalSurveyKnowledge());


        Assert.False(
            result.IsAvailable);

        Assert.True(
            result.IsComplete);

        Assert.Null(
            result.BiologicalSignalCount);

        Assert.Empty(
            result.Bodies);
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