namespace Argus.Core;

/// <summary>
/// Evidence available to specialist exobiology occurrence evaluation.
///
/// Body owns body-local Frontier facts.
///
/// GalacticRegion is optional external spatial knowledge derived from the
/// authoritative system identity.
///
/// Adding external evidence here prevents system-level facts from being
/// collapsed into BodyEnvironmentFacts.
/// </summary>
public sealed record ExobiologyOccurrenceContext(
    BodyEnvironmentFacts Body,
    GalacticRegion? GalacticRegion);
