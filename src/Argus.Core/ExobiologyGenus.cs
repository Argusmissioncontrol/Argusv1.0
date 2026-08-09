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
/// Operation CODEX:
///
/// Deterministically resolves confirmed ScanOrganic genus evidence into
/// ARGUS-owned semantic identity.
///
/// Frontier's raw genus identifier is preferred because it is
/// locale-independent.
///
/// A recognized localized label remains a compatibility fallback for:
///
/// - older or incomplete journal evidence;
/// - newly introduced biology whose raw identifier has not yet been
///   independently verified.
///
/// Unknown values remain Unknown.
///
/// Legacy and xeno biological identities are deliberately not coerced into the
/// Odyssey ExobiologyGenus vocabulary merely because they are sampleable.
/// </summary>
public static class ExobiologyGenusResolver
{
    /// <summary>
    /// Resolve using authoritative raw Frontier identity first.
    ///
    /// If the raw identifier is not yet known to ARGUS, a recognized localized
    /// label may preserve an already-established semantic identity.
    ///
    /// This fallback is intentionally narrow.
    /// </summary>
    public static ExobiologyGenus Resolve(
        string? genusIdentifier,
        string? localizedGenus)
    {
        ExobiologyGenus identifierResult =
            ResolveIdentifier(
                genusIdentifier);

        if (identifierResult !=
            ExobiologyGenus.Unknown)
        {
            return identifierResult;
        }

        return ResolveLocalized(
            localizedGenus);
    }


    /// <summary>
    /// Compatibility overload for existing callers that only possess a
    /// localized genus label.
    ///
    /// New ScanOrganic reconstruction should prefer the two-argument overload.
    /// </summary>
    public static ExobiologyGenus Resolve(
        string? localizedGenus)
    {
        return ResolveLocalized(
            localizedGenus);
    }


    private static ExobiologyGenus ResolveIdentifier(
        string? genusIdentifier)
    {
        if (string.IsNullOrWhiteSpace(
                genusIdentifier))
        {
            return ExobiologyGenus.Unknown;
        }

        return genusIdentifier.Trim() switch
        {
            "$Codex_Ent_Aleoids_Genus_Name;" =>
                ExobiologyGenus.Aleoida,

            "$Codex_Ent_Bacterial_Genus_Name;" =>
                ExobiologyGenus.Bacterium,

            "$Codex_Ent_Cactoid_Genus_Name;" =>
                ExobiologyGenus.Cactoida,

            // Frontier has emitted both forms in real journals.
            //
            // Preserve the historical typo rather than pretending it never
            // existed.
            "$Codex_Ent_Clepeus_Genus_Name;;" =>
                ExobiologyGenus.Clypeus,

            "$Codex_Ent_Clypeus_Genus_Name;" =>
                ExobiologyGenus.Clypeus,

            "$Codex_Ent_Conchas_Genus_Name;" =>
                ExobiologyGenus.Concha,

            "$Codex_Ent_Electricae_Genus_Name;" =>
                ExobiologyGenus.Electricae,

            "$Codex_Ent_Fonticulus_Genus_Name;" =>
                ExobiologyGenus.Fonticulua,

            "$Codex_Ent_Shrubs_Genus_Name;" =>
                ExobiologyGenus.Frutexa,

            "$Codex_Ent_Fumerolas_Genus_Name;" =>
                ExobiologyGenus.Fumerola,

            "$Codex_Ent_Fungoids_Genus_Name;" =>
                ExobiologyGenus.Fungoida,

            "$Codex_Ent_Osseus_Genus_Name;" =>
                ExobiologyGenus.Osseus,

            "$Codex_Ent_Recepta_Genus_Name;" =>
                ExobiologyGenus.Recepta,

            "$Codex_Ent_Stratum_Genus_Name;" =>
                ExobiologyGenus.Stratum,

            "$Codex_Ent_Tubus_Genus_Name;" =>
                ExobiologyGenus.Tubus,

            "$Codex_Ent_Tussocks_Genus_Name;" =>
                ExobiologyGenus.Tussock,

            // Radicoida intentionally absent here.
            //
            // Its raw Frontier genus identifier has not yet been independently
            // verified by CODEX.
            //
            // The established localized semantic fallback remains below until
            // real evidence earns a machine-ID mapping.

            _ =>
                ExobiologyGenus.Unknown
        };
    }


    private static ExobiologyGenus ResolveLocalized(
        string? localizedGenus)
    {
        if (string.IsNullOrWhiteSpace(
                localizedGenus))
        {
            return ExobiologyGenus.Unknown;
        }

        return localizedGenus.Trim() switch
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