using System;
using System.Collections.Generic;
using Argus.Core;
using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;
using Argus.MissionControl.Presentation;

namespace Argus.MissionControl.Views;

public partial class MainWindow
{
    private int _lastRetainedExobiologyCompleted =
        int.MinValue;

    private int _lastRetainedExobiologyRequired =
        int.MinValue;

    private bool _lastRetainedExobiologyVisible;

    private bool _lastRetainedExobiologyDormant;


    // -------------------------------------------------------------------------
    // Operation LONG MEMORY
    //
    // Two different truths meet here:
    //
    // CommanderState
    //     owns persistent sample progress.
    //
    // Observation
    //     tells us whether something fresh just happened.
    //
    // Therefore:
    //
    // persistent unfinished progress
    //     -> quiet retained rings
    //
    // fresh ScanOrganic
    //     -> transient progress animation
    //
    // fresh completed Analyse
    //     -> three-ring resolution + biological emitter meaning
    //
    // A remembered 2 / 3 does NOT mean active sampling.
    // -------------------------------------------------------------------------

    private void PresentExobiologyProgress(
        IReadOnlyList<Observation> observations,
        CommanderState currentState,
        DateTimeOffset nowUtc)
    {
        bool hasFreshOrganicScan =
            HasFreshOrganicScan(
                observations);


        ExobiologySampleProgress progress =
            currentState.SampleProgress;


        bool hasUnfinishedProgress =
            progress.IsKnown &&
            progress.Required > 0 &&
            progress.Completed <
                progress.Required;


        ExobiologyRetainedProgressFreshnessContext freshness =
            _exobiologyRetainedProgressFreshnessResolver.Resolve(
                hasUnfinishedProgress:
                    hasUnfinishedProgress,

                observations:
                    observations,

                nowUtc:
                    nowUtc);


        if (
            !progress.IsKnown ||
            progress.Required <= 0)
        {
            SynchronizeRetainedExobiologyProgress(
                completed:
                    0,

                required:
                    0,

                visible:
                    false,

                dormant:
                    false);


            if (hasFreshOrganicScan)
            {
                AddDevDiagnostic(
                    "EYE",
                    "Fresh ScanOrganic observed, but authoritative sample progress is unknown.");
            }


            return;
        }


        int completed =
            Math.Clamp(
                progress.Completed,
                0,
                progress.Required);


        int required =
            progress.Required;


        double normalized =
            completed /
            (double)required;


        bool completedCycle =
            completed >=
            required;


        // -------------------------------------------------------------
        // PERSISTENT STATE
        //
        // Incomplete progress remains quietly visible.
        //
        // During the exact fresh completion poll we preserve the previous
        // retained base so the completion animation can visibly travel from
        // the previously-known state into resolution.
        // -------------------------------------------------------------

        if (
            !(hasFreshOrganicScan &&
              completedCycle))
        {
            SynchronizeRetainedExobiologyProgress(
                completed:
                    completed,

                required:
                    required,

                visible:
                    !completedCycle,

                dormant:
                    freshness.IsDormant);
        }


        // -------------------------------------------------------------
        // NO FRESH EVENT
        //
        // State retention is all we wanted.
        // Do not invent activity.
        // -------------------------------------------------------------

        if (!hasFreshOrganicScan)
        {
            return;
        }


        // -------------------------------------------------------------
        // FRESH EVENT
        //
        // The Observation is only the trigger.
        //
        // Authoritative CommanderState supplies the actual progress.
        // -------------------------------------------------------------

        VisualIntent intent =
            completedCycle
                ? VisualIntent.Completion
                : VisualIntent.Progress;


        VisualImportance importance =
            completedCycle
                ? VisualImportance.High
                : VisualImportance.Normal;


        VisualSymbol biologicalSymbol =
            ResolveBiologicalVisualSymbol(
                currentState.GenusType);


        _compositionEye.ApplyVisualRequest(
            new VisualRequest(
                intent,
                importance,
                normalized,
                biologicalSymbol));


        AddDevDiagnostic(
            "EYE",
            completedCycle
                ? $"Exobiology {completed}/{required} | BIOLOGICAL RESOLUTION | Genus={currentState.Genus} | Glyph={biologicalSymbol}"
                : $"Exobiology {completed}/{required} | PROCESS UPDATE");
    }


    private static VisualSymbol ResolveBiologicalVisualSymbol(
        ExobiologyGenus genus)
    {
        return genus switch
        {
            ExobiologyGenus.Aleoida =>
                VisualSymbol.BiologicalAleoida,

            ExobiologyGenus.Bacterium =>
                VisualSymbol.BiologicalBacterium,

            ExobiologyGenus.Cactoida =>
                VisualSymbol.BiologicalCactoida,

            ExobiologyGenus.Clypeus =>
                VisualSymbol.BiologicalClypeus,

            ExobiologyGenus.Concha =>
                VisualSymbol.BiologicalConcha,

            ExobiologyGenus.Electricae =>
                VisualSymbol.BiologicalElectricae,

            ExobiologyGenus.Fonticulua =>
                VisualSymbol.BiologicalFonticulua,

            ExobiologyGenus.Frutexa =>
                VisualSymbol.BiologicalFrutexa,

            ExobiologyGenus.Fumerola =>
                VisualSymbol.BiologicalFumerola,

            ExobiologyGenus.Fungoida =>
                VisualSymbol.BiologicalFungoida,

            ExobiologyGenus.Osseus =>
                VisualSymbol.BiologicalOsseus,

            ExobiologyGenus.Recepta =>
                VisualSymbol.BiologicalRecepta,

            ExobiologyGenus.Stratum =>
                VisualSymbol.BiologicalStratum,

            ExobiologyGenus.Tubus =>
                VisualSymbol.BiologicalTubus,

            ExobiologyGenus.Tussock =>
                VisualSymbol.BiologicalTussock,

            ExobiologyGenus.Radicoida =>
                VisualSymbol.BiologicalRadicoida,

            _ =>
                VisualSymbol.Biological
        };
    }

    private static bool HasFreshOrganicScan(
        IReadOnlyList<Observation> observations)
    {
        foreach (
            Observation observation
            in observations)
        {
            if (
                string.Equals(
                    observation.EventName,
                    "ScanOrganic",
                    StringComparison.Ordinal))
            {
                return true;
            }
        }


        return false;
    }


    private void SynchronizeRetainedExobiologyProgress(
        int completed,
        int required,
        bool visible,
        bool dormant)
    {
        int retainedCompleted =
            visible
                ? completed
                : 0;


        int retainedRequired =
            visible
                ? required
                : 0;


        if (
            _lastRetainedExobiologyCompleted ==
                retainedCompleted &&
            _lastRetainedExobiologyRequired ==
                retainedRequired &&
            _lastRetainedExobiologyVisible ==
                visible &&
            _lastRetainedExobiologyDormant ==
                dormant)
        {
            return;
        }


        _lastRetainedExobiologyCompleted =
            retainedCompleted;

        _lastRetainedExobiologyRequired =
            retainedRequired;

        _lastRetainedExobiologyVisible =
            visible;

        _lastRetainedExobiologyDormant =
            dormant;


        double normalized =
            visible &&
            retainedRequired > 0
                ? retainedCompleted /
                  (double)retainedRequired
                : 0.0;


        _compositionEye.SetRetainedBiologicalProgress(
            normalized,
            dormant);


        if (visible)
        {
            AddDevDiagnostic(
                "EYE",
                dormant
                    ? $"Exobiology retained {retainedCompleted}/{retainedRequired} | DORMANT PROCESS MEMORY"
                    : $"Exobiology retained {retainedCompleted}/{retainedRequired} | FRESH QUIET PROCESS RINGS");
        }
    }
}