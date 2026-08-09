namespace Argus.Core;

/// <summary>
/// One biological record sold through Vista Genomics.
///
/// These values are realized Frontier transaction evidence.
///
/// Value and Bonus remain separate because they mean different things.
///
/// This is not an estimated CODEX catalogue value.
/// </summary>
public sealed record OrganicSaleRecord(
    string GenusId,
    string Genus,
    ExobiologyGenus GenusType,
    string SpeciesId,
    string Species,
    string VariantId,
    string Variant,
    long? Value,
    long? Bonus)
{
    public long? RealizedPayout =>
        Value.HasValue &&
        Bonus.HasValue
            ? Value.Value + Bonus.Value
            : null;
}


/// <summary>
/// One SellOrganicData transaction.
///
/// A single Frontier event may contain multiple BioData records.
/// </summary>
public sealed record OrganicSaleTransaction(
    DateTimeOffset? ObservedAtUtc,
    long? MarketId,
    IReadOnlyList<OrganicSaleRecord> Records)
{
    public long? ValueTotal =>
        SumComplete(
            Records.Select(
                record => record.Value));


    public long? BonusTotal =>
        SumComplete(
            Records.Select(
                record => record.Bonus));


    public long? RealizedPayoutTotal =>
        ValueTotal.HasValue &&
        BonusTotal.HasValue
            ? ValueTotal.Value + BonusTotal.Value
            : null;


    private static long? SumComplete(
        IEnumerable<long?> values)
    {
        long total =
            0;


        foreach (long? value in values)
        {
            if (!value.HasValue)
            {
                return null;
            }

            total +=
                value.Value;
        }


        return total;
    }
}