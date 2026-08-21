using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;


public sealed class FrutexaOccurrenceRulesCoverageTests
{
    [Fact]
    public void FrutexaShelf_HasExpectedRepresentedSpeciesAndRemainsPartial()
    {
        string[] representedSpecies =
            ExobiologyOccurrenceCatalogue.All
                .Where(
                    rule =>
                        rule.Genus ==
                        ExobiologyGenus.Frutexa)
                .Select(
                    rule =>
                        rule.SpeciesName)
                .OrderBy(
                    name =>
                        name)
                .ToArray();


        Assert.Equal(
            new[]
            {
                "Frutexa Acus",
                "Frutexa Collum",
                "Frutexa Fera",
                "Frutexa Flammasis",
                "Frutexa Metallicum",
                "Frutexa Sponsae"
            },
            representedSpecies);


        Assert.False(
            ExobiologyOccurrenceCatalogue.IsGenusCoverageComplete(
                ExobiologyGenus.Frutexa));
    }
}
