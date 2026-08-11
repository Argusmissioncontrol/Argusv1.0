namespace Argus.Core.Cognition.Judgement;

/// <summary>
/// FM-031 / FM-032:
///
/// ARGUS-owned behavioural interpretation of trusted specialist exobiology
/// catalogue value.
///
/// These bands are not Frontier rarity classes.
///
/// The reference population is deliberately restricted to the current
/// Odyssey-style ScanOrganic species families represented by ARGUS's
/// ExobiologyGenus model.
///
/// Legacy Codex biology and xeno biological structures remain valid catalogue
/// knowledge, but they do not define what counts as a relatively valuable
/// genetic-sampler find.
///
/// Current policy:
///
/// Routine
///     below the ScanOrganic population's 75th percentile.
///
/// Noteworthy
///     75th percentile through below the 90th percentile.
///
/// High
///     90th percentile and above.
///
/// Thresholds are derived from the trusted catalogue using nearest-rank
/// percentiles.
///
/// They are not duplicated credit constants.
/// </summary>
public enum ExobiologyValueBand
{
    Routine =
        0,

    Noteworthy =
        1,

    High =
        2
}


/// <summary>
/// Derived behavioural seams for the current eligible ScanOrganic catalogue
/// population.
/// </summary>
public sealed record ExobiologyValueThresholds(
    int ScanOrganicSpeciesCount,
    int NoteworthyMinimumBaseValue,
    int HighMinimumBaseValue);


public static class ExobiologyValueBandClassifier
{
    private const double NoteworthyPercentile =
        0.75;

    private const double HighPercentile =
        0.90;


    // Frontier raw species families corresponding to ARGUS's current
    // Odyssey ExobiologyGenus vocabulary.
    //
    // Radicoida is included deliberately even though the current trusted value
    // catalogue has no authoritative Radicoida value entry.
    //
    // If such an entry is added later, it will automatically enter this
    // population and the regression test will force a deliberate threshold
    // review.

    private static readonly string[] ScanOrganicSpeciesPrefixes =
    [
        "$Codex_Ent_Aleoids_",
        "$Codex_Ent_Bacterial_",
        "$Codex_Ent_Cactoid_",
        "$Codex_Ent_Clypeus_",
        "$Codex_Ent_Conchas_",
        "$Codex_Ent_Electricae_",
        "$Codex_Ent_Fonticulus_",
        "$Codex_Ent_Shrubs_",
        "$Codex_Ent_Fumerolas_",
        "$Codex_Ent_Fungoids_",
        "$Codex_Ent_Osseus_",
        "$Codex_Ent_Recepta_",
        "$Codex_Ent_Stratum_",
        "$Codex_Ent_Tubus_",
        "$Codex_Ent_Tussocks_",
        "$Codex_Ent_Ingensradices_"
    ];


    private static readonly ExobiologyValueThresholds
        DerivedThresholds =
            DeriveThresholds();


    public static ExobiologyValueThresholds Thresholds =>
        DerivedThresholds;


    public static ExobiologyValueBand Classify(
        int baseValue)
    {
        if (baseValue < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(baseValue));
        }


        if (
            baseValue >=
            DerivedThresholds.HighMinimumBaseValue
        )
        {
            return ExobiologyValueBand.High;
        }


        if (
            baseValue >=
            DerivedThresholds.NoteworthyMinimumBaseValue
        )
        {
            return ExobiologyValueBand.Noteworthy;
        }


        return ExobiologyValueBand.Routine;
    }


    private static ExobiologyValueThresholds DeriveThresholds()
    {
        int[] values =
            ExobiologyValueCatalogue.All
                .Where(
                    entry =>
                        IsScanOrganicSpecies(
                            entry.SpeciesId))
                .Select(
                    entry =>
                        entry.BaseValue)
                .OrderBy(
                    value =>
                        value)
                .ToArray();


        if (values.Length == 0)
        {
            throw new InvalidOperationException(
                "No trusted ScanOrganic species values are available for behavioural classification.");
        }


        return new ExobiologyValueThresholds(
            ScanOrganicSpeciesCount:
                values.Length,

            NoteworthyMinimumBaseValue:
                NearestRank(
                    values,
                    NoteworthyPercentile),

            HighMinimumBaseValue:
                NearestRank(
                    values,
                    HighPercentile));
    }


    private static bool IsScanOrganicSpecies(
        string speciesId)
    {
        foreach (string prefix in
                 ScanOrganicSpeciesPrefixes)
        {
            if (speciesId.StartsWith(
                    prefix,
                    StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }


        return false;
    }


    private static int NearestRank(
        IReadOnlyList<int> sortedValues,
        double percentile)
    {
        int rank =
            (int)Math.Ceiling(
                percentile *
                sortedValues.Count);


        rank =
            Math.Clamp(
                rank,
                1,
                sortedValues.Count);


        return sortedValues[
            rank - 1];
    }
}
