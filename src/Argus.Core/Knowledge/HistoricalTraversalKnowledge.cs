using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.Json;

namespace Argus.Core;


/// <summary>
/// BSR-06 factual historical-traversal Knowledge.
///
/// Reconstructs directed historical traversal observations from chronological
/// Frontier journal evidence.
///
/// Origin truth is established only by:
///
/// - a usable Location event; or
/// - the destination of a completed FSDJump.
///
/// A lifecycle / continuity discontinuity clears the origin anchor.
///
/// Current conservative discontinuities are:
///
/// - Fileheader;
/// - LoadGame;
/// - Died;
/// - Resurrect;
/// - Shutdown;
/// - CarrierJump.
///
/// Each Observe call is treated as a self-contained chronological evidence
/// batch. Origin continuity is not carried blindly across Observe calls.
///
/// This is intentional: callers may replay overlapping or differently bounded
/// journal history, and batch boundaries must not themselves create invented
/// adjacency.
///
/// Duplicate replay of the exact same historical observation is idempotent.
///
/// Repeated genuine traversals of the same directed edge at different times
/// remain distinct observations.
///
/// This component deliberately does not:
///
/// - copy or own StarPos coordinates;
/// - infer reverse traversal;
/// - decide current reachability;
/// - compare against present fuel state;
/// - perform route search;
/// - use NavRoute;
/// - perform Judgement;
/// - communicate;
/// - grant navigation authority.
///
/// Frontier journals remain the durable source of truth.
/// </summary>
public sealed class HistoricalTraversalKnowledge
{
    private readonly List<HistoricalTraversalFact> _traversals =
        new();

    private readonly HashSet<HistoricalTraversalFact> _observedTraversals =
        new();


    /// <summary>
    /// Historical directed traversal observations retained by ARGUS.
    ///
    /// Returned as a copy so callers cannot mutate Knowledge ownership.
    /// </summary>
    public IReadOnlyCollection<HistoricalTraversalFact> Traversals =>
        new List<HistoricalTraversalFact>(
            _traversals);


    /// <summary>
    /// Observe one chronological batch of Frontier journal evidence.
    ///
    /// The batch reconstructs its own origin continuity conservatively.
    ///
    /// Previously retained traversal observations remain available, while exact
    /// replay of an already retained observation does not duplicate it.
    /// </summary>
    public void Observe(
        IEnumerable<string> journalLines)
    {
        ArgumentNullException.ThrowIfNull(
            journalLines);


        long? originSystemAddress =
            null;


        foreach (string line in journalLines)
        {
            if (string.IsNullOrWhiteSpace(
                    line))
            {
                continue;
            }


            if (!CouldAffectTraversalContinuity(
                    line))
            {
                continue;
            }


            JsonDocument document;


            try
            {
                document =
                    JsonDocument.Parse(
                        line);
            }
            catch (JsonException)
            {
                // If malformed evidence appears to describe a location,
                // completed jump or lifecycle discontinuity, retaining the
                // previous anchor could fabricate adjacency across evidence we
                // could not understand.
                //
                // Unknown therefore breaks continuity conservatively.

                if (CouldBreakContinuity(
                        line))
                {
                    originSystemAddress =
                        null;
                }

                continue;
            }


            using (document)
            {
                JsonElement root =
                    document.RootElement;


                if (!TryGetString(
                        root,
                        "event",
                        out string eventName))
                {
                    continue;
                }


                if (IsContinuityReset(
                        eventName))
                {
                    originSystemAddress =
                        null;

                    continue;
                }


                if (eventName.Equals(
                        "Location",
                        StringComparison.Ordinal))
                {
                    originSystemAddress =
                        TryGetSystemAddress(
                            root,
                            out long locationSystemAddress)
                                ? locationSystemAddress
                                : null;

                    continue;
                }


                if (!eventName.Equals(
                        "FSDJump",
                        StringComparison.Ordinal))
                {
                    continue;
                }


                if (!TryGetSystemAddress(
                        root,
                        out long destinationSystemAddress))
                {
                    // We know a completed-jump-shaped event occurred but cannot
                    // establish where it arrived.
                    //
                    // Carrying the previous origin beyond this event would be
                    // unsafe.

                    originSystemAddress =
                        null;

                    continue;
                }


                long? traversalOrigin =
                    originSystemAddress;


                if (
                    traversalOrigin.HasValue &&
                    traversalOrigin.Value !=
                        destinationSystemAddress &&
                    TryGetPositiveFiniteDouble(
                        root,
                        "JumpDist",
                        out double jumpDistanceLy) &&
                    TryGetObservedAtUtc(
                        root,
                        out DateTimeOffset observedAtUtc)
                )
                {
                    var fact =
                        new HistoricalTraversalFact(
                            FromSystemAddress:
                                traversalOrigin.Value,
                            ToSystemAddress:
                                destinationSystemAddress,
                            JumpDistanceLy:
                                jumpDistanceLy,
                            Taxi:
                                GetNullableBoolean(
                                    root,
                                    "Taxi"),
                            Multicrew:
                                GetNullableBoolean(
                                    root,
                                    "Multicrew"),
                            ReportedBoostUsed:
                                GetNullableFiniteDouble(
                                    root,
                                    "BoostUsed"),
                            ObservedAtUtc:
                                observedAtUtc);


                    if (_observedTraversals.Add(
                            fact))
                    {
                        _traversals.Add(
                            fact);
                    }
                }


                // A completed FSDJump with authoritative destination identity
                // proves arrival there even when other fields are insufficient
                // to retain a full traversal fact.
                //
                // Therefore it may safely anchor the next historical leg.

                originSystemAddress =
                    destinationSystemAddress;
            }
        }
    }


    private static bool CouldAffectTraversalContinuity(
        string line)
    {
        return
            line.IndexOf(
                "Location",
                StringComparison.Ordinal) >= 0 ||
            line.IndexOf(
                "FSDJump",
                StringComparison.Ordinal) >= 0 ||
            line.IndexOf(
                "Fileheader",
                StringComparison.Ordinal) >= 0 ||
            line.IndexOf(
                "LoadGame",
                StringComparison.Ordinal) >= 0 ||
            line.IndexOf(
                "Died",
                StringComparison.Ordinal) >= 0 ||
            line.IndexOf(
                "Resurrect",
                StringComparison.Ordinal) >= 0 ||
            line.IndexOf(
                "Shutdown",
                StringComparison.Ordinal) >= 0 ||
            line.IndexOf(
                "CarrierJump",
                StringComparison.Ordinal) >= 0;
    }


    private static bool CouldBreakContinuity(
        string line)
    {
        return
            CouldAffectTraversalContinuity(
                line);
    }


    private static bool IsContinuityReset(
        string eventName)
    {
        return
            eventName.Equals(
                "Fileheader",
                StringComparison.Ordinal) ||
            eventName.Equals(
                "LoadGame",
                StringComparison.Ordinal) ||
            eventName.Equals(
                "Died",
                StringComparison.Ordinal) ||
            eventName.Equals(
                "Resurrect",
                StringComparison.Ordinal) ||
            eventName.Equals(
                "Shutdown",
                StringComparison.Ordinal) ||
            eventName.Equals(
                "CarrierJump",
                StringComparison.Ordinal);
    }


    private static bool TryGetSystemAddress(
        JsonElement root,
        out long systemAddress)
    {
        systemAddress =
            default;


        return
            root.TryGetProperty(
                "SystemAddress",
                out JsonElement property) &&
            property.ValueKind ==
                JsonValueKind.Number &&
            property.TryGetInt64(
                out systemAddress);
    }


    private static bool TryGetObservedAtUtc(
        JsonElement root,
        out DateTimeOffset observedAtUtc)
    {
        observedAtUtc =
            default;


        if (!TryGetString(
                root,
                "timestamp",
                out string timestamp))
        {
            return false;
        }


        return DateTimeOffset.TryParse(
            timestamp,
            CultureInfo.InvariantCulture,
            DateTimeStyles.AssumeUniversal |
            DateTimeStyles.AdjustToUniversal,
            out observedAtUtc);
    }


    private static bool TryGetPositiveFiniteDouble(
        JsonElement root,
        string propertyName,
        out double value)
    {
        value =
            default;


        if (
            !root.TryGetProperty(
                propertyName,
                out JsonElement property) ||
            property.ValueKind !=
                JsonValueKind.Number ||
            !property.TryGetDouble(
                out value)
        )
        {
            return false;
        }


        return
            double.IsFinite(
                value) &&
            value > 0.0;
    }


    private static double? GetNullableFiniteDouble(
        JsonElement root,
        string propertyName)
    {
        if (
            !root.TryGetProperty(
                propertyName,
                out JsonElement property) ||
            property.ValueKind !=
                JsonValueKind.Number ||
            !property.TryGetDouble(
                out double value) ||
            !double.IsFinite(
                value)
        )
        {
            return null;
        }


        return value;
    }


    private static bool? GetNullableBoolean(
        JsonElement root,
        string propertyName)
    {
        if (!root.TryGetProperty(
                propertyName,
                out JsonElement property))
        {
            return null;
        }


        if (property.ValueKind ==
            JsonValueKind.True)
        {
            return true;
        }


        if (property.ValueKind ==
            JsonValueKind.False)
        {
            return false;
        }


        return null;
    }


    private static bool TryGetString(
        JsonElement root,
        string propertyName,
        out string value)
    {
        value =
            string.Empty;


        if (
            !root.TryGetProperty(
                propertyName,
                out JsonElement property) ||
            property.ValueKind !=
                JsonValueKind.String
        )
        {
            return false;
        }


        string? text =
            property.GetString();


        if (string.IsNullOrWhiteSpace(
                text))
        {
            return false;
        }


        value =
            text;

        return true;
    }
}