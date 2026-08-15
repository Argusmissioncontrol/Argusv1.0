namespace Argus.Core;

/// <summary>
/// Deterministically established Elite Dangerous Codex galactic region.
///
/// SystemAddress remains authoritative current-system State.
///
/// GalacticRegion is derived specialist world knowledge and is not stored
/// inside body-local environmental facts.
/// </summary>
public sealed record GalacticRegion(
    long SystemAddress,
    int RegionId,
    string RegionName);
