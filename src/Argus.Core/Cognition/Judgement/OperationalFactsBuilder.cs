using Argus.Core.Cognition.Concepts;

namespace Argus.Core.Cognition.Judgement;

/// <summary>
/// Operation SYNAPSE:
///
/// Derives validated operational understanding from authoritative
/// Commander state for a specific understood Commander intent.
///
/// This builder must only assert facts that the available state
/// can actually prove. Insufficient evidence remains Unknown.
///
/// Do not infer procedure availability or safety from assumptions.
/// </summary>
public sealed class OperationalFactsBuilder
{
    public OperationalFacts Build(
        CommanderIntent intent,
        CommanderState state)
    {
        ArgumentNullException.ThrowIfNull(
            state);

        if (intent == CommanderIntent.Dock &&
            state.Status == CommanderStatus.OnFoot)
        {
            return new OperationalFacts(
                ProcedureAvailability:
                    ProcedureAvailability.Unavailable,
                OperationalSafety:
                    OperationalSafety.Unknown);
        }

        return new OperationalFacts(
            ProcedureAvailability:
                ProcedureAvailability.Unknown,
            OperationalSafety:
                OperationalSafety.Unknown);
    }
}