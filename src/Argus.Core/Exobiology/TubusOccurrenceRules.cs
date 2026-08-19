namespace Argus.Core;

/// <summary>
/// ARGUS-owned Tubus specialist occurrence Knowledge.
///
/// CODEX-04 begins Tubus production with conservative,
/// provenance-backed Partial paths.
///
/// This is predictive specialist Knowledge.
///
/// It is not Frontier evidence that Tubus Cavas is present on the current
/// body.
///
/// Coverage remains Partial.
/// A failed represented path does not prove biological impossibility.
/// </summary>
internal static class TubusOccurrenceRules
{
    private static readonly ExobiologyOccurrenceRule[] Rules =
    {
        new ExobiologyOccurrenceRule(
            SpeciesId:
                "$Codex_Ent_Tubus_03",
            SpeciesName:
                "Tubus Cavas",
            Genus:
                ExobiologyGenus.Tubus,

            // Explicit ConditionSets own matching for this shelf.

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
                "current sources reconciled 2026-08-19",
            Confidence:
                ExobiologyOccurrenceConfidence.SpecialistReference,
            Coverage:
                ExobiologyOccurrenceCoverage.Partial,
            Notes:
                "Conservative Tubus Cavas Rocky / CarbonDioxide / 160-190-K / maximum-0.15-g / bounded-Scutum-Centaurus Partial path. Numeric extensions, CarbonDioxideRich, pressure, mandatory volcanism and stellar colour-variant evidence remain provenance rather than replacement universal occurrence truth.",
            ConditionSets:
                new[]
                {
                    new ExobiologyOccurrenceConditionSet
                    {
                        // Detailed DSN Cavas evidence, current Canonn and
                        // current BioScan align on plain Carbon Dioxide.
                        //
                        // DSN genus-level material additionally carries
                        // CarbonDioxideRich breadth.
                        //
                        // That broader atmosphere remains source-sensitive
                        // provenance and is not promoted into this first
                        // cross-source Cavas path.

                        AtmosphereTypes =
                            new[]
                            {
                                "CarbonDioxide"
                            },

                        PlanetClasses =
                            new[]
                            {
                                "Rocky body"
                            },

                        // DSN supplies 160-190 K.
                        //
                        // Current Canonn observations extend to
                        // approximately 196.25 K.
                        //
                        // Current BioScan uses 160-197 K.
                        //
                        // ARGUS represents the conservative DSN range with
                        // explicit inclusive boundaries.
                        //
                        // Because coverage remains Partial, a known body
                        // above 190 K remains Indeterminate rather than
                        // biologically impossible.

                        SurfaceTemperatureK =
                            new ExobiologyNumericConstraint(
                                Minimum:
                                    160.0,
                                MinimumInclusive:
                                    true,
                                Maximum:
                                    190.0,
                                MaximumInclusive:
                                    true),

                        // DSN states a maximum gravity of 0.15 g and the
                        // current Canonn Cavas population reaches that edge.
                        //
                        // Current BioScan uses approximately 0.152 g.
                        //
                        // Canonn's broader Tubus genus wording reports
                        // less than 0.17 G.
                        //
                        // ARGUS does not average those values.
                        //
                        // The conservative first Partial path therefore
                        // represents an inclusive maximum of 0.15 g.
                        //
                        // Higher known values remain Indeterminate.

                        SurfaceGravityG =
                            new ExobiologyNumericConstraint(
                                Maximum:
                                    0.15,
                                MaximumInclusive:
                                    true),

                        // Current Canonn and current BioScan independently
                        // support the Scutum-Centaurus family direction.
                        //
                        // Canonn explicitly includes Odin's Hold and the
                        // Galactic Centre.
                        //
                        // ARGUS maps the named relationship through its own
                        // bounded canonical region semantics:
                        //
                        //     1   Galactic Centre
                        //     4   Odin's Hold
                        //     9   Inner Scutum-Centaurus Arm
                        //     26  Outer Scutum-Centaurus Arm
                        //
                        // ARGUS does not import a foreign computational
                        // region-family expansion wholesale.

                        GalacticRegionIds =
                            new[]
                            {
                                1,
                                4,
                                9,
                                26
                            },

                        // No SurfacePressurePa:
                        //
                        // Current Canonn/BioScan pressure evidence is
                        // empirical refinement and is not promoted.
                        //
                        // No VolcanismRequirement:
                        //
                        // Current Canonn/BioScan report no-volcanism Cavas
                        // cases, but the maintained DSN detailed condition
                        // does not independently establish mandatory
                        // no-volcanism occurrence semantics.
                        //
                        // No stellar occurrence condition:
                        //
                        // Tubus stellar-class evidence determines colour
                        // variants, not occurrence eligibility.

                        ProvenanceSource =
                            "Deep Space Network + Canonn Research + EDMC-BioScan",

                        ProvenanceVersionOrDate =
                            "current sources reconciled 2026-08-19",

                        ProvenanceNotes =
                            "Maintained sources align on Tubus Cavas as a Rocky-body / CarbonDioxide organism with positive Scutum-Centaurus-family support. ARGUS represents bounded canonical GalacticRegion IDs 1, 4, 9 and 26. Deep Space Network supplies the conservative 160-190-K range and maximum 0.15-g boundary. Current Canonn observations extend to approximately 196.25 K while current BioScan uses 160-197 K; those upper extensions are not promoted. Current BioScan uses approximately 0.152 g and Canonn genus-level material says less than 0.17 G; those alternative gravity values are preserved rather than averaged into replacement production law. CarbonDioxideRich appears as source-sensitive DSN genus-level breadth and is not promoted into this first cross-source species path. Empirical pressure refinements, mandatory no-volcanism semantics and stellar colour-variant determinants are not promoted. Coverage remains Partial, so known nonmatching cases remain Indeterminate rather than impossible."
                    }
                })
    };


    public static IReadOnlyList<ExobiologyOccurrenceRule> All { get; } =
        Array.AsReadOnly(
            Rules);
}
