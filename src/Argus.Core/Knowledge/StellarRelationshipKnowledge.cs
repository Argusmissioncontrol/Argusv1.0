using System.Text.Json;

namespace Argus.Core;

/// <summary>
/// CODEX-02:
///
/// Retains bounded authoritative stellar/body relationship World Knowledge
/// from Frontier Scan evidence.
///
/// This owner preserves:
///
/// - ordered Frontier Parents hierarchy;
/// - body SemiMajorAxis where Frontier supplied it;
/// - stellar StarType;
/// - stellar Luminosity.
///
/// It does not:
///
/// - reinterpret DistanceFromArrivalLS as parent-star distance;
/// - decide biological occurrence;
/// - define disputed specialist thresholds;
/// - perform Judgement;
/// - communicate;
/// - invent missing parent or stellar evidence.
///
/// SystemAddress + BodyID is the stable correlation identity.
/// </summary>
public sealed class StellarRelationshipKnowledge
{
    private readonly Dictionary<
        (long SystemAddress, int BodyId),
        BodyRelationshipFact> _relationships =
            new();

    private readonly Dictionary<
        (long SystemAddress, int BodyId),
        StellarBodyFact> _stars =
            new();


    public IReadOnlyCollection<BodyRelationshipFact> Relationships =>
        new List<BodyRelationshipFact>(
            _relationships.Values);


    public IReadOnlyCollection<StellarBodyFact> Stars =>
        new List<StellarBodyFact>(
            _stars.Values);


    public BodyRelationshipFact? FindBody(
        long systemAddress,
        int bodyId)
    {
        return _relationships.TryGetValue(
            (systemAddress, bodyId),
            out BodyRelationshipFact? fact)
                ? fact
                : null;
    }


    public StellarBodyFact? FindStar(
        long systemAddress,
        int bodyId)
    {
        return _stars.TryGetValue(
            (systemAddress, bodyId),
            out StellarBodyFact? fact)
                ? fact
                : null;
    }


    public StellarRelationshipResolution? ResolveNearestStellarAncestor(
        long systemAddress,
        int bodyId)
    {
        BodyRelationshipFact? body =
            FindBody(
                systemAddress,
                bodyId);

        if (body is null)
        {
            return null;
        }


        BodyParentReference? stellarAncestor =
            body.Parents.FirstOrDefault(
                parent =>
                    parent.Type.Equals(
                        "Star",
                        StringComparison.OrdinalIgnoreCase));

        if (stellarAncestor is null)
        {
            return null;
        }


        StellarBodyFact? star =
            FindStar(
                systemAddress,
                stellarAncestor.BodyId);

        if (star is null)
        {
            return null;
        }


        BodyRelationshipFact? immediatePlanetaryParent =
            null;

        BodyParentReference? immediateParent =
            body.Parents.FirstOrDefault();

        if (
            immediateParent is not null &&
            immediateParent.Type.Equals(
                "Planet",
                StringComparison.OrdinalIgnoreCase)
        )
        {
            immediatePlanetaryParent =
                FindBody(
                    systemAddress,
                    immediateParent.BodyId);
        }


        return new StellarRelationshipResolution(
            Body:
                body,
            StellarAncestor:
                stellarAncestor,
            Star:
                star,
            ImmediatePlanetaryParent:
                immediatePlanetaryParent);
    }


    public void Observe(
        IEnumerable<string> journalLines)
    {
        ArgumentNullException.ThrowIfNull(
            journalLines);


        foreach (string line in journalLines)
        {
            if (
                line.IndexOf(
                    "Scan",
                    StringComparison.Ordinal) < 0
            )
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
                    !TryGetString(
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


                if (
                    !root.TryGetProperty(
                        "SystemAddress",
                        out JsonElement systemAddressProperty) ||
                    !systemAddressProperty.TryGetInt64(
                        out long systemAddress) ||
                    !root.TryGetProperty(
                        "BodyID",
                        out JsonElement bodyIdProperty) ||
                    !bodyIdProperty.TryGetInt32(
                        out int bodyId)
                )
                {
                    continue;
                }


                DateTimeOffset? observedAtUtc =
                    GetObservedAtUtc(
                        root);

                string bodyName =
                    TryGetString(
                        root,
                        "BodyName",
                        out string parsedBodyName)
                            ? parsedBodyName
                            : string.Empty;


                if (
                    root.TryGetProperty(
                        "Parents",
                        out JsonElement parentsProperty) &&
                    parentsProperty.ValueKind ==
                        JsonValueKind.Array
                )
                {
                    IReadOnlyList<BodyParentReference> parents =
                        ParseParents(
                            parentsProperty);

                    double? semiMajorAxis =
                        TryGetDouble(
                            root,
                            "SemiMajorAxis",
                            out double parsedSemiMajorAxis)
                                ? parsedSemiMajorAxis
                                : null;

                    UpsertRelationship(
                        new BodyRelationshipFact(
                            SystemAddress:
                                systemAddress,
                            BodyId:
                                bodyId,
                            BodyName:
                                bodyName,
                            Parents:
                                parents,
                            SemiMajorAxis:
                                semiMajorAxis,
                            ObservedAtUtc:
                                observedAtUtc));
                }


                if (
                    TryGetString(
                        root,
                        "StarType",
                        out string starType)
                )
                {
                    string? luminosity =
                        TryGetString(
                            root,
                            "Luminosity",
                            out string parsedLuminosity)
                                ? parsedLuminosity
                                : null;

                    UpsertStar(
                        new StellarBodyFact(
                            SystemAddress:
                                systemAddress,
                            BodyId:
                                bodyId,
                            BodyName:
                                bodyName,
                            StarType:
                                starType,
                            Luminosity:
                                luminosity,
                            ObservedAtUtc:
                                observedAtUtc));
                }
            }
        }
    }


    private void UpsertRelationship(
        BodyRelationshipFact incoming)
    {
        var key =
            (
                incoming.SystemAddress,
                incoming.BodyId
            );

        if (
            _relationships.TryGetValue(
                key,
                out BodyRelationshipFact? existing) &&
            IsOlder(
                incoming.ObservedAtUtc,
                existing.ObservedAtUtc)
        )
        {
            return;
        }


        _relationships[key] =
            incoming;
    }


    private void UpsertStar(
        StellarBodyFact incoming)
    {
        var key =
            (
                incoming.SystemAddress,
                incoming.BodyId
            );

        if (
            _stars.TryGetValue(
                key,
                out StellarBodyFact? existing) &&
            IsOlder(
                incoming.ObservedAtUtc,
                existing.ObservedAtUtc)
        )
        {
            return;
        }


        _stars[key] =
            incoming;
    }


    private static bool IsOlder(
        DateTimeOffset? incoming,
        DateTimeOffset? existing)
    {
        if (
            existing.HasValue &&
            !incoming.HasValue
        )
        {
            return true;
        }

        if (
            incoming.HasValue &&
            existing.HasValue
        )
        {
            return
                incoming.Value <
                existing.Value;
        }

        return false;
    }


    private static IReadOnlyList<BodyParentReference> ParseParents(
        JsonElement parentsProperty)
    {
        var parents =
            new List<BodyParentReference>();


        foreach (
            JsonElement parentElement in
                parentsProperty.EnumerateArray()
        )
        {
            if (
                parentElement.ValueKind !=
                    JsonValueKind.Object
            )
            {
                continue;
            }


            foreach (
                JsonProperty property in
                    parentElement.EnumerateObject()
            )
            {
                if (
                    property.Value.TryGetInt32(
                        out int bodyId)
                )
                {
                    parents.Add(
                        new BodyParentReference(
                            Type:
                                property.Name,
                            BodyId:
                                bodyId));
                }
            }
        }


        return parents;
    }


    private static DateTimeOffset? GetObservedAtUtc(
        JsonElement root)
    {
        if (
            !TryGetString(
                root,
                "timestamp",
                out string timestampText) ||
            !DateTimeOffset.TryParse(
                timestampText,
                out DateTimeOffset timestamp)
        )
        {
            return null;
        }


        return timestamp;
    }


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
                JsonValueKind.String
        )
        {
            return false;
        }


        string? parsed =
            property.GetString();

        if (string.IsNullOrWhiteSpace(
                parsed))
        {
            return false;
        }


        value =
            parsed;

        return true;
    }


    private static bool TryGetDouble(
        JsonElement root,
        string propertyName,
        out double value)
    {
        value =
            default;


        return
            root.TryGetProperty(
                propertyName,
                out JsonElement property) &&
            property.TryGetDouble(
                out value);
    }
}


public sealed record BodyParentReference(
    string Type,
    int BodyId);


public sealed record BodyRelationshipFact(
    long SystemAddress,
    int BodyId,
    string BodyName,
    IReadOnlyList<BodyParentReference> Parents,
    double? SemiMajorAxis,
    DateTimeOffset? ObservedAtUtc);


public sealed record StellarBodyFact(
    long SystemAddress,
    int BodyId,
    string BodyName,
    string StarType,
    string? Luminosity,
    DateTimeOffset? ObservedAtUtc);


public sealed record StellarRelationshipResolution(
    BodyRelationshipFact Body,
    BodyParentReference StellarAncestor,
    StellarBodyFact Star,
    BodyRelationshipFact? ImmediatePlanetaryParent);