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
                "$Codex_Ent_Tubus_01",
            SpeciesName:
                "Tubus Conifer",
            Genus:
                ExobiologyGenus.Tubus,

            // Explicit ConditionSets own matching for this species.

            AtmosphereTypes:
                Array.Empty<string>(),
            PlanetClasses:
                Array.Empty<string>(),
            MinimumSurfaceTemperatureExclusiveK:
                null,
            MaximumSurfaceGravityG:
                null,

            Source:
                "Deep Space Network + Canonn Research + EDMC-BioScan + Canonn Bioforge",
            SourceVersionOrDate:
                "focused source-sensitive disposition 2026-08-19",
            Confidence:
                ExobiologyOccurrenceConfidence.SpecialistReference,
            Coverage:
                ExobiologyOccurrenceCoverage.Partial,
            Notes:
                "Conservative Tubus Conifer Rocky / CarbonDioxide / 160-190-K / maximum-0.15-g / bounded-Perseus Partial occurrence Knowledge. Current empirical temperature, gravity, pressure and no-volcanism refinements remain provenance rather than replacement universal occurrence truth.",
            ConditionSets:
                new[]
                {
                    new ExobiologyOccurrenceConditionSet
                    {
                        // Maintained detailed DSN evidence, current Canonn
                        // species evidence and current BioScan independently
                        // support:
                        //
                        //     Rocky body
                        //         +
                        //     Carbon Dioxide
                        //
                        // DSN genus-level material also carries broader
                        // Carbon Dioxide-rich breadth.
                        //
                        // That genus-level breadth is not promoted into this
                        // first Conifer species path.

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

                        // Deep Space Network supplies the conservative
                        // maintained species interval:
                        //
                        //     160 - 190 K
                        //
                        // Current Canonn observations include an empirical
                        // population approximately 150.96 - 196.10 K.
                        //
                        // Current BioScan uses 160 - 197 K.
                        //
                        // ARGUS does not average those numbers and does not
                        // manufacture 150.96 K, 196.10 K or 197 K into a
                        // replacement universal biological boundary.
                        //
                        // The maintained DSN interval is represented with
                        // both boundaries inclusive.
                        //
                        // Coverage remains Partial, so known observations
                        // outside this range remain Indeterminate rather than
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

                        // Deep Space Network states a maximum gravity of
                        // 0.15 g.
                        //
                        // Current Canonn observations reach approximately
                        // that edge.
                        //
                        // Current BioScan uses approximately 0.153 g and
                        // current empirical populations can extend slightly
                        // beyond the conservative specialist boundary.
                        //
                        // ARGUS does not average or substitute those values.
                        //
                        // The first Partial path therefore retains an
                        // inclusive 0.15-g maximum.

                        SurfaceGravityG =
                            new ExobiologyNumericConstraint(
                                Maximum:
                                    0.15,
                                MaximumInclusive:
                                    true),

                        // Current Canonn and current BioScan independently
                        // support a Perseus-family relationship.
                        //
                        // Canonn explicitly names:
                        //
                        //     Perseus Arm
                        //     Ryker's Hope
                        //     Galactic Centre
                        //
                        // ARGUS maps those named relationships through its
                        // own bounded canonical GalacticRegion semantics:
                        //
                        //     1   Galactic Centre
                        //     3   Ryker's Hope
                        //     30  Perseus Arm
                        //
                        // ARGUS does not import BioScan's foreign region-
                        // family computation wholesale.

                        GalacticRegionIds =
                            new[]
                            {
                                1,
                                3,
                                30
                            },

                        // No SurfacePressurePa:
                        //
                        // Current Canonn/BioScan pressure values are
                        // empirical population refinements and are not
                        // promoted into universal occurrence law.
                        //
                        // No VolcanismRequirement:
                        //
                        // Current Canonn and BioScan contain no-volcanism
                        // Conifer evidence, but the maintained detailed DSN
                        // species condition does not independently establish
                        // mandatory no-volcanism occurrence semantics.
                        //
                        // No stellar occurrence condition:
                        //
                        // Tubus stellar-class relationships determine colour
                        // variants, not occurrence eligibility.

                        ProvenanceSource =
                            "Deep Space Network + Canonn Research + EDMC-BioScan + Canonn Bioforge",

                        ProvenanceVersionOrDate =
                            "focused source-sensitive disposition 2026-08-19",

                        ProvenanceNotes =
                            "Maintained Deep Space Network detailed Conifer evidence supports Rocky body / Carbon Dioxide / 160-190 K / maximum 0.15 g. Current Canonn independently supports Rocky / Carbon Dioxide with a Perseus-family preference explicitly including Ryker's Hope and Galactic Centre; its observed population includes approximately 150.96-196.10 K and reaches approximately 0.15 g. Current EDMC-BioScan uses Rocky / CarbonDioxide / 160-197 K / approximately 0.153 g, empirical minimum pressure near 0.003 atm, no-volcanism refinement and a perseus relationship. Current Bioforge aggregate population evidence further corroborates the environmental core but does not establish universal extrema. ARGUS represents bounded canonical GalacticRegion IDs 1, 3 and 30. CarbonDioxideRich, 150.96 K, 196.10 K, 197 K, approximately 0.153 g, pressure and mandatory no-volcanism are preserved as source-sensitive evidence and not promoted into replacement universal law. The focused Commander Frontier Warehouse search across 105 journals found no Conifer biological observation, so FieldCorroborated is not earned. Coverage remains Partial."
                    }
                }),
        new ExobiologyOccurrenceRule(
            SpeciesId:
                "$Codex_Ent_Tubus_05",
            SpeciesName:
                "Tubus Compagibus",
            Genus:
                ExobiologyGenus.Tubus,

            // Explicit ConditionSets own matching for this species.

            AtmosphereTypes:
                Array.Empty<string>(),
            PlanetClasses:
                Array.Empty<string>(),
            MinimumSurfaceTemperatureExclusiveK:
                null,
            MaximumSurfaceGravityG:
                null,

            Source:
                "Deep Space Network + Canonn Research + EDMC-BioScan + Canonn Bioforge + Commander Frontier journals",
            SourceVersionOrDate:
                "focused source-sensitive disposition 2026-08-19; Commander Frontier field evidence reconciled 2026-08-19",
            Confidence:
                ExobiologyOccurrenceConfidence.FieldCorroborated,
            Coverage:
                ExobiologyOccurrenceCoverage.Partial,
            Notes:
                "Field-corroborated conservative Tubus Compagibus Rocky / CarbonDioxide / 160-190-K / maximum-0.15-g / bounded-positive-region Partial occurrence Knowledge. Commander Frontier evidence directly adds Inner Orion Spur support while wider empirical temperature, gravity, pressure, volcanism and regional observations remain provenance rather than replacement universal occurrence truth.",
            ConditionSets:
                new[]
                {
                    new ExobiologyOccurrenceConditionSet
                    {
                        // Detailed maintained DSN evidence, current Canonn
                        // species evidence and current BioScan independently
                        // support:
                        //
                        //     Rocky body
                        //         +
                        //     Carbon Dioxide
                        //
                        // Three Commander-owned Frontier Compagibus bodies
                        // independently corroborate that same environmental
                        // core.
                        //
                        // DSN genus-level material also carries broader
                        // Carbon Dioxide-rich breadth.
                        //
                        // That broader genus-level breadth is not promoted
                        // into this species path.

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

                        // Deep Space Network supplies the conservative
                        // maintained species interval:
                        //
                        //     160 - 190 K
                        //
                        // Current Canonn observations extend approximately:
                        //
                        //     150.96 - 196.74 K
                        //
                        // Current BioScan uses:
                        //
                        //     160 - 197 K
                        //
                        // ARGUS does not average these values.
                        //
                        // The maintained DSN interval is represented with
                        // both boundaries inclusive.
                        //
                        // Three directly correlated Commander Frontier
                        // Compagibus bodies lie inside this conservative
                        // interval.
                        //
                        // Coverage remains Partial, so observations outside
                        // the represented interval remain Indeterminate rather
                        // than biologically impossible.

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

                        // Deep Space Network states maximum gravity 0.15 g.
                        //
                        // Current BioScan uses approximately 0.153 g.
                        //
                        // Current Canonn observations reach approximately
                        // 0.16 g.
                        //
                        // The three Commander-owned exact-body correlations
                        // are all below 0.15 g.
                        //
                        // ARGUS does not average or substitute the disputed
                        // specialist extrema.
                        //
                        // The conservative represented path therefore retains
                        // an inclusive 0.15-g maximum.
                        //
                        // Higher known observations remain Indeterminate under
                        // Partial coverage.

                        SurfaceGravityG =
                            new ExobiologyNumericConstraint(
                                Maximum:
                                    0.15,
                                MaximumInclusive:
                                    true),

                        // Maintained specialist evidence positively supports:
                        //
                        //     Galactic Centre
                        //     Odin's Hold
                        //     Sagittarius-Carina Arm
                        //
                        // Three distinct Commander-owned Frontier Compagibus
                        // Codex body keys independently establish:
                        //
                        //     Inner Orion Spur
                        //
                        // ARGUS therefore owns the bounded positive union:
                        //
                        //     1   Galactic Centre
                        //     4   Odin's Hold
                        //     18  Inner Orion Spur
                        //     21  Sagittarius-Carina Arm
                        //
                        // This is positive represented support.
                        //
                        // It is NOT an exhaustive galactic distribution map.
                        //
                        // ARGUS does not import BioScan's foreign region-family
                        // computation or Bioforge's full empirical region
                        // population wholesale.

                        GalacticRegionIds =
                            new[]
                            {
                                1,
                                4,
                                18,
                                21
                            },

                        // No SurfacePressurePa:
                        //
                        // Current Canonn/BioScan pressure figures are
                        // empirical population refinements and are not
                        // promoted into universal occurrence law.
                        //
                        // No VolcanismRequirement:
                        //
                        // Current specialist data and the Commander field
                        // bodies contain no-volcanism observations.
                        //
                        // That corroborates compatibility.
                        //
                        // It does not establish mandatory universal
                        // no-volcanism occurrence semantics.
                        //
                        // No stellar occurrence condition:
                        //
                        // Tubus stellar-class relationships determine colour
                        // variants, not occurrence eligibility.

                        ProvenanceSource =
                            "Deep Space Network + Canonn Research + EDMC-BioScan + Canonn Bioforge + Commander Frontier journals",

                        ProvenanceVersionOrDate =
                            "focused source-sensitive disposition 2026-08-19; Commander Frontier field evidence reconciled 2026-08-19",

                        ProvenanceNotes =
                            "Maintained Deep Space Network detailed Compagibus evidence supports Rocky body / Carbon Dioxide / 160-190 K / maximum 0.15 g. Current Canonn independently supports Rocky / Carbon Dioxide with Sagittarius-Carina preference including Odin's Hold and Galactic Centre; its observed population extends approximately 150.96-196.74 K and reaches approximately 0.16 g. Current EDMC-BioScan uses Rocky / CarbonDioxide / 160-197 K / approximately 0.153 g, empirical minimum pressure near 0.003 atm, no-volcanism refinement and a sagittarius-carina relationship. Commander Frontier Warehouse evidence directly corroborates Compagibus on three distinct region-18 Inner Orion Spur body keys: HIP 60247 8 a at 178.259674 K and approximately 0.049504877 g; Wregoe QH-G c25-8 1 a at 162.598724 K and approximately 0.094282043 g; Wregoe NX-E c26-5 1 f at 165.779816 K and approximately 0.116184834 g. All three correlated bodies are Rocky / CarbonDioxide and lie inside the conservative represented environmental envelope. ARGUS therefore represents bounded positive GalacticRegion IDs 1, 4, 18 and 21. CarbonDioxideRich, 150.96 K, 196.74 K, 197 K, approximately 0.153 g, approximately 0.16 g, pressure, mandatory no-volcanism, wider Bioforge regional populations and foreign region-family computation are preserved as evidence and not promoted into replacement universal law. Coverage remains Partial."
                    }
                }),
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
                }),
        new ExobiologyOccurrenceRule(
            SpeciesId:
                "$Codex_Ent_Tubus_04",
            SpeciesName:
                "Tubus Rosarium",
            Genus:
                ExobiologyGenus.Tubus,

            AtmosphereTypes:
                Array.Empty<string>(),
            PlanetClasses:
                Array.Empty<string>(),
            MinimumSurfaceTemperatureExclusiveK:
                null,
            MaximumSurfaceGravityG:
                null,

            Source:
                "Deep Space Network + Canonn Research + EDMC-BioScan + Commander Frontier journals",
            SourceVersionOrDate:
                "current sources reconciled 2026-08-19; Commander Frontier field observation 2026-08-12",
            Confidence:
                ExobiologyOccurrenceConfidence.FieldCorroborated,
            Coverage:
                ExobiologyOccurrenceCoverage.Partial,
            Notes:
                "Field-corroborated conservative Tubus Rosarium Rocky / Ammonia / strictly-above-160-K / maximum-0.15-g Partial path. Commander Frontier evidence strengthens compatibility of the represented path without converting one observed body or empirical population edges into universal occurrence law.",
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
                                "Rocky body"
                            },

                        // Deep Space Network describes Rosarium as
                        // superior to 160 K.
                        //
                        // Current empirical sources include observations at
                        // the 160-K edge.
                        //
                        // ARGUS therefore preserves the maintained specialist
                        // comparator rather than silently changing > into >=.
                        //
                        // Coverage remains Partial, so exactly 160 K is
                        // unsupported by this path / Indeterminate rather
                        // than biologically impossible.
                        //
                        // No upper temperature ceiling is represented.

                        SurfaceTemperatureK =
                            new ExobiologyNumericConstraint(
                                Minimum:
                                    160.0,
                                MinimumInclusive:
                                    false),

                        // DSN states maximum gravity 0.15 g.
                        //
                        // Current BioScan uses approximately 0.153 g and
                        // current empirical populations contain observations
                        // above 0.15 g.
                        //
                        // ARGUS does not average those values.
                        //
                        // The conservative represented path retains the
                        // inclusive DSN maximum.
                        //
                        // Higher known cases remain Indeterminate because
                        // coverage is Partial.

                        SurfaceGravityG =
                            new ExobiologyNumericConstraint(
                                Maximum:
                                    0.15,
                                MaximumInclusive:
                                    true),

                        // No SurfacePressurePa:
                        // empirical pressure extrema are not universal law.
                        //
                        // No VolcanismRequirement:
                        // the population contains no-volcanism and small
                        // volcanic subsets; this supports tolerance rather
                        // than a mandatory volcanism condition.
                        //
                        // No GalacticRegionIds:
                        // no defended regional restriction is represented.
                        //
                        // No stellar occurrence condition:
                        // stellar class remains colour-variant Knowledge.

                        ProvenanceSource =
                            "Deep Space Network + Canonn Research + EDMC-BioScan + Commander Frontier journals",

                        ProvenanceVersionOrDate =
                            "current sources reconciled 2026-08-19; Commander Frontier field observation 2026-08-12",

                        ProvenanceNotes =
                            "Deep Space Network supports the Rocky / Ammonia / superior-to-160-K / maximum-0.15-g Rosarium baseline. Current empirical evidence includes the 160 K edge and gravity extending above 0.15 g, including BioScan around 0.153 g; those disagreements are preserved and not promoted into replacement universal limits. Commander Frontier journals directly corroborate Tubus Rosarium - Maroon on Wregoe LY-H c26-0, SystemAddress 84256101090, BodyID 30. Two agreeing Detailed Scan records for that exact body report Rocky body, Ammonia, 162.611588 K and approximately 0.140899798 g, with pressure 122.718399 and no recorded volcanism. That same-key field observation strengthens compatibility of this represented path but does not establish universal temperature, gravity, pressure, volcanism, regional or stellar occurrence law. Coverage remains Partial."
                    }
                }),
        new ExobiologyOccurrenceRule(
            SpeciesId:
                "$Codex_Ent_Tubus_02",
            SpeciesName:
                "Tubus Sororibus",
            Genus:
                ExobiologyGenus.Tubus,

            // Explicit ConditionSets own matching for this species.
            //
            // The two atmosphere paths remain structurally separate even
            // though their first conservative numeric baseline is currently
            // identical.
            //
            // That preserves path-specific provenance and permits later
            // refinement without collapsing distinct source evidence.

            AtmosphereTypes:
                Array.Empty<string>(),
            PlanetClasses:
                Array.Empty<string>(),
            MinimumSurfaceTemperatureExclusiveK:
                null,
            MaximumSurfaceGravityG:
                null,

            Source:
                "Deep Space Network + Canonn Research + EDMC-BioScan + Canonn Bioforge",
            SourceVersionOrDate:
                "current sources reconciled and focused disposition 2026-08-19",
            Confidence:
                ExobiologyOccurrenceConfidence.SpecialistReference,
            Coverage:
                ExobiologyOccurrenceCoverage.Partial,
            Notes:
                "Two-path conservative Tubus Sororibus High-Metal-Content / Ammonia-or-CarbonDioxide / 160-190-K / maximum-0.15-g Partial occurrence Knowledge. Wider empirical temperature and gravity observations, pressure refinements, mandatory no-volcanism semantics, CarbonDioxideRich breadth, region and stellar colour-variant determinants remain provenance rather than replacement universal occurrence truth.",
            ConditionSets:
                new[]
                {
                    new ExobiologyOccurrenceConditionSet
                    {
                        // Maintained DSN detailed Sororibus evidence,
                        // current Canonn species evidence and current
                        // BioScan independently support:
                        //
                        //     High Metal Content
                        //         +
                        //     Ammonia
                        //
                        // Rocky body is genus-level breadth rather than the
                        // defended Sororibus species body class.

                        AtmosphereTypes =
                            new[]
                            {
                                "Ammonia"
                            },

                        PlanetClasses =
                            new[]
                            {
                                "High metal content body"
                            },

                        // DSN supplies the conservative species baseline:
                        //
                        //     160 - 190 K
                        //
                        // Current Canonn's combined Sororibus population
                        // extends above 190 K.
                        //
                        // Current BioScan's Ammonia path instead uses
                        // approximately 160 - 177 K.
                        //
                        // ARGUS does not replace the maintained specialist
                        // range with either empirical refinement.
                        //
                        // Both DSN boundaries are represented inclusively.
                        //
                        // Coverage remains Partial, so known temperatures
                        // outside the represented range remain Indeterminate
                        // rather than biologically impossible.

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

                        // DSN states a maximum gravity of 0.15 g.
                        //
                        // Current Canonn reaches approximately that edge.
                        //
                        // Current BioScan's Ammonia path uses approximately
                        // 0.152 g and current Bioforge populations contain
                        // observations around / slightly above the
                        // conservative specialist boundary.
                        //
                        // ARGUS does not average those values.
                        //
                        // The first Partial path therefore represents
                        // 0.15 g inclusive.

                        SurfaceGravityG =
                            new ExobiologyNumericConstraint(
                                Maximum:
                                    0.15,
                                MaximumInclusive:
                                    true),

                        // No SurfacePressurePa:
                        //
                        // BioScan's approximately 0.0135-atm Ammonia maximum
                        // is empirical path refinement rather than
                        // independently defended universal law.
                        //
                        // No VolcanismRequirement:
                        //
                        // Canonn describes Sororibus volcanism as
                        // insignificant. That does not establish a mandatory
                        // universal volcanism state.
                        //
                        // No GalacticRegionIds:
                        //
                        // Canonn reports no Galactic Arm preference.
                        //
                        // No stellar occurrence condition:
                        //
                        // stellar class is colour-variant Knowledge, not
                        // occurrence eligibility.

                        ProvenanceSource =
                            "Deep Space Network + Canonn Research + EDMC-BioScan + Canonn Bioforge",

                        ProvenanceVersionOrDate =
                            "focused Sororibus disposition 2026-08-19",

                        ProvenanceNotes =
                            "Maintained Deep Space Network detailed Sororibus evidence supports High Metal Content / Ammonia with 160-190 K and maximum 0.15 g. Current Canonn independently supports High Metal Content with an Ammonia-or-Carbon-Dioxide population, no Galactic Arm preference, and a combined empirical temperature population extending to approximately 194.61 K. Current EDMC-BioScan preserves a separate Ammonia path using 160-177 K, approximately 0.045-0.152 g and an empirical maximum pressure near 0.0135 atm. Those path-specific empirical temperature, gravity and pressure refinements are preserved but not promoted into replacement universal law. The focused Commander Frontier Warehouse search found no Sororibus field observation, so FieldCorroborated is not earned. Rocky body, CarbonDioxideRich, pressure, mandatory volcanism, region and stellar occurrence requirements are not promoted. Coverage remains Partial."
                    },

                    new ExobiologyOccurrenceConditionSet
                    {
                        // Maintained DSN detailed Sororibus evidence,
                        // current Canonn species evidence and current
                        // BioScan independently support:
                        //
                        //     High Metal Content
                        //         +
                        //     Carbon Dioxide
                        //
                        // CarbonDioxideRich remains broader genus-table
                        // breadth and is not silently treated as equivalent.

                        AtmosphereTypes =
                            new[]
                            {
                                "CarbonDioxide"
                            },

                        PlanetClasses =
                            new[]
                            {
                                "High metal content body"
                            },

                        // DSN supplies the conservative species baseline:
                        //
                        //     160 - 190 K
                        //
                        // Current Canonn's combined Sororibus population
                        // extends to approximately 194.61 K.
                        //
                        // Current BioScan's Carbon Dioxide path uses
                        // approximately 160 - 195 K.
                        //
                        // Those empirical extensions remain provenance.
                        //
                        // Both represented DSN boundaries are inclusive.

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

                        // DSN states maximum gravity 0.15 g.
                        //
                        // Current BioScan's Carbon Dioxide path uses
                        // approximately 0.152 g.
                        //
                        // ARGUS retains the conservative DSN boundary and
                        // does not average or substitute the empirical edge.

                        SurfaceGravityG =
                            new ExobiologyNumericConstraint(
                                Maximum:
                                    0.15,
                                MaximumInclusive:
                                    true),

                        // No SurfacePressurePa:
                        // no cross-source universal pressure law is defended.
                        //
                        // No mandatory no-volcanism rule:
                        //
                        // BioScan's Carbon Dioxide path uses no-volcanism,
                        // while Canonn describes Sororibus volcanism more
                        // broadly as insignificant.
                        //
                        // That refinement is not promoted into mandatory
                        // occurrence semantics.
                        //
                        // No GalacticRegionIds:
                        // no defended regional restriction.
                        //
                        // No stellar occurrence condition:
                        // colour-variant Knowledge remains separate.

                        ProvenanceSource =
                            "Deep Space Network + Canonn Research + EDMC-BioScan + Canonn Bioforge",

                        ProvenanceVersionOrDate =
                            "focused Sororibus disposition 2026-08-19",

                        ProvenanceNotes =
                            "Maintained Deep Space Network detailed Sororibus evidence supports High Metal Content / Carbon Dioxide with 160-190 K and maximum 0.15 g. Current Canonn independently supports High Metal Content with an Ammonia-or-Carbon-Dioxide population and an observed combined upper temperature around 194.61 K. Current EDMC-BioScan preserves a separate Carbon Dioxide path using 160-195 K, approximately 0.045-0.152 g and a no-volcanism refinement. The 195-K upper value, approximately 0.152-g gravity edge and no-volcanism condition are preserved as path-specific empirical evidence and are not promoted into replacement universal law. CarbonDioxideRich remains broader DSN genus-level breadth and is not promoted. The focused Commander Frontier Warehouse search found no Sororibus field observation, so FieldCorroborated is not earned. Rocky body, pressure, region and stellar occurrence requirements are not promoted. Coverage remains Partial."
                    }
                })
    };


    public static IReadOnlyList<ExobiologyOccurrenceRule> All { get; } =


        Array.AsReadOnly(
            Rules);
}
