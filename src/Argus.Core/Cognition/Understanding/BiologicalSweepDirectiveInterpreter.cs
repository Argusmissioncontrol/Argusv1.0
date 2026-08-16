using Argus.Core.Cognition.Concepts;

namespace Argus.Core.Cognition.Understanding;

/// <summary>
/// Understands the currently accepted explicit Biological Sweep directive.
///
/// The exact deterministic phrase implemented here is a semantic fixture.
///
/// It proves the bounded meaning:
///
///     Start Biological Sweep
///
/// It is not permanent Commander-facing command syntax.
///
/// Future natural-language interpretation may broaden the surface wording
/// without broadening the semantic consequence.
/// </summary>
public sealed class BiologicalSweepDirectiveInterpreter
{
    public BiologicalSweepDirective Interpret(
        CommanderUtterance utterance)
    {
        ArgumentNullException.ThrowIfNull(
            utterance);


        string text =
            utterance.Text
                .Trim()
                .ToLowerInvariant();


        return text switch
        {
            "keep track of bios while we're out here." =>
                BiologicalSweepDirective.Start,

            "keep track of bios while we're out here" =>
                BiologicalSweepDirective.Start,

            _ =>
                BiologicalSweepDirective.Unknown
        };
    }
}
