namespace Argus.Core.Cognition.Communication;

/// <summary>
/// Expresses an already-established Biological Sweep Memory outcome.
///
/// Expression owns wording only.
///
/// It does not interpret Commander language, create Memory, inspect biological
/// Knowledge, select candidates, perform Judgement or grant authority.
///
/// A future generative model may vary the wording while preserving the
/// already-established semantic outcome.
/// </summary>
public sealed class BiologicalSweepExpression
{
    public string ExpressStart(
        bool started)
    {
        return started
            ? "Got it. I'll keep track of biological finds."
            : "I'm already keeping track of biological finds.";
    }
}
