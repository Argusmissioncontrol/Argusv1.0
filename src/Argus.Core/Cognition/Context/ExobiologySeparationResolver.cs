using System.Text.Json;
using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Perception;

namespace Argus.Core.Cognition.Context;

/// <summary>
/// Operation CODEX VII / RANGE:
///
/// Tracks the latest LIVE accepted biological sample position and relates the
/// Commander's current authoritative Status.json position to the known
/// genetic-separation rule.
///
/// Temporal-coherence law:
///
/// A coordinate anchor is created only from a fresh ScanOrganic Observation
/// processed alongside live Status.json.
///
/// Historical reconstructed sample progress alone must never be combined with
/// today's Status.json position to invent where an old sample was taken.
///
/// The anchor is intentionally process-local and volatile.
///
/// If ARGUS restarts with remembered 1/3 or 2/3 progress, sample progress may
/// remain known while separation distance remains Unknown until another fresh
/// accepted sample provides a new coordinate anchor.
///
/// Missing Status.json is an unknown gap and does not erase a valid anchor.
///
/// This class establishes context only.
/// It performs no Judgement and requests no communication.
/// </summary>
public sealed class ExobiologySeparationResolver
{
    private SampleAnchor? _anchor;

    private bool _readyRecognized;


    public ExobiologySeparationContext Current { get; private set; } =
        ExobiologySeparationContext.Unavailable();


    public ExobiologySeparationContext Resolve(
        IReadOnlyList<Observation> observations,
        CommanderState currentState,
        EliteStatus? previousStatus,
        EliteStatus? currentStatus)
    {
        ArgumentNullException.ThrowIfNull(
            observations);

        ArgumentNullException.ThrowIfNull(
            currentState);


        OrganicScan? freshScan =
            FindLatestOrganicScan(
                observations);


        if (freshScan is not null)
        {
            if (
                freshScan.ScanType.Equals(
                    "Analyse",
                    StringComparison.OrdinalIgnoreCase)
            )
            {
                Reset();

                return Current;
            }


            if (
                freshScan.ScanType.Equals(
                    "Log",
                    StringComparison.OrdinalIgnoreCase) ||
                freshScan.ScanType.Equals(
                    "Sample",
                    StringComparison.OrdinalIgnoreCase)
            )
            {
                return BeginFromFreshSample(
                    freshScan,
                    currentState,
                    previousStatus,
                    currentStatus);
            }
        }


        if (_anchor is null)
        {
            Current =
                ExobiologySeparationContext.Unavailable(
                    currentState.GenusType,
                    KnownCompletedSamples(
                        currentState));

            return Current;
        }


        if (
            !currentState.SampleProgress.IsKnown ||
            currentState.SampleProgress.Completed >=
                currentState.SampleProgress.Required ||
            currentState.GenusType !=
                _anchor.Genus ||
            currentState.SampleProgress.Completed !=
                _anchor.CompletedSamples
        )
        {
            Reset();

            return Current;
        }


        if (
            currentStatus is null ||
            !currentStatus.HasUsableSurfacePosition
        )
        {
            Current =
                ExobiologySeparationContext.Unavailable(
                    _anchor.Genus,
                    _anchor.CompletedSamples);

            return Current;
        }


        if (
            !string.Equals(
                currentStatus.BodyName,
                _anchor.BodyName,
                StringComparison.OrdinalIgnoreCase)
        )
        {
            // A different body means the current position cannot be compared
            // with this anchor.
            //
            // Preserve the anchor: returning to the original body does not
            // magically make its known position false.

            Current =
                ExobiologySeparationContext.Unavailable(
                    _anchor.Genus,
                    _anchor.CompletedSamples);

            return Current;
        }


        return BuildCurrentContext(
            currentStatus,
            trackingStarted:
                false);
    }


    private ExobiologySeparationContext BeginFromFreshSample(
        OrganicScan freshScan,
        CommanderState currentState,
        EliteStatus? previousStatus,
        EliteStatus? currentStatus)
    {
        // A new accepted sample supersedes the previous coordinate anchor.
        //
        // If we cannot establish the new anchor truthfully, the old one must
        // not survive as though it were still the latest sample.

        _anchor =
            null;

        _readyRecognized =
            false;


        int expectedCompletedSamples =
            freshScan.ScanType.Equals(
                "Log",
                StringComparison.OrdinalIgnoreCase)
                ? 1
                : 2;


        if (
            !currentState.SampleProgress.IsKnown ||
            currentState.SampleProgress.Required != 3 ||
            currentState.SampleProgress.Completed !=
                expectedCompletedSamples
        )
        {
            Current =
                ExobiologySeparationContext.Unavailable(
                    currentState.GenusType,
                    KnownCompletedSamples(
                        currentState));

            return Current;
        }


        int? requiredDistance =
            ExobiologyColonySeparationCatalogue
                .GetRequiredDistanceMeters(
                    currentState.GenusType);


        if (!requiredDistance.HasValue)
        {
            Current =
                ExobiologySeparationContext.Unavailable(
                    currentState.GenusType,
                    expectedCompletedSamples);

            return Current;
        }


        EliteStatus? anchorStatus =
            SelectClosestUsableStatus(
                freshScan.Observation.Timestamp,
                previousStatus,
                currentStatus);


        if (anchorStatus is null)
        {
            Current =
                ExobiologySeparationContext.Unavailable(
                    currentState.GenusType,
                    expectedCompletedSamples);

            return Current;
        }


        _anchor =
            new SampleAnchor(
                Genus:
                    currentState.GenusType,
                CompletedSamples:
                    expectedCompletedSamples,
                RequiredDistanceMeters:
                    requiredDistance.Value,
                BodyName:
                    anchorStatus.BodyName!,
                Latitude:
                    anchorStatus.Latitude!.Value,
                Longitude:
                    anchorStatus.Longitude!.Value,
                PlanetRadius:
                    anchorStatus.PlanetRadius!.Value);


        return BuildCurrentContext(
            anchorStatus,
            trackingStarted:
                true);
    }


    private ExobiologySeparationContext BuildCurrentContext(
        EliteStatus currentStatus,
        bool trackingStarted)
    {
        if (_anchor is null)
        {
            Current =
                ExobiologySeparationContext.Unavailable();

            return Current;
        }


        if (
            !currentStatus.HasUsableSurfacePosition ||
            !string.Equals(
                currentStatus.BodyName,
                _anchor.BodyName,
                StringComparison.OrdinalIgnoreCase)
        )
        {
            Current =
                ExobiologySeparationContext.Unavailable(
                    _anchor.Genus,
                    _anchor.CompletedSamples);

            return Current;
        }


        double separationDistance =
            PlanetarySurfaceDistance.Calculate(
                latitudeA:
                    _anchor.Latitude,
                longitudeA:
                    _anchor.Longitude,
                latitudeB:
                    currentStatus.Latitude!.Value,
                longitudeB:
                    currentStatus.Longitude!.Value,
                bodyRadius:
                    _anchor.PlanetRadius);


        double remainingDistance =
            Math.Max(
                0.0,
                _anchor.RequiredDistanceMeters -
                separationDistance);


        bool reached =
            separationDistance >=
            _anchor.RequiredDistanceMeters;


        bool becameReady =
            reached &&
            !_readyRecognized;


        if (becameReady)
        {
            _readyRecognized =
                true;
        }


        Current =
            new ExobiologySeparationContext(
                IsAvailable:
                    true,
                Genus:
                    _anchor.Genus,
                CompletedSamples:
                    _anchor.CompletedSamples,
                RequiredDistanceMeters:
                    _anchor.RequiredDistanceMeters,
                SeparationDistanceMeters:
                    separationDistance,
                RemainingDistanceMeters:
                    remainingDistance,
                RequiredSeparationReached:
                    reached,
                TrackingStarted:
                    trackingStarted,
                BecameReady:
                    becameReady,
                BodyName:
                    _anchor.BodyName);


        return Current;
    }


    private void Reset()
    {
        _anchor =
            null;

        _readyRecognized =
            false;

        Current =
            ExobiologySeparationContext.Unavailable();
    }


    private static EliteStatus? SelectClosestUsableStatus(
        DateTimeOffset observationTime,
        EliteStatus? previousStatus,
        EliteStatus? currentStatus)
    {
        bool previousUsable =
            previousStatus?.HasUsableSurfacePosition ==
                true;

        bool currentUsable =
            currentStatus?.HasUsableSurfacePosition ==
                true;


        if (
            previousUsable &&
            !currentUsable
        )
        {
            return previousStatus;
        }


        if (
            currentUsable &&
            !previousUsable
        )
        {
            return currentStatus;
        }


        if (
            !previousUsable &&
            !currentUsable
        )
        {
            return null;
        }


        TimeSpan previousDifference =
            (
                previousStatus!.Timestamp -
                observationTime
            ).Duration();

        TimeSpan currentDifference =
            (
                currentStatus!.Timestamp -
                observationTime
            ).Duration();


        return currentDifference <=
               previousDifference
            ? currentStatus
            : previousStatus;
    }


    private static int KnownCompletedSamples(
        CommanderState state)
    {
        return state.SampleProgress.IsKnown
            ? state.SampleProgress.Completed
            : 0;
    }


    private static OrganicScan? FindLatestOrganicScan(
        IReadOnlyList<Observation> observations)
    {
        OrganicScan? latest =
            null;


        foreach (Observation observation in observations)
        {
            if (
                !observation.EventName.Equals(
                    "ScanOrganic",
                    StringComparison.Ordinal)
            )
            {
                continue;
            }


            try
            {
                using JsonDocument document =
                    JsonDocument.Parse(
                        observation.RawData);


                JsonElement root =
                    document.RootElement;


                if (
                    !root.TryGetProperty(
                        "ScanType",
                        out JsonElement scanTypeElement) ||
                    scanTypeElement.ValueKind !=
                        JsonValueKind.String
                )
                {
                    continue;
                }


                string? scanType =
                    scanTypeElement.GetString();


                if (
                    string.IsNullOrWhiteSpace(
                        scanType)
                )
                {
                    continue;
                }


                latest =
                    new OrganicScan(
                        observation,
                        scanType);
            }
            catch (JsonException)
            {
                // Malformed raw evidence cannot establish context.
            }
        }


        return latest;
    }


    private sealed record SampleAnchor(
        ExobiologyGenus Genus,
        int CompletedSamples,
        int RequiredDistanceMeters,
        string BodyName,
        double Latitude,
        double Longitude,
        double PlanetRadius);


    private sealed record OrganicScan(
        Observation Observation,
        string ScanType);
}