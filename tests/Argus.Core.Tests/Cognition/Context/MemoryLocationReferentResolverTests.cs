using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;
using Argus.Core.Cognition.Perception;

namespace Argus.Core.Tests.Cognition.Context;

/// <summary>
/// Operation MEMORY REFERENT CONTEXT:
///
/// Verifies bounded factual resolution of Commander Memory location referents.
///
/// These tests deliberately distinguish:
///
/// - current system State;
/// - selected navigation Destination;
/// - retained CurrentBodyId.
///
/// Selected Destination must never become Commander current-location State.
///
/// Retained CurrentBodyId is not currently accepted as live body-local proof.
/// </summary>
public sealed class MemoryLocationReferentResolverTests
{
    private static readonly DateTimeOffset StatusAt =
        DateTimeOffset.Parse(
            "2026-08-15T18:00:00Z");


    [Fact]
    public void Resolve_CurrentSystem_FreshKnownState_ResolvesCurrentSystem()
    {
        var resolver =
            new MemoryLocationReferentResolver();

        var state =
            State(
                systemAddress:
                    111,
                bodyId:
                    null,
                systemName:
                    " Test System ");

        EliteStatus status =
            Status();


        MemoryLocationReferentContext result =
            resolver.Resolve(
                CommanderMemoryReferent.CurrentSystem,
                state,
                status,
                FreshStatus());


        Assert.True(
            result.IsResolved);

        Assert.False(
            result.IsBodyScoped);

        Assert.Equal(
            111,
            result.SystemAddress);

        Assert.Null(
            result.BodyId);

        Assert.Equal(
            "Test System",
            result.Label);

        Assert.Equal(
            MemoryLocationReferentSource.CurrentSystemState,
            result.Source);
    }


    [Fact]
    public void Resolve_CurrentSystem_UnknownSystemAddress_RemainsUnknown()
    {
        var resolver =
            new MemoryLocationReferentResolver();


        MemoryLocationReferentContext result =
            resolver.Resolve(
                CommanderMemoryReferent.CurrentSystem,
                new CommanderState(),
                Status(),
                FreshStatus());


        Assert.Equal(
            MemoryLocationReferentContext.Unknown,
            result);
    }


    [Fact]
    public void Resolve_CurrentSystem_StaleStatus_RemainsUnknown()
    {
        var resolver =
            new MemoryLocationReferentResolver();


        MemoryLocationReferentContext result =
            resolver.Resolve(
                CommanderMemoryReferent.CurrentSystem,
                State(
                    systemAddress:
                        111,
                    bodyId:
                        null,
                    systemName:
                        "Last Known System"),
                Status(),
                StaleStatus());


        Assert.Equal(
            MemoryLocationReferentContext.Unknown,
            result);
    }


    [Fact]
    public void Resolve_ContextualBody_FreshCoherentDestination_ResolvesSelectedBody()
    {
        var resolver =
            new MemoryLocationReferentResolver();

        var state =
            State(
                systemAddress:
                    111,
                bodyId:
                    null,
                systemName:
                    "Test System");

        EliteStatus status =
            Status(
                new EliteStatusDestination(
                    SystemAddress:
                        111,
                    BodyId:
                        9,
                    Name:
                        " Test System 6 "));


        MemoryLocationReferentContext result =
            resolver.Resolve(
                CommanderMemoryReferent.ContextualBody,
                state,
                status,
                FreshStatus());


        Assert.True(
            result.IsResolved);

        Assert.True(
            result.IsBodyScoped);

        Assert.Equal(
            111,
            result.SystemAddress);

        Assert.Equal(
            9,
            result.BodyId);

        Assert.Equal(
            "Test System 6",
            result.Label);

        Assert.Equal(
            MemoryLocationReferentSource
                .SelectedNavigationDestination,
            result.Source);


        // Resolution must not mutate authoritative Commander State.
        Assert.Null(
            state.CurrentBodyId);
    }


    [Fact]
    public void Resolve_ContextualBody_MismatchedDestinationSystem_RemainsUnknown()
    {
        var resolver =
            new MemoryLocationReferentResolver();

        var state =
            State(
                systemAddress:
                    111,
                bodyId:
                    null,
                systemName:
                    "Current System");

        EliteStatus status =
            Status(
                new EliteStatusDestination(
                    SystemAddress:
                        222,
                    BodyId:
                        9,
                    Name:
                        "Other System 4"));


        MemoryLocationReferentContext result =
            resolver.Resolve(
                CommanderMemoryReferent.ContextualBody,
                state,
                status,
                FreshStatus());


        Assert.Equal(
            MemoryLocationReferentContext.Unknown,
            result);

        Assert.Null(
            state.CurrentBodyId);
    }


    [Fact]
    public void Resolve_ContextualBody_StaleDestination_RemainsUnknown()
    {
        var resolver =
            new MemoryLocationReferentResolver();


        MemoryLocationReferentContext result =
            resolver.Resolve(
                CommanderMemoryReferent.ContextualBody,
                State(
                    systemAddress:
                        111,
                    bodyId:
                        null,
                    systemName:
                        "Current System"),
                Status(
                    new EliteStatusDestination(
                        SystemAddress:
                            111,
                        BodyId:
                            9,
                        Name:
                            "Current System 6")),
                StaleStatus());


        Assert.Equal(
            MemoryLocationReferentContext.Unknown,
            result);
    }


    [Fact]
    public void Resolve_ContextualBody_NoDestination_DoesNotTrustRetainedCurrentBodyId()
    {
        var resolver =
            new MemoryLocationReferentResolver();

        var state =
            State(
                systemAddress:
                    111,
                bodyId:
                    7,
                systemName:
                    "Current System");


        MemoryLocationReferentContext result =
            resolver.Resolve(
                CommanderMemoryReferent.ContextualBody,
                state,
                Status(),
                FreshStatus());


        Assert.Equal(
            MemoryLocationReferentContext.Unknown,
            result);

        Assert.Equal(
            7,
            state.CurrentBodyId);
    }


    [Fact]
    public void Resolve_ContextualBody_UnknownCurrentSystem_RemainsUnknown()
    {
        var resolver =
            new MemoryLocationReferentResolver();

        var state =
            new CommanderState
            {
                CurrentBodyId =
                    7
            };


        MemoryLocationReferentContext result =
            resolver.Resolve(
                CommanderMemoryReferent.ContextualBody,
                state,
                Status(
                    new EliteStatusDestination(
                        SystemAddress:
                            111,
                        BodyId:
                            9,
                        Name:
                            "Test System 6")),
                FreshStatus());


        Assert.Equal(
            MemoryLocationReferentContext.Unknown,
            result);
    }


    [Fact]
    public void Resolve_ContextualPlace_IsNotBroadenedByThisSlice()
    {
        var resolver =
            new MemoryLocationReferentResolver();


        MemoryLocationReferentContext result =
            resolver.Resolve(
                CommanderMemoryReferent.ContextualPlace,
                State(
                    systemAddress:
                        111,
                    bodyId:
                        7,
                    systemName:
                        "Current System"),
                Status(
                    new EliteStatusDestination(
                        SystemAddress:
                            111,
                        BodyId:
                            9,
                        Name:
                            "Current System 6")),
                FreshStatus());


        Assert.Equal(
            MemoryLocationReferentContext.Unknown,
            result);
    }


    private static EliteStatus Status(
        EliteStatusDestination? destination =
            null)
    {
        return new EliteStatus(
            Timestamp:
                StatusAt,
            SelectedWeapon:
                null,
            SelectedWeaponLocalised:
                null,
            Destination:
                destination);
    }


    private static EliteStatusFreshnessContext FreshStatus()
    {
        return new EliteStatusFreshnessContext(
            HasSnapshot:
                true,
            IsFresh:
                true,
            Age:
                TimeSpan.FromSeconds(2));
    }


    private static EliteStatusFreshnessContext StaleStatus()
    {
        return new EliteStatusFreshnessContext(
            HasSnapshot:
                true,
            IsFresh:
                false,
            Age:
                TimeSpan.FromMinutes(5));
    }


    private static CommanderState State(
        long systemAddress,
        int? bodyId,
        string systemName)
    {
        return new CommanderState
        {
            CurrentSystemAddress =
                systemAddress,

            CurrentBodyId =
                bodyId,

            CurrentSystem =
                systemName
        };
    }
}
