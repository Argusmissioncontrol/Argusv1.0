namespace Argus.Core.Cognition.Concepts;

/// <summary>
/// Operation JUDGEMENT:
///
/// Immutable context supplied to the Judgement Engine.
///
/// This first version contains only the information required
/// by Flight Manual scenario FM-001.
///
/// Additional context must be added only when another accepted
/// scenario proves that it is necessary.
/// </summary>
public sealed record JudgementContext(
    CommanderIntent CommanderIntent,
    AttentionTarget Attention,
    TargetClarity TargetClarity,
    ProcedureAvailability ProcedureAvailability,
    OperationalSafety OperationalSafety);

    