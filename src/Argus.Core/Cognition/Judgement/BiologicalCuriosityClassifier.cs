using Argus.Core.Cognition.Concepts;

namespace Argus.Core.Cognition.Judgement;

// -----------------------------------------------------------------------------
// Operation COGNITION
//
// Owns the shared behavioural classification of an authoritative biological
// signal count.
//
// This classification is consumed by more than one Understanding path:
//
// - fresh body-level biological survey updates;
// - completed-system biological survey Understanding.
//
// Keeping the thresholds here prevents body discovery and system completion
// from developing different definitions of biological curiosity.
//
// These thresholds are ARGUS behavioural tuning.
//
// They are NOT Elite Dangerous rarity, value, biological classification,
// theoretical maxima, or strategic recommendations.
// -----------------------------------------------------------------------------

internal static class BiologicalCuriosityClassifier
{
    private const int InterestingBiologicalSignalCount =
        3;

    private const int StrongBiologicalSignalCount =
        6;

    private const int NoteworthyBiologicalSignalCount =
        12;


    public static (
        AutonomousAttentionReason Reason,
        AutonomousAttentionSignificance Significance)
        Classify(
            int biologicalSignalCount)
    {
        if (biologicalSignalCount < 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(biologicalSignalCount),
                "Biological curiosity classification requires a positive signal count.");
        }


        AutonomousAttentionReason reason =
            biologicalSignalCount >=
                NoteworthyBiologicalSignalCount
                ? AutonomousAttentionReason
                    .NoteworthyBiologicalSignalCount

                : biologicalSignalCount >=
                    StrongBiologicalSignalCount
                    ? AutonomousAttentionReason
                        .StrongBiologicalSignalCount

                    : biologicalSignalCount >=
                        InterestingBiologicalSignalCount
                        ? AutonomousAttentionReason
                            .InterestingBiologicalSignalCount

                        : AutonomousAttentionReason
                            .SparseBiologicalSignalCount;


        AutonomousAttentionSignificance significance =
            biologicalSignalCount >=
                InterestingBiologicalSignalCount
                ? AutonomousAttentionSignificance.Noteworthy
                : AutonomousAttentionSignificance.Routine;


        return (
            reason,
            significance);
    }
}
