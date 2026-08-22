namespace Argus.Core.Cognition.Concepts;

/// <summary>
/// Operation COGNITIVE PIPELINE:
///
/// Represents the outcome returned by ARGUS Cognition.
///
/// A cognitive result may contain communication for the Commander,
/// an operational judgement, or both when future accepted scenarios
/// prove that combination necessary.
///
/// This contract does not execute actions and does not own
/// presentation.
/// </summary>
public sealed record CognitivePipelineResult(
    string? Communication,
    JudgementResult? Judgement)
{
    /// <summary>
    /// ARGUS-owned constraint describing whether downstream Expression may
    /// even consider natural wording for this established Communication.
    ///
    /// The default deliberately fails closed.
    ///
    /// Existing Cognition paths remain deterministic unless they explicitly
    /// earn CandidateForNaturalVariation through later evidence.
    /// </summary>
    public CommunicationExpressionEligibility ExpressionEligibility
    {
        get;
        init;
    } =
        CommunicationExpressionEligibility.DeterministicOnly;

    /// <summary>
    /// Authoritative structured information already resolved by ARGUS
    /// Cognition before Commander-facing wording is generated.
    ///
    /// This preserves factual meaning for downstream Expression without
    /// requiring Presentation or external model machinery to reconstruct
    /// meaning from the finished Communication string.
    ///
    /// Its presence does not grant natural-expression eligibility.
    /// Non-information and unclassified results remain null.
    /// </summary>
    public InformationResolution? ResolvedInformation
    {
        get;
        init;
    }
}