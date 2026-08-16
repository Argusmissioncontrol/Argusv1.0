using Argus.Core;


namespace Argus.Core.Cognition.Information;


/// <summary>
/// Why a requested historical backtrack could not be established completely.
///
/// None means the requested target was reached by the resolved backtrack.
///
/// These reasons describe factual resolution only.
/// They are not Commander-facing wording or Judgement.
/// </summary>
public enum HistoricalBacktrackStopReason
{
    None,

    CurrentSystemUnknown,

    CurrentCapabilityUnknown,

    NoRecentHistoricalArrival,

    BeyondReportedOrdinaryRange,

    HistoricalSequenceBreak,

    HistoricalSequenceEnded
}


/// <summary>
/// One semantic reverse leg in a historical backtrack.
///
/// FromSystemAddress -> ToSystemAddress describes the proposed BACKTRACK
/// direction.
///
/// HistoricalEvidence deliberately retains the original observed direction.
///
/// Example:
///
/// observed historical evidence:
///
///     D -> E
///
/// resolved backtrack leg:
///
///     E -> D
///
/// The resolver does not rewrite the historical fact to pretend E -> D was
/// observed.
///
/// JumpDistanceLy is the distance Frontier reported for the original observed
/// traversal. Star-system separation is symmetric, so that factual separation
/// can participate in reverse-leg capability comparison without asserting that
/// the reverse traversal itself was historically observed.
/// </summary>
public sealed record HistoricalBacktrackLeg(
    long FromSystemAddress,
    long ToSystemAddress,
    double JumpDistanceLy,
    HistoricalTraversalFact HistoricalEvidence);


/// <summary>
/// Semantic result of attempting to establish a known historical backtrack to
/// one target system.
///
/// IsKnownRoute means the target was reached by the deterministic historical
/// backtrack resolution.
///
/// A false result may still contain a safe supported prefix in Legs. StopReason
/// explains why ARGUS could not truthfully continue to the requested target.
///
/// This result is not navigation authority and does not claim that any leg is
/// guaranteed presently executable.
/// </summary>
public sealed record HistoricalBacktrackResolution(
    bool IsKnownRoute,
    HistoricalBacktrackStopReason StopReason,
    IReadOnlyList<HistoricalBacktrackLeg> Legs);


/// <summary>
/// BSR-06.
///
/// Resolves the smallest truthful historical backtrack from the Commander's
/// current system toward a requested historical target.
///
/// The resolver uses:
///
/// - Commander current-system identity supplied by State;
/// - authoritative HistoricalTraversalFact observations;
/// - the latest authoritative Frontier-reported ordinary ship jump rating.
///
/// It deliberately does NOT:
///
/// - mutate HistoricalTraversalKnowledge;
/// - invent reverse HistoricalTraversalFact observations;
/// - calculate a general graph route;
/// - search for shortest or alternate paths;
/// - use NavRoute;
/// - use SystemPositionKnowledge;
/// - infer fuel-limited current reachability;
/// - infer current neutron / synthesis boost availability;
/// - perform Judgement;
/// - produce Commander-facing language;
/// - grant navigation authority.
///
/// Resolution follows the most recent historical chain backward.
///
/// Each original observed edge:
///
///     A -> B
///
/// may support semantic backtrack consideration:
///
///     B -> A
///
/// while the original HistoricalTraversalFact remains unchanged.
///
/// The historical Frontier JumpDist is compared with the current reported
/// ordinary MaxJumpRange.
///
/// A leg within that rating is only "supported by the current reported ordinary
/// rating".
///
/// It is NOT a guarantee that the jump is presently executable.
///
/// A historical boosted leg beyond the current ordinary rating therefore stops
/// resolution. Historical boost provenance does not grant present boost
/// capability.
/// </summary>
public sealed class HistoricalBacktrackResolver
{
    public HistoricalBacktrackResolution Resolve(
        long? currentSystemAddress,
        long targetSystemAddress,
        IEnumerable<HistoricalTraversalFact>? traversals,
        ShipJumpCapabilityFact? currentCapability)
    {
        if (!currentSystemAddress.HasValue)
        {
            return Unavailable(
                HistoricalBacktrackStopReason.CurrentSystemUnknown);
        }


        // Already there is a complete known answer.
        //
        // No historical edge or ship capability is required to establish that
        // zero travel is necessary.

        if (
            currentSystemAddress.Value ==
            targetSystemAddress
        )
        {
            return new HistoricalBacktrackResolution(
                IsKnownRoute:
                    true,
                StopReason:
                    HistoricalBacktrackStopReason.None,
                Legs:
                    Array.Empty<HistoricalBacktrackLeg>());
        }


        if (
            currentCapability is null ||
            !double.IsFinite(
                currentCapability.ReportedMaxJumpRangeLy) ||
            currentCapability.ReportedMaxJumpRangeLy <= 0.0
        )
        {
            return Unavailable(
                HistoricalBacktrackStopReason.CurrentCapabilityUnknown);
        }


        HistoricalTraversalFact[] history =
            traversals?
                .OrderBy(
                    traversal =>
                        traversal.ObservedAtUtc)
                .ToArray()
            ??
            Array.Empty<HistoricalTraversalFact>();


        if (history.Length == 0)
        {
            return Unavailable(
                HistoricalBacktrackStopReason.NoRecentHistoricalArrival);
        }


        HistoricalTraversalFact latest =
            history[^1];


        // BSR-06 does not search backward through older arrivals looking for a
        // convenient starting point.
        //
        // The most recent retained traversal must actually terminate at the
        // Commander's current system before recent backtracking can begin.

        if (
            latest.ToSystemAddress !=
            currentSystemAddress.Value
        )
        {
            return Unavailable(
                HistoricalBacktrackStopReason.NoRecentHistoricalArrival);
        }


        var legs =
            new List<HistoricalBacktrackLeg>();


        long cursor =
            currentSystemAddress.Value;


        for (
            int index = history.Length - 1;
            index >= 0;
            index--
        )
        {
            HistoricalTraversalFact evidence =
                history[index];


            // The backward chronological chain must remain topologically
            // contiguous.
            //
            // Do not search older graph branches for an edge that happens to
            // reconnect.

            if (
                evidence.ToSystemAddress !=
                cursor
            )
            {
                return new HistoricalBacktrackResolution(
                    IsKnownRoute:
                        false,
                    StopReason:
                        HistoricalBacktrackStopReason.HistoricalSequenceBreak,
                    Legs:
                        legs.ToArray());
            }


            // BSR-05's ReportedMaxJumpRangeLy is an authoritative ordinary
            // rating supplied by Frontier.
            //
            // Comparing historical system separation to that rating does not
            // establish present executable reachability; it only determines
            // whether this historical separation fits inside the reported
            // ordinary rating.
            //
            // Historical BoostUsed provenance cannot increase present ordinary
            // capability.

            if (
                evidence.JumpDistanceLy >
                currentCapability.ReportedMaxJumpRangeLy
            )
            {
                return new HistoricalBacktrackResolution(
                    IsKnownRoute:
                        false,
                    StopReason:
                        HistoricalBacktrackStopReason.BeyondReportedOrdinaryRange,
                    Legs:
                        legs.ToArray());
            }


            var leg =
                new HistoricalBacktrackLeg(
                    FromSystemAddress:
                        cursor,
                    ToSystemAddress:
                        evidence.FromSystemAddress,
                    JumpDistanceLy:
                        evidence.JumpDistanceLy,
                    HistoricalEvidence:
                        evidence);


            legs.Add(
                leg);


            cursor =
                evidence.FromSystemAddress;


            if (
                cursor ==
                targetSystemAddress
            )
            {
                return new HistoricalBacktrackResolution(
                    IsKnownRoute:
                        true,
                    StopReason:
                        HistoricalBacktrackStopReason.None,
                    Legs:
                        legs.ToArray());
            }
        }


        // We consumed every retained edge in this recent backward chain without
        // reaching the requested target.
        //
        // Do not invent older history.

        return new HistoricalBacktrackResolution(
            IsKnownRoute:
                false,
            StopReason:
                HistoricalBacktrackStopReason.HistoricalSequenceEnded,
            Legs:
                legs.ToArray());
    }


    private static HistoricalBacktrackResolution Unavailable(
        HistoricalBacktrackStopReason stopReason)
    {
        return new HistoricalBacktrackResolution(
            IsKnownRoute:
                false,
            StopReason:
                stopReason,
            Legs:
                Array.Empty<HistoricalBacktrackLeg>());
    }
}