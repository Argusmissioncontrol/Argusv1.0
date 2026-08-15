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
// Current priority:
//
//     already-established autonomous attention
//         ->
//     one fresh body-level biological Understanding
//         ->
//     one completed biological survey-arc meaning
//         ->
//     one fresh completed-system biological Understanding
//         ->
//     one retained biological-curiosity candidate
//
// FM-028:
//
// Fresh authoritative body-level biological Understanding may therefore reach
// Judgement when the body is discovered. FSSAllBodiesFound is not required.
//
// An already-established Safety / ShipCondition attention claim still retains
// primary focus.
//
// Fresh Understanding outranks older retained biological curiosity.
//
// Until a richer multi-candidate biological arbitration scenario is accepted,
// more than one simultaneously eligible fresh candidate in the same biological
// source fails toward restraint.
//
// This class:
//
// - does not inspect telemetry;
// - does not establish biological facts;
// - does not decide semantic freshness;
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

    private readonly BiologicalSurveyUpdateJudgementContextResolver
        _biologicalSurveyUpdateContextResolver =
            new();

    private readonly ConfirmedBiologicalSpeciesValueJudgementContextResolver
        _confirmedSpeciesValueContextResolver =
            new();

    private readonly BiologicalSurveyArcResolver
        _biologicalSurveyArcResolver =
            new();

    private readonly SystemBiologicalSurveyJudgementContextResolver
        _systemBiologicalSurveyContextResolver =
            new();
    private readonly FssSignalJudgementContextResolver
_fssSignalContextResolver =
new();


    public void RecordBiologicalSurveyAcknowledgement(
        IReadOnlyList<BiologicalSurveyUpdateUnderstanding>
            biologicalSurveyUpdates,
        IReadOnlyList<SystemBiologicalSurveyUnderstanding>
            systemBiologicalSurveyUpdates,
        AutonomousJudgementContext context,
        JudgementResult finalJudgement)
    {
        _biologicalSurveyArcResolver.RecordAcknowledgement(
            biologicalSurveyUpdates,
            systemBiologicalSurveyUpdates,
            context,
            finalJudgement);
    }


    // -------------------------------------------------------------------------
    // Existing completed-system contract.
    //
    // Preserved so existing callers do not have to know about body-level
    // Understanding until they actually possess it.
    // -------------------------------------------------------------------------

    public AutonomousJudgementContext? Resolve(
        AutonomousAttentionResolution establishedAttention,
        IReadOnlyList<SystemBiologicalSurveyUnderstanding>
            systemBiologicalSurveyUpdates,
        CommanderAvailability availability)
    {
        return Resolve(
            establishedAttention,
            Array.Empty<
                BiologicalSurveyUpdateUnderstanding>(),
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
        return Resolve(
            establishedAttention,
            Array.Empty<
                BiologicalSurveyUpdateUnderstanding>(),
            systemBiologicalSurveyUpdates,
            availability,
            pendingBiologicalCuriosity);
    }


    // -------------------------------------------------------------------------
    // -------------------------------------------------------------------------
    // FM-032 contract.
    //
    // Exact noteworthy/high-value species confirmation is a more resolved
    // biological semantic event than earlier survey curiosity.
    //
    // Existing Safety / ShipCondition attention remains sovereign.
    //
    // Routine exact species value remains understood but does not claim
    // autonomous attention, so established arbitration continues normally.
    // -------------------------------------------------------------------------

    public AutonomousJudgementContext? Resolve(
        AutonomousAttentionResolution establishedAttention,
        ConfirmedBiologicalSpeciesValueUnderstanding?
            confirmedSpeciesValue,
        IReadOnlyList<BiologicalSurveyUpdateUnderstanding>
            biologicalSurveyUpdates,
        IReadOnlyList<SystemBiologicalSurveyUnderstanding>
            systemBiologicalSurveyUpdates,
        CommanderAvailability availability)
    {
        return Resolve(
            establishedAttention,
            confirmedSpeciesValue,
            biologicalSurveyUpdates,
            systemBiologicalSurveyUpdates,
            availability,
            pendingBiologicalCuriosity:
                null);
    }


    public AutonomousJudgementContext? Resolve(
        AutonomousAttentionResolution establishedAttention,
        ConfirmedBiologicalSpeciesValueUnderstanding?
            confirmedSpeciesValue,
        IReadOnlyList<BiologicalSurveyUpdateUnderstanding>
            biologicalSurveyUpdates,
        IReadOnlyList<SystemBiologicalSurveyUnderstanding>
            systemBiologicalSurveyUpdates,
        CommanderAvailability availability,
        AutonomousJudgementContext?
            pendingBiologicalCuriosity)
    {
        ArgumentNullException.ThrowIfNull(
            establishedAttention);

        ArgumentNullException.ThrowIfNull(
            biologicalSurveyUpdates);

        ArgumentNullException.ThrowIfNull(
            systemBiologicalSurveyUpdates);


        // Existing primary attention wins.
        //
        // Delegate to the established path so all existing safety,
        // survey-completion and restraint behaviour remains unchanged.

        if (
            establishedAttention.Attention !=
            AttentionTarget.None)
        {
            return Resolve(
                establishedAttention,
                biologicalSurveyUpdates,
                systemBiologicalSurveyUpdates,
                availability,
                pendingBiologicalCuriosity);
        }


        if (confirmedSpeciesValue is not null)
        {
            AutonomousJudgementContext? exactValueContext =
                _confirmedSpeciesValueContextResolver.Resolve(
                    confirmedSpeciesValue,
                    availability);


            if (exactValueContext is not null)
            {
                // FM-030 already deliberately consumes a fresh closing survey
                // arc even when a stronger current concern wins.
                //
                // Preserve that law here so a same-batch FSS completion cannot
                // become stale narration after exact species confirmation.

                _ =
                    _biologicalSurveyArcResolver.ResolveCompletion(
                        systemBiologicalSurveyUpdates,
                        availability);


                return exactValueContext;
            }
        }


        // Routine or unknown exact value does not suppress independent
        // biological meaning already accepted by existing arbitration.

        return Resolve(
            establishedAttention,
            biologicalSurveyUpdates,
            systemBiologicalSurveyUpdates,
            availability,
            pendingBiologicalCuriosity);
    }

    // -------------------------------------------------------------------------
    // FM-041 contract.
    //
    // Fresh noteworthy FSS meaning joins the existing autonomous arbitration
    // order after stronger immediate cognition and before DSS pattern meaning.
    //
    // Current priority:
    //
    //     established Safety / ShipCondition
    //         ->
    //     fresh immediate accepted biological meaning
    //         ->
    //     fresh noteworthy FSS meaning
    //         ->
    //     fresh DSS efficiency-pattern meaning
    //         ->
    //     older retained biological curiosity
    //
    // Routine FSS meaning remains valid Judgement input but does not suppress
    // stronger noteworthy cognition.
    //
    // Unknown or ambiguous FSS meaning fails toward restraint.
    // -------------------------------------------------------------------------

    public AutonomousJudgementContext? Resolve(
        AutonomousAttentionResolution establishedAttention,
        ConfirmedBiologicalSpeciesValueUnderstanding?
            confirmedSpeciesValue,
        IReadOnlyList<BiologicalSurveyUpdateUnderstanding>
            biologicalSurveyUpdates,
        IReadOnlyList<SystemBiologicalSurveyUnderstanding>
            systemBiologicalSurveyUpdates,
        IReadOnlyList<FssSignalUnderstanding>
            fssSignalUpdates,
        IReadOnlyList<DssEfficiencyStreakContext>
            dssEfficiencyUpdates,
        CommanderAvailability availability,
        AutonomousJudgementContext?
            pendingBiologicalCuriosity)
    {
        return Resolve(
            establishedAttention,
            confirmedSpeciesValue,
            biologicalSurveyUpdates,
            systemBiologicalSurveyUpdates,
            fssSignalUpdates,
            dssEfficiencyUpdates,
            availability,
            CommanderObjectiveContext.Unknown,
            pendingBiologicalCuriosity);
    }


    public AutonomousJudgementContext? Resolve(
        AutonomousAttentionResolution establishedAttention,
        ConfirmedBiologicalSpeciesValueUnderstanding?
            confirmedSpeciesValue,
        IReadOnlyList<BiologicalSurveyUpdateUnderstanding>
            biologicalSurveyUpdates,
        IReadOnlyList<SystemBiologicalSurveyUnderstanding>
            systemBiologicalSurveyUpdates,
        IReadOnlyList<FssSignalUnderstanding>
            fssSignalUpdates,
        IReadOnlyList<DssEfficiencyStreakContext>
            dssEfficiencyUpdates,
        CommanderAvailability availability,
        CommanderObjectiveContext commanderObjectiveContext,
        AutonomousJudgementContext?
            pendingBiologicalCuriosity)
    {
        ArgumentNullException.ThrowIfNull(
            commanderObjectiveContext);
        ArgumentNullException.ThrowIfNull(
            fssSignalUpdates);

        ArgumentNullException.ThrowIfNull(
            dssEfficiencyUpdates);


        // First resolve established Safety / ShipCondition and the already
        // accepted fresh biological cognition path.
        //
        // Older retained curiosity is deliberately withheld here.

        AutonomousJudgementContext? immediateContext =
            Resolve(
                establishedAttention,
                confirmedSpeciesValue,
                biologicalSurveyUpdates,
                systemBiologicalSurveyUpdates,
                availability,
                pendingBiologicalCuriosity:
                    null);


        if (immediateContext is not null)
        {
            return immediateContext;
        }


        // No stronger immediate meaning exists.
        //
        // FSS owns its own same-batch significance and restraint rules.

        AutonomousJudgementContext? fssContext =
            _fssSignalContextResolver.Resolve(
                fssSignalUpdates,
                availability,
                commanderObjectiveContext);


        // Only noteworthy FSS meaning may outrank DSS and older curiosity.
        //
        // Routine FSS remains a fallback so ordinary scanner traffic cannot
        // suppress more meaningful cognition.

        if (
            fssContext is not null &&
            fssContext.Significance ==
                AutonomousAttentionSignificance.Noteworthy)
        {
            return fssContext;
        }


        // Fresh DSS pattern meaning remains above older retained curiosity.

        AutonomousJudgementContext? dssContext =
            new DssEfficiencyJudgementContextResolver()
                .Resolve(
                    dssEfficiencyUpdates,
                    availability);


        if (dssContext is not null)
        {
            return dssContext;
        }


        // Preserve the existing FM-026 reconsideration seam.

        AutonomousJudgementContext? pendingContext =
            Resolve(
                AutonomousAttentionResolution.None,
                Array.Empty<
                    BiologicalSurveyUpdateUnderstanding>(),
                Array.Empty<
                    SystemBiologicalSurveyUnderstanding>(),
                availability,
                pendingBiologicalCuriosity);


        if (pendingContext is not null)
        {
            return pendingContext;
        }


        // Nothing more significant claimed attention.
        //
        // A routine FSS context may now reach Judgement and resolve silently.

        return fssContext;
    }

    // -------------------------------------------------------------------------
    // FM-033 / FM-034 / FM-035 contract.
    //
    // DSS mapping performance itself remains Understanding.
    //
    // Only a newly established or newly broken short-term efficiency pattern
    // may become autonomous Judgement input.
    //
    // Existing immediate autonomous meaning keeps precedence.
    //
    // Fresh DSS pattern meaning outranks an older retained biological-curiosity
    // candidate.
    //
    // Mission Control supplies Core-owned semantic results but does not choose
    // which one deserves attention.
    // -------------------------------------------------------------------------

    public AutonomousJudgementContext? Resolve(
        AutonomousAttentionResolution establishedAttention,
        ConfirmedBiologicalSpeciesValueUnderstanding?
            confirmedSpeciesValue,
        IReadOnlyList<BiologicalSurveyUpdateUnderstanding>
            biologicalSurveyUpdates,
        IReadOnlyList<SystemBiologicalSurveyUnderstanding>
            systemBiologicalSurveyUpdates,
        IReadOnlyList<DssEfficiencyStreakContext>
            dssEfficiencyUpdates,
        CommanderAvailability availability,
        AutonomousJudgementContext?
            pendingBiologicalCuriosity)
    {
        ArgumentNullException.ThrowIfNull(
            dssEfficiencyUpdates);


        // First allow the already-established immediate cognition path to
        // resolve without feeding it older retained curiosity.

        AutonomousJudgementContext? immediateContext =
            Resolve(
                establishedAttention,
                confirmedSpeciesValue,
                biologicalSurveyUpdates,
                systemBiologicalSurveyUpdates,
                availability,
                pendingBiologicalCuriosity:
                    null);


        if (immediateContext is not null)
        {
            return immediateContext;
        }


        // No stronger current concern exists.
        //
        // A fresh DSS pattern transition may now claim Environment attention.

        AutonomousJudgementContext? dssContext =
            new DssEfficiencyJudgementContextResolver()
                .Resolve(
                    dssEfficiencyUpdates,
                    availability);


        if (dssContext is not null)
        {
            return dssContext;
        }


        // Finally preserve the existing FM-026 reconsideration seam for one
        // older retained biological-curiosity candidate.

        return Resolve(
            AutonomousAttentionResolution.None,
            Array.Empty<
                BiologicalSurveyUpdateUnderstanding>(),
            Array.Empty<
                SystemBiologicalSurveyUnderstanding>(),
            availability,
            pendingBiologicalCuriosity);
    }
    // -------------------------------------------------------------------------
    // FM-037 / FM-038 / FM-039 / FM-040 contract.
    //
    // Fresh non-body FSS Understanding may participate in autonomous
    // arbitration only after FM-036 has already established signal meaning.
    //
    // Existing primary attention remains sovereign.
    //
    // FSS-specific significance and same-batch restraint remain owned by the
    // dedicated FSS Judgement-context resolver.
    //
    // This overload deliberately does not establish priority between FSS and
    // other fresh non-critical cognitive domains. That broader arbitration
    // requires a separately accepted behavioural scenario.
    // -------------------------------------------------------------------------

    public AutonomousJudgementContext? Resolve(
        AutonomousAttentionResolution establishedAttention,
        IReadOnlyList<FssSignalUnderstanding>
            fssSignalUpdates,
        CommanderAvailability availability)
    {
        ArgumentNullException.ThrowIfNull(
            establishedAttention);

        ArgumentNullException.ThrowIfNull(
            fssSignalUpdates);


        // Established Safety / ShipCondition or other already-accepted primary
        // attention always wins.

        if (
            establishedAttention.Attention !=
            AttentionTarget.None)
        {
            return _attentionContextBuilder.Build(
                establishedAttention,
                availability);
        }


        return _fssSignalContextResolver.Resolve(
            fssSignalUpdates,
            availability);
    }


    // FM-028 contract.
    //
    // Allows fresh body-level biological Understanding to participate in the
    // same autonomous arbitration path as completed-system Understanding.
    // -------------------------------------------------------------------------

    public AutonomousJudgementContext? Resolve(
        AutonomousAttentionResolution establishedAttention,
        IReadOnlyList<BiologicalSurveyUpdateUnderstanding>
            biologicalSurveyUpdates,
        IReadOnlyList<SystemBiologicalSurveyUnderstanding>
            systemBiologicalSurveyUpdates,
        CommanderAvailability availability)
    {
        return Resolve(
            establishedAttention,
            biologicalSurveyUpdates,
            systemBiologicalSurveyUpdates,
            availability,
            pendingBiologicalCuriosity:
                null);
    }


    public AutonomousJudgementContext? Resolve(
        AutonomousAttentionResolution establishedAttention,
        IReadOnlyList<BiologicalSurveyUpdateUnderstanding>
            biologicalSurveyUpdates,
        IReadOnlyList<SystemBiologicalSurveyUnderstanding>
            systemBiologicalSurveyUpdates,
        CommanderAvailability availability,
        AutonomousJudgementContext?
            pendingBiologicalCuriosity)
    {
        ArgumentNullException.ThrowIfNull(
            establishedAttention);

        ArgumentNullException.ThrowIfNull(
            biologicalSurveyUpdates);

        ArgumentNullException.ThrowIfNull(
            systemBiologicalSurveyUpdates);


        // FM-030:
        //
        // Resolve and consume any completed survey arc before choosing primary
        // attention.
        //
        // If Safety or another established concern wins this cycle, the
        // non-critical closing observation is deliberately dropped rather than
        // queued for later narration.

        AutonomousJudgementContext? completedSurveyArcContext =
            _biologicalSurveyArcResolver.ResolveCompletion(
                systemBiologicalSurveyUpdates,
                availability);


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


        // FM-028:
        //
        // Convert fresh body-level biological Understanding into currently
        // eligible Judgement candidates.
        //
        // Not every biological survey update currently earns autonomous
        // curiosity. For example, DSS genus confirmation has no accepted
        // autonomous scenario here yet, so its resolver returns null.

        var bodyCandidates =
            new List<AutonomousJudgementContext>();


        foreach (
            BiologicalSurveyUpdateUnderstanding understanding
            in biologicalSurveyUpdates)
        {
            AutonomousJudgementContext? candidate =
                _biologicalSurveyUpdateContextResolver.Resolve(
                    understanding,
                    availability);


            if (candidate is not null)
            {
                bodyCandidates.Add(
                    candidate);
            }
        }


        // Attention remains exclusive.
        //
        // FM-029 will deepen how a developing biological survey is related
        // across multiple discoveries.
        //
        // Until that richer arbitration is implemented, multiple eligible
        // body-level candidates in one cognition batch fail toward restraint
        // rather than choosing arbitrarily.

        if (bodyCandidates.Count > 1)
        {
            return null;
        }


        // Timely body discovery outranks later completed-system evaluation.
        //
        // This preserves FM-028's temporal meaning:
        // ARGUS notices the body when the body becomes noteworthy.

        if (bodyCandidates.Count == 1)
        {
            return bodyCandidates[0];
        }


        // FM-030:
        //
        // A distinct closing meaning derived from the shared survey arc
        // outranks the old strongest-body completed-system interpretation.
        //
        // The old interpretation remains the fallback when no prior body-level
        // acknowledgement established an arc.

        if (completedSurveyArcContext is not null)
        {
            return completedSurveyArcContext;
        }


        // Existing completed-system ambiguity restraint remains unchanged.

        if (
            systemBiologicalSurveyUpdates.Count >
            1)
        {
            return null;
        }


        if (
            systemBiologicalSurveyUpdates.Count ==
            1)
        {
            return _systemBiologicalSurveyContextResolver.Resolve(
                systemBiologicalSurveyUpdates[0],
                availability);
        }


        // No current attention and no fresh eligible biological Understanding.
        //
        // This remains the legitimate reconsideration seam for the one
        // retained biological-curiosity candidate.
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
