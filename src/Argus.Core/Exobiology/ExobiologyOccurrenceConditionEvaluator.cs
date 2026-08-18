namespace Argus.Core;

/// <summary>
/// Numeric specialist occurrence constraint.
///
/// Inclusive/exclusive boundaries are explicit because ARGUS must not guess
/// what a published biological threshold means.
/// </summary>
public sealed record ExobiologyNumericConstraint(
    double? Minimum = null,
    bool MinimumInclusive = true,
    double? Maximum = null,
    bool MaximumInclusive = true);


/// <summary>
/// Relationship between a biological occurrence path and Frontier volcanism
/// evidence.
/// </summary>
public enum ExobiologyVolcanismRequirement
{
    Unspecified,
    None,
    Any,
    ContainsAny
}


/// <summary>
/// One possible environmental occurrence path for a species.
///
/// Conditions inside this set are AND conditions.
///
/// Multiple sets supplied to EvaluateAny are OR alternatives.
///
/// Matching a condition set establishes specialist environmental eligibility.
/// It does not establish biological presence.
/// </summary>
public sealed record ExobiologyOccurrenceConditionSet
{
    public IReadOnlyList<string> AtmosphereTypes { get; init; } =
        Array.Empty<string>();

    public IReadOnlyList<string> ExcludedAtmosphereTypes { get; init; } =
        Array.Empty<string>();


    public IReadOnlyList<string> PlanetClasses { get; init; } =
        Array.Empty<string>();


    /// <summary>
    /// Allowed Elite Dangerous Codex galactic-region identifiers.
    ///
    /// Empty means this occurrence path has no represented region
    /// restriction.
    ///
    /// Region is external spatial knowledge and is not a body-local fact.
    /// </summary>
    public IReadOnlyList<int> GalacticRegionIds { get; init; } =
        Array.Empty<int>();

    /// <summary>
    /// Elite Dangerous Codex galactic-region identifiers explicitly excluded
    /// by this represented occurrence path.
    ///
    /// Empty means this occurrence path has no represented region exclusion.
    /// </summary>
    public IReadOnlyList<int> ExcludedGalacticRegionIds { get; init; } =
        Array.Empty<int>();


    /// <summary>
    /// Exact authoritative Elite system identity required by this
    /// represented occurrence path.
    ///
    /// Null means this path has no exact-system restriction.
    /// </summary>
    public long? RequiredSystemAddress { get; init; }

    /// <summary>
    /// Optional provenance attached to this individual occurrence path.
    ///
    /// These fields are descriptive Knowledge metadata only.
    ///
    /// The deterministic occurrence evaluator must never use provenance
    /// as biological eligibility evidence.
    ///
    /// Null means this path does not represent provenance more specifically
    /// than its containing occurrence rule.
    /// </summary>
    public string? ProvenanceSource { get; init; }


    public string? ProvenanceVersionOrDate { get; init; }


    public string? ProvenanceNotes { get; init; }


    public ExobiologyNumericConstraint? SurfaceTemperatureK { get; init; }


    public ExobiologyNumericConstraint? SurfaceGravityG { get; init; }


    /// <summary>
    /// Raw Frontier surface pressure in Pa.
    /// </summary>
    public ExobiologyNumericConstraint? SurfacePressurePa { get; init; }


    public ExobiologyVolcanismRequirement VolcanismRequirement { get; init; } =
        ExobiologyVolcanismRequirement.Unspecified;


    public IReadOnlyList<string> VolcanismContainsAny { get; init; } =
        Array.Empty<string>();


    public IReadOnlyDictionary<string, double>
        MinimumAtmosphereComponentPercent { get; init; } =
            new Dictionary<string, double>();
}


/// <summary>
/// Result of specialist environmental occurrence evaluation.
///
/// MissingFacts contains authoritative Frontier facts ARGUS still needs before
/// the supplied occurrence path can be resolved.
/// </summary>
public sealed record ExobiologyOccurrenceConditionEvaluation(
    ExobiologyOccurrenceMatchStatus Status,
    IReadOnlyList<string> MissingFacts);


/// <summary>
/// Pure specialist occurrence matching.
///
/// This component does not own:
///
/// - Frontier environmental truth;
/// - organism presence;
/// - DSS genus confirmation;
/// - value Judgement;
/// - behavioural significance;
/// - speech.
///
/// Complete coverage is allowed to conclude Ineligible only when every known
/// alternative path definitely fails.
///
/// Partial coverage always fails toward Indeterminate.
/// </summary>
public static class ExobiologyOccurrenceConditionEvaluator
{
    private const double StandardGravityMetersPerSecondSquared =
        9.80665;


    public static ExobiologyOccurrenceConditionEvaluation EvaluateAny(
        BodyEnvironmentFacts body,
        IReadOnlyList<ExobiologyOccurrenceConditionSet> conditionSets,
        ExobiologyOccurrenceCoverage coverage)
    {
        ArgumentNullException.ThrowIfNull(
            body);


        return EvaluateAny(
            new ExobiologyOccurrenceContext(
                Body:
                    body,
                GalacticRegion:
                    null),
            conditionSets,
            coverage);
    }


    public static ExobiologyOccurrenceConditionEvaluation EvaluateAny(
        ExobiologyOccurrenceContext context,
        IReadOnlyList<ExobiologyOccurrenceConditionSet> conditionSets,
        ExobiologyOccurrenceCoverage coverage)
    {
        ArgumentNullException.ThrowIfNull(
            context);

        ArgumentNullException.ThrowIfNull(
            conditionSets);


        if (conditionSets.Count == 0)
        {
            return new ExobiologyOccurrenceConditionEvaluation(
                ExobiologyOccurrenceMatchStatus.Indeterminate,
                new[]
                {
                    "SpecialistConditionSets"
                });
        }


        ExobiologyOccurrenceConditionEvaluation[] evaluations =
            conditionSets
                .Select(
                    conditionSet =>
                        Evaluate(
                            context,
                            conditionSet))
                .ToArray();


        if (
            evaluations.Any(
                evaluation =>
                    evaluation.Status ==
                    ExobiologyOccurrenceMatchStatus.Eligible)
        )
        {
            return new ExobiologyOccurrenceConditionEvaluation(
                ExobiologyOccurrenceMatchStatus.Eligible,
                Array.Empty<string>());
        }


        ExobiologyOccurrenceConditionEvaluation[] unresolved =
            evaluations
                .Where(
                    evaluation =>
                        evaluation.Status ==
                        ExobiologyOccurrenceMatchStatus.Indeterminate)
                .ToArray();


        if (unresolved.Length > 0)
        {
            string[] missingFacts =
                unresolved
                    .SelectMany(
                        evaluation =>
                            evaluation.MissingFacts)
                    .Distinct(
                        StringComparer.Ordinal)
                    .OrderBy(
                        fact =>
                            fact,
                        StringComparer.Ordinal)
                    .ToArray();


            return new ExobiologyOccurrenceConditionEvaluation(
                ExobiologyOccurrenceMatchStatus.Indeterminate,
                missingFacts);
        }


        return new ExobiologyOccurrenceConditionEvaluation(
            coverage ==
                ExobiologyOccurrenceCoverage.Complete
                    ? ExobiologyOccurrenceMatchStatus.Ineligible
                    : ExobiologyOccurrenceMatchStatus.Indeterminate,
            Array.Empty<string>());
    }


    public static ExobiologyOccurrenceConditionEvaluation Evaluate(
        BodyEnvironmentFacts body,
        ExobiologyOccurrenceConditionSet conditionSet)
    {
        ArgumentNullException.ThrowIfNull(
            body);


        return Evaluate(
            new ExobiologyOccurrenceContext(
                Body:
                    body,
                GalacticRegion:
                    null),
            conditionSet);
    }


    public static ExobiologyOccurrenceConditionEvaluation Evaluate(
        ExobiologyOccurrenceContext context,
        ExobiologyOccurrenceConditionSet conditionSet)
    {
        ArgumentNullException.ThrowIfNull(
            context);

        ArgumentNullException.ThrowIfNull(
            context.Body);

        ArgumentNullException.ThrowIfNull(
            conditionSet);


        BodyEnvironmentFacts body =
            context.Body;


        var missingFacts =
            new List<string>();


        if (
            conditionSet.RequiredSystemAddress.HasValue &&
            body.Key.SystemAddress !=
                conditionSet.RequiredSystemAddress.Value
        )
        {
            return Ineligible();
        }

        if (conditionSet.GalacticRegionIds.Count > 0)
        {
            // Region knowledge is only valid for this body when it was
            // resolved from the same authoritative SystemAddress.
            //
            // A mismatched region is therefore unavailable evidence, not a
            // biological mismatch.

            if (
                context.GalacticRegion is null ||
                context.GalacticRegion.SystemAddress !=
                    body.Key.SystemAddress
            )
            {
                AddMissing(
                    missingFacts,
                    nameof(
                        ExobiologyOccurrenceContext.GalacticRegion));
            }
            else if (
                !conditionSet.GalacticRegionIds.Contains(
                    context.GalacticRegion.RegionId)
            )
            {
                return Ineligible();
            }
        }


        if (conditionSet.ExcludedGalacticRegionIds.Count > 0)
        {
            // Region knowledge is usable only when it belongs to this
            // authoritative system identity.
            if (
                context.GalacticRegion is null ||
                context.GalacticRegion.SystemAddress !=
                    body.Key.SystemAddress
            )
            {
                AddMissing(
                    missingFacts,
                    nameof(
                        ExobiologyOccurrenceContext.GalacticRegion));
            }
            else if (
                conditionSet.ExcludedGalacticRegionIds.Contains(
                    context.GalacticRegion.RegionId)
            )
            {
                return Ineligible();
            }
        }

        if (conditionSet.AtmosphereTypes.Count > 0)
        {
            if (body.AtmosphereType is null)
            {
                AddMissing(
                    missingFacts,
                    nameof(
                        body.AtmosphereType));
            }
            else if (
                !ContainsText(
                    conditionSet.AtmosphereTypes,
                    body.AtmosphereType)
            )
            {
                return Ineligible();
            }
        }


        if (conditionSet.ExcludedAtmosphereTypes.Count > 0)
        {
            if (body.AtmosphereType is null)
            {
                AddMissing(
                    missingFacts,
                    nameof(body.AtmosphereType));
            }
            else if (
                ContainsText(
                    conditionSet.ExcludedAtmosphereTypes,
                    body.AtmosphereType))
            {
                return Ineligible();
            }
        }

        if (conditionSet.PlanetClasses.Count > 0)
        {
            if (
                string.IsNullOrWhiteSpace(
                    body.PlanetClass) ||
                body.PlanetClass.Equals(
                    CommanderBriefing.Unknown,
                    StringComparison.OrdinalIgnoreCase)
            )
            {
                AddMissing(
                    missingFacts,
                    nameof(
                        body.PlanetClass));
            }
            else if (
                !ContainsText(
                    conditionSet.PlanetClasses,
                    body.PlanetClass)
            )
            {
                return Ineligible();
            }
        }


        if (
            EvaluateNumeric(
                body.SurfaceTemperature,
                nameof(
                    body.SurfaceTemperature),
                conditionSet.SurfaceTemperatureK,
                missingFacts) ==
            ExobiologyOccurrenceMatchStatus.Ineligible
        )
        {
            return Ineligible();
        }


        double? surfaceGravityG =
            body.SurfaceGravity.HasValue
                ? body.SurfaceGravity.Value /
                    StandardGravityMetersPerSecondSquared
                : null;


        if (
            EvaluateNumeric(
                surfaceGravityG,
                nameof(
                    body.SurfaceGravity),
                conditionSet.SurfaceGravityG,
                missingFacts) ==
            ExobiologyOccurrenceMatchStatus.Ineligible
        )
        {
            return Ineligible();
        }


        if (
            EvaluateNumeric(
                body.SurfacePressure,
                nameof(
                    body.SurfacePressure),
                conditionSet.SurfacePressurePa,
                missingFacts) ==
            ExobiologyOccurrenceMatchStatus.Ineligible
        )
        {
            return Ineligible();
        }


        if (
            EvaluateVolcanism(
                body,
                conditionSet,
                missingFacts) ==
            ExobiologyOccurrenceMatchStatus.Ineligible
        )
        {
            return Ineligible();
        }


        if (
            EvaluateAtmosphereComposition(
                body,
                conditionSet,
                missingFacts) ==
            ExobiologyOccurrenceMatchStatus.Ineligible
        )
        {
            return Ineligible();
        }


        return new ExobiologyOccurrenceConditionEvaluation(
            missingFacts.Count == 0
                ? ExobiologyOccurrenceMatchStatus.Eligible
                : ExobiologyOccurrenceMatchStatus.Indeterminate,
            missingFacts.ToArray());
    }


    private static ExobiologyOccurrenceMatchStatus EvaluateNumeric(
        double? value,
        string factName,
        ExobiologyNumericConstraint? constraint,
        List<string> missingFacts)
    {
        if (constraint is null)
        {
            return ExobiologyOccurrenceMatchStatus.Eligible;
        }


        if (!value.HasValue)
        {
            AddMissing(
                missingFacts,
                factName);

            return ExobiologyOccurrenceMatchStatus.Indeterminate;
        }


        if (constraint.Minimum.HasValue)
        {
            bool belowMinimum =
                constraint.MinimumInclusive
                    ? value.Value <
                        constraint.Minimum.Value
                    : value.Value <=
                        constraint.Minimum.Value;


            if (belowMinimum)
            {
                return ExobiologyOccurrenceMatchStatus.Ineligible;
            }
        }


        if (constraint.Maximum.HasValue)
        {
            bool aboveMaximum =
                constraint.MaximumInclusive
                    ? value.Value >
                        constraint.Maximum.Value
                    : value.Value >=
                        constraint.Maximum.Value;


            if (aboveMaximum)
            {
                return ExobiologyOccurrenceMatchStatus.Ineligible;
            }
        }


        return ExobiologyOccurrenceMatchStatus.Eligible;
    }


    private static ExobiologyOccurrenceMatchStatus EvaluateVolcanism(
        BodyEnvironmentFacts body,
        ExobiologyOccurrenceConditionSet conditionSet,
        List<string> missingFacts)
    {
        if (
            conditionSet.VolcanismRequirement ==
            ExobiologyVolcanismRequirement.Unspecified
        )
        {
            return ExobiologyOccurrenceMatchStatus.Eligible;
        }


        // NULL means ARGUS has not established the Frontier fact.
        //
        // Empty string is NOT missing. BodyEnvironmentKnowledge deliberately
        // preserves Volcanism="" as authoritative evidence for no volcanism.

        if (body.Volcanism is null)
        {
            AddMissing(
                missingFacts,
                nameof(
                    body.Volcanism));

            return ExobiologyOccurrenceMatchStatus.Indeterminate;
        }


        switch (conditionSet.VolcanismRequirement)
        {
            case ExobiologyVolcanismRequirement.None:
                return
                    body.Volcanism.Length == 0
                        ? ExobiologyOccurrenceMatchStatus.Eligible
                        : ExobiologyOccurrenceMatchStatus.Ineligible;


            case ExobiologyVolcanismRequirement.Any:
                return
                    body.Volcanism.Length > 0
                        ? ExobiologyOccurrenceMatchStatus.Eligible
                        : ExobiologyOccurrenceMatchStatus.Ineligible;


            case ExobiologyVolcanismRequirement.ContainsAny:
                if (
                    conditionSet.VolcanismContainsAny.Count == 0
                )
                {
                    AddMissing(
                        missingFacts,
                        "SpecialistVolcanismTerms");

                    return ExobiologyOccurrenceMatchStatus.Indeterminate;
                }


                return
                    conditionSet.VolcanismContainsAny.Any(
                        term =>
                            body.Volcanism.Contains(
                                term,
                                StringComparison.OrdinalIgnoreCase))
                        ? ExobiologyOccurrenceMatchStatus.Eligible
                        : ExobiologyOccurrenceMatchStatus.Ineligible;


            case ExobiologyVolcanismRequirement.Unspecified:
            default:
                return ExobiologyOccurrenceMatchStatus.Eligible;
        }
    }


    private static ExobiologyOccurrenceMatchStatus
        EvaluateAtmosphereComposition(
            BodyEnvironmentFacts body,
            ExobiologyOccurrenceConditionSet conditionSet,
            List<string> missingFacts)
    {
        if (
            conditionSet.MinimumAtmosphereComponentPercent.Count == 0
        )
        {
            return ExobiologyOccurrenceMatchStatus.Eligible;
        }


        // NULL means no Frontier composition evidence has been established.
        //
        // An empty array is authoritative evidence and therefore behaves like
        // a known composition containing zero percent of every requested gas.

        if (body.AtmosphereComposition is null)
        {
            AddMissing(
                missingFacts,
                nameof(
                    body.AtmosphereComposition));

            return ExobiologyOccurrenceMatchStatus.Indeterminate;
        }


        foreach (
            KeyValuePair<string, double> requirement in
            conditionSet.MinimumAtmosphereComponentPercent
        )
        {
            double observedPercent =
                body.AtmosphereComposition
                    .Where(
                        constituent =>
                            constituent.Name.Equals(
                                requirement.Key,
                                StringComparison.OrdinalIgnoreCase))
                    .Select(
                        constituent =>
                            constituent.Percent)
                    .DefaultIfEmpty(
                        0.0)
                    .Max();


            if (
                observedPercent <
                requirement.Value
            )
            {
                return ExobiologyOccurrenceMatchStatus.Ineligible;
            }
        }


        return ExobiologyOccurrenceMatchStatus.Eligible;
    }


    private static bool ContainsText(
        IReadOnlyList<string> candidates,
        string value)
    {
        return candidates.Any(
            candidate =>
                candidate.Equals(
                    value,
                    StringComparison.OrdinalIgnoreCase));
    }


    private static void AddMissing(
        List<string> missingFacts,
        string factName)
    {
        if (
            !missingFacts.Contains(
                factName,
                StringComparer.Ordinal)
        )
        {
            missingFacts.Add(
                factName);
        }
    }


    private static ExobiologyOccurrenceConditionEvaluation Ineligible()
    {
        return new ExobiologyOccurrenceConditionEvaluation(
            ExobiologyOccurrenceMatchStatus.Ineligible,
            Array.Empty<string>());
    }
}
