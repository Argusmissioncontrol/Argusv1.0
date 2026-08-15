using System.Globalization;
using System.Text.Json;

namespace Argus.Core;

/// <summary>
/// Stable Elite body identity used by environmental World Knowledge.
///
/// SystemAddress + BodyID are the authoritative correlation key.
///
/// This intentionally remains separate from BodyBiologyKey so introducing
/// environmental Knowledge does not force an unrelated biological refactor.
/// </summary>
public readonly record struct BodyEnvironmentKey(
    long SystemAddress,
    int BodyId);


/// <summary>
/// One atmosphere constituent exactly as supplied by Frontier Scan evidence.
///
/// No biological significance is inferred here.
/// </summary>
public sealed record AtmosphericConstituent(
    string Name,
    double Percent);


/// <summary>
/// Accepted environmental World Knowledge about one Elite planetary body.
///
/// These are journal facts.
///
/// They are not:
///
/// - Commander State;
/// - biological presence;
/// - organism prediction;
/// - value judgement;
/// - landing recommendation;
/// - Presentation.
///
/// Nullable values mean ARGUS has not established that fact.
///
/// For string fields, an empty string may itself be authoritative Frontier
/// evidence. For example, Volcanism="" must not silently become "Unknown".
/// </summary>
public sealed record BodyEnvironmentFacts(
    BodyEnvironmentKey Key,
    string BodyName,
    string PlanetClass,
    string? Atmosphere,
    string? AtmosphereType,
    IReadOnlyList<AtmosphericConstituent>? AtmosphereComposition,
    string? Volcanism,
    double? SurfaceTemperature,
    double? SurfaceGravity,
    double? SurfacePressure,
    bool? Landable,
    double? MassEM,
    double? Radius,
    DateTimeOffset? LatestObservedAtUtc)
{
    public bool HasAtmosphereCompositionEvidence =>
        AtmosphereComposition is not null;
}


/// <summary>
/// Owns authoritative planetary environmental World Knowledge reconstructed
/// from Frontier journal Scan events.
///
/// Operation EXOBIOLOGICAL OPPORTUNITY INTELLIGENCE:
///
/// This is the factual environmental side of the future biological-opportunity
/// join.
///
/// Scan
///     ->
/// BodyEnvironmentKnowledge
///
/// FSS / DSS
///     ->
/// BiologicalSurveyKnowledge
///
/// Those two World Knowledge domains may later be interpreted together by
/// specialist occurrence Understanding.
///
/// This component deliberately does not:
///
/// - infer biological eligibility;
/// - infer organism presence;
/// - predict species;
/// - calculate biological value;
/// - perform Judgement;
/// - mutate CommanderState;
/// - clear World Knowledge on Commander death.
///
/// Only planetary Scan events carrying PlanetClass are accepted.
///
/// Individual facts retain independent evidence freshness. This matters because
/// Frontier Scan snapshots may not expose every property in every observation.
///
/// Therefore an older event may establish a fact ARGUS does not yet know, but
/// it may not overwrite a newer established value for that same fact.
/// </summary>
public sealed class BodyEnvironmentKnowledge
{
    private readonly Dictionary<
        BodyEnvironmentKey,
        BodyEnvironmentEntry> _bodies =
            new();


    public IReadOnlyCollection<BodyEnvironmentFacts> Bodies =>
        _bodies.Values
            .Select(
                entry =>
                    entry.ToFacts())
            .ToArray();


    public BodyEnvironmentFacts? Find(
        long systemAddress,
        int bodyId)
    {
        var key =
            new BodyEnvironmentKey(
                systemAddress,
                bodyId);


        if (!_bodies.TryGetValue(
                key,
                out BodyEnvironmentEntry? entry))
        {
            return null;
        }


        return entry.ToFacts();
    }


    /// <summary>
    /// Observe Frontier journal evidence.
    ///
    /// Replaying overlapping history is safe.
    ///
    /// Timestamped newer evidence outranks older evidence for the same fact.
    ///
    /// Older evidence may still establish a fact that newer partial evidence
    /// never supplied.
    /// </summary>
    public void Observe(
        IEnumerable<string> journalLines)
    {
        foreach (string line in journalLines)
        {
            // Fast rejection before JSON parsing.
            //
            // "ScanOrganic" does not contain the exact JSON string token
            // "Scan", including its closing quote.

            if (line.IndexOf(
                    "\"Scan\"",
                    StringComparison.Ordinal) < 0)
            {
                continue;
            }


            JsonDocument document;


            try
            {
                document =
                    JsonDocument.Parse(
                        line);
            }
            catch (JsonException)
            {
                continue;
            }


            using (document)
            {
                JsonElement root =
                    document.RootElement;


                if (
                    !TryGetNonEmptyString(
                        root,
                        "event",
                        out string eventName) ||
                    !eventName.Equals(
                        "Scan",
                        StringComparison.Ordinal)
                )
                {
                    continue;
                }


                ProcessScan(
                    root);
            }
        }
    }


    private void ProcessScan(
        JsonElement root)
    {
        if (!TryGetBodyKey(
                root,
                out BodyEnvironmentKey key))
        {
            return;
        }


        // Scan is also used for stars.
        //
        // PlanetClass is the explicit planetary discriminator required by
        // this Knowledge owner.

        if (!TryGetNonEmptyString(
                root,
                "PlanetClass",
                out string planetClass))
        {
            return;
        }


        DateTimeOffset? observedAtUtc =
            GetObservedAtUtc(
                root);


        if (!_bodies.TryGetValue(
                key,
                out BodyEnvironmentEntry? entry))
        {
            entry =
                new BodyEnvironmentEntry(
                    key);

            _bodies[key] =
                entry;
        }


        bool acceptedAny =
            entry.PlanetClass.Accept(
                planetClass,
                observedAtUtc);


        if (TryGetNonEmptyString(
                root,
                "BodyName",
                out string bodyName))
        {
            acceptedAny |=
                entry.BodyName.Accept(
                    bodyName,
                    observedAtUtc);
        }


        if (TryGetString(
                root,
                "Atmosphere",
                out string atmosphere))
        {
            acceptedAny |=
                entry.Atmosphere.Accept(
                    atmosphere,
                    observedAtUtc);
        }


        if (TryGetString(
                root,
                "AtmosphereType",
                out string atmosphereType))
        {
            acceptedAny |=
                entry.AtmosphereType.Accept(
                    atmosphereType,
                    observedAtUtc);
        }


        if (TryReadAtmosphereComposition(
                root,
                out IReadOnlyList<AtmosphericConstituent>
                    atmosphereComposition))
        {
            acceptedAny |=
                entry.AtmosphereComposition.Accept(
                    atmosphereComposition,
                    observedAtUtc,
                    HaveSameAtmosphereComposition);
        }


        if (TryGetString(
                root,
                "Volcanism",
                out string volcanism))
        {
            acceptedAny |=
                entry.Volcanism.Accept(
                    volcanism,
                    observedAtUtc);
        }


        if (TryGetDouble(
                root,
                "SurfaceTemperature",
                out double surfaceTemperature))
        {
            acceptedAny |=
                entry.SurfaceTemperature.Accept(
                    surfaceTemperature,
                    observedAtUtc);
        }


        if (TryGetDouble(
                root,
                "SurfaceGravity",
                out double surfaceGravity))
        {
            acceptedAny |=
                entry.SurfaceGravity.Accept(
                    surfaceGravity,
                    observedAtUtc);
        }


        if (TryGetDouble(
                root,
                "SurfacePressure",
                out double surfacePressure))
        {
            acceptedAny |=
                entry.SurfacePressure.Accept(
                    surfacePressure,
                    observedAtUtc);
        }


        if (TryGetBool(
                root,
                "Landable",
                out bool landable))
        {
            acceptedAny |=
                entry.Landable.Accept(
                    landable,
                    observedAtUtc);
        }


        if (TryGetDouble(
                root,
                "MassEM",
                out double massEm))
        {
            acceptedAny |=
                entry.MassEM.Accept(
                    massEm,
                    observedAtUtc);
        }


        if (TryGetDouble(
                root,
                "Radius",
                out double radius))
        {
            acceptedAny |=
                entry.Radius.Accept(
                    radius,
                    observedAtUtc);
        }


        if (
            acceptedAny &&
            observedAtUtc.HasValue &&
            (
                !entry.LatestObservedAtUtc.HasValue ||
                observedAtUtc.Value >
                    entry.LatestObservedAtUtc.Value
            )
        )
        {
            entry.LatestObservedAtUtc =
                observedAtUtc;
        }
    }


    private static bool TryReadAtmosphereComposition(
        JsonElement root,
        out IReadOnlyList<AtmosphericConstituent> composition)
    {
        composition =
            Array.Empty<AtmosphericConstituent>();


        if (
            !root.TryGetProperty(
                "AtmosphereComposition",
                out JsonElement property) ||
            property.ValueKind !=
                JsonValueKind.Array)
        {
            return false;
        }


        var constituents =
            new List<AtmosphericConstituent>();


        foreach (JsonElement item in
                 property.EnumerateArray())
        {
            if (
                !TryGetNonEmptyString(
                    item,
                    "Name",
                    out string name) ||
                !TryGetDouble(
                    item,
                    "Percent",
                    out double percent)
            )
            {
                continue;
            }


            constituents.Add(
                new AtmosphericConstituent(
                    name,
                    percent));
        }


        composition =
            constituents
                .OrderBy(
                    constituent =>
                        constituent.Name,
                    StringComparer.Ordinal)
                .ThenBy(
                    constituent =>
                        constituent.Percent)
                .ToArray();


        // An explicitly supplied empty array is still evidence.
        return true;
    }


    private static bool HaveSameAtmosphereComposition(
        IReadOnlyList<AtmosphericConstituent> left,
        IReadOnlyList<AtmosphericConstituent> right)
    {
        if (left.Count != right.Count)
        {
            return false;
        }


        for (int index = 0;
             index < left.Count;
             index++)
        {
            if (
                !string.Equals(
                    left[index].Name,
                    right[index].Name,
                    StringComparison.Ordinal) ||
                left[index].Percent !=
                    right[index].Percent
            )
            {
                return false;
            }
        }


        return true;
    }


    private static bool TryGetBodyKey(
        JsonElement root,
        out BodyEnvironmentKey key)
    {
        key =
            default;


        if (
            !root.TryGetProperty(
                "SystemAddress",
                out JsonElement systemAddressProperty) ||
            !systemAddressProperty.TryGetInt64(
                out long systemAddress)
        )
        {
            return false;
        }


        if (
            !root.TryGetProperty(
                "BodyID",
                out JsonElement bodyIdProperty) ||
            !bodyIdProperty.TryGetInt32(
                out int bodyId)
        )
        {
            return false;
        }


        key =
            new BodyEnvironmentKey(
                systemAddress,
                bodyId);


        return true;
    }


    private static DateTimeOffset? GetObservedAtUtc(
        JsonElement root)
    {
        if (
            !TryGetNonEmptyString(
                root,
                "timestamp",
                out string timestamp) ||
            !DateTimeOffset.TryParse(
                timestamp,
                CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal |
                DateTimeStyles.AdjustToUniversal,
                out DateTimeOffset observedAtUtc)
        )
        {
            return null;
        }


        return observedAtUtc;
    }


    /// <summary>
    /// Reads a string property while preserving an explicitly supplied empty
    /// string.
    ///
    /// Some Frontier environmental fields use empty text as meaningful raw
    /// evidence, so this method must not silently convert that value to
    /// CommanderBriefing.Unknown.
    /// </summary>
    private static bool TryGetString(
        JsonElement root,
        string propertyName,
        out string value)
    {
        value =
            string.Empty;


        if (
            !root.TryGetProperty(
                propertyName,
                out JsonElement property) ||
            property.ValueKind !=
                JsonValueKind.String)
        {
            return false;
        }


        string? text =
            property.GetString();


        if (text is null)
        {
            return false;
        }


        value =
            text;


        return true;
    }


    private static bool TryGetNonEmptyString(
        JsonElement root,
        string propertyName,
        out string value)
    {
        value =
            string.Empty;


        if (!TryGetString(
                root,
                propertyName,
                out string text) ||
            string.IsNullOrWhiteSpace(
                text))
        {
            return false;
        }


        value =
            text;


        return true;
    }


    private static bool TryGetDouble(
        JsonElement root,
        string propertyName,
        out double value)
    {
        value =
            0.0;


        return
            root.TryGetProperty(
                propertyName,
                out JsonElement property) &&
            property.ValueKind ==
                JsonValueKind.Number &&
            property.TryGetDouble(
                out value);
    }


    private static bool TryGetBool(
        JsonElement root,
        string propertyName,
        out bool value)
    {
        value =
            false;


        if (!root.TryGetProperty(
                propertyName,
                out JsonElement property))
        {
            return false;
        }


        if (property.ValueKind ==
            JsonValueKind.True)
        {
            value =
                true;

            return true;
        }


        if (property.ValueKind ==
            JsonValueKind.False)
        {
            value =
                false;

            return true;
        }


        return false;
    }


    private sealed class BodyEnvironmentEntry
    {
        public BodyEnvironmentKey Key { get; }

        public ObservedFact<string> BodyName { get; } =
            new();

        public ObservedFact<string> PlanetClass { get; } =
            new();

        public ObservedFact<string> Atmosphere { get; } =
            new();

        public ObservedFact<string> AtmosphereType { get; } =
            new();

        public ObservedFact<IReadOnlyList<AtmosphericConstituent>>
            AtmosphereComposition { get; } =
                new();

        public ObservedFact<string> Volcanism { get; } =
            new();

        public ObservedFact<double> SurfaceTemperature { get; } =
            new();

        public ObservedFact<double> SurfaceGravity { get; } =
            new();

        public ObservedFact<double> SurfacePressure { get; } =
            new();

        public ObservedFact<bool> Landable { get; } =
            new();

        public ObservedFact<double> MassEM { get; } =
            new();

        public ObservedFact<double> Radius { get; } =
            new();

        public DateTimeOffset? LatestObservedAtUtc { get; set; }


        public BodyEnvironmentEntry(
            BodyEnvironmentKey key)
        {
            Key =
                key;
        }


        public BodyEnvironmentFacts ToFacts()
        {
            return new BodyEnvironmentFacts(
                Key,
                BodyName.HasValue
                    ? BodyName.Value
                    : CommanderBriefing.Unknown,
                PlanetClass.HasValue
                    ? PlanetClass.Value
                    : CommanderBriefing.Unknown,
                Atmosphere.HasValue
                    ? Atmosphere.Value
                    : null,
                AtmosphereType.HasValue
                    ? AtmosphereType.Value
                    : null,
                AtmosphereComposition.HasValue
                    ? AtmosphereComposition.Value.ToArray()
                    : null,
                Volcanism.HasValue
                    ? Volcanism.Value
                    : null,
                SurfaceTemperature.HasValue
                    ? SurfaceTemperature.Value
                    : null,
                SurfaceGravity.HasValue
                    ? SurfaceGravity.Value
                    : null,
                SurfacePressure.HasValue
                    ? SurfacePressure.Value
                    : null,
                Landable.HasValue
                    ? Landable.Value
                    : null,
                MassEM.HasValue
                    ? MassEM.Value
                    : null,
                Radius.HasValue
                    ? Radius.Value
                    : null,
                LatestObservedAtUtc);
        }
    }


    private sealed class ObservedFact<T>
    {
        public bool HasValue { get; private set; }

        public T Value { get; private set; } =
            default!;

        public DateTimeOffset? ObservedAtUtc { get; private set; }


        public bool Accept(
            T incomingValue,
            DateTimeOffset? incomingObservedAtUtc,
            Func<T, T, bool>? equals = null)
        {
            if (!HasValue)
            {
                Set(
                    incomingValue,
                    incomingObservedAtUtc);

                return true;
            }


            if (
                incomingObservedAtUtc.HasValue &&
                !ObservedAtUtc.HasValue
            )
            {
                Set(
                    incomingValue,
                    incomingObservedAtUtc);

                return true;
            }


            if (!incomingObservedAtUtc.HasValue)
            {
                return false;
            }


            if (
                ObservedAtUtc.HasValue &&
                incomingObservedAtUtc.Value <
                    ObservedAtUtc.Value
            )
            {
                return false;
            }


            bool sameMeaning =
                equals is null
                    ? EqualityComparer<T>.Default.Equals(
                        Value,
                        incomingValue)
                    : equals(
                        Value,
                        incomingValue);


            // Even identical newer evidence advances evidence freshness.
            //
            // Meaning remains unchanged, but the newer observation is still
            // legitimate Frontier evidence.

            if (
                !sameMeaning ||
                incomingObservedAtUtc.Value >=
                    ObservedAtUtc!.Value
            )
            {
                Set(
                    incomingValue,
                    incomingObservedAtUtc);

                return true;
            }


            return false;
        }


        private void Set(
            T value,
            DateTimeOffset? observedAtUtc)
        {
            Value =
                value;

            ObservedAtUtc =
                observedAtUtc;

            HasValue =
                true;
        }
    }
}
