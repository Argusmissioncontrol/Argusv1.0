using Argus.Core.Cognition.Concepts;

namespace Argus.Core.Cognition.Communication;

/// <summary>
/// Expresses deterministic Judgement outcomes as Commander-facing
/// communication.
///
/// This layer owns wording, not judgement. It must not alter,
/// reinterpret, or invent the underlying cognitive conclusion.
///
/// Operation SYNAPSE / C-002:
/// Initial deterministic expression boundary. Future natural-language
/// generation may vary wording while preserving the same judgement.
/// </summary>
public sealed class JudgementExpression
{
    public string Express(
        JudgementResult judgement)
    {
        ArgumentNullException.ThrowIfNull(
            judgement);

        return judgement.Outcome switch
        {
            JudgementOutcome.Refuse =>
                "I can't do that from here.",

            _ =>
                string.Empty
        };
    }
}