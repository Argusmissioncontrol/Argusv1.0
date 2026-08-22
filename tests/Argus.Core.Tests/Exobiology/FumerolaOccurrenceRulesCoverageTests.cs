using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;

public sealed class FumerolaOccurrenceRulesCoverageTests
{
    [Fact]
    public void FumerolaShelf_HasAllSpeciesRepresentedButRemainsEpistemicallyIncomplete()
    {
        string[] representedSpecies =
            ExobiologyOccurrenceCatalogue.All
                .Where(
                    rule =>
                        rule.Genus ==
                            ExobiologyGenus.Fumerola)
                .Select(
                    rule =>
                        rule.SpeciesName)
                .OrderBy(
                    name =>
                        name,
                    StringComparer.Ordinal)
                .ToArray();

        Assert.Equal(
            new[]
            {
                "Fumerola Aquatis",
                "Fumerola Carbosis",
                "Fumerola Extremus",
                "Fumerola Nitris"
            },
            representedSpecies);

        Assert.False(
            ExobiologyOccurrenceCatalogue.IsGenusCoverageComplete(
                ExobiologyGenus.Fumerola));
    }
}