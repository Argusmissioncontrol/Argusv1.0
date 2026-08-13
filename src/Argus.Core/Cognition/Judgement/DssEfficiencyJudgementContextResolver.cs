using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;

namespace Argus.Core.Cognition.Judgement;

// -----------------------------------------------------------------------------
// FM-034 / FM-035.
//
// Converts already-established DSS efficiency streak Context into autonomous
// Judgement input.
//
// Ordinary mapping results remain silent.
//
// Only:
//
// - establishment of the short-term efficiency streak;
// - breaking an established efficiency streak;
//
// currently earn noteworthy Environment attention.
//
// This resolver does not:
//
// - inspect SAAScanComplete;
// - interpret probe counts;
// - own the streak;
// - persist Commander history;
// - perform final Judgement;
// - generate dialogue.
// -----------------------------------------------------------------------------

public sealed class DssEfficiencyJudgementContextResolver
{
    public AutonomousJudgementContext? Resolve(
        DssEfficiencyStreakContext context,
        CommanderAvailability availability)
    {
        ArgumentNullException.ThrowIfNull(
            context);


        AutonomousAttentionReason reason =
            context.Meaning switch
            {
                DssEfficiencyStreakMeaning.StreakEstablished =>
                    AutonomousAttentionReason
                        .DssEfficiencyStreakEstablished,

                DssEfficiencyStreakMeaning.StreakBroken =>
                    AutonomousAttentionReason
                        .DssEfficiencyStreakBroken,

                _ =>
                    AutonomousAttentionReason.None
            };


        if (
            reason ==
                AutonomousAttentionReason.None)
        {
            return null;
        }


        return new AutonomousJudgementContext(
            Attention:
                AttentionTarget.Environment,
            AttentionReason:
                reason,
            Availability:
                availability,
            Significance:
                AutonomousAttentionSignificance.Noteworthy);
    }


    public AutonomousJudgementContext? Resolve(
        IReadOnlyList<DssEfficiencyStreakContext> contexts,
        CommanderAvailability availability)
    {
        ArgumentNullException.ThrowIfNull(
            contexts);


        var candidates =
            new List<AutonomousJudgementContext>();


        foreach (
            DssEfficiencyStreakContext context
            in contexts)
        {
            AutonomousJudgementContext? candidate =
                Resolve(
                    context,
                    availability);


            if (candidate is not null)
            {
                candidates.Add(
                    candidate);
            }
        }


        // Multiple noteworthy DSS pattern transitions arriving in one
        // cognition batch are deliberately not arbitrated yet.
        //
        // Ambiguity fails toward restraint rather than choosing one
        // arbitrarily.

        if (
            candidates.Count !=
            1)
        {
            return null;
        }


        return candidates[0];
    }
}
