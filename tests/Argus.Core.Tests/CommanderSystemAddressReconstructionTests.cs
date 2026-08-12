using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;

public sealed class CommanderSystemAddressReconstructionTests
{
    [Fact]
    public void Reconstruct_FsdJump_RetainsCurrentSystemAddressWithoutInventingBodyIdentity()
    {
        string[] journalLines =
        {
            """
            {
                "timestamp":"2026-08-12T00:00:00Z",
                "event":"FSDJump",
                "StarSystem":"New System",
                "SystemAddress":222222222,
                "StarPos":[12.5,34.0,-56.25]
            }
            """
        };


        var reconstructor =
            new CommanderStateReconstructor();


        CommanderState state =
            reconstructor.Reconstruct(
                journalLines);


        Assert.Equal(
            "New System",
            state.CurrentSystem);

        Assert.Equal(
            222222222,
            state.CurrentSystemAddress);

        Assert.Null(
            state.CurrentBodyId);

        Assert.Equal(
            "In system",
            state.Location);
    }


    [Fact]
    public void Reconstruct_LocationInSystem_RetainsCurrentSystemAddressWithoutInventingBodyIdentity()
    {
        string[] journalLines =
        {
            """
            {
                "timestamp":"2026-08-12T00:00:00Z",
                "event":"Location",
                "StarSystem":"Startup System",
                "SystemAddress":333333333,
                "StarPos":[1.0,2.0,3.0],
                "Docked":false,
                "OnFoot":false
            }
            """
        };


        var reconstructor =
            new CommanderStateReconstructor();


        CommanderState state =
            reconstructor.Reconstruct(
                journalLines);


        Assert.Equal(
            "Startup System",
            state.CurrentSystem);

        Assert.Equal(
            333333333,
            state.CurrentSystemAddress);

        Assert.Null(
            state.CurrentBodyId);

        Assert.Equal(
            "In system",
            state.Location);
    }


    [Fact]
    public void Reconstruct_NewerFsdJump_DoesNotResurrectOlderBodyIdentityFromPreviousSystem()
    {
        string[] journalLines =
        {
            """
            {
                "timestamp":"2026-08-11T23:50:00Z",
                "event":"ScanOrganic",
                "ScanType":"Sample",
                "Species_Localised":"Old Biological Sample",
                "SystemAddress":111111111,
                "Body":7
            }
            """,

            """
            {
                "timestamp":"2026-08-12T00:00:00Z",
                "event":"FSDJump",
                "StarSystem":"Current System",
                "SystemAddress":222222222,
                "StarPos":[12.5,34.0,-56.25]
            }
            """
        };


        var reconstructor =
            new CommanderStateReconstructor();


        CommanderState state =
            reconstructor.Reconstruct(
                journalLines);


        Assert.Equal(
            "Current System",
            state.CurrentSystem);

        Assert.Equal(
            222222222,
            state.CurrentSystemAddress);

        Assert.Null(
            state.CurrentBodyId);
    }
}
