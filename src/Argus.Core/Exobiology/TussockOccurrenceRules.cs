namespace Argus.Core;

/// <summary>
/// Initial ARGUS-owned Tussock specialist occurrence Knowledge.
///
/// This shelf represents conservative body-local conditions from specialist
/// reference material.
///
/// Richer empirical prediction models use additional dimensions including
/// galactic region, pressure, volcanism and narrower environmental bands.
/// Those dimensions are intentionally not invented or collapsed into
/// BodyEnvironmentFacts.
///
/// Every rule therefore remains Partial.
///
/// A matching rule supports a candidate.
/// A failed Partial rule does not prove that species impossible.
/// </summary>
internal static class TussockOccurrenceRules
{
    private static readonly ExobiologyOccurrenceRule[] Rules =
    {
        CarbonDioxideTemperatureRule(
            "$Codex_Ent_Tussocks_01",
            "Tussock Pennata",
            145.0,
            155.0),

        CarbonDioxideTemperatureRule(
            "$Codex_Ent_Tussocks_02",
            "Tussock Ventusa",
            155.0,
            160.0),

        CarbonDioxideTemperatureRule(
            "$Codex_Ent_Tussocks_03",
            "Tussock Ignis",
            160.0,
            170.0),

        Rule(
            "$Codex_Ent_Tussocks_05",
            "Tussock Catena",
            ExobiologyOccurrenceConfidence.SpecialistReference,
            RockyAmmoniaInRegions(
                9,
                26)),

        Rule(
            "$Codex_Ent_Tussocks_04",
            "Tussock Cultro",
            ExobiologyOccurrenceConfidence.FieldCorroborated,
            RockyAmmoniaInRegions(
                1,
                2,
                4,
                16,
                18)),

        Rule(
            "$Codex_Ent_Tussocks_06",
            "Tussock Pennatis",
            ExobiologyOccurrenceConfidence.SpecialistReference,
            RockyAtmosphere(
                "CarbonDioxide",
                "CarbonDioxideRich")),

        Rule(
            "$Codex_Ent_Tussocks_07",
            "Tussock Serrati",
            ExobiologyOccurrenceConfidence.SpecialistReference,
            new ExobiologyOccurrenceConditionSet
            {
                AtmosphereTypes =
                    new[]
                    {
                        "CarbonDioxide",
                        "CarbonDioxideRich"
                    },

                PlanetClasses =
                    Rocky(),

                SurfaceTemperatureK =
                    new ExobiologyNumericConstraint(
                        Minimum:
                            170.0,
                        Maximum:
                            175.0),

                // Canonn closely corroborates the represented temperature
                // core and reports Sagittarius-Carina plus Perseus-family
                // support including Ryker's Hope while excluding
                // Galactic Centre.
                //
                // HMC observations remain separate body-class evidence and
                // are not silently folded into this Rocky path.

                GalacticRegionIds =
                    new[]
                    {
                        21,  // Sagittarius-Carina Arm
                        3,   // Ryker's Hope
                        30   // Perseus Arm
                    },

                ExcludedGalacticRegionIds =
                    new[]
                    {
                        1  // Galactic Centre
                    },

                SurfaceGravityG =
                    BelowMaximumGravity(),

                ProvenanceSource =
                    "Deep Space Network + Canonn Research",

                ProvenanceVersionOrDate =
                    "DSN researched 2026-08-12; Canonn data 30 Sep 3311",

                ProvenanceNotes =
                    "Preserves the represented Rocky/Carbon-Dioxide-family/170-175-K/below-0.27-g core. Canonn closely corroborates the temperature core and adds Sagittarius-Carina plus Perseus-family support including Ryker's Hope while excluding Galactic Centre. HMC evidence remains a separate unresolved body-class refinement. Coverage remains Partial."
            }),

        CarbonDioxideTemperatureRule(
            "$Codex_Ent_Tussocks_08",
            "Tussock Albata",
            175.0,
            180.0),

        Rule(
            "$Codex_Ent_Tussocks_09",
            "Tussock Propagito",
            ExobiologyOccurrenceConfidence.SpecialistReference,
            RockyAtmosphere(
                "CarbonDioxide",
                "CarbonDioxideRich")),

        Rule(
            "$Codex_Ent_Tussocks_10",
            "Tussock Divisa",
            ExobiologyOccurrenceConfidence.SpecialistReference,
            new ExobiologyOccurrenceConditionSet
            {
                AtmosphereTypes =
                    new[]
                    {
                        "Ammonia"
                    },

                PlanetClasses =
                    Rocky(),

                GalacticRegionIds =
                    new[]
                    {
                        3,   // Ryker's Hope
                        30   // Perseus Arm
                    },

                // Canonn independently corroborates the represented
                // Perseus-family support and explicitly excludes
                // Galactic Centre.
                //
                // Coverage remains Partial. This negative evidence does
                // not turn other unmatched regions into proof of
                // biological impossibility.

                ExcludedGalacticRegionIds =
                    new[]
                    {
                        1  // Galactic Centre
                    },

                SurfaceGravityG =
                    BelowMaximumGravity(),

                ProvenanceSource =
                    "Deep Space Network + Canonn Research",

                ProvenanceVersionOrDate =
                    "DSN researched 2026-08-12; Canonn data 30 Sep 3311",

                ProvenanceNotes =
                    "Preserves the represented Rocky/Ammonia/below-0.27-g and Ryker's Hope/Perseus Arm path. Canonn independently corroborates the Perseus-family support and explicitly excludes Galactic Centre. HMC observations and the approximately 0.28-g gravity disagreement remain unresolved. Coverage remains Partial."
            }),

        CarbonDioxideTemperatureRule(
            "$Codex_Ent_Tussocks_11",
            "Tussock Caputus",
            180.0,
            190.0),

        CarbonDioxideTemperatureRule(
            "$Codex_Ent_Tussocks_12",
            "Tussock Triticum",
            190.0,
            195.0),

        Rule(
            "$Codex_Ent_Tussocks_13",
            "Tussock Stigmasis",
            ExobiologyOccurrenceConfidence.SpecialistReference,
            RockyAtmosphere(
                "SulphurDioxide")),

        Rule(
            "$Codex_Ent_Tussocks_14",
            "Tussock Virgam",
            ExobiologyOccurrenceConfidence.SpecialistReference,

            // Preserve the existing conservative DSN Rocky path.
            //
            // Canonn's absence of Water-rich observations does not
            // invalidate the source-backed Water-rich branch.

            new ExobiologyOccurrenceConditionSet
            {
                AtmosphereTypes =
                    new[]
                    {
                        "Water",
                        "WaterRich"
                    },

                PlanetClasses =
                    Rocky(),

                SurfaceGravityG =
                    BelowMaximumGravity(),

                ProvenanceSource =
                    "Deep Space Network",

                ProvenanceVersionOrDate =
                    "researched 2026-08-12",

                ProvenanceNotes =
                    "Preserves the existing conservative Rocky/Water-family/below-0.27-g specialist path. Canonn's recorded absence of Water-rich Virgam does not invalidate the DSN Water-rich branch."
            },

            // Canonn records a substantial High Metal Content population
            // in Water atmospheres at very low gravity.
            //
            // This path deliberately keeps only the conservative
            // intersection with the existing DSN <0.27-g specialist
            // ceiling. It does not claim higher-gravity HMC Virgam is
            // impossible; coverage remains Partial.
            //
            // Water-rich is not copied onto this HMC path because the
            // empirical evidence cited for the body-class refinement is
            // specifically Water.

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

                SurfaceGravityG =
                    BelowMaximumGravity(),

                ProvenanceSource =
                    "Deep Space Network + Canonn Research",

                ProvenanceVersionOrDate =
                    "DSN researched 2026-08-12; Canonn data 30 Sep 3311",

                ProvenanceNotes =
                    "Canonn records substantial High Metal Content Virgam occurrence in Water atmospheres at very low gravity. This represented path conservatively intersects that body/atmosphere evidence with the existing DSN below-0.27-g specialist ceiling. It does not resolve genus-wide gravity disagreement or claim higher-gravity HMC occurrence impossible. Coverage remains Partial."
            }),

        Rule(
            "$Codex_Ent_Tussocks_15",
            "Tussock Capillum",
            ExobiologyOccurrenceConfidence.SpecialistReference,

            // Preserve the two existing conservative DSN Rocky paths
            // exactly in behaviour.

            new ExobiologyOccurrenceConditionSet
            {
                AtmosphereTypes =
                    new[]
                    {
                        "Argon",
                        "ArgonRich"
                    },

                PlanetClasses =
                    Rocky(),

                SurfaceGravityG =
                    BelowMaximumGravity(),

                ProvenanceSource =
                    "Deep Space Network",

                ProvenanceVersionOrDate =
                    "researched 2026-08-12",

                ProvenanceNotes =
                    "Preserves the represented Rocky/Argon-family/below-0.27-g specialist path. Coverage remains Partial."
            },

            new ExobiologyOccurrenceConditionSet
            {
                AtmosphereTypes =
                    new[]
                    {
                        "Methane",
                        "MethaneRich"
                    },

                PlanetClasses =
                    Rocky(),

                SurfaceGravityG =
                    BelowMaximumGravity(),

                ProvenanceSource =
                    "Deep Space Network",

                ProvenanceVersionOrDate =
                    "researched 2026-08-12",

                ProvenanceNotes =
                    "Preserves the represented Rocky/Methane-family/below-0.27-g specialist path. Coverage remains Partial."
            },

            // Canonn records Capillum overwhelmingly on Rocky-Ice
            // bodies while retaining Argon and Methane as the principal
            // atmosphere families.
            //
            // The Canonn population also reaches approximately 0.28 g,
            // while DSN gives the represented Tussock ceiling as 0.27 g.
            //
            // That numeric disagreement is deliberately NOT resolved on
            // this path. Omitting SurfaceGravityG preserves the positive
            // body/atmosphere evidence without promoting either numeric
            // boundary into new universal biological truth.
            //
            // Argon-rich and Methane-rich are not copied onto this
            // empirical path because the cited Canonn evidence names
            // Argon and Methane.

            new ExobiologyOccurrenceConditionSet
            {
                AtmosphereTypes =
                    new[]
                    {
                        "Argon",
                        "Methane"
                    },

                PlanetClasses =
                    new[]
                    {
                        "Rocky ice body"
                    },

                ProvenanceSource =
                    "Canonn Research",

                ProvenanceVersionOrDate =
                    "data through 30 Sep 3311",

                ProvenanceNotes =
                    "Canonn records Capillum overwhelmingly on Rocky-Ice bodies with Argon and Methane as the principal atmosphere families. Recorded gravity reaches approximately 0.28 g while DSN represents a 0.27-g Tussock ceiling; that disagreement remains unresolved and no gravity boundary is promoted on this empirical path. Coverage remains Partial."
            })
    };


    public static IReadOnlyList<ExobiologyOccurrenceRule> All { get; } =
        Array.AsReadOnly(
            Rules);


    private static ExobiologyOccurrenceRule CarbonDioxideTemperatureRule(
        string speciesId,
        string speciesName,
        double minimumTemperatureK,
        double maximumTemperatureK)
    {
        return Rule(
            speciesId,
            speciesName,
            ExobiologyOccurrenceConfidence.SpecialistReference,
            new ExobiologyOccurrenceConditionSet
            {
                AtmosphereTypes =
                    new[]
                    {
                        "CarbonDioxide",
                        "CarbonDioxideRich"
                    },

                PlanetClasses =
                    Rocky(),

                SurfaceTemperatureK =
                    new ExobiologyNumericConstraint(
                        Minimum:
                            minimumTemperatureK,
                        Maximum:
                            maximumTemperatureK),

                SurfaceGravityG =
                    BelowMaximumGravity()
            });
    }


    private static ExobiologyOccurrenceConditionSet RockyAmmoniaInRegions(
        params int[] regionIds)
    {
        // Conservative represented regional support only.
        //
        // These IDs are intentionally not claimed to be an exhaustive
        // galactic-arm map. Coverage remains Partial, so an unmatched
        // region means this represented path does not positively support
        // the species; it does not prove the species impossible.

        return new ExobiologyOccurrenceConditionSet
        {
            AtmosphereTypes =
                new[]
                {
                    "Ammonia"
                },

            PlanetClasses =
                Rocky(),

            GalacticRegionIds =
                regionIds,

            SurfaceGravityG =
                BelowMaximumGravity()
        };
    }


    private static ExobiologyOccurrenceConditionSet RockyAtmosphere(
        params string[] atmosphereTypes)
    {
        return new ExobiologyOccurrenceConditionSet
        {
            AtmosphereTypes =
                atmosphereTypes,

            PlanetClasses =
                Rocky(),

            SurfaceGravityG =
                BelowMaximumGravity()
        };
    }


    private static string[] Rocky()
    {
        return new[]
        {
            "Rocky body"
        };
    }


    private static ExobiologyNumericConstraint BelowMaximumGravity()
    {
        // Specialist reference places these organisms in the < 0.27 g
        // occurrence group.
        //
        // The upper boundary is therefore explicitly exclusive.

        return new ExobiologyNumericConstraint(
            Maximum:
                0.27,
            MaximumInclusive:
                false);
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
                ? "Conservative specialist path with direct Planet-A ScanOrganic corroboration; represented regional support remains Partial."
                : "Conservative specialist Tussock paths; represented regional support is intentionally non-exhaustive and remains Partial.";


        return new ExobiologyOccurrenceRule(
            SpeciesId:
                speciesId,
            SpeciesName:
                speciesName,
            Genus:
                ExobiologyGenus.Tussock,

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
                "Deep Space Network + Canonn Research",
            SourceVersionOrDate:
                "researched 2026-08-12",
            Confidence:
                confidence,

            // Representation of all fifteen identities is not equivalent to
            // exhaustive occurrence knowledge.

            Coverage:
                ExobiologyOccurrenceCoverage.Partial,
            Notes:
                notes,
            ConditionSets:
                conditionSets);
    }
}
