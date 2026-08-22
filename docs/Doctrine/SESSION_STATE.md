# ARGUS Session State

---

## Document Purpose

This document records one current engineering reality.

It is deliberately volatile.

It tells the next Mission Control:

- where the repository is;
- what has actually been implemented;
- what has been verified;
- what remains unfinished;
- the exact immediate continuation point.

Historical implementation belongs in Git history and specialist records.

---

# Current Repository State

Current working branch:

`feature/voice-00-live-conversation-harness`

Latest sealed implementation / live-acceptance checkpoint:

`85901744db4650e6bc17046e346790d43123436d`

`feat: wire local speech input into commander cognition`

That checkpoint was pushed and local/origin were verified welded before this
handover.

The documentation-only handover commit containing this file follows that
implementation checkpoint.

Its final Git hash cannot truthfully be embedded inside itself.

At resume, verify:

    git status --short
    git branch --show-current
    git log -5 --oneline --decorate

Expected repository condition after this handover:

    branch:
        feature/voice-00-live-conversation-harness

    local HEAD:
        equals origin/feature/voice-00-live-conversation-harness

    tracked:
        clean

    staged:
        clean

    untracked:
        exactly four known Commander evidence files

Known intentional untracked Commander evidence:

- `ARGUS_SOURCE_BUNDLE.txt`
- `argus-live-console.txt`
- `cartography-manifest.csv`
- `cartography-mine.jsonl`

Never casually stage those files.

Do not use:

`git add .`

Stage explicit reviewed files only.

---

# Strategic Direction Entering This Handover

Operation BIOLOGICAL SWEEP BSR-08 / BSR-08R1 is complete and live accepted.

Relevant earlier production checkpoints include:

`7bb4daf`
`feat: add Biological Sweep best-hit commander path`

`28a41ab`
`feat: surface biological sweep partial value upside`

`ccbaaac`
`docs: seal BSR-08R1 live acceptance`

BSR-09 Dense Exploration Route Strategy was subsequently reviewed against the
actual Commander-facing gain.

Conclusion:

**DEFERRED - INSUFFICIENT PRESENT GAIN**

Elite already provides normal route plotting.

ARGUS currently has no legitimate mechanism to:

- click or control the Galaxy Map;
- type into Elite;
- set a route target;
- plot a route;
- simulate navigation input;
- fly the ship.

The preferred future navigation handoff remains:

    ARGUS identifies / resolves useful final destination
        ->
    stable system identity established
        ->
    Presentation copies final known system name once
        ->
    Commander manually pastes / plots in Elite

Do not automatically implement NavRoute.

Do not automatically add an external stellar provider.

BSR-10 and BSR-11 remain later possibilities rather than automatic next work.

The development route pivoted to:

**VOICE-00 - Live Conversation Harness**

Reason:

Voice now provides direct development leverage.

Being able to speak naturally to ARGUS and immediately observe the resulting
Cognition makes future live testing faster, more natural and more revealing.

Preserve:

    Brain first
        ->
    model last

Voice is not a second assistant.

---

# VOICE-00 Architecture

The intended permanent direction is:

    Microphone / PTT
        ->
    provider-neutral speech-to-text
        ->
    Commander utterance
        ->
    SAME existing Commander Cognition path
        ->
    ARGUS-owned semantic communication
        ->
    replaceable model-assisted Expression
        ->
    presentation / speech output

Authority remains in ARGUS Core.

Speech recognition does not own Commander intent.

A language model does not own:

- authoritative State;
- Knowledge;
- Memory;
- Understanding;
- Judgement;
- factual identity;
- authority;
- semantic answer.

Audio or model failure must remain contained at its boundary.

Fallback expectations:

    STT failure
        -> typed input remains

    model failure
        -> deterministic communication remains

    TTS failure
        -> text remains

Do not create a parallel Voice brain.

---

# VOICE-00 Reconnaissance and Local Baselines

## Hardware

Current development machine:

- AMD Ryzen 7 5800X3D;
- 8 physical / 16 logical CPU threads;
- approximately 32 GB RAM;
- NVIDIA RTX 3060;
- 12,288 MiB VRAM.

The 12 GB VRAM figure was confirmed through `nvidia-smi`.

Ignore misleading Windows AdapterRAM values that appeared around 4 GB.

---

## Local Language Model Baseline

Ollama was installed and used locally without account/sign-in requirements.

Current provisional model:

**Qwen3 8B**

Thinking disabled for the latency benchmark.

The model is NOT integrated into ARGUS yet.

It was tested only as disposable local development evidence.

Warm desktop benchmark:

    wall clock:
        1.089 s

    model load:
        0.002 s

    prompt evaluation:
        0.128 s

    generation:
        0.952 s

    generated:
        57 tokens

    speed:
        59.9 tokens/sec

    GPU:
        approximately 7518 / 12288 MiB

The result preserved the established BSR-08 semantic boundary:

- correct leader retained;
- uncertainty retained;
- secondary higher-value catalogue possibility retained;
- no confirmed biological presence invented;
- no payout/probability invented.

Real coexistence benchmark with Elite + ARGUS + normal background applications
while the Commander actively moved the ship:

    wall clock:
        2.636 s

    generation:
        2.578 s

    speed:
        22.1 tokens/sec

    GPU:
        approximately 10274 / 12288 MiB

The Commander reported no perceptible Elite performance impact.

Therefore:

**Qwen3 8B is provisionally accepted as the VOICE-00 balanced local model
baseline.**

Do not model-shop upward without evidence of actual product gain.

Approximately 2 GB of VRAM headroom remained in the realistic coexistence test.

---

## Speech-to-Text Baseline

Disposable Whisper testing compared `small.en` and `base.en`.

`small.en`, CPU, 6 threads:

    6.0 s recorded audio
    transcription:
        2.736 s
    release -> transcript:
        3.057 s

This was judged too slow for the default live conversation baseline.

`base.en`, CPU, 6 threads:

    4.0 s recorded audio
    transcription:
        0.844 s
    release -> transcript:
        1.160 s
    real-time factor:
        0.211x

Observed transcript:

`Which one looks like the best hit and what about value?`

Conclusion:

**Whisper base.en / CPU / 6 threads is the accepted VOICE-00 STT baseline.**

The model file currently used is:

`%LOCALAPPDATA%\ARGUS\Voice\Models\ggml-base.en.bin`

GPU STT was deliberately not pursued because CPU performance is already
acceptable and the RTX 3060 remains available for Elite and the local language
model.

---

# VOICE-00A - Live Commander Speech Input

Status:

**COMPLETED / LIVE ACCEPTED / SEALED**

VOICE-00A established real local speech input without allowing Voice to become a
parallel cognitive owner.

## Permanent STT boundary

Checkpoint:

`b1478035a2fec5816200be0c1e001764497e5698`

`feat: add local speech-to-text boundary`

Implemented:

- `ISpeechToText`;
- `WhisperSpeechToText`;
- Whisper.net 1.9.1;
- Whisper.net.Runtime 1.9.1;
- explicitly CPU runtime;
- external model-path ownership;
- no model-download manager;
- no STT intent ownership.

Whisper does not determine meaning.

It produces Commander text.

---

## Permanent microphone capture

A later sealed checkpoint introduced:

`WasapiPushToTalkAudioCapture`

using NAudio WASAPI 3.0.1.

The exact intermediate commit hash should be read from Git history rather than
invented here.

Implemented capture baseline:

- Windows default microphone;
- WASAPI shared mode;
- push-to-talk lifecycle;
- 16 kHz;
- 16-bit PCM;
- mono;
- WAVE stream output for Whisper.

Microphone acquisition owns audio only.

It does not own Commander meaning.

---

## Live input integration

Final sealed implementation/live checkpoint:

`85901744db4650e6bc17046e346790d43123436d`

`feat: wire local speech input into commander cognition`

Current relevant implementation includes:

- PTT control in `ConversationInputOverlay`;
- PTT start/release events;
- `MainWindow.VoiceInput.cs` orchestration partial;
- WASAPI microphone capture;
- Whisper transcription on background CPU work;
- recognised speech sent through the SAME existing
  `ConversationInputOverlay_MessageSubmitted(...)` Commander path used by typed
  input;
- no parallel Cognition path;
- no model involvement.

The first PTT control is an on-screen mouse hold button.

It is NOT yet a global/game-focused hotkey.

---

# VOICE-00A Live Acceptance

The Commander launched ARGUS and used the on-screen PTT control.

Accepted test phrase:

`Which one looks like the best hit?`

Observed result:

- microphone capture succeeded;
- Whisper produced the expected Commander phrase;
- the recognised text entered the existing Commander Cognition path;
- BSR-08 produced the correct deterministic best-hit response;
- the conversation UI displayed the recognised Commander utterance and ARGUS
  response;
- live result was accepted as BIG GIG.

This proves:

    real microphone
        ->
    local Whisper
        ->
    Commander text
        ->
    existing ARGUS brain
        ->
    existing deterministic response

Qwen did NOT participate.

The language model currently does not interpret Commander input.

Current deterministic Commander interpretation therefore remains relatively
strict.

During plumbing validation, known accepted semantic phrases should be used so a
language-interpretation miss is not confused with an STT failure.

Flexible natural language remains a later bounded Understanding capability.

Preserve:

    flexible language
        !=
    flexible truth

---

# Current Speech Output State

`ISpeechOutput` and `WindowsSpeechOutput` predate VOICE-00A.

The current Windows speech provider is Development Voice machinery.

It remains downstream presentation.

At the VOICE-00A sealed checkpoint:

- autonomous established ARGUS communication may already use Development Voice;
- Commander-request responses proven through the new PTT path are still
  primarily validated as conversation text;
- the new local language model is not involved;
- final natural TTS is not implemented.

Do not create a duplicate `ITextToSpeech` merely because another name is
fashionable.

Reuse the existing provider-neutral output boundary unless concrete capability
evidence earns a change.

---

# Not Yet Implemented

The following are NOT current ARGUS capability:

- Qwen/Ollama integration into Mission Control or Core;
- model-assisted natural Expression;
- model-owned Commander interpretation;
- global keyboard/controller PTT;
- wake word;
- always-listening mode;
- elaborate VAD;
- barge-in/interruption;
- final ARGUS vocal identity;
- final natural TTS;
- generic model-owned conversation memory;
- provider-owned ARGUS personality;
- NavRoute;
- automatic Galaxy Map control.

Do not report any of these as completed.

---

# Pending Unimplemented Tooling Fix

Immediately after sealing VOICE-00A, a read-only VOICE-00B reconnaissance
PowerShell operation was attempted.

The script did NOT parse.

PowerShell reported:

    Variable reference is not valid.
    ':' was not followed by a valid variable name character.

The failing shape was:

    "$relative:$($match.LineNumber): "

PowerShell interprets `$relative:` as though the colon belongs to the variable
reference.

The intended correction is:

    "${relative}:$($match.LineNumber): "

IMPORTANT:

**THAT CORRECTION HAS NOT BEEN APPLIED YET.**

Do not claim the reconnaissance completed.

Because the failure occurred at PowerShell parse time, the failed operation is
not expected to have executed repository edits.

Nevertheless, repository state must be verified before relying on that
expectation.

This is PowerShell glue failure.

It is not ARGUS production-code failure.

---

# Exact Next Engineering Action

Continue with:

**VOICE-00B - Local Model-Assisted Expression**

But do NOT begin by writing production code.

First:

1. verify the repository is clean and synced at the final handover commit;
2. inspect the current continuity package;
3. correct the pending read-only VOICE-00B reconnaissance script interpolation
   from:

       "$relative:$($match.LineNumber): "

   to:

       "${relative}:$($match.LineNumber): "

4. rerun the read-only Expression-seam reconnaissance;
5. inspect the exact current Core / Mission Control Expression and presentation
   ownership;
6. determine the smallest provider-neutral local-language-model boundary that
   the current code actually earns.

The intended semantic flow is:

    existing ARGUS Cognition
        ->
    authoritative deterministic semantic communication
        ->
    replaceable local model-assisted Expression
        ->
    presentation

The model must receive an already-established ARGUS answer / meaning.

The model may improve:

- natural wording;
- brevity;
- conversational cadence;
- variation;
- character-consistent phrasing.

The model must not independently determine:

- truth;
- winner/ranking;
- biological presence;
- payout;
- probability;
- target identity;
- authority;
- action;
- Judgement;
- semantic answer.

Required failure behaviour:

    local model unavailable / timeout / invalid result
        ->
    deterministic ARGUS communication survives unchanged

Developer diagnostics should make the boundary visible.

Desired diagnostic shape:

    COGNITION > <authoritative established answer>
    MODEL     > <model-rendered expression>

This is diagnostic evidence.

It must not make Mission Control the owner of Cognition.

The initial local provider may use Qwen3 8B through Ollama.

Do not hard-code Ollama assumptions into ARGUS Cognition.

The intended provider boundary must permit later replacement by a compatible
local runner/provider without rewriting ARGUS-owned cognition.

Do not broaden Commander language interpretation as part of this first
model-Expression slice.

Input interpretation and output Expression are separate responsibilities.

---

# Verification Boundary Entering Handover

Immediately before the final VOICE-00A live seal:

- complete Windows solution build was GREEN / GIG;
- Core regression was GREEN / GIG;
- three existing nullable warnings may appear in the current build rhythm;
- those warnings were not introduced as VOICE-00A failures;
- PTT/STT live acceptance passed;
- local/origin were welded;
- tracked tree was clean;
- exactly four intentional Commander evidence files remained untracked.

This handover should rerun the authoritative build/test after documentation
reconciliation.

---

# Architectural Canaries

Preserve:

    microphone
        !=
    intent

    transcript
        !=
    understanding

    deterministic semantic answer
        !=
    model wording

    model wording
        !=
    game truth

    model availability
        !=
    ARGUS availability

    Voice
        !=
    parallel assistant

    capability
        !=
    authority

    flexible language
        !=
    flexible truth

    Presentation
        !=
    Cognition

Truth outranks fluency.

Unknown outranks invention.

The Commander remains the protagonist.

Brain first.

Model last.

---

# Handover Instruction to Next Mission Control

Do not reconstruct this session from chat archaeology.

Read:

1. `README.md`
2. `ARGUS.md`
3. `Architecture.md`
4. `Roadmap.md`
5. `SESSION_STATE.md`
6. `TODO.md`
7. `GIT_WORKFLOW.md`

Then inspect the repository.

Repository / tests / live evidence outrank stale implementation claims in
documentation.

Do not silently reconcile conflicts.

Do not continue implementation until the branch, HEAD, working tree, verified
capability and exact next action are understood.

The next coding task is NOT:

`add an LLM everywhere`

It is:

**inspect and earn the smallest model-assisted Expression boundary downstream
of the already-established ARGUS semantic answer.**
