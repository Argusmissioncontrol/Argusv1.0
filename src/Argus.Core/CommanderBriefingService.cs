using System.Linq;
using System.Text.Json;

namespace Argus.Core;

public class CommanderBriefingService
{
    private CommanderBriefing _briefing = new();
    private CommanderState _state = new();
    private bool _activityResolved;

    public CommanderBriefing Build(IEnumerable<string> journalLines)
    {
        _briefing = new CommanderBriefing();
        _state = new CommanderState();
        _activityResolved = false;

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

    private void ProcessMaterialCollected(JsonElement root)
    {
        SetActivity(CommanderActivity.MaterialProspecting);
    }
    private void ProcessLocation(JsonElement root)
    {
        if (_briefing.System == CommanderBriefing.Unknown &&
            root.TryGetProperty("StarSystem", out var systemProperty) &&
            systemProperty.ValueKind == JsonValueKind.String)
        {
            _state.SetCurrentSystem(
                systemProperty.GetString()
                ?? CommanderBriefing.Unknown
            );

            _briefing.System =
                _state.CurrentSystem
                ?? CommanderBriefing.Unknown;
        }

        if (_briefing.Location == CommanderBriefing.Unknown)
        {
            if (root.TryGetProperty("StationName", out var stationProperty) &&
                stationProperty.ValueKind == JsonValueKind.String)
            {
                _briefing.Location =
                    stationProperty.GetString()
                    ?? CommanderBriefing.Unknown;
            }
            else if (root.TryGetProperty("Body", out var bodyProperty) &&
                     bodyProperty.ValueKind == JsonValueKind.String)
            {
                _briefing.Location =
                    bodyProperty.GetString()
                    ?? CommanderBriefing.Unknown;
            }
        }

        if (_briefing.Status == CommanderBriefing.Unknown &&
            root.TryGetProperty("Docked", out var dockedProperty) &&
            dockedProperty.ValueKind is JsonValueKind.True or JsonValueKind.False &&
            dockedProperty.GetBoolean())
        {
            SetStatus(CommanderStatus.Docked);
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
        SetStatus(CommanderStatus.Landed);
        SetActivity(CommanderActivity.Idle);

        if (root.TryGetProperty("StarSystem", out var systemProperty) &&
    systemProperty.ValueKind == JsonValueKind.String)
        {
            _state.SetCurrentSystem(systemProperty.GetString()
                ?? CommanderBriefing.Unknown);

            _briefing.System =
    _state.CurrentSystem
    ?? CommanderBriefing.Unknown;
        }

        if (root.TryGetProperty("Body", out var bodyProperty) &&
            bodyProperty.ValueKind == JsonValueKind.String)
        {
            var body = bodyProperty.GetString();

            _briefing.Location = body is null
                ? CommanderBriefing.Unknown
                : $"Surface of {body}";
        }
    }
    private void ProcessLiftoff(JsonElement root)
    {
        SetStatus(CommanderStatus.Flying);

        if (root.TryGetProperty("StarSystem", out var systemProperty) &&
            systemProperty.ValueKind == JsonValueKind.String)
        {
            _state.SetCurrentSystem(systemProperty.GetString()
                 ?? CommanderBriefing.Unknown);

            _briefing.System =
    _state.CurrentSystem
    ?? CommanderBriefing.Unknown;
        }

        if (root.TryGetProperty("Body", out var bodyProperty) &&
            bodyProperty.ValueKind == JsonValueKind.String)
        {
            var body = bodyProperty.GetString();

            _briefing.Location = body is null
                ? CommanderBriefing.Unknown
                : $"Surface of {body}";
        }
    }

    private void ProcessDocked(JsonElement root)
    {
        SetStatus(CommanderStatus.Docked);

        if (root.TryGetProperty("StarSystem", out var systemProperty) &&
            systemProperty.ValueKind == JsonValueKind.String)
        {
            _state.SetCurrentSystem(systemProperty.GetString()
    ?? CommanderBriefing.Unknown);

            _briefing.System =
    _state.CurrentSystem
    ?? CommanderBriefing.Unknown;
        }

        if (root.TryGetProperty("StationName", out var stationProperty) &&
            stationProperty.ValueKind == JsonValueKind.String)
        {
            _briefing.Location =
    stationProperty.GetString()
    ?? CommanderBriefing.Unknown;
        }
    }
    private void ProcessUndocked(JsonElement root)
    {
        SetStatus(CommanderStatus.Flying);

        if (root.TryGetProperty("StarSystem", out var systemProperty) &&
    systemProperty.ValueKind == JsonValueKind.String)
        {
            _state.SetCurrentSystem(systemProperty.GetString()
                ?? CommanderBriefing.Unknown);

            _briefing.System =
    _state.CurrentSystem
    ?? CommanderBriefing.Unknown;
        }

        if (root.TryGetProperty("StationName", out var stationProperty) &&
            stationProperty.ValueKind == JsonValueKind.String)
        {
            _briefing.Location =
    stationProperty.GetString()
    ?? CommanderBriefing.Unknown;
        }
    }

    private void ProcessStartJump(JsonElement root)
    {
        if (!root.TryGetProperty("JumpType", out var jumpTypeProperty) ||
            jumpTypeProperty.ValueKind != JsonValueKind.String)
        {
            return;
        }

        var jumpType = jumpTypeProperty.GetString();

        if (string.Equals(
                jumpType,
                "Hyperspace",
                StringComparison.OrdinalIgnoreCase))
        {
            SetActivity(CommanderActivity.Jumping);
        }
    }
    private void ProcessFsdJump(JsonElement root)
    {
        SetStatus(CommanderStatus.Flying);



        if (root.TryGetProperty("StarSystem", out var systemProperty) &&
            systemProperty.ValueKind == JsonValueKind.String)
        {
            _state.SetCurrentSystem(
                systemProperty.GetString()
                    ?? CommanderBriefing.Unknown
            );

            _briefing.System =
    _state.CurrentSystem
    ?? CommanderBriefing.Unknown;
        }
        _briefing.Location = "In system";
    }

    private void ProcessSupercruiseEntry(JsonElement root)
    {
        SetStatus(CommanderStatus.Supercruise);

        if (root.TryGetProperty("StarSystem", out var systemProperty) &&
            systemProperty.ValueKind == JsonValueKind.String)
        {
            _state.SetCurrentSystem(systemProperty.GetString()
                ?? CommanderBriefing.Unknown);

            _briefing.System =
    _state.CurrentSystem
    ?? CommanderBriefing.Unknown;
        }

        _briefing.Location = "In system";
    }

    private void ProcessSupercruiseExit(JsonElement root)
    {
        if (_briefing.Status == CommanderBriefing.Unknown)
        {
            SetStatus(CommanderStatus.Flying);
        }

        if (_briefing.Location == CommanderBriefing.Unknown &&
            root.TryGetProperty("Body", out var bodyProperty) &&
            bodyProperty.ValueKind == JsonValueKind.String)
        {
            _briefing.Location =
    bodyProperty.GetString()
    ?? CommanderBriefing.Unknown;
        }
    }
    private void ProcessApproachBody(JsonElement root)
    {
        SetStatus(CommanderStatus.Supercruise);

        if (root.TryGetProperty("Body", out var bodyProperty) &&
            bodyProperty.ValueKind == JsonValueKind.String)
        {
            _briefing.Location =
    bodyProperty.GetString()
    ?? CommanderBriefing.Unknown;
        }
    }
    private void ProcessLaunchSRV(JsonElement root)
    {
        SetStatus(CommanderStatus.SRV);
    }
    private void ProcessDockSRV(JsonElement root)
    {
        SetStatus(CommanderStatus.InShip);
    }
    private void ProcessSellOrganicData(JsonElement root)
    {
        SetActivity(CommanderActivity.Unknown);
        _briefing.Species = "Completed";
        _briefing.Progress = "Sold";
    }
    private void DispatchEvent(string eventName, JsonElement root)
    {
        if (eventName == "ScanOrganic")
        {
            ProcessScanOrganic(root, !_activityResolved);

            if (!_activityResolved &&
                _briefing.Activity != CommanderBriefing.Unknown)
            {
                _activityResolved = true;
            }
        }

        if (eventName == "SellOrganicData" &&
            !_activityResolved)
        {
            ProcessSellOrganicData(root);
            _activityResolved = true;
        }
        if (eventName == "LaunchSRV" &&
    _briefing.Status == CommanderBriefing.Unknown)
        {
            ProcessLaunchSRV(root);
        }
        if (eventName == "StartJump" &&
            !_activityResolved)
        {
            ProcessStartJump(root);

            if (_briefing.Activity != CommanderBriefing.Unknown)
            {
                _activityResolved = true;
            }
        }
        if (eventName == "FSDJump" &&
            !_activityResolved)
        {
            SetActivity(CommanderActivity.InTransit);
            _activityResolved = true;
        }

        if (eventName == "DockSRV" &&
            _briefing.Status == CommanderBriefing.Unknown)
        {
            ProcessDockSRV(root);
        }
        if (eventName == "MaterialCollected" &&
    !_activityResolved)
        {
            ProcessMaterialCollected(root);
            _activityResolved = true;
        }
        if (eventName == "Embark" &&
            (_briefing.Status == CommanderBriefing.Unknown ||
             !_activityResolved))
        {
            ProcessEmbark(root);
            _activityResolved = true;
        }
        if (eventName == "Disembark" &&
                    _briefing.Status == CommanderBriefing.Unknown)
        {
            ProcessDisembark(root);

        }



        if (eventName == "Touchdown" &&
            (_briefing.Status == CommanderBriefing.Unknown ||
             !_activityResolved))
        {
            ProcessTouchdown(root);
            _activityResolved = true;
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

    private void ProcessScanOrganic(
        JsonElement root,
        bool resolveActivity)
    {
        if (resolveActivity)
        {
            SetActivity(CommanderActivity.BiologicalSampling);
        }

        if (_briefing.Status == CommanderBriefing.Unknown)
        {
            SetStatus(CommanderStatus.OnFoot);
        }

        if (_briefing.Species == CommanderBriefing.Unknown &&
            root.TryGetProperty("Species_Localised", out var speciesProperty) &&
            speciesProperty.ValueKind == JsonValueKind.String)
        {
            _briefing.Species =
    speciesProperty.GetString()
    ?? CommanderBriefing.Unknown;
        }

        if (_briefing.Progress == CommanderBriefing.Unknown &&
            root.TryGetProperty("ScanType", out var scanTypeProperty) &&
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
            SetStatus(
                srvProperty.GetBoolean()
                    ? CommanderStatus.SRV
                    : CommanderStatus.InShip
            );
        }


        _briefing.Status = FormatStatus(_state.Status);
        SetActivity(CommanderActivity.Idle);
    }

    private void ProcessDisembark(JsonElement root)
    {
        SetStatus(CommanderStatus.OnFoot);

        if (root.TryGetProperty("Body", out var bodyProperty) &&
            bodyProperty.ValueKind == JsonValueKind.String)
        {
            var body = bodyProperty.GetString();

            _briefing.Location = body is null
                ? CommanderBriefing.Unknown
                : $"Surface of {body}";
        }
    }
    private void SetStatus(CommanderStatus status)
    {
        _state.SetStatus(status);
        _briefing.Status = FormatStatus(status);
    }
    private void SetActivity(CommanderActivity activity)
    {
        _state.SetActivity(activity);
        _briefing.Activity = FormatActivity(activity);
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
            CommanderActivity.MaterialProspecting => "Material prospecting",
            CommanderActivity.Jumping => "Jumping",
            CommanderActivity.InTransit => "In Transit",
            CommanderActivity.Idle => "Idle",
            _ => CommanderBriefing.Unknown
        };
    }
}