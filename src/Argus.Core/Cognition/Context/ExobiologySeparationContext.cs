namespace Argus.Core.Cognition.Context;

/// <summary>
/// Operation CODEX VII / RANGE:
///
/// ARGUS's current contextual understanding of genetic sample separation.
///
/// This is Context.
///
/// It answers:
///
///     How far have we travelled from the most recent live accepted sample,
///     relative to the known minimum separation rule?
///
/// It does not decide whether ARGUS should speak.
///
/// Judgement remains responsible for behavioural significance.
/// </summary>
public sealed record ExobiologySeparationContext(
    bool IsAvailable,
    ExobiologyGenus Genus,
    int CompletedSamples,
    int? RequiredDistanceMeters,
    double? SeparationDistanceMeters,
    double? RemainingDistanceMeters,
    bool? RequiredSeparationReached,
    bool TrackingStarted,
    bool BecameReady,
    string? BodyName)
{
    public static ExobiologySeparationContext Unavailable(
        ExobiologyGenus genus = ExobiologyGenus.Unknown,
        int completedSamples = 0)
    {
        return new ExobiologySeparationContext(
            IsAvailable:
                false,
            Genus:
                genus,
            CompletedSamples:
                completedSamples,
            RequiredDistanceMeters:
                null,
            SeparationDistanceMeters:
                null,
            RemainingDistanceMeters:
                null,
            RequiredSeparationReached:
                null,
            TrackingStarted:
                false,
            BecameReady:
                false,
            BodyName:
                null);
    }
}