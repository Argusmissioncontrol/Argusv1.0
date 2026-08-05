namespace Argus.Core.Cognition.Concepts;

// -----------------------------------------------------------------------------
// Operation COGNITION
//
// Represents resolved autonomous attention together with its semantic cause.
//
// Attention identifies the concern currently claiming cognitive focus.
//
// Reason preserves why that concern became significant.
//
// Keeping both values together prevents downstream Judgement, Expression,
// presentation, or a future language model from reconstructing ARGUS's meaning
// from raw telemetry or timing.
// -----------------------------------------------------------------------------

public sealed record AutonomousAttentionResolution(
    AttentionTarget Attention,
    AutonomousAttentionReason Reason)
{
    public static AutonomousAttentionResolution None { get; } =
        new(
            AttentionTarget.None,
            AutonomousAttentionReason.None);
}