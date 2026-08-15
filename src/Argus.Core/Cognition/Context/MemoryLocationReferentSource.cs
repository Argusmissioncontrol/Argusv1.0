namespace Argus.Core.Cognition.Context;

/// <summary>
/// Operation MEMORY REFERENT CONTEXT:
///
/// Identifies the factual evidence source that resolved a Commander Memory
/// location referent.
///
/// Provenance is retained so a selected navigation destination can never be
/// mistaken for the Commander's current physical location.
/// </summary>
public enum MemoryLocationReferentSource
{
    Unknown,

    CurrentSystemState,

    SelectedNavigationDestination
}
