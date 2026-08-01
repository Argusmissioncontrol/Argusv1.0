using Argus.Core.Cognition.Concepts;

namespace Argus.Core.Cognition.Understanding;

/// <summary>
/// Operation UNDERSTANDING:
///
/// Transforms a Commander utterance into an interpreted intent.
///
/// The interpreter proposes meaning.
///
/// It does not perform judgement.
/// It does not validate operational reality.
/// It does not communicate.
///
/// Future implementations may use deterministic parsing,
/// local language models or hosted language models while
/// preserving the same output contract.
/// </summary>

/// <summary>
/// Operation UNDERSTANDING:
///
/// Transforms a Commander utterance into an interpreted intent.
///
/// The interpreter proposes meaning.
///
/// It does not perform judgement.
/// It does not validate operational reality.
/// It does not communicate.
///
/// Future implementations may use deterministic parsing,
/// local language models or hosted language models while
/// preserving the same output contract.
/// </summary>
public sealed class IntentInterpreter
{
    public IntentInterpretation Interpret(
        CommanderUtterance utterance)
    {
        ArgumentNullException.ThrowIfNull(
            utterance);

        if (utterance.Text.Equals(
                "dock",
                StringComparison.OrdinalIgnoreCase))
        {
            return new IntentInterpretation(
                CandidateIntent: CommanderIntent.Dock,
                Confidence: 1.0,
                TargetClarity: TargetClarity.Clear);
        }

        return new IntentInterpretation(
            CandidateIntent: CommanderIntent.Unknown,
            Confidence: 0.0,
            TargetClarity: TargetClarity.Ambiguous);
    }
}