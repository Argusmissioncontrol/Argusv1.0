using Argus.Core;

namespace Argus.Core.Tests;

public class ExobiologyValueCatalogueTests
{
    [Fact]
    public void Find_KnownSpecies_ReturnsBaseValue()
    {
        ExobiologyValueEntry? result =
            ExobiologyValueCatalogue.Find(
                "$Codex_Ent_Bacterial_01_Name;");

        Assert.NotNull(
            result);

        Assert.Equal(
            "Bacterium Aurasus",
            result.SpeciesName);

        Assert.Equal(
            1_000_000,
            result.BaseValue);
    }

    [Fact]
    public void Find_KnownVariantPrefix_ResolvesSpecies()
    {
        ExobiologyValueEntry? result =
            ExobiologyValueCatalogue.Find(
                "$Codex_Ent_Bacterial_01_G_Name;");

        Assert.NotNull(
            result);

        Assert.Equal(
            1_000_000,
            result.BaseValue);
    }

    [Fact]
    public void Find_UnknownSpecies_ReturnsNull()
    {
        ExobiologyValueEntry? result =
            ExobiologyValueCatalogue.Find(
                "$Codex_Ent_Definitely_Not_Real;");

        Assert.Null(
            result);
    }
    [Fact]
    public void Find_HighValueSpecies_ReturnsExpectedBaseValue()
    {
        ExobiologyValueEntry? result =
            ExobiologyValueCatalogue.Find(
                "$Codex_Ent_Stratum_07_Name;");

        Assert.NotNull(
            result);

        Assert.Equal(
            "Stratum Tectonicas",
            result.SpeciesName);

        Assert.Equal(
            19_010_800,
            result.BaseValue);
    }

}