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
            RockyAtmosphere(
                "Ammonia")),

        Rule(
            "$Codex_Ent_Tussocks_04",
            "Tussock Cultro",
            ExobiologyOccurrenceConfidence.FieldCorroborated,
            RockyAtmosphere(
                "Ammonia")),

        Rule(
            "$Codex_Ent_Tussocks_06",
            "Tussock Pennatis",
            ExobiologyOccurrenceConfidence.SpecialistReference,
            RockyAtmosphere(
                "CarbonDioxide",
                "CarbonDioxideRich")),

        CarbonDioxideTemperatureRule(
            "$Codex_Ent_Tussocks_07",
            "Tussock Serrati",
            170.0,
            175.0),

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
            RockyAtmosphere(
                "Ammonia")),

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
            RockyAtmosphere(
                "Water",
                "WaterRich")),

        Rule(
            "$Codex_Ent_Tussocks_15",
            "Tussock Capillum",
            ExobiologyOccurrenceConfidence.SpecialistReference,

            RockyAtmosphere(
                "Argon",
                "ArgonRich"),

            RockyAtmosphere(
                "Methane",
                "MethaneRich"))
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
                ? "Conservative body-local specialist path with direct Planet-A ScanOrganic corroboration."
                : "Conservative body-local Tussock occurrence paths; external and richer empirical dimensions intentionally deferred.";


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
                "Deep Space Network",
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
