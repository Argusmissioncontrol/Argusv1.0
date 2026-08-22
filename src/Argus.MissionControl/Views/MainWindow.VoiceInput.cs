using System.Diagnostics;
using System.IO;
using Argus.MissionControl.Speech;

namespace Argus.MissionControl.Views;

// -----------------------------------------------------------------------------
// VOICE-00A
//
// Mission Control Voice-input orchestration.
//
// This partial class owns only the application-side transport from:
//
//     push-to-talk
//         -> microphone audio
//         -> speech recognition
//         -> existing Commander text submission
//
// It does NOT:
//
// - interpret Commander intent;
// - perform Understanding;
// - perform Judgement;
// - inspect or alter authoritative game truth;
// - create a parallel Voice Cognition path.
//
// Recognised speech is sent through the exact same Commander submission
// handler already used by typed conversation.
// -----------------------------------------------------------------------------

public partial class MainWindow
{
    private ISpeechToText? _speechToText;

    private WasapiPushToTalkAudioCapture?
        _pushToTalkAudioCapture;

    private bool _pushToTalkActive;

    private bool _voiceInputProcessing;

    private void InitializeVoiceInput()
    {
        if (_conversationInputOverlay is null)
        {
            AddDevDiagnostic(
                "VOICE",
                "Commander speech input could not attach: " +
                "conversation overlay unavailable.");

            return;
        }

        try
        {
            string whisperModelPath =
                Path.Combine(
                    Environment.GetFolderPath(
                        Environment.SpecialFolder.LocalApplicationData),
                    "ARGUS",
                    "Voice",
                    "Models",
                    "ggml-base.en.bin");

            _speechToText =
                new WhisperSpeechToText(
                    whisperModelPath);

            _pushToTalkAudioCapture =
                new WasapiPushToTalkAudioCapture();

            _conversationInputOverlay.PushToTalkStarted +=
                ConversationInputOverlay_PushToTalkStarted;

            _conversationInputOverlay.PushToTalkReleased +=
                ConversationInputOverlay_PushToTalkReleased;

            AddDevDiagnostic(
                "VOICE",
                "Commander speech input ready | " +
                "Whisper=base.en | Runtime=CPU | Threads=6");
        }
        catch (Exception exception)
        {
            _speechToText?.Dispose();

            _speechToText =
                null;

            _pushToTalkAudioCapture =
                null;

            AddDevDiagnostic(
                "VOICE",
                $"Commander speech input unavailable: " +
                $"{exception.Message}");
        }
    }

    private void ShutdownVoiceInput()
    {
        if (_conversationInputOverlay is not null)
        {
            _conversationInputOverlay.PushToTalkStarted -=
                ConversationInputOverlay_PushToTalkStarted;

            _conversationInputOverlay.PushToTalkReleased -=
                ConversationInputOverlay_PushToTalkReleased;
        }

        _speechToText?.Dispose();

        _speechToText =
            null;

        if (_pushToTalkAudioCapture is not null)
        {
            if (_pushToTalkAudioCapture.IsRecording)
            {
                // Application shutdown is already in progress.
                //
                // Do not synchronously block the WPF UI thread waiting for
                // WASAPI teardown. Process termination remains the final
                // external-resource boundary.
                _ =
                    _pushToTalkAudioCapture
                        .DisposeAsync();
            }
            else
            {
                _pushToTalkAudioCapture
                    .DisposeAsync()
                    .GetAwaiter()
                    .GetResult();
            }

            _pushToTalkAudioCapture =
                null;
        }
    }

    private void ConversationInputOverlay_PushToTalkStarted(
        object? sender,
        EventArgs e)
    {
        if (
            _pushToTalkActive ||
            _voiceInputProcessing)
        {
            return;
        }

        if (
            _speechToText is null ||
            _pushToTalkAudioCapture is null)
        {
            AddDevDiagnostic(
                "VOICE",
                "Commander speech input is unavailable.");

            return;
        }

        try
        {
            _pushToTalkAudioCapture.Start();

            _pushToTalkActive =
                true;

            AddDevDiagnostic(
                "VOICE",
                "PTT recording started.");
        }
        catch (Exception exception)
        {
            _pushToTalkActive =
                false;

            AddDevDiagnostic(
                "VOICE",
                $"PTT start failed: {exception.Message}");
        }
    }

    private async void ConversationInputOverlay_PushToTalkReleased(
        object? sender,
        EventArgs e)
    {
        if (
            !_pushToTalkActive ||
            _voiceInputProcessing ||
            _speechToText is null ||
            _pushToTalkAudioCapture is null)
        {
            return;
        }

        _pushToTalkActive =
            false;

        _voiceInputProcessing =
            true;

        var clock =
            Stopwatch.StartNew();

        try
        {
            using Stream waveAudio =
                await _pushToTalkAudioCapture
                    .StopAsync();

            // Whisper inference is CPU-bound.
            //
            // Keep it off the WPF UI thread so Mission Control remains
            // responsive while the Commander utterance is recognised.
            string transcript =
                await Task.Run(
                    async () =>
                        await _speechToText
                            .TranscribeAsync(
                                waveAudio));

            clock.Stop();

            if (string.IsNullOrWhiteSpace(
                    transcript))
            {
                AddDevDiagnostic(
                    "STT",
                    $"No Commander speech recognised | " +
                    $"{clock.Elapsed.TotalSeconds:F3}s");

                return;
            }

            AddDevDiagnostic(
                "STT",
                $"{clock.Elapsed.TotalSeconds:F3}s | " +
                $"{transcript}");

            // Critical invariant:
            //
            // Spoken Commander language enters the SAME submission handler
            // already used by typed conversation.
            //
            // Voice does not own a separate Cognition path.
            ConversationInputOverlay_MessageSubmitted(
                sender,
                transcript);
        }
        catch (Exception exception)
        {
            clock.Stop();

            AddDevDiagnostic(
                "VOICE",
                $"PTT processing failed after " +
                $"{clock.Elapsed.TotalSeconds:F3}s: " +
                $"{exception.Message}");
        }
        finally
        {
            _voiceInputProcessing =
                false;
        }
    }
}
