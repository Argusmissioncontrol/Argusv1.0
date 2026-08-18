namespace Argus.Core;

/// <summary>
/// Initial ARGUS-owned Stratum specialist occurrence Knowledge.
///
/// This shelf intentionally owns conservative body-local occurrence paths.
///
/// Other specialist models also use dimensions such as galactic region and
/// richer empirical gravity, pressure, temperature and volcanism constraints.
/// Those dimensions are not silently collapsed into BodyEnvironmentFacts.
///
/// Every rule therefore remains Partial.
///
/// A matching rule supports a candidate.
/// A failed Partial rule does not prove that species impossible.
/// </summary>
internal static class StratumOccurrenceRules
{
    private static readonly ExobiologyOccurrenceRule[] Rules =
    {
        Rule(
            "$Codex_Ent_Stratum_01",
            "Stratum Excutitus",
            ExobiologyOccurrenceConfidence.SpecialistReference,
            new ExobiologyOccurrenceConditionSet
            {
                AtmosphereTypes =
                    new[]
                    {
                        "CarbonDioxide",
                        "CarbonDioxideRich",
                        "SulphurDioxide"
                    },

                PlanetClasses =
                    Rocky(),

                SurfaceTemperatureK =
                    Between165And190(),

                // Canonn Research reports positive Orion-Cygnus-family
                // support including Odin's Hold and Galactic Centre.
                //
                // Coverage remains Partial: a different known region is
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
                    "DSN owns the represented Rocky/atmosphere/165-190 K core; Canonn adds bounded positive support for Orion-Cygnus Arm, Odin's Hold and Galactic Centre. Coverage remains Partial."
            }),

        Rule(
            "$Codex_Ent_Stratum_02",
            "Stratum Paleas",
            ExobiologyOccurrenceConfidence.FieldCorroborated,
            new ExobiologyOccurrenceConditionSet
            {
                AtmosphereTypes =
                    new[]
                    {
                        "Ammonia",
                        "Water",
                        "WaterRich",
                        "CarbonDioxide",
                        "CarbonDioxideRich"
                    },

                PlanetClasses =
                    Rocky(),

                SurfaceTemperatureK =
                    Above165()
            }),

        Rule(
            "$Codex_Ent_Stratum_03",
            "Stratum Laminamus",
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

                SurfaceTemperatureK =
                    Above165()
            }),

        Rule(
            "$Codex_Ent_Stratum_04",
            "Stratum Araneamus",
            ExobiologyOccurrenceConfidence.SpecialistReference,
            new ExobiologyOccurrenceConditionSet
            {
                AtmosphereTypes =
                    new[]
                    {
                        "SulphurDioxide"
                    },

                PlanetClasses =
                    Rocky(),

                SurfaceTemperatureK =
                    Above165()
            }),

        Rule(
            "$Codex_Ent_Stratum_05",
            "Stratum Limaxus",
            ExobiologyOccurrenceConfidence.SpecialistReference,
            new ExobiologyOccurrenceConditionSet
            {
                AtmosphereTypes =
                    new[]
                    {
                        "CarbonDioxide",
                        "CarbonDioxideRich",
                        "SulphurDioxide"
                    },

                PlanetClasses =
                    Rocky(),

                SurfaceTemperatureK =
                    Between165And190(),

                // Canonn Research reports a Scutum-Centaurus Arm
                // preference while excluding Odin's Hold and Galactic Centre.
                //
                // ARGUS already represents the same Scutum-Centaurus family
                // wording as the canonical Inner and Outer region pair.
                //
                // Coverage remains Partial. Other known regions are therefore
                // unsupported by this represented path, not impossible.

                GalacticRegionIds =
                    new[]
                    {
                        9,   // Inner Scutum-Centaurus Arm
                        26   // Outer Scutum-Centaurus Arm
                    },

                ExcludedGalacticRegionIds =
                    new[]
                    {
                        1,  // Galactic Centre
                        4   // Odin's Hold
                    },

                ProvenanceSource =
                    "Deep Space Network + Canonn Research",

                ProvenanceVersionOrDate =
                    "DSN researched 2026-08-12; Canonn data 30 Sep 3311",

                ProvenanceNotes =
                    "DSN owns the represented Rocky/atmosphere/165-190 K core; Canonn adds Scutum-Centaurus regional support and excludes Galactic Centre and Odin's Hold. ARGUS maps the broad Scutum-Centaurus family to canonical region IDs 9 and 26, consistent with existing production precedent. Coverage remains Partial."
            }),

        Rule(
            "$Codex_Ent_Stratum_06",
            "Stratum Cucumisis",
            ExobiologyOccurrenceConfidence.SpecialistReference,
            new ExobiologyOccurrenceConditionSet
            {
                AtmosphereTypes =
                    new[]
                    {
                        "CarbonDioxide",
                        "CarbonDioxideRich",
                        "SulphurDioxide"
                    },

                PlanetClasses =
                    Rocky(),

                SurfaceTemperatureK =
                    Above190(),

                // Canonn Research reports Sagittarius-Carina preference
                // including Odin's Hold and Galactic Centre.
                //
                // The empirical 174.78 K observation remains disagreement
                // evidence and does not alter the source-backed >190 K path.
                //
                // Coverage remains Partial. Another known region is therefore
                // unsupported by this represented path, not impossible.

                GalacticRegionIds =
                    new[]
                    {
                        1,   // Galactic Centre
                        4,   // Odin's Hold
                        21   // Sagittarius-Carina Arm
                    },

                ProvenanceSource =
                    "Deep Space Network + Canonn Research",

                ProvenanceVersionOrDate =
                    "DSN researched 2026-08-12; Canonn data 30 Sep 3311",

                ProvenanceNotes =
                    "DSN owns the represented Rocky/atmosphere/greater-than-190-K core. Canonn adds bounded Sagittarius-Carina regional support including Odin's Hold and Galactic Centre. The empirical 174.78 K observation remains unresolved disagreement evidence and is not promoted into production."
            }),

        Rule(
            "$Codex_Ent_Stratum_07",
            "Stratum Tectonicas",
            ExobiologyOccurrenceConfidence.SpecialistReference,
            new ExobiologyOccurrenceConditionSet
            {
                AtmosphereTypes =
                    new[]
                    {
                        "Oxygen",
                        "Ammonia",
                        "Water",
                        "WaterRich",
                        "CarbonDioxide",
                        "CarbonDioxideRich",
                        "SulphurDioxide"
                    },

                PlanetClasses =
                    new[]
                    {
                        "High metal content body"
                    },

                SurfaceTemperatureK =
                    Above165()
            }),

        Rule(
            "$Codex_Ent_Stratum_08",
            "Stratum Frigus",
            ExobiologyOccurrenceConfidence.SpecialistReference,
            new ExobiologyOccurrenceConditionSet
            {
                AtmosphereTypes =
                    new[]
                    {
                        "CarbonDioxide",
                        "CarbonDioxideRich",
                        "SulphurDioxide"
                    },

                PlanetClasses =
                    Rocky(),

                SurfaceTemperatureK =
                    Above190(),

                // Canonn Research reports positive Perseus-family support
                // including Ryker's Hope and excludes Galactic Centre.
                //
                // Coverage remains Partial. Other known regions therefore
                // remain unsupported by this represented path, not impossible.

                GalacticRegionIds =
                    new[]
                    {
                        3,  // Ryker's Hope
                        30  // Perseus Arm
                    },

                ExcludedGalacticRegionIds =
                    new[]
                    {
                        1  // Galactic Centre
                    },

                ProvenanceSource =
                    "Deep Space Network + Canonn Research",

                ProvenanceVersionOrDate =
                    "DSN researched 2026-08-12; Canonn data 30 Sep 3311",

                ProvenanceNotes =
                    "DSN owns the represented Rocky/atmosphere/greater-than-190-K core; Canonn adds bounded positive Perseus-family support and excludes Galactic Centre. Coverage remains Partial."
            })
    };


    public static IReadOnlyList<ExobiologyOccurrenceRule> All { get; } =
        Array.AsReadOnly(
            Rules);


    private static string[] Rocky()
    {
        return new[]
        {
            "Rocky body"
        };
    }


    private static ExobiologyNumericConstraint Above165()
    {
        return new ExobiologyNumericConstraint(
            Minimum:
                165.0,
            MinimumInclusive:
                false);
    }


    private static ExobiologyNumericConstraint Between165And190()
    {
        // Specialist reference expresses these as a 165 K - 190 K band.
        //
        // Boundaries remain provisional while occurrence coverage is Partial.

        return new ExobiologyNumericConstraint(
            Minimum:
                165.0,
            Maximum:
                190.0);
    }


    private static ExobiologyNumericConstraint Above190()
    {
        return new ExobiologyNumericConstraint(
            Minimum:
                190.0,
            MinimumInclusive:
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
                ? "Conservative body-local specialist paths with direct Planet-A ScanOrganic corroboration."
                : "Conservative body-local specialist paths; exhaustive occurrence knowledge and external dimensions are not yet claimed.";


        return new ExobiologyOccurrenceRule(
            SpeciesId:
                speciesId,
            SpeciesName:
                speciesName,
            Genus:
                ExobiologyGenus.Stratum,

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
