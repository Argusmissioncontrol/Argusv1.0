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
                })
    };


    public static IReadOnlyList<ExobiologyOccurrenceRule> All { get; } =
        Array.AsReadOnly(
            Rules);
}
