using Argus.Core;
using Xunit;

namespace Argus.Core.Tests;

public sealed class ConchaOccurrenceRulesCoverageTests
{
    [Fact]
    public void ConchaShelf_HasExpectedRepresentedSpeciesAndRemainsIncomplete()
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
                        name,
                    StringComparer.Ordinal)
                .ToArray();

        Assert.Equal(
            new[]
            {
                "Concha Biconcavis",
                "Concha Labiata",
                "Concha Renibus"
            },
            representedSpecies);

        Assert.False(
            ExobiologyOccurrenceCatalogue.IsGenusCoverageComplete(
                ExobiologyGenus.Concha));
    }
}