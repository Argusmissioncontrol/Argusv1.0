using System.Text.Json;
using Argus.Core.Cognition.Concepts;

namespace Argus.Core.Cognition.Perception;

/// <summary>
/// Operation CONTEXT:
///
/// Perceives authoritative Elite journal events.
///
/// This component converts raw journal evidence into an
/// Observation while preserving the event as reported.
///
/// It does not assign contextual meaning.
/// It does not mutate Commander State.
/// It does not perform judgement or communication.
/// </summary>
public sealed class JournalPerception
{
    public Observation? Perceive(
        string journalLine)
    {
        using JsonDocument document =
            JsonDocument.Parse(
                journalLine);

        JsonElement root =
            document.RootElement;

        if (!root.TryGetProperty(
                "event",
                out JsonElement eventProperty))
        {
            return null;
        }

        if (!root.TryGetProperty(
                "timestamp",
                out JsonElement timestampProperty))
        {
            return null;
        }

        string? eventName =
            eventProperty.GetString();

        string? timestampText =
            timestampProperty.GetString();

        if (string.IsNullOrWhiteSpace(eventName) ||
            !DateTimeOffset.TryParse(
                timestampText,
                out DateTimeOffset timestamp))
        {
            return null;
        }

        return new Observation(
    EventName: eventName,
    Timestamp: timestamp,
    RawData: journalLine);
    }
}