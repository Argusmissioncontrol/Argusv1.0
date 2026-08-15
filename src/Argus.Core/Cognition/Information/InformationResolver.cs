using Argus.Core.Cognition.Concepts;

namespace Argus.Core.Cognition.Information;

/// <summary>
/// Operation INFORMATION RESOLUTION:
///
/// Resolves understood information requests against authoritative
/// ARGUS State and Knowledge.
///
/// This component retrieves factual meaning only.
///
/// It does not interpret Commander language.
/// It does not perform operational judgement.
/// It does not generate dialogue or presentation text.
/// </summary>
public sealed class InformationResolver
{
    public InformationResolution Resolve(
        InformationSubject subject,
        CommanderState state)
    {
        return Resolve(
            subject,
            state,
            unsoldBiologicalHoldings: null);
    }


    public InformationResolution Resolve(
        InformationSubject subject,
        CommanderState state,
        UnsoldBiologicalHoldingsKnowledge?
            unsoldBiologicalHoldings)
    {
        ArgumentNullException.ThrowIfNull(
            state);


        if (subject ==
            InformationSubject.ExobiologySampleProgress)
        {
            ExobiologySampleProgress progress =
                state.SampleProgress;

            if (!progress.IsKnown)
            {
                return Unavailable(
                    subject);
            }

            return new InformationResolution(
                Subject: subject,
                IsAvailable: true,
                Completed: progress.Completed,
                Required: progress.Required,
                Remaining: progress.Remaining);
        }


        if (subject ==
            InformationSubject.UnsoldExobiologyExpectedBaseValue)
        {
            if (unsoldBiologicalHoldings is null)
            {
                return Unavailable(
                    subject);
            }


            long? expectedBaseValue =
                unsoldBiologicalHoldings
                    .ExpectedCatalogueBaseValue;


            if (!expectedBaseValue.HasValue)
            {
                return new InformationResolution(
                    Subject: subject,
                    IsAvailable: false,
                    Completed: 0,
                    Required: 0,
                    Remaining: 0,
                    ExpectedCatalogueBaseValue: null,
                    HoldingCount:
                        unsoldBiologicalHoldings.Count);
            }


            return new InformationResolution(
                Subject: subject,
                IsAvailable: true,
                Completed: 0,
                Required: 0,
                Remaining: 0,
                ExpectedCatalogueBaseValue:
                    expectedBaseValue.Value,
                HoldingCount:
                    unsoldBiologicalHoldings.Count);
        }


        return Unavailable(
            InformationSubject.Unknown);
    }


    private static InformationResolution Unavailable(
        InformationSubject subject)
    {
        return new InformationResolution(
            Subject: subject,
            IsAvailable: false,
            Completed: 0,
            Required: 0,
            Remaining: 0);
    }
}
