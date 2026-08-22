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


    /// <summary>
    /// Produces an optional deterministic conversational rendering from
    /// already-resolved authoritative information.
    ///
    /// This does not replace the exact deterministic Expression returned by
    /// Express().
    ///
    /// The first earned policy is deliberately narrow:
    ///
    /// - only completed unsold exobiology catalogue base value;
    /// - only when the exact value is known and holdings are non-empty;
    /// - values below 10 million remain exact;
    /// - qualifying values may be rounded to the nearest whole million;
    /// - a result that would render as 1,000 million remains exact.
    ///
    /// The qualifying wording uses "about" only.
    ///
    /// Relational wording such as "almost", "nearly", "just under" and
    /// "a little over" is not authorised by this policy.
    ///
    /// External model machinery does not determine these boundaries.
    /// </summary>
    public string ExpressConversationalCandidate(
        InformationResolution resolution)
    {
        ArgumentNullException.ThrowIfNull(
            resolution);


        if (
            resolution.Subject !=
                InformationSubject.UnsoldExobiologyExpectedBaseValue ||
            !resolution.IsAvailable ||
            !resolution.ExpectedCatalogueBaseValue.HasValue ||
            resolution.HoldingCount == 0)
        {
            return Express(
                resolution);
        }


        long exactValue =
            resolution.ExpectedCatalogueBaseValue.Value;


        if (exactValue < 10_000_000L)
        {
            return Express(
                resolution);
        }


        const long oneMillion =
            1_000_000L;


        long roundedMillions =
            (long)Math.Round(
                exactValue / (decimal)oneMillion,
                0,
                MidpointRounding.AwayFromZero);


        if (roundedMillions >= 1_000L)
        {
            return Express(
                resolution);
        }


        string value =
            roundedMillions.ToString(
                "N0",
                CultureInfo.InvariantCulture);


        return
            $"We're sitting on about {value} million credits in catalogue base value, before bonuses.";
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
