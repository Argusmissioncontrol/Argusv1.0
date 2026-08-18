namespace Argus.Core;

/// <summary>
/// Initial ARGUS-owned Bacterium specialist occurrence Knowledge.
///
/// This file intentionally contains conservative source-supported occurrence
/// paths rather than a copied third-party prediction engine.
///
/// All records remain Partial.
///
/// Therefore:
///
/// - a matching rule may support a species candidate;
/// - a failed rule does not prove the species impossible;
/// - the Bacterium genus is not yet eligible for a bounded value range;
/// - Frontier DSS genus evidence always outranks these predictions.
///
/// Richer empirical temperature, gravity, pressure and body-class refinements
/// may be added later when ARGUS can defend their provenance and completeness.
/// </summary>
internal static class BacteriumOccurrenceRules
{
    private static readonly IReadOnlyList<string>
        KnownThinAtmosphereTypes =
            Array.AsReadOnly(
                new[]
                {
                    "Ammonia",
                    "Argon",
                    "ArgonRich",
                    "CarbonDioxide",
                    "CarbonDioxideRich",
                    "Helium",
                    "Methane",
                    "MethaneRich",
                    "Neon",
                    "NeonRich",
                    "Nitrogen",
                    "Oxygen",
                    "SulphurDioxide",
                    "Water",
                    "WaterRich"
                });


    private static readonly ExobiologyOccurrenceRule[] Rules =
    {
        AtmosphereRule(
            "$Codex_Ent_Bacterial_01",
            "Bacterium Aurasus",
            "CarbonDioxide",
            "CarbonDioxideRich"),

        AtmosphereRule(
            "$Codex_Ent_Bacterial_02",
            "Bacterium Nebulus",
            "Helium"),

        Rule(
            "$Codex_Ent_Bacterial_03",
            "Bacterium Scopulum",
            ExobiologyOccurrenceConfidence.SpecialistReference,
            new ExobiologyOccurrenceConditionSet
            {
                AtmosphereTypes =
                    new[]
                    {
                        "Neon",
                        "NeonRich"
                    },

                VolcanismRequirement =
                    ExobiologyVolcanismRequirement.ContainsAny,

                VolcanismContainsAny =
                    new[]
                    {
                        "carbon",
                        "methane"
                    }
            },

            // CODEX-03:
            //
            // BioScan v2.9.1 represents an Argon Scopulum path on
            // Icy / Rocky-Ice bodies with carbon-dioxide or methane
            // volcanism.
            //
            // Current Canonn population research independently reports
            // Argon occurrence, the same body family and the same
            // volcanic relationship.
            //
            // Empirical numeric extrema remain unpromoted.

            new ExobiologyOccurrenceConditionSet
            {
                AtmosphereTypes =
                    new[]
                    {
                        "Argon"
                    },

                PlanetClasses =
                    new[]
                    {
                        "Icy body",
                        "Rocky ice body"
                    },

                VolcanismRequirement =
                    ExobiologyVolcanismRequirement.ContainsAny,

                VolcanismContainsAny =
                    new[]
                    {
                        "carbon dioxide",
                        "methane"
                    },

                ProvenanceSource =
                    "EDMC-BioScan + Canonn Research",

                ProvenanceVersionOrDate =
                    "BioScan v2.9.1; Canonn data 30 Sep 3311",

                ProvenanceNotes =
                    "BioScan and Canonn independently support Argon Scopulum on Icy/Rocky-Ice bodies with carbon-dioxide or methane volcanism. Empirical numeric bounds remain unpromoted."
            }),

        AtmosphereRule(
            "$Codex_Ent_Bacterial_04",
            "Bacterium Acies",
            "Neon",
            "NeonRich"),

        AtmosphereRule(
            "$Codex_Ent_Bacterial_05",
            "Bacterium Vesicula",
            "Argon",
            "ArgonRich"),

        Rule(
            "$Codex_Ent_Bacterial_06",
            "Bacterium Alcyoneum",
            ExobiologyOccurrenceConfidence.FieldCorroborated,
            new ExobiologyOccurrenceConditionSet
            {
                AtmosphereTypes =
                    new[]
                    {
                        "Ammonia"
                    },

                // Preserve the already field-exercised Planet-A canary path.
                //
                // Broader body-class support remains a future specialist
                // refinement while this species rule is Partial.

                PlanetClasses =
                    new[]
                    {
                        "Rocky body",
                        "High metal content body"
                    }
            }),

        Rule(
            "$Codex_Ent_Bacterial_07",
            "Bacterium Tela",
            ExobiologyOccurrenceConfidence.SpecialistReference,
            new ExobiologyOccurrenceConditionSet
            {
                // Specialist baseline describes Tela across thin-atmosphere
                // worlds when qualifying volcanism is present.
                //
                // This list is the currently represented thin-atmosphere
                // vocabulary, not a claim that ARGUS owns exhaustive
                // atmosphere taxonomy.

                AtmosphereTypes =
                    KnownThinAtmosphereTypes,

                VolcanismRequirement =
                    ExobiologyVolcanismRequirement.ContainsAny,

                VolcanismContainsAny =
                    new[]
                    {
                        "helium",
                        "iron",
                        "silicate",
                        "ammonia"
                    }
            }),

        AtmosphereRule(
            "$Codex_Ent_Bacterial_08",
            "Bacterium Informem",
            "Nitrogen"),

        AtmosphereRule(
            "$Codex_Ent_Bacterial_09",
            "Bacterium Volu",
            "Oxygen"),

        AtmosphereRule(
            "$Codex_Ent_Bacterial_10",
            "Bacterium Bullaris",
            "Methane",
            "MethaneRich"),

        Rule(
            "$Codex_Ent_Bacterial_11",
            "Bacterium Omentum",
            ExobiologyOccurrenceConfidence.SpecialistReference,
            new ExobiologyOccurrenceConditionSet
            {
                AtmosphereTypes =
                    new[]
                    {
                        "Neon",
                        "NeonRich"
                    },

                VolcanismRequirement =
                    ExobiologyVolcanismRequirement.ContainsAny,

                VolcanismContainsAny =
                    new[]
                    {
                        "nitrogen",
                        "ammonia"
                    }
            },

            // CODEX-03:
            //
            // BioScan v2.9.1 explicitly records Omentum occurrence
            // in Nitrogen atmosphere.
            //
            // Current Canonn Omentum research independently supports
            // the Icy-body and nitrogen/ammonia volcanic relationship.
            //
            // Narrower empirical numeric predictor bounds are not
            // promoted here as universal biological limits.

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

                VolcanismRequirement =
                    ExobiologyVolcanismRequirement.ContainsAny,

                VolcanismContainsAny =
                    new[]
                    {
                        "nitrogen",
                        "ammonia"
                    },

                ProvenanceSource =
                    "EDMC-BioScan + Canonn Research",

                ProvenanceVersionOrDate =
                    "BioScan v2.9.1 / 9673d0b; Canonn data 30 Sep 3311",

                ProvenanceNotes =
                    "BioScan explicitly adds Nitrogen-atmosphere occurrence; Canonn independently corroborates Icy Omentum with nitrogen/ammonia volcanism. Numeric empirical bounds remain unpromoted."
            }),

        AtmosphereRule(
            "$Codex_Ent_Bacterial_12",
            "Bacterium Cerbrus",
            "Water",
            "WaterRich",
            "SulphurDioxide"),

        Rule(
            "$Codex_Ent_Bacterial_13",
            "Bacterium Verrata",
            ExobiologyOccurrenceConfidence.SpecialistReference,
            new ExobiologyOccurrenceConditionSet
            {
                AtmosphereTypes =
                    new[]
                    {
                        "Neon",
                        "NeonRich"
                    },

                VolcanismRequirement =
                    ExobiologyVolcanismRequirement.ContainsAny,

                VolcanismContainsAny =
                    new[]
                    {
                        "water"
                    }
            },

            // CODEX-03:
            //
            // BioScan v2.9.1 represents an Argon Verrata path on
            // Icy / Rocky-Ice bodies with water volcanism.
            //
            // Current Canonn research independently reports Argon
            // Verrata predominantly on the same body family and
            // identifies water magma/geysers as the volcanic relation.
            //
            // Empirical numeric extrema remain unpromoted.

            new ExobiologyOccurrenceConditionSet
            {
                AtmosphereTypes =
                    new[]
                    {
                        "Argon"
                    },

                PlanetClasses =
                    new[]
                    {
                        "Icy body",
                        "Rocky ice body"
                    },

                VolcanismRequirement =
                    ExobiologyVolcanismRequirement.ContainsAny,

                VolcanismContainsAny =
                    new[]
                    {
                        "water"
                    },

                ProvenanceSource =
                    "EDMC-BioScan + Canonn Research",

                ProvenanceVersionOrDate =
                    "BioScan v2.9.1; Canonn data 30 Sep 3311",

                ProvenanceNotes =
                    "BioScan and Canonn independently support an Argon Verrata path on Icy/Rocky-Ice bodies with water volcanism. Empirical numeric bounds remain unpromoted."
            })
    };


    public static IReadOnlyList<ExobiologyOccurrenceRule> All { get; } =
        Array.AsReadOnly(
            Rules);


    private static ExobiologyOccurrenceRule AtmosphereRule(
        string speciesId,
        string speciesName,
        params string[] atmosphereTypes)
    {
        return Rule(
            speciesId,
            speciesName,
            ExobiologyOccurrenceConfidence.SpecialistReference,
            new ExobiologyOccurrenceConditionSet
            {
                AtmosphereTypes =
                    atmosphereTypes
            });
    }


    private static ExobiologyOccurrenceRule Rule(
        string speciesId,
        string speciesName,
        ExobiologyOccurrenceConfidence confidence,
        params ExobiologyOccurrenceConditionSet[] conditionSets)
    {
        string notes =
            confidence ==
            ExobiologyOccurrenceConfidence.FieldCorroborated
                ? "Conservative specialist baseline with direct Planet-A ScanOrganic corroboration."
                : "Conservative specialist atmosphere/volcanism baseline; richer empirical constraints intentionally deferred.";


        return new ExobiologyOccurrenceRule(
            SpeciesId:
                speciesId,
            SpeciesName:
                speciesName,
            Genus:
                ExobiologyGenus.Bacterium,

            // Explicit ConditionSets own matching for these records.
            //
            // Legacy fields remain intentionally empty.

            AtmosphereTypes:
                Array.Empty<string>(),
            PlanetClasses:
                Array.Empty<string>(),
            MinimumSurfaceTemperatureExclusiveK:
                null,
            MaximumSurfaceGravityG:
                null,

            Source:
                "Deep Space Network",
            SourceVersionOrDate:
                "researched 2026-08-12",
            Confidence:
                confidence,

            // IMPORTANT:
            //
            // Representation of all thirteen known species is NOT the same
            // thing as complete occurrence knowledge for the genus.

            Coverage:
                ExobiologyOccurrenceCoverage.Partial,
            Notes:
                notes,
            ConditionSets:
                conditionSets);
    }
}
