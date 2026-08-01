namespace Argus.Core.Cognition.Understanding;

/// <summary>
/// Operation UNDERSTANDING:
///
/// Represents a Commander utterance exactly as received by ARGUS.
///
/// The utterance is intentionally unprocessed.
/// No interpretation or judgement has yet occurred.
///
/// Future sources may include:
/// - speech recognition
/// - typed chat
/// - future external interfaces
/// </summary>
public sealed record CommanderUtterance(
    string Text);