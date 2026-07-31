using Argus.Core.Cognition.Concepts;

namespace Argus.Core.Cognition.Judgement;

/// <summary>
/// Operation SYNAPSE:
///
/// Produces a JudgementContext by reconciling interpreted Commander
/// intent with authoritative operational understanding.
///
/// This class forms the boundary between Understanding and Judgement.
///
/// It does not perform judgement.
///
/// It does not read game state.
///
/// It does not communicate.
///
/// Its sole responsibility is to assemble the validated context that
/// the Judgement Engine will evaluate.
/// </summary>
public sealed class JudgementContextBuilder
{
    // -----------------------------------------------------------------------------
    // Operation SYNAPSE
    //
    // JudgementContextBuilder exists to reconcile:
    //
    //   - IntentInterpretation
    //   - OperationalFacts
    //
    // into a deterministic JudgementContext.
    //
    // It deliberately contains no behavioural rules.
    //
    // Behaviour belongs exclusively to JudgementEngine.
    //
    // If this type evolves beyond simple composition, reconsider whether
    // its responsibility is better described as reconciliation rather than
    // construction.
    //
    // -----------------------------------------------------------------------------

    public JudgementContext Build(
        IntentInterpretation interpretation,
        OperationalFacts operationalFacts)
    {
        ArgumentNullException.ThrowIfNull(
            interpretation);

        ArgumentNullException.ThrowIfNull(
            operationalFacts);

        AttentionTarget attention =
            interpretation.CandidateIntent switch
            {
                CommanderIntent.Dock =>
                    AttentionTarget.Navigation,

                CommanderIntent.Land =>
                    AttentionTarget.Navigation,

                _ =>
                    AttentionTarget.Commander
            };

        return new JudgementContext(
            CommanderIntent:
                interpretation.CandidateIntent,

            Attention:
                attention,

            TargetClarity:
                interpretation.TargetClarity,

            ProcedureAvailability:
                operationalFacts.ProcedureAvailability,

            OperationalSafety:
                operationalFacts.OperationalSafety);
    }
}