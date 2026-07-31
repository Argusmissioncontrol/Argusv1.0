using Argus.Core.Cognition.Concepts;

namespace Argus.Core.Cognition.Judgement;

/// <summary>
/// Operation SYNAPSE:
///
/// Represents authoritative operational understanding supplied to
/// the Judgement room.
///
/// These facts are not raw observations from the game.
///
/// They are validated understanding produced by upstream cognitive
/// systems and describe the current operational reality against
/// which interpreted Commander intent must be evaluated.
///
/// Judgement treats these facts as authoritative when determining
/// whether a proposed action is appropriate.
/// </summary>
/// 
/// 
/// // -----------------------------------------------------------------------------
// Operation SYNAPSE
//
// OperationalFacts represent the understood operational reality
// available to the Judgement room.
//
// They are intentionally separated from IntentInterpretation so that
// language understanding and authoritative world understanding remain
// independent until reconciled.
//
// Future revisions may expand this contract with additional validated
// operational state (risk, fuel, hostiles, navigation, permissions,
// commander workload, etc.) as required by accepted Flight Manual
// scenarios.
//
// -----------------------------------------------------------------------------
public sealed record OperationalFacts(
    ProcedureAvailability ProcedureAvailability,
    OperationalSafety OperationalSafety);