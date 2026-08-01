using System.Linq;
using System.Text.Json;

namespace Argus.Core;

public class CommanderBriefingService
{
    private CommanderBriefing _briefing = new();
    private CommanderState _state = new();
    private bool _activityResolved;

    private string _rememberedSpecies =
    CommanderBriefing.Unknown;

    private ExobiologySampleProgress _rememberedSampleProgress =
        ExobiologySampleProgress.Unknown;
    /// <summary>
    /// Operation STATE OWNERSHIP:
    ///
    /// Exposes the authoritative Commander state reconstructed by
    /// the most recent journal build.
    ///
    /// Consumers may observe this state but ownership remains with
    /// CommanderBriefingService.
    ///
    /// Cognition should reason from this authoritative state rather
    /// than reverse-engineering presentation values from
    /// CommanderBriefing.
    /// </summary>
    public CommanderState State => _state;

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
        UpdateBriefingFromState();
        PreserveExobiologyKnowledge();
        return _briefing;
    }

    private bool BriefingComplete()
    {
        return _briefing.Status != CommanderBriefing.Unknown
            && _briefing.Location != CommanderBriefing.Unknown
            && _briefing.System != CommanderBriefing.Unknown
            && _briefing.Activity != CommanderBriefing.Unknown
            && _state.Species != CommanderBriefing.Unknown
            && _state.SampleProgress.IsKnown;
    }

    private void PreserveExobiologyKnowledge()
    {
        if (_state.Species != CommanderBriefing.Unknown)
        {
            _rememberedSpecies =
                _state.Species;
        }
        else if (_rememberedSpecies != CommanderBriefing.Unknown)
        {
            _state.SetSpecies(
                _rememberedSpecies);
        }

        if (_state.SampleProgress.IsKnown)
        {
            _rememberedSampleProgress =
                _state.SampleProgress;
        }
        else if (_rememberedSampleProgress.IsKnown)
        {
            _state.SetSampleProgress(
                _rememberedSampleProgress);
        }
    }
    private void DispatchEvent(string eventName, JsonElement root)
    {
        // Species and progress are mission context. Recover them from the
        // newest organic scan even when a newer event has already resolved
        // the commander's current activity.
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
            ProcessSellOrganicData();
            _activityResolved = true;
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

        if (eventName == "FSDJump")
        {
            if (!_activityResolved)
            {
                SetActivity(CommanderActivity.InTransit);
                _activityResolved = true;
            }

            ProcessFsdJump(root);
        }

        // Embarking into the ship changes occupancy, not the ship's movement
        // state. Reverse replay must continue until it finds Touchdown,
        // Liftoff, Docked, SupercruiseEntry, etc.
        if (eventName == "Embark" &&
            (_briefing.Status == CommanderBriefing.Unknown ||
             _briefing.Location == CommanderBriefing.Unknown ||
             !_activityResolved))
        {
            ProcessEmbark(root);

            if (!_activityResolved)
            {
                SetActivity(CommanderActivity.Idle);
                _activityResolved = true;
            }
        }

        if (eventName == "Disembark" &&
            (_briefing.Status == CommanderBriefing.Unknown ||
             _briefing.Location == CommanderBriefing.Unknown))
        {
            ProcessDisembark(root);
        }

        if (eventName == "LaunchSRV" &&
            (_briefing.Status == CommanderBriefing.Unknown ||
             _briefing.Location == CommanderBriefing.Unknown))
        {
            ProcessLaunchSRV(root);
        }

        // Docking the SRV means the commander is back aboard the landed ship.
        // It does not mean the ship is flying.
        if (eventName == "DockSRV" &&
            (_briefing.Status == CommanderBriefing.Unknown ||
             _briefing.Location == CommanderBriefing.Unknown ||
             !_activityResolved))
        {
            ProcessDockSRV(root);

            if (!_activityResolved)
            {
                SetActivity(CommanderActivity.Idle);
                _activityResolved = true;
            }
        }

        if (eventName == "MaterialCollected" &&
            !_activityResolved)
        {
            SetActivity(CommanderActivity.MaterialProspecting);
            _activityResolved = true;
        }

        if (eventName == "Touchdown" &&
            (_briefing.Status == CommanderBriefing.Unknown ||
             _briefing.Location == CommanderBriefing.Unknown ||
             _briefing.System == CommanderBriefing.Unknown ||
             !_activityResolved))
        {
            ProcessTouchdown(root);

            if (!_activityResolved)
            {
                SetActivity(CommanderActivity.Idle);
                _activityResolved = true;
            }
        }

        if (eventName == "Liftoff" &&
            (_briefing.Status == CommanderBriefing.Unknown ||
             _briefing.Location == CommanderBriefing.Unknown ||
             _briefing.System == CommanderBriefing.Unknown))
        {
            ProcessLiftoff(root);
        }

        if (eventName == "Docked" &&
            (_briefing.Status == CommanderBriefing.Unknown ||
             _briefing.Location == CommanderBriefing.Unknown ||
             _briefing.System == CommanderBriefing.Unknown ||
             !_activityResolved))
        {
            ProcessDocked(root);

            if (!_activityResolved)
            {
                SetActivity(CommanderActivity.Idle);
                _activityResolved = true;
            }
        }

        if (eventName == "Undocked" &&
            (_briefing.Status == CommanderBriefing.Unknown ||
             _briefing.Location == CommanderBriefing.Unknown ||
             _briefing.System == CommanderBriefing.Unknown))
        {
            ProcessUndocked(root);
        }

        if (eventName == "SupercruiseEntry" &&
            (_briefing.Status == CommanderBriefing.Unknown ||
             _briefing.Location == CommanderBriefing.Unknown ||
             _briefing.System == CommanderBriefing.Unknown ||
             !_activityResolved))
        {
            ProcessSupercruiseEntry(root);

            if (!_activityResolved)
            {
                SetActivity(CommanderActivity.InTransit);
                _activityResolved = true;
            }
        }

        if (eventName == "SupercruiseExit" &&
            (_briefing.Status == CommanderBriefing.Unknown ||
             _briefing.Location == CommanderBriefing.Unknown ||
             _briefing.System == CommanderBriefing.Unknown))
        {
            ProcessSupercruiseExit(root);
        }

        if (eventName == "ApproachBody" &&
            (_briefing.Status == CommanderBriefing.Unknown ||
             _briefing.Location == CommanderBriefing.Unknown))
        {
            ProcessApproachBody(root);
        }

        if (eventName == "Location" &&
            (_briefing.Status == CommanderBriefing.Unknown ||
             _briefing.Location == CommanderBriefing.Unknown ||
             _briefing.System == CommanderBriefing.Unknown))
        {
            ProcessLocation(root);
        }
    }

    private void ProcessTouchdown(JsonElement root)
    {
        SetStatusIfUnknown(CommanderStatus.Landed);
        SetSystemIfUnknown(root);
        SetSurfaceLocationIfUnknown(root);
    }

    private void ProcessLiftoff(JsonElement root)
    {
        SetStatusIfUnknown(CommanderStatus.Flying);
        SetSystemIfUnknown(root);

        // Liftoff means airborne, but still within the body's surface context.
        SetSurfaceLocationIfUnknown(root);
    }

    private void ProcessDocked(JsonElement root)
    {
        SetStatusIfUnknown(CommanderStatus.Docked);
        SetSystemIfUnknown(root);

        if (_briefing.Location == CommanderBriefing.Unknown &&
            TryGetString(root, "StationName", out var station))
        {
            _state.SetLocation(station);
            _briefing.Location = _state.Location;
        }
    }

    private void ProcessUndocked(JsonElement root)
    {
        SetStatusIfUnknown(CommanderStatus.Flying);
        SetSystemIfUnknown(root);

        // Once clear of the station, the useful generic location is the system.
        SetLocationIfUnknown("In system");
    }

    private void ProcessStartJump(JsonElement root)
    {
        if (!TryGetString(root, "JumpType", out var jumpType))
        {
            return;
        }

        if (string.Equals(
                jumpType,
                "Hyperspace",
                StringComparison.OrdinalIgnoreCase))
        {
            SetStatusIfUnknown(CommanderStatus.Hyperspace);
            SetActivity(CommanderActivity.Jumping);
            return;
        }

        if (string.Equals(
                jumpType,
                "Supercruise",
                StringComparison.OrdinalIgnoreCase))
        {
            SetActivity(CommanderActivity.InTransit);
        }
    }

    private void ProcessFsdJump(JsonElement root)
    {
        SetStatusIfUnknown(CommanderStatus.Flying);
        SetSystemIfUnknown(root);
        SetLocationIfUnknown("In system");
    }

    private void ProcessSupercruiseEntry(JsonElement root)
    {
        SetStatusIfUnknown(CommanderStatus.Supercruise);
        SetSystemIfUnknown(root);
        SetLocationIfUnknown("In system");
        SetActivity(CommanderActivity.InTransit);
    }


    private void ProcessSupercruiseExit(JsonElement root)
    {
        SetStatusIfUnknown(CommanderStatus.Flying);
        SetSystemIfUnknown(root);

        // A body in SupercruiseExit means the commander has arrived in that
        // body's local flight context. Preserve the richer surface wording.
        if (!SetSurfaceLocationIfUnknown(root))
        {
            SetLocationIfUnknown("In system");
        }
    }

    private void ProcessApproachBody(JsonElement root)
    {
        SetStatusIfUnknown(CommanderStatus.Supercruise);

        // ApproachBody can occur while the ship is still hundreds or thousands
        // of kilometres away. Keep the generic system-level location until an
        // actual SupercruiseExit, Touchdown, Disembark, or SRV event proves
        // that the commander is in the body's local surface context.
        SetLocationIfUnknown("In system");
    }

    private void ProcessLaunchSRV(JsonElement root)
    {
        SetStatusIfUnknown(CommanderStatus.SRV);
        SetEventLocationIfUnknown(root);
    }

    private void ProcessDockSRV(JsonElement root)
    {
        SetStatusIfUnknown(CommanderStatus.InShip);
        SetEventLocationIfUnknown(root);
    }

    private void ProcessEmbark(JsonElement root)
    {
        if (TryGetBoolean(root, "SRV", out var enteringSrv) &&
            enteringSrv)
        {
            SetStatusIfUnknown(CommanderStatus.SRV);
        }
        else
        {
            // Occupancy is useful when Embark is the newest journal fact.
            // A later Liftoff, SupercruiseEntry, Touchdown, or Docked event
            // will naturally supersede it during reverse reconstruction.
            SetStatusIfUnknown(CommanderStatus.InShip);
        }

        SetEventLocationIfUnknown(root);
    }

    private void ProcessDisembark(JsonElement root)
    {
        SetStatusIfUnknown(CommanderStatus.OnFoot);
        SetEventLocationIfUnknown(root);
    }

    private void ProcessSellOrganicData()
    {
        SetActivity(CommanderActivity.Idle);

        _state.SetSpecies("Completed");
        _state.SetSampleProgress(
            ExobiologySampleProgress.Unknown);
    }

    private void ProcessScanOrganic(
        JsonElement root,
        bool resolveActivity)
    {
        if (resolveActivity)
        {
            SetActivity(CommanderActivity.BiologicalSampling);
        }

        SetStatusIfUnknown(CommanderStatus.OnFoot);
        SetSurfaceLocationIfUnknown(root);

        if (_state.Species == CommanderBriefing.Unknown &&
     TryGetString(root, "Species_Localised", out var species))
        {
            _state.SetSpecies(species);
        }

        if (!_state.SampleProgress.IsKnown &&
    TryGetString(root, "ScanType", out var scanType))
        {
            ExobiologySampleProgress progress =
     scanType switch
     {
         "Log" =>
             new ExobiologySampleProgress(
                 Completed: 1,
                 Required: 3),

         "Sample" =>
             new ExobiologySampleProgress(
                 Completed: 2,
                 Required: 3),

         "Analyse" =>
             new ExobiologySampleProgress(
                 Completed: 3,
                 Required: 3),

         _ =>
             ExobiologySampleProgress.Unknown
     };

            _state.SetSampleProgress(progress);
        }
    }

    private void ProcessLocation(JsonElement root)
    {
        SetSystemIfUnknown(root);

        if (_briefing.Location == CommanderBriefing.Unknown)
        {
            if (TryGetString(root, "StationName", out var station))
            {
                _state.SetLocation(station);
                _briefing.Location = _state.Location;
            }
            else if (HasSurfaceCoordinates(root))
            {
                SetSurfaceLocationIfUnknown(root);
            }
            else
            {
                SetLocationIfUnknown("In system");
            }
        }

        if (_briefing.Status == CommanderBriefing.Unknown &&
            TryGetBoolean(root, "Docked", out var docked) &&
            docked)
        {
            SetStatus(CommanderStatus.Docked);
        }
    }

    private void SetSystemIfUnknown(JsonElement root)
    {
        if (_briefing.System != CommanderBriefing.Unknown ||
            !TryGetString(root, "StarSystem", out var system))
        {
            return;
        }

        _state.SetCurrentSystem(system);
        _briefing.System =
            _state.CurrentSystem
            ?? CommanderBriefing.Unknown;
    }

    private bool SetEventLocationIfUnknown(JsonElement root)
    {
        if (_briefing.Location != CommanderBriefing.Unknown)
        {
            return false;
        }

        if (TryGetBoolean(root, "OnStation", out var onStation) &&
            onStation &&
            TryGetString(root, "StationName", out var station))
        {
            _state.SetLocation(station);
            _briefing.Location = _state.Location;
            return true;
        }

        if (TryGetBoolean(root, "OnPlanet", out var onPlanet) &&
            onPlanet)
        {
            return SetSurfaceLocationIfUnknown(root);
        }

        // Some journal versions omit OnStation/OnPlanet but still include a
        // station name. Prefer that over incorrectly labelling it as a surface.
        if (TryGetString(root, "StationName", out station))
        {
            _state.SetLocation(station);
            _briefing.Location = _state.Location;
            return true;
        }

        return SetSurfaceLocationIfUnknown(root);
    }

    private bool SetSurfaceLocationIfUnknown(JsonElement root)
    {
        if (_briefing.Location != CommanderBriefing.Unknown ||
            !TryGetString(root, "Body", out var body))
        {
            return false;
        }

        _state.SetLocation($"Surface of {body}");
        _briefing.Location = _state.Location;
        return true;
    }

    private void SetLocationIfUnknown(string location)
    {
        if (_state.Location == CommanderBriefing.Unknown)
        {
            _state.SetLocation(location);

            // Temporary mirror while Communication still owns presentation.
            _briefing.Location = _state.Location;
        }
    }

    private void SetStatusIfUnknown(CommanderStatus status)
    {
        if (_briefing.Status == CommanderBriefing.Unknown)
        {
            SetStatus(status);
        }
    }

    private static bool HasSurfaceCoordinates(JsonElement root)
    {
        return root.TryGetProperty("Latitude", out _)
            || root.TryGetProperty("Longitude", out _);
    }

    private static bool TryGetString(
        JsonElement root,
        string propertyName,
        out string value)
    {
        value = string.Empty;

        if (!root.TryGetProperty(propertyName, out var property) ||
            property.ValueKind != JsonValueKind.String)
        {
            return false;
        }

        var parsed = property.GetString();

        if (string.IsNullOrWhiteSpace(parsed))
        {
            return false;
        }

        value = parsed;
        return true;
    }

    private static bool TryGetBoolean(
        JsonElement root,
        string propertyName,
        out bool value)
    {
        value = false;

        if (!root.TryGetProperty(propertyName, out var property) ||
            property.ValueKind is not (
                JsonValueKind.True or JsonValueKind.False))
        {
            return false;
        }

        value = property.GetBoolean();
        return true;
    }

    private void UpdateBriefingFromState()
    {
        _briefing.Status = FormatStatus(_state.Status);
        _briefing.Activity = FormatActivity(_state.Activity);

        _briefing.System =
            _state.CurrentSystem
            ?? CommanderBriefing.Unknown;

        _briefing.Location = _state.Location;

        _briefing.Species = _state.Species;
        _briefing.Progress =
    FormatSampleProgress(
        _state.SampleProgress);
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
            CommanderStatus.Hyperspace => "Hyperspace",
            CommanderStatus.Docked => "Docked",
            CommanderStatus.Flying => "Flying",
            CommanderStatus.Landed => "Landed",
            CommanderStatus.SRV => "SRV",
            _ => CommanderBriefing.Unknown
        };
    }

    private static string FormatActivity(
    CommanderActivity activity)
    {
        return activity switch
        {
            CommanderActivity.BiologicalSampling =>
                "Biological sampling",

            CommanderActivity.MaterialProspecting =>
                "Material prospecting",

            CommanderActivity.Jumping =>
                "Jumping",

            CommanderActivity.InTransit =>
                "In Transit",

            CommanderActivity.Idle =>
                "Idle",

            _ =>
                CommanderBriefing.Unknown
        };
    }

    private static string FormatSampleProgress(
    ExobiologySampleProgress progress)
    {
        if (!progress.IsKnown)
        {
            return CommanderBriefing.Unknown;
        }

        return $"{progress.Completed} of {progress.Required}";
    }

}