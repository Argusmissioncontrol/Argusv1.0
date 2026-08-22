using System.IO;
using System.Text;
using Whisper.net;
using Whisper.net.LibraryLoader;

namespace Argus.MissionControl.Speech;

// -----------------------------------------------------------------------------
// VOICE-00A
//
// First local ISpeechToText implementation.
//
// Whisper.net is provider machinery only.
//
// This provider receives WAVE audio and returns recognised Commander text.
// The result still has no semantic authority.
//
// Current development baseline:
//
// - Whisper base.en;
// - CPU runtime;
// - six inference threads.
//
// Those values were earned through live testing on the target development
// machine while Elite Dangerous, ARGUS and normal background applications were
// running.
//
// Replacing Whisper later must not require changes to ARGUS Cognition.
// -----------------------------------------------------------------------------

public sealed class WhisperSpeechToText :
    ISpeechToText
{
    private readonly WhisperFactory _factory;

    private readonly WhisperProcessor _processor;

    private bool _disposed;

    public WhisperSpeechToText(
        string modelPath,
        int threads = 6)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(
            modelPath);

        if (!File.Exists(
                modelPath))
        {
            throw new FileNotFoundException(
                "Whisper speech-recognition model was not found.",
                modelPath);
        }

        if (threads < 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(threads),
                threads,
                "Whisper thread count must be at least one.");
        }

        // VOICE-00 live testing established CPU transcription as the accepted
        // baseline so the GPU remains available to Elite Dangerous and the
        // downstream language-model Expression provider.
        //
        // Only the CPU runtime package is referenced by Mission Control in
        // this slice, but the explicit order preserves that intent.
        RuntimeOptions.RuntimeLibraryOrder =
        [
            RuntimeLibrary.Cpu
        ];

        _factory =
            WhisperFactory.FromPath(
                modelPath);

        _processor =
            _factory
                .CreateBuilder()
                .WithLanguage(
                    "en")
                .WithThreads(
                    threads)
                .WithNoContext()
                .Build();
    }

    public async Task<string> TranscribeAsync(
        Stream waveAudio,
        CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(
            _disposed,
            this);

        ArgumentNullException.ThrowIfNull(
            waveAudio);

        if (!waveAudio.CanRead)
        {
            throw new ArgumentException(
                "Speech audio stream must be readable.",
                nameof(waveAudio));
        }

        if (
            waveAudio.CanSeek &&
            waveAudio.Position != 0)
        {
            waveAudio.Position =
                0;
        }

        var transcript =
            new StringBuilder();

        await foreach (
            var segment in
                _processor.ProcessAsync(
                    waveAudio,
                    cancellationToken))
        {
            transcript.Append(
                segment.Text);
        }

        return transcript
            .ToString()
            .Trim();
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed =
            true;

        _processor.Dispose();

        _factory.Dispose();
    }
}
