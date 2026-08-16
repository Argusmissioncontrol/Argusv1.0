using Argus.Core;

namespace Argus.Core.Tests;

public sealed class SystemPositionCommanderBriefingServiceTests
{
    [Fact]
    public void RecoverSystemPositions_PopulatesKnowledgeWithoutMutatingCommanderState()
    {
        var service =
            new CommanderBriefingService();


        service.RecoverSystemPositions(
            new[]
            {
                """
                {
                    "timestamp":"2026-08-16T14:41:47Z",
                    "event":"Location",
                    "StarSystem":"Praea Euq UC-J b0",
                    "SystemAddress":673373496833,
                    "StarPos":[177.28125,935.375,220.28125]
                }
                """
            });


        SystemPositionFact fact =
            Assert.IsType<SystemPositionFact>(
                service.SystemPositions.Find(
                    673373496833));


        Assert.Equal(
            "Praea Euq UC-J b0",
            fact.SystemName);

        Assert.Equal(
            177.28125,
            fact.X);

        Assert.Equal(
            935.375,
            fact.Y);

        Assert.Equal(
            220.28125,
            fact.Z);


        Assert.Null(
            service.State.CurrentSystemAddress);

        Assert.Equal(
            CommanderBriefing.Unknown,
            service.State.CurrentSystem);
    }


    [Fact]
    public void Build_FsdJumpFeedsSystemPositionKnowledge()
    {
        var service =
            new CommanderBriefingService();


        service.Build(
            new[]
            {
                """
                {
                    "timestamp":"2026-08-16T15:00:00Z",
                    "event":"FSDJump",
                    "StarSystem":"Destination",
                    "SystemAddress":123456789,
                    "StarPos":[10.5,-20.25,30.75]
                }
                """
            });


        SystemPositionFact fact =
            Assert.IsType<SystemPositionFact>(
                service.SystemPositions.Find(
                    123456789));


        Assert.Equal(
            "Destination",
            fact.SystemName);

        Assert.Equal(10.5, fact.X);
        Assert.Equal(-20.25, fact.Y);
        Assert.Equal(30.75, fact.Z);
    }
}