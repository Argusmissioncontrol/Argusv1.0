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

    /// <summary>
    /// Optional conversational Communication explicitly approved by ARGUS
    /// Core from the same authoritative resolved meaning.
    ///
    /// This is not model output and does not replace Communication.
    /// Its presence records bounded expressive latitude already established
    /// deterministically by ARGUS.
    ///
    /// Downstream model machinery may consider this representation only when
    /// ExpressionEligibility separately permits natural variation.
    /// </summary>
    public string? ApprovedConversationalCommunication
    {
        get;
        init;
    }

    /// <summary>
    /// Optional conversation-specific Judgement already completed by
    /// ARGUS Cognition.
    ///
    /// This preserves Brain-owned conversational authority and response
    /// scope across the pipeline boundary without turning either into
    /// dialogue or downstream model policy.
    ///
    /// Null fails closed: no conversational authority has been established.
    /// </summary>
    public ConversationJudgementResult? ConversationJudgement
    {
        get;
        init;
    }

    /// <summary>
    /// Optional structured conversational Communication already resolved
    /// by ARGUS Cognition.
    ///
    /// This is the semantic act ARGUS intends to communicate after
    /// Understanding and Judgement have completed.
    ///
    /// It is not Commander-facing prose and grants no model authority.
    ///
    /// Null fails closed: no conversational semantic act has been
    /// established for this result.
    /// </summary>
    public ConversationCommunication? ConversationCommunication
    {
        get;
        init;
    }
}