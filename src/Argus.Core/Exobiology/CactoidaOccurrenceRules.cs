namespace Argus.Core;

/// <summary>
/// ARGUS-owned Cactoida specialist occurrence Knowledge.
///
/// CODEX-04 begins population of the previously absent Cactoida occurrence
/// field with conservative, provenance-backed species paths.
///
/// This is predictive specialist Knowledge.
///
/// It is not Frontier evidence that any represented species is present on the
/// current body.
///
/// Coverage remains Partial.
/// A failed represented path does not prove biological impossibility.
/// </summary>
internal static class CactoidaOccurrenceRules
{
    private static readonly ExobiologyOccurrenceRule[] Rules =
    {
        new ExobiologyOccurrenceRule(
            SpeciesId:
                "$Codex_Ent_Cactoid_02",
            SpeciesName:
                "Cactoida Lapis",
            Genus:
                ExobiologyGenus.Cactoida,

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
                "Current Canonn and EDMC-BioScan agree on the Ammonia / Rocky-HMC / Sagittarius-Carina occurrence direction for Cactoida Lapis. ARGUS represents bounded canonical regional support only. Gravity and pressure refinements remain provenance-sensitive.",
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
                                    160.0,
                                Maximum:
                                    177.0),

                        // Older DSN genus-level material supports a
                        // conservative ceiling around 0.27 g.
                        //
                        // Current Canonn observations reach roughly 0.28 g
                        // while current BioScan uses 0.276 g.
                        //
                        // Those are disagreement/refinement evidence and are
                        // not normalized into an invented replacement value.

                        SurfaceGravityG =
                            new ExobiologyNumericConstraint(
                                Maximum:
                                    0.27,
                                MaximumInclusive:
                                    false),

                        // Current Canonn reports Sagittarius-Carina Arm with
                        // explicit Odin's Hold / Galactic Centre inclusion.
                        //
                        // BioScan independently agrees on the named
                        // Sagittarius-Carina family.
                        //
                        // ARGUS deliberately uses only its bounded canonical
                        // region IDs rather than importing BioScan's broader
                        // computational family expansion.

                        GalacticRegionIds =
                            new[]
                            {
                                1,   // Galactic Centre
                                4,   // Odin's Hold
                                21   // Sagittarius-Carina Arm
                            },

                        ProvenanceSource =
                            "Canonn Research + EDMC-BioScan + Deep Space Network",

                        ProvenanceVersionOrDate =
                            "Canonn/BioScan rechecked 2026-08-19; DSN baseline researched 2026-08-12",

                        ProvenanceNotes =
                            "Current Canonn and EDMC-BioScan align on Ammonia, Rocky/HMC, approximately 160-177 K and Sagittarius-Carina family occurrence. Canonn explicitly includes Odin's Hold and Galactic Centre. ARGUS uses only those bounded canonical region IDs. The older DSN approximately-0.27-g ceiling is retained conservatively; current Canonn observations reach approximately 0.28 g while BioScan uses 0.276 g. That gravity disagreement is not normalized into an invented replacement threshold. Current Canonn/BioScan pressure extrema are empirical refinements and are not promoted into universal eligibility conditions. Observed volcanism characteristics are likewise not promoted. Coverage remains Partial."
                    }
                })
    };


    public static IReadOnlyList<ExobiologyOccurrenceRule> All { get; } =
        Array.AsReadOnly(
            Rules);
}