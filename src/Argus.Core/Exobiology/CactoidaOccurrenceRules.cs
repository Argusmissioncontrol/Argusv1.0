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
                }),
        new ExobiologyOccurrenceRule(
            SpeciesId:
                "$Codex_Ent_Cactoid_05",
            SpeciesName:
                "Cactoida Peperatis",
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
                "Current Canonn and EDMC-BioScan agree on the Ammonia / Rocky-HMC / Scutum-Centaurus occurrence direction for Cactoida Peperatis. ARGUS maps the broad family to bounded canonical Inner/Outer Scutum-Centaurus region IDs and separately includes the explicitly named Galactic Centre and Odin's Hold. Gravity and pressure refinements remain provenance-sensitive.",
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
                        // Those remain disagreement/refinement evidence and
                        // are not normalized into a replacement threshold.

                        SurfaceGravityG =
                            new ExobiologyNumericConstraint(
                                Maximum:
                                    0.27,
                                MaximumInclusive:
                                    false),

                        // ARGUS production already maps broad
                        // Scutum-Centaurus family wording to the canonical
                        // Inner and Outer pair: 9 and 26.
                        //
                        // Peperatis current Canonn evidence additionally
                        // names Galactic Centre and Odin's Hold as included.
                        //
                        // Therefore this bounded positive set is:
                        //
                        //     1, 4, 9, 26
                        //
                        // We do not import BioScan's broader computational
                        // family expansion.

                        GalacticRegionIds =
                            new[]
                            {
                                1,   // Galactic Centre
                                4,   // Odin's Hold
                                9,   // Inner Scutum-Centaurus Arm
                                26   // Outer Scutum-Centaurus Arm
                            },

                        ProvenanceSource =
                            "Canonn Research + EDMC-BioScan + Deep Space Network",

                        ProvenanceVersionOrDate =
                            "Canonn/BioScan rechecked 2026-08-19; DSN baseline researched 2026-08-12",

                        ProvenanceNotes =
                            "Current Canonn and EDMC-BioScan align on Ammonia, Rocky/HMC, approximately 160-177 K and Scutum-Centaurus family occurrence. ARGUS maps that broad family to canonical Inner Scutum-Centaurus Arm (9) and Outer Scutum-Centaurus Arm (26), consistent with existing production precedent; Canonn additionally names Galactic Centre and Odin's Hold, so IDs 1 and 4 are included explicitly. The older DSN approximately-0.27-g ceiling is retained conservatively; current Canonn observations reach approximately 0.28 g while BioScan uses 0.276 g. That gravity disagreement is not normalized into an invented replacement threshold. Pressure extrema remain empirical refinements and are not promoted into universal eligibility conditions. Coverage remains Partial."
                    }
                }),
        new ExobiologyOccurrenceRule(
            SpeciesId:
                "$Codex_Ent_Cactoid_04",
            SpeciesName:
                "Cactoida Pullulanta",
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
                "Conservative Cactoida Pullulanta path representing the cross-source Carbon Dioxide core, DSN 180-195 K baseline and bounded Perseus-family support. CarbonDioxideRich breadth, empirical upper-temperature extensions, gravity edge and pressure refinements remain explicit but unpromoted.",
            ConditionSets:
                new[]
                {
                    new ExobiologyOccurrenceConditionSet
                    {
                        // Current Canonn and BioScan align on the
                        // Carbon Dioxide core.
                        //
                        // DSN also carries Carbon Dioxide-rich breadth.
                        // That broader single-source atmosphere remains
                        // visible in provenance but is not promoted into
                        // this first conservative Partial path.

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

                        // DSN supplies the conservative represented band.
                        //
                        // Canonn observations extend to 195.39 K.
                        // BioScan represents an upper boundary of 197 K.
                        //
                        // Neither empirical edge is promoted into a new
                        // universal boundary.

                        SurfaceTemperatureK =
                            new ExobiologyNumericConstraint(
                                Minimum:
                                    180.0,
                                Maximum:
                                    195.0),

                        // Retain the conservative older DSN ceiling.
                        //
                        // Current Canonn reaches the 0.27-g edge while
                        // BioScan uses 0.276 g.
                        //
                        // The disagreement is preserved, not averaged.

                        SurfaceGravityG =
                            new ExobiologyNumericConstraint(
                                Maximum:
                                    0.27,
                                MaximumInclusive:
                                    false),

                        // Current Canonn names the Perseus Arm and
                        // explicitly includes Ryker's Hope and the
                        // Galactic Centre.
                        //
                        // BioScan independently agrees on the Perseus
                        // family direction.
                        //
                        // ARGUS therefore uses its existing bounded
                        // canonical Perseus precedent only.

                        GalacticRegionIds =
                            new[]
                            {
                                1,   // Galactic Centre
                                3,   // Ryker's Hope
                                30   // Perseus Arm
                            },

                        ProvenanceSource =
                            "Canonn Research + EDMC-BioScan + Deep Space Network",

                        ProvenanceVersionOrDate =
                            "Canonn/BioScan rechecked 2026-08-19; DSN baseline researched 2026-08-12",

                        ProvenanceNotes =
                            "Current Canonn and EDMC-BioScan align on the CarbonDioxide / Rocky-HMC / Perseus-family core. Deep Space Network supplies the conservative 180-195 K baseline and also reports CarbonDioxideRich breadth; CarbonDioxideRich is preserved as source evidence but is not promoted into this first cross-source Partial path. Canonn observes Pullulanta to approximately 195.39 K while BioScan uses 197 K; those upper-temperature extensions are not promoted into a replacement universal boundary. ARGUS represents only Galactic Centre (1), Ryker's Hope (3) and Perseus Arm (30). The conservative below-0.27-g boundary is retained while BioScan's 0.276 g and the current Canonn gravity edge remain explicit disagreement evidence. Empirical pressure refinements and observed no-volcanism characteristics are not promoted. Coverage remains Partial."
                    }
                }),
        new ExobiologyOccurrenceRule(
            SpeciesId:
                "$Codex_Ent_Cactoid_01",
            SpeciesName:
                "Cactoida Cortexum",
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
                "Conservative Cactoida Cortexum path representing the Carbon Dioxide / Rocky-HMC core, DSN 180-195 K baseline and bounded Orion-Cygnus support. CarbonDioxideRich breadth, current empirical temperature extensions, gravity edge and pressure refinements remain explicit but unpromoted.",
            ConditionSets:
                new[]
                {
                    new ExobiologyOccurrenceConditionSet
                    {
                        // Current Canonn and BioScan support the
                        // Carbon Dioxide core.
                        //
                        // DSN also carries Carbon Dioxide-rich breadth.
                        // That broader atmosphere remains evidence, not
                        // cross-source production truth.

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

                        // DSN supplies the conservative represented band.
                        //
                        // Current Canonn observations span approximately
                        // 158.67-196.74 K.
                        //
                        // BioScan represents 180-197 K.
                        //
                        // Those edges are preserved as disagreement rather
                        // than blended into an invented replacement range.

                        SurfaceTemperatureK =
                            new ExobiologyNumericConstraint(
                                Minimum:
                                    180.0,
                                Maximum:
                                    195.0),

                        // Preserve the conservative below-0.27-g model.
                        //
                        // Current Canonn reaches the approximately 0.27-g
                        // edge while BioScan uses 0.276 g.
                        //
                        // That refinement is not promoted here.

                        SurfaceGravityG =
                            new ExobiologyNumericConstraint(
                                Maximum:
                                    0.27,
                                MaximumInclusive:
                                    false),

                        // Canonn names Orion-Cygnus Arm and explicitly
                        // includes Odin's Hold and Galactic Centre.
                        //
                        // BioScan independently agrees on the named family.
                        //
                        // ARGUS therefore uses its bounded canonical
                        // Orion-Cygnus precedent only.

                        GalacticRegionIds =
                            new[]
                            {
                                1,   // Galactic Centre
                                4,   // Odin's Hold
                                16   // Orion-Cygnus Arm
                            },

                        ProvenanceSource =
                            "Canonn Research + EDMC-BioScan + Deep Space Network",

                        ProvenanceVersionOrDate =
                            "Canonn/BioScan rechecked 2026-08-19; DSN baseline researched 2026-08-12",

                        ProvenanceNotes =
                            "Current Canonn and EDMC-BioScan align on the CarbonDioxide / Rocky-HMC / Orion-Cygnus core. Deep Space Network supplies the conservative 180-195 K baseline and also carries CarbonDioxideRich breadth; CarbonDioxideRich is preserved as source evidence but is not promoted into this first cross-source Partial path. Current Canonn observations extend from approximately 158.67 K to 196.74 K while BioScan represents 180-197 K. Those temperature observations are not promoted into a replacement universal range. ARGUS represents only Galactic Centre (1), Odin's Hold (4) and Orion-Cygnus Arm (16). The conservative below-0.27-g boundary is retained while BioScan's 0.276 g and the current Canonn gravity edge remain provenance-sensitive evidence. Empirical pressure refinements and observed no-volcanism characteristics are not promoted. Coverage remains Partial."
                    }
                }),
        new ExobiologyOccurrenceRule(
            SpeciesId:
                "$Codex_Ent_Cactoid_03",
            SpeciesName:
                "Cactoida Vermis",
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
                "Strong Cactoida Vermis Water / Rocky-HMC baseline. No universal Water-path temperature, region or volcanism condition is promoted. The separately modelled Sulphur Dioxide branch and empirical numeric/volcanism refinements remain source-sensitive future Partial paths.",
            ConditionSets:
                new[]
                {
                    new ExobiologyOccurrenceConditionSet
                    {
                        // Water on Rocky / HMC is the strong
                        // cross-source baseline.
                        //
                        // The reconciled Cactoida evidence does not defend
                        // WaterRich as part of this baseline, so it is not
                        // inferred merely from other genera.

                        AtmosphereTypes =
                            new[]
                            {
                                "Water"
                            },

                        PlanetClasses =
                            new[]
                            {
                                "Rocky body",
                                "High metal content body"
                            },

                        // There is no stable universal Water-path
                        // temperature window.
                        //
                        // Current Canonn's observed Water population spans
                        // approximately 160.04-449.99 K.
                        //
                        // Those observed extrema remain evidence rather than
                        // invented universal boundaries.

                        // Preserve the conservative DSN below-0.27-g
                        // baseline.
                        //
                        // Current Canonn observations reach approximately
                        // 0.28 g and BioScan Water paths use 0.276 g.
                        //
                        // The disagreement is not averaged.

                        SurfaceGravityG =
                            new ExobiologyNumericConstraint(
                                Maximum:
                                    0.27,
                                MaximumInclusive:
                                    false),

                        // No GalacticRegionIds:
                        //
                        // current Canonn reports no regional preference and
                        // BioScan carries no Vermis regional restriction.
                        //
                        // No volcanism requirement is promoted:
                        //
                        // Canonn describes volcanism as insignificant while
                        // BioScan separates None and Water-volcanism paths.
                        //
                        // Flattening either interpretation into one
                        // mandatory volcanism condition would invent truth.

                        ProvenanceSource =
                            "Canonn Research + EDMC-BioScan + Deep Space Network",

                        ProvenanceVersionOrDate =
                            "Canonn/BioScan rechecked 2026-08-19; DSN baseline researched 2026-08-12",

                        ProvenanceNotes =
                            "Deep Space Network, current Canonn and current EDMC-BioScan support the Cactoida Vermis Water / Rocky-HMC baseline. No stable universal Water-path temperature band is represented; Canonn's observed Water population spans approximately 160.04-449.99 K. The conservative below-0.27-g baseline is retained while current Canonn reaches approximately 0.28 g and BioScan Water paths use 0.276 g. Canonn reports no regional preference and BioScan carries no region restriction. Canonn characterizes volcanism as insignificant while BioScan distinguishes None and Water-volcanism paths, so no universal volcanism condition is promoted. BioScan additionally carries a separately modelled Rocky/SulphurDioxide branch with an empirical 160-210 K window and narrow gravity/pressure conditions; that branch is preserved as source-sensitive evidence but is not promoted into this first baseline path. WaterRich is likewise not inferred without defended Cactoida-specific evidence. Coverage remains Partial."
                    }
                })
    };


    public static IReadOnlyList<ExobiologyOccurrenceRule> All { get; } =
        Array.AsReadOnly(
            Rules);
}