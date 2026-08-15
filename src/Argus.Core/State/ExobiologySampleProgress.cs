namespace Argus.Core;

/// <summary>
/// Operation STATE OWNERSHIP:
///
/// Represents authoritative progress through the three-sample
/// exobiology collection cycle for the current species.
///
/// This is operational state, not presentation text.
///
/// CommanderBriefing is responsible for projecting this state
/// into display-friendly text such as "2 of 3".
/// </summary>
public sealed record ExobiologySampleProgress(
    int Completed,
    int Required)
{
    public static readonly ExobiologySampleProgress Unknown =
        new(0, 0);

    public int Remaining =>
        Math.Max(Required - Completed, 0);

    public bool IsKnown =>
        Required > 0;
}
