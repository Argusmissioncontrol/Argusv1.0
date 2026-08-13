using Argus.Core;
using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;
using Argus.Core.Cognition.Understanding;

namespace Argus.MissionControl.Views;

// -----------------------------------------------------------------------------
// FM-033 / FM-034 / FM-035 runtime diagnostics.
//
// Mission Control orchestrates already-established Core cognition.
//
// Core owns:
//
// - SAAScanComplete interpretation;
// - achieved / missed / not-applicable semantics;
// - efficiency margin;
// - short-term streak Context.
//
// Mission Control only:
//
// - supplies fresh Observations;
// - preserves chronological processing;
// - exposes developer diagnostics.
//
// It does not decide that ARGUS should communicate.
// -----------------------------------------------------------------------------

public partial class MainWindow
{
    private readonly DssMappingPerformanceResolver
        _dssMappingPerformanceResolver =
            new();


    private readonly DssEfficiencyStreakContextResolver
        _dssEfficiencyStreakContextResolver =
            new();


    private IReadOnlyList<DssEfficiencyStreakContext>
        DiagnoseFreshDssEfficiency(
            IReadOnlyList<Observation> observations)
    {
        IReadOnlyList<DssMappingPerformanceUnderstanding>
            performances =
                _dssMappingPerformanceResolver.Resolve(
                    observations);


        var streakUpdates =
            new List<DssEfficiencyStreakContext>();


        foreach (
            DssMappingPerformanceUnderstanding performance
            in performances)
        {
            AddDevDiagnostic(
                "UNDERSTANDING",
                FormatDssMappingPerformance(
                    performance));


            DssEfficiencyStreakContext streak =
                _dssEfficiencyStreakContextResolver.Resolve(
                    performance);


            streakUpdates.Add(
                streak);


            AddDevDiagnostic(
                "CTX",
                FormatDssEfficiencyStreak(
                    streak));
        }


        return streakUpdates;
    }


    private static string FormatDssMappingPerformance(
        DssMappingPerformanceUnderstanding performance)
    {
        string bodyName =
            string.IsNullOrWhiteSpace(
                performance.BodyName)
                ? CommanderBriefing.Unknown
                : performance.BodyName;


        string probes =
            performance.ProbesUsed.HasValue
                ? performance.ProbesUsed.Value.ToString()
                : CommanderBriefing.Unknown;


        string target =
            performance.EfficiencyTarget.HasValue
                ? performance.EfficiencyTarget.Value.ToString()
                : CommanderBriefing.Unknown;


        string margin =
            performance.Margin.HasValue
                ? performance.Margin.Value
                    .ToString(
                        "+0;-0;0")
                : CommanderBriefing.Unknown;


        string identity =
            performance.SystemAddress.HasValue &&
            performance.BodyId.HasValue
                ? $"{performance.SystemAddress.Value}/" +
                  $"{performance.BodyId.Value}"
                : CommanderBriefing.Unknown;


        return
            $"DSS PERF | " +
            $"Body={bodyName} [{identity}] | " +
            $"Probes={probes} | " +
            $"Target={target} | " +
            $"Margin={margin} | " +
            $"Result={performance.Result}";
    }


    private static string FormatDssEfficiencyStreak(
        DssEfficiencyStreakContext streak)
    {
        string previous =
            streak.PreviousStreakLength.HasValue
                ? streak.PreviousStreakLength.Value.ToString()
                : CommanderBriefing.Unknown;


        return
            $"DSS EFFICIENCY | " +
            $"Meaning={streak.Meaning} | " +
            $"Consecutive={streak.ConsecutiveAchievements} | " +
            $"PreviousStreak={previous}";
    }
}
