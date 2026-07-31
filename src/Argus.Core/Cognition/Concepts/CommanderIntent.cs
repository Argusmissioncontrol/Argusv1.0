namespace Argus.Core.Cognition.Concepts;

/// <summary>
/// Describes the Commander's currently understood operational intent.
///
/// This is borrowed intent.
/// ARGUS supports it but does not own it.
/// </summary>
public enum CommanderIntent
{
    Unknown,
    Dock,
    Land
}