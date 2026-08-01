using Argus.Core.Cognition.Concepts;

namespace Argus.Core.Cognition.Information;

/// <summary>
/// Operation INFORMATION RESOLUTION:
///
/// Resolves understood information requests against
/// authoritative ARGUS state.
///
/// This component retrieves factual meaning only.
///
/// It does not interpret Commander language.
/// It does not perform operational judgement.
/// It does not generate dialogue or presentation text.
///
/// Additional resolution rules should be introduced only
/// when accepted conversation scenarios require them.
/// </summary>
public sealed class InformationResolver
{
    public InformationResolution Resolve(
        InformationSubject subject,
        CommanderState state)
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
                return new InformationResolution(
                    Subject: subject,
                    IsAvailable: false,
                    Completed: 0,
                    Required: 0,
                    Remaining: 0);
            }

            return new InformationResolution(
                Subject: subject,
                IsAvailable: true,
                Completed: progress.Completed,
                Required: progress.Required,
                Remaining: progress.Remaining);
        }

        return new InformationResolution(
            Subject: InformationSubject.Unknown,
            IsAvailable: false,
            Completed: 0,
            Required: 0,
            Remaining: 0);
    }
}
