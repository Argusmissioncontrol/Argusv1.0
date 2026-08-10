using System;
using System.Threading.Tasks;

namespace Argus_EyePrototype.Rendering;

// =============================================================================
// OPERATION NEW EYES — CHARACTER
//
// Public presentation choreography entry points.
//
// PlayBootSequenceAsync:
//     normal one-shot lifecycle boot.
//
// ReplayBootSequenceAsync:
//     explicit development/test-harness replay path.
//
// Production ARGUS should never infer a reboot merely because a visual harness
// wants to replay one.
// =============================================================================

public sealed partial class SystemCompositionEyeRenderer
{
    private bool _bootSequenceCompleted;


    public async Task PlayBootSequenceAsync(
        Action<string>? statusUpdate = null)
    {
        if (_bootSequenceCompleted)
        {
            statusUpdate?.Invoke(
                "READY");

            return;
        }


        _bootSequenceCompleted =
            true;


        await PlayContainmentBootAsync(
            statusUpdate);
    }


    public async Task ReplayBootSequenceAsync(
        Action<string>? statusUpdate = null)
    {
        await PowerDownForReplayAsync(
            statusUpdate);


        await PlayContainmentBootAsync(
            statusUpdate);
    }
}