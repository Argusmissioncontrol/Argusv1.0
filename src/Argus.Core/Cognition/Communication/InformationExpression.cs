using Argus.Core.Cognition.Concepts;

namespace Argus.Core.Cognition.Communication;

/// <summary>
/// Operation COMMUNICATION:
///
/// Expresses resolved factual information for the Commander.
///
/// This component receives already-resolved meaning.
/// It does not interpret language, access Commander state,
/// perform judgement, or discover facts.
///
/// Expression may later support personality, contextual variation,
/// and speech while preserving the factual resolution beneath it.
/// </summary>
public sealed class InformationExpression
{
    public string Express(
        InformationResolution resolution)
    {
        ArgumentNullException.ThrowIfNull(
            resolution);

        if (!resolution.IsAvailable)
        {
            return "Information unavailable.";
        }

        if (resolution.Subject ==
            InformationSubject.ExobiologySampleProgress)
        {
            if (resolution.Remaining == 1)
            {
                return "One sample remaining.";
            }

            return $"{resolution.Remaining} samples remaining.";
        }

        return "Information unavailable.";
    }
}