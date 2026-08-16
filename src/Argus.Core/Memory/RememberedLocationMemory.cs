namespace Argus.Core.Memory;

/// <summary>
/// FM-049.
///
/// Semantic owner of explicitly remembered locations.
///
/// Supports explicitly remembered system identities and explicitly selected body
/// identities.
///
/// System and body scopes remain distinct stable identities.
///
/// A selected body does not become Commander current-location State and does
/// not imply physical presence, navigation authority, or unfinished business.
///
/// This class owns:
///
/// - stable-identity duplicate suppression;
/// - accepted creation order of retained pins;
/// - bounded removal of the most recently created pin;
/// - retained remembered-location semantics.
///
/// It does not interpret Commander language, resolve factual referents, persist
/// bytes, perform Judgement, communicate, navigate or grant authority.
/// </summary>
public sealed class RememberedLocationMemory
{
    private readonly List<RememberedLocation> _locations =
        new();


    public IReadOnlyList<RememberedLocation> Locations =>
        _locations.AsReadOnly();


    /// <summary>
    /// Attempts to remember one system.
    ///
    /// False means that stable system identity is already remembered.
    ///
    /// A duplicate request leaves the existing remembered record unchanged.
    /// Distinct remembered systems coexist.
    /// </summary>
    public bool TryRememberSystem(
        long systemAddress,
        string? systemName,
        DateTimeOffset rememberedAtUtc)
    {
        foreach (RememberedLocation existing in _locations)
        {
            if (
                existing.SystemAddress ==
                    systemAddress &&
                !existing.BodyId.HasValue
            )
            {
                return false;
            }
        }


        _locations.Add(
            new RememberedLocation(
                SystemAddress:
                    systemAddress,
                BodyId:
                    null,
                Label:
                    NormalizeLabel(
                        systemName),
                RememberedAtUtc:
                    rememberedAtUtc.ToUniversalTime()));


        return true;
    }


    /// <summary>
    /// Attempts to remember one body inside one system.
    ///
    /// Stable identity is the pair SystemAddress + BodyId.
    ///
    /// False means that exact body identity is already remembered.
    ///
    /// A system-scoped record for the same system is a different Memory and
    /// may coexist with body-scoped records.
    /// </summary>
    public bool TryRememberBody(
        long systemAddress,
        int bodyId,
        string? bodyName,
        DateTimeOffset rememberedAtUtc)
    {
        foreach (RememberedLocation existing in _locations)
        {
            if (
                existing.SystemAddress ==
                    systemAddress &&
                existing.BodyId ==
                    bodyId
            )
            {
                return false;
            }
        }


        _locations.Add(
            new RememberedLocation(
                SystemAddress:
                    systemAddress,
                BodyId:
                    bodyId,
                Label:
                    NormalizeLabel(
                        bodyName),
                RememberedAtUtc:
                    rememberedAtUtc.ToUniversalTime()));


        return true;
    }


    /// <summary>
    /// Attempts to forget exactly one pin: the most recently successfully
    /// created remembered-location entry.
    ///
    /// Duplicate remember requests do not change this ordering because they do
    /// not create or rewrite a record.
    ///
    /// False means no remembered-location pins exist.
    /// </summary>
    public bool TryForgetLast(
        out RememberedLocation? forgotten)
    {
        if (_locations.Count == 0)
        {
            forgotten =
                null;

            return false;
        }


        int index =
            _locations.Count - 1;

        forgotten =
            _locations[index];

        _locations.RemoveAt(
            index);


        return true;
    }


    internal static RememberedLocationMemory Restore(
        IEnumerable<RememberedLocation> locations)
    {
        ArgumentNullException.ThrowIfNull(
            locations);


        var memory =
            new RememberedLocationMemory();


        memory._locations.AddRange(
            locations);


        return memory;
    }


    private static string? NormalizeLabel(
        string? label)
    {
        if (
            string.IsNullOrWhiteSpace(
                label) ||
            string.Equals(
                label,
                "Unknown",
                StringComparison.Ordinal)
        )
        {
            return null;
        }


        return
            label.Trim();
    }
}
