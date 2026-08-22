namespace Argus.Core;

/// <summary>
/// ARGUS-owned Clypeus specialist occurrence Knowledge.
///
/// CODEX-04 begins Clypeus production with the conservative
/// Clypeus Lacrimam paths approved from current specialist evidence.
///
/// This is predictive specialist Knowledge.
///
/// It is not Frontier evidence that Clypeus Lacrimam is present on
/// the current body.
///
/// Coverage remains Partial.
///
/// A failed represented path does not prove biological impossibility.
/// </summary>
internal static class ClypeusOccurrenceRules
{
    private static readonly ExobiologyOccurrenceRule[] Rules =
    {
        new ExobiologyOccurrenceRule(
            SpeciesId:
                "$Codex_Ent_Clypeus_01",
            SpeciesName:
                "Clypeus Lacrimam",
            Genus:
                ExobiologyGenus.Clypeus,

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
                "current Clypeus sources reconciled 2026-08-21",
            Confidence:
                ExobiologyOccurrenceConfidence.SpecialistReference,
            Coverage:
                ExobiologyOccurrenceCoverage.Partial,
            Notes:
                "Conservative specialist Clypeus Lacrimam Partial Knowledge. ARGUS represents separate Rocky / CarbonDioxide and Rocky / Water paths using the maintained greater-than-190-K Deep Space Network temperature boundary and inclusive 0.27-g maximum. Empirical 190.00-K observations, BioScan 0.276-g extensions, pressure, minimum gravity and volcanism refinements remain provenance rather than promoted universal occurrence law.",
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
                                "Rocky body"
                            },

                        SurfaceTemperatureK =
                            new ExobiologyNumericConstraint(
                                Minimum:
                                    190.0,
                                MinimumInclusive:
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
                            "current Clypeus sources reconciled 2026-08-21",

                        ProvenanceNotes =
                            "Deep Space Network supplies the maintained Clypeus Lacrimam Rocky / Carbon Dioxide-or-Water / temperature superior to 190 K / maximum 0.27 g baseline. Current Canonn reports a Rocky Lacrimam population containing observations displayed at 190.00 K and genus-level gravity wording below 0.28 g. Current EDMC-BioScan represents the CarbonDioxide path with minimum temperature 190 K, empirical minimum gravity 0.04 g, maximum gravity 0.276 g, empirical pressure and no-volcanism refinements. ARGUS retains the maintained exclusive >190-K boundary and inclusive 0.27-g maximum rather than averaging those sources. The focused Commander Warehouse pass searched 105 Frontier journals and found zero Clypeus hits or exact body keys, so FieldCorroborated confidence is not earned. Coverage remains Partial. Water-path disagreement is preserved separately."
                    },

                    new ExobiologyOccurrenceConditionSet
                    {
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

                        SurfaceTemperatureK =
                            new ExobiologyNumericConstraint(
                                Minimum:
                                    190.0,
                                MinimumInclusive:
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
                            "current Clypeus sources reconciled 2026-08-21",

                        ProvenanceNotes =
                            "Deep Space Network presents Water together with Carbon Dioxide beneath the maintained temperature-superior-to-190-K and maximum-0.27-g Lacrimam baseline. Current Canonn independently reports Rocky / Water Lacrimam observations including values displayed at 190.00 K. Current EDMC-BioScan represents Water paths with empirical minimum gravity 0.04 g and maximum gravity 0.276 g but does not apply its CarbonDioxide minimum-temperature rule to Water, and it distinguishes no-volcanism and Water-volcanism empirical paths. ARGUS preserves that disagreement rather than flattening it: the represented Partial Water path retains the maintained DSN >190-K boundary and inclusive 0.27-g maximum while pressure, volcanism, minimum gravity and the empirical 0.276-g extension remain provenance. The focused Commander Warehouse pass searched 105 Frontier journals and found zero Clypeus hits or exact body keys, so FieldCorroborated confidence is not earned. Coverage remains Partial."
                    }
                }),

        new ExobiologyOccurrenceRule(
            SpeciesId:
                "$Codex_Ent_Clypeus_02",
            SpeciesName:
                "Clypeus Margaritus",
            Genus:
                ExobiologyGenus.Clypeus,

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
                "Deep Space Network + Canonn Research + EDMC-BioScan",
            SourceVersionOrDate:
                "focused current-source reconciliation 2026-08-22",
            Confidence:
                ExobiologyOccurrenceConfidence.SpecialistReference,
            Coverage:
                ExobiologyOccurrenceCoverage.Partial,
            Notes:
                "Conservative specialist Clypeus Margaritus Partial Knowledge. ARGUS represents exactly two High Metal Content paths: Carbon Dioxide and Water, both above 190 K with an inclusive maximum of 0.27 g. Empirical 0.04-g minimum gravity, 0.276-g maximum gravity, 197-K maximum temperature, pressure and no-volcanism refinements are preserved as provenance rather than promoted universal occurrence law. CarbonDioxideRich, WaterRich, Rocky bodies, region and stellar context are not promoted. The focused Commander Warehouse pass searched 105 Frontier journals and found zero Margaritus hits, so FieldCorroborated is not earned.",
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
                                "High metal content body"
                            },

                        SurfaceTemperatureK =
                            new ExobiologyNumericConstraint(
                                Minimum:
                                    190.0,
                                MinimumInclusive:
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
                            "focused current-source reconciliation 2026-08-22",

                        ProvenanceNotes =
                            "Maintained Deep Space Network Clypeus evidence supplies the greater-than-190-K and maximum-0.27-g baseline. Current Canonn and current EDMC-BioScan independently support High Metal Content for Margaritus with Carbon Dioxide. EDMC-BioScan models a 190.00-197-K empirical CarbonDioxide path with approximately 0.04-0.276 g plus pressure and no-volcanism refinements. ARGUS retains the maintained exclusive greater-than-190-K boundary and inclusive 0.27-g maximum rather than promoting 197 K, 0.04 g, 0.276 g, pressure or volcanism into universal law. The focused Commander Warehouse searched 105 Frontier journals and found zero Margaritus hits. Coverage remains Partial."
                    },

                    new ExobiologyOccurrenceConditionSet
                    {
                        AtmosphereTypes =
                            new[]
                            {
                                "Water"
                            },

                        PlanetClasses =
                            new[]
                            {
                                "High metal content body"
                            },

                        SurfaceTemperatureK =
                            new ExobiologyNumericConstraint(
                                Minimum:
                                    190.0,
                                MinimumInclusive:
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
                            "focused current-source reconciliation 2026-08-22",

                        ProvenanceNotes =
                            "Maintained Deep Space Network Clypeus evidence carries Water beside Carbon Dioxide in the represented greater-than-190-K and maximum-0.27-g baseline. Current Canonn and EDMC-BioScan support High Metal Content / Water Margaritus evidence, while the maintained empirical model adds approximately 0.04-0.276-g and no-volcanism refinements. ARGUS does not promote the 0.04-g minimum, 0.276-g empirical maximum, pressure, mandatory volcanism, WaterRich, Rocky body or stellar context. The focused Commander Warehouse searched 105 Frontier journals and found zero Margaritus hits. Coverage remains Partial."
                    }
                })
    };


    public static IReadOnlyList<ExobiologyOccurrenceRule> All { get; } =
        Array.AsReadOnly(
            Rules);
}
