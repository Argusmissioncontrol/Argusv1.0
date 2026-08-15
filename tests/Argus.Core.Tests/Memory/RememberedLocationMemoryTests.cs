using Argus.Core.Memory;

namespace Argus.Core.Tests.Memory;

public sealed class RememberedLocationMemoryTests
{
    [Fact]
    public void TryRememberSystem_NewIdentity_AddsSystemScopedMemory()
    {
        var memory =
            new RememberedLocationMemory();

        DateTimeOffset rememberedAt =
            new(
                2026,
                8,
                15,
                20,
                0,
                0,
                TimeSpan.FromHours(2));


        bool remembered =
            memory.TryRememberSystem(
                111,
                " Test System ",
                rememberedAt);


        Assert.True(
            remembered);

        RememberedLocation location =
            Assert.Single(
                memory.Locations);

        Assert.Equal(
            111,
            location.SystemAddress);

        Assert.Null(
            location.BodyId);

        Assert.False(
            location.IsBodyScoped);

        Assert.Equal(
            "Test System",
            location.Label);

        Assert.Equal(
            rememberedAt.ToUniversalTime(),
            location.RememberedAtUtc);
    }


    [Fact]
    public void Locations_DoesNotExposeMutableSemanticCollection()
    {
        var memory =
            new RememberedLocationMemory();


        Assert.True(
            memory.TryRememberSystem(
                111,
                "Test System",
                DateTimeOffset.Parse(
                    "2026-08-15T18:00:00Z")));


        Assert.False(
            memory.Locations is
                List<RememberedLocation>);


        IList<RememberedLocation> exposed =
            Assert.IsAssignableFrom<
                IList<RememberedLocation>>(
                    memory.Locations);


        Assert.True(
            exposed.IsReadOnly);

        Assert.Throws<NotSupportedException>(
            () =>
                exposed.Add(
                    new RememberedLocation(
                        SystemAddress:
                            222,
                        BodyId:
                            null,
                        Label:
                            "Injected",
                        RememberedAtUtc:
                            DateTimeOffset.Parse(
                                "2026-08-15T19:00:00Z"))));


        RememberedLocation location =
            Assert.Single(
                memory.Locations);

        Assert.Equal(
            111,
            location.SystemAddress);
    }

    [Fact]
    public void TryRememberSystem_DistinctSystems_Coexist()
    {
        var memory =
            new RememberedLocationMemory();

        DateTimeOffset rememberedAt =
            DateTimeOffset.Parse(
                "2026-08-15T18:00:00Z");


        Assert.True(
            memory.TryRememberSystem(
                111,
                "First",
                rememberedAt));

        Assert.True(
            memory.TryRememberSystem(
                222,
                "Second",
                rememberedAt.AddMinutes(1)));


        Assert.Equal(
            2,
            memory.Locations.Count);

        Assert.Equal(
            111,
            memory.Locations[0].SystemAddress);

        Assert.Equal(
            222,
            memory.Locations[1].SystemAddress);
    }


    [Fact]
    public void TryRememberSystem_DuplicateIdentity_IsNotAddedOrRewritten()
    {
        var memory =
            new RememberedLocationMemory();

        DateTimeOffset firstAt =
            DateTimeOffset.Parse(
                "2026-08-15T18:00:00Z");


        Assert.True(
            memory.TryRememberSystem(
                111,
                "Original Name",
                firstAt));

        Assert.False(
            memory.TryRememberSystem(
                111,
                "Later Name",
                firstAt.AddHours(1)));


        RememberedLocation location =
            Assert.Single(
                memory.Locations);

        Assert.Equal(
            "Original Name",
            location.Label);

        Assert.Equal(
            firstAt,
            location.RememberedAtUtc);
    }
}
