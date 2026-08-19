namespace Argus.Core;

/// <summary>
/// ARGUS-owned Aleoida specialist occurrence Knowledge.
///
/// CODEX-04 begins population of the previously absent Aleoida occurrence
/// field with conservative, provenance-backed species paths.
///
/// This is predictive specialist Knowledge.
///
/// It is not Frontier evidence that any represented species is present on the current body.
///
/// Coverage remains Partial.
/// A failed represented path does not prove biological impossibility.
/// </summary>
internal static class AleoidaOccurrenceRules
{
    private static readonly ExobiologyOccurrenceRule[] Rules =
    {
        new ExobiologyOccurrenceRule(
            SpeciesId:
                "$Codex_Ent_Aleoids_01",
            SpeciesName:
                "Aleoida Arcus",
            Genus:
                ExobiologyGenus.Aleoida,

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
                "DSN researched 2026-08-12; CODEX-01 audit 2026-08-17",
            Confidence:
                ExobiologyOccurrenceConfidence.SpecialistReference,
            Coverage:
                ExobiologyOccurrenceCoverage.Partial,
            Notes:
                "Conservative provenance-backed Aleoida Arcus occurrence path. Richer empirical pressure/minimum-gravity refinements and observed volcanism characteristics are not promoted into universal eligibility law.",
            ConditionSets:
                new[]
                {
                    new ExobiologyOccurrenceConditionSet
                    {
                        AtmosphereTypes =
                            new[]
                            {
                                "CarbonDioxide"
                            },

                        PlanetClasses =
                            new[]
                            {
                                "Rocky body",
                                "High metal content body"
                            },

                        SurfaceTemperatureK =
                            new ExobiologyNumericConstraint(
                                Minimum:
                                    175.0,
                                Maximum:
                                    180.0),

                        SurfaceGravityG =
                            new ExobiologyNumericConstraint(
                                Maximum:
                                    0.27,
                                MaximumInclusive:
                                    false),

                        ProvenanceSource =
                            "Deep Space Network + Canonn Research + EDMC-BioScan",

                        ProvenanceVersionOrDate =
                            "DSN researched 2026-08-12; CODEX-01 audit 2026-08-17",

                        ProvenanceNotes =
                            "Deep Space Network supplies the conservative Carbon Dioxide / 175-180 K / below-0.27-g baseline. CODEX specialist cross-reference supports Rocky and High Metal Content body classes. Richer empirical minimum-gravity and pressure bounds are not promoted, and observed no-volcanism populations are not converted into a mandatory universal volcanism condition. Coverage remains Partial."
                    }
                }),
        new ExobiologyOccurrenceRule(
            SpeciesId:
                "$Codex_Ent_Aleoids_02",
            SpeciesName:
                "Aleoida Coronamus",
            Genus:
                ExobiologyGenus.Aleoida,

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
                "DSN researched 2026-08-12; CODEX-01 audit 2026-08-17",
            Confidence:
                ExobiologyOccurrenceConfidence.SpecialistReference,
            Coverage:
                ExobiologyOccurrenceCoverage.Partial,
            Notes:
                "Conservative provenance-backed Aleoida Coronamus occurrence path. Richer empirical pressure/minimum-gravity refinements and observed volcanism characteristics are not promoted into universal eligibility law.",
            ConditionSets:
                new[]
                {
                    new ExobiologyOccurrenceConditionSet
                    {
                        AtmosphereTypes =
                            new[]
                            {
                                "CarbonDioxide"
                            },

                        PlanetClasses =
                            new[]
                            {
                                "Rocky body",
                                "High metal content body"
                            },

                        SurfaceTemperatureK =
                            new ExobiologyNumericConstraint(
                                Minimum:
                                    180.0,
                                Maximum:
                                    190.0),

                        SurfaceGravityG =
                            new ExobiologyNumericConstraint(
                                Maximum:
                                    0.27,
                                MaximumInclusive:
                                    false),

                        ProvenanceSource =
                            "Deep Space Network + Canonn Research + EDMC-BioScan",

                        ProvenanceVersionOrDate =
                            "DSN researched 2026-08-12; CODEX-01 audit 2026-08-17",

                        ProvenanceNotes =
                            "Deep Space Network supplies the conservative Carbon Dioxide / 180-190 K / below-0.27-g baseline. CODEX specialist cross-reference supports Rocky and High Metal Content body classes. Richer empirical minimum-gravity and pressure bounds are not promoted, and observed no-volcanism populations are not converted into a mandatory universal volcanism condition. Coverage remains Partial."
                    }
                }),
        new ExobiologyOccurrenceRule(
            SpeciesId:
                "$Codex_Ent_Aleoids_05",
            SpeciesName:
                "Aleoida Gravis",
            Genus:
                ExobiologyGenus.Aleoida,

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
                "DSN researched 2026-08-12; CODEX-01 audit 2026-08-17",
            Confidence:
                ExobiologyOccurrenceConfidence.SpecialistReference,
            Coverage:
                ExobiologyOccurrenceCoverage.Partial,
            Notes:
                "Conservative provenance-backed Aleoida Gravis occurrence path. The DSN 190-195 K baseline is represented while the empirical BioScan extension to 197 K remains an explicit unresolved temperature disagreement rather than a promoted biological boundary.",
            ConditionSets:
                new[]
                {
                    new ExobiologyOccurrenceConditionSet
                    {
                        AtmosphereTypes =
                            new[]
                            {
                                "CarbonDioxide"
                            },

                        PlanetClasses =
                            new[]
                            {
                                "Rocky body",
                                "High metal content body"
                            },

                        SurfaceTemperatureK =
                            new ExobiologyNumericConstraint(
                                Minimum:
                                    190.0,
                                Maximum:
                                    195.0),

                        SurfaceGravityG =
                            new ExobiologyNumericConstraint(
                                Maximum:
                                    0.27,
                                MaximumInclusive:
                                    false),

                        ProvenanceSource =
                            "Deep Space Network + Canonn Research + EDMC-BioScan",

                        ProvenanceVersionOrDate =
                            "DSN researched 2026-08-12; CODEX-01 audit 2026-08-17",

                        ProvenanceNotes =
                            "Deep Space Network supplies the conservative Carbon Dioxide / Rocky-or-HMC / 190-195 K / below-0.27-g baseline. EDMC-BioScan empirical evidence extends observed Gravis occurrence to 197 K. That upper-temperature disagreement remains explicit and 197 K is not promoted into the represented universal eligibility band. Empirical pressure/minimum-gravity refinements and observed no-volcanism populations are also not promoted. Coverage remains Partial."
                    }
                }),
        new ExobiologyOccurrenceRule(
            SpeciesId:
                "$Codex_Ent_Aleoids_04",
            SpeciesName:
                "Aleoida Laminiae",
            Genus:
                ExobiologyGenus.Aleoida,

            AtmosphereTypes:
                Array.Empty<string>(),
            PlanetClasses:
                Array.Empty<string>(),
            MinimumSurfaceTemperatureExclusiveK:
                null,
            MaximumSurfaceGravityG:
                null,

            Source:
                "Canonn Research + EDMC-BioScan + Deep Space Network",
            SourceVersionOrDate:
                "Canonn/BioScan rechecked 2026-08-19; DSN baseline researched 2026-08-12",
            Confidence:
                ExobiologyOccurrenceConfidence.SpecialistReference,
            Coverage:
                ExobiologyOccurrenceCoverage.Partial,
            Notes:
                "Current Canonn and EDMC-BioScan agree on the positive Orion-Cygnus / Sagittarius-Carina family direction for Aleoida Laminiae. ARGUS represents only the bounded canonical region IDs and explicitly named inclusions. Gravity-source disagreement remains unresolved.",
            ConditionSets:
                new[]
                {
                    new ExobiologyOccurrenceConditionSet
                    {
                        AtmosphereTypes =
                            new[]
                            {
                                "Ammonia"
                            },

                        PlanetClasses =
                            new[]
                            {
                                "Rocky body",
                                "High metal content body"
                            },

                        SurfaceTemperatureK =
                            new ExobiologyNumericConstraint(
                                Minimum:
                                    152.0,
                                Maximum:
                                    177.0),

                        // Retain the older conservative DSN boundary.
                        //
                        // Current Canonn observations reach approximately
                        // 0.28 g while current BioScan uses 0.276 g.
                        // Those values are disagreement evidence and are
                        // not averaged into a new universal threshold.

                        SurfaceGravityG =
                            new ExobiologyNumericConstraint(
                                Maximum:
                                    0.27,
                                MaximumInclusive:
                                    false),

                        // Current specialist sources align on the named
                        // Orion-Cygnus / Sagittarius-Carina direction.
                        //
                        // Canonn explicitly includes Odin's Hold and the
                        // Galactic Centre. ARGUS therefore uses its existing
                        // bounded canonical-region precedent rather than
                        // importing BioScan's larger computational family
                        // expansion.

                        GalacticRegionIds =
                            new[]
                            {
                                1,   // Galactic Centre
                                4,   // Odin's Hold
                                16,  // Orion-Cygnus Arm
                                21   // Sagittarius-Carina Arm
                            },

                        ProvenanceSource =
                            "Canonn Research + EDMC-BioScan + Deep Space Network",

                        ProvenanceVersionOrDate =
                            "Canonn/BioScan rechecked 2026-08-19; DSN baseline researched 2026-08-12",

                        ProvenanceNotes =
                            "Current Canonn and EDMC-BioScan align on Ammonia, Rocky/HMC, approximately 152-177 K and positive Orion-Cygnus / Sagittarius-Carina family occurrence. Canonn explicitly includes Odin's Hold and Galactic Centre. ARGUS uses only those bounded canonical region IDs. The older DSN below-approximately-0.27-g baseline is retained conservatively; current Canonn observations reach approximately 0.28 g while BioScan uses 0.276 g. That gravity disagreement is not normalized into an invented replacement threshold. Empirical pressure extrema and observed volcanism characteristics are not promoted into universal conditions. Coverage remains Partial."
                    }
                })
    };


    public static IReadOnlyList<ExobiologyOccurrenceRule> All { get; } =
        Array.AsReadOnly(
            Rules);
}