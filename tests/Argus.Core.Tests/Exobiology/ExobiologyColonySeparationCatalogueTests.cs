using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;

public sealed class ExobiologyColonySeparationCatalogueTests
{
    [Theory]
    [InlineData(ExobiologyGenus.Aleoida, 150)]
    [InlineData(ExobiologyGenus.Bacterium, 500)]
    [InlineData(ExobiologyGenus.Cactoida, 300)]
    [InlineData(ExobiologyGenus.Clypeus, 150)]
    [InlineData(ExobiologyGenus.Concha, 150)]
    [InlineData(ExobiologyGenus.Electricae, 1000)]
    [InlineData(ExobiologyGenus.Fonticulua, 500)]
    [InlineData(ExobiologyGenus.Frutexa, 150)]
    [InlineData(ExobiologyGenus.Fumerola, 100)]
    [InlineData(ExobiologyGenus.Fungoida, 300)]
    [InlineData(ExobiologyGenus.Osseus, 800)]
    [InlineData(ExobiologyGenus.Recepta, 150)]
    [InlineData(ExobiologyGenus.Stratum, 500)]
    [InlineData(ExobiologyGenus.Tubus, 800)]
    [InlineData(ExobiologyGenus.Tussock, 200)]
    public void KnownClassicGenus_ReturnsCorroboratedSeparationDistance(
        ExobiologyGenus genus,
        int expectedMeters)
    {
        int? result =
            ExobiologyColonySeparationCatalogue
                .GetRequiredDistanceMeters(
                    genus);


        Assert.Equal(
            expectedMeters,
            result);
    }


    [Fact]
    public void Radicoida_RemainsUnknownRatherThanUsingProvisionalDistance()
    {
        int? result =
            ExobiologyColonySeparationCatalogue
                .GetRequiredDistanceMeters(
                    ExobiologyGenus.Radicoida);


        Assert.Null(
            result);
    }


    [Fact]
    public void UnknownGenus_HasNoInventedSeparationDistance()
    {
        int? result =
            ExobiologyColonySeparationCatalogue
                .GetRequiredDistanceMeters(
                    ExobiologyGenus.Unknown);


        Assert.Null(
            result);
    }
}