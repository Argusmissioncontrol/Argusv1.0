using System.Text.Json;
using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Perception;

namespace Argus.Core.Cognition.Understanding;

/// <summary>
/// Operation UNDERSTANDING:
///
/// Interprets operational observations as evidence of Commander activity.
///
/// This component proposes activity meaning from authoritative observations.
///
/// It does not mutate Commander State.
/// It does not determine persistent objectives.
/// It does not perform judgement or communication.
///
/// Initial supported evidence:
/// - Genetic Sampler selected -> BiologicalSampling
///
/// Additional activity rules must be introduced only from verified
/// telemetry and accepted scenarios.
/// </summary>
public sealed class ActivityInterpreter
{
    public CommanderActivity Interpret(
        Observation observation)
    {
        ArgumentNullException.ThrowIfNull(
            observation);

        if (!observation.EventName.Equals(
                "SelectedWeaponChanged",
                StringComparison.Ordinal))
        {
            return CommanderActivity.Unknown;
        }

        using JsonDocument document =
            JsonDocument.Parse(
                observation.RawData);

        JsonElement root =
            document.RootElement;

        if (!root.TryGetProperty(
                "SelectedWeapon",
                out JsonElement selectedWeapon) ||
            selectedWeapon.ValueKind != JsonValueKind.String)
        {
            return CommanderActivity.Unknown;
        }

        string? weapon =
            selectedWeapon.GetString();

        if (weapon?.Equals(
                "$humanoid_sampletool_name;",
                StringComparison.OrdinalIgnoreCase) == true)
        {
            return CommanderActivity.BiologicalSampling;
        }

        return CommanderActivity.Unknown;
    }
    public CommanderActivity Interpret(
    EliteStatus status)
    {
        ArgumentNullException.ThrowIfNull(
            status);

        if (status.SelectedWeapon?.Equals(
                "$humanoid_sampletool_name;",
                StringComparison.OrdinalIgnoreCase) == true)
        {
            return CommanderActivity.BiologicalSampling;
        }

        return CommanderActivity.Unknown;
    }
}