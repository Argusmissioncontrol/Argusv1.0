using Argus.Core.Cognition.Judgement;
using Xunit;

namespace Argus.Core.Tests.Cognition;

public sealed class ExobiologyValueBandClassifierTests
{
    [Fact]
    public void Thresholds_AreDerivedFromCurrentScanOrganicPopulation()
    {
        ExobiologyValueThresholds thresholds =
            ExobiologyValueBandClassifier.Thresholds;


        Assert.Equal(
            90,
            thresholds.ScanOrganicSpeciesCount);

        Assert.Equal(
            7_774_700,
            thresholds.NoteworthyMinimumBaseValue);

        Assert.Equal(
            16_202_800,
            thresholds.HighMinimumBaseValue);
    }


    [Fact]
    public void BelowTopQuartile_IsRoutine()
    {
        Assert.Equal(
            ExobiologyValueBand.Routine,
            ExobiologyValueBandClassifier.Classify(
                7_500_900));
    }


    [Fact]
    public void TopQuartileBoundary_IsNoteworthy()
    {
        Assert.Equal(
            ExobiologyValueBand.Noteworthy,
            ExobiologyValueBandClassifier.Classify(
                7_774_700));
    }


    [Fact]
    public void BelowTopDecile_RemainsNoteworthy()
    {
        Assert.Equal(
            ExobiologyValueBand.Noteworthy,
            ExobiologyValueBandClassifier.Classify(
                14_313_700));
    }


    [Fact]
    public void TopDecileBoundary_IsHigh()
    {
        Assert.Equal(
            ExobiologyValueBand.High,
            ExobiologyValueBandClassifier.Classify(
                16_202_800));
    }
}
