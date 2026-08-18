namespace Argus.Core;

/// <summary>
/// Initial ARGUS-owned Fungoida specialist occurrence Knowledge.
///
/// These rules represent conservative environmental paths from specialist
/// reference material without claiming exhaustive occurrence knowledge.
///
/// Every rule remains Partial.
///
/// Therefore a known mismatch means "not supported by ARGUS's represented
/// paths", not "impossible".
/// </summary>
internal static class FungoidaOccurrenceRules
{
    private static readonly ExobiologyOccurrenceRule[] Rules =
    {
        Rule(
            "$Codex_Ent_Fungoids_01",
            "Fungoida Setisis",
            ExobiologyOccurrenceConfidence.FieldCorroborated,
            new ExobiologyOccurrenceConditionSet
            {
                AtmosphereTypes =
                    new[]
                    {
                        "Ammonia",
                        "Methane",
                        "MethaneRich"
                    },

                SurfaceGravityG =
                    MaximumGravity()
            }),

        Rule(
            "$Codex_Ent_Fungoids_02",
            "Fungoida Stabitis",
            ExobiologyOccurrenceConfidence.SpecialistReference,

            new ExobiologyOccurrenceConditionSet
            {
                AtmosphereTypes =
                    new[]
                    {
                        "Water",
                        "WaterRich"
                    },

                SurfaceGravityG =
                    MaximumGravity(),

                // Canonn Research reports positive Orion-Cygnus-family
                // support including Odin's Hold and Galactic Centre.
                //
                // These are bounded positive support only.
                //
                // Coverage remains Partial, so another known region means
                // unsupported by this represented path, not impossible.

                GalacticRegionIds =
                    new[]
                    {
                        1,  // Galactic Centre
                        4,  // Odin's Hold
                        16  // Orion-Cygnus Arm
                    },

                ProvenanceSource =
                    "Deep Space Network + Canonn Research",

                ProvenanceVersionOrDate =
                    "DSN researched 2026-08-12; Canonn data 30 Sep 3311",

                ProvenanceNotes =
                    "DSN owns the represented body-local atmosphere/numeric core; Canonn adds bounded positive support for Orion-Cygnus Arm, Odin's Hold and Galactic Centre. Coverage remains Partial."
            },

            new ExobiologyOccurrenceConditionSet
            {
                AtmosphereTypes =
                    new[]
                    {
                        "CarbonDioxide",
                        "CarbonDioxideRich"
                    },

                SurfaceTemperatureK =
                    CarbonDioxideTemperatureWindow(),

                SurfaceGravityG =
                    MaximumGravity(),

                // Canonn Research reports positive Orion-Cygnus-family
                // support including Odin's Hold and Galactic Centre.
                //
                // These are bounded positive support only.
                //
                // Coverage remains Partial, so another known region means
                // unsupported by this represented path, not impossible.

                GalacticRegionIds =
                    new[]
                    {
                        1,  // Galactic Centre
                        4,  // Odin's Hold
                        16  // Orion-Cygnus Arm
                    },

                ProvenanceSource =
                    "Deep Space Network + Canonn Research",

                ProvenanceVersionOrDate =
                    "DSN researched 2026-08-12; Canonn data 30 Sep 3311",

                ProvenanceNotes =
                    "DSN owns the represented body-local atmosphere/numeric core; Canonn adds bounded positive support for Orion-Cygnus Arm, Odin's Hold and Galactic Centre. Coverage remains Partial."
            }),

        Rule(
            "$Codex_Ent_Fungoids_03",
            "Fungoida Bullarum",
            ExobiologyOccurrenceConfidence.SpecialistReference,
            new ExobiologyOccurrenceConditionSet
            {
                AtmosphereTypes =
                    new[]
                    {
                        "Argon",
                        "ArgonRich"
                    },

                SurfaceGravityG =
                    MaximumGravity()
            },

            // CODEX-03:
            //
            // BioScan v2.9.1 and current Canonn research
            // independently support a Nitrogen Bullarum path
            // on Rocky-Ice bodies without volcanism.
            //
            // Empirical numeric extrema remain unpromoted.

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
                        "Rocky ice body"
                    },

                VolcanismRequirement =
                    ExobiologyVolcanismRequirement.None,

                ProvenanceSource =
                    "EDMC-BioScan + Canonn Research",

                ProvenanceVersionOrDate =
                    "BioScan v2.9.1; Canonn data 30 Sep 3311",

                ProvenanceNotes =
                    "BioScan and Canonn independently support Nitrogen Bullarum on Rocky-Ice bodies without volcanism. Empirical numeric bounds remain unpromoted."
            }),

        Rule(
            "$Codex_Ent_Fungoids_04",
            "Fungoida Gelata",
            ExobiologyOccurrenceConfidence.SpecialistReference,

            new ExobiologyOccurrenceConditionSet
            {
                AtmosphereTypes =
                    new[]
                    {
                        "Water",
                        "WaterRich"
                    },

                SurfaceGravityG =
                    MaximumGravity()
            },

            new ExobiologyOccurrenceConditionSet
            {
                AtmosphereTypes =
                    new[]
                    {
                        "CarbonDioxide",
                        "CarbonDioxideRich"
                    },

                SurfaceTemperatureK =
                    CarbonDioxideTemperatureWindow(),

                SurfaceGravityG =
                    MaximumGravity()
            })
    };


    public static IReadOnlyList<ExobiologyOccurrenceRule> All { get; } =
        Array.AsReadOnly(
            Rules);


    private static ExobiologyNumericConstraint MaximumGravity()
    {
        return new ExobiologyNumericConstraint(
            Maximum:
                0.27);
    }


    private static ExobiologyNumericConstraint CarbonDioxideTemperatureWindow()
    {
        // Specialist reference states 180 K - 195 K.
        //
        // Inclusive boundaries are represented provisionally here while
        // occurrence coverage remains explicitly Partial.

        return new ExobiologyNumericConstraint(
            Minimum:
                180.0,
            Maximum:
                195.0);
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
                ? "Conservative specialist occurrence paths with direct Planet-A ScanOrganic corroboration."
                : "Conservative specialist Fungoida occurrence paths; exhaustive coverage not yet claimed.";


        return new ExobiologyOccurrenceRule(
            SpeciesId:
                speciesId,
            SpeciesName:
                speciesName,
            Genus:
                ExobiologyGenus.Fungoida,

            // Explicit ConditionSets own matching for these records.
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
            Coverage:
                ExobiologyOccurrenceCoverage.Partial,
            Notes:
                notes,
            ConditionSets:
                conditionSets);
    }
}
