using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;
using Argus.Core.Cognition.Understanding;
using Argus.Core.Memory;


namespace Argus.Core.Tests.Cognition.Guidance;


public sealed class KnownRouteGuidanceUnderstandingTests
{
    private static readonly DateTimeOffset CreatedAt =
        DateTimeOffset.Parse(
            "2026-08-16T12:00:00Z");


    [Theory]
    [InlineData("Take me back there.")]
    [InlineData("Take me back there")]
    public void Interpret_ExplicitReturnGuidanceRequest_SeparatesGuidanceMeaning(
        string commanderText)
    {
        CommanderRequestInterpretation result =
            new CommanderRequestInterpreter()
                .Interpret(
                    new CommanderUtterance(
                        commanderText));


        Assert.Equal(
            CommanderRequestKind.GuidanceRequest,
            result.Kind);

        Assert.Equal(
            InformationSubject.Unknown,
            result.InformationSubject);

        Assert.Equal(
            CommanderMemoryRequest.Unknown,
            result.MemoryRequest);

        Assert.Equal(
            CommanderGuidanceReferent.ReturnLocation,
            result.GuidanceReferent);
    }


    [Fact]
    public void Interpret_TakeMeBackWithoutReferent_RemainsUnknown()
    {
        CommanderRequestInterpretation result =
            new CommanderRequestInterpreter()
                .Interpret(
                    new CommanderUtterance(
                        "Take me back."));


        Assert.Equal(
            CommanderRequestKind.Unknown,
            result.Kind);

        Assert.Equal(
            CommanderGuidanceReferent.Unknown,
            result.GuidanceReferent);
    }


    [Fact]
    public void Resolve_UnresolvedReturnLocation_ProvidesStableGuidanceTarget()
    {
        var evidence =
            new ReturnLocationOpenLoop(
                SystemAddress:
                    111,
                BodyId:
                    7,
                SystemName:
                    "Test Return System",
                CreatedAtUtc:
                    CreatedAt,
                ArmedAtUtc:
                    CreatedAt.AddHours(1),
                ResolvedAtUtc:
                    null);

        var resolver =
            new KnownRouteGuidanceTargetResolver();


        KnownRouteGuidanceTarget? target =
            resolver.Resolve(
                CommanderGuidanceReferent.ReturnLocation,
                evidence);


        Assert.NotNull(
            target);

        Assert.Equal(
            111,
            target!.SystemAddress);

        Assert.Equal(
            7,
            target.BodyId);

        Assert.Equal(
            "Test Return System",
            target.SystemName);

        Assert.Same(
            evidence,
            target.ReturnLocationEvidence);
    }


    [Fact]
    public void Resolve_SystemScopedReturnLocation_PreservesSystemScope()
    {
        var evidence =
            new ReturnLocationOpenLoop(
                SystemAddress:
                    222,
                BodyId:
                    null,
                SystemName:
                    "System Only",
                CreatedAtUtc:
                    CreatedAt,
                ArmedAtUtc:
                    CreatedAt.AddMinutes(10),
                ResolvedAtUtc:
                    null);

        var resolver =
            new KnownRouteGuidanceTargetResolver();


        KnownRouteGuidanceTarget? target =
            resolver.Resolve(
                CommanderGuidanceReferent.ReturnLocation,
                evidence);


        Assert.NotNull(
            target);

        Assert.Equal(
            222,
            target!.SystemAddress);

        Assert.Null(
            target.BodyId);

        Assert.Equal(
            "System Only",
            target.SystemName);
    }


    [Fact]
    public void Resolve_UnarmedButUnresolvedReturnLocation_RemainsValidReferent()
    {
        var evidence =
            new ReturnLocationOpenLoop(
                SystemAddress:
                    333,
                BodyId:
                    null,
                SystemName:
                    "Current Return System",
                CreatedAtUtc:
                    CreatedAt,
                ArmedAtUtc:
                    null,
                ResolvedAtUtc:
                    null);

        var resolver =
            new KnownRouteGuidanceTargetResolver();


        KnownRouteGuidanceTarget? target =
            resolver.Resolve(
                CommanderGuidanceReferent.ReturnLocation,
                evidence);


        Assert.NotNull(
            target);

        Assert.Equal(
            333,
            target!.SystemAddress);
    }


    [Fact]
    public void Resolve_ResolvedReturnLocation_IsNotAnActiveGuidanceReferent()
    {
        var evidence =
            new ReturnLocationOpenLoop(
                SystemAddress:
                    444,
                BodyId:
                    null,
                SystemName:
                    "Completed Return",
                CreatedAtUtc:
                    CreatedAt,
                ArmedAtUtc:
                    CreatedAt.AddHours(1),
                ResolvedAtUtc:
                    CreatedAt.AddHours(2));

        var resolver =
            new KnownRouteGuidanceTargetResolver();


        KnownRouteGuidanceTarget? target =
            resolver.Resolve(
                CommanderGuidanceReferent.ReturnLocation,
                evidence);


        Assert.Null(
            target);
    }


    [Fact]
    public void Resolve_MissingReturnLocation_RemainsUnknown()
    {
        var resolver =
            new KnownRouteGuidanceTargetResolver();


        KnownRouteGuidanceTarget? target =
            resolver.Resolve(
                CommanderGuidanceReferent.ReturnLocation,
                returnLocation:
                    null);


        Assert.Null(
            target);
    }


    [Fact]
    public void Resolve_UnknownGuidanceReferent_DoesNotBorrowReturnMemory()
    {
        var evidence =
            new ReturnLocationOpenLoop(
                SystemAddress:
                    555,
                BodyId:
                    null,
                SystemName:
                    "Must Not Be Borrowed",
                CreatedAtUtc:
                    CreatedAt,
                ArmedAtUtc:
                    CreatedAt.AddHours(1),
                ResolvedAtUtc:
                    null);

        var resolver =
            new KnownRouteGuidanceTargetResolver();


        KnownRouteGuidanceTarget? target =
            resolver.Resolve(
                CommanderGuidanceReferent.Unknown,
                evidence);


        Assert.Null(
            target);
    }
}