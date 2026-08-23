namespace Argus.Core.Cognition.Concepts;

/// <summary>
/// Operation UNDERSTANDING:
///
/// Bounded semantic interpretation of a Commander conversational request.
///
/// Judgement remains responsible for deciding whether ARGUS may communicate
/// and what response scope is authorised.
///
/// Model capability does not alter this interpretation or grant authority.
/// </summary>
public sealed record CommanderConversationInterpretation(
    CommanderConversationRequestKind Kind)
{
    public static CommanderConversationInterpretation Unknown { get; } =
        new(
            CommanderConversationRequestKind.Unknown);
}