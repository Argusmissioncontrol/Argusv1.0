namespace Argus.Core.Cognition.Understanding;
// NOTE:
//
// CommanderUtterance currently resides within Understanding
// because it is only consumed there.
//
// As the Perception subsystem emerges,
// reconsider whether this contract should become
// a Perception output instead.
//
public sealed record CommanderUtterance(
    string Text);