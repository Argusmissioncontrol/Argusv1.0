namespace Argus.Core;

/// <summary>
/// Confirmed exobiology genus identity derived from ScanOrganic journal
/// evidence.
///
/// This is semantic State.
///
/// Presentation may choose a glyph for this value, but Presentation does not
/// decide what genus the Commander scanned.
/// </summary>
public enum ExobiologyGenus
{
    Unknown,

    Aleoida,
    Bacterium,
    Cactoida,
    Clypeus,
    Concha,
    Electricae,
    Fonticulua,
    Frutexa,
    Fumerola,
    Fungoida,
    Osseus,
    Recepta,
    Stratum,
    Tubus,
    Tussock,
    Radicoida
}

/// <summary>
/// Deterministic normalization of the journal-confirmed localized genus name
/// into ARGUS-owned semantic identity.
///
/// Unknown values remain Unknown.
/// No genus is inferred from species appearance, environment, or prediction.
/// </summary>
public static class ExobiologyGenusResolver
{
    public static ExobiologyGenus Resolve(
        string? genus)
    {
        if (string.IsNullOrWhiteSpace(
                genus))
        {
            return ExobiologyGenus.Unknown;
        }

        return genus.Trim() switch
        {
            "Aleoida" =>
                ExobiologyGenus.Aleoida,

            "Bacterium" =>
                ExobiologyGenus.Bacterium,

            "Cactoida" =>
                ExobiologyGenus.Cactoida,

            "Clypeus" =>
                ExobiologyGenus.Clypeus,

            "Concha" =>
                ExobiologyGenus.Concha,

            "Electricae" =>
                ExobiologyGenus.Electricae,

            "Fonticulua" =>
                ExobiologyGenus.Fonticulua,

            "Frutexa" =>
                ExobiologyGenus.Frutexa,

            "Fumerola" =>
                ExobiologyGenus.Fumerola,

            "Fungoida" =>
                ExobiologyGenus.Fungoida,

            "Osseus" =>
                ExobiologyGenus.Osseus,

            "Recepta" =>
                ExobiologyGenus.Recepta,

            "Stratum" =>
                ExobiologyGenus.Stratum,

            "Tubus" =>
                ExobiologyGenus.Tubus,

            "Tussock" =>
                ExobiologyGenus.Tussock,

            "Radicoida" =>
                ExobiologyGenus.Radicoida,

            _ =>
                ExobiologyGenus.Unknown
        };
    }
}