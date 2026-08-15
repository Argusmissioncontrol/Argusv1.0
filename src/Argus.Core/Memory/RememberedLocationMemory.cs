namespace Argus.Core.Memory;

/// <summary>
/// FM-049.
///
/// Semantic owner of explicitly remembered locations.
///
/// This first implementation can create remembered systems only.
///
/// The underlying location record already preserves optional BodyId identity so
/// the accepted FM-049 system/body identity model does not need to be replaced
/// later. Body-scoped creation remains deliberately unavailable until ARGUS can
/// authoritatively fulfil the requested body semantics.
///
/// This class owns:
///
/// - stable-identity duplicate suppression;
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
