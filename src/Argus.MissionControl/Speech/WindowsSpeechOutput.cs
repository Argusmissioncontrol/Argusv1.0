using System.Speech.Synthesis;

namespace Argus.MissionControl.Speech;

// -----------------------------------------------------------------------------
// Development Voice
//
// Temporary Windows speech-synthesis provider.
//
// This implementation exists to accelerate live cognition testing.
//
// It is intentionally NOT the final ARGUS vocal identity.
//
// The permanent asset introduced by this slice is ISpeechOutput.
//
// Replacing this class later must not require changes to ARGUS Cognition.
// -----------------------------------------------------------------------------

public sealed class WindowsSpeechOutput :
    ISpeechOutput
{
    private SpeechSynthesizer? _synthesizer;

    private bool _disposed;

    public bool IsEnabled { get; set; } =
        true;

    public WindowsSpeechOutput()
    {
        try
        {
            _synthesizer =
                new SpeechSynthesizer();

            _synthesizer.SetOutputToDefaultAudioDevice();
        }
        catch
        {
            // Speech delivery is presentation machinery.
            //
            // Failure here must not damage ARGUS Cognition,
            // Mission Control startup, or authoritative State.
            _synthesizer =
                null;

            IsEnabled =
                false;
        }
    }

    public void Speak(
        string text)
    {
        if (_disposed ||
            !IsEnabled ||
            _synthesizer is null ||
            string.IsNullOrWhiteSpace(
                text))
        {
            return;
        }

        try
        {
            // SpeakAsync places the prompt into the synthesizer's
            // asynchronous speech queue.
            //
            // Mission Control therefore remains responsive while
            // speech is playing.
            _synthesizer.SpeakAsync(
                text);
        }
        catch
        {
            // A provider/audio-device failure is contained at the
            // presentation boundary.
            //
            // Disable further requests for this provider instance
            // rather than allowing repeated failures to affect ARGUS.
            IsEnabled =
                false;
        }
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed =
            true;

        try
        {
            _synthesizer?.SpeakAsyncCancelAll();
            _synthesizer?.Dispose();
        }
        catch
        {
            // Shutdown-time audio failure is non-fatal.
        }

        _synthesizer =
            null;
    }
}