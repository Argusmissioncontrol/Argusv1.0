namespace Argus.Core.Cognition.Concepts;

/// <summary>
/// Operation INFORMATION RESOLUTION:
///
/// Represents authoritative information resolved in response
/// to a Commander information request.
///
/// This contract contains factual meaning only.
///
/// It does not interpret language.
/// It does not perform operational judgement.
/// It does not generate dialogue.
///
/// Additional resolved information should be introduced only
/// when accepted conversation scenarios require it.
/// </summary>
public sealed record InformationResolution(
    InformationSubject Subject,
    bool IsAvailable,
    int Completed,
    int Required,
    int Remaining,
    long? ExpectedCatalogueBaseValue = null,
    int HoldingCount = 0);
