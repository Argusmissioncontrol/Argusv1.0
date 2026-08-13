namespace Argus.Core.Cognition.Context;

// -----------------------------------------------------------------------------
// FM-034 / FM-035.
//
// Process-local DSS performance pattern.
//
// ConsecutiveAchievements is the current streak after this update.
//
// PreviousStreakLength is populated when an established streak is broken.
// -----------------------------------------------------------------------------

public sealed record DssEfficiencyStreakContext(
    DssEfficiencyStreakMeaning Meaning,
    int ConsecutiveAchievements,
    int? PreviousStreakLength);
