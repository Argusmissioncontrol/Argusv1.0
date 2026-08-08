using Microsoft.UI;
using Microsoft.UI.Composition;
using Microsoft.UI.Content;

namespace Argus_EyePrototype;


// Compile-only capability proof.
//
// If this file builds, ARGUS can use the Windows App SDK managed
// ContentIsland/DesktopChildSiteBridge path instead of hand-written
// ICompositionTarget COM interop.

internal static class ContentIslandApiProbe
{
    public static void CompileProof(
        Compositor compositor,
        Visual root,
        WindowId parentWindowId)
    {
        using ContentIsland island =
            ContentIsland.Create(
                root);


        using DesktopChildSiteBridge bridge =
            DesktopChildSiteBridge.Create(
                compositor,
                parentWindowId);


        bridge.Connect(
            island);


        bridge.Hide();
    }
}