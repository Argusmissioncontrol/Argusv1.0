namespace Argus.Core.Cognition.Concepts;

/// <summary>
/// Operation UNDERSTANDING:
///
/// Represents the broad semantic interpretation of a Commander
/// utterance before specialised handling.
///
/// This contract distinguishes between operational intent and
/// informational inquiry without performing judgement or action.
///
/// Future language-model implementations may produce this same
/// contract while preserving downstream cognition boundaries.
/// </summary>
/// 
/// // Architecture breadcrumb:
//
// CommanderRequestInterpreter classifies meaning only.
// It is not the top-level cognitive router.
//
// Before Mission Control is wired directly into Cognition,
// introduce a Core-level entry point that owns routing between
// proven informational and operational paths.
//
// Do not move routing responsibility into presentation code.


public sealed record CommanderRequestInterpretation(
    CommanderRequestKind Kind,
    InformationSubject InformationSubject);