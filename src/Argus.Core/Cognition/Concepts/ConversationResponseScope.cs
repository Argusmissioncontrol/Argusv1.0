namespace Argus.Core.Cognition.Concepts;

/// <summary>
/// Operation JUDGEMENT:
///
/// Constrains the semantic scope of an authorised conversational response.
///
/// This is Brain-owned response intent, not dialogue wording.
///
/// BriefDirectResponse permits a concise response to the understood casual
/// interaction.
///
/// BriefDeflection permits concise in-character engagement while preserving the
/// decision not to perform the underlying generic-assistant task.
///
/// Expression may vary wording only inside the established scope.
/// </summary>
public enum ConversationResponseScope
{
    None,

    BriefDirectResponse,

    BriefDeflection
}