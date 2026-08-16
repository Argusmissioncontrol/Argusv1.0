using Argus.Core;
using Argus.Core.Cognition.Understanding;
using Argus.Core.Memory;

namespace Argus.Core.Tests.Cognition.Understanding;

public sealed class BiologicalSweepCandidateResolverTests
{
    private static readonly DateTimeOffset SweepStartedAt =
        DateTimeOffset.Parse(
            "2026-08-10T12:05:00Z");


    [Fact]
    public void Resolve_BiologyObservedOnlyBeforeSweep_DoesNotQualify()
    {
        const string evidence =
            """
            {
                "timestamp":"2026-08-10T12:00:00Z",
                "event":"FSSBodySignals",
                "BodyName":"ARGUS Test Body",
                "BodyID":15,
                "SystemAddress":1458376676066,
                "Signals":[
                    {
                        "Type":"$SAA_SignalType_Biological;",
                        "Count":4
                    }
                ]
            }
            """;


        var knowledge =
            new BiologicalSurveyKnowledge();

        knowledge.Observe(
            new[]
            {
                evidence
            });


        var sweep =
            new BiologicalSweep(
                SweepStartedAt);


        IReadOnlyList<BodyBiologyKey> candidates =
            new BiologicalSweepCandidateResolver()
                .Resolve(
                    sweep,
                    knowledge);


        Assert.Empty(
            candidates);
    }


    [Fact]
    public void Resolve_IdenticalBiologyReobservedDuringSweep_Qualifies()
    {
        const string originalEvidence =
            """
            {
                "timestamp":"2026-08-10T12:00:00Z",
                "event":"FSSBodySignals",
                "BodyName":"ARGUS Test Body",
                "BodyID":15,
                "SystemAddress":1458376676066,
                "Signals":[
                    {
                        "Type":"$SAA_SignalType_Biological;",
                        "Count":4
                    }
                ]
            }
            """;

        const string repeatedDuringSweep =
            """
            {
                "timestamp":"2026-08-10T12:10:00Z",
                "event":"FSSBodySignals",
                "BodyName":"ARGUS Test Body",
                "BodyID":15,
                "SystemAddress":1458376676066,
                "Signals":[
                    {
                        "Type":"$SAA_SignalType_Biological;",
                        "Count":4
                    }
                ]
            }
            """;


        var knowledge =
            new BiologicalSurveyKnowledge();

        knowledge.Observe(
            new[]
            {
                originalEvidence,
                repeatedDuringSweep
            });


        BodyBiologyKnowledge body =
            Assert.IsType<BodyBiologyKnowledge>(
                knowledge.Find(
                    1458376676066,
                    15));


        // Important BSR-02 distinction:
        //
        // The biological fact originally became true before the sweep.
        // Re-observing the same authoritative fact during the sweep does not
        // manufacture a new World Knowledge change.

        Assert.Equal(
            DateTimeOffset.Parse(
                "2026-08-10T12:00:00Z"),
            body.BiologicalSignalChangedAtUtc);

        Assert.Equal(
            DateTimeOffset.Parse(
                "2026-08-10T12:10:00Z"),
            body.BiologicalSignalObservedAtUtc);


        var sweep =
            new BiologicalSweep(
                SweepStartedAt);


        IReadOnlyList<BodyBiologyKey> candidates =
            new BiologicalSweepCandidateResolver()
                .Resolve(
                    sweep,
                    knowledge);


        BodyBiologyKey candidate =
            Assert.Single(
                candidates);

        Assert.Equal(
            new BodyBiologyKey(
                1458376676066,
                15),
            candidate);
    }
}