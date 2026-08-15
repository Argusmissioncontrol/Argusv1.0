namespace Argus.Core.Cognition.Perception;

/// <summary>
/// Factual navigation destination reported by Elite Dangerous
/// through Status.json.
///
/// Frontier reports the destination as:
///
/// - System
/// - Body
/// - Name
///
/// ARGUS preserves those identifiers as telemetry only.
///
/// This type does not claim the Commander is physically at this body,
/// infer why it is selected, create Memory, establish an objective,
/// or grant authority.
/// </summary>
public sealed record EliteStatusDestination(
    long SystemAddress,
    int BodyId,
    string? Name);
