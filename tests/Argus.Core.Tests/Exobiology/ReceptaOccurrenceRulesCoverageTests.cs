using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;

public sealed class ReceptaOccurrenceRulesCoverageTests
{
    [Fact]
    public void ReceptaShelf_HasAllSpeciesRepresentedButRemainsEpistemicallyIncomplete()
    {
        string[] representedNames =
            ExobiologyOccurrenceCatalogue.All
                .Where(
                    rule =>
                        rule.Genus ==
                            ExobiologyGenus.Recepta)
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
                "Recepta Conditivus",
                "Recepta Deltahedronix",
                "Recepta Umbrux"
            },
            representedNames);

        Assert.False(
            ExobiologyOccurrenceCatalogue.IsGenusCoverageComplete(
                ExobiologyGenus.Recepta));
    }
}