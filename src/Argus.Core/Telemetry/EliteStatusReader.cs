using System.IO;
using Argus.Core.Cognition.Perception;
using Argus.Core.Journal;

namespace Argus.Core.Telemetry;

/// <summary>
/// Operation SCAVENGER:
///
/// Reads the current authoritative Elite Dangerous Status.json snapshot.
///
/// This component performs acquisition only.
/// It does not infer activity, intent, context, judgement, or communication.
///
/// Status.json shares the Elite Dangerous journal directory, so this reader
/// reuses JournalLocator's established directory resolution rather than
/// duplicating Frontier path knowledge.
///
/// Future telemetry files should receive their own readers only when an
/// accepted ARGUS capability demonstrates the need.
/// </summary>
public sealed class EliteStatusReader
{
    private readonly JournalLocator _journalLocator;
    private readonly EliteStatusParser _statusParser;

    public EliteStatusReader(
        JournalLocator journalLocator,
        EliteStatusParser statusParser)
    {
        _journalLocator =
            journalLocator;

        _statusParser =
            statusParser;
    }

    public EliteStatus? ReadCurrent()
    {
        string statusPath =
            Path.Combine(
                _journalLocator.GetDefaultJournalDirectory(),
                "Status.json");

        if (!File.Exists(
                statusPath))
        {
            return null;
        }

        string statusJson =
            File.ReadAllText(
                statusPath);

        if (string.IsNullOrWhiteSpace(
                statusJson))
        {
            return null;
        }

        return _statusParser.Parse(
            statusJson);
    }
}