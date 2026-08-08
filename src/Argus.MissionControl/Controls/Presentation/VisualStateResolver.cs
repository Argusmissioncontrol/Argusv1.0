using Argus.MissionControl.Models;

namespace Argus.MissionControl.Presentation;

// -----------------------------------------------------------------------------
// Operation SEMANTICS
//
// VisualStateResolver translates semantic visual requests into:
//
// - a persistent EyeState
// - an optional transient VisualResponse
//
// Persistent states describe where the Eye lives.
// Transient responses briefly modify that state, then disappear.
//
// This class deliberately contains no XAML, storyboard, animation,
// or gameplay-specific logic.
// -----------------------------------------------------------------------------
public static class VisualStateResolver
{
    public static EyeState ResolveState(VisualRequest request)
    {
        return request.Intent switch
        {
            VisualIntent.Offline => EyeState.Offline,
            VisualIntent.Boot => EyeState.Initializing,
            VisualIntent.Idle => EyeState.Ready,

            VisualIntent.Listening => EyeState.Listening,
            VisualIntent.Thinking => EyeState.SignalDetected,
            VisualIntent.Speaking => EyeState.Speaking,

            VisualIntent.Warning => EyeState.Alert,
            VisualIntent.Critical => EyeState.Alert,

            VisualIntent.Attention => EyeState.Ready,
            VisualIntent.Progress => EyeState.Ready,
            VisualIntent.Completion => EyeState.Ready,

            VisualIntent.None => EyeState.Ready,

            _ => EyeState.Ready
        };
    }


    public static VisualResponse ResolveResponse(
        VisualRequest request)
    {
        double progress =
            Math.Clamp(
                request.Progress,
                0.0,
                1.0);

        return request.Intent switch
        {
            VisualIntent.Attention =>
                new VisualResponse(
                    VisualResponseKind.AcknowledgementPulse,
                    request.Importance),

            VisualIntent.Progress =>
                new VisualResponse(
                    VisualResponseKind.ProgressUpdate,
                    request.Importance,
                    progress,
                    request.Symbol),

            VisualIntent.Completion =>
                new VisualResponse(
                    VisualResponseKind.CompletionPulse,
                    request.Importance,
                    1.0,
                    request.Symbol),

            VisualIntent.Warning =>
                new VisualResponse(
                    VisualResponseKind.WarningPulse,
                    request.Importance),

            VisualIntent.Critical =>
                new VisualResponse(
                    VisualResponseKind.CriticalSurge,
                    VisualImportance.Critical),

            _ => VisualResponse.None
        };

    }
    public static VisualResolution Resolve(VisualRequest request)
    {
        return new VisualResolution(
            ResolveState(request),
            ResolveResponse(request));
    }
}