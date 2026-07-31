namespace Argus.Core.Cognition.Concepts;

/// <summary>
/// Operation SYNAPSE:
///
/// Represents Understanding's constrained interpretation
/// of a Commander utterance.
///
/// This is not a judgement and grants no authority to act.
///
/// A deterministic parser, local language model, hosted language model,
/// or another future interpreter may produce this contract.
///
/// Judgement must validate the interpretation against authoritative
/// operational reality before any action is permitted.
/// </summary>
public sealed record IntentInterpretation(
    CommanderIntent CandidateIntent,
    double Confidence,
    TargetClarity TargetClarity);