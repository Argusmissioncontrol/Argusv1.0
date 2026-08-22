namespace Argus.Core.Cognition.Concepts;

/// <summary>
/// Operation UNDERSTANDING:
///
/// Identifies authoritative information the Commander is asking
/// ARGUS to provide.
///
/// This describes the subject of an information request only.
/// It is not an operational intent and grants no authority to act.
///
/// Additional subjects should be introduced only when accepted
/// conversation scenarios require them.
/// </summary>
public enum InformationSubject
{
    Unknown,
    ExobiologySampleProgress,
    UnsoldExobiologyExpectedBaseValue,
    BiologicalSweepMostSignals,
    BiologicalSweepClosestCandidate,
    BiologicalSweepBestHit
}
