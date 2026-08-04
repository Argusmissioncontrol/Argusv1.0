using System.Text.Json;
using Argus.Core.Cognition.Concepts;

namespace Argus.Core.Cognition.Perception;

/// <summary>
/// Operation SCAVENGER:
///
/// Perceives meaningful changes in authoritative Elite Status.json facts.
///
/// Unlike journal perception, Status.json represents a live snapshot rather
/// than an append-only event stream. Therefore this component compares
/// consecutive snapshots and emits an Observation only when a fact relevant
/// to ARGUS has changed.
///
/// It does not infer Commander intent or activity.
/// It does not mutate Commander State.
/// It does not perform judgement or communication.
///
/// Current capabilities:
/// - Selected hand-item changes while OnFoot.
/// - Low-fuel warning activation.
/// - Overheating activation.
///
/// Future Status.json facts should be added only when an ARGUS capability
/// demonstrates a concrete need for them.
/// </summary>
public sealed class StatusPerception
{
    public Observation? PerceiveSelectedWeaponChange(
        EliteStatus previous,
        EliteStatus current)
    {
        ArgumentNullException.ThrowIfNull(
            previous);

        ArgumentNullException.ThrowIfNull(
            current);

        if (string.Equals(
                previous.SelectedWeapon,
                current.SelectedWeapon,
                StringComparison.Ordinal))
        {
            return null;
        }

        string rawData =
            JsonSerializer.Serialize(
                new
                {
                    current.SelectedWeapon,
                    current.SelectedWeaponLocalised
                });

        return new Observation(
            EventName: "SelectedWeaponChanged",
            Timestamp: current.Timestamp,
            RawData: rawData);
    }

    public Observation? PerceiveLowFuelWarning(
        EliteStatus? previous,
        EliteStatus current)
    {
        ArgumentNullException.ThrowIfNull(
            current);

        bool wasLowFuel =
            previous?.LowFuelWarningActive == true;

        bool isLowFuel =
            current.LowFuelWarningActive;

        if (!isLowFuel ||
            wasLowFuel)
        {
            return null;
        }

        string rawData =
            JsonSerializer.Serialize(
                new
                {
                    current.Flags
                });

        return new Observation(
            EventName: "LowFuelWarning",
            Timestamp: current.Timestamp,
            RawData: rawData);
    }

    public Observation? PerceiveOverHeatingStart(
        EliteStatus? previous,
        EliteStatus current)
    {
        ArgumentNullException.ThrowIfNull(
            current);

        bool wasOverHeating =
            previous?.OverHeatingActive == true;

        bool isOverHeating =
            current.OverHeatingActive;

        if (!isOverHeating ||
            wasOverHeating)
        {
            return null;
        }

        string rawData =
            JsonSerializer.Serialize(
                new
                {
                    current.Flags
                });

        return new Observation(
            EventName: "OverHeatingStarted",
            Timestamp: current.Timestamp,
            RawData: rawData);
    }
}