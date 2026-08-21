using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;


public sealed class ConchaOccurrenceRulesCoverageTests
{
    [Fact]
    public void ConchaShelf_HasOnlyApprovedRepresentedSpeciesAndRemainsPartial()
    {
        string[] representedSpecies =
            ExobiologyOccurrenceCatalogue.All
                .Where(
                    rule =>
                        rule.Genus ==
                        ExobiologyGenus.Concha)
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
                "Concha Biconcavis"
            },
            representedSpecies);


        Assert.False(
            ExobiologyOccurrenceCatalogue.IsGenusCoverageComplete(
                ExobiologyGenus.Concha));
    }
}