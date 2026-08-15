namespace Argus.Core;

/// <summary>
/// Builds the specialist evidence context used by exobiology occurrence
/// Understanding.
///
/// BodyEnvironmentFacts remains body-local Frontier knowledge.
///
/// GalacticRegion is deterministically derived from the body's authoritative
/// SystemAddress and supplied separately as spatial knowledge.
///
/// Failure to resolve a region remains unknown rather than invented.
/// </summary>
public sealed class ExobiologyOccurrenceContextResolver
{
    private readonly GalacticRegionResolver _galacticRegionResolver =
        new();


    public ExobiologyOccurrenceContext Resolve(
        BodyEnvironmentFacts body)
    {
        ArgumentNullException.ThrowIfNull(
            body);


        GalacticRegion? galacticRegion =
            _galacticRegionResolver.Resolve(
                body.Key.SystemAddress);


        return new ExobiologyOccurrenceContext(
            Body:
                body,
            GalacticRegion:
                galacticRegion);
    }
}
