using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;
using Argus.Core.Cognition.Understanding;

namespace Argus.Core.Cognition.Judgement;

// -----------------------------------------------------------------------------
// FM-037 through FM-039.
//
// Converts already-established FSS signal Understanding into bounded autonomous
// Judgement input.
//
// FM-036 owns:
//
//     What kind of FSS signal is this?
//
// This resolver owns:
//
//     Has that understood meaning earned behavioural significance?
//
// It deliberately does NOT:
//
// - inspect raw FSS telemetry;
// - classify Frontier signal identity;
// - infer Commander intent;
// - interpret raw ThreatLevel;
// - establish immediate combat;
// - decide final communication;
// - generate wording;
// - create route or visit authority.
//
// Unknown and not-yet-accepted meanings fail toward restraint.
//
// Final behavioural choice remains owned by JudgementEngine.
// -----------------------------------------------------------------------------

public sealed class FssSignalJudgementContextResolver
{
    public AutonomousJudgementContext? Resolve(
        FssSignalUnderstanding understanding,
        CommanderAvailability availability)
    {
        ArgumentNullException.ThrowIfNull(
            understanding);


        if (
            understanding.Kind ==
                FssSignalKind.Unknown)
        {
            return null;
        }


        if (
            understanding.Kind ==
                FssSignalKind.NotableStellarPhenomenon)
        {
            return new AutonomousJudgementContext(
                Attention:
                    AttentionTarget.Environment,
                AttentionReason:
                    AutonomousAttentionReason
                        .NotableStellarPhenomenonOpportunity,
                Availability:
                    availability,
                Significance:
                    AutonomousAttentionSignificance.Noteworthy);
        }


        if (
            understanding.Kind ==
                FssSignalKind.NonHumanSignal)
        {
            return new AutonomousJudgementContext(
                Attention:
                    AttentionTarget.Environment,
                AttentionReason:
                    AutonomousAttentionReason
                        .NonHumanSignalHazard,
                Availability:
                    availability,
                Significance:
                    AutonomousAttentionSignificance.Noteworthy);
        }


        if (IsRoutine(
                understanding.Kind))
        {
            return new AutonomousJudgementContext(
                Attention:
                    AttentionTarget.Environment,
                AttentionReason:
                    AutonomousAttentionReason.None,
                Availability:
                    availability,
                Significance:
                    AutonomousAttentionSignificance.Routine);
        }


        // Distress Call, Weapons Fire and any other recognised meaning without
        // an accepted behavioural scenario do not gain autonomous significance
        // merely because FM-036 can identify them.
        //
        // Understanding remains valid.
        //
        // Behaviour waits until a scenario earns it.

        return null;
    }

        // -------------------------------------------------------------------------
    // FM-045 contract.
    //
    // Continuing Commander objective may change contextual relevance without
    // changing established FSS Understanding.
    //
    // BiologicalSearch suppresses the NSP side-opportunity recommendation.
    //
    // Hazard-relevant FSS meaning such as NonHumanSignal is not suppressed by
    // a conflicting exploration objective.
    //
    // Unknown objective does not invent a conflict.
    // -------------------------------------------------------------------------

    public AutonomousJudgementContext? Resolve(
        FssSignalUnderstanding understanding,
        CommanderAvailability availability,
        CommanderObjectiveContext objectiveContext)
    {
        ArgumentNullException.ThrowIfNull(
            understanding);

        ArgumentNullException.ThrowIfNull(
            objectiveContext);


        if (
            understanding.Kind ==
                FssSignalKind.NotableStellarPhenomenon &&
            objectiveContext.Objective ==
                CommanderObjective.BiologicalSearch)
        {
            return null;
        }


        return Resolve(
            understanding,
            availability);
    }

public AutonomousJudgementContext? Resolve(
        IReadOnlyList<FssSignalUnderstanding> understandings,
        CommanderAvailability availability)
    {
        ArgumentNullException.ThrowIfNull(
            understandings);


        var noteworthyCandidates =
            new List<AutonomousJudgementContext>();

        AutonomousJudgementContext? routineCandidate =
            null;


        foreach (
            FssSignalUnderstanding understanding
            in understandings)
        {
            AutonomousJudgementContext? candidate =
                Resolve(
                    understanding,
                    availability);


            if (candidate is null)
            {
                continue;
            }


            if (
                candidate.Significance ==
                    AutonomousAttentionSignificance.Noteworthy)
            {
                noteworthyCandidates.Add(
                    candidate);

                continue;
            }


            // Routine FSS traffic remains valid Judgement input, but one
            // routine candidate is enough to represent the batch.
            //
            // Routine event volume must not become behavioural volume.

            routineCandidate ??=
                candidate;
        }


        // More than one simultaneously noteworthy FSS meaning has no accepted
        // priority law yet.
        //
        // Do not arbitrarily choose between, for example:
        //
        //     Notable Stellar Phenomenon
        //         vs
        //     Nonhuman Signal
        //
        // Ambiguity fails toward restraint.

        if (
            noteworthyCandidates.Count >
            1)
        {
            return null;
        }


        if (
            noteworthyCandidates.Count ==
            1)
        {
            return noteworthyCandidates[0];
        }


        return routineCandidate;
    }


    public AutonomousJudgementContext? Resolve(
        IReadOnlyList<FssSignalUnderstanding> understandings,
        CommanderAvailability availability,
        CommanderObjectiveContext objectiveContext)
    {
        ArgumentNullException.ThrowIfNull(
            understandings);

        ArgumentNullException.ThrowIfNull(
            objectiveContext);


        var noteworthyCandidates =
            new List<AutonomousJudgementContext>();

        AutonomousJudgementContext? routineCandidate =
            null;


        foreach (
            FssSignalUnderstanding understanding
            in understandings)
        {
            AutonomousJudgementContext? candidate =
                Resolve(
                    understanding,
                    availability,
                    objectiveContext);


            if (candidate is null)
            {
                continue;
            }


            if (
                candidate.Significance ==
                AutonomousAttentionSignificance.Noteworthy)
            {
                noteworthyCandidates.Add(
                    candidate);

                continue;
            }


            routineCandidate ??=
                candidate;
        }


        // More than one independently noteworthy FSS candidate still has no
        // accepted internal priority rule.
        //
        // Fail toward restraint rather than invent one.

        if (noteworthyCandidates.Count > 1)
        {
            return null;
        }


        if (noteworthyCandidates.Count == 1)
        {
            return noteworthyCandidates[0];
        }


        return routineCandidate;
    }

    private static bool IsRoutine(
        FssSignalKind kind)
    {
        return kind is
            FssSignalKind.FleetCarrier
            or FssSignalKind.Station
            or FssSignalKind.Outpost
            or FssSignalKind.Installation
            or FssSignalKind.Megaship
            or FssSignalKind.NavBeacon
            or FssSignalKind.ResourceExtractionSite
            or FssSignalKind.ConflictZone
            or FssSignalKind.DegradedEmissions
            or FssSignalKind.EncodedEmissions
            or FssSignalKind.HighGradeEmissions
            or FssSignalKind.ConvoyDispersal
            or FssSignalKind.CeremonialComms
            or FssSignalKind.PowerWreckage
            or FssSignalKind.PowerConvoy
            or FssSignalKind.PowerWeaponsFire
            or FssSignalKind.PowerConvoyDistress;
    }
}