using System;

namespace Argus.Core;


/// <summary>
/// One authoritative historical directed traversal observation reconstructed
/// from Frontier journal evidence.
///
/// The observation means:
///
///     ARGUS observed a completed historical traversal
///
///         FromSystemAddress
///             ->
///         ToSystemAddress
///
/// It deliberately does not mean:
///
/// - the reverse direction was observed;
/// - the leg remains currently executable;
/// - the leg is currently recommended;
/// - the Commander should travel it;
/// - ARGUS has route or navigation authority.
///
/// JumpDistanceLy is the historical Frontier FSDJump.JumpDist value for this
/// completed traversal.
///
/// Taxi and Multicrew preserve Frontier provenance when supplied. Missing
/// provenance remains null / Unknown.
///
/// ReportedBoostUsed preserves Frontier FSDJump.BoostUsed when supplied.
/// Absence remains null / Unknown and is not interpreted as current boost state.
///
/// Galactic coordinates do not belong here. SystemPositionKnowledge remains
/// their authoritative owner.
/// </summary>
public sealed record HistoricalTraversalFact(
    long FromSystemAddress,
    long ToSystemAddress,
    double JumpDistanceLy,
    bool? Taxi,
    bool? Multicrew,
    double? ReportedBoostUsed,
    DateTimeOffset ObservedAtUtc);