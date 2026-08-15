namespace Argus.Core.Cognition.Concepts;

/// <summary>
/// Operation UNDERSTANDING:
///
/// Represents interpreted Commander Memory meaning as three bounded dimensions:
///
/// action
///     +
/// referent
///     +
/// optional future significance
///
/// This is interpreted meaning only.
///
/// It does not establish game truth, resolve a factual referent, create or
/// persist Memory, grant authority, change an objective, perform Judgement, or
/// decide whether ARGUS should communicate.
///
/// The named RememberCurrentLocationForReturn value preserves the already
/// implemented FM-047 semantic combination while the Memory request contract
/// itself is no longer permanently fused around that one scenario.
/// </summary>
public readonly record struct CommanderMemoryRequest(
    CommanderMemoryAction Action,
    CommanderMemoryReferent Referent,
    CommanderMemorySignificance Significance)
{
    public static CommanderMemoryRequest Unknown =>
        default;


    public static CommanderMemoryRequest
        RememberCurrentLocationForReturn =>
            new(
                CommanderMemoryAction.Remember,
                CommanderMemoryReferent.ContextualPlace,
                CommanderMemorySignificance.ReturnLater);
}
