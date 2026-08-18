namespace Argus.Core;

/// <summary>
/// Initial ARGUS-owned Osseus specialist occurrence Knowledge.
///
/// This slice intentionally represents only stable, defensible environmental
/// conditions from the current specialist research.
///
/// Some available references disagree about narrower temperature boundaries
/// and empirical refinements. Those disputed constraints are intentionally
/// not encoded here.
///
/// Every rule therefore remains Partial.
///
/// A matched rule supports a candidate. A failed Partial rule does not prove
/// that species impossible.
/// </summary>
internal static class OsseusOccurrenceRules
{
    private static readonly ExobiologyOccurrenceRule[] Rules =
    {
        Rule(
            "$Codex_Ent_Osseus_01",
            "Osseus Fractus",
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
                    RockyPlanetClasses(),

                SurfaceGravityG =
                    MaximumGravity(),

                // Canonn Research reports this species as
                // NOT Perseus Arm.
                //
                // Coverage remains Partial, so this is a
                // bounded negative support condition rather
                // than exhaustive occurrence truth.

                ExcludedGalacticRegionIds =
                    new[]
                    {
                        30  // Perseus Arm
                    },

                ProvenanceSource =
                    "Deep Space Network + Canonn Research",

                ProvenanceVersionOrDate =
                    "DSN researched 2026-08-12; Canonn data 30 Sep 3311",

                ProvenanceNotes =
                    "DSN owns the represented atmosphere/body/gravity core; Canonn adds the NOT Perseus Arm exclusion. Conflicting temperature ranges remain deliberately unrepresented."
            }),

        Rule(
            "$Codex_Ent_Osseus_02",
            "Osseus Discus",
            ExobiologyOccurrenceConfidence.SpecialistReference,
            new ExobiologyOccurrenceConditionSet
            {
                AtmosphereTypes =
                    new[]
                    {
                        "Water",
                        "WaterRich"
                    },

                PlanetClasses =
                    RockyPlanetClasses(),

                SurfaceGravityG =
                    MaximumGravity()
            }),

        Rule(
            "$Codex_Ent_Osseus_03",
            "Osseus Spiralis",
            ExobiologyOccurrenceConfidence.FieldCorroborated,
            new ExobiologyOccurrenceConditionSet
            {
                AtmosphereTypes =
                    new[]
                    {
                        "Ammonia"
                    },

                PlanetClasses =
                    RockyPlanetClasses(),

                SurfaceGravityG =
                    MaximumGravity()
            }),

        Rule(
            "$Codex_Ent_Osseus_04",
            "Osseus Pumice",
            ExobiologyOccurrenceConfidence.SpecialistReference,
            new ExobiologyOccurrenceConditionSet
            {
                AtmosphereTypes =
                    new[]
                    {
                        "Argon",
                        "ArgonRich",
                        "Methane",
                        "MethaneRich",
                        "Nitrogen"
                    },

                PlanetClasses =
                    new[]
                    {
                        "Rocky body",
                        "High metal content body",
                        "Rocky ice body"
                    },

                SurfaceGravityG =
                    MaximumGravity()
            }),

        Rule(
            "$Codex_Ent_Osseus_05",
            "Osseus Cornibus",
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
                    RockyPlanetClasses(),

                // Canonn Research currently reports a Perseus-arm
                // preference including Ryker's Hope and Galactic Centre.
                //
                // These are represented positive regional support only.
                // Coverage remains Partial: another known region therefore
                // means unsupported by this represented path, not impossible.

                GalacticRegionIds =
                    new[]
                    {
                        1,  // Galactic Centre
                        3,  // Ryker's Hope
                        30  // Perseus Arm
                    },

                SurfaceGravityG =
                    MaximumGravity(),

                // This 180-195 K window is consistent in the currently
                // accepted specialist reference material.

                SurfaceTemperatureK =
                    new ExobiologyNumericConstraint(
                        Minimum:
                            180.0,
                        Maximum:
                            195.0)
            }) with
            {
                Source =
                    "Deep Space Network + Canonn Research",

                Notes =
                    "Conservative Cornibus body-local conditions plus represented Perseus-family regional support; regional coverage remains intentionally non-exhaustive."
            },

        Rule(
            "$Codex_Ent_Osseus_06",
            "Osseus Pellebantus",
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
                    RockyPlanetClasses(),

                SurfaceGravityG =
                    MaximumGravity(),

                // Canonn Research reports this species as
                // NOT Perseus Arm.
                //
                // Coverage remains Partial, so this is a
                // bounded negative support condition rather
                // than exhaustive occurrence truth.

                ExcludedGalacticRegionIds =
                    new[]
                    {
                        30  // Perseus Arm
                    },

                ProvenanceSource =
                    "Deep Space Network + Canonn Research",

                ProvenanceVersionOrDate =
                    "DSN researched 2026-08-12; Canonn data 30 Sep 3311",

                ProvenanceNotes =
                    "DSN owns the represented atmosphere/body/gravity core; Canonn adds the NOT Perseus Arm exclusion. Conflicting temperature ranges remain deliberately unrepresented."

                // A narrower temperature range is intentionally NOT encoded.
                //
                // Current specialist references disagree about that boundary.
            })
    };


    public static IReadOnlyList<ExobiologyOccurrenceRule> All { get; } =
        Array.AsReadOnly(
            Rules);


    private static string[] RockyPlanetClasses()
    {
        return new[]
        {
            "Rocky body",
            "High metal content body"
        };
    }


    private static ExobiologyNumericConstraint MaximumGravity()
    {
        return new ExobiologyNumericConstraint(
            Maximum:
                0.27);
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
                ? "Conservative specialist occurrence path with direct Planet-A ScanOrganic corroboration."
                : "Conservative specialist Osseus occurrence path; disputed or richer empirical refinements intentionally deferred.";


        return new ExobiologyOccurrenceRule(
            SpeciesId:
                speciesId,
            SpeciesName:
                speciesName,
            Genus:
                ExobiologyGenus.Osseus,

            // ConditionSets own matching for this specialist shelf.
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
