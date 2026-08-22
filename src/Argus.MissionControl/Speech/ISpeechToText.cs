using System.IO;

namespace Argus.MissionControl.Speech;

// -----------------------------------------------------------------------------
// VOICE-00A
//
// Provider-neutral speech-recognition boundary.
//
// This boundary converts already-captured Commander audio into text.
//
// It does NOT:
//
// - determine Commander intent;
// - perform Understanding;
// - perform Judgement;
// - inspect ARGUS State or Knowledge;
// - create authoritative game truth;
// - decide whether ARGUS should communicate.
//
// Its output is merely Commander language.
//
// That text must enter the same ARGUS Cognition path used by typed Commander
// conversation.
// -----------------------------------------------------------------------------

public interface ISpeechToText :
    IDisposable
{
    Task<string> TranscribeAsync(
        Stream waveAudio,
        CancellationToken cancellationToken = default);
}
