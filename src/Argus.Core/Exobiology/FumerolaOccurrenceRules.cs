namespace Argus.Core;


/// <summary>
/// ARGUS-owned Fumerola specialist occurrence Knowledge.
///
/// All four original Fumerola species now have conservative represented
/// Partial paths.
///
/// Fumerola Extremus remains epistemically disputed even though one
/// source-attributed baseline is represented.
///
/// Species-count completeness does not make Fumerola occurrence Knowledge
/// exhaustive.
///
/// Coverage remains Partial.
/// </summary>
internal static class FumerolaOccurrenceRules
{
    private static readonly ExobiologyOccurrenceRule[] Rules =
    {
        new ExobiologyOccurrenceRule(
            SpeciesId:
                "$Codex_Ent_Fumerolas_03",
            SpeciesName:
                "Fumerola Nitris",
            Genus:
                ExobiologyGenus.Fumerola,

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
                "focused current-source reconciliation 2026-08-21",
            Confidence:
                ExobiologyOccurrenceConfidence.SpecialistReference,
            Coverage:
                ExobiologyOccurrenceCoverage.Partial,
            Notes:
                "Conservative specialist Fumerola Nitris Partial Knowledge. ARGUS represents only the defended Nitrogen-atmosphere / Icy-body / nitrogen-or-ammonia-volcanism / inclusive maximum-0.27-g path. Rocky-Ice, Rocky, other atmosphere families, minimum gravity, temperature, pressure, region, material and site-local fumarole placement remain outside represented production law. Commander Warehouse searched 105 Frontier journals and found zero Nitris evidence, so FieldCorroborated is not earned.",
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
                                "Icy body"
                            },

                        SurfaceGravityG =
                            new ExobiologyNumericConstraint(
                                Maximum:
                                    0.27,
                                MaximumInclusive:
                                    true),

                        VolcanismRequirement =
                            ExobiologyVolcanismRequirement.ContainsAny,

                        VolcanismContainsAny =
                            new[]
                            {
                                "nitrogen",
                                "ammonia"
                            },

                        ProvenanceSource =
                            "Deep Space Network + Canonn Research + EDMC-BioScan",

                        ProvenanceVersionOrDate =
                            "focused current-source reconciliation 2026-08-21",

                        ProvenanceNotes =
                            "ARGUS represents only the conservative shared Nitrogen-atmosphere / Icy-body / nitrogen-or-ammonia-volcanism / inclusive maximum-0.27-g path. Rocky-Ice and Rocky breadth, Neon and other atmosphere families, empirical minimum gravity, empirical temperature and pressure ranges, region, material and site-local placement are not promoted into universal occurrence law. Commander Warehouse searched 105 Frontier journals and found zero Nitris evidence. Coverage remains Partial."
                    }
                }),

new ExobiologyOccurrenceRule(
            SpeciesId:
                "$Codex_Ent_Fumerolas_04",
            SpeciesName:
                "Fumerola Aquatis",
            Genus:
                ExobiologyGenus.Fumerola,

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
                "Conservative specialist Fumerola Aquatis Partial Knowledge. ARGUS represents the already-earned non-Helium atmosphere relationship with the defended Deep Space Network Icy-or-Rocky-Ice / water-volcanism / inclusive maximum-0.27-g core. Current Canonn and BioScan contain broader Rocky and path-specific empirical observations; those body, temperature, pressure and minimum-gravity refinements are not promoted. Region, material and site-local placement remain unrepresented. Commander Warehouse searched 105 Frontier journals and found zero Aquatis evidence, so FieldCorroborated is not earned.",
            ConditionSets:
                new[]
                {
                    new ExobiologyOccurrenceConditionSet
                    {
                        ExcludedAtmosphereTypes =
                            new[]
                            {
                                "Helium"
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
                                    true),

                        VolcanismRequirement =
                            ExobiologyVolcanismRequirement.ContainsAny,

                        VolcanismContainsAny =
                            new[]
                            {
                                "water"
                            },

                        ProvenanceSource =
                            "Deep Space Network + Canonn Research + EDMC-BioScan",

                        ProvenanceVersionOrDate =
                            "focused current-source reconciliation 2026-08-22",

                        ProvenanceNotes =
                            "ARGUS uses the already-earned excluded-Helium condition together with the Deep Space Network Icy / Rocky-Ice, water-volcanism and maximum-0.27-g core. Current Canonn and BioScan Rocky body breadth and empirical temperature, pressure and minimum-gravity refinements are not promoted. Commander Warehouse searched 105 Frontier journals and found zero Aquatis matches."
                    }
                }),

new ExobiologyOccurrenceRule(
            SpeciesId:
                "$Codex_Ent_Fumerolas_01",
            SpeciesName:
                "Fumerola Carbosis",
            Genus:
                ExobiologyGenus.Fumerola,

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
                "Conservative specialist Fumerola Carbosis Partial Knowledge. ARGUS represents the already-earned non-Helium atmosphere relationship with the defended Deep Space Network Icy-or-Rocky-Ice / carbon-dioxide-or-methane-volcanism / inclusive maximum-0.27-g core. Current Canonn and BioScan body/path breadth and empirical temperature, pressure and minimum-gravity refinements remain provenance rather than universal occurrence law. Region, material and site-local placement remain unrepresented. Commander Warehouse searched 105 Frontier journals and found zero Carbosis evidence, so FieldCorroborated is not earned.",
            ConditionSets:
                new[]
                {
                    new ExobiologyOccurrenceConditionSet
                    {
                        ExcludedAtmosphereTypes =
                            new[]
                            {
                                "Helium"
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
                                    true),

                        VolcanismRequirement =
                            ExobiologyVolcanismRequirement.ContainsAny,

                        VolcanismContainsAny =
                            new[]
                            {
                                "carbon dioxide",
                                "methane"
                            },

                        ProvenanceSource =
                            "Deep Space Network + Canonn Research + EDMC-BioScan",

                        ProvenanceVersionOrDate =
                            "focused current-source reconciliation 2026-08-22",

                        ProvenanceNotes =
                            "ARGUS uses the already-earned excluded-Helium condition together with the Deep Space Network Icy / Rocky-Ice, carbon-dioxide-or-methane volcanism and maximum-0.27-g core. Source-specific body-class breadth and empirical temperature, pressure and minimum-gravity refinements are not promoted. Commander Warehouse searched 105 Frontier journals and found zero Carbosis matches."
                    }
                }),

new ExobiologyOccurrenceRule(
            SpeciesId:
                "$Codex_Ent_Fumerolas_02",
            SpeciesName:
                "Fumerola Extremus",
            Genus:
                ExobiologyGenus.Fumerola,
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
                "Conservative source-attributed Fumerola Extremus Partial Knowledge. ARGUS represents the defended non-Helium, Rocky-or-High-Metal-Content, silicate/iron/metallic/rocky-volcanism, inclusive maximum-0.27-g path. Canonn ammonia/nitrogen-magma wording conflicts with the DSN and BioScan volcanic family and remains explicit unpromoted evidence. Temperature, pressure, minimum gravity, region and site-local placement remain outside represented production law.",
            ConditionSets:
                new[]
                {
                    new ExobiologyOccurrenceConditionSet
                    {
                        ExcludedAtmosphereTypes =
                            new[]
                            {
                                "Helium"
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

                        VolcanismRequirement =
                            ExobiologyVolcanismRequirement.ContainsAny,

                        VolcanismContainsAny =
                            new[]
                            {
                                "silicate",
                                "iron",
                                "metallic",
                                "rocky"
                            },

                        ProvenanceSource =
                            "Deep Space Network + Canonn Research + EDMC-BioScan",

                        ProvenanceVersionOrDate =
                            "current source reconciliation 2026-08-22",

                        ProvenanceNotes =
                            "Deep Space Network supplies the Rocky / High Metal Content, Silicate / Iron / Rocky volcanic family and maximum-0.27-g baseline. EDMC-BioScan supports the same broad volcanic direction. Existing Fumerola non-Helium semantics are retained. Canonn's conflicting ammonia/nitrogen-magma wording is deliberately not merged into this represented path. Coverage remains Partial."
                    }
                })
    };


    public static IReadOnlyList<ExobiologyOccurrenceRule> All { get; } =
        Array.AsReadOnly(
            Rules);
}