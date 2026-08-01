namespace Argus.Core.Cognition.Concepts;

/// <summary>
/// Operation JUDGEMENT:
///
/// Represents the possible decisions produced by the
/// Judgement Engine.
///
/// These outcomes intentionally describe decisions,
/// not dialogue.
///
/// Expression systems (text, voice, subtitles)
/// receive one of these outcomes and decide how
/// to communicate it.
///
/// Artificial intelligence may assist expression,
/// but it must never redefine the judgement itself.
/// </summary>
public enum JudgementOutcome
{
    Ignore,

    Observe,

    Remember,

    Prepare,

    Advise,

    Clarify,

    Act,

    Communicate,

    Interrupt,

    Defer,
    Refuse

}

