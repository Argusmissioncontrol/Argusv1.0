namespace Argus.Core;

/// <summary>
/// ARGUS-owned Aleoida specialist occurrence Knowledge.
///
/// CODEX-04 begins population of the previously absent Aleoida occurrence
/// field with one conservative, provenance-backed Arcus path.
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
                })
    };


    public static IReadOnlyList<ExobiologyOccurrenceRule> All { get; } =
        Array.AsReadOnly(
            Rules);
}