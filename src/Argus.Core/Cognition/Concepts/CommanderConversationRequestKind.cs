namespace Argus.Core.Cognition.Concepts;

/// <summary>
/// Operation UNDERSTANDING:
///
/// Describes the conversational meaning ARGUS has identified in a
/// Commander utterance.
///
/// This is meaning only.
///
/// It does not:
///
/// - decide whether ARGUS should respond;
/// - grant conversational authority;
/// - grant generic task-execution authority;
/// - choose BehaviourMode;
/// - generate dialogue;
/// - invoke a language model.
/// </summary>
public enum CommanderConversationRequestKind
{
    Unknown,

    CasualInteraction,

    GenericTaskRequest
}