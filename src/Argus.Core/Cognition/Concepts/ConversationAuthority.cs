namespace Argus.Core.Cognition.Concepts;

/// <summary>
/// Operation JUDGEMENT:
///
/// Describes the conversational authority ARGUS has granted to the current
/// response after Understanding and Context have already established meaning.
///
/// None grants no conversational response authority.
///
/// ConversationOnly permits ARGUS to participate as a crew member.
///
/// It does not grant authority to execute an underlying generic-assistant task,
/// perform an operational procedure, create Memory, change State, or let a
/// downstream model choose ARGUS's purpose.
/// </summary>
public enum ConversationAuthority
{
    None,

    ConversationOnly
}