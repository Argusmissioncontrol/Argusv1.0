using Argus.Core;

namespace Argus.Core.Tests;


/// <summary>
/// CODEX-02D3.
///
/// Protects runtime composition of StellarRelationshipKnowledge.
///
/// CommanderBriefingService may orchestrate authoritative Frontier evidence
/// into this independent World Knowledge owner.
///
/// It must not:
///
/// - copy stellar truth into CommanderState;
/// - copy stellar truth into BodyEnvironmentKnowledge;
/// - decide biological occurrence;
/// - perform Judgement.
/// </summary>
public sealed class StellarRelationshipBriefingIntegrationTests
{
    private const long SystemAddress =
        84256101090;


    [Fact]
    public void Build_ObservesStellarRelationshipKnowledgeFromJournalHistory()
    {
        var service =
            new CommanderBriefingService();


        service.Build(
            Evidence());


        StellarRelationshipResolution? result =
            service
                .StellarRelationships
                .ResolveNearestStellarAncestor(
                    SystemAddress,
                    28);


        Assert.NotNull(
            result);

        Assert.Equal(
            2,
            result!.StellarAncestor.BodyId);

        Assert.Equal(
            "M",
            result.Star.StarType);

        Assert.Equal(
            "Va",
            result.Star.Luminosity);
    }


    [Fact]
    public void RecoverStellarRelationships_RecoversWorldKnowledgeWithoutMutatingCommanderState()
    {
        var service =
            new CommanderBriefingService();


        service.RecoverStellarRelationships(
            Evidence());


        StellarRelationshipResolution? result =
            service
                .StellarRelationships
                .ResolveNearestStellarAncestor(
                    SystemAddress,
                    28);


        Assert.NotNull(
            result);

        Assert.Null(
            service.State.CurrentSystemAddress);

        Assert.Null(
            service.State.CurrentBodyId);

        Assert.Equal(
            CommanderStatus.Unknown,
            service.State.Status);
    }


    [Fact]
    public void RecoverThenBuild_OverlappingReplayRemainsIdempotent()
    {
        var service =
            new CommanderBriefingService();

        string[] evidence =
            Evidence();


        service.RecoverStellarRelationships(
            evidence);

        service.Build(
            evidence);

        service.Build(
            evidence);


        Assert.Single(
            service
                .StellarRelationships
                .Relationships);

        Assert.Single(
            service
                .StellarRelationships
                .Stars);


        Assert.NotNull(
            service
                .StellarRelationships
                .ResolveNearestStellarAncestor(
                    SystemAddress,
                    28));
    }


    [Fact]
    public void Build_StarScanFeedsStellarKnowledgeButNotPlanetEnvironment()
    {
        var service =
            new CommanderBriefingService();


        service.Build(
            new[]
            {
                Star()
            });


        StellarBodyFact? star =
            service
                .StellarRelationships
                .FindStar(
                    SystemAddress,
                    2);


        Assert.NotNull(
            star);

        Assert.Equal(
            "M",
            star!.StarType);


        // A star Scan belongs to stellar World Knowledge.
        //
        // BodyEnvironmentKnowledge deliberately remains planetary.

        Assert.Empty(
            service.BodyEnvironment.Bodies);

        Assert.Null(
            service.State.CurrentBodyId);

        Assert.Null(
            service.State.CurrentSystemAddress);
    }


    private static string[] Evidence()
    {
        return
        [
            Planet(),
            Star()
        ];
    }


    private static string Planet()
    {
        return
            """
            {
                "timestamp":"2026-08-17T20:00:00Z",
                "event":"Scan",
                "BodyName":"Test World",
                "BodyID":28,
                "SystemAddress":84256101090,
                "PlanetClass":"Rocky body",
                "SemiMajorAxis":174186551570.892334,
                "Parents":[
                    {"Star":2},
                    {"Null":0}
                ]
            }
            """;
    }


    private static string Star()
    {
        return
            """
            {
                "timestamp":"2026-08-17T19:59:00Z",
                "event":"Scan",
                "BodyName":"Test Star",
                "BodyID":2,
                "SystemAddress":84256101090,
                "StarType":"M",
                "Luminosity":"Va"
            }
            """;
    }
}