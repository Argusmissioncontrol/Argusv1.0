namespace Argus.Core.Cognition.Concepts;

/// <summary>
/// Defines how much wording freedom downstream Expression may consider
/// after ARGUS Cognition has already established authoritative Communication.
///
/// This is an ARGUS-owned semantic constraint.
///
/// It does not:
///
/// - select a language model;
/// - validate model output;
/// - grant a model authority;
/// - change the semantic answer;
/// - require natural-language generation.
///
/// Existing and unclassified Communication fails closed to
/// DeterministicOnly.
///
/// CandidateForNaturalVariation means only that downstream Expression may
/// consider alternate wording if a separately proven preservation gate permits
/// it. It is not itself evidence that a candidate is semantically safe.
/// </summary>
public enum CommunicationExpressionEligibility
{
    DeterministicOnly = 0,

    CandidateForNaturalVariation = 1
}
