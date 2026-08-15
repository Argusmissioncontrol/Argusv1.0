using System.Globalization;
using Argus.Core.Cognition.Concepts;

namespace Argus.Core.Cognition.Communication;

/// <summary>
/// Operation COMMUNICATION:
///
/// Expresses resolved factual information for the Commander.
///
/// This component receives already-resolved meaning.
/// It does not interpret language, access Commander State or Knowledge,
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


        if (
            resolution.Subject ==
            InformationSubject.UnsoldExobiologyExpectedBaseValue)
        {
            return ExpressUnsoldExobiologyValue(
                resolution);
        }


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


    private static string ExpressUnsoldExobiologyValue(
        InformationResolution resolution)
    {
        if (
            !resolution.IsAvailable ||
            !resolution.ExpectedCatalogueBaseValue.HasValue)
        {
            return "Exact unsold exobiology value is unavailable.";
        }


        if (resolution.HoldingCount == 0)
        {
            return "We don't currently have any completed unsold exobiology data.";
        }


        string value =
            resolution.ExpectedCatalogueBaseValue.Value
                .ToString(
                    "N0",
                    CultureInfo.InvariantCulture);


        return
            $"We're sitting on {value} credits in catalogue base value, before bonuses.";
    }
}
