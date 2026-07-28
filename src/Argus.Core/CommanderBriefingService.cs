using System.Linq;
using System.Text.Json;

namespace Argus.Core;

public class CommanderBriefingService
{
    private readonly CommanderBriefing _briefing = new();
    private readonly CommanderState _state = new();

    public CommanderBriefing Build(IEnumerable<string> journalLines)
    {
        _briefing.Status = CommanderBriefing.Unknown;
        _briefing.Activity = CommanderBriefing.Unknown;
        _briefing.Location = CommanderBriefing.Unknown;
        _briefing.System = CommanderBriefing.Unknown;
        _briefing.Species = CommanderBriefing.Unknown;
        _briefing.Progress = CommanderBriefing.Unknown;

        foreach (var line in journalLines.Reverse())
        {
            JsonDocument journalEvent;

            try
            {
                journalEvent = JsonDocument.Parse(line);
            }
            catch (JsonException)
            {
                continue;
            }

            using (journalEvent)
            {
                var root = journalEvent.RootElement;

                if (!root.TryGetProperty("event", out var eventProperty))
                {
                    continue;
                }

                var eventName = eventProperty.GetString();

                if (eventName is null)
                {
                    continue;
                }

                DispatchEvent(eventName, root);

                if (BriefingComplete())
                {
                    break;
                }
            }
        }

        return _briefing;
    }

    private void ProcessLocation(JsonElement root)
    {
        if (_briefing.System == "Unknown" &&
    root.TryGetProperty("StarSystem", out var systemProperty) &&
    systemProperty.ValueKind == JsonValueKind.String)
        {
            _state.SetCurrentSystem(systemProperty.GetString()
                ?? CommanderBriefing.Unknown);

            _briefing.System = _state.CurrentSystem;
        }

        if (_briefing.Location == "Unknown")
        {
            if (root.TryGetProperty("StationName", out var stationProperty) &&
                stationProperty.ValueKind == JsonValueKind.String)
            {
                _briefing.Location = stationProperty.GetString();
            }
            else if (root.TryGetProperty("Body", out var bodyProperty) &&
                     bodyProperty.ValueKind == JsonValueKind.String)
            {
                _briefing.Location = bodyProperty.GetString();
            }
        }

        if (_briefing.Status == "Unknown" &&
            root.TryGetProperty("Docked", out var dockedProperty) &&
            dockedProperty.ValueKind is JsonValueKind.True or JsonValueKind.False &&
            dockedProperty.GetBoolean())
        {
            _state.SetStatus(CommanderStatus.Docked);
            _briefing.Status = FormatStatus(_state.Status);
        }
    }

    private bool BriefingComplete()
    {
        return _briefing.Status != "Unknown"
            && _briefing.Location != "Unknown"
            && _briefing.System != "Unknown"
            && _briefing.Activity != "Unknown"
            && _briefing.Species != "Unknown"
            && _briefing.Progress != "Unknown";
    }

    private void ProcessTouchdown(JsonElement root)
    {
        _state.SetStatus(CommanderStatus.Landed);
        _briefing.Status = FormatStatus(_state.Status);

        if (root.TryGetProperty("StarSystem", out var systemProperty) &&
    systemProperty.ValueKind == JsonValueKind.String)
        {
            _state.SetCurrentSystem(systemProperty.GetString()
                ?? CommanderBriefing.Unknown);

            _briefing.System = _state.CurrentSystem;
        }

        if (root.TryGetProperty("Body", out var bodyProperty) &&
            bodyProperty.ValueKind == JsonValueKind.String)
        {
            _briefing.Location = bodyProperty.GetString();
        }
    }
    private void ProcessLiftoff(JsonElement root)
    {
        _state.SetStatus(CommanderStatus.Flying);
        _briefing.Status = FormatStatus(_state.Status);

        if (root.TryGetProperty("StarSystem", out var systemProperty) &&
            systemProperty.ValueKind == JsonValueKind.String)
        {
            _state.SetCurrentSystem(systemProperty.GetString()
                 ?? CommanderBriefing.Unknown);

            _briefing.System = _state.CurrentSystem;
        }

        if (root.TryGetProperty("Body", out var bodyProperty) &&
            bodyProperty.ValueKind == JsonValueKind.String)
        {
            _briefing.Location = bodyProperty.GetString();
        }
    }

    private void ProcessDocked(JsonElement root)
    {
        _state.SetStatus(CommanderStatus.Docked);
        _briefing.Status = FormatStatus(_state.Status);

        if (root.TryGetProperty("StarSystem", out var systemProperty) &&
            systemProperty.ValueKind == JsonValueKind.String)
        {
            _state.SetCurrentSystem(systemProperty.GetString()
    ?? CommanderBriefing.Unknown);

            _briefing.System = _state.CurrentSystem;
        }

        if (root.TryGetProperty("StationName", out var stationProperty) &&
            stationProperty.ValueKind == JsonValueKind.String)
        {
            _briefing.Location = stationProperty.GetString();
        }
    }
    private void ProcessUndocked(JsonElement root)
    {
        _state.SetStatus(CommanderStatus.Flying);
        _briefing.Status = FormatStatus(_state.Status);

        if (root.TryGetProperty("StarSystem", out var systemProperty) &&
    systemProperty.ValueKind == JsonValueKind.String)
        {
            _state.SetCurrentSystem(systemProperty.GetString()
                ?? CommanderBriefing.Unknown);

            _briefing.System = _state.CurrentSystem;
        }

        if (root.TryGetProperty("StationName", out var stationProperty) &&
            stationProperty.ValueKind == JsonValueKind.String)
        {
            _briefing.Location = stationProperty.GetString();
        }
    }
    private void ProcessFsdJump(JsonElement root)
    {
        _state.SetStatus(CommanderStatus.Flying);
        _briefing.Status = FormatStatus(_state.Status);

        if (root.TryGetProperty("StarSystem", out var systemProperty) &&
            systemProperty.ValueKind == JsonValueKind.String)
        {
            _state.SetCurrentSystem(systemProperty.GetString()
                ?? CommanderBriefing.Unknown);

            _briefing.System = _state.CurrentSystem;
        }

        _briefing.Location = "In system";
    }
    private void ProcessSupercruiseEntry(JsonElement root)
    {
        _state.SetStatus(CommanderStatus.Supercruise);
        _briefing.Status = FormatStatus(_state.Status);

        if (root.TryGetProperty("StarSystem", out var systemProperty) &&
            systemProperty.ValueKind == JsonValueKind.String)
        {
            _state.SetCurrentSystem(systemProperty.GetString()
                ?? CommanderBriefing.Unknown);

            _briefing.System = _state.CurrentSystem;
        }

        _briefing.Location = "In system";
    }
    private void ProcessSupercruiseExit(JsonElement root)
    {
        _state.SetStatus(CommanderStatus.Flying);
        _briefing.Status = FormatStatus(_state.Status);

        if (root.TryGetProperty("Body", out var bodyProperty) &&
            bodyProperty.ValueKind == JsonValueKind.String)
        {
            _briefing.Location = bodyProperty.GetString();
        }
    }
    private void ProcessApproachBody(JsonElement root)
    {
        _state.SetStatus(CommanderStatus.Supercruise);
        _briefing.Status = FormatStatus(_state.Status);

        if (root.TryGetProperty("Body", out var bodyProperty) &&
            bodyProperty.ValueKind == JsonValueKind.String)
        {
            _briefing.Location = bodyProperty.GetString();
        }
    }
    private void ProcessSellOrganicData(JsonElement root)
    {
        _state.SetActivity(CommanderActivity.OrganicDataSold);
        _briefing.Activity = FormatActivity(_state.Activity);
        _briefing.Species = "Completed";
        _briefing.Progress = "Sold";
    }
    private void DispatchEvent(string eventName, JsonElement root)
    {
        if (eventName == "ScanOrganic" &&
            _briefing.Activity == CommanderBriefing.Unknown)
        {
            ProcessScanOrganic(root);
        }

        if (eventName == "SellOrganicData" &&
            _briefing.Activity == CommanderBriefing.Unknown)
        {
            ProcessSellOrganicData(root);
        }

        if (eventName == "Embark" &&
            _briefing.Status == CommanderBriefing.Unknown)
        {
            ProcessEmbark(root);
        }
        if (eventName == "Disembark" &&
                    _briefing.Status == CommanderBriefing.Unknown)
        {
            ProcessDisembark(root);
        }
        if (eventName == "Touchdown" &&
                    _briefing.Status == CommanderBriefing.Unknown)
        {
            ProcessTouchdown(root);
        }

        if (eventName == "Liftoff" &&
            _briefing.Status == CommanderBriefing.Unknown)
        {
            ProcessLiftoff(root);
        }

        if (eventName == "Docked" &&
            _briefing.Status == CommanderBriefing.Unknown)
        {
            ProcessDocked(root);
        }

        if (eventName == "Undocked" &&
            _briefing.Status == CommanderBriefing.Unknown)
        {
            ProcessUndocked(root);
        }

        if (eventName == "FSDJump" &&
            _briefing.System == CommanderBriefing.Unknown)
        {
            ProcessFsdJump(root);
        }

        if (eventName == "SupercruiseEntry" &&
            _briefing.Status == CommanderBriefing.Unknown)
        {
            ProcessSupercruiseEntry(root);
        }

        if (eventName == "SupercruiseExit" &&
            _briefing.Location == CommanderBriefing.Unknown)
        {
            ProcessSupercruiseExit(root);
        }

        if (eventName == "ApproachBody" &&
            _briefing.Location == CommanderBriefing.Unknown)
        {
            ProcessApproachBody(root);
        }

        if (eventName == "Location" &&
            (_briefing.System == CommanderBriefing.Unknown ||
             _briefing.Location == CommanderBriefing.Unknown))
        {
            ProcessLocation(root);
        }

    }

    private void ProcessScanOrganic(JsonElement root)
    {
        _state.SetActivity(CommanderActivity.BiologicalSampling);
        _briefing.Activity = FormatActivity(_state.Activity);

        if (_briefing.Status == CommanderBriefing.Unknown)
        {
            _state.SetStatus(CommanderStatus.OnFoot);
            _briefing.Status = FormatStatus(_state.Status);
        }

        if (root.TryGetProperty("Species_Localised", out var speciesProperty) &&
            speciesProperty.ValueKind == JsonValueKind.String)
        {
            _briefing.Species = speciesProperty.GetString();
        }

        if (root.TryGetProperty("ScanType", out var scanTypeProperty) &&
            scanTypeProperty.ValueKind == JsonValueKind.String)
        {
            var scanType = scanTypeProperty.GetString();

            _briefing.Progress = scanType switch
            {
                "Log" => "1 of 3",
                "Sample" => "2 of 3",
                "Analyse" => "3 of 3",
                _ => "Unknown"
            };
        }
    }
    private void ProcessEmbark(JsonElement root)
    {
        if (root.TryGetProperty("SRV", out var srvProperty) &&
            srvProperty.ValueKind is JsonValueKind.True or JsonValueKind.False)
        {
            _state.SetStatus(
    srvProperty.GetBoolean()
        ? CommanderStatus.SRV
        : CommanderStatus.InShip
);

            _briefing.Status = FormatStatus(_state.Status);
        }
    }
    private void ProcessDisembark(JsonElement root)
    {
        _state.SetStatus(CommanderStatus.OnFoot);
        _briefing.Status = FormatStatus(_state.Status);
    }
    private static string FormatStatus(CommanderStatus status)
    {
        return status switch
        {
            CommanderStatus.OnFoot => "On foot",
            CommanderStatus.InShip => "In ship",
            CommanderStatus.Supercruise => "Supercruise",
            CommanderStatus.Docked => "Docked",
            CommanderStatus.Flying => "Flying",
            CommanderStatus.Landed => "Landed",
            CommanderStatus.SRV => "SRV",
            _ => CommanderBriefing.Unknown
        };
    }
    private static string FormatActivity(CommanderActivity activity)
    {
        return activity switch
        {
            CommanderActivity.BiologicalSampling => "Biological sampling",
            CommanderActivity.OrganicDataSold => "Organic data sold",
            _ => CommanderBriefing.Unknown
        };
    }
}
