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

`6cc8972c4ccf6cc94e87f214ce206efc4fc121c9`

`feat: add shadow natural expression provider`

That implementation checkpoint was pushed and local/origin were verified welded.

The preceding continuity checkpoint is:

`19a8eb800987aeef9af181f38c1bad525788e8c5`

`docs: hand over VOICE-00A live acceptance`

The documentation-only continuity commit containing this file follows the
VOICE-00B1 implementation checkpoint.

Its final Git hash cannot truthfully be embedded inside itself.

At resume verify:

    git status --short
    git branch --show-current
    git log -5 --oneline --decorate

Expected repository condition after continuity is sealed:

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

# Current Development Direction

The current active engineering arc remains:

**VOICE-00 - Live Conversation Harness**

VOICE-00 exists to deepen the real crew-member interaction while preserving the
existing ARGUS brain.

The governing flow remains:

    Commander input
        ->
    ARGUS-owned Understanding
        ->
    ARGUS-owned Context / Knowledge / State
        ->
    ARGUS-owned Judgement
        ->
    authoritative semantic Communication
        ->
    replaceable natural Expression machinery
        ->
    Presentation / Voice

Voice is not a second assistant.

Brain first.

Model last.

---

# Current Continuity Constraints

VOICE-00B1 did not change ARGUS's enduring natural-language, Warehouse-first,
Gain Test, truth, authority or Brain-first laws.

Those principles remain governed by the canonical continuity package and
specialist documents that already own them.

This volatile session document records their relevance to the current
checkpoint; it does not become a second canonical owner of those principles.

---
# VOICE-00A - Local Commander Speech Input

Status:

**COMPLETED / LIVE ACCEPTED / SEALED**

Key implementation checkpoints:

`b1478035a2fec5816200be0c1e001764497e5698`

`feat: add local speech-to-text boundary`

`308a72f`

`feat: add push-to-talk microphone capture`

`85901744db4650e6bc17046e346790d43123436d`

`feat: wire local speech input into commander cognition`

Current proven input flow:

    microphone
        ->
    on-screen push-to-talk
        ->
    WASAPI
        ->
    Whisper base.en
        ->
    recognised Commander text
        ->
    SAME existing Commander submission path
        ->
    CognitivePipeline
        ->
    deterministic ARGUS Communication

Current accepted STT baseline:

    Whisper.net 1.9.1
    base.en
    CPU
    6 threads
    16 kHz / 16-bit / mono

Accepted release-to-transcript benchmark:

    approximately 1.160 s

Live acceptance phrase:

`Which one looks like the best hit?`

VOICE-00A proved microphone -> Whisper -> existing ARGUS Cognition.

It did not prove broad natural-language Understanding.

---

# VOICE-00B1 - Shadow Natural Expression

Status:

**COMPLETED / LIVE ACCEPTED / SEALED**

Implementation checkpoint:

`6cc8972c4ccf6cc94e87f214ce206efc4fc121c9`

`feat: add shadow natural expression provider`

VOICE-00B1 established the smallest currently earned provider-neutral local-model
boundary downstream of authoritative Cognition.

Current implementation:

- `src/Argus.MissionControl/LanguageModel/INaturalExpressionProvider.cs`;
- `src/Argus.MissionControl/LanguageModel/OllamaNaturalExpressionProvider.cs`;
- `src/Argus.MissionControl/Views/MainWindow.NaturalExpression.cs`;
- minimal orchestration wiring in
  `src/Argus.MissionControl/Views/MainWindow.xaml.cs`.

The provider boundary is intentionally:

`INaturalExpressionProvider`

not a general-purpose:

`ILanguageModel`

Reason:

the capability currently earned is natural rendering of an already-established
ARGUS Communication.

ARGUS has not earned a generic language-model subsystem available to every
responsibility.

The initial adapter uses:

    Ollama
    qwen3:8b
    think: false

Ollama assumptions remain outside ARGUS Core Cognition.

---

# VOICE-00B1 Authoritative Flow

Current Commander-request flow:

    existing Commander input
        ->
    existing ARGUS Cognition
        ->
    authoritative deterministic CognitivePipelineResult.Communication
        ->
    Commander receives deterministic Communication immediately
        ->
    COPY of that Communication
        ->
    INaturalExpressionProvider
        ->
    Qwen candidate wording
        ->
    MODEL diagnostic only

The model candidate is NOT passed to:

- Commander conversation output;
- `ISpeechOutput`;
- Cognition;
- State;
- Knowledge;
- Memory.

Null `CognitivePipelineResult.Communication` remains legitimate silence.

Shadow Expression is not invoked for silence.

The model receives no raw Commander request from which it could independently
determine the answer.

---

# VOICE-00B1 Diagnostics

Truth and model wording are paired using a monotonically increasing sequence
number.

Current diagnostic shape:

    COGN  > #N | <authoritative deterministic Communication>

    MODEL > #N | <latency> | <candidate wording or contained failure>

This prevents asynchronous model responses from being mistaken for another
Cognition result.

Mission Control remains orchestration / diagnostic presentation.

It does not become Cognition.

---

# VOICE-00B1 Reconnaissance Evidence

Disposable Ollama shadow probes established:

Short operational communication:

    wall clock:
        0.269 s

    generation:
        63.8 tokens/sec

Fact-dense BSR-08 communication:

    wall clock:
        1.456 s

    generation:
        55.5 tokens/sec

The fact-dense disposable probe also exposed an important validation lesson.

Qwen changed literal:

    5

to:

    five

while preserving the apparent meaning.

Therefore:

**literal numeric-token equality is not a general semantic-equivalence test.**

Do not build a naive lexical validator and pretend it proves semantic
preservation.

The prompt was subsequently tightened to preserve digit sequences verbatim.

---

# VOICE-00B1 Integrated Live Acceptance

Normal model-available path:

Authoritative Cognition:

    Praea Euq UC-J b0 A 1 looks like the strongest hit on the evidence I have
    with 5 known biological signals, but the value side of the comparison is
    still incomplete. Praea Euq BD-J b0 1 does have a higher-value known
    species possibility than the leader among the catalogue matches I
    currently know, but that partial evidence does not overturn the
    comparison.

Observed model candidate:

    Praea Euq UC-J b0 A 1 appears to be the strongest candidate based on the
    evidence I have, with 5 known biological signals. However, the value-based
    comparison remains incomplete. Praea Euq BD-J b0 1 does present a
    higher-value known species possibility compared to the leading catalogue
    match I currently know, but this partial evidence does not override the
    existing comparison.

Integrated shadow latency:

    4.319 s

Observed candidate preserved in this test:

- exact system identities;
- literal `5`;
- incomplete-value caveat;
- higher-value possibility as possibility;
- original best-hit ranking;
- non-overturning partial evidence.

No model text reached the Commander.

This was accepted as the VOICE-00B1 success-path live test.

---

# VOICE-00B1 Failure Containment Acceptance

Ollama was deliberately stopped.

The same established BSR-08 Commander request was submitted.

Cognition still produced the authoritative deterministic Communication.

Observed model diagnostic:

    #1 | 2.124s | shadow provider failed:
    No connection could be made because the target machine actively refused it
    (127.0.0.1:11434)
    | deterministic Communication preserved.

Therefore live failure containment is proven:

    model available
        ->
    candidate shadow wording
        ->
    ARGUS truth unchanged

    model unavailable
        ->
    provider failure contained
        ->
    deterministic ARGUS Communication survives

Model availability is not ARGUS availability.

---

# Current Local Model Baseline

Current local runner:

**Ollama**

Current model:

**Qwen3 8B**

Hardware baseline:

- Ryzen 7 5800X3D;
- approximately 32 GB RAM;
- RTX 3060 12 GB.

Earlier coexistence testing with Elite + ARGUS showed no perceptible gameplay
impact reported by the Commander.

Qwen3 8B remains the accepted balanced development baseline.

Do not model-shop upward without demonstrated Commander-facing gain.

The integrated 4.319-second shadow result is acceptable for observation.

It is NOT evidence that Commander-facing natural rendering should simply block
the response for approximately four seconds.

Latency remains part of the next design gate.

---

# What VOICE-00B1 Does NOT Prove

VOICE-00B1 does not prove:

- general semantic equivalence between arbitrary model wording and ARGUS truth;
- safe Commander-facing model rendering;
- broad natural Commander-language interpretation;
- model-owned conversation;
- model-owned memory;
- model-owned personality;
- a generic model API for Cognition;
- final natural TTS;
- final ARGUS vocal identity.

A fluent candidate is not automatically a safe candidate.

The current Commander-facing answer remains deterministic.

---

# Current Speech Output State

Existing provider-neutral output boundary:

`ISpeechOutput`

Existing development provider:

`WindowsSpeechOutput`

Do not create a duplicate `ITextToSpeech` merely for symmetry.

VOICE-00B1 does not change TTS ownership.

Autonomous established communication may already use Development Voice.

Commander-request natural-model wording is not yet routed to speech.

TTS remains Presentation machinery.

It does not own Communication.

---

# Not Yet Implemented

The following are not current completed ARGUS capability:

- Commander-facing model-rendered responses;
- a proven semantic-preservation acceptance gate;
- broad model-assisted Commander-language Understanding;
- global keyboard/controller PTT;
- wake word;
- always-listening mode;
- elaborate VAD;
- interruption / barge-in;
- final ARGUS vocal identity;
- final natural TTS;
- generic model-owned conversation Memory;
- provider-owned ARGUS personality;
- NavRoute integration;
- automatic Galaxy Map control.

Do not report shadow model output as Commander-facing natural Expression.

---

# Exact Next Engineering Action

Continue with:

**VOICE-00B2 - Commander-Facing Natural Expression Gate**

Status:

**RECONNAISSANCE / EVIDENCE NEXT — NO COMMANDER-FACING MODEL AUTHORITY YET**

Do not begin by routing MODEL output to the Commander.

First use the proven shadow seam to characterize semantic-preservation behaviour
across representative existing deterministic ARGUS communications.

The initial evidence set should include, where existing deterministic capability
provides them:

- exact names / identities;
- numeric facts;
- uncertainty and incomplete evidence;
- ties and genuine tradeoffs;
- refusals / bounded inability;
- clarification wording;
- safety / concise high-priority communication;
- ordinary informational answers;
- legitimate silence.

Determine:

1. what failure modes Qwen actually produces;
2. which preservation requirements can be checked deterministically;
3. whether structured semantic constraints are genuinely required;
4. what the smallest acceptance / fallback contract is;
5. what latency behaviour is acceptable for Commander-facing rendering.

Do not invent a universal semantic-equivalence framework merely because one
sounds architecturally attractive.

Apply the Gain Test.

Before adding new commodity provider plumbing:

    SEARCH THE WAREHOUSE

But do not import foreign cognition to solve an ARGUS semantic problem.

The next implementation decision should be earned from the shadow evidence.

Until then:

    COGNITION
        ->
    Commander-facing deterministic Communication

and separately:

    COGNITION
        ->
    MODEL shadow candidate

---

# Input Language Flexibility

Input-language flexibility remains a separate future Understanding capability.

Long-term desired conceptual flow:

    natural Commander language
        ->
    bounded semantic candidate(s)
        ->
    ARGUS-owned factual / contextual resolution
        ->
    deterministic semantic consequence

A model may eventually assist:

    What does the Commander probably mean?

It must not independently answer:

    What Elite facts are true?
    Which target is authoritative?
    What authority exists?
    What consequential action should occur?

A competent clarification is successful cognition.

It is not a parser failure.

Do not combine this input-language work into VOICE-00B2.

---

# Deferred Voice Complexity

Do not automatically build:

- wake word;
- always-listening;
- elaborate VAD;
- barge-in;
- provider discovery frameworks;
- giant model configuration systems;
- provider-owned memory;
- provider-owned personality;
- generic assistant tools.

Possible later work includes:

- configurable game-focused PTT;
- VAD;
- interruption;
- improved speech lifecycle;
- streaming model Expression;
- improved / streaming TTS;
- Eye Listening / Speaking lifecycle integration.

Each must pass the Gain Test.

---

# Navigation Direction

BSR-09 Dense Exploration Route Strategy remains:

**DEFERRED - INSUFFICIENT PRESENT GAIN**

Do not automatically implement NavRoute.

Do not automatically introduce an external stellar provider.

Current preferred destination handoff remains:

    ARGUS resolves final known system
        ->
    Presentation copies system name once
        ->
    Commander plots it manually in Elite

ARGUS currently has no legitimate authority/mechanism to automate Galaxy Map
input or fly the ship.

---

# Verification Boundary

At the sealed VOICE-00B1 implementation checkpoint:

- complete Windows solution: GREEN / GIG;
- complete Core regression: GREEN / GIG;
- `git diff --check`: CLEAN;
- local/origin: WELDED;
- tracked tree: CLEAN;
- staged tree: CLEAN;
- exactly four intentional Commander evidence files: UNTRACKED;
- VOICE-00B1 model-available live path: PASSED;
- VOICE-00B1 model-unavailable containment path: PASSED.

The continuity reconciliation following that checkpoint must rerun build/test
before it is sealed.

---

# Relevant Tooling Lessons

PowerShell glue failures are not ARGUS production failures.

Preserve these known rules:

1. If `.Count` matters after a pipeline, materialize the ENTIRE pipeline:

       $items = @(
           command |
               Where-Object { ... }
       )

2. Avoid variable/colon interpolation such as:

       "$relative:$value"

   Use explicit formatting or `${relative}`.

3. Do not rerun a mutation script after a late failure without first inspecting
   current repository state.

4. Preserve file encoding and newline style.

5. Run:

       git diff --check

   before accepting a checkpoint.

6. Never use:

       git add .

   for ARGUS continuity or capability work.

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

    model fluency
        !=
    semantic validation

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

Read:

1. `README.md`
2. `ARGUS.md`
3. `Architecture.md`
4. `Roadmap.md`
5. `SESSION_STATE.md`
6. `TODO.md`
7. `GIT_WORKFLOW.md`

Then inspect repository truth.

Do not reconstruct current state from old chat history.

Do not silently reconcile conflicts.

The next coding task is NOT:

`make Qwen's answer visible`

It is:

**earn the semantic-preservation and latency gate that would make
Commander-facing natural Expression trustworthy.**

Until that gate is proven, deterministic ARGUS Communication remains the
Commander-facing answer.
