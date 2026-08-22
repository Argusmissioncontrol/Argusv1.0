using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;


public sealed class FumerolaOccurrenceRulesCoverageTests
{
    [Fact]
    public void FumerolaShelf_RepresentsOnlyNitrisAndRemainsIncomplete()
    {
        string[] representedNames =
            ExobiologyOccurrenceCatalogue.All
                .Where(
                    rule =>
                        rule.Genus ==
                        ExobiologyGenus.Fumerola)
                .Select(
                    rule =>
                        rule.SpeciesName)
                .OrderBy(
                    speciesName =>
                        speciesName,
                    StringComparer.Ordinal)
                .ToArray();


        Assert.Equal(
            new[]
            {
                "Fumerola Nitris"
            },
            representedNames);


        Assert.False(
            ExobiologyOccurrenceCatalogue.IsGenusCoverageComplete(
                ExobiologyGenus.Fumerola));
    }
}