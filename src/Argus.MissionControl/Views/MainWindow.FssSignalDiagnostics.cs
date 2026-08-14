using System.Globalization;
using Argus.Core;
using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Understanding;

namespace Argus.MissionControl.Views;

// -----------------------------------------------------------------------------
// FM-036 developer projection.
//
// Mission Control supplies fresh Observations to Core-owned FssSignalResolver.
//
// Core owns signal classification.
//
// Mission Control only exposes the already-established Understanding so live
// Elite evidence can be inspected.
//
// This component deliberately does not:
//
// - classify raw Frontier signal identifiers;
// - retain survey World Knowledge;
// - assign behavioural significance;
// - claim autonomous attention;
// - perform Judgement;
// - communicate;
// - trigger Voice.
// -----------------------------------------------------------------------------

public partial class MainWindow
{
    private readonly FssSignalResolver
        _fssSignalResolver =
            new();


    private IReadOnlyList<FssSignalUnderstanding> DiagnoseFreshFssSignals(
        IReadOnlyList<Observation> observations)
    {
        IReadOnlyList<FssSignalUnderstanding> signals =
            _fssSignalResolver.Resolve(
                observations);


        foreach (
            FssSignalUnderstanding signal
            in signals)
        {
            AddDevDiagnostic(
                "UNDERSTANDING",
                FormatFssSignal(
                    signal));
        }


        return signals;
    }


    private static string FormatFssSignal(
        FssSignalUnderstanding signal)
    {
        var parts =
            new List<string>
            {
                "FSS SIGNAL",
                $"Domain={signal.Domain}",
                $"Kind={signal.Kind}",
                $"System={FormatNullable(signal.SystemAddress)}",
                $"SignalType={FormatText(signal.SignalType)}",
                $"Name={FormatSignalName(signal)}"
            };


        if (!string.IsNullOrWhiteSpace(
                signal.UssType))
        {
            parts.Add(
                $"USSType={signal.UssType}");
        }


        if (!string.IsNullOrWhiteSpace(
                signal.UssTypeLocalised))
        {
            parts.Add(
                $"USSName={signal.UssTypeLocalised}");
        }


        if (signal.ThreatLevel.HasValue)
        {
            parts.Add(
                $"ThreatRaw={signal.ThreatLevel.Value}");
        }


        if (signal.TimeRemaining.HasValue)
        {
            parts.Add(
                "RemainingRaw=" +
                signal.TimeRemaining.Value.ToString(
                    "0.###",
                    CultureInfo.InvariantCulture));
        }


        if (!string.IsNullOrWhiteSpace(
                signal.SpawningFaction))
        {
            parts.Add(
                $"Faction={signal.SpawningFaction}");
        }


        if (!string.IsNullOrWhiteSpace(
                signal.SpawningPower))
        {
            parts.Add(
                $"Power={signal.SpawningPower}");
        }


        if (!string.IsNullOrWhiteSpace(
                signal.OpposingPower))
        {
            parts.Add(
                $"OpposingPower={signal.OpposingPower}");
        }


        if (signal.IsStation.HasValue)
        {
            parts.Add(
                $"IsStation={signal.IsStation.Value}");
        }


        return string.Join(
            " | ",
            parts);
    }


    private static string FormatSignalName(
        FssSignalUnderstanding signal)
    {
        if (!string.IsNullOrWhiteSpace(
                signal.SignalNameLocalised))
        {
            return signal.SignalNameLocalised;
        }


        return FormatText(
            signal.SignalName);
    }


    private static string FormatText(
        string? value)
    {
        return string.IsNullOrWhiteSpace(
                value)
            ? CommanderBriefing.Unknown
            : value;
    }


    private static string FormatNullable(
        long? value)
    {
        return value.HasValue
            ? value.Value.ToString(
                CultureInfo.InvariantCulture)
            : CommanderBriefing.Unknown;
    }
}