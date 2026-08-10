using System.Text.Json;

namespace Argus.Core;

/// <summary>
/// Owns accepted system-level survey completion Knowledge reconstructed from
/// Elite journal evidence.
///
/// Supported evidence:
///
/// FSSAllBodiesFound
///     -> Frontier has reported all bodies in the system as found;
///     -> explicit body count.
///
/// This component deliberately does not:
///
/// - own biological body Knowledge;
/// - infer Commander intent;
/// - perform Judgement;
/// - communicate.
///
/// Systems are keyed by SystemAddress.
///
/// Evidence freshness and semantic-change freshness are tracked separately.
///
/// A newer repeated event may be legitimate newer evidence without establishing
/// newly changed meaning.
/// </summary>
public sealed class SystemSurveyKnowledge
{
    private readonly Dictionary<
        long,
        SystemSurveyCompletionKnowledge> _systems =
            new();


    public IReadOnlyCollection<SystemSurveyCompletionKnowledge> Systems =>
        new List<SystemSurveyCompletionKnowledge>(
            _systems.Values);


    public SystemSurveyCompletionKnowledge? Find(
        long systemAddress)
    {
        if (_systems.TryGetValue(
                systemAddress,
                out SystemSurveyCompletionKnowledge? knowledge))
        {
            return knowledge;
        }


        return null;
    }


    public void Observe(
        IEnumerable<string> journalLines)
    {
        foreach (string line in journalLines)
        {
            if (line.IndexOf(
                    "FSSAllBodiesFound",
                    StringComparison.Ordinal) < 0)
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
                continue;
            }


            using (document)
            {
                JsonElement root =
                    document.RootElement;


                if (
                    !TryGetString(
                        root,
                        "event",
                        out string eventName) ||
                    !eventName.Equals(
                        "FSSAllBodiesFound",
                        StringComparison.Ordinal)
                )
                {
                    continue;
                }


                if (
                    !root.TryGetProperty(
                        "SystemAddress",
                        out JsonElement systemAddressProperty) ||
                    !systemAddressProperty.TryGetInt64(
                        out long systemAddress)
                )
                {
                    continue;
                }


                if (
                    !root.TryGetProperty(
                        "Count",
                        out JsonElement countProperty) ||
                    !countProperty.TryGetInt32(
                        out int bodyCount)
                )
                {
                    continue;
                }


                ProcessCompletion(
                    systemAddress,
                    GetSystemName(
                        root),
                    bodyCount,
                    GetObservedAtUtc(
                        root));
            }
        }
    }


    private void ProcessCompletion(
        long systemAddress,
        string systemName,
        int bodyCount,
        DateTimeOffset? observedAtUtc)
    {
        if (!_systems.TryGetValue(
                systemAddress,
                out SystemSurveyCompletionKnowledge? existing))
        {
            _systems[systemAddress] =
                new SystemSurveyCompletionKnowledge(
                    SystemAddress:
                        systemAddress,
                    SystemName:
                        systemName,
                    BodyCount:
                        bodyCount,
                    CompletedObservedAtUtc:
                        observedAtUtc,
                    CompletedChangedAtUtc:
                        observedAtUtc);

            return;
        }


        if (!ShouldAccept(
                existing.CompletedObservedAtUtc,
                observedAtUtc))
        {
            return;
        }


        bool meaningChanged =
            existing.BodyCount !=
            bodyCount;


        string resolvedSystemName =
            string.IsNullOrWhiteSpace(
                systemName)
                ? existing.SystemName
                : systemName;


        DateTimeOffset? changedAtUtc =
            meaningChanged
                ? observedAtUtc
                : existing.CompletedChangedAtUtc;


        _systems[systemAddress] =
            new SystemSurveyCompletionKnowledge(
                SystemAddress:
                    systemAddress,
                SystemName:
                    resolvedSystemName,
                BodyCount:
                    bodyCount,
                CompletedObservedAtUtc:
                    observedAtUtc,
                CompletedChangedAtUtc:
                    changedAtUtc);
    }


    private static bool ShouldAccept(
        DateTimeOffset? existingObservedAtUtc,
        DateTimeOffset? incomingObservedAtUtc)
    {
        if (
            incomingObservedAtUtc.HasValue &&
            !existingObservedAtUtc.HasValue)
        {
            return true;
        }


        if (!incomingObservedAtUtc.HasValue)
        {
            return false;
        }


        return
            incomingObservedAtUtc.Value >=
            existingObservedAtUtc!.Value;
    }


    private static string GetSystemName(
        JsonElement root)
    {
        if (
            TryGetString(
                root,
                "SystemName",
                out string systemName))
        {
            return systemName;
        }


        return CommanderBriefing.Unknown;
    }


    private static DateTimeOffset? GetObservedAtUtc(
        JsonElement root)
    {
        if (
            !TryGetString(
                root,
                "timestamp",
                out string timestampText) ||
            !DateTimeOffset.TryParse(
                timestampText,
                out DateTimeOffset timestamp))
        {
            return null;
        }


        return timestamp.ToUniversalTime();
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
                JsonValueKind.String)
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
