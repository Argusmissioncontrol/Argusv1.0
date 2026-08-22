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

`d6e5241103f106abbc86a5ef98f03056e0236fb4`

`feat: enforce fail-closed natural expression gate`

That implementation checkpoint was pushed and local/origin were verified
welded.

The preceding VOICE-00B2 foundation checkpoint is:

`3bdc2cd713a79390a553ab2c273135646ccda051`

`feat: add fail-closed expression eligibility`

The preceding continuity checkpoint is:

`5625d24e6e42b9b451dba9a6b0855aa5fa2bf501`

`docs: hand over VOICE-00B1 live acceptance`

The documentation-only continuity commit containing this file follows the
VOICE-00B2D implementation checkpoint.

Its final Git hash cannot truthfully be embedded inside itself.

At resume verify:

    git status --short
    git branch --show-current
    git log -6 --oneline --decorate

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

Stage explicitly reviewed files only.

---

# Current Development Direction

The current engineering arc remains:

**VOICE-00 - Live Conversation Harness**

VOICE-00A established real local Commander speech input.

VOICE-00B established a bounded local-model Expression seam and then tested
whether post-hoc generative rewriting of finished authoritative Communication
could safely improve the Commander experience.

VOICE-00B2 evidence did not earn that Commander-facing rendering path.

The active direction now moves from output paraphrasing back toward the earlier
cognitive responsibility:

**Understanding.**

The next bounded slice is:

**VOICE-00C - Bounded Commander-Language Understanding**

This is consistent with the established ARGUS flow:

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
    Expression
        ->
    Presentation / Voice

Voice remains an interface to the existing brain.

It is not a second assistant.

Brain first.

Model last.

---

# Current Continuity Constraints

The enduring natural-language, Warehouse-first, Gain Test, truth, authority and
Brain-first laws remain owned by the canonical continuity package and specialist
documents.

This volatile document records their relevance to the current checkpoint.

It does not become a second canonical owner.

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

Proven input flow:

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

Implemented provider boundary:

`INaturalExpressionProvider`

Current adapter:

    Ollama
        ->
    qwen3:8b
        ->
    think: false

VOICE-00B1 proved:

- authoritative deterministic Communication reaches the Commander first;
- a copy can be observed asynchronously by downstream model machinery;
- model failure is contained;
- model output does not own State, Knowledge, Memory, Judgement, authority or
  the semantic answer.

The B1 candidate remained diagnostic only.

B1 model-available live acceptance passed.

B1 model-unavailable failure containment passed.

The integrated B1 shadow latency observed on the BSR-08 answer was:

    4.319 s

That latency was never accepted as a synchronous Commander-facing wait.

---

# VOICE-00B2 - Fail-Closed Natural Expression Gate

Status:

**COMPLETED AS SAFETY / RESEARCH GATE**
**LIVE ACCEPTED**
**COMMANDER-FACING GENERATIVE RENDERING NOT EARNED**

VOICE-00B2 deliberately did not route Qwen output to the Commander.

It tested whether the existing downstream model seam could earn that authority.

It did not.

## B2A - Core-Owned Eligibility

Checkpoint:

`3bdc2cd713a79390a553ab2c273135646ccda051`

`feat: add fail-closed expression eligibility`

Core now exposes:

`CommunicationExpressionEligibility`

with:

    DeterministicOnly = 0

    CandidateForNaturalVariation = 1

Existing and unclassified Communication fails closed to:

`DeterministicOnly`

No current production Cognition path opts into:

`CandidateForNaturalVariation`

Eligibility is an ARGUS-owned semantic constraint.

It does not select a model.

It does not validate a candidate.

It does not make model text authoritative.

---

## B2 Semantic-Preservation Reconnaissance

Representative deterministic Communication was tested across:

- urgent safety;
- compound safety;
- factual progress;
- bounded refusal;
- Memory confirmation;
- provisional ranking with incomplete evidence;
- ties;
- tradeoffs;
- Knowledge conflict;
- caution.

Observed drift included:

    "One sample remaining."
        ->
    "One sample is still available."

The rewritten sentence changed progress meaning into availability meaning.

Observed Memory-action drift included:

    "I've pinned Selected Body."
        ->
    "I have locked onto the Selected Body."

That wording suggested an in-game target/lock consequence ARGUS had not
performed.

Observed BSR wording changed:

    known
        ->
    confirmed

which strengthened certainty.

Mechanical digit and exact-anchor checks therefore do not prove semantic
equivalence.

They can accept harmful meaning drift and reject harmless surface variation.

The model also did not reliably self-select `[FALLBACK]` when meaning was at
risk.

A fluent candidate is not a preservation proof.

---

## B2B - Biological Survey Naturalisation Probe

The first low-risk candidate family was autonomous Biological Survey closing
commentary.

Established meanings:

`BiologicalSurveyOnlyNoteworthyHit`

and:

`BiologicalSurveyMultipleNoteworthyBodies`

The structured `AutonomousAttentionReason` survives to deterministic
`AutonomousJudgementExpression`.

No prose parsing is required to know the established meaning.

Qwen nevertheless produced wording including:

    biological peak

and:

    widespread biological presence

The latter broadened the established meaning toward spatial/distribution
breadth not established by ARGUS Cognition.

The deterministic originals were already faster, clearer and safer.

Result:

**FREE-FORM BIOLOGICAL SURVEY NATURALISATION REJECTED**

Reason:

semantic preservation failed and the Gain Test failed.

---

## B2C - Protected-Span Probe

The established BSR-08 best-hit answer was tested with eight verbatim protected
semantic spans.

All five final probe runs mechanically preserved the protected spans.

The resulting candidates essentially reproduced the authoritative sentence,
including the protected-span markers, with no meaningful expressive gain.

Observed latency was approximately:

    1.5 - 1.7 s

Result:

**PROTECTED-SPAN POST-HOC REWRITING REJECTED**

Reason:

the protection consumed so much of the sentence that generative rewriting
provided no meaningful Commander-facing benefit.

The combined B2 evidence is:

    protection too loose
        ->
    natural variation
        ->
    semantic drift

    protection sufficiently tight
        ->
    semantic safety improves
        ->
    expressive gain collapses

Do not respond by inventing:

- a universal semantic-equivalence framework;
- a second LLM judging the first LLM;
- increasingly elaborate prompt-only safety;
- prose parsing that tries to reconstruct ARGUS Cognition after Expression.

---

## B2D - Eligibility Enforcement

Checkpoint:

`d6e5241103f106abbc86a5ef98f03056e0236fb4`

`feat: enforce fail-closed natural expression gate`

Mission Control now enforces Core-owned Expression eligibility before provider
acquisition.

Current Commander-request flow:

    existing Commander input
        ->
    existing ARGUS Cognition
        ->
    authoritative deterministic CognitivePipelineResult.Communication
        ->
    Commander receives deterministic Communication
        ->
    inspect Core-owned ExpressionEligibility

For:

`DeterministicOnly`

the flow is:

    COGN diagnostic
        ->
    MODEL skipped diagnostic
        ->
    return

The language-model provider is not acquired or invoked.

For:

`CandidateForNaturalVariation`

the existing provider path remains available for a future deliberately earned
case.

Current production opt-ins:

**ZERO**

---

# VOICE-00B2 Live Acceptance

B2D was live tested with Ollama deliberately unavailable.

The established BSR-08 best-hit request still produced the authoritative
deterministic answer.

Observed diagnostics included:

    COGN #1
        Expression=DeterministicOnly
        authoritative BSR-08 Communication

    MODEL #1
        skipped
        Expression=DeterministicOnly
        deterministic Communication preserved

There was no:

- connection-refused provider failure;
- model timeout;
- generated candidate;
- model latency wait.

This proves:

    DeterministicOnly
        ->
    provider not consulted

The model is now bypassed by policy, not merely failure-contained afterward.

---

# Current Expression Conclusion

Generic post-hoc rewriting of finished authoritative ARGUS prose has NOT earned
Commander-facing use.

This is not a claim that generative Expression is impossible forever.

It means the currently tested architecture:

    finished authoritative sentence
        ->
    general-purpose model
        ->
    rewritten sentence

does not provide sufficient gain while preserving ARGUS-owned meaning.

Future model-assisted Expression should only be reconsidered when a concrete
communication family exposes richer ARGUS-owned meaning and a bounded acceptance
contract provides clear Commander-facing gain.

Do not continue prompt tuning merely to force an opt-in.

Qwen3 8B / Ollama remain useful development/research machinery.

They do not currently participate in production deterministic Communications.

---

# Current Speech Output State

Existing provider-neutral output boundary:

`ISpeechOutput`

Existing development provider:

`WindowsSpeechOutput`

Do not create a duplicate `ITextToSpeech` merely for symmetry.

TTS remains Presentation machinery.

It does not own Communication.

VOICE-00B2 does not establish final natural TTS or final ARGUS vocal identity.

---

# Not Yet Implemented

The following are not current completed ARGUS capability:

- Commander-facing model-rendered responses;
- a general semantic-preservation validator;
- broad natural Commander-language Understanding;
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

---

# Exact Next Engineering Action

Continue with:

**VOICE-00C - Bounded Commander-Language Understanding**

Status:

**RECONNAISSANCE NEXT / NO NEW MODEL AUTHORITY**

Commander gain being pursued:

The Commander should be able to express an already-supported ARGUS semantic
request in more natural language without turning phrasing flexibility into
factual flexibility.

Do NOT begin by routing raw Commander language to Qwen for an answer.

First perform read-only repository reconnaissance of the current Commander
language / semantic interpretation seams and their regression tests.

Establish:

1. which current interpreters own Commander-request meaning;
2. which semantic capabilities rely on narrow phrase recognition;
3. which accepted phrase variants already exist;
4. where ambiguity currently fails closed or clarifies;
5. which ONE existing semantic request family has the strongest Commander-facing
   gain from broader natural phrasing;
6. whether deterministic interpretation can broaden that family cleanly before
   any model assistance is considered.

The target conceptual flow remains:

    natural Commander wording
        ->
    bounded semantic candidate
        ->
    ARGUS-owned factual / contextual resolution
        ->
    deterministic semantic consequence

A future specialised model may assist:

    What bounded meaning did the Commander probably express?

It must not independently answer:

    What Elite facts are true?
    Which target is authoritative?
    What authority exists?
    What consequential action should occur?
    What ARGUS should finally say?

Ambiguous consequential meaning must clarify or fail closed.

Flexible language does not mean flexible truth.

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
- final natural TTS;
- Eye Listening / Speaking lifecycle integration;
- reconsidered generative Expression if richer semantic handoff later earns it.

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

At the sealed VOICE-00B2D implementation checkpoint:

- implementation HEAD:
  `d6e5241103f106abbc86a5ef98f03056e0236fb4`;
- complete Windows solution: GREEN / GIG;
- complete Core regression: GREEN / GIG;
- `git diff --check`: CLEAN;
- local/origin: WELDED;
- tracked tree: CLEAN;
- staged tree: CLEAN;
- exactly four intentional Commander evidence files: UNTRACKED;
- production natural-variation opt-ins: ZERO;
- Commander-facing model output: NONE;
- B2D Ollama-off live acceptance: PASSED;
- `DeterministicOnly` provider bypass: LIVE PROVEN.

The continuity reconciliation following that checkpoint must rerun build/test
before it is sealed.

---

# Relevant Tooling Lessons

PowerShell glue failures are not ARGUS production failures.

Preserve these rules:

1. If `.Count` matters after a pipeline, materialize the ENTIRE pipeline.

2. Do not mistake a symbol mentioned in a comment for an actual production
   assignment.

3. Do not use multiline string matching without accounting for file newline
   style.

4. Do not use an old diagnostic phrase as proof that a new control-flow gate
   exists.

5. When a mutation depends on an exact code seam, inspect that seam directly
   before replacement.

6. Do not rerun a mutation script after a late failure without first inspecting
   repository state.

7. Preserve file encoding and newline style.

8. Run:

       git diff --check

   before accepting a checkpoint.

9. Never use:

       git add .

   for ARGUS continuity or capability work.

Moses is not an architectural dependency.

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

    Expression eligibility
        !=
    semantic validation

    model wording
        !=
    game truth

    model availability
        !=
    ARGUS availability

    model fluency
        !=
    semantic preservation

    protected tokens
        !=
    protected meaning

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

Do not reconstruct current state from chat archaeology.

Do not silently reconcile conflicts.

The next coding task is NOT:

`make Qwen speak for ARGUS`

and it is NOT:

`build a smarter paraphrase validator`

It is:

**reconnoitre the existing Commander-language Understanding seams and earn one
bounded natural-language interpretation improvement.**

Start with repository evidence and existing tests.

Do not select the first semantic family by assumption.

No new model authority is implied.

Deterministic ARGUS-owned semantic consequences remain mandatory.
