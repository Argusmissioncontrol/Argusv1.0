namespace Argus.Core;


/// <summary>
/// ARGUS-owned Recepta specialist occurrence Knowledge.
///
/// All three original Recepta species now have conservative represented
/// Partial paths.
///
/// Recepta Deltahedronix explicitly preserves the known game/Codex
/// primary-atmosphere discrepancy.
///
/// Species-count completeness does not make Recepta occurrence Knowledge
/// exhaustive.
///
/// Coverage remains Partial.
/// </summary>
internal static class ReceptaOccurrenceRules
{
    private static readonly ExobiologyOccurrenceRule[] Rules =
    {
        new ExobiologyOccurrenceRule(
            SpeciesId:
                "$Codex_Ent_Recepta_01",
            SpeciesName:
                "Recepta Umbrux",
            Genus:
                ExobiologyGenus.Recepta,

            // Explicit ConditionSets own matching for this shelf.
            //
            // Legacy flat fields remain intentionally empty.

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
                "Conservative specialist Recepta Umbrux Partial Knowledge. ARGUS represents only the defended Sulphur-Dioxide / Rocky-HMC-Icy-Rocky-Ice / inclusive maximum-0.27-g baseline. Minimum gravity, temperature, pressure, atmospheric-composition thresholds, Carbon-Dioxide and Oxygen primary-atmosphere branches, volcanism, region and variant relationships remain outside represented production law. Coverage remains Partial.",
            ConditionSets:
                new[]
                {
                    new ExobiologyOccurrenceConditionSet
                    {
                        AtmosphereTypes =
                            new[]
                            {
                                "SulphurDioxide"
                            },

                        PlanetClasses =
                            new[]
                            {
                                "Rocky body",
                                "High metal content body",
                                "Icy body",
                                "Rocky ice body"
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
                            "ARGUS represents only the conservative Sulphur-Dioxide primary-atmosphere baseline across Rocky, High Metal Content, Icy and Rocky-Ice bodies with an inclusive maximum gravity of 0.27 g. Empirical minimum gravity, temperature, pressure and composition thresholds plus Carbon-Dioxide and Oxygen primary-atmosphere branches are not promoted into universal occurrence law. Volcanism, region and variant relationships are also unrepresented. Coverage remains Partial."
                    }
                }),

        new ExobiologyOccurrenceRule(
            SpeciesId:
                "$Codex_Ent_Recepta_03",
            SpeciesName:
                "Recepta Conditivus",
            Genus:
                ExobiologyGenus.Recepta,

            // Explicit ConditionSets own matching for this shelf.
            //
            // Legacy flat fields remain intentionally empty.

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
                "Conservative specialist Recepta Conditivus Partial Knowledge. ARGUS represents only the defended Sulphur-Dioxide / Icy-Rocky-Ice / exclusive-under-0.27-g baseline. Minimum gravity, temperature, pressure, atmospheric-composition thresholds, Carbon-Dioxide and Oxygen primary-atmosphere branches, Rocky bodies, volcanism, region and stellar or variant relationships remain outside represented production law. Commander Warehouse reconciliation searched 105 Frontier journals and found zero Conditivus matches, so FieldCorroborated is not earned. Coverage remains Partial.",
            ConditionSets:
                new[]
                {
                    new ExobiologyOccurrenceConditionSet
                    {
                        AtmosphereTypes =
                            new[]
                            {
                                "SulphurDioxide"
                            },

                        PlanetClasses =
                            new[]
                            {
                                "Icy body",
                                "Rocky ice body"
                            },

                        SurfaceGravityG =
                            new ExobiologyNumericConstraint(
                                Maximum:
                                    0.27,
                                MaximumInclusive:
                                    false),

                        ProvenanceSource =
                            "Deep Space Network + Canonn Research + EDMC-BioScan",

                        ProvenanceVersionOrDate =
                            "focused current-source reconciliation 2026-08-22",

                        ProvenanceNotes =
                            "ARGUS represents only the conservative Sulphur-Dioxide primary-atmosphere path for Icy and Rocky-Ice bodies with gravity strictly below 0.27 g. Minimum gravity, temperature, pressure, atmospheric-composition thresholds, Carbon-Dioxide and Oxygen primary-atmosphere branches, Rocky bodies, volcanism, region and stellar or variant relationships are not promoted into universal occurrence law. Commander Warehouse reconciliation searched 105 Frontier journals and found zero Conditivus matches. Coverage remains Partial."
                    }
                }),

new ExobiologyOccurrenceRule(
            SpeciesId:
                "$Codex_Ent_Recepta_02",
            SpeciesName:
                "Recepta Deltahedronix",
            Genus:
                ExobiologyGenus.Recepta,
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
                "current source reconciliation 2026-08-22",
            Confidence:
                ExobiologyOccurrenceConfidence.SpecialistReference,
            Coverage:
                ExobiologyOccurrenceCoverage.Partial,
            Notes:
                "Conservative Codex/DSN Recepta Deltahedronix Partial Knowledge. ARGUS represents only the SulphurDioxide, Rocky-or-High-Metal-Content, inclusive maximum-0.27-g baseline. Known CarbonDioxide game observations are explicitly preserved as a game/Codex discrepancy rather than promoted into intended primary-atmosphere law. Empirical composition, temperature, pressure, volcanism, Icy-body and Water-path refinements remain unpromoted. Partial misses remain Indeterminate.",
            ConditionSets:
                new[]
                {
                    new ExobiologyOccurrenceConditionSet
                    {
                        AtmosphereTypes =
                            new[]
                            {
                                "SulphurDioxide"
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
                            "current source reconciliation 2026-08-22",

                        ProvenanceNotes =
                            "Deep Space Network and Codex semantics support SulphurDioxide on Rocky / High Metal Content bodies with maximum gravity 0.27 g. Canonn records CarbonDioxide occurrence as bugged and BioScan models additional empirical composition paths. ARGUS therefore represents only the Codex/DSN baseline and does not redefine primary-atmosphere truth from the discrepancy. Coverage remains Partial."
                    }
                })
    };


    public static IReadOnlyList<ExobiologyOccurrenceRule> All { get; } =
        Array.AsReadOnly(
            Rules);
}