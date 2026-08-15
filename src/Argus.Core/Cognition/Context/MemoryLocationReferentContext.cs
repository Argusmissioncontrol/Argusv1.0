namespace Argus.Core.Cognition.Context;

/// <summary>
/// Operation MEMORY REFERENT CONTEXT:
///
/// Represents one bounded factual location referent resolved from Commander
/// meaning plus authoritative State / live Perception evidence.
///
/// SystemAddress and BodyId are identities.
///
/// Label is descriptive metadata only.
///
/// Source preserves whether the resolved identity represents the current
/// Commander system or a selected navigation destination.
///
/// This Context does not create Memory, mutate Commander State, perform
/// Judgement, grant authority, navigate, persist data, or communicate.
/// </summary>
public sealed record MemoryLocationReferentContext
{
    private MemoryLocationReferentContext(
        long? systemAddress,
        int? bodyId,
        string? label,
        MemoryLocationReferentSource source)
    {
        SystemAddress =
            systemAddress;

        BodyId =
            bodyId;

        Label =
            label;

        Source =
            source;
    }


    public long? SystemAddress { get; }

    public int? BodyId { get; }

    public string? Label { get; }

    public MemoryLocationReferentSource Source { get; }


    public bool IsResolved =>
        SystemAddress.HasValue &&
        Source !=
            MemoryLocationReferentSource.Unknown;


    public bool IsBodyScoped =>
        IsResolved &&
        BodyId.HasValue;


    public static MemoryLocationReferentContext Unknown { get; } =
        new(
            systemAddress:
                null,
            bodyId:
                null,
            label:
                null,
            source:
                MemoryLocationReferentSource.Unknown);


    internal static MemoryLocationReferentContext CurrentSystem(
        long systemAddress,
        string? systemName)
    {
        return new MemoryLocationReferentContext(
            systemAddress,
            bodyId:
                null,
            systemName,
            MemoryLocationReferentSource.CurrentSystemState);
    }


    internal static MemoryLocationReferentContext
        SelectedNavigationBody(
            long systemAddress,
            int bodyId,
            string? bodyName)
    {
        return new MemoryLocationReferentContext(
            systemAddress,
            bodyId,
            bodyName,
            MemoryLocationReferentSource
                .SelectedNavigationDestination);
    }
}
