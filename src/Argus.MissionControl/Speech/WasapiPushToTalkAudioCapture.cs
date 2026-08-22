using System.IO;
using NAudio.Wave;

namespace Argus.MissionControl.Speech;

// -----------------------------------------------------------------------------
// VOICE-00A
//
// Push-to-talk microphone capture.
//
// This class owns only Commander microphone audio acquisition.
//
// It does NOT:
//
// - interpret Commander language;
// - perform Understanding;
// - perform Judgement;
// - inspect ARGUS State or Knowledge;
// - decide what ARGUS should communicate;
// - create authoritative game truth.
//
// The captured audio is presentation/input transport.
//
// Speech-to-text converts it into Commander language.
// That text must then enter the same ARGUS Cognition path used by typed input.
//
// Current live-earned baseline:
//
// - default Windows capture device;
// - WASAPI shared mode;
// - event-driven capture;
// - 16 kHz;
// - 16-bit PCM;
// - mono.
//
// The requested format lets the Windows shared-mode audio engine perform the
// conversion before Whisper sees the stream.
// -----------------------------------------------------------------------------

public sealed class WasapiPushToTalkAudioCapture :
    IAsyncDisposable
{
    private WasapiRecorder? _recorder;

    private MemoryStream? _waveBuffer;

    private WaveFileWriter? _waveWriter;

    private CancellationTokenSource? _captureCancellation;

    private Task? _captureTask;

    private bool _disposed;

    public bool IsRecording =>
        _captureTask is not null;

    public void Start()
    {
        ObjectDisposedException.ThrowIf(
            _disposed,
            this);

        if (IsRecording)
        {
            throw new InvalidOperationException(
                "Push-to-talk capture is already active.");
        }

        var recorder =
            new WasapiRecorderBuilder()
                .WithSharedMode()
                .WithEventSync()
                .WithBufferLength(
                    50)
                .WithFormat(
                    new WaveFormat(
                        rate:
                            16000,
                        bits:
                            16,
                        channels:
                            1))
                .Build();

        var waveBuffer =
            new MemoryStream();

        var waveWriter =
            new WaveFileWriter(
                waveBuffer,
                recorder.WaveFormat);

        var captureCancellation =
            new CancellationTokenSource();

        _recorder =
            recorder;

        _waveBuffer =
            waveBuffer;

        _waveWriter =
            waveWriter;

        _captureCancellation =
            captureCancellation;

        try
        {
            _captureTask =
                CaptureAsync(
                    recorder,
                    waveWriter,
                    captureCancellation.Token);
        }
        catch
        {
            _captureTask =
                null;

            _captureCancellation =
                null;

            _waveWriter =
                null;

            _waveBuffer =
                null;

            _recorder =
                null;

            captureCancellation.Dispose();

            waveWriter.Dispose();

            recorder.Dispose();

            throw;
        }
    }

    public async Task<Stream> StopAsync()
    {
        ObjectDisposedException.ThrowIf(
            _disposed,
            this);

        WasapiRecorder recorder =
            _recorder
            ?? throw new InvalidOperationException(
                "Push-to-talk capture is not active.");

        MemoryStream waveBuffer =
            _waveBuffer
            ?? throw new InvalidOperationException(
                "Push-to-talk audio buffer is unavailable.");

        WaveFileWriter waveWriter =
            _waveWriter
            ?? throw new InvalidOperationException(
                "Push-to-talk WAVE writer is unavailable.");

        CancellationTokenSource captureCancellation =
            _captureCancellation
            ?? throw new InvalidOperationException(
                "Push-to-talk cancellation owner is unavailable.");

        Task captureTask =
            _captureTask
            ?? throw new InvalidOperationException(
                "Push-to-talk capture task is unavailable.");

        // Mark the recorder unavailable to a second Start immediately.
        //
        // The local variables above continue owning cleanup for this capture.
        _recorder =
            null;

        _waveBuffer =
            null;

        _waveWriter =
            null;

        _captureCancellation =
            null;

        _captureTask =
            null;

        Exception? captureFailure =
            null;

        byte[] waveBytes =
            [];

        captureCancellation.Cancel();

        try
        {
            await captureTask;
        }
        catch (OperationCanceledException)
            when (
                captureCancellation
                    .IsCancellationRequested)
        {
            // Releasing push-to-talk intentionally ends CaptureAsync by
            // cancelling its capture token.
        }
        catch (Exception exception)
        {
            captureFailure =
                exception;
        }

        try
        {
            // Flush updates the RIFF/WAVE length fields before the memory
            // buffer is copied out.
            waveWriter.Flush();

            waveBytes =
                waveBuffer.ToArray();
        }
        finally
        {
            // CaptureAsync has ended before these resources are released.
            //
            // DisposeAsync avoids blocking the UI thread while WASAPI tears
            // down its capture resources.
            await recorder.DisposeAsync();

            waveWriter.Dispose();

            captureCancellation.Dispose();
        }

        if (captureFailure is not null)
        {
            throw new InvalidOperationException(
                "Commander microphone capture failed.",
                captureFailure);
        }

        // A normal PCM WAVE stream contains more than its header.
        //
        // Returning an empty/no-data recording to Whisper would convert an
        // input-device failure into misleading language recognition.
        if (waveBytes.Length <= 44)
        {
            throw new InvalidOperationException(
                "Commander microphone capture produced no audio.");
        }

        return new MemoryStream(
            waveBytes,
            writable:
                false);
    }

    private static async Task CaptureAsync(
        WasapiRecorder recorder,
        WaveFileWriter waveWriter,
        CancellationToken cancellationToken)
    {
        await foreach (
            AudioBuffer buffer in
                recorder.CaptureAsync(
                    cancellationToken))
        {
            waveWriter.Write(
                buffer.Data.Span);
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }

        if (IsRecording)
        {
            try
            {
                using Stream ignored =
                    await StopAsync();
            }
            catch
            {
                // Microphone capture is external input machinery.
                //
                // Shutdown-time audio failure must not prevent ARGUS from
                // terminating cleanly.
            }
        }

        _disposed =
            true;
    }
}
