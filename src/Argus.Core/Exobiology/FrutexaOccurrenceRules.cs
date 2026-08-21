namespace Argus.Core;

/// <summary>
/// ARGUS-owned Frutexa specialist occurrence Knowledge.
///
/// CODEX-04 begins Frutexa production with one conservative Acus path
/// reconciled against current specialist sources and Commander-owned
/// Frontier field evidence.
///
/// This is predictive specialist Knowledge.
///
/// It is not Frontier evidence that Frutexa Acus is present on the current
/// body.
///
/// Coverage remains Partial.
///
/// A failed represented path does not prove biological impossibility.
/// </summary>
internal static class FrutexaOccurrenceRules
{
    private static readonly ExobiologyOccurrenceRule[] Rules =
    {
        new ExobiologyOccurrenceRule(
            SpeciesId:
                "$Codex_Ent_Shrubs_02",
            SpeciesName:
                "Frutexa Acus",
            Genus:
                ExobiologyGenus.Frutexa,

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
                "Deep Space Network + Canonn Research + EDMC-BioScan + Commander Frontier journals",
            SourceVersionOrDate:
                "current Frutexa sources reconciled 2026-08-19; Commander Frontier field evidence 2026-07-27",
            Confidence:
                ExobiologyOccurrenceConfidence.FieldCorroborated,
            Coverage:
                ExobiologyOccurrenceCoverage.Partial,
            Notes:
                "Field-corroborated conservative Frutexa Acus occurrence Knowledge. ARGUS represents the maintained Deep Space Network Rocky / CarbonDioxide / below-195-K / maximum-0.27-g baseline. Current empirical source extrema and tentative regional preference are preserved as provenance rather than promoted into replacement universal occurrence law.",
            ConditionSets:
                new[]
                {
                    new ExobiologyOccurrenceConditionSet
                    {
                        // Deep Space Network detailed species material
                        // supplies the conservative environmental core:
                        //
                        //     Rocky body
                        //         +
                        //     Carbon Dioxide
                        //
                        // Current Canonn and EDMC-BioScan independently
                        // corroborate that body/atmosphere relationship.
                        //
                        // Two Commander-owned exact-body Frontier
                        // correlations independently corroborate the same
                        // environmental core.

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

                        // Deep Space Network states:
                        //
                        //     mean temperature inferior to 195 K
                        //
                        // ARGUS therefore owns an exclusive maximum:
                        //
                        //     temperature < 195 K
                        //
                        // No minimum temperature is promoted.
                        //
                        // Current Canonn's observed population extends from
                        // approximately 56.47 K to 196.74 K.
                        //
                        // EDMC-BioScan represents approximately 146-197 K.
                        //
                        // Those empirical extrema are not averaged or
                        // substituted for the maintained DSN semantics.
                        //
                        // Coverage remains Partial, therefore known
                        // observations at or above 195 K remain
                        // Indeterminate rather than biologically impossible.

                        SurfaceTemperatureK =
                            new ExobiologyNumericConstraint(
                                Maximum:
                                    195.0,
                                MaximumInclusive:
                                    false),

                        // Deep Space Network states maximum gravity 0.27 g.
                        //
                        // The maintained wording does not state "below", so
                        // ARGUS represents the published maximum inclusively.
                        //
                        // Current Canonn observations reach approximately
                        // 0.24 g.
                        //
                        // EDMC-BioScan uses approximately 0.237 g.
                        //
                        // Those narrower empirical observations are not
                        // promoted into replacement universal gravity law.

                        SurfaceGravityG =
                            new ExobiologyNumericConstraint(
                                Maximum:
                                    0.27,
                                MaximumInclusive:
                                    true),

                        // No GalacticRegionIds:
                        //
                        // Current Canonn explicitly describes the arm
                        // relationship tentatively:
                        //
                        //     probably Orion-Cygnus
                        //     or perhaps Sagittarius-Carina (TBD)
                        //
                        // EDMC-BioScan retains an Orion-Cygnus predictor
                        // family.
                        //
                        // Commander-owned Frontier evidence directly observes
                        // Acus on two bodies in canonical region 18,
                        // Inner Orion Spur.
                        //
                        // A hard regional requirement would therefore
                        // overclaim uncertain specialist semantics and could
                        // contradict authoritative field observation.
                        //
                        // Region 18 is positive compatibility evidence.
                        // It is not promoted into a universal region
                        // requirement either.
                        //
                        // No ExcludedGalacticRegionIds:
                        // no defended negative regional rule is represented.
                        //
                        // No SurfacePressurePa:
                        // specialist pressure ranges are empirical population
                        // observations rather than maintained universal law.
                        //
                        // No VolcanismRequirement:
                        // Canonn's Insignificant population wording and
                        // BioScan's no-volcanism predictor support observed
                        // compatibility but do not establish mandatory
                        // universal no-volcanism occurrence semantics.
                        //
                        // No stellar occurrence condition:
                        // stellar class is a Frutexa colour-variant
                        // determinant, not independently established
                        // occurrence eligibility.

                        ProvenanceSource =
                            "Deep Space Network + Canonn Research + EDMC-BioScan + Commander Frontier journals",

                        ProvenanceVersionOrDate =
                            "current sources reconciled 2026-08-19; BioScan frutexa.py 05ebd72 / 2025-02-22; Commander Frontier evidence 2026-07-27",

                        ProvenanceNotes =
                            "Deep Space Network supplies the conservative Rocky / CarbonDioxide / temperature-below-195-K / maximum-0.27-g Frutexa Acus baseline. Current Canonn population observations extend approximately 56.47-196.74 K and to approximately 0.24 g, while current EDMC-BioScan represents approximately 146-197 K and maximum approximately 0.237 g with empirical pressure/no-volcanism refinements. Those extrema are not promoted into replacement universal law. Current Canonn regional wording is explicitly tentative between Orion-Cygnus and perhaps Sagittarius-Carina and names Odin's Hold / Galactic Centre; BioScan's Orion-Cygnus family remains foreign predictor semantics and is not promoted. Commander Frontier journals directly corroborate Frutexa Acus on HIP 60247 8 a, SystemAddress 182309701995 BodyID 13, Rocky / CarbonDioxide / 178.259674 K / approximately 0.049504877 g, and Wregoe QH-G c25-8 1 a, SystemAddress 2283211657946 BodyID 9, Rocky / CarbonDioxide / 162.598724 K / approximately 0.094282043 g. Both exact-body observations are in canonical region 18 / Inner Orion Spur, proving compatibility there but not a universal regional requirement. CarbonDioxideRich, empirical temperature minima/maxima, empirical gravity ceilings, pressure, mandatory no-volcanism and regional restrictions are not promoted. Coverage remains Partial."
                    }
                }),
        new ExobiologyOccurrenceRule(
            SpeciesId:
                "$Codex_Ent_Shrubs_07",
            SpeciesName:
                "Frutexa Collum",
            Genus:
                ExobiologyGenus.Frutexa,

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
                "current sources reconciled 2026-08-19; BioScan frutexa.py 05ebd72 / 2025-02-22",
            Confidence:
                ExobiologyOccurrenceConfidence.SpecialistReference,
            Coverage:
                ExobiologyOccurrenceCoverage.Partial,
            Notes:
                "Conservative specialist Frutexa Collum Rocky / SulphurDioxide / maximum-0.27-g Partial path. Current Canonn and EDMC-BioScan HMC observations plus empirical temperature, gravity, pressure and volcanism refinements remain explicit provenance and are not promoted into replacement universal occurrence law.",
            ConditionSets:
                new[]
                {
                    new ExobiologyOccurrenceConditionSet
                    {
                        // Deep Space Network detailed Collum material
                        // supplies the maintained species-level baseline:
                        //
                        //     thin Sulphur dioxide atmosphere
                        //         +
                        //     Rocky body
                        //         +
                        //     maximum gravity 0.27 g
                        //
                        // Current Canonn and EDMC-BioScan independently
                        // corroborate Rocky / SulphurDioxide compatibility.

                        AtmosphereTypes =
                            new[]
                            {
                                "SulphurDioxide"
                            },

                        PlanetClasses =
                            new[]
                            {
                                "Rocky body"
                            },

                        // DSN states:
                        //
                        //     Maximum gravity: 0.27
                        //
                        // The maintained wording is a maximum rather than
                        // "below 0.27", so ARGUS represents the boundary
                        // inclusively.
                        //
                        // Current Canonn observations extend to
                        // approximately 0.28 g.
                        //
                        // Current EDMC-BioScan uses approximately 0.276 g.
                        //
                        // Those empirical extensions are retained as
                        // provenance rather than averaged into invented
                        // replacement biological law.
                        //
                        // Coverage remains Partial. A known body above the
                        // represented maximum therefore remains
                        // Indeterminate rather than biologically impossible.

                        SurfaceGravityG =
                            new ExobiologyNumericConstraint(
                                Maximum:
                                    0.27,
                                MaximumInclusive:
                                    true),

                        // No SurfaceTemperatureK:
                        //
                        // DSN does not establish a universal Collum
                        // temperature boundary.
                        //
                        // Current Canonn's observed population spans
                        // approximately 132.00-210.31 K.
                        //
                        // Current BioScan's Rocky empirical path uses
                        // approximately 132-215 K.
                        //
                        // Those observations remain provenance.

                        // No SurfacePressurePa:
                        //
                        // Current Canonn/BioScan pressure values are
                        // empirical population refinements rather than a
                        // maintained universal species requirement.

                        // No VolcanismRequirement:
                        //
                        // Current Canonn reports Insignificant volcanism,
                        // while the narrow BioScan HMC empirical path uses
                        // no volcanism.
                        //
                        // Those observations prove compatibility; they do
                        // not establish mandatory universal absence of
                        // volcanism.

                        // No GalacticRegionIds / ExcludedGalacticRegionIds:
                        //
                        // Current Canonn explicitly reports no Galactic Arm
                        // preference and no source-backed region restriction
                        // is earned by this slice.

                        // High Metal Content is deliberately not present in
                        // PlanetClasses.
                        //
                        // Current Canonn reports approximately 90% Rocky and
                        // 10% High Metal Content Collum observations.
                        //
                        // Current BioScan also contains a separately shaped
                        // HMC empirical path around 132-135 K and
                        // approximately 0.265-0.276 g, with an empirical
                        // pressure ceiling and no-volcanism observation.
                        //
                        // That is real evidence of HMC compatibility.
                        //
                        // It does not yet provide a sufficiently defended
                        // broad HMC universal occurrence path, and ARGUS does
                        // not promote the narrow empirical envelope merely to
                        // increase catalogue coverage.
                        //
                        // Because this rule remains Partial, HMC nonmatches
                        // remain Indeterminate rather than Impossible.

                        ProvenanceSource =
                            "Deep Space Network + Canonn Research + EDMC-BioScan",

                        ProvenanceVersionOrDate =
                            "current sources reconciled 2026-08-19; BioScan frutexa.py 05ebd72 / 2025-02-22",

                        ProvenanceNotes =
                            "Deep Space Network supplies the conservative Rocky / SulphurDioxide / maximum-0.27-g Collum baseline. Current Canonn reports approximately 90% Rocky and 10% High Metal Content, Sulphur Dioxide, Insignificant volcanism, approximately 132.00-210.31 K, approximately 0.04-0.28 g and empirical pressure observations, with no Galactic Arm preference. Current EDMC-BioScan represents a Rocky empirical path around 132-215 K and approximately 0.04-0.276 g plus a separately shaped High Metal Content empirical path around 132-135 K and approximately 0.265-0.276 g with empirical pressure/no-volcanism refinements. High Metal Content, empirical temperature bounds, empirical pressure, empirical minimum gravity, the approximately 0.276/0.28 g extensions and mandatory no-volcanism are not promoted into the conservative production path. HMC compatibility is preserved as provenance and is not treated as impossible. Coverage remains Partial."
                    }
                }),
        new ExobiologyOccurrenceRule(
            SpeciesId:
                "$Codex_Ent_Shrubs_06",
            SpeciesName:
                "Frutexa Sponsae",
            Genus:
                ExobiologyGenus.Frutexa,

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
                "focused current-source disposition 2026-08-20; BioScan frutexa.py 05ebd72 / 2025-02-22",
            Confidence:
                ExobiologyOccurrenceConfidence.SpecialistReference,
            Coverage:
                ExobiologyOccurrenceCoverage.Partial,
            Notes:
                "Conservative specialist Frutexa Sponsae Rocky / Water / maximum-0.27-g Partial path. Narrower Canonn and EDMC-BioScan gravity observations plus temperature, pressure and volcanism observations remain explicit provenance and are not promoted into replacement universal occurrence law.",
            ConditionSets:
                new[]
                {
                    new ExobiologyOccurrenceConditionSet
                    {
                        // Deep Space Network supplies the maintained
                        // species-level baseline:
                        //
                        //     thin Water atmosphere
                        //         +
                        //     Rocky planet
                        //         +
                        //     Maximum gravity: 0.27
                        //
                        // Current Canonn independently corroborates
                        // Rocky / Water compatibility.

                        AtmosphereTypes =
                            new[]
                            {
                                "Water"
                            },

                        PlanetClasses =
                            new[]
                            {
                                "Rocky body"
                            },

                        // DSN states a maximum gravity of 0.27 g.
                        //
                        // The maintained wording is a maximum, so ARGUS
                        // represents the boundary inclusively.
                        //
                        // Current Canonn's observed population reaches
                        // approximately 0.06 g.
                        //
                        // Current EDMC-BioScan uses an empirical
                        // 0.04-0.056 g envelope.
                        //
                        // Those narrower population observations do not
                        // override or average with the maintained DSN
                        // maximum.

                        SurfaceGravityG =
                            new ExobiologyNumericConstraint(
                                Maximum:
                                    0.27,
                                MaximumInclusive:
                                    true),

                        // No SurfaceTemperatureK:
                        //
                        // Current Canonn reports approximately
                        // 392.62-451.95 K observations.
                        //
                        // DSN and current BioScan do not establish a
                        // universal Sponsae temperature requirement.

                        // No SurfacePressurePa:
                        //
                        // Current Canonn reports observational pressure
                        // extrema, not a maintained universal requirement.

                        // No VolcanismRequirement:
                        //
                        // DSN states no species-level volcanism condition.
                        // Current Canonn reports Insignificant.
                        // Current BioScan represents both None and
                        // water-family volcanism empirical branches.
                        //
                        // No single universal volcanism law is earned.

                        // No GalacticRegionIds / ExcludedGalacticRegionIds:
                        //
                        // Current Canonn reports No Preference.
                        // DSN and BioScan add no Sponsae region filter.

                        ProvenanceSource =
                            "Deep Space Network + Canonn Research + EDMC-BioScan",

                        ProvenanceVersionOrDate =
                            "focused current-source disposition 2026-08-20; BioScan frutexa.py 05ebd72 / 2025-02-22",

                        ProvenanceNotes =
                            "Deep Space Network supplies the conservative Rocky / Water / maximum 0.27 g Sponsae baseline. Current Canonn corroborates Rocky / Water and reports Insignificant volcanism, approximately 392.62-451.95 K, approximately 0.04-0.06 g, observational pressure extrema and no Galactic Arm preference. Current EDMC-BioScan contains empirical Rocky / Water branches using approximately 0.04-0.056 g with either None or water-family volcanism. The 0.04-g minimum, 0.056-g empirical maximum, current Canonn numeric extrema and all volcanism observations are not promoted into the production ConditionSet. The sealed Commander Warehouse selection searched 105 Frontier journals and found zero Sponsae raw hits, CodexEntry anchors or exact body keys. Coverage remains Partial."
                    }
                }),
        new ExobiologyOccurrenceRule(
            SpeciesId:
                "$Codex_Ent_Shrubs_03",
            SpeciesName:
                "Frutexa Metallicum",
            Genus:
                ExobiologyGenus.Frutexa,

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
                "focused current-source disposition 2026-08-20",
            Confidence:
                ExobiologyOccurrenceConfidence.SpecialistReference,
            Coverage:
                ExobiologyOccurrenceCoverage.Partial,
            Notes:
                "Conservative specialist Frutexa Metallicum Partial Knowledge. ARGUS represents the maintained HMC / Ammonia-or-CarbonDioxide / maximum-0.27-g baseline, applying the explicit below-195-K requirement only to CarbonDioxide. Current empirical Methane/Water breadth and narrower numeric refinements remain provenance rather than promoted universal law.",
            ConditionSets:
                new[]
                {
                    new ExobiologyOccurrenceConditionSet
                    {
                        // Maintained DSN path:
                        //
                        //     High Metal Content
                        //         +
                        //     thin Ammonia atmosphere
                        //         +
                        //     maximum gravity 0.27 g
                        //
                        // DSN does not state an Ammonia-specific
                        // temperature requirement.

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

                        SurfaceGravityG =
                            new ExobiologyNumericConstraint(
                                Maximum:
                                    0.27,
                                MaximumInclusive:
                                    true),

                        ProvenanceSource =
                            "Deep Space Network + Canonn Research + EDMC-BioScan",

                        ProvenanceVersionOrDate =
                            "focused current-source disposition 2026-08-20",

                        ProvenanceNotes =
                            "Deep Space Network supplies the maintained HMC / Ammonia / maximum 0.27 g path. Current Canonn independently reports High Metal Content with Ammonia representing 54 percent of its Metallicum population, No Volcanism and No Galactic Arm Preference. Current BioScan's Ammonia branch uses an empirical 0.04-0.276 g envelope, 152-176 K, maximum pressure 0.01 and no volcanism; those numeric and volcanism refinements are not promoted. Current Canonn reports an aggregate observed maximum near 0.28 g. BioScan also contains Methane and Water branches; Methane is explicitly marked Only two samples. The older historical Canonn-also-Water audit statement is superseded by the current species-level Canonn retrieval, which lists only Ammonia and Carbon Dioxide. The sealed Commander Warehouse pass searched 105 Frontier journals and found zero Metallicum exact body keys. Coverage remains Partial."
                    },

                    new ExobiologyOccurrenceConditionSet
                    {
                        // Maintained DSN path:
                        //
                        //     High Metal Content
                        //         +
                        //     thin Carbon Dioxide atmosphere
                        //         +
                        //     mean temperature inferior to 195 K
                        //         +
                        //     maximum gravity 0.27 g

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

                        SurfaceTemperatureK =
                            new ExobiologyNumericConstraint(
                                Maximum:
                                    195.0,
                                MaximumInclusive:
                                    false),

                        SurfaceGravityG =
                            new ExobiologyNumericConstraint(
                                Maximum:
                                    0.27,
                                MaximumInclusive:
                                    true),

                        ProvenanceSource =
                            "Deep Space Network + Canonn Research + EDMC-BioScan",

                        ProvenanceVersionOrDate =
                            "focused current-source disposition 2026-08-20",

                        ProvenanceNotes =
                            "Deep Space Network supplies the maintained HMC / CarbonDioxide / temperature below 195 K / maximum 0.27 g path. Current Canonn independently reports High Metal Content with Carbon Dioxide representing 46 percent of its Metallicum population, No Volcanism, No Galactic Arm Preference and aggregate observational extrema. Current BioScan's CarbonDioxide branch extends empirically through 197 K and uses a 0.04-0.276 g envelope plus a path-specific pressure refinement; the 197 K extension, 0.276 g maximum, pressure and no-volcanism observations are not promoted over the maintained DSN boundary. Current Canonn's aggregate observed gravity reaches approximately 0.28 g. BioScan also contains Methane and Water branches; neither is promoted. The older historical Canonn-also-Water audit statement is superseded by the current species-level Canonn retrieval, which lists only Ammonia and Carbon Dioxide. The sealed Commander Warehouse pass searched 105 Frontier journals and found zero Metallicum exact body keys. Coverage remains Partial."
                    }
                }),
        new ExobiologyOccurrenceRule(
            SpeciesId:
                "$Codex_Ent_Shrubs_04",
            SpeciesName:
                "Frutexa Flammasis",
            Genus:
                ExobiologyGenus.Frutexa,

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
                "focused current-source disposition 2026-08-20",
            Confidence:
                ExobiologyOccurrenceConfidence.SpecialistReference,
            Coverage:
                ExobiologyOccurrenceCoverage.Partial,
            Notes:
                "Conservative specialist Frutexa Flammasis Partial Knowledge. ARGUS represents Rocky / Ammonia / maximum-0.27-g support in the defended Scutum-Centaurus-family regional set including Odin's Hold and Galactic Centre. Observed temperature, pressure, volcanism, minimum gravity and BioScan's 0.276-g extension remain provenance rather than universal occurrence law.",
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

                        SurfaceGravityG =
                            new ExobiologyNumericConstraint(
                                Maximum:
                                    0.27,
                                MaximumInclusive:
                                    true),

                        GalacticRegionIds =
                            new[]
                            {
                                1,
                                4,
                                9,
                                26
                            },

                        ProvenanceSource =
                            "Deep Space Network + Canonn Research + EDMC-BioScan",

                        ProvenanceVersionOrDate =
                            "focused current-source disposition 2026-08-20",

                        ProvenanceNotes =
                            "Deep Space Network supplies the maintained Rocky / Ammonia / maximum 0.27 g baseline. Current Canonn independently reports Rocky / Ammonia, an observed 0.04-0.27 g population, 152.15-176.66 K, pressure approximately 0.000986951-0.013386672 atm, Insignificant volcanism, and Scutum-Centaurus preference including Odin's Hold and Galactic Centre. Current BioScan carries Rocky / Ammonia, an empirical 0.04-0.276 g envelope, 152-177 K, maximum pressure 0.0135 and scutum-centaurus. ARGUS promotes the maintained inclusive 0.27 g maximum and defended positive region IDs 1, 4, 9 and 26. Minimum gravity, BioScan 0.276 g, temperature, pressure and volcanism remain provenance only. The sealed Commander Warehouse pass searched 105 Frontier journals and found zero Flammasis exact body keys. Coverage remains Partial."
                    }
                }),
        new ExobiologyOccurrenceRule(
            SpeciesId:
                "$Codex_Ent_Shrubs_05",
            SpeciesName:
                "Frutexa Fera",
            Genus:
                ExobiologyGenus.Frutexa,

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
                "focused current-source disposition 2026-08-20",
            Confidence:
                ExobiologyOccurrenceConfidence.SpecialistReference,
            Coverage:
                ExobiologyOccurrenceCoverage.Partial,
            Notes:
                "Conservative specialist Frutexa Fera Partial Knowledge. ARGUS represents Rocky / CarbonDioxide / below-195-K / maximum-0.27-g support in the defended Outer Arm regional set including Empyrean Straits and Galactic Centre. Wider empirical temperature and gravity observations, pressure, volcanism, minimum gravity and stellar variant context remain provenance rather than universal occurrence law.",
            ConditionSets:
                new[]
                {
                    new ExobiologyOccurrenceConditionSet
                    {
                        // Deep Space Network supplies the maintained
                        // species-level environmental baseline:
                        //
                        //     Rocky body
                        //         +
                        //     thin Carbon Dioxide atmosphere
                        //         +
                        //     mean temperature inferior to 195 K
                        //         +
                        //     maximum gravity 0.27 g
                        //
                        // Current Canonn and EDMC-BioScan independently
                        // corroborate Rocky / CarbonDioxide compatibility.
                        //
                        // Canonn supplies the positive Outer Arm relationship,
                        // explicitly including Empyrean Straits and
                        // Galactic Centre.
                        //
                        // ARGUS represents those three canonical positive
                        // region IDs rather than manufacturing an excluded
                        // region rule.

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

                        // DSN states:
                        //
                        //     mean temperature inferior to 195 K
                        //
                        // Therefore 195 K is an exclusive maximum.
                        //
                        // Current Canonn observations extend to approximately
                        // 195.38 K.
                        //
                        // Current EDMC-BioScan extends empirically to 197 K.
                        //
                        // Those observations remain provenance because this
                        // rule is Partial. ARGUS does not average or silently
                        // widen the maintained DSN boundary.

                        SurfaceTemperatureK =
                            new ExobiologyNumericConstraint(
                                Maximum:
                                    195.0,
                                MaximumInclusive:
                                    false),

                        // DSN states maximum gravity 0.27 g.
                        //
                        // The maintained wording is a maximum rather than
                        // "below", therefore ARGUS represents 0.27 g
                        // inclusively.
                        //
                        // Current EDMC-BioScan extends empirically to
                        // approximately 0.276 g.
                        //
                        // That extension and the empirical 0.04-g minimum are
                        // not promoted into universal production law.

                        SurfaceGravityG =
                            new ExobiologyNumericConstraint(
                                Maximum:
                                    0.27,
                                MaximumInclusive:
                                    true),

                        GalacticRegionIds =
                            new[]
                            {
                                1,
                                2,
                                27
                            },

                        // Canonical positive regions:
                        //
                        //     1  Galactic Centre
                        //     2  Empyrean Straits
                        //     27 Outer Arm
                        //
                        // No ExcludedGalacticRegionIds.
                        //
                        // No SurfacePressurePa.
                        //
                        // No mandatory VolcanismRequirement.
                        //
                        // No stellar occurrence condition.
                        //
                        // Parent-star class remains colour-variant context,
                        // not species occurrence eligibility.

                        ProvenanceSource =
                            "Deep Space Network + Canonn Research + EDMC-BioScan",

                        ProvenanceVersionOrDate =
                            "focused current-source disposition 2026-08-20",

                        ProvenanceNotes =
                            "Deep Space Network supplies the maintained Rocky / CarbonDioxide / temperature below 195 K / maximum 0.27 g Frutexa Fera baseline. Current Canonn independently reports Rocky / Carbon Dioxide, an empirical 146.00-195.38 K population, approximately 0.04-0.24 g observations, empirical pressure observations, Insignificant volcanism and an Outer Arm preference including Empyrean Straits and Galactic Centre. Current EDMC-BioScan represents Rocky / CarbonDioxide with an empirical 146-197 K envelope, approximately 0.04-0.276 g gravity range, empirical pressure minimum and no-volcanism observation in its outer regional family. ARGUS promotes only the maintained exclusive 195 K maximum, inclusive 0.27 g maximum and defended positive canonical region IDs 1, 2 and 27. Minimum gravity, the 195.38/197 K empirical extensions, BioScan 0.276 g maximum, pressure and volcanism are retained as provenance rather than promoted universal law. The focused Commander Warehouse pass searched 105 Frontier journals and found zero Fera raw hits, CodexEntry anchors or exact body keys, so FieldCorroborated confidence is not earned. Coverage remains Partial."
                    }
                })
    };


    public static IReadOnlyList<ExobiologyOccurrenceRule> All { get; } =
        Array.AsReadOnly(
            Rules);
}
