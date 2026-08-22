using System.Text.Json;
using Argus.Core.Cognition.Communication;
using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Information;
using Argus.Core.Cognition.Understanding;

namespace Argus.Core.Tests.Cognition.Information;

public sealed class ExobiologyHoldingsInformationTests
{
    [Theory]
    [InlineData("How much are we sitting on in exoscans?")]
    [InlineData("What are the biologicals worth with no bonus?")]
    [InlineData("What's our exobiology worth before bonuses?")]
    public void Interpret_ExobiologyValueQuestion_ReturnsInformationSubject(
        string text)
    {
        var interpreter =
            new CommanderRequestInterpreter();


        CommanderRequestInterpretation result =
            interpreter.Interpret(
                new CommanderUtterance(
                    text));


        Assert.Equal(
            CommanderRequestKind.InformationRequest,
            result.Kind);

        Assert.Equal(
            InformationSubject.UnsoldExobiologyExpectedBaseValue,
            result.InformationSubject);
    }


    [Theory]
    [InlineData("What's our exobiology worth?")]
    [InlineData("What's our exobiology worth with bonuses?")]
    [InlineData("How much exobiology data do we have?")]
    [InlineData("What are our scans worth before bonuses?")]
    public void Interpret_AmbiguousOrDifferentExobiologyValueMeaning_RemainsUnknown(
        string text)
    {
        var interpreter =
            new CommanderRequestInterpreter();


        CommanderRequestInterpretation result =
            interpreter.Interpret(
                new CommanderUtterance(
                    text));


        Assert.Equal(
            CommanderRequestKind.Unknown,
            result.Kind);

        Assert.Equal(
            InformationSubject.Unknown,
            result.InformationSubject);

        Assert.Equal(
            CommanderMemoryRequest.Unknown,
            result.MemoryRequest);
    }


    [Fact]
    public void Resolve_KnownHoldings_ReturnsExactExpectedBaseValue()
    {
        var holdings =
            new UnsoldBiologicalHoldingsKnowledge();

        holdings.Observe(
            new[]
            {
                Analyse(
                    "$Codex_Ent_Bacterial_05_Name;",
                    "Bacterium Vesicula"),

                Analyse(
                    "$Codex_Ent_Tubus_05_Name;",
                    "Tubus Compagibus")
            });

        var resolver =
            new InformationResolver();


        InformationResolution result =
            resolver.Resolve(
                InformationSubject.UnsoldExobiologyExpectedBaseValue,
                new CommanderState(),
                holdings);


        Assert.True(
            result.IsAvailable);

        Assert.Equal(
            2,
            result.HoldingCount);

        Assert.Equal(
            8_774_700L,
            result.ExpectedCatalogueBaseValue);
    }


    [Fact]
    public void Resolve_UnknownCatalogueHolding_DoesNotClaimCompleteValue()
    {
        var holdings =
            new UnsoldBiologicalHoldingsKnowledge();

        holdings.Observe(
            new[]
            {
                Analyse(
                    "$Codex_Ent_Bacterial_05_Name;",
                    "Bacterium Vesicula"),

                Analyse(
                    "$Codex_Ent_Imaginary_99_Name;",
                    "Unknown Test Biology")
            });

        var resolver =
            new InformationResolver();


        InformationResolution result =
            resolver.Resolve(
                InformationSubject.UnsoldExobiologyExpectedBaseValue,
                new CommanderState(),
                holdings);


        Assert.False(
            result.IsAvailable);

        Assert.Equal(
            2,
            result.HoldingCount);

        Assert.Null(
            result.ExpectedCatalogueBaseValue);
    }


    [Fact]
    public void Resolve_NoHoldings_ReturnsKnownZero()
    {
        var holdings =
            new UnsoldBiologicalHoldingsKnowledge();

        var resolver =
            new InformationResolver();


        InformationResolution result =
            resolver.Resolve(
                InformationSubject.UnsoldExobiologyExpectedBaseValue,
                new CommanderState(),
                holdings);


        Assert.True(
            result.IsAvailable);

        Assert.Equal(
            0,
            result.HoldingCount);

        Assert.Equal(
            0L,
            result.ExpectedCatalogueBaseValue);
    }


    [Fact]
    public void Express_KnownHoldings_StatesBaseValueBeforeBonuses()
    {
        var resolution =
            new InformationResolution(
                Subject:
                    InformationSubject.UnsoldExobiologyExpectedBaseValue,
                IsAvailable: true,
                Completed: 0,
                Required: 0,
                Remaining: 0,
                ExpectedCatalogueBaseValue: 23_303_200L,
                HoldingCount: 11);

        var expression =
            new InformationExpression();


        string result =
            expression.Express(
                resolution);


        Assert.Equal(
            "We're sitting on 23,303,200 credits in catalogue base value, before bonuses.",
            result);
    }


    [Fact]
    public void Express_NoHoldings_DoesNotPretendValueIsUnavailable()
    {
        var resolution =
            new InformationResolution(
                Subject:
                    InformationSubject.UnsoldExobiologyExpectedBaseValue,
                IsAvailable: true,
                Completed: 0,
                Required: 0,
                Remaining: 0,
                ExpectedCatalogueBaseValue: 0,
                HoldingCount: 0);

        var expression =
            new InformationExpression();


        string result =
            expression.Express(
                resolution);


        Assert.Equal(
            "We don't currently have any completed unsold exobiology data.",
            result);
    }


    [Fact]
    public void ExpressConversationalCandidate_KnownHighValue_UsesWholeMillionApproximation()
    {
        var resolution =
            new InformationResolution(
                Subject:
                    InformationSubject.UnsoldExobiologyExpectedBaseValue,
                IsAvailable: true,
                Completed: 0,
                Required: 0,
                Remaining: 0,
                ExpectedCatalogueBaseValue: 27_184_600L,
                HoldingCount: 12);

        var expression =
            new InformationExpression();


        string result =
            expression.ExpressConversationalCandidate(
                resolution);


        Assert.Equal(
            "We're sitting on about 27 million credits in catalogue base value, before bonuses.",
            result);

        Assert.Equal(
            27_184_600L,
            resolution.ExpectedCatalogueBaseValue);
    }


    [Fact]
    public void ExpressConversationalCandidate_ValueBelowTenMillion_FallsBackToExact()
    {
        var resolution =
            new InformationResolution(
                Subject:
                    InformationSubject.UnsoldExobiologyExpectedBaseValue,
                IsAvailable: true,
                Completed: 0,
                Required: 0,
                Remaining: 0,
                ExpectedCatalogueBaseValue: 8_774_700L,
                HoldingCount: 2);

        var expression =
            new InformationExpression();


        string result =
            expression.ExpressConversationalCandidate(
                resolution);


        Assert.Equal(
            "We're sitting on 8,774,700 credits in catalogue base value, before bonuses.",
            result);
    }


    [Fact]
    public void ExpressConversationalCandidate_ThousandMillionBoundary_FallsBackToExact()
    {
        var resolution =
            new InformationResolution(
                Subject:
                    InformationSubject.UnsoldExobiologyExpectedBaseValue,
                IsAvailable: true,
                Completed: 0,
                Required: 0,
                Remaining: 0,
                ExpectedCatalogueBaseValue: 999_700_000L,
                HoldingCount: 40);

        var expression =
            new InformationExpression();


        string result =
            expression.ExpressConversationalCandidate(
                resolution);


        Assert.Equal(
            "We're sitting on 999,700,000 credits in catalogue base value, before bonuses.",
            result);
    }


    [Fact]
    public void ExpressConversationalCandidate_NoHoldings_PreservesKnownEmptyLedger()
    {
        var resolution =
            new InformationResolution(
                Subject:
                    InformationSubject.UnsoldExobiologyExpectedBaseValue,
                IsAvailable: true,
                Completed: 0,
                Required: 0,
                Remaining: 0,
                ExpectedCatalogueBaseValue: 0L,
                HoldingCount: 0);

        var expression =
            new InformationExpression();


        string result =
            expression.ExpressConversationalCandidate(
                resolution);


        Assert.Equal(
            "We don't currently have any completed unsold exobiology data.",
            result);
    }


    [Fact]
    public void ExpressConversationalCandidate_UnavailableValue_PreservesUnavailableTruth()
    {
        var resolution =
            new InformationResolution(
                Subject:
                    InformationSubject.UnsoldExobiologyExpectedBaseValue,
                IsAvailable: false,
                Completed: 0,
                Required: 0,
                Remaining: 0,
                ExpectedCatalogueBaseValue: null,
                HoldingCount: 3);

        var expression =
            new InformationExpression();


        string result =
            expression.ExpressConversationalCandidate(
                resolution);


        Assert.Equal(
            "Exact unsold exobiology value is unavailable.",
            result);
    }


    private static string Analyse(
        string speciesId,
        string species)
    {
        return JsonSerializer.Serialize(
            new
            {
                timestamp = "2026-08-14T01:00:00Z",
                @event = "ScanOrganic",
                ScanType = "Analyse",
                Genus = "$Codex_Ent_Bacterial_Genus_Name;",
                Genus_Localised = "Biological",
                Species = speciesId,
                Species_Localised = species,
                Variant = $"{speciesId}_Variant;",
                Variant_Localised = $"{species} - Test"
            });
    }
}
