using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;


public sealed class ClypeusOccurrenceRulesCoverageTests
{
    [Fact]
    public void ClypeusShelf_HasOnlyApprovedRepresentedSpeciesAndRemainsPartial()
    {
        string[] representedSpecies =
            ExobiologyOccurrenceCatalogue.All
                .Where(
                    rule =>
                        rule.Genus ==
                        ExobiologyGenus.Clypeus)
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
                "Clypeus Lacrimam",
                "Clypeus Margaritus"
            },
            representedSpecies);


        Assert.False(
            ExobiologyOccurrenceCatalogue.IsGenusCoverageComplete(
                ExobiologyGenus.Clypeus));
    }
}
