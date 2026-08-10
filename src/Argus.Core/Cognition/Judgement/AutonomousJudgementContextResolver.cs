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
// An already-established autonomous attention claim therefore retains primary
// focus over newly understood environmental curiosity in the same cognitive
// cycle.
//
// When no established attention exists, one freshly understood completed-system
// biological survey may become the autonomous Judgement context.
//
// More than one fresh system-level biological completion in the same batch is
// deliberately not arbitrated yet. Ambiguous batching fails toward restraint.
//
// This class:
//
// - does not inspect telemetry;
// - does not establish biological facts;
// - does not perform final Judgement;
// - does not generate dialogue;
// - does not grant operational authority.
//
// Mission Control merely orchestrates this Core-owned resolution.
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
        ArgumentNullException.ThrowIfNull(
            establishedAttention);

        ArgumentNullException.ThrowIfNull(
            systemBiologicalSurveyUpdates);


        // A primary autonomous attention claim has already been established.
        //
        // Environmental curiosity does not displace it during the same
        // cognitive cycle.

        if (establishedAttention.Attention !=
            AttentionTarget.None)
        {
            return _attentionContextBuilder.Build(
                establishedAttention,
                availability);
        }


        // No freshly understood completed-system biology exists.

        if (systemBiologicalSurveyUpdates.Count == 0)
        {
            return null;
        }


        // Attention is exclusive.
        //
        // Until a richer multi-candidate arbitration scenario is accepted,
        // multiple fresh completed-system Understandings fail toward silence
        // rather than causing multiple autonomous communications.

        if (systemBiologicalSurveyUpdates.Count != 1)
        {
            return null;
        }


        return _biologicalSurveyContextResolver.Resolve(
            systemBiologicalSurveyUpdates[0],
            availability);
    }
}