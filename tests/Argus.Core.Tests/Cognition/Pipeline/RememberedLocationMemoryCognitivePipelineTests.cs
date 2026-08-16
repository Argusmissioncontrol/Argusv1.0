using Argus.Core.Cognition;
using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;
using Argus.Core.Cognition.Perception;
using Argus.Core.Memory;

namespace Argus.Core.Tests.Cognition.Pipeline;

public sealed class RememberedLocationMemoryCognitivePipelineTests
{
    private static readonly DateTimeOffset RequestAt =
        DateTimeOffset.Parse(
            "2026-08-15T19:30:00Z");


    [Fact]
    public void RememberSystem_FreshKnownSystem_CreatesDurableRememberedLocation()
    {
        string directory =
            CreateTemporaryDirectory();

        try
        {
            string rememberedPath =
                Path.Combine(
                    directory,
                    "remembered-locations.json");

            string returnPath =
                Path.Combine(
                    directory,
                    "return-location.json");

            var rememberedMemory =
                new DurableRememberedLocationMemory(
                    new RememberedLocationMemoryFileStore(
                        rememberedPath));

            var returnMemory =
                new DurableReturnLocationMemory(
                    new ReturnLocationMemoryFileStore(
                        returnPath));

            var pipeline =
                new CognitivePipeline();


            CognitivePipelineResult result =
                pipeline
                    .ProcessWithInformationKnowledgeAndLocationMemory(
                        "Remember this system.",
                        State(
                            systemAddress:
                                111,
                            systemName:
                                "Test System"),
                        new UnsoldBiologicalHoldingsKnowledge(),
                        Resources(
                            returnMemory,
                            rememberedMemory,
                            Status(),
                            FreshStatus()));


            RememberedLocation location =
                Assert.Single(
                    rememberedMemory.Locations);

            Assert.Equal(
                111,
                location.SystemAddress);

            Assert.Null(
                location.BodyId);

            Assert.Equal(
                "Test System",
                location.Label);

            Assert.Equal(
                RequestAt,
                location.RememberedAtUtc);

            Assert.True(
                File.Exists(
                    rememberedPath));


            var reloaded =
                new DurableRememberedLocationMemory(
                    new RememberedLocationMemoryFileStore(
                        rememberedPath));

            Assert.Single(
                reloaded.Locations);

            Assert.Null(
                returnMemory.Current);

            Assert.False(
                File.Exists(
                    returnPath));

            Assert.Equal(
                "Got it. I've pinned Test System.",
                result.Communication);

            Assert.Null(
                result.Judgement);
        }
        finally
        {
            Directory.Delete(
                directory,
                recursive:
                    true);
        }
    }


    [Fact]
    public void ReturnRequest_CombinedLocationMemoryEntry_RoutesOnlyToReturnMemory()
    {
        string directory =
            CreateTemporaryDirectory();

        try
        {
            string rememberedPath =
                Path.Combine(
                    directory,
                    "remembered-locations.json");

            string returnPath =
                Path.Combine(
                    directory,
                    "return-location.json");

            var rememberedMemory =
                RememberedMemory(
                    rememberedPath);

            var returnMemory =
                new DurableReturnLocationMemory(
                    new ReturnLocationMemoryFileStore(
                        returnPath));

            var pipeline =
                new CognitivePipeline();


            CognitivePipelineResult result =
                pipeline
                    .ProcessWithInformationKnowledgeAndLocationMemory(
                        "Remember this place. I want to come back.",
                        State(
                            111,
                            "Test System"),
                        new UnsoldBiologicalHoldingsKnowledge(),
                        Resources(
                            returnMemory,
                            rememberedMemory,
                            Status(),
                            FreshStatus()));


            Assert.NotNull(
                returnMemory.Current);

            Assert.Equal(
                111,
                returnMemory.Current!.SystemAddress);

            Assert.True(
                File.Exists(
                    returnPath));

            Assert.Empty(
                rememberedMemory.Locations);

            Assert.False(
                File.Exists(
                    rememberedPath));

            Assert.Null(
                result.Communication);

            Assert.Null(
                result.Judgement);
        }
        finally
        {
            Directory.Delete(
                directory,
                recursive:
                    true);
        }
    }

    [Fact]
    public void RememberSystem_StaleStatus_DoesNotCreateMemory()
    {
        string directory =
            CreateTemporaryDirectory();

        try
        {
            string path =
                Path.Combine(
                    directory,
                    "remembered-locations.json");

            var rememberedMemory =
                RememberedMemory(
                    path);

            var pipeline =
                new CognitivePipeline();


            _ =
                pipeline
                    .ProcessWithInformationKnowledgeAndLocationMemory(
                        "Remember this system.",
                        State(
                            111,
                            "Last Known System"),
                        new UnsoldBiologicalHoldingsKnowledge(),
                        Resources(
                            returnMemory:
                                null,
                            rememberedMemory,
                            Status(),
                            StaleStatus()));


            Assert.Empty(
                rememberedMemory.Locations);

            Assert.False(
                File.Exists(
                    path));
        }
        finally
        {
            Directory.Delete(
                directory,
                recursive:
                    true);
        }
    }


    [Fact]
    public void RememberSystem_NoStatusSnapshot_DoesNotCreateMemory()
    {
        string directory =
            CreateTemporaryDirectory();

        try
        {
            string path =
                Path.Combine(
                    directory,
                    "remembered-locations.json");

            var rememberedMemory =
                RememberedMemory(
                    path);

            var pipeline =
                new CognitivePipeline();


            _ =
                pipeline
                    .ProcessWithInformationKnowledgeAndLocationMemory(
                        "Remember this system.",
                        State(
                            111,
                            "Last Known System"),
                        new UnsoldBiologicalHoldingsKnowledge(),
                        Resources(
                            returnMemory:
                                null,
                            rememberedMemory,
                            status:
                                null,
                            NoStatus()));


            Assert.Empty(
                rememberedMemory.Locations);

            Assert.False(
                File.Exists(
                    path));
        }
        finally
        {
            Directory.Delete(
                directory,
                recursive:
                    true);
        }
    }


    [Fact]
    public void RememberSystem_DuplicateIdentity_RemainsSingleMemory()
    {
        string directory =
            CreateTemporaryDirectory();

        try
        {
            string path =
                Path.Combine(
                    directory,
                    "remembered-locations.json");

            var rememberedMemory =
                RememberedMemory(
                    path);

            var pipeline =
                new CognitivePipeline();


            _ =
                pipeline
                    .ProcessWithInformationKnowledgeAndLocationMemory(
                        "Remember this system.",
                        State(
                            111,
                            "Original"),
                        new UnsoldBiologicalHoldingsKnowledge(),
                        Resources(
                            returnMemory:
                                null,
                            rememberedMemory,
                            Status(),
                            FreshStatus()));


            _ =
                pipeline
                    .ProcessWithInformationKnowledgeAndLocationMemory(
                        "Remember this system.",
                        State(
                            111,
                            "Later Name"),
                        new UnsoldBiologicalHoldingsKnowledge(),
                        Resources(
                            returnMemory:
                                null,
                            rememberedMemory,
                            Status(),
                            FreshStatus()));


            RememberedLocation location =
                Assert.Single(
                    rememberedMemory.Locations);

            Assert.Equal(
                "Original",
                location.Label);

            Assert.Equal(
                RequestAt,
                location.RememberedAtUtc);
        }
        finally
        {
            Directory.Delete(
                directory,
                recursive:
                    true);
        }
    }


    [Fact]
    public void RememberSystem_DoesNotChangeContinuingObjective()
    {
        string directory =
            CreateTemporaryDirectory();

        try
        {
            var pipeline =
                new CognitivePipeline();

            pipeline.Process(
                "I'm hunting biologicals for a while.",
                new CommanderState());

            var rememberedMemory =
                RememberedMemory(
                    Path.Combine(
                        directory,
                        "remembered-locations.json"));


            _ =
                pipeline
                    .ProcessWithInformationKnowledgeAndLocationMemory(
                        "Remember this system.",
                        State(
                            111,
                            "Test System"),
                        new UnsoldBiologicalHoldingsKnowledge(),
                        Resources(
                            returnMemory:
                                null,
                            rememberedMemory,
                            Status(),
                            FreshStatus()));


            Assert.Equal(
                Argus.Core.Cognition.Concepts.CommanderObjective
                    .BiologicalSearch,
                pipeline.CurrentObjective.Objective);
        }
        finally
        {
            Directory.Delete(
                directory,
                recursive:
                    true);
        }
    }


    [Fact]
    public void RememberSystem_PersistenceFailure_IsNotSilentlyAccepted()
    {
        string directory =
            CreateTemporaryDirectory();

        try
        {
            string blockingFile =
                Path.Combine(
                    directory,
                    "not-a-directory");

            File.WriteAllText(
                blockingFile,
                "block");

            var rememberedMemory =
                RememberedMemory(
                    Path.Combine(
                        blockingFile,
                        "remembered-locations.json"));

            var pipeline =
                new CognitivePipeline();


            Assert.Throws<IOException>(
                () =>
                    pipeline
                        .ProcessWithInformationKnowledgeAndLocationMemory(
                            "Remember this system.",
                            State(
                                111,
                                "Test System"),
                            new UnsoldBiologicalHoldingsKnowledge(),
                            Resources(
                                returnMemory:
                                    null,
                                rememberedMemory,
                                Status(),
                                FreshStatus())));


            Assert.Empty(
                rememberedMemory.Locations);
        }
        finally
        {
            Directory.Delete(
                directory,
                recursive:
                    true);
        }
    }


    [Fact]
    public void RememberPlanet_FreshSelectedBody_CreatesDurableBodyMemory()
    {
        string directory =
            CreateTemporaryDirectory();

        try
        {
            string rememberedPath =
                Path.Combine(
                    directory,
                    "remembered-locations.json");

            string returnPath =
                Path.Combine(
                    directory,
                    "return-location.json");

            var rememberedMemory =
                RememberedMemory(
                    rememberedPath);

            var returnMemory =
                new DurableReturnLocationMemory(
                    new ReturnLocationMemoryFileStore(
                        returnPath));

            var pipeline =
                new CognitivePipeline();


            CognitivePipelineResult result =
                pipeline
                    .ProcessWithInformationKnowledgeAndLocationMemory(
                        "Remember this planet.",
                        State(
                            111,
                            "Test System"),
                        new UnsoldBiologicalHoldingsKnowledge(),
                        Resources(
                            returnMemory,
                            rememberedMemory,
                            Status(
                                new EliteStatusDestination(
                                    SystemAddress:
                                        111,
                                    BodyId:
                                        9,
                                    Name:
                                        " Selected Body ")),
                            FreshStatus()));


            RememberedLocation location =
                Assert.Single(
                    rememberedMemory.Locations);

            Assert.Equal(
                111,
                location.SystemAddress);

            Assert.Equal(
                9,
                location.BodyId);

            Assert.True(
                location.IsBodyScoped);

            Assert.Equal(
                "Selected Body",
                location.Label);

            Assert.Equal(
                RequestAt,
                location.RememberedAtUtc);

            Assert.True(
                File.Exists(
                    rememberedPath));

            Assert.Null(
                returnMemory.Current);

            Assert.False(
                File.Exists(
                    returnPath));

            Assert.Equal(
                "Got it. I've pinned Selected Body.",
                result.Communication);

            Assert.Null(
                result.Judgement);


            var reloaded =
                new DurableRememberedLocationMemory(
                    new RememberedLocationMemoryFileStore(
                        rememberedPath));

            RememberedLocation reloadedLocation =
                Assert.Single(
                    reloaded.Locations);

            Assert.Equal(
                9,
                reloadedLocation.BodyId);
        }
        finally
        {
            Directory.Delete(
                directory,
                recursive:
                    true);
        }
    }


    [Fact]
    public void RememberPlanet_StaleSelectedBody_DoesNotCreateMemory()
    {
        string directory =
            CreateTemporaryDirectory();

        try
        {
            string rememberedPath =
                Path.Combine(
                    directory,
                    "remembered-locations.json");

            var rememberedMemory =
                RememberedMemory(
                    rememberedPath);

            var pipeline =
                new CognitivePipeline();


            _ =
                pipeline
                    .ProcessWithInformationKnowledgeAndLocationMemory(
                        "Remember this planet.",
                        State(
                            111,
                            "Test System"),
                        new UnsoldBiologicalHoldingsKnowledge(),
                        Resources(
                            returnMemory:
                                null,
                            rememberedMemory,
                            Status(
                                new EliteStatusDestination(
                                    SystemAddress:
                                        111,
                                    BodyId:
                                        9,
                                    Name:
                                        "Selected Body")),
                            StaleStatus()));


            Assert.Empty(
                rememberedMemory.Locations);

            Assert.False(
                File.Exists(
                    rememberedPath));
        }
        finally
        {
            Directory.Delete(
                directory,
                recursive:
                    true);
        }
    }


    [Fact]
    public void ForgetLastPin_RemovesNewestDurablePinWithoutStatus()
    {
        string directory =
            CreateTemporaryDirectory();

        try
        {
            string rememberedPath =
                Path.Combine(
                    directory,
                    "remembered-locations.json");

            var rememberedMemory =
                RememberedMemory(
                    rememberedPath);

            Assert.True(
                rememberedMemory.TryRememberSystem(
                    111,
                    "First System",
                    RequestAt.AddMinutes(-2)));

            Assert.True(
                rememberedMemory.TryRememberBody(
                    111,
                    9,
                    "Newest Body",
                    RequestAt.AddMinutes(-1)));

            var pipeline =
                new CognitivePipeline();


            CognitivePipelineResult result =
                pipeline
                    .ProcessWithInformationKnowledgeAndLocationMemory(
                        "Forget last pin.",
                        State(
                            111,
                            "Test System"),
                        new UnsoldBiologicalHoldingsKnowledge(),
                        Resources(
                            returnMemory:
                                null,
                            rememberedMemory,
                            status:
                                null,
                            NoStatus()));


            RememberedLocation remaining =
                Assert.Single(
                    rememberedMemory.Locations);

            Assert.Equal(
                111,
                remaining.SystemAddress);

            Assert.Null(
                remaining.BodyId);

            Assert.Equal(
                "First System",
                remaining.Label);

            Assert.Equal(
                "Removed Newest Body from your pins.",
                result.Communication);

            Assert.Null(
                result.Judgement);


            var reloaded =
                new DurableRememberedLocationMemory(
                    new RememberedLocationMemoryFileStore(
                        rememberedPath));

            RememberedLocation durableRemaining =
                Assert.Single(
                    reloaded.Locations);

            Assert.Equal(
                111,
                durableRemaining.SystemAddress);

            Assert.Null(
                durableRemaining.BodyId);
        }
        finally
        {
            Directory.Delete(
                directory,
                recursive:
                    true);
        }
    }


    [Fact]
    public void ForgetLastPin_NoPins_ReportsNothingToRemove()
    {
        string directory =
            CreateTemporaryDirectory();

        try
        {
            string rememberedPath =
                Path.Combine(
                    directory,
                    "remembered-locations.json");

            var rememberedMemory =
                RememberedMemory(
                    rememberedPath);

            var pipeline =
                new CognitivePipeline();


            CognitivePipelineResult result =
                pipeline
                    .ProcessWithInformationKnowledgeAndLocationMemory(
                        "Forget last pin.",
                        State(
                            111,
                            "Test System"),
                        new UnsoldBiologicalHoldingsKnowledge(),
                        Resources(
                            returnMemory:
                                null,
                            rememberedMemory,
                            status:
                                null,
                            NoStatus()));


            Assert.Empty(
                rememberedMemory.Locations);

            Assert.False(
                File.Exists(
                    rememberedPath));

            Assert.Equal(
                "You don't have any pinned locations.",
                result.Communication);

            Assert.Null(
                result.Judgement);
        }
        finally
        {
            Directory.Delete(
                directory,
                recursive:
                    true);
        }
    }

    private static DurableRememberedLocationMemory RememberedMemory(
        string path)
    {
        return new DurableRememberedLocationMemory(
            new RememberedLocationMemoryFileStore(
                path));
    }


    private static LocationMemoryRequestResources Resources(
        DurableReturnLocationMemory? returnMemory,
        DurableRememberedLocationMemory rememberedMemory,
        EliteStatus? status,
        EliteStatusFreshnessContext freshness)
    {
        return new LocationMemoryRequestResources(
            ReturnLocationMemory:
                returnMemory,
            RememberedLocationMemory:
                rememberedMemory,
            Status:
                status,
            StatusFreshness:
                freshness,
            RequestAtUtc:
                RequestAt);
    }


    private static EliteStatus Status(
        EliteStatusDestination? destination =
            null)
    {
        return new EliteStatus(
            Timestamp:
                RequestAt.AddSeconds(-2),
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


    private static EliteStatusFreshnessContext NoStatus()
    {
        return new EliteStatusFreshnessContext(
            HasSnapshot:
                false,
            IsFresh:
                false,
            Age:
                null);
    }


    private static CommanderState State(
        long systemAddress,
        string systemName)
    {
        return new CommanderState
        {
            CurrentSystemAddress =
                systemAddress,

            CurrentSystem =
                systemName
        };
    }


    private static string CreateTemporaryDirectory()
    {
        string directory =
            Path.Combine(
                Path.GetTempPath(),
                "Argus.Tests",
                Guid.NewGuid().ToString("N"));

        Directory.CreateDirectory(
            directory);

        return directory;
    }
}
