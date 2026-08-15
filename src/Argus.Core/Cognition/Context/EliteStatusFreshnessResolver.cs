using Argus.Core.Cognition.Perception;

namespace Argus.Core.Cognition.Context;

/// <summary>
/// Resolves whether a Status.json snapshot is sufficiently recent to be used
/// as verified-recent contextual evidence.
///
/// Perception owns the factual timestamp.
/// This resolver owns only the temporal relationship between that timestamp,
/// a supplied current time and a bounded freshness lease.
///
/// Time is supplied by the caller so the rule remains deterministic and
/// testable.
///
/// This class does not infer Commander intent, select a Memory referent,
/// create Memory, perform Judgement or grant authority.
/// </summary>
public sealed class EliteStatusFreshnessResolver
{
    public EliteStatusFreshnessResolver(
        TimeSpan maximumAge)
    {
        if (maximumAge <= TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(
                nameof(maximumAge));
        }


        MaximumAge =
            maximumAge;
    }


    public TimeSpan MaximumAge { get; }


    public EliteStatusFreshnessContext Resolve(
        EliteStatus? status,
        DateTimeOffset nowUtc)
    {
        if (status is null)
        {
            return new EliteStatusFreshnessContext(
                HasSnapshot:
                    false,

                IsFresh:
                    false,

                Age:
                    null);
        }


        DateTimeOffset observedAtUtc =
            status.Timestamp.ToUniversalTime();

        DateTimeOffset currentUtc =
            nowUtc.ToUniversalTime();


        // Missing / unparsable Status timestamps are represented by the
        // existing parser as DateTimeOffset.MinValue.
        //
        // Possessing telemetry without a usable observation time does not
        // establish current evidence.
        if (observedAtUtc ==
            DateTimeOffset.MinValue)
        {
            return new EliteStatusFreshnessContext(
                HasSnapshot:
                    true,

                IsFresh:
                    false,

                Age:
                    null);
        }


        // A snapshot whose own timestamp is later than the caller's current
        // time cannot establish verified-current evidence for that moment.
        //
        // Fail toward Unknown rather than manufacturing a zero-age snapshot.
        if (observedAtUtc >
            currentUtc)
        {
            return new EliteStatusFreshnessContext(
                HasSnapshot:
                    true,

                IsFresh:
                    false,

                Age:
                    null);
        }


        TimeSpan age =
            currentUtc -
            observedAtUtc;


        return new EliteStatusFreshnessContext(
            HasSnapshot:
                true,

            IsFresh:
                age <=
                MaximumAge,

            Age:
                age);
    }
}
