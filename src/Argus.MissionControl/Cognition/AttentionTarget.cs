namespace Argus.MissionControl.Cognition;

/// <summary>
/// Operation JUDGEMENT:
///
/// Identifies what currently owns ARGUS's primary
/// cognitive attention.
///
/// Attention is exclusive.
///
/// While many observations may exist simultaneously,
/// judgement always begins from a primary focus.
/// </summary>
public enum AttentionTarget
{
    None,

    Commander,

    Safety,

    Navigation,

    Mission,

    Environment,

    Conversation
}