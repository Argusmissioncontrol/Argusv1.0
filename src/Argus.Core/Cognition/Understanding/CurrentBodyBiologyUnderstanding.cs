namespace Argus.Core.Cognition.Understanding;

/// <summary>
/// ARGUS's current understanding of biological World Knowledge that is
/// relevant to the body established by authoritative Commander State.
///
/// This is not World Knowledge itself.
///
/// It is the semantic relationship between:
///
/// - where the Commander currently is; and
/// - what ARGUS already knows about that Elite body.
///
/// The distinction between identity, FSS signal evidence and DSS-confirmed
/// genus evidence is deliberately preserved.
///
/// Unknown remains preferable to inference.
/// </summary>
public sealed record CurrentBodyBiologyUnderstanding(
    BodyBiologyKey? BodyKey,
    bool HasSurveyKnowledge,
    string BodyName,
    int? BiologicalSignalCount,
    IReadOnlyList<SurveyedBiologicalGenus> SurveyedGenuses)
{
    /// <summary>
    /// True only when authoritative Commander State currently establishes
    /// both SystemAddress and BodyID.
    /// </summary>
    public bool HasCurrentBodyIdentity =>
        BodyKey.HasValue;


    /// <summary>
    /// True only when Frontier biological signal-count evidence exists.
    ///
    /// This does not mean DSS genus evidence exists.
    /// </summary>
    public bool HasBiologicalSignalEvidence =>
        BiologicalSignalCount.HasValue;


    /// <summary>
    /// True only when ARGUS possesses survey-confirmed genus identities for
    /// the current body.
    ///
    /// This does not establish species, variant, sample completion or sale.
    /// </summary>
    public bool HasSurveyedGenusEvidence =>
        SurveyedGenuses.Count > 0;


    public static CurrentBodyBiologyUnderstanding UnknownCurrentBody()
    {
        return new CurrentBodyBiologyUnderstanding(
            BodyKey: null,
            HasSurveyKnowledge: false,
            BodyName:
                CommanderBriefing.Unknown,
            BiologicalSignalCount: null,
            SurveyedGenuses:
                Array.Empty<SurveyedBiologicalGenus>());
    }


    public static CurrentBodyBiologyUnderstanding KnownBodyWithoutSurvey(
        BodyBiologyKey bodyKey)
    {
        return new CurrentBodyBiologyUnderstanding(
            BodyKey:
                bodyKey,
            HasSurveyKnowledge:
                false,
            BodyName:
                CommanderBriefing.Unknown,
            BiologicalSignalCount:
                null,
            SurveyedGenuses:
                Array.Empty<SurveyedBiologicalGenus>());
    }
}