using Argus.Core.Cognition.Understanding;

namespace Argus.Core.Cognition.Context;

// -----------------------------------------------------------------------------
// FM-034 / FM-035.
//
// Owns the smallest process-local Context required to recognise:
//
// - the third consecutive efficient DSS map;
// - continued success without repeated celebration;
// - the first miss after an established streak.
//
// Unknown and NotApplicable observations are neutral.
//
// They neither advance nor break the streak.
//
// This is deliberately NOT:
// - durable Pattern Memory;
// - a lifetime statistic;
// - a database;
// - Judgement;
// - dialogue.
// -----------------------------------------------------------------------------

public sealed class DssEfficiencyStreakContextResolver
{
    private const int EstablishedStreakLength =
        3;


    private int _consecutiveAchievements;


    public DssEfficiencyStreakContext Resolve(
        DssMappingPerformanceUnderstanding understanding)
    {
        ArgumentNullException.ThrowIfNull(
            understanding);


        if (
            understanding.Result ==
                DssMappingPerformanceResult.Unknown ||
            understanding.Result ==
                DssMappingPerformanceResult.NotApplicable)
        {
            return new DssEfficiencyStreakContext(
                Meaning:
                    DssEfficiencyStreakMeaning.Neutral,
                ConsecutiveAchievements:
                    _consecutiveAchievements,
                PreviousStreakLength:
                    null);
        }


        if (
            understanding.Result ==
                DssMappingPerformanceResult.Achieved)
        {
            _consecutiveAchievements++;


            DssEfficiencyStreakMeaning meaning =
                _consecutiveAchievements ==
                    EstablishedStreakLength
                    ? DssEfficiencyStreakMeaning
                        .StreakEstablished
                    : DssEfficiencyStreakMeaning
                        .Routine;


            return new DssEfficiencyStreakContext(
                Meaning:
                    meaning,
                ConsecutiveAchievements:
                    _consecutiveAchievements,
                PreviousStreakLength:
                    null);
        }


        int previousStreakLength =
            _consecutiveAchievements;


        _consecutiveAchievements =
            0;


        DssEfficiencyStreakMeaning missedMeaning =
            previousStreakLength >=
                EstablishedStreakLength
                ? DssEfficiencyStreakMeaning
                    .StreakBroken
                : DssEfficiencyStreakMeaning
                    .Routine;


        return new DssEfficiencyStreakContext(
            Meaning:
                missedMeaning,
            ConsecutiveAchievements:
                0,
            PreviousStreakLength:
                missedMeaning ==
                    DssEfficiencyStreakMeaning.StreakBroken
                    ? previousStreakLength
                    : null);
    }
}
