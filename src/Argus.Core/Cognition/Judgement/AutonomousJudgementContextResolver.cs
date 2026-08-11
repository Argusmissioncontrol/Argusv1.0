using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;
using Argus.Core.Cognition.Understanding;

namespace Argus.Core.Cognition.Judgement;

// -----------------------------------------------------------------------------
// Operation COGNITION
//
// Reconciles the currently bounded autonomous cognition sources into the
// single context submitted to Judgement.
//
// Attention is exclusive.
//
// Priority:
//
//     already-established autonomous attention
//         ->
//     one fresh completed-system biological Understanding
//         ->
//     one retained biological-curiosity candidate
//
// An already-established autonomous attention claim therefore retains primary
// focus over biological curiosity.
//
// One freshly understood biological completion outranks an older retained
// biological-curiosity candidate.
//
// More than one fresh system-level biological completion in the same batch is
// deliberately not arbitrated yet. Ambiguous batching fails toward restraint.
//
// A retained biological-curiosity candidate may be reconsidered only when no
// higher-priority current candidate exists and Commander availability is
// suitable for ordinary communication.
//
// This class:
//
// - does not inspect telemetry;
// - does not establish biological facts;
// - does not own retained behavioural state;
// - does not perform final Judgement;
// - does not generate dialogue;
// - does not grant operational authority.
//
// Mission Control merely supplies the current Core-owned candidate sources.
// -----------------------------------------------------------------------------

public sealed class AutonomousJudgementContextResolver
{
    private readonly AutonomousJudgementContextBuilder
        _attentionContextBuilder =
            new();

    private readonly SystemBiologicalSurveyJudgementContextResolver
        _biologicalSurveyContextResolver =
            new();


    public AutonomousJudgementContext? Resolve(
        AutonomousAttentionResolution establishedAttention,
        IReadOnlyList<SystemBiologicalSurveyUnderstanding>
            systemBiologicalSurveyUpdates,
        CommanderAvailability availability)
    {
        return Resolve(
            establishedAttention,
            systemBiologicalSurveyUpdates,
            availability,
            pendingBiologicalCuriosity:
                null);
    }


    public AutonomousJudgementContext? Resolve(
        AutonomousAttentionResolution establishedAttention,
        IReadOnlyList<SystemBiologicalSurveyUnderstanding>
            systemBiologicalSurveyUpdates,
        CommanderAvailability availability,
        AutonomousJudgementContext?
            pendingBiologicalCuriosity)
    {
        ArgumentNullException.ThrowIfNull(
            establishedAttention);

        ArgumentNullException.ThrowIfNull(
            systemBiologicalSurveyUpdates);


        // Current primary attention always wins.
        //
        // Safety and other already-established attention must not be displaced
        // by fresh or retained environmental curiosity.

        if (
            establishedAttention.Attention !=
            AttentionTarget.None)
        {
            return _attentionContextBuilder.Build(
                establishedAttention,
                availability);
        }


        // Attention is exclusive.
        //
        // Until a richer multi-candidate biological arbitration scenario is
        // accepted, more than one fresh completed-system Understanding fails
        // toward restraint.

        if (
            systemBiologicalSurveyUpdates.Count >
            1)
        {
            return null;
        }


        // Fresh Understanding outranks retained curiosity.
        //
        // The retained candidate remains retained unless later Judgement and
        // biological restraint consume or replace it.

        if (
            systemBiologicalSurveyUpdates.Count ==
            1)
        {
            return _biologicalSurveyContextResolver.Resolve(
                systemBiologicalSurveyUpdates[0],
                availability);
        }


        // No current attention and no fresh biological completion exist.
        //
        // This is the legitimate reconsideration seam for the one retained
        // biological-curiosity candidate.
        //
        // Ordinary curiosity is not reconsidered while the Commander remains
        // unavailable.

        if (
            availability !=
            CommanderAvailability.Available ||
            pendingBiologicalCuriosity is
                null)
        {
            return null;
        }


        return pendingBiologicalCuriosity with
        {
            Availability =
                availability
        };
    }
}