namespace Argus.Core.Cognition.Concepts;

/// <summary>
/// Operation UNDERSTANDING:
///
/// Represents the broad semantic interpretation of a Commander
/// utterance before specialised handling.
///
/// This contract distinguishes informational inquiry, explicit Memory
/// requests and other request classes without performing judgement,
/// changing authoritative State, creating Memory or executing action.
///
/// Future language-model implementations may produce this same
/// contract while preserving downstream cognition boundaries.
/// </summary>
///
/// // Architecture breadcrumb:
///
/// CommanderRequestInterpreter classifies meaning only.
/// It is not the top-level cognitive router.
///
/// CognitivePipeline owns routing between proven specialised paths.
///
/// Do not move routing responsibility into presentation code.
public sealed record CommanderRequestInterpretation(
    CommanderRequestKind Kind,
    InformationSubject InformationSubject,
    CommanderMemoryRequest MemoryRequest =
        default,
    CommanderGuidanceReferent GuidanceReferent =
        CommanderGuidanceReferent.Unknown);
