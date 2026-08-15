using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;

/// <summary>
/// Protect system-level survey completion Knowledge.
///
/// FSSAllBodiesFound establishes that Frontier has reported all bodies in the
/// system as found.
///
/// This is system survey Knowledge.
///
/// It is not biological Knowledge.
/// It does not establish Commander intent.
/// It does not perform Judgement or communication.
/// </summary>
public sealed class SystemSurveyKnowledgeTests
{
    [Fact]
    public void Observe_FssAllBodiesFound_RecordsSystemCompletion()
    {
        var knowledge =
            new SystemSurveyKnowledge();


        knowledge.Observe(
            new[]
            {
                """
                {
                    "timestamp":"2026-08-10T12:20:35Z",
                    "event":"FSSAllBodiesFound",
                    "SystemName":"Wregoe HX-M b51-0",
                    "SystemAddress":671493334457,
                    "Count":19
                }
                """
            });


        SystemSurveyCompletionKnowledge? system =
            knowledge.Find(
                671493334457);


        Assert.NotNull(
            system);

        Assert.Equal(
            671493334457,
            system.SystemAddress);

        Assert.Equal(
            "Wregoe HX-M b51-0",
            system.SystemName);

        Assert.Equal(
            19,
            system.BodyCount);

        Assert.Equal(
            DateTimeOffset.Parse(
                "2026-08-10T12:20:35Z"),
            system.CompletedObservedAtUtc);

        Assert.Equal(
            DateTimeOffset.Parse(
                "2026-08-10T12:20:35Z"),
            system.CompletedChangedAtUtc);
    }
    [Fact]
    public void Observe_ReemittedIdenticalFssAllBodiesFound_AdvancesEvidenceWithoutChangingMeaning()
    {
        var knowledge =
            new SystemSurveyKnowledge();


        knowledge.Observe(
            new[]
            {
            """
            {
                "timestamp":"2026-08-10T12:07:06Z",
                "event":"FSSAllBodiesFound",
                "SystemName":"Wregoe EB-H c25-3",
                "SystemAddress":908553818842,
                "Count":4
            }
            """,
            """
            {
                "timestamp":"2026-08-10T12:08:06Z",
                "event":"FSSAllBodiesFound",
                "SystemName":"Wregoe EB-H c25-3",
                "SystemAddress":908553818842,
                "Count":4
            }
            """
            });


        SystemSurveyCompletionKnowledge? system =
            knowledge.Find(
                908553818842);


        Assert.NotNull(
            system);

        Assert.Equal(
            DateTimeOffset.Parse(
                "2026-08-10T12:08:06Z"),
            system.CompletedObservedAtUtc);

        Assert.Equal(
            DateTimeOffset.Parse(
                "2026-08-10T12:07:06Z"),
            system.CompletedChangedAtUtc);

        Assert.Equal(
            4,
            system.BodyCount);
    }
    [Fact]
    public void Observe_NewerChangedFssAllBodiesFound_UpdatesMeaning()
    {
        var knowledge =
            new SystemSurveyKnowledge();


        knowledge.Observe(
            new[]
            {
            """
            {
                "timestamp":"2026-08-10T12:00:00Z",
                "event":"FSSAllBodiesFound",
                "SystemName":"Test System",
                "SystemAddress":671493334457,
                "Count":18
            }
            """,
            """
            {
                "timestamp":"2026-08-10T12:10:00Z",
                "event":"FSSAllBodiesFound",
                "SystemName":"Test System",
                "SystemAddress":671493334457,
                "Count":19
            }
            """
            });


        SystemSurveyCompletionKnowledge? system =
            knowledge.Find(
                671493334457);


        Assert.NotNull(
            system);

        Assert.Equal(
            19,
            system.BodyCount);

        Assert.Equal(
            DateTimeOffset.Parse(
                "2026-08-10T12:10:00Z"),
            system.CompletedObservedAtUtc);

        Assert.Equal(
            DateTimeOffset.Parse(
                "2026-08-10T12:10:00Z"),
            system.CompletedChangedAtUtc);
    }
}
