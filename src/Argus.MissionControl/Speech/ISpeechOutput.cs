namespace Argus.MissionControl.Speech;

// -----------------------------------------------------------------------------
// Development Voice
//
// Provider-neutral speech delivery boundary.
//
// This interface is downstream of ARGUS Expression.
//
// It does not:
//
// - inspect telemetry;
// - interpret Commander intent;
// - perform Understanding;
// - perform Judgement;
// - decide whether ARGUS should communicate;
// - alter semantic Expression;
// - grant authority.
//
// ARGUS decides WHAT to communicate before this boundary is reached.
//
// Implementations decide only HOW already-established text reaches an audio
// device.
// -----------------------------------------------------------------------------

public interface ISpeechOutput : IDisposable
{
    bool IsEnabled { get; set; }

    void Speak(
        string text);
}