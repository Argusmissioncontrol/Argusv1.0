using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Perception;

namespace Argus.Core.Cognition.Context;

/// <summary>
/// Operation MEMORY REFERENT CONTEXT:
///
/// Resolves bounded semantic Memory location referents into factual identities
/// using authoritative Commander State plus verified-recent Status evidence.
///
/// Understanding owns what kind of referent the Commander expressed.
///
/// This resolver owns only the contextual relationship between that meaning
/// and currently admissible factual evidence.
///
/// Important restraint:
///
/// CommanderState.CurrentBodyId is not currently sufficient by itself to prove
/// that the Commander is still body-local. Reconstruction can retain older
/// same-system body identity after body-local context has ended.
///
/// Therefore the first ContextualBody slice resolves only from a fresh,
/// system-coherent Status Destination.
///
/// A selected Destination remains a selected navigation referent.
/// It never becomes Commander current-location State.
/// </summary>
public sealed class MemoryLocationReferentResolver
{
    public MemoryLocationReferentContext Resolve(
        CommanderMemoryReferent referent,
        CommanderState state,
        EliteStatus? status,
        EliteStatusFreshnessContext statusFreshness)
    {
        ArgumentNullException.ThrowIfNull(
            state);

        ArgumentNullException.ThrowIfNull(
            statusFreshness);


        if (
            status is null ||
            !statusFreshness.HasSnapshot ||
            !statusFreshness.IsFresh
        )
        {
            return
                MemoryLocationReferentContext.Unknown;
        }


        return referent switch
        {
            CommanderMemoryReferent.CurrentSystem =>
                ResolveCurrentSystem(
                    state),

            CommanderMemoryReferent.ContextualBody =>
                ResolveContextualBody(
                    state,
                    status),

            _ =>
                MemoryLocationReferentContext.Unknown
        };
    }


    private static MemoryLocationReferentContext ResolveCurrentSystem(
        CommanderState state)
    {
        if (!state.CurrentSystemAddress.HasValue)
        {
            return
                MemoryLocationReferentContext.Unknown;
        }


        return
            MemoryLocationReferentContext.CurrentSystem(
                state.CurrentSystemAddress.Value,
                NormalizeLabel(
                    state.CurrentSystem));
    }


    private static MemoryLocationReferentContext ResolveContextualBody(
        CommanderState state,
        EliteStatus status)
    {
        if (!state.CurrentSystemAddress.HasValue)
        {
            return
                MemoryLocationReferentContext.Unknown;
        }


        EliteStatusDestination? destination =
            status.Destination;


        if (
            destination is null ||
            destination.SystemAddress !=
                state.CurrentSystemAddress.Value
        )
        {
            return
                MemoryLocationReferentContext.Unknown;
        }


        return
            MemoryLocationReferentContext
                .SelectedNavigationBody(
                    destination.SystemAddress,
                    destination.BodyId,
                    NormalizeLabel(
                        destination.Name));
    }


    private static string? NormalizeLabel(
        string? label)
    {
        if (
            string.IsNullOrWhiteSpace(
                label) ||
            string.Equals(
                label,
                "Unknown",
                StringComparison.Ordinal)
        )
        {
            return null;
        }


        return
            label.Trim();
    }
}
