namespace Argus.Core;

/// <summary>
/// ARGUS-owned Aleoida specialist occurrence Knowledge.
///
/// CODEX-04 begins population of the previously absent Aleoida occurrence
/// field with conservative, provenance-backed species paths.
///
/// This is predictive specialist Knowledge.
///
/// It is not Frontier evidence that Arcus is present on the current body.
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
                })
    };


    public static IReadOnlyList<ExobiologyOccurrenceRule> All { get; } =
        Array.AsReadOnly(
            Rules);
}