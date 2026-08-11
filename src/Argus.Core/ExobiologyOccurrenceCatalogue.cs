namespace Argus.Core;

// -----------------------------------------------------------------------------
// Operation EXOBIOLOGICAL OPPORTUNITY INTELLIGENCE
//
// Specialist biological occurrence Knowledge.
//
// This catalogue describes environmental conditions under which an organism
// may be biologically eligible according to trusted specialist references.
//
// It is NOT:
//
// - Frontier evidence that the organism is present;
// - survey-confirmed genus truth;
// - exact species confirmation;
// - sale/value transaction truth;
// - Judgement;
// - a landing recommendation;
// - dialogue or Presentation.
//
// Environmental eligibility remains prediction evidence.
//
// Unknown/missing environmental evidence must fail toward Indeterminate rather
// than silently passing or eliminating a candidate.
// -----------------------------------------------------------------------------

public enum ExobiologyOccurrenceConfidence
{
    SpecialistReference,
    FieldCorroborated
}


/// <summary>
/// Describes how much authority ARGUS may assign to a rule miss.
///
/// Partial:
///     the catalogue owns one known sufficient occurrence path;
///     failure to match it does NOT establish impossibility.
///
/// Complete:
///     the catalogue claims the represented occurrence knowledge is
///     exhaustive enough for a failed match to establish ineligibility.
///
/// Initial FM-031 research records are deliberately Partial.
/// </summary>
public enum ExobiologyOccurrenceCoverage
{
    Partial,
    Complete
}


public enum ExobiologyOccurrenceMatchStatus
{
    Eligible,
    Ineligible,
    Indeterminate
}


public sealed record ExobiologyOccurrenceRule(
    string SpeciesId,
    string SpeciesName,
    ExobiologyGenus Genus,
    IReadOnlyList<string> AtmosphereTypes,
    IReadOnlyList<string> PlanetClasses,
    double? MinimumSurfaceTemperatureExclusiveK,
    double? MaximumSurfaceGravityG,
    string Source,
    string SourceVersionOrDate,
    ExobiologyOccurrenceConfidence Confidence,
    ExobiologyOccurrenceCoverage Coverage,
    string Notes,
    IReadOnlyList<ExobiologyOccurrenceConditionSet>? ConditionSets = null);


public sealed record ExobiologyOccurrenceMatch(
    ExobiologyOccurrenceRule Rule,
    ExobiologyOccurrenceMatchStatus Status,
    IReadOnlyList<string> MissingFacts);


public static class ExobiologyOccurrenceCatalogue
{
    private const double StandardGravityMetersPerSecondSquared =
        9.80665;


    // -------------------------------------------------------------------------
    // INITIAL PRODUCTION SLICE
    //
    // This is intentionally NOT a claim that ARGUS already owns a complete
    // Odyssey occurrence catalogue.
    //
    // These records establish the schema and deterministic matching behaviour
    // using the bounded ammonia-world research slice already field exercised
    // during Operation EXOBIOLOGICAL OPPORTUNITY INTELLIGENCE.
    //
    // Absence from this catalogue therefore means:
    //
    //     ARGUS does not yet own a rule for that organism
    //
    // NOT:
    //
    //     that organism is impossible.
    // -------------------------------------------------------------------------

    private static readonly ExobiologyOccurrenceRule[] Rules =
    [
        new(
            SpeciesId:
                "$Codex_Ent_Bacterial_06",
            SpeciesName:
                "Bacterium Alcyoneum",
            Genus:
                ExobiologyGenus.Bacterium,
            AtmosphereTypes:
                new[]
                {
                    "Ammonia"
                },
            PlanetClasses:
                new[]
                {
                    "Rocky body",
                    "High metal content body"
                },
            MinimumSurfaceTemperatureExclusiveK:
                null,
            MaximumSurfaceGravityG:
                null,
            Source:
                "Deep Space Network",
            SourceVersionOrDate:
                "researched 2026-08-12",
            Confidence:
                ExobiologyOccurrenceConfidence.FieldCorroborated,
            Coverage:
                ExobiologyOccurrenceCoverage.Partial,
            Notes:
                "Planet-A environmental match was followed by direct ScanOrganic confirmation.",
            ConditionSets:
                new[]
                {
                    new ExobiologyOccurrenceConditionSet
                    {
                        AtmosphereTypes =
                            new[]
                            {
                                "Ammonia"
                            },

                        PlanetClasses =
                            new[]
                            {
                                "Rocky body",
                                "High metal content body"
                            }
                    }
                }),

        new(
            SpeciesId:
                "$Codex_Ent_Fungoids_01",
            SpeciesName:
                "Fungoida Setisis",
            Genus:
                ExobiologyGenus.Fungoida,
            AtmosphereTypes:
                new[]
                {
                    "Ammonia",
                    "Methane"
                },
            PlanetClasses:
                Array.Empty<string>(),
            MinimumSurfaceTemperatureExclusiveK:
                null,
            MaximumSurfaceGravityG:
                0.27,
            Source:
                "Deep Space Network",
            SourceVersionOrDate:
                "researched 2026-08-12",
            Confidence:
                ExobiologyOccurrenceConfidence.FieldCorroborated,
            Coverage:
                ExobiologyOccurrenceCoverage.Partial,
            Notes:
                "Planet-A environmental match was followed by direct ScanOrganic confirmation."),

        new(
            SpeciesId:
                "$Codex_Ent_Osseus_03",
            SpeciesName:
                "Osseus Spiralis",
            Genus:
                ExobiologyGenus.Osseus,
            AtmosphereTypes:
                new[]
                {
                    "Ammonia"
                },
            PlanetClasses:
                new[]
                {
                    "Rocky body",
                    "High metal content body"
                },
            MinimumSurfaceTemperatureExclusiveK:
                null,
            MaximumSurfaceGravityG:
                0.27,
            Source:
                "Deep Space Network",
            SourceVersionOrDate:
                "researched 2026-08-12",
            Confidence:
                ExobiologyOccurrenceConfidence.FieldCorroborated,
            Coverage:
                ExobiologyOccurrenceCoverage.Partial,
            Notes:
                "Planet-A environmental match was followed by direct ScanOrganic confirmation."),

        new(
            SpeciesId:
                "$Codex_Ent_Stratum_02",
            SpeciesName:
                "Stratum Paleas",
            Genus:
                ExobiologyGenus.Stratum,
            AtmosphereTypes:
                new[]
                {
                    "Ammonia"
                },
            PlanetClasses:
                new[]
                {
                    "Rocky body"
                },
            MinimumSurfaceTemperatureExclusiveK:
                165.0,
            MaximumSurfaceGravityG:
                null,
            Source:
                "Deep Space Network",
            SourceVersionOrDate:
                "researched 2026-08-12",
            Confidence:
                ExobiologyOccurrenceConfidence.FieldCorroborated,
            Coverage:
                ExobiologyOccurrenceCoverage.Partial,
            Notes:
                "Planet-A environmental match was followed by direct ScanOrganic confirmation."),

        new(
            SpeciesId:
                "$Codex_Ent_Stratum_03",
            SpeciesName:
                "Stratum Laminamus",
            Genus:
                ExobiologyGenus.Stratum,
            AtmosphereTypes:
                new[]
                {
                    "Ammonia"
                },
            PlanetClasses:
                new[]
                {
                    "Rocky body"
                },
            MinimumSurfaceTemperatureExclusiveK:
                165.0,
            MaximumSurfaceGravityG:
                null,
            Source:
                "Deep Space Network",
            SourceVersionOrDate:
                "researched 2026-08-12",
            Confidence:
                ExobiologyOccurrenceConfidence.SpecialistReference,
            Coverage:
                ExobiologyOccurrenceCoverage.Partial,
            Notes:
                "Retained as an environmental candidate; Planet A resolved to Paleas instead."),

        new(
            SpeciesId:
                "$Codex_Ent_Tussocks_05",
            SpeciesName:
                "Tussock Catena",
            Genus:
                ExobiologyGenus.Tussock,
            AtmosphereTypes:
                new[]
                {
                    "Ammonia"
                },
            PlanetClasses:
                new[]
                {
                    "Rocky body"
                },
            MinimumSurfaceTemperatureExclusiveK:
                null,
            MaximumSurfaceGravityG:
                0.27,
            Source:
                "Deep Space Network",
            SourceVersionOrDate:
                "researched 2026-08-12",
            Confidence:
                ExobiologyOccurrenceConfidence.SpecialistReference,
            Coverage:
                ExobiologyOccurrenceCoverage.Partial,
            Notes:
                "Retained as a bounded Planet-A environmental candidate."),

        new(
            SpeciesId:
                "$Codex_Ent_Tussocks_04",
            SpeciesName:
                "Tussock Cultro",
            Genus:
                ExobiologyGenus.Tussock,
            AtmosphereTypes:
                new[]
                {
                    "Ammonia"
                },
            PlanetClasses:
                new[]
                {
                    "Rocky body"
                },
            MinimumSurfaceTemperatureExclusiveK:
                null,
            MaximumSurfaceGravityG:
                0.27,
            Source:
                "Deep Space Network",
            SourceVersionOrDate:
                "researched 2026-08-12",
            Confidence:
                ExobiologyOccurrenceConfidence.FieldCorroborated,
            Coverage:
                ExobiologyOccurrenceCoverage.Partial,
            Notes:
                "Planet-A environmental match was followed by direct ScanOrganic confirmation."),

        new(
            SpeciesId:
                "$Codex_Ent_Tussocks_10",
            SpeciesName:
                "Tussock Divisa",
            Genus:
                ExobiologyGenus.Tussock,
            AtmosphereTypes:
                new[]
                {
                    "Ammonia"
                },
            PlanetClasses:
                new[]
                {
                    "Rocky body"
                },
            MinimumSurfaceTemperatureExclusiveK:
                null,
            MaximumSurfaceGravityG:
                0.27,
            Source:
                "Deep Space Network",
            SourceVersionOrDate:
                "researched 2026-08-12",
            Confidence:
                ExobiologyOccurrenceConfidence.SpecialistReference,
            Coverage:
                ExobiologyOccurrenceCoverage.Partial,
            Notes:
                "Retained as a bounded Planet-A environmental candidate.")
    ];


    private static readonly IReadOnlyList<ExobiologyOccurrenceRule>
        ReadOnlyRules =
            Array.AsReadOnly(
                Rules);


    public static IReadOnlyList<ExobiologyOccurrenceRule> All =>
        ReadOnlyRules;


    // FM-031:
    //
    // A DSS-confirmed genus can only produce a genuinely bounded species/value
    // range when ARGUS owns complete specialist occurrence coverage for the
    // whole genus.
    //
    // The initial FM-031A research slice is intentionally incomplete.
    //
    // Therefore no genus is promoted here yet.
    //
    // Adding a genus to this set later is an evidence decision, not merely a
    // coding decision. Every relevant species and its occurrence paths must
    // first be represented and verified.

    private static readonly HashSet<ExobiologyGenus>
        CompleteGenusCoverage =
            new();


    public static bool IsGenusCoverageComplete(
        ExobiologyGenus genus)
    {
        if (!CompleteGenusCoverage.Contains(
                genus))
        {
            return false;
        }


        ExobiologyOccurrenceRule[] genusRules =
            Rules
                .Where(
                    rule =>
                        rule.Genus ==
                        genus)
                .ToArray();


        return
            genusRules.Length > 0 &&
            genusRules.All(
                rule =>
                    rule.Coverage ==
                    ExobiologyOccurrenceCoverage.Complete);
    }


    public static IReadOnlyList<ExobiologyOccurrenceMatch> Evaluate(
        BodyEnvironmentFacts body,
        ExobiologyGenus? genus = null)
    {
        ArgumentNullException.ThrowIfNull(
            body);


        return Rules
            .Where(
                rule =>
                    !genus.HasValue ||
                    rule.Genus ==
                        genus.Value)
            .Select(
                rule =>
                    EvaluateRule(
                        body,
                        rule))
            .ToArray();
    }


    private static ExobiologyOccurrenceMatch EvaluateRule(
        BodyEnvironmentFacts body,
        ExobiologyOccurrenceRule rule)
    {
        if (rule.ConditionSets is { Count: > 0 })
        {
            ExobiologyOccurrenceConditionEvaluation evaluation =
                ExobiologyOccurrenceConditionEvaluator.EvaluateAny(
                    body,
                    rule.ConditionSets,
                    rule.Coverage);


            return new ExobiologyOccurrenceMatch(
                Rule:
                    rule,
                Status:
                    evaluation.Status,
                MissingFacts:
                    evaluation.MissingFacts);
        }


        var missingFacts =
            new List<string>();


        if (rule.AtmosphereTypes.Count > 0)
        {
            if (string.IsNullOrWhiteSpace(
                    body.AtmosphereType))
            {
                missingFacts.Add(
                    nameof(
                        body.AtmosphereType));
            }
            else if (!rule.AtmosphereTypes.Any(
                         candidate =>
                             candidate.Equals(
                                 body.AtmosphereType,
                                 StringComparison.OrdinalIgnoreCase)))
            {
                return NonMatch(
                    rule);
            }
        }


        if (rule.PlanetClasses.Count > 0)
        {
            if (string.IsNullOrWhiteSpace(
                    body.PlanetClass))
            {
                missingFacts.Add(
                    nameof(
                        body.PlanetClass));
            }
            else if (!rule.PlanetClasses.Any(
                         candidate =>
                             candidate.Equals(
                                 body.PlanetClass,
                                 StringComparison.OrdinalIgnoreCase)))
            {
                return NonMatch(
                    rule);
            }
        }


        if (rule.MinimumSurfaceTemperatureExclusiveK.HasValue)
        {
            if (!body.SurfaceTemperature.HasValue)
            {
                missingFacts.Add(
                    nameof(
                        body.SurfaceTemperature));
            }
            else if (
                body.SurfaceTemperature.Value <=
                rule.MinimumSurfaceTemperatureExclusiveK.Value)
            {
                return NonMatch(
                    rule);
            }
        }


        if (rule.MaximumSurfaceGravityG.HasValue)
        {
            if (!body.SurfaceGravity.HasValue)
            {
                missingFacts.Add(
                    nameof(
                        body.SurfaceGravity));
            }
            else
            {
                double gravityG =
                    body.SurfaceGravity.Value /
                    StandardGravityMetersPerSecondSquared;


                if (
                    gravityG >
                    rule.MaximumSurfaceGravityG.Value)
                {
                    return NonMatch(
                        rule);
                }
            }
        }


        return new ExobiologyOccurrenceMatch(
            Rule:
                rule,
            Status:
                missingFacts.Count == 0
                    ? ExobiologyOccurrenceMatchStatus.Eligible
                    : ExobiologyOccurrenceMatchStatus.Indeterminate,
            MissingFacts:
                missingFacts.ToArray());
    }


    private static ExobiologyOccurrenceMatch NonMatch(
        ExobiologyOccurrenceRule rule)
    {
        // A failed partial rule only proves:
        //
        //     this particular known occurrence path did not match.
        //
        // It does NOT prove:
        //
        //     this organism is impossible here.
        //
        // Only explicitly Complete specialist coverage earns the stronger
        // Ineligible conclusion.

        return new ExobiologyOccurrenceMatch(
            Rule:
                rule,
            Status:
                rule.Coverage ==
                    ExobiologyOccurrenceCoverage.Complete
                        ? ExobiologyOccurrenceMatchStatus.Ineligible
                        : ExobiologyOccurrenceMatchStatus.Indeterminate,
            MissingFacts:
                Array.Empty<string>());
    }
}
