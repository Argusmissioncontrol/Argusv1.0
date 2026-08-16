namespace Argus.Core.Cognition.Communication;

/// <summary>
/// Expresses the already-established outcome of a remembered-location request.
///
/// Cognition supplies an already-resolved stable identity and the outcome
/// returned by durable Memory.
///
/// Expression owns wording only.
///
/// It does not interpret Commander language, resolve a target, inspect game
/// state, decide persistence success, perform Judgement, navigate, or grant
/// authority.
///
/// A future language model may vary the wording while preserving the exact
/// target identity and Memory outcome supplied here.
/// </summary>
public sealed class LocationMemoryExpression
{
    public string Express(
        long systemAddress,
        int? bodyId,
        string? label,
        bool created)
    {
        string target =
            DescribeTarget(
                systemAddress,
                bodyId,
                label);


        return created
            ? $"Got it. I've pinned {target}."
            : $"{target} is already pinned.";
    }


    public string ExpressForgotten(
        long systemAddress,
        int? bodyId,
        string? label)
    {
        string target =
            DescribeTarget(
                systemAddress,
                bodyId,
                label);


        return
            $"Removed {target} from your pins.";
    }


    public string ExpressNoPins()
    {
        return
            "You don't have any pinned locations.";
    }


    private static string DescribeTarget(
        long systemAddress,
        int? bodyId,
        string? label)
    {
        if (!string.IsNullOrWhiteSpace(
                label))
        {
            return label.Trim();
        }


        if (bodyId.HasValue)
        {
            return
                $"body {bodyId.Value} in system {systemAddress}";
        }


        return
            $"system {systemAddress}";
    }
}
