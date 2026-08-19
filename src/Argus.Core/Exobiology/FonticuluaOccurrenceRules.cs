namespace Argus.Core;

/// <summary>
/// ARGUS-owned Fonticulua specialist occurrence Knowledge.
///
/// CODEX-04 begins Fonticulua population with conservative,
/// provenance-backed Partial paths.
///
/// This is predictive specialist Knowledge.
///
/// It is not Frontier evidence that a represented species is present on the
/// current body.
///
/// Coverage remains Partial.
/// A failed represented path does not prove biological impossibility.
/// </summary>
internal static class FonticuluaOccurrenceRules
{
    private static readonly ExobiologyOccurrenceRule[] Rules =
    {
        new ExobiologyOccurrenceRule(
            SpeciesId:
                "$Codex_Ent_Fonticulus_02",
            SpeciesName:
                "Fonticulua Campestris",
            Genus:
                ExobiologyGenus.Fonticulua,

            AtmosphereTypes:
                Array.Empty<string>(),
            PlanetClasses:
                Array.Empty<string>(),
            MinimumSurfaceTemperatureExclusiveK:
                null,
            MaximumSurfaceGravityG:
                null,

            Source:
                "Deep Space Network + Canonn Research + EDMC-BioScan",
            SourceVersionOrDate:
                "DSN baseline researched 2026-08-12; Canonn/BioScan rechecked 2026-08-19",
            Confidence:
                ExobiologyOccurrenceConfidence.SpecialistReference,
            Coverage:
                ExobiologyOccurrenceCoverage.Partial,
            Notes:
                "Strong Fonticulua Campestris Argon / Icy-Rocky-Ice baseline. The conservative below-0.27-g specialist boundary is represented. Empirical temperature, minimum-gravity, pressure and volcanism observations are provenance evidence and are not promoted into universal eligibility conditions.",
            ConditionSets:
                new[]
                {
                    new ExobiologyOccurrenceConditionSet
                    {
                        // DSN, current Canonn and current BioScan align on
                        // Argon for Campestris.
                        //
                        // No ArgonRich path is inferred.

                        AtmosphereTypes =
                            new[]
                            {
                                "Argon"
                            },

                        // All three current-source strands support the
                        // Icy / Rocky-Ice baseline.

                        PlanetClasses =
                            new[]
                            {
                                "Icy body",
                                "Rocky ice body"
                            },

                        // ARGUS already represents the DSN-style
                        // "below 0.27 g" occurrence group as an explicit
                        // exclusive upper boundary.
                        //
                        // Current Canonn observations reach approximately
                        // 0.28 g while BioScan uses an empirical range
                        // extending to 0.276 g.
                        //
                        // Those refinements remain provenance rather than
                        // being averaged into invented biological law.

                        SurfaceGravityG =
                            new ExobiologyNumericConstraint(
                                Maximum:
                                    0.27,
                                MaximumInclusive:
                                    false),

                        // No SurfaceTemperatureK:
                        //
                        // DSN does not establish a universal species
                        // temperature band.
                        //
                        // Current Canonn observations span approximately
                        // 50.00-158.73 K while BioScan uses 50-150 K.
                        //
                        // Those are empirical refinement evidence.
                        //
                        // No pressure, volcanism or galactic-region
                        // restriction is promoted.

                        ProvenanceSource =
                            "Deep Space Network + Canonn Research + EDMC-BioScan",

                        ProvenanceVersionOrDate =
                            "DSN baseline researched 2026-08-12; Canonn/BioScan rechecked 2026-08-19",

                        ProvenanceNotes =
                            "Deep Space Network, current Canonn and current EDMC-BioScan align on the Fonticulua Campestris Argon / Icy-Rocky-Ice core. ARGUS retains the existing conservative below-0.27-g specialist convention. Current Canonn observations span approximately 50.00-158.73 K and reach approximately 0.28 g; BioScan represents an empirical 50-150 K and approximately 0.027-0.276 g model. Those numeric refinements are not promoted into replacement universal eligibility boundaries. No pressure, volcanism, galactic-region, stellar or spatial requirement is currently promoted. ArgonRich is not inferred. Coverage remains Partial."
                    }
                })
    };


    public static IReadOnlyList<ExobiologyOccurrenceRule> All { get; } =
        Array.AsReadOnly(
            Rules);
}