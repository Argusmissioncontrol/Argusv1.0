namespace Argus.Core.Cognition.Concepts;

// -----------------------------------------------------------------------------
// Operation COGNITION
//
// Describes how behaviourally significant an autonomously noticed situation is.
//
// AttentionTarget answers:
//
//     What currently owns ARGUS's attention?
//
// AutonomousAttentionReason answers:
//
//     Why did that attention arise?
//
// AutonomousAttentionSignificance answers:
//
//     Does the understood situation merely deserve observation,
//     or is it noteworthy enough to justify ordinary communication
//     when the Commander is available?
//
// This is Judgement input vocabulary.
//
// It does not decide the final behavioural outcome.
// It does not generate dialogue.
// It does not establish Commander intent.
//
// Routine is deliberately the zero/default value so incomplete significance
// information biases ARGUS toward restraint rather than unsolicited speech.
// -----------------------------------------------------------------------------

public enum AutonomousAttentionSignificance
{
    Routine,

    Noteworthy
}