using Argus.Core.Memory;

namespace Argus.Core.Tests.Memory;

public sealed class ReturnLocationMemoryTests
{
    private static readonly DateTimeOffset CreatedAt =
        DateTimeOffset.Parse(
            "2026-08-15T12:00:00Z");


    [Fact]
    public void TryRemember_UnknownSystem_DoesNotInventTarget()
    {
        var memory =
            new ReturnLocationMemory();


        bool created =
            memory.TryRemember(
                new CommanderState(),
                CreatedAt);


        Assert.False(
            created);

        Assert.Null(
            memory.Current);
    }


    [Fact]
    public void TryRemember_KnownSystemWithoutBody_CreatesSystemScopedOpenLoop()
    {
        var memory =
            new ReturnLocationMemory();


        bool created =
            memory.TryRemember(
                State(
                    systemAddress: 111,
                    bodyId: null,
                    systemName: "Test System"),
                CreatedAt);


        Assert.True(
            created);

        Assert.NotNull(
            memory.Current);

        Assert.Equal(
            111,
            memory.Current!.SystemAddress);

        Assert.Null(
            memory.Current.BodyId);

        Assert.Equal(
            "Test System",
            memory.Current.SystemName);

        Assert.False(
            memory.Current.IsArmed);

        Assert.False(
            memory.Current.IsResolved);
    }


    [Fact]
    public void TryRemember_LegacyUnknownSystemLabel_DoesNotPersistUnknownAsMetadata()
    {
        var memory =
            new ReturnLocationMemory();


        bool created =
            memory.TryRemember(
                State(
                    systemAddress: 111,
                    bodyId: null,
                    systemName: "Unknown"),
                CreatedAt);


        Assert.True(
            created);

        Assert.Null(
            memory.Current!.SystemName);
    }

    [Fact]
    public void TryRemember_KnownBody_CreatesBodyScopedOpenLoop()
    {
        var memory =
            new ReturnLocationMemory();


        bool created =
            memory.TryRemember(
                State(
                    systemAddress: 111,
                    bodyId: 7),
                CreatedAt);


        Assert.True(
            created);

        Assert.Equal(
            7,
            memory.Current!.BodyId);

        Assert.True(
            memory.Current.IsBodyScoped);
    }


    [Fact]
    public void TryRemember_ExistingUnresolvedOpenLoop_IsNotSilentlyReplaced()
    {
        var memory =
            new ReturnLocationMemory();

        Assert.True(
            memory.TryRemember(
                State(
                    systemAddress: 111,
                    bodyId: null),
                CreatedAt));


        bool replaced =
            memory.TryRemember(
                State(
                    systemAddress: 222,
                    bodyId: null),
                CreatedAt.AddMinutes(5));


        Assert.False(
            replaced);

        Assert.Equal(
            111,
            memory.Current!.SystemAddress);
    }


    [Fact]
    public void Observe_StillAtRememberedSystem_DoesNotArmOrResolve()
    {
        var memory =
            RememberSystem();


        ReturnLocationMemoryTransition transition =
            memory.Observe(
                State(
                    systemAddress: 111,
                    bodyId: null),
                CreatedAt.AddMinutes(1));


        Assert.Equal(
            ReturnLocationMemoryTransition.None,
            transition);

        Assert.False(
            memory.Current!.IsArmed);

        Assert.False(
            memory.Current.IsResolved);
    }


    [Fact]
    public void Observe_UnknownSystem_DoesNotProveDeparture()
    {
        var memory =
            RememberSystem();


        ReturnLocationMemoryTransition transition =
            memory.Observe(
                new CommanderState(),
                CreatedAt.AddMinutes(1));


        Assert.Equal(
            ReturnLocationMemoryTransition.None,
            transition);

        Assert.False(
            memory.Current!.IsArmed);
    }


    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    public void Observe_DifferentKnownSystemNotLaterThanCreation_DoesNotArm(
        int minuteOffset)
    {
        var memory =
            RememberSystem();


        ReturnLocationMemoryTransition transition =
            memory.Observe(
                State(
                    systemAddress: 222,
                    bodyId: null),
                CreatedAt.AddMinutes(
                    minuteOffset));


        Assert.Equal(
            ReturnLocationMemoryTransition.None,
            transition);

        Assert.False(
            memory.Current!.IsArmed);

        Assert.False(
            memory.Current.IsResolved);
    }

    [Fact]
    public void Observe_DifferentKnownSystem_ArmsSystemScopedReturn()
    {
        var memory =
            RememberSystem();


        ReturnLocationMemoryTransition transition =
            memory.Observe(
                State(
                    systemAddress: 222,
                    bodyId: null),
                CreatedAt.AddMinutes(10));


        Assert.Equal(
            ReturnLocationMemoryTransition.ArmedForReturn,
            transition);

        Assert.True(
            memory.Current!.IsArmed);

        Assert.False(
            memory.Current.IsResolved);
    }


    [Theory]
    [InlineData(9)]
    [InlineData(10)]
    public void Observe_ReturnNotLaterThanArming_DoesNotResolve(
        int returnMinute)
    {
        var memory =
            RememberSystem();


        Assert.Equal(
            ReturnLocationMemoryTransition.ArmedForReturn,
            memory.Observe(
                State(
                    systemAddress: 222,
                    bodyId: null),
                CreatedAt.AddMinutes(10)));


        ReturnLocationMemoryTransition transition =
            memory.Observe(
                State(
                    systemAddress: 111,
                    bodyId: null),
                CreatedAt.AddMinutes(
                    returnMinute));


        Assert.Equal(
            ReturnLocationMemoryTransition.None,
            transition);

        Assert.True(
            memory.Current!.IsArmed);

        Assert.False(
            memory.Current.IsResolved);
    }

    [Fact]
    public void Observe_ArmedSystemThenExactSystemReturn_Resolves()
    {
        var memory =
            RememberSystem();


        _ =
            memory.Observe(
                State(
                    systemAddress: 222,
                    bodyId: null),
                CreatedAt.AddMinutes(10));


        ReturnLocationMemoryTransition transition =
            memory.Observe(
                State(
                    systemAddress: 111,
                    bodyId: null),
                CreatedAt.AddMinutes(20));


        Assert.Equal(
            ReturnLocationMemoryTransition.Resolved,
            transition);

        Assert.True(
            memory.Current!.IsResolved);
    }


    [Fact]
    public void Observe_BodyScopedNullCurrentBody_DoesNotProveDeparture()
    {
        var memory =
            RememberBody();


        ReturnLocationMemoryTransition transition =
            memory.Observe(
                State(
                    systemAddress: 111,
                    bodyId: null),
                CreatedAt.AddMinutes(5));


        Assert.Equal(
            ReturnLocationMemoryTransition.None,
            transition);

        Assert.False(
            memory.Current!.IsArmed);
    }


    [Fact]
    public void Observe_BodyScopedDifferentKnownBody_ArmsReturn()
    {
        var memory =
            RememberBody();


        ReturnLocationMemoryTransition transition =
            memory.Observe(
                State(
                    systemAddress: 111,
                    bodyId: 8),
                CreatedAt.AddMinutes(5));


        Assert.Equal(
            ReturnLocationMemoryTransition.ArmedForReturn,
            transition);

        Assert.True(
            memory.Current!.IsArmed);
    }


    [Fact]
    public void Observe_ArmedBodySystemMatchWithoutBody_DoesNotResolve()
    {
        var memory =
            RememberBody();

        _ =
            memory.Observe(
                State(
                    systemAddress: 222,
                    bodyId: null),
                CreatedAt.AddMinutes(5));


        ReturnLocationMemoryTransition transition =
            memory.Observe(
                State(
                    systemAddress: 111,
                    bodyId: null),
                CreatedAt.AddMinutes(10));


        Assert.Equal(
            ReturnLocationMemoryTransition.None,
            transition);

        Assert.False(
            memory.Current!.IsResolved);
    }


    [Fact]
    public void Observe_ArmedBodyExactIdentityReturn_Resolves()
    {
        var memory =
            RememberBody();

        _ =
            memory.Observe(
                State(
                    systemAddress: 111,
                    bodyId: 8),
                CreatedAt.AddMinutes(5));


        ReturnLocationMemoryTransition transition =
            memory.Observe(
                State(
                    systemAddress: 111,
                    bodyId: 7),
                CreatedAt.AddMinutes(10));


        Assert.Equal(
            ReturnLocationMemoryTransition.Resolved,
            transition);

        Assert.True(
            memory.Current!.IsResolved);
    }


    private static ReturnLocationMemory RememberSystem()
    {
        var memory =
            new ReturnLocationMemory();

        Assert.True(
            memory.TryRemember(
                State(
                    systemAddress: 111,
                    bodyId: null),
                CreatedAt));

        return memory;
    }


    private static ReturnLocationMemory RememberBody()
    {
        var memory =
            new ReturnLocationMemory();

        Assert.True(
            memory.TryRemember(
                State(
                    systemAddress: 111,
                    bodyId: 7),
                CreatedAt));

        return memory;
    }


    private static CommanderState State(
        long systemAddress,
        int? bodyId,
        string systemName = "Test System")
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
