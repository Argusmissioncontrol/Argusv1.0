using System.Linq;
using System.Text.Json;
namespace Argus.Core;

public class CommanderStateReconstructor
{
    public CommanderState State { get; private set; } =
        new CommanderState();


    /// <summary>
    /// True when reconstruction encountered a strong volatile exobiology
    /// invalidation boundary before finding any newer ScanOrganic state.
    ///
    /// Died is currently such a boundary because older Commander-held sampler
    /// state belongs to the previous life.
    ///
    /// SellOrganicData is deliberately different. It blocks older pre-sale
    /// ScanOrganic evidence during cold reconstruction, but does not set this
    /// flag because the sale does not prove that an already-known live
    /// unfinished Genetic Sampler process was physically cleared.
    ///
    /// CommanderKnowledge uses this flag only when longer-lived remembered
    /// sampler state must genuinely be invalidated.
    /// </summary>
    public bool VolatileExobiologyInvalidated { get; private set; }


    public CommanderState BeginReconstruction()
    {
        State =
            new CommanderState();


        VolatileExobiologyInvalidated =
            false;


        return State;
    }

    public CommanderState Reconstruct(
        IEnumerable<string> journalLines)
    {
        BeginReconstruction();

        var activityResolved =
            false;

        var exobiologyResolved =
            false;

        var exobiologyBoundaryReached =
            false;


        foreach (var line in journalLines.Reverse())
        {
            JsonDocument journalEvent;

            try
            {
                journalEvent =
                    JsonDocument.Parse(line);
            }
            catch (JsonException)
            {
                continue;
            }

            using (journalEvent)
            {
                var root =
                    journalEvent.RootElement;

                if (!root.TryGetProperty(
                        "event",
                        out var eventProperty))
                {
                    continue;
                }

                var eventName =
                    eventProperty.GetString();

                if (eventName is null)
                {
                    continue;
                }

                DispatchEvent(
                    eventName,
                    root,
                    ref activityResolved,
                    ref exobiologyResolved,
                    ref exobiologyBoundaryReached);

                if (ReconstructionComplete())
                {
                    break;
                }
                if (eventName == "LoadGame")
                {
                    if (!activityResolved)
                    {
                        SetActivity(
                            CommanderActivity.Idle);

                        activityResolved = true;
                    }

                }
            }
        }

        return State;
    }

    private void DispatchEvent(
        string eventName,
        JsonElement root,
        ref bool activityResolved,
        ref bool exobiologyResolved,
        ref bool exobiologyBoundaryReached)
    {
        // Died is a strong volatile-state boundary.
        //
        // If it is the newest unresolved exobiology boundary, older held
        // sampler state belongs to the previous life and must also invalidate
        // CommanderKnowledge.
        //
        // Once a newer exobiology boundary has already been reached, an older
        // Died event must not reach forward through that boundary and erase
        // newer live remembered state.

        if (
            eventName == "Died" &&
            !exobiologyResolved &&
            !exobiologyBoundaryReached)
        {
            exobiologyBoundaryReached =
                true;

            VolatileExobiologyInvalidated =
                true;

            State.ClearVolatileExobiology();
        }


        // SellOrganicData is different.
        //
        // It is a conservative COLD RECONSTRUCTION boundary because older
        // pre-sale ScanOrganic evidence is insufficient to prove current
        // sampler contents.
        //
        // It is NOT evidence that Frontier physically cleared an already-known
        // live unfinished Genetic Sampler process.
        //
        // Therefore it blocks older reconstruction but does not invalidate
        // CommanderKnowledge.

        if (
            eventName == "SellOrganicData" &&
            !exobiologyResolved &&
            !exobiologyBoundaryReached)
        {
            exobiologyBoundaryReached =
                true;

            State.ClearVolatileExobiology();
        }


        // Rich organic identity and progress are mission context.
        //
        // Recover them from the newest valid ScanOrganic event even when a
        // newer unrelated event has already resolved current activity.

        if (
            eventName == "ScanOrganic" &&
            !exobiologyBoundaryReached &&
            !exobiologyResolved)
        {
            ProcessScanOrganic(
                root,
                !activityResolved);


            if (
                State.SampleProgress.IsKnown ||
                State.Species != CommanderBriefing.Unknown)
            {
                exobiologyResolved =
                    true;
            }


            if (
                !activityResolved &&
                State.Activity != CommanderActivity.Unknown)
            {
                activityResolved =
                    true;
            }
        }

        if (eventName == "SellOrganicData" &&
            !activityResolved)
        {
            ProcessSellOrganicData();
            activityResolved = true;
        }

        if (eventName == "StartJump" &&
            !activityResolved)
        {
            ProcessStartJump(root);

            if (State.Activity != CommanderActivity.Unknown)
            {
                activityResolved = true;
            }
        }

        if (eventName == "FSDJump")
        {
            if (!activityResolved)
            {
                SetActivity(
                    CommanderActivity.InTransit);

                activityResolved = true;
            }

            ProcessFsdJump(root);
        }

        // Embarking into the ship changes occupancy, not the ship's movement
        // state. Reverse replay must continue until it finds Touchdown,
        // Liftoff, Docked, SupercruiseEntry, etc.
        if (eventName == "Embark" &&
            (State.Status == CommanderStatus.Unknown ||
             State.Location == CommanderBriefing.Unknown ||
             !activityResolved))
        {
            ProcessEmbark(root);

            if (!activityResolved)
            {
                SetActivity(
                    CommanderActivity.Idle);

                activityResolved = true;
            }
        }

        if (eventName == "Disembark" &&
            (State.Status == CommanderStatus.Unknown ||
             State.Location == CommanderBriefing.Unknown))
        {
            ProcessDisembark(root);
        }

        if (eventName == "LaunchSRV" &&
            (State.Status == CommanderStatus.Unknown ||
             State.Location == CommanderBriefing.Unknown))
        {
            ProcessLaunchSRV(root);
        }

        // Docking the SRV means the commander is back aboard the landed ship.
        // It does not mean the ship is flying.
        if (eventName == "DockSRV" &&
            (State.Status == CommanderStatus.Unknown ||
             State.Location == CommanderBriefing.Unknown ||
             !activityResolved))
        {
            ProcessDockSRV(root);

            if (!activityResolved)
            {
                SetActivity(
                    CommanderActivity.Idle);

                activityResolved = true;
            }
        }

        if (eventName == "MaterialCollected" &&
            !activityResolved)
        {
            ProcessMaterialCollected();
            activityResolved = true;
        }

        if (eventName == "Touchdown" &&
            (State.Status == CommanderStatus.Unknown ||
             State.Location == CommanderBriefing.Unknown ||
             State.CurrentSystem == CommanderBriefing.Unknown ||
             !activityResolved))
        {
            ProcessTouchdown(root);

            if (!activityResolved)
            {
                SetActivity(
                    CommanderActivity.Idle);

                activityResolved = true;
            }
        }

        if (eventName == "Liftoff" &&
            (State.Status == CommanderStatus.Unknown ||
             State.Location == CommanderBriefing.Unknown ||
             State.CurrentSystem == CommanderBriefing.Unknown))
        {
            ProcessLiftoff(root);
        }

        if (eventName == "Docked" &&
            (State.Status == CommanderStatus.Unknown ||
             State.Location == CommanderBriefing.Unknown ||
             State.CurrentSystem == CommanderBriefing.Unknown ||
             !activityResolved))
        {
            ProcessDocked(root);

            if (!activityResolved)
            {
                SetActivity(
                    CommanderActivity.Idle);

                activityResolved = true;
            }
        }

        if (eventName == "Undocked" &&
            (State.Status == CommanderStatus.Unknown ||
             State.Location == CommanderBriefing.Unknown ||
             !activityResolved))
        {
            ProcessUndocked(root);
        }

        if (eventName == "SupercruiseEntry" &&
            (State.Status == CommanderStatus.Unknown ||
             State.Location == CommanderBriefing.Unknown ||
             State.CurrentSystem == CommanderBriefing.Unknown ||
             !activityResolved))
        {
            ProcessSupercruiseEntry(root);

            if (!activityResolved)
            {
                SetActivity(
                    CommanderActivity.InTransit);

                activityResolved = true;
            }
        }

        if (eventName == "SupercruiseExit" &&
            (State.Status == CommanderStatus.Unknown ||
             State.Location == CommanderBriefing.Unknown ||
             State.CurrentSystem == CommanderBriefing.Unknown ||
             !activityResolved))
        {
            ProcessSupercruiseExit(root);
        }

        if (eventName == "ApproachBody" &&
            (State.Status == CommanderStatus.Unknown ||
             State.Location == CommanderBriefing.Unknown))
        {
            ProcessApproachBody(root);
        }

        if (eventName == "Location" &&
            (State.Status == CommanderStatus.Unknown ||
             State.Location == CommanderBriefing.Unknown ||
             State.CurrentSystem == CommanderBriefing.Unknown))
        {
            ProcessLocation(root);
        }
    }

    private bool ReconstructionComplete()
    {
        return State.Status != CommanderStatus.Unknown
            && State.Location != CommanderBriefing.Unknown
            && State.CurrentSystem != CommanderBriefing.Unknown
            && State.Activity != CommanderActivity.Unknown
            && State.Species != CommanderBriefing.Unknown
            && State.SampleProgress.IsKnown;
    }


    public void SetStatus(
        CommanderStatus status)
    {
        State.SetStatus(status);
    }

    public void SetActivity(
        CommanderActivity activity)
    {
        State.SetActivity(activity);
    }
    public void ProcessMaterialCollected()
    {
        SetActivity(
            CommanderActivity.MaterialProspecting);
    }
    public void ProcessSellOrganicData()
    {
        // Operation CODEX V:
        //
        // SellOrganicData proves that completed biological data was sold.
        //
        // It does not report the physical contents of the Genetic Sampler.
        //
        // During reconstruction, however, older pre-sale ScanOrganic evidence
        // is no longer sufficient to prove current held sampling state.
        //
        // Unknown is safer than resurrecting stale biological context.
        //
        // "Completed" is not a biological species and therefore does not
        // belong in authoritative State.

        SetActivity(
            CommanderActivity.Idle);

        State.ClearVolatileExobiology();
    }

    public void ProcessStartJump(
        JsonElement root)
    {
        if (!TryGetString(
                root,
                "JumpType",
                out var jumpType))
        {
            return;
        }

        if (string.Equals(
                jumpType,
                "Hyperspace",
                StringComparison.OrdinalIgnoreCase))
        {
            SetStatusIfUnknown(
                CommanderStatus.Hyperspace);

            SetActivity(
                CommanderActivity.Jumping);

            return;
        }

        if (string.Equals(
                jumpType,
                "Supercruise",
                StringComparison.OrdinalIgnoreCase))
        {
            SetActivity(
                CommanderActivity.InTransit);
        }
    }

    public void SetStatusIfUnknown(
        CommanderStatus status)
    {
        if (State.Status == CommanderStatus.Unknown)
        {
            SetStatus(status);
        }
    }

    public bool SetSurfaceLocationIfUnknown(
    JsonElement root)
    {
        if (State.Location != CommanderBriefing.Unknown ||
            !TryGetString(root, "Body", out var body))
        {
            return false;
        }

        State.SetLocation(
            $"Surface of {body}");

        SetCurrentBodyIdentityIfUnknown(
            root,
            "BodyID");

        return true;
    }


    public bool SetCurrentBodyIdentityIfUnknown(
        JsonElement root,
        string bodyIdPropertyName)
    {
        if (State.CurrentBodyId.HasValue)
        {
            return false;
        }

        if (!root.TryGetProperty(
                "SystemAddress",
                out JsonElement systemAddressProperty) ||
            !systemAddressProperty.TryGetInt64(
                out long systemAddress) ||
            !root.TryGetProperty(
                bodyIdPropertyName,
                out JsonElement bodyIdProperty) ||
            !bodyIdProperty.TryGetInt32(
                out int bodyId))
        {
            return false;
        }


        // Reverse reconstruction may encounter body-local evidence from an
        // older system after newer evidence has already established the
        // Commander's current system.
        //
        // Never attach that stale BodyID to the current system.
        //
        // If the system address agrees, however, the body-local event may
        // safely complete the still-missing body identity.

        if (
            State.CurrentSystemAddress.HasValue &&
            State.CurrentSystemAddress.Value !=
                systemAddress
        )
        {
            return false;
        }


        State.SetCurrentBodyIdentity(
            systemAddress,
            bodyId);

        return true;
    }

    public bool SetEventLocationIfUnknown(
        JsonElement root)
    {
        if (State.Location != CommanderBriefing.Unknown)
        {
            return false;
        }

        if (TryGetBoolean(root, "OnStation", out var onStation) &&
            onStation &&
            TryGetString(root, "StationName", out var station))
        {
            State.SetLocation(station);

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
            State.SetLocation(station);

            return true;
        }

        return SetSurfaceLocationIfUnknown(root);
    }

    public bool SetSystemAddressIfUnknown(
        JsonElement root)
    {
        if (State.CurrentSystemAddress.HasValue)
        {
            return false;
        }


        if (
            !root.TryGetProperty(
                "SystemAddress",
                out JsonElement systemAddressProperty) ||
            !systemAddressProperty.TryGetInt64(
                out long systemAddress)
        )
        {
            return false;
        }


        State.SetCurrentSystemAddress(
            systemAddress);

        return true;
    }

    public void SetSystemIfUnknown(
    JsonElement root)
    {
        if (State.CurrentSystem != CommanderBriefing.Unknown ||
            !TryGetString(root, "StarSystem", out var system))
        {
            return;
        }

        State.SetCurrentSystem(system);
    }

    public void SetLocationIfUnknown(
        string location)
    {
        if (State.Location == CommanderBriefing.Unknown)
        {
            State.SetLocation(location);
        }
    }

    public void ProcessFsdJump(
        JsonElement root)
    {
        SetStatusIfUnknown(
            CommanderStatus.Flying);

        SetSystemIfUnknown(root);

        SetSystemAddressIfUnknown(root);

        SetLocationIfUnknown(
            "In system");
    }

    public void ProcessSupercruiseEntry(
        JsonElement root)
    {
        SetStatusIfUnknown(
            CommanderStatus.Supercruise);

        SetSystemIfUnknown(root);

        SetLocationIfUnknown(
            "In system");

        SetActivity(
            CommanderActivity.InTransit);
    }

    public void ProcessSupercruiseExit(
        JsonElement root)
    {
        SetStatusIfUnknown(
            CommanderStatus.Flying);

        SetSystemIfUnknown(root);

        if (!SetSurfaceLocationIfUnknown(root))
        {
            SetLocationIfUnknown(
                "In system");
        }
    }

    public void ProcessTouchdown(
    JsonElement root)
    {
        SetStatusIfUnknown(
            CommanderStatus.Landed);

        SetSystemIfUnknown(root);
        SetSurfaceLocationIfUnknown(root);
    }

    public void ProcessLiftoff(
        JsonElement root)
    {
        SetStatusIfUnknown(
            CommanderStatus.Flying);

        SetSystemIfUnknown(root);

        // Liftoff means airborne, but still within the body's surface context.
        SetSurfaceLocationIfUnknown(root);
    }

    public void ProcessDocked(
        JsonElement root)
    {
        SetStatusIfUnknown(
            CommanderStatus.Docked);

        SetSystemIfUnknown(root);

        if (State.Location == CommanderBriefing.Unknown &&
            TryGetString(
                root,
                "StationName",
                out var station))
        {
            State.SetLocation(station);
        }
    }

    public void ProcessUndocked(
        JsonElement root)
    {
        SetStatusIfUnknown(
            CommanderStatus.Flying);

        SetSystemIfUnknown(root);

        // Once clear of the station, the useful generic location is the system.
        SetLocationIfUnknown(
            "In system");
    }

    public void ProcessApproachBody(
    JsonElement root)
    {
        SetStatusIfUnknown(
            CommanderStatus.Supercruise);

        // ApproachBody can occur while the ship is still hundreds or thousands
        // of kilometres away. Keep the generic system-level location until an
        // actual SupercruiseExit, Touchdown, Disembark, or SRV event proves
        // that the commander is in the body's local surface context.
        SetLocationIfUnknown(
            "In system");
    }

    public void ProcessLaunchSRV(
        JsonElement root)
    {
        SetStatusIfUnknown(
            CommanderStatus.SRV);

        SetEventLocationIfUnknown(root);
    }

    public void ProcessDockSRV(
        JsonElement root)
    {
        SetStatusIfUnknown(
            CommanderStatus.InShip);

        SetEventLocationIfUnknown(root);
    }

    public void ProcessEmbark(
        JsonElement root)
    {
        if (TryGetBoolean(
                root,
                "SRV",
                out var enteringSrv) &&
            enteringSrv)
        {
            SetStatusIfUnknown(
                CommanderStatus.SRV);
        }
        else
        {
            // Occupancy is useful when Embark is the newest journal fact.
            // A later Liftoff, SupercruiseEntry, Touchdown, or Docked event
            // will naturally supersede it during reverse reconstruction.
            SetStatusIfUnknown(
                CommanderStatus.InShip);
        }

        SetEventLocationIfUnknown(root);
    }

    public void ProcessDisembark(
        JsonElement root)
    {
        SetStatusIfUnknown(
            CommanderStatus.OnFoot);

        SetEventLocationIfUnknown(root);
    }

    public void ProcessScanOrganic(
        JsonElement root,
        bool resolveActivity)
    {
        if (resolveActivity)
        {
            SetActivity(
                CommanderActivity.BiologicalSampling);
        }

        SetStatusIfUnknown(
            CommanderStatus.OnFoot);

        // ScanOrganic uses numeric "Body" rather than "BodyID".
        // Only accept it while newer reconstruction evidence has not already
        // established a different non-surface location.

        if (State.Location == CommanderBriefing.Unknown)
        {
            SetCurrentBodyIdentityIfUnknown(
                root,
                "Body");
        }

        SetSurfaceLocationIfUnknown(root);


        // Operation CODEX:
        //
        // Frontier supplies stable locale-independent identifiers alongside
        // localized labels. Preserve both.
        //
        // The raw identifiers are evidence, not ARGUS taxonomy inference.

        if (
            State.GenusId == CommanderBriefing.Unknown &&
            TryGetString(
                root,
                "Genus",
                out var genusId))
        {
            State.SetGenusId(
                genusId);

            if (State.GenusType ==
                ExobiologyGenus.Unknown)
            {
                State.SetGenusType(
                    ExobiologyGenusResolver.Resolve(
                        genusId,
                        localizedGenus: null));
            }
        }


        if (
            State.Genus == CommanderBriefing.Unknown &&
            TryGetString(
                root,
                "Genus_Localised",
                out var genus))
        {
            State.SetGenus(
                genus);

            if (State.GenusType ==
                ExobiologyGenus.Unknown)
            {
                State.SetGenusType(
                    ExobiologyGenusResolver.Resolve(
                        State.GenusId,
                        genus));
            }
        }


        if (
            State.SpeciesId == CommanderBriefing.Unknown &&
            TryGetString(
                root,
                "Species",
                out var speciesId))
        {
            State.SetSpeciesId(
                speciesId);
        }


        if (
            State.Species == CommanderBriefing.Unknown &&
            TryGetString(
                root,
                "Species_Localised",
                out var species))
        {
            State.SetSpecies(
                species);
        }


        if (
            State.VariantId == CommanderBriefing.Unknown &&
            TryGetString(
                root,
                "Variant",
                out var variantId))
        {
            State.SetVariantId(
                variantId);
        }


        if (
            State.Variant == CommanderBriefing.Unknown &&
            TryGetString(
                root,
                "Variant_Localised",
                out var variant))
        {
            State.SetVariant(
                variant);
        }


        if (!State.SampleProgress.IsKnown &&
            TryGetString(
                root,
                "ScanType",
                out var scanType))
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

            State.SetSampleProgress(progress);
        }
    }

    public void ProcessLocation(
        JsonElement root)
    {
        SetSystemIfUnknown(root);

        SetSystemAddressIfUnknown(root);

        bool onFoot =
            TryGetBoolean(
                root,
                "OnFoot",
                out bool reportedOnFoot) &&
            reportedOnFoot;


        if (State.Location == CommanderBriefing.Unknown)
        {
            if (TryGetString(
                    root,
                    "StationName",
                    out var station))
            {
                State.SetLocation(station);
            }
            else if (
                onFoot ||
                HasSurfaceCoordinates(root))
            {
                // Frontier may omit Latitude/Longitude from the startup
                // Location event while still explicitly reporting OnFoot
                // together with Body, SystemAddress and BodyID.
                //
                // OnFoot is therefore authoritative body-local evidence;
                // coordinates are not required merely to establish which
                // body the Commander is currently standing on.

                SetSurfaceLocationIfUnknown(root);
            }
            else
            {
                SetLocationIfUnknown(
                    "In system");
            }
        }


        if (State.Status == CommanderStatus.Unknown)
        {
            if (onFoot)
            {
                SetStatus(
                    CommanderStatus.OnFoot);
            }
            else if (
                TryGetBoolean(
                    root,
                    "Docked",
                    out bool docked) &&
                docked)
            {
                SetStatus(
                    CommanderStatus.Docked);
            }
        }
    }

    private static bool HasSurfaceCoordinates(
        JsonElement root)
    {
        return root.TryGetProperty(
                   "Latitude",
                   out _)
            || root.TryGetProperty(
                   "Longitude",
                   out _);
    }



    private static bool TryGetBoolean(
        JsonElement root,
        string propertyName,
        out bool value)
    {
        value = false;

        if (!root.TryGetProperty(
                propertyName,
                out var property) ||
            property.ValueKind != JsonValueKind.True &&
            property.ValueKind != JsonValueKind.False)
        {
            return false;
        }

        value =
            property.GetBoolean();

        return true;
    }
    private static bool TryGetString(
        JsonElement root,
        string propertyName,
        out string value)
    {
        value = string.Empty;

        if (!root.TryGetProperty(
                propertyName,
                out var property))
        {
            return false;
        }

        if (property.ValueKind !=
            JsonValueKind.String)
        {
            return false;
        }

        string? text =
            property.GetString();

        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        value = text;

        return true;
    }
}
