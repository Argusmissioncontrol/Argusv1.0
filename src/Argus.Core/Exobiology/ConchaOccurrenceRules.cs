namespace Argus.Core;

/// <summary>
/// ARGUS-owned Concha specialist occurrence Knowledge.
///
/// CODEX-04 currently represents conservative Partial paths for:
/// - Concha Biconcavis;
/// - Concha Renibus;
/// - Concha Labiata.
///
/// Concha Aureolas remains deliberately absent because its current specialist
/// atmosphere evidence is internally contradictory.
///
/// Predictive specialist Knowledge is not Frontier presence confirmation.
///
/// Coverage remains Partial.
/// </summary>
internal static class ConchaOccurrenceRules
{
    private static readonly ExobiologyOccurrenceRule[] Rules =
    {
        new ExobiologyOccurrenceRule(
            SpeciesId:
                "$Codex_Ent_Conchas_04",
            SpeciesName:
                "Concha Biconcavis",
            Genus:
                ExobiologyGenus.Concha,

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
                "current Concha Biconcavis sources reconciled 2026-08-21",
            Confidence:
                ExobiologyOccurrenceConfidence.SpecialistReference,
            Coverage:
                ExobiologyOccurrenceCoverage.Partial,
            Notes:
                "Conservative specialist Concha Biconcavis Partial Knowledge. ARGUS represents Nitrogen / Rocky-or-High-Metal-Content / inclusive maximum-0.27-g support. Temperature, minimum gravity, pressure, volcanism, region, stellar occurrence and material occurrence remain outside represented production law. Commander Warehouse searched 105 journals and found zero Biconcavis evidence, so FieldCorroborated is not earned.",
            ConditionSets:
                new[]
                {
                    new ExobiologyOccurrenceConditionSet
                    {
                        AtmosphereTypes =
                            new[]
                            {
                                "Nitrogen"
                            },

                        PlanetClasses =
                            new[]
                            {
                                "Rocky body",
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
                            "current Concha Biconcavis sources reconciled 2026-08-21",

                        ProvenanceNotes =
                            "ARGUS represents only the approved Nitrogen / Rocky-or-High-Metal-Content / inclusive maximum-0.27-g path. The observed 42-52 K population, minimum gravity, pressure, volcanism, region, stellar occurrence and material occurrence are not promoted into universal occurrence law. Coverage remains Partial."
                    }
                }),

new ExobiologyOccurrenceRule(
            SpeciesId:
                "$Codex_Ent_Conchas_01",
            SpeciesName:
                "Concha Renibus",
            Genus:
                ExobiologyGenus.Concha,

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
                "Conservative specialist Concha Renibus Partial Knowledge. ARGUS represents Carbon-Dioxide / Rocky-or-High-Metal-Content / 180-195-K / inclusive maximum-0.27-g support plus a Water / Rocky-or-High-Metal-Content / inclusive maximum-0.27-g path. Deep Space Network genus-summary rich-atmosphere wording is broader than its species-specific Renibus wording, so CarbonDioxideRich and WaterRich are not promoted. Additional Ammonia/Methane empirical branches, minimum gravity, pressure, volcanism, region and variant-material relationships remain outside represented production law. Commander Warehouse searched 105 Frontier journals and found zero Renibus evidence, so FieldCorroborated is not earned.",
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
                                MinimumInclusive:
                                    true,
                                Maximum:
                                    195.0,
                                MaximumInclusive:
                                    true),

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
                            "Deep Space Network supplies the Carbon-Dioxide 180-195 K and maximum-0.27-g core. Current Canonn and BioScan corroborate Rocky / High Metal Content occurrence. DSN genus-summary rich-atmosphere wording is not promoted over the narrower species-specific wording. Empirical minimum gravity, pressure, volcanism and additional atmosphere branches are not promoted. Commander Warehouse searched 105 Frontier journals and found zero Renibus matches."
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
                                "Rocky body",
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
                            "focused current-source reconciliation 2026-08-22",

                        ProvenanceNotes =
                            "Deep Space Network supplies the Water and maximum-0.27-g core. Current Canonn and BioScan corroborate Rocky / High Metal Content occurrence. No temperature requirement is promoted for the Water path. DSN genus-summary WaterRich wording is not promoted over the narrower species-specific wording. Empirical minimum gravity, pressure and volcanism refinements are not promoted. Commander Warehouse searched 105 Frontier journals and found zero Renibus matches."
                    }
                }),

new ExobiologyOccurrenceRule(
            SpeciesId:
                "$Codex_Ent_Conchas_03",
            SpeciesName:
                "Concha Labiata",
            Genus:
                ExobiologyGenus.Concha,
            AtmosphereTypes:
                Array.Empty<string>(),
            PlanetClasses:
                Array.Empty<string>(),
            MinimumSurfaceTemperatureExclusiveK:
                null,
            MaximumSurfaceGravityG:
                null,
            Source:
                "Deep Space Network + EDMC-BioScan",
            SourceVersionOrDate:
                "current source reconciliation 2026-08-22",
            Confidence:
                ExobiologyOccurrenceConfidence.SpecialistReference,
            Coverage:
                ExobiologyOccurrenceCoverage.Partial,
            Notes:
                "Conservative source-attributed Concha Labiata Partial Knowledge. ARGUS represents CarbonDioxide on Rocky or High Metal Content bodies below 190 K with inclusive maximum gravity 0.27 g. BioScan's broader temperature population, CarbonDioxideRich, pressure, mandatory no-volcanism and other refinements remain unpromoted. Commander Frontier journals contain confirmed Labiata ScanOrganic evidence, but this rule is not upgraded to FieldCorroborated because those observations have not yet been joined to the represented environmental path.",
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
                                Maximum:
                                    190.0,
                                MaximumInclusive:
                                    false),

                        SurfaceGravityG =
                            new ExobiologyNumericConstraint(
                                Maximum:
                                    0.27,
                                MaximumInclusive:
                                    true),

                        ProvenanceSource =
                            "Deep Space Network + EDMC-BioScan",

                        ProvenanceVersionOrDate =
                            "current source reconciliation 2026-08-22",

                        ProvenanceNotes =
                            "Deep Space Network supplies the CarbonDioxide, below-190-K and maximum-0.27-g core. EDMC-BioScan supplies conservative Rocky / High Metal Content support but carries a broader empirical temperature envelope. ARGUS keeps the DSN temperature boundary rather than averaging sources. CarbonDioxideRich, pressure and mandatory no-volcanism are not promoted. Commander observations exist but environmental-path corroboration is not yet proven."
                    }
                })
    };


    public static IReadOnlyList<ExobiologyOccurrenceRule> All { get; } =
        Array.AsReadOnly(
            Rules);
}