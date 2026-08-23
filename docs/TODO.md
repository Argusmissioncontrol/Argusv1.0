# ARGUS Engineering Backlog

---

## Document Purpose

This document tracks accepted actionable engineering work.

It owns:

- active work;
- accepted ordering;
- intentional deferrals;
- reasons for deferral;
- conditions for reconsideration.

Completed historical implementation does not remain in the active backlog.

Implementation truth belongs in `SESSION_STATE.md`.

Strategic direction belongs in `Roadmap.md`.

---

# CURRENT ENGINEERING ORDER

Current sealed documentation checkpoint entering this final handover:

`6d3c83b3bf8513c461b4304d1bd154872ecb6783`

`docs: define normal conversation boundaries`

Latest sealed production implementation checkpoint:

`73dce0aafcd295e928f6fe3dcc2dd9ffe75d9bd2`

`feat: preserve approved expression envelope`

Current working branch:

`feature/voice-00-live-conversation-harness`

Current active research / engineering direction:

**EXPRESSION-01 - Structured Natural Expression Context Transfer**

Status:

**STRUCTURED EXPRESSION RESEARCH VALIDATED / NORMAL CONVERSATION + KNOWLEDGE BOUNDARY RECON NEXT / COMMANDER-FACING GENERATIVE VOICE NOT YET EARNED**

Completed / accepted findings:

- generic post-hoc rewriting of finished authoritative prose remains rejected;
- structured ARGUS-owned Expression context transferred across Exobiology,
  thermal cognition, Guardian pressure and autonomous exploration;
- BehaviourMode can modulate one persistent personality without becoming a
  sub-personality;
- ARGUS-owned semantic continuity can support natural FSS -> DSS continuation
  without giving Qwen Memory ownership;
- broad creative conversation can remain natural under stable Identity / World
  framing;
- generic-assistant task capability must remain behind ARGUS-owned
  Understanding / Judgement;
- broad conversation is allowed and must not be confused with generic task
  service;
- model pretrained knowledge is not ARGUS Knowledge;
- factual and explanatory answers must be resolved from ARGUS-owned State,
  Knowledge, Memory or approved providers before generative Expression;
- character fidelity can make unsupported factual answers more convincing and
  therefore increases rather than decreases the need for Brain-first grounding;
- repeated verbatim model output must not become default conversation Memory or
  prompt history because it can create self-reinforcing linguistic attractors;
- raw Commander wording may be useful downstream language context only if
  ARGUS-owned resolved meaning / authority remain dominant;
- minor non-consequential stochastic wording artifacts remain acceptable;
- semantic corruption, epistemic promotion, invented consequential facts,
  invented authority and generic-assistant escape remain failures.

FM-008 clarification:

The intended boundary is not:

    non-Elite topic
        ->
    refuse

It is:

    broad conversation
        !=
    generic task service

A generic task should be deflected naturally when ARGUS has not earned or
authorised that capability.

A contextual explanation such as "it's for my birthday" may be acknowledged but
does not by itself unlock the underlying generic task.

Protected WIP:

Four Mission Control provider / shadow-observation files remain intentionally
modified and uncommitted.

Do not reset them.

Do not seal their current exact-plus-approved-sentence contract merely because
the research architecture succeeded.

External WIP recovery patch:

`C:\Users\any4t\ARGUS_EXPRESSION_WIP_73dce.patch`

Known non-blocking test warnings:

Three existing `CS8604` nullable-analysis warnings remain in:

- `FumerolaExtremusOccurrenceRulesTests.cs`
- `ReceptaDeltahedronixOccurrenceRulesTests.cs`
- `ConchaLabiataOccurrenceRulesTests.cs`

Do not mix those unrelated warnings into the active Expression / conversation
slice.

Exact next action:

**EXPRESSION-01A - Production Conversation / Knowledge / Expression Contract Recon**

Perform read-only inspection before code mutation.

The recon now owns two connected questions:

1. What is the smallest Core-owned structured Expression handoff that preserves
   validated semantic, epistemic, BehaviourMode and conversational-authority
   inputs?

2. What existing Understanding / Knowledge / Judgement machinery can establish
   a safe normal-conversation decision before that handoff?

The recon must specifically inspect:

- typed Commander input;
- Whisper input convergence;
- deterministic Commander interpretation;
- unsupported / unmatched input handling;
- factual information / Knowledge resolution;
- current `CognitivePipelineResult`;
- `ResolvedInformation`;
- `ApprovedConversationalCommunication`;
- Expression eligibility;
- Judgement / BehaviourMode;
- Mission Control conversation history;
- the protected Qwen provider WIP;
- development speech output.

Do not create a `NormalMode`.

Do not create task-category enums merely because research used temporary
labels.

Do not create a generic RAG service or specialist-context provider by
assumption.

Do not continue into broad Voice features yet.

## Warehouse-First Recon Requirement

Warehouse inspection is part of EXPRESSION-01A.

Before new peripheral plumbing is designed:

    inspect current ARGUS
        ->
    inspect `SCAVENGER_RESEARCH.md`
        ->
    search Commander Warehouse
        ->
    inspect COVAS:NEXT where relevant
        ->
    adapt solved plumbing
        ->
    design only genuine remaining gaps

Priority COVAS:NEXT Voice topics:

- provider abstraction;
- asynchronous speech queues;
- speech lifecycle;
- interruption / barge-in;
- VAD;
- microphone interaction modes;
- audio-device recovery;
- Elite-aware speech-recognition context.

Search other Warehouse repositories where relevant.

Do not import foreign cognition, prompting ownership, event-importance logic
or application-specific conversation Memory ownership.

Preserve existing ARGUS boundaries including:

- `ISpeechToText`;
- `ISpeechOutput`.

Do not create duplicate interfaces merely to mirror foreign projects.

Warehouse saves peripheral engineering effort.

ARGUS owns the mind.

---
Voice status:

- microphone / PTT / Whisper -> existing Cognition: IMPLEMENTED / LIVE ACCEPTED;
- development speech output: PRESENT;
- terminal Qwen adversarial harness: DEVELOPER RESEARCH ONLY;
- microphone -> Brain -> structured Qwen -> spoken ARGUS: NOT YET IMPLEMENTED /
  NOT YET LIVE ACCEPTED;
- VAD / wake word / barge-in / final natural TTS / final vocal identity:
  DELIBERATELY LATER.

The current strategic choice is to remain on the active route while moving
upstream into the Understanding / Knowledge / Judgement gap exposed by Voice.

This matches the Roadmap ordering:

    Understanding / Context
        ->
    Judgement
        ->
    Conversation / Voice

After the smallest safe bridge is implemented and regression-proven, perform
one bounded real microphone -> Brain -> Qwen -> development-TTS acceptance
slice.

Then reconsider whether the next gain is deeper Cognition or broader Voice.

## VOICE-00A - Local Commander Speech Input

Status:

**COMPLETED / LIVE ACCEPTED / SEALED**

Implemented and proven:

- provider-neutral `ISpeechToText`;
- local Whisper.net provider;
- Whisper `base.en`;
- CPU / 6-thread accepted baseline;
- WASAPI default-microphone acquisition;
- 16 kHz / 16-bit / mono push-to-talk capture;
- on-screen PTT;
- recognised Commander speech enters the SAME existing Commander Cognition path
  as typed input;
- no parallel Voice brain;
- no generative-model ownership of Commander interpretation.

Key checkpoints:

`b1478035a2fec5816200be0c1e001764497e5698`

`feat: add local speech-to-text boundary`

`308a72f`

`feat: add push-to-talk microphone capture`

`85901744db4650e6bc17046e346790d43123436d`

`feat: wire local speech input into commander cognition`

Live microphone acceptance passed against the established BSR-08 best-hit
semantic path.

Current PTT remains an on-screen hold control.

Global/game-focused PTT is not implemented.

---

## VOICE-00B1 - Shadow Natural Expression

Status:

**COMPLETED / LIVE ACCEPTED / SEALED**

Implementation checkpoint:

`6cc8972c4ccf6cc94e87f214ce206efc4fc121c9`

`feat: add shadow natural expression provider`

Implemented boundary:

    authoritative CognitivePipelineResult.Communication
        ->
    deterministic Commander-facing response
        +
    optional downstream INaturalExpressionProvider observation

Provider implementation:

    OllamaNaturalExpressionProvider
        ->
    local qwen3:8b
        ->
    think: false

B1 proved the provider can be downstream and failure-contained.

The model candidate did not become Commander-facing.

B1 integrated shadow latency on the established BSR-08 answer was:

    4.319 s

Model unavailability did not erase or alter authoritative Communication.

---

## VOICE-00B2 - Fail-Closed Natural Expression Gate

Status:

**COMPLETED AS SAFETY / RESEARCH GATE**
**LIVE ACCEPTED**
**COMMANDER-FACING GENERATIVE RENDERING NOT EARNED**

Commander gain actually delivered:

ARGUS now has an explicit Core-owned rule that prevents unearned
Communications from reaching the language-model provider at all.

### B2A - Fail-closed eligibility

Checkpoint:

`3bdc2cd713a79390a553ab2c273135646ccda051`

`feat: add fail-closed expression eligibility`

Core contract:

    DeterministicOnly = 0

    CandidateForNaturalVariation = 1

Existing and unclassified Communication defaults:

`DeterministicOnly`

Current production natural-variation opt-ins:

**ZERO**

### B2 semantic reconnaissance

Representative Communication testing exposed semantic drift that mechanical
token checks cannot safely detect.

Examples included:

    One sample remaining.
        ->
    One sample is still available.

and:

    I've pinned Selected Body.
        ->
    I have locked onto the Selected Body.

The first changes progress meaning.

The second implies an in-game targeting consequence that ARGUS did not perform.

BSR evidence also showed certainty strengthening:

    known
        ->
    confirmed

Therefore:

- literal digits are not a semantic validator;
- exact anchors are not a semantic validator;
- fluent paraphrase is not proof of semantic preservation;
- model self-fallback is not a trustworthy acceptance gate.

### B2B - Biological Survey candidate

The structured Biological Survey closing meanings were tested as a low-risk
naturalisation candidate.

Observed wording included:

    biological peak

and:

    widespread biological presence

The latter broadened the established meaning beyond ARGUS Cognition.

The deterministic originals were already clearer, faster and safer.

Result:

**REJECTED BY SEMANTIC PRESERVATION + GAIN TEST**

### B2C - Protected-span candidate

The BSR-08 best-hit Communication was tested with eight exact protected semantic
spans.

Five final runs preserved all spans mechanically.

The candidates essentially reproduced the authoritative sentence with no
meaningful expressive gain.

Observed latency:

    approximately 1.5 - 1.7 s

Result:

**REJECTED BY GAIN TEST**

Current evidence brackets the post-hoc prose problem:

    loose rewriting
        ->
    expressive variation
        ->
    semantic drift

    strict protection
        ->
    stronger mechanical preservation
        ->
    little or no expressive gain

Do not answer this result by building a universal semantic-equivalence
framework or a second model that judges the first model.

### B2D - Provider bypass enforcement

Checkpoint:

`d6e5241103f106abbc86a5ef98f03056e0236fb4`

`feat: enforce fail-closed natural expression gate`

Current behaviour:

    DeterministicOnly
        ->
    COGN diagnostic
        ->
    MODEL skipped
        ->
    provider not acquired
        ->
    provider not invoked

Live acceptance passed with Ollama deliberately unavailable.

The established BSR-08 deterministic answer remained correct.

No provider connection failure occurred because no provider call was attempted.

Preserve:

    eligibility
        !=
    validation

    model availability
        !=
    ARGUS availability

    finished authoritative prose
        !=
    ideal generative-model input contract

### Reconsideration condition

Do not continue post-hoc prompt tuning as active engineering work.

Reconsider Commander-facing generative Expression only when a concrete
communication family provides:

- richer ARGUS-owned structured meaning before final prose;
- a bounded deterministic preservation contract;
- clear Commander-facing expressive gain;
- acceptable latency;
- unconditional deterministic fallback.

Until then:

**Commander-facing deterministic Communication remains the accepted product
path.**

---

## VOICE-00C - Bounded Commander-Language Understanding

Status:

**ACTIVE / COMPLETED THROUGH C4 / C5 NEXT**

Commander gain:

The Commander can increasingly express already-supported semantic requests in
natural spoken language without broadening ARGUS truth, authority or
consequence.

Current implementation remains deterministic.

No VOICE-00C slice currently uses a generative model for Commander-language
interpretation.

### VOICE-00C1 - Best-Hit Language Variation

Status:

**COMPLETED / LIVE ACCEPTED / SEALED**

Checkpoint:

`5e9d5b1c27b7926165323b9347d4f41881238922`

`feat: broaden biological sweep best-hit language`

Established target:

`InformationSubject.BiologicalSweepBestHit`

Accepted bounded language now includes:

- `Which one looks like the best hit?`
- `Which looks like the best hit?`
- `Which one looks most promising?`

Live microphone acceptance passed using:

`Which one looks most promising?`

The existing BSR-08 deterministic answer remained authoritative.

No model participated.

### VOICE-00C2 - Most-Biosignals Language Variation

Status:

**COMPLETED / LIVE ACCEPTED / SEALED**

Checkpoint:

`9cb0c1fee6a75af5257a61fd3427645abea975a7`

`feat: broaden biological sweep most-signals language`

Established target:

`InformationSubject.BiologicalSweepMostSignals`

Accepted biological-specific variants include:

- `Which one had the most biosignals?`
- `Which had the most biosignals?`
- `Which one had the most bio signals?`

Live Voice evidence emitted:

`which had the most biosignals.`

ARGUS correctly returned the existing BSR-03 result.

Explicit retained negative boundary:

`Which one had the most signals?`

remains:

`Unknown`

Reason:

`signals` without biological qualification is not specific enough.

C2 therefore proves:

    broader language
        !=
    broader meaning

### VOICE-00C3 - Local Request Surface Normalization

Status:

**COMPLETED / LIVE-HOST ACCEPTED / SEALED**

Checkpoint:

`6b5166e9e96eef6c971901b88733785d1f492504`

`feat: normalize commander request sentence punctuation`

Repeated C1/C2 and live Whisper evidence earned one local normalization rule in:

`CommanderRequestInterpreter`

Current rule:

    trim outer whitespace
        ->
    lowercase
        ->
    remove at most ONE terminal '?' or '.'
        ->
    exact semantic matching

Internal punctuation is preserved.

C3 deliberately does not:

- normalize `!`;
- normalize repeated punctuation;
- tokenize;
- fuzzy-match;
- introduce an NLP framework;
- use a model;
- affect `IntentInterpreter`;
- affect `CommanderObjectiveInterpreter`;
- affect `BiologicalSweepDirectiveInterpreter`.

Typed live-host acceptance:

`How many samples left.`

correctly reached:

`InformationSubject.ExobiologySampleProgress`

and returned:

`Information unavailable.`

rather than:

`I don't understand that yet.`

That proves the request was understood while the requested current fact was
unavailable.

Do not continue punctuation work without new evidence.

### VOICE-00C4 - Closest Biological Candidate Language

Status:

**COMPLETED / LIVE ACCEPTED / SEALED**

Checkpoint:

`215b3b001519f8f3635fdb465b77758bf5332226`

`feat: broaden biological sweep closest-candidate language`

Established semantic target:

`InformationSubject.BiologicalSweepClosestCandidate`

Accepted bounded surfaces:

- `Which bio is closest to us?`
- `Which bio is nearest to us?`

Live microphone acceptance preserved the new word:

`Which bio is nearest to us?`

ARGUS correctly routed it through the existing BSR-04 factual comparison.

The live result preserved:

- tied retained Sweep candidates;
- current-system truth;
- system-distance semantics;
- deterministic Expression;
- model-provider bypass.

Explicit boundaries remain Unknown when wording changes the biological scope,
referent, distance metric or spatial scale.

### VOICE-00C5 - Unsold Exobiology Base-Value Language

Status:

**COMPLETED / SEALED**

Checkpoint:

`2d1262fedb6812676b5338538ee11e4104326e1c`

The bounded Commander surface:

`What's our exobiology worth before bonuses?`

now resolves to the established completed-unsold-exobiology catalogue base-value meaning.

Preserved boundaries include:

- completed unsold holdings only;
- catalogue base value before bonuses;
- known-empty remains known empty;
- incomplete catalogue truth remains unavailable rather than estimated.

Later sealed work preserved the structured `InformationResolution`, added deterministic bounded conversational precision for the supported value family, and preserved an approved Core-owned Expression envelope.

Those later checkpoints are recorded in `SESSION_STATE.md`.

C5 is no longer active Understanding work.
---
## VOICE-00 Later Work

Not automatically part of VOICE-00C:

- global/controller PTT;
- VAD;
- wake word;
- always-listening;
- interruption / barge-in;
- final natural TTS;
- final vocal identity;
- broader bounded Commander-language model assistance;
- reconsidered generative Expression;
- model-owned conversation memory.

Each must earn implementation through Commander-facing gain.

---
## BSR-09 - Dense Exploration Route Strategy

Status:

**DEFERRED - INSUFFICIENT PRESENT GAIN**

Reason:

Elite already owns ordinary route plotting and ARGUS currently lacks a
legitimate execution mechanism for Galaxy Map control.

The more useful current product path is:

    ARGUS resolves useful final destination
        ->
    Presentation copies final system name once
        ->
    Commander plots it manually in Elite

Reconsider BSR-09 only when a concrete Commander-facing gain is stronger than
what Elite already supplies or new legitimate evidence/provider capability
materially changes the problem.

Do not automatically implement NavRoute.

Do not automatically add an external stellar route provider.

---

## Priority 0 - Operation BIOLOGICAL SWEEP / DESTINATION ASSISTANCE

Status:

**ACCEPTED ENGINEERING ARC / IMPLEMENTED THROUGH BSR-07E1 / PRODUCT FLOW PIVOTED**

The Biological Sweep arc now supports retained biological candidates,
comparison by known signal count and distance, historical travel knowledge,
bounded known-route guidance foundations and semantic waypoint resolution.

The practical Commander-facing direction has changed.

The default useful navigation experience is not repeated manual plotting of
historical waypoints.

Preferred destination handoff is:

    ARGUS identifies or resolves a useful destination
        ->
    ARGUS establishes stable system identity
        ->
    Presentation copies the final known system name once
        ->
    Commander manually plots the destination in Elite

Historical waypoint-by-waypoint guidance remains bounded implemented capability,
but is not the default product experience.

The next active prerequisite is completion of specialist exobiology occurrence
knowledge so BSR-08 can compare biological prospects without catalogue-coverage
bias.

---
## BSR Language Interpretation Law

All Commander phrases written in this plan are:

**REPRESENTATIVE BEHAVIOURAL EXAMPLES**

They are not a permanent command grammar.

Examples such as:

`Keep track of all biosignals we detect.`

`Which one had the most biosignals?`

`Which one is closest?`

`Which looks like the best hit?`

`Take me back there.`

describe semantic intent, not the only accepted wording.

Future natural-language machinery may interpret varied Commander phrasing and
propose a bounded semantic intent.

Examples may eventually include natural variants such as:

- keep an eye out for bios while we jump around;
- log the bio worlds we find;
- what had the biggest bio count;
- what was the closest decent one;
- which one looks most promising;
- get me back to that one.

Language flexibility must never broaden factual truth.

The language/model layer may help determine:

    what semantic request the Commander probably expressed

It must not independently decide:

- which systems or bodies really exist;
- which sweep candidates are valid;
- stable system or body identity;
- biological signal counts;
- environmental facts;
- ship capability;
- route feasibility;
- authority to act.

Core resolves bounded authoritative candidates after language interpretation.

Ambiguous factual referents must clarify or fail closed rather than letting a
model invent the target.

Preserve:

    flexible conversation
        +
    bounded referents
        +
    deterministic consequences
        +
    explicit confirmation where consequential

Brain first.

Model never owns game truth.

---

## BSR Progress State Law

Every BSR slice uses one of four states:

`PLANNED`

Accepted work exists but implementation has not started.

`IN PROGRESS`

The slice is actively being implemented or validated.

`COMPLETED`

Implementation is finished, regression evidence is green, and required live
Elite acceptance has passed.

`DEFERRED`

The slice remains accepted but has an explicit reason not to proceed yet.

State progression is normally:

    PLANNED
        ->
    IN PROGRESS
        ->
    COMPLETED

Do not mark a slice COMPLETED merely because code exists.

Update this TODO as each slice changes state.

---

### BSR-01 - Explicit Biological Sweep Directive

Status: **COMPLETED**

Commander gain:

ARGUS understands that the Commander has started a bounded biological-search
sweep and wants relevant biological opportunities retained for later comparison.

Representative language:

`Keep track of all biosignals we detect.`

This wording is a placeholder for the semantic directive, not a rigid parser
contract.

Preserve:

    BiologicalSearch objective
        !=
    active Biological Sweep Memory

The objective describes what the Commander is trying to accomplish.

The sweep describes which observations belong to this particular requested
operation.

The active sweep should ultimately survive ARGUS restart.

Do not create a generic expedition framework.

Do not grant navigation authority.

#### BSR-01 reconnaissance conclusion

Repository reconnaissance completed at:

`36dbca7411aebd5ecfd8daa086ada470b19e2409`

Accepted implementation boundary:

- Biological Sweep is a dedicated Memory concept.
- It is not `CommanderObjective`.
- It is not remembered-location pin Memory.
- It is not biological World Knowledge.
- Mission Control may compose its application lifetime but must not own its
  semantics.
- `BiologicalSurveyKnowledge` remains authoritative for biological body facts.
- Exact future body identity remains `SystemAddress + BodyID`.
- BSR-01 will not store biological candidates yet.
- BSR-01 will not introduce route planning, ship capability or galaxy data.

Smallest BSR-01 durable semantic state:

    active Biological Sweep
        +
    StartedAtUtc

Presence of that durable record means a sweep is active.

Starting an already-active sweep must be idempotent.

A repeated start directive must not silently reset the original start time.

This protects future accumulated sweep context from accidental reinitialisation.

The first implementation may use exact deterministic Commander wording as a
semantic test fixture.

That wording is not permanent product command syntax.

The sweep directive does not automatically establish
`CommanderObjective.BiologicalSearch`.

A Commander may request biological tracking while pursuing another continuing
objective.

---

#### BSR-01 completion evidence

BSR-01 is complete.

Implementation checkpoints:

- `f2af31dc90fa9fabbf3be19988e1e6cdee3bea6a`
  - durable Biological Sweep Memory foundation;
- `9002d6a48ee9647b2872725de828418caa6afdbf`
  - bounded Commander-language / Core cognition routing;
- `3646cd1f32c86b5c486a4954a0ef8f4a2619f74e`
  - Mission Control runtime composition and hardened durable storage.

Verified Core regression:

`696 / 696 GREEN / GIG`

Runtime Memory:

`%LOCALAPPDATA%\ARGUS\memory\biological-sweep.json`

Live acceptance was performed with Elite Dangerous completely off.

Accepted first-start behaviour:

    Commander:
        Keep track of bios while we're out here.

        ->
    durable Biological Sweep created

        ->
    ARGUS:
        Got it. I'll keep track of biological finds.

ARGUS was closed completely and restarted while Elite remained off.

Accepted restart behaviour:

    same semantic fixture
        ->
    ARGUS:
        I'm already keeping track of biological finds.

Forensic restart verification proved:

- the durable sweep file survived ARGUS restart;
- the original `StartedAtUtc` was preserved;
- duplicate start did not rewrite the durable Memory file;
- duplicate start remained idempotent;
- persistence-failure rollback is covered by Core regression;
- starting the sweep does not mutate the continuing `CommanderObjective`.

The exact accepted Commander phrase is a semantic fixture.

It is not permanent Commander-facing command syntax.

BSR-01 deliberately does not yet:

- capture biological candidate bodies;
- duplicate biological World Knowledge;
- rank candidates;
- query most biological signals;
- calculate proximity;
- plan routes;
- model ship jump capability;
- establish navigation authority;
- end or clear a sweep.

Candidate capture belongs to BSR-02.

The active accepted sweep is legitimate runtime Memory and must not be casually
deleted or rewritten by unrelated engineering work.

### BSR-02 - Durable Sweep Candidate Capture

Status:

**COMPLETED**

During an active sweep, authoritative biological body discoveries remain
available for later sweep queries.

Stable candidate identity remains:

    SystemAddress
        +
    BodyID

Sweep Memory owns operation membership only.

`BiologicalSurveyKnowledge` remains authoritative for biological world truth.

Accepted implementation behaviour:

- candidate membership is determined from authoritative biological evidence;
- evidence observed only before the active sweep is excluded;
- candidate identity is durably persisted without copying biological facts;
- duplicate candidate membership is idempotent and does not rewrite durable
  state;
- legacy BSR-01 `StartedAtUtc`-only JSON remains loadable;
- candidate persistence failure rolls semantic Memory back;
- startup recovery may reconcile recovered World Knowledge without converting
  pre-sweep history into current sweep membership.

Accepted verification:

- Core regression: **704 / 704 GREEN / GIG**;
- complete Windows solution: **GREEN / GIG**;
- zero-candidate startup acceptance proved historical recovery produced no
  candidate and no durable rewrite when no qualifying post-sweep evidence
  existed;
- positive live Elite acceptance captured candidate `673373496833|5`;
- the original `StartedAtUtc` remained unchanged;
- the candidate survived complete ARGUS restart;
- duplicate restart reconciliation caused no durable rewrite.

The deterministic temporal rule currently uses:

    ObservedAtUtc >= StartedAtUtc

The exact same-second boundary between Frontier journal timestamp precision and
ARGUS sweep-start precision has not been field-proven.

Do not overclaim that precision question.

---
### BSR-03 - Query: Most Biosignals

Status:

**COMPLETED**

Representative meaning:

`Which one had the most biosignals?`

ARGUS compares authoritative known biological signal counts for sweep
candidates.

Return the exact body identity and known count.

Do not arbitrarily break ties.

Signal count must not be misrepresented as:

- rarity;
- monetary value;
- probability;
- guaranteed landing value;
- best overall opportunity.

Completion evidence:

- factual resolver checkpoint:
  951804a - feat: resolve biological sweep maximum signals;
- cognition/query checkpoint:
  9db7cfd - feat: answer biological sweep maximum signals;
- Mission Control runtime checkpoint:
  ccaf990 - feat: wire biological sweep query runtime;
- complete Core regression:
  **713 / 713 GREEN / GIG**;
- complete Windows solution:
  **GREEN / GIG**;
- live accepted against the genuine retained sweep candidate:
  673373496833|5;
- authoritative Frontier/in-game body identity:
  Praea Euq UC-J b0 A 1;
- authoritative known biological signal count:
  5;
- observed live Commander query:
  Which one had the most biosignals?;
- ARGUS returned the correct retained body and count;
- durable Sweep Memory SHA-256 remained byte-for-byte unchanged:
  EF33B24DFC72BF08B63B82921473158811D7B4531F30C3DB2C9D2B486868B5D5;
- StartedAtUtc remained:
  2026-08-16T02:53:26.8496226+00:00;
- candidate membership remained exactly one retained body.

Truth semantics are regression-proven:

- only retained sweep candidates participate;
- BiologicalSurveyKnowledge remains authoritative for body/count truth;
- unknown biological signal count is not zero;
- incomplete comparisons remain explicitly incomplete;
- equal maxima remain ties;
- the factual query does not mutate Sweep Memory;
- Judgement does not own or alter this explicit factual answer;
- signal count is not represented as rarity, monetary value, probability,
  landing value or best overall opportunity.

---

### BSR-04 - Query: Closest Biological Candidate

Status:

**COMPLETED**

Representative meaning:

`Which bio is closest to us?`

ARGUS compares retained Biological Sweep candidates using authoritative
star-system geometric distance.

`CommanderState.CurrentSystemAddress` supplies the Commander's current system
identity.

`SystemPositionKnowledge` owns authoritative Frontier star-system coordinate
truth keyed by `SystemAddress`.

Biological Sweep Memory continues to own candidate membership only through:

    SystemAddress
        +
    BodyID

Sweep Memory does not copy coordinate truth.

The closest-candidate factual resolver owns:

- retained-candidate filtering;
- geometric distance comparison;
- incomplete comparisons;
- Unknown position handling;
- ties.

Expression owns wording only.

Judgement does not own or alter this explicit factual answer.

Preserve:

    closest by geometric distance
        !=
    fewest jumps
        !=
    lowest fuel cost
        !=
    best biological opportunity

Also preserve:

    star-system geometric distance
        !=
    body-surface distance

Multiple retained bodies in the same nearest system therefore remain tied at
the same system-scale distance.

ARGUS must not invent metres or local planetary proximity.

Missing current-system coordinate truth or missing candidate-system coordinate
truth remains Unknown / incomplete rather than being guessed.

Completion evidence:

- system-position World Knowledge checkpoint:
  `791a6df` - `feat: establish system position knowledge`;
- closest-candidate factual resolver checkpoint:
  `63b3020` - `feat: resolve biological sweep closest candidate`;
- Commander cognition/query checkpoint:
  `bc67872` - `feat: answer biological sweep closest candidate`;
- Mission Control runtime checkpoint:
  `d33c0e8` - `feat: wire biological sweep closest query runtime`;
- BSR-04 Commander Understanding:
  **1 / 1 GREEN / GIG**;
- BSR-04 CognitivePipeline:
  **4 / 4 GREEN / GIG**;
- BSR-03 pipeline regression:
  **3 / 3 GREEN / GIG**;
- complete Core regression:
  **735 / 735 GREEN / GIG**;
- complete Windows solution:
  **GREEN / GIG**;
- warnings:
  **0**.

Mission Control runtime now:

- recovers `SystemPositionKnowledge` from full available Frontier journal
  history at startup;
- continues feeding position evidence through normal
  `CommanderBriefingService.Build(...)`;
- supplies `_briefingService.SystemPositions` to Core Cognition;
- does not calculate closest, route feasibility or jump count itself.

Live acceptance used the genuine retained sweep candidate:

`673373496833|5`

Frontier journal and direct in-game evidence identify the body as:

`Praea Euq UC-J b0 A 1`

Observed Commander query:

`Which bio is closest to us?`

Observed ARGUS reply:

`Praea Euq UC-J b0 A 1 is in our current system, so it's closest by system distance.`

The same-system answer correctly remained system-scale.

It did not claim:

- body-surface distance;
- metres;
- jump count;
- route;
- fuel cost;
- reachability.

The factual query remained read-only.

Durable Biological Sweep Memory SHA-256 before and after remained exactly:

`EF33B24DFC72BF08B63B82921473158811D7B4531F30C3DB2C9D2B486868B5D5`

`StartedAtUtc` remained:

`2026-08-16T02:53:26.8496226+00:00`

Candidate membership remained exactly one retained body:

`673373496833|5`

BSR-04 is live accepted.

---

### BSR-05 - Ship Jump Capability

Status:

**COMPLETED / GENUINE-JOURNAL ACCEPTED**

Route reasoning now has a deliberately narrow authoritative ship-capability
fact:

    latest accepted Frontier Loadout
        ->
    ShipJumpCapabilityKnowledge.Current

Accepted fact:

- Frontier `ShipID` from the accepted Loadout;
- Frontier ship type from the accepted Loadout;
- Frontier-reported `MaxJumpRange`;
- `ObservedAtUtc`;
- `ChangedAtUtc`.

Preserve:

    reported / rated maximum jump range
        !=
    guaranteed current reachable jump distance

Also preserve:

    reported ordinary Loadout capability
        !=
    neutron / jet-cone boosted capability
        !=
    historically achieved jump distance
        !=
    route feasibility

`ShipID` remains metadata on the current observation.

ARGUS does not assume numeric `ShipID` is an eternal globally unique historical
ship identity.

Genuine Frontier journal history demonstrated numeric ShipID reuse across
different ship types, while `ShipID = 0` is also legitimate.

The accepted BSR-05 model is therefore current-fact Knowledge rather than a
per-ship historical capability database.

Freshness semantics:

- first valid timestamped Loadout establishes `Current`;
- newer identical evidence advances `ObservedAtUtc` only;
- newer semantically changed evidence advances both observation and change time;
- stale evidence cannot roll back newer truth;
- incomplete or malformed Loadout evidence does not invent capability;
- unrelated events do not erase capability.

Neutron / jet-cone history and large historical `FSDJump` distances do not alter
ordinary Loadout capability truth.

Knowledge foundation:

`48bcc126bbea67d52e401df732f738f1c273753d`

`feat: establish ship jump capability knowledge`

Runtime wiring:

`a9600e4535d4e6801b6ab58d5975590f446c2254`

Verification:

- BSR-05 Knowledge: **13 / 13 GREEN / GIG**;
- BSR-05 runtime integration: **5 / 5 GREEN / GIG**;
- Core regression: **753 / 753 GREEN / GIG**;
- complete Windows solution: **GREEN / GIG**;
- genuine Frontier journal acceptance: **PASS / GREEN / GIG**.

Genuine-journal acceptance:

    ARGUS_SHIP_ID=8
    ARGUS_SHIP_TYPE=mandalay
    ARGUS_RANGE=42.519173
    ARGUS_OBSERVED=2026-08-16T14:41:47.0000000+00:00
    ARGUS_CHANGED=2026-08-11T01:48:29.0000000+00:00

Accepted current fact:

    Mandalay
    ShipID 8
    Frontier-reported ordinary MaxJumpRange 42.519173 ly

The later observation time and earlier change time correctly show repeated
identical authoritative Loadout evidence refreshing observation without
inventing semantic change.

BSR-05 does not establish:

- guaranteed present executable jump distance;
- current fuel-limited reachability;
- neutron-supercharged reach;
- synthesis capability;
- route feasibility;
- fewest-jump routing;
- navigation authority.

Do not enlarge this into a general ship simulation subsystem.

---
### BSR-06 - Shared Travel Graph / Backtracking

Status:

**COMPLETED / GENUINE-JOURNAL ACCEPTED**

ARGUS now retains useful historical travel Knowledge reconstructed from
authoritative Frontier jump evidence.

Implemented factual foundation:

- `HistoricalTraversalKnowledge` retains authoritative completed historical
  `FSDJump` traversal observations;
- each retained observation preserves directed
  `FromSystemAddress -> ToSystemAddress` truth;
- `JumpDist`, nullable `Taxi`, nullable `Multicrew`, timestamp and nullable
  `BoostUsed` provenance are retained;
- stable `SystemAddress` values identify both ends;
- galactic coordinates remain owned by `SystemPositionKnowledge` rather than
  being copied into traversal facts;
- exact replay is idempotent while genuinely repeated traversals at different
  times remain distinct observations;
- lifecycle discontinuities conservatively break traversal reconstruction;
- each observation batch reconstructs its own origin continuity and does not
  silently inherit an origin from an earlier `Observe(...)` call.

Runtime composition:

- `CommanderBriefingService` owns `HistoricalTraversalKnowledge`;
- full available journal history recovers traversal Knowledge at process startup;
- normal overlapping `Build(...)` history continues feeding the same owner;
- Mission Control orchestrates recovery only;
- Frontier journals remain durable authority;
- no additional sidecar, travel database or cursor was required.

Backtracking semantics:

A historical sequence:

    A -> B -> C -> D -> E

may support a semantic backtrack:

    E -> D -> C

without rewriting history to pretend the reverse directions were observed.

`HistoricalBacktrackResolver` uses only the most recent contiguous historical
sequence.

It does not perform general graph search, alternate-route search, route
optimization or shortest-path planning.

For each reverse semantic leg, the original directed
`HistoricalTraversalFact` remains attached as evidence.

Current `ShipJumpCapabilityKnowledge` provides the Frontier-reported ordinary
`MaxJumpRange` used to determine whether the historical system separation fits
inside the current reported ordinary rating.

Preserve:

    reverse semantic backtrack leg
        !=
    reverse historical observation

and:

    historically traversed
        !=
    guaranteed presently executable

and:

    historical BoostUsed
        !=
    present boost capability

A historical leg beyond the current reported ordinary range stops ordinary-rated
backtracking.

Historical neutron provenance does not inflate current ordinary capability.

Genuine-journal recovery acceptance used the real available Frontier history:

- `312` historical traversal observations;
- `286` distinct directed edges;
- `0` unsafe reconstructed origins;
- exact factual-set agreement with an independent conservative oracle;
- full overlapping `Build(...)` replay remained idempotent at `312` facts.

Genuine backtracking acceptance established:

    Praea Euq UC-J b0
        ->
    HIP 64317

as a known 12-leg historical backtrack supported by the current reported
ordinary rating of:

`42.519173 ly`

The next historical boundary was the genuine observed traversal:

    HIP 65660 -> HIP 64317

with:

- `JumpDist = 156.417 ly`;
- `BoostUsed = 4`.

Attempting to extend the ordinary-rated backtrack to `HIP 65660` correctly
returned:

`BeyondReportedOrdinaryRange`

while preserving the valid 12-leg prefix ending at `HIP 64317`.

Production checkpoints:

- historical traversal Knowledge:
  `0abbcdaf2d04b69e344088ac57d5e675c953bbb1`;
- Core runtime composition:
  `15abb5e4a344c102c5071e252b9ec06228567aa6`;
- Mission Control startup recovery:
  `eba44d4b24c071fd11624b38012874662d815d5b`;
- historical backtracking:
  `afab1ce062f7fec6f13695da22a48342265cd943`.

Verification:

- `HistoricalTraversalKnowledgeTests`: **17 / 17 GREEN / GIG**;
- `HistoricalTraversalBriefingIntegrationTests`: **6 / 6 GREEN / GIG**;
- `HistoricalBacktrackResolverTests`: **12 / 12 GREEN / GIG**;
- Core regression: **788 / 788 GREEN / GIG**;
- complete Windows solution: **GREEN / GIG**;
- genuine Frontier history recovery: **PASS / GREEN / GIG**;
- genuine historical backtracking: **PASS / GREEN / GIG**.

This capability now supports the truthful crewmate understanding:

`We've been there before. I know the way back.`

That statement describes ARGUS-owned semantic capability.

BSR-06 does not yet implement Commander-facing wording or route-guidance
execution.

It does not authorize or implement:

- BSR-07 waypoint guidance;
- clipboard guidance;
- current fuel-limited reachability;
- neutron-supercharged current capability;
- synthesis capability;
- general graph route search;
- fewest-jump or shortest-route optimization;
- `NavRoute` ownership;
- external route providers;
- automatic destination selection;
- Galaxy Map automation;
- input injection;
- ship-control authority.

---
### BSR-07 - On-Demand Destination / Known-Route Guidance

Status:

**IMPLEMENTED THROUGH E1 / PRODUCT FLOW PIVOTED**

Representative meaning:

`Take me back there.`

Implemented foundations include:

- bounded guidance-request understanding;
- ReturnLocation referent resolution;
- truthful historical backtrack establishment;
- current ordinary jump-capability gating;
- process-local active guidance procedure state;
- authoritative `FSDJump`-driven progression;
- semantic next-waypoint resolution from stable SystemAddress identity.

These capabilities remain valid.

However, repeated clipboard-per-waypoint plotting is no longer the preferred
default Commander experience.

For ordinary destination return, prefer:

    ARGUS resolves final destination
        ->
    copies final system name once
        ->
    Commander manually plots it in Galaxy Map
        ->
    Elite owns the route it calculates

Historical waypoint-by-waypoint guidance remains useful only when the historical
path itself matters, for example:

`Take me back the way we came.`

Clipboard is Presentation only.

It must not own destination truth, route truth, procedure truth or navigation
authority.

ARGUS must not:

- inject into Elite;
- automate Galaxy Map input;
- simulate Commander keyboard/mouse control;
- fly the ship;
- silently change strategic destination.

Read-only NavRoute awareness remains separate future work.

---

### BSR-08 - Exobiology Opportunity Ranking / Best Hit

Status:

**COMPLETE / PRODUCTION VERIFIED / LIVE ACCEPTED / SEALED**

Representative language:

    Which one looks like the best hit?

Production checkpoint:

    7bb4daf - feat: add Biological Sweep best-hit commander path

#### BSR-08A - Comparative opportunity Judgement

**COMPLETE / SEALED**

Deterministic non-scalar comparative Judgement.

Preserves Unknown, ties, tradeoffs and Knowledge conflict.

Does not manufacture probability.

#### BSR-08B - Opportunity context assembly

**COMPLETE / SEALED**

Joins retained Sweep identity with authoritative biological/environment World Knowledge.

Does not duplicate biology into Memory.

Does not fabricate fresh DSS events.

Does not rank.

#### BSR-08C - Commander best-hit semantic path

**COMPLETE / PRODUCTION VERIFIED**

Understanding recognizes the accepted best-hit question.

CognitivePipeline routes the request through BSR-08B and BSR-08A.

Expression verbalizes the already-established Judgement.

Verified outcomes include:

- known-empty Sweep;
- unavailable comparison;
- single incomplete candidate;
- provisional signal-rich leader;
- dominant known evidence;
- complete tie;
- evidence tradeoff;
- incomplete multiple leaders;
- incomplete unique provisional leader;
- Knowledge conflict.

Verification:

    focused best-hit path: 18 / 18 GREEN
    broad Biological Sweep regression: GREEN
    complete Core regression: GREEN
    Windows solution: GREEN / WARNING-CLEAN

BSR-08 is complete.

Live acceptance:

**COMPLETE / SEALED**

The best-hit Commander path has been verified through the real running ARGUS
experience.

Mission Control remains presentation/orchestration only.

#### BSR-08R1 - Partial-value opportunity acknowledgement

**COMPLETED / PRODUCTION VERIFIED / LIVE ACCEPTED / SEALED**

Production checkpoint:

    28a41ab - feat: surface biological sweep partial value upside

Live gameplay exposed a case where the provisional signal-richness leader was not the candidate with the strongest currently known Eligible catalogue-value possibility.

R1 preserves the original BSR-08 ranking law while allowing Judgement to acknowledge meaningful non-decisive partial-value evidence.

Preserve:

    worth mentioning
        !=
    allowed to decide

The highest currently known Eligible species catalogue base value:

- is non-ranking partial evidence;
- does not change the leader set;
- does not change Judgement basis;
- does not change completeness;
- does not become expected payout;
- does not become calibrated probability;
- does not confirm species presence.

Unknown leader value does not permit ARGUS to claim an alternative is higher.

Knowledge conflict suppresses the acknowledgement.

Mission Control startup now recovers BodyEnvironmentKnowledge from journal history and supplies that Knowledge to live CognitivePipeline requests.

The host remains orchestration only.

Integrated live acceptance passed after restart.

### Operation CODEX - BSR-08 Occurrence Catalogue Completion

Status:

**COMPLETE FOR BSR-08 GATE / SIX EXPLICIT TRUTH DEFERRALS PRESERVED**

Purpose:

Complete the specialist exobiology occurrence knowledge needed for ARGUS to
compare Biological Sweep candidates fairly.

This is primarily a Knowledge-completion operation.

Do not rebuild the prediction architecture merely because the catalogue is
incomplete.

The existing deterministic occurrence engine is the starting point unless
repository reconnaissance proves that a concrete capability is missing.

## Why this work is required

ARGUS already has environmental occurrence prediction.

Current catalogue coverage is deliberately partial.

That creates a specific risk for BSR-08:

    Candidate A
        has biology represented well in ARGUS Knowledge

    Candidate B
        has biology whose occurrence paths are missing or weakly represented

        ->

    ARGUS ranks A higher because ARGUS knows more about A

That is catalogue-coverage bias.

It is not biological Judgement.

BSR-08 must not proceed while that bias is knowingly present.

## Source set

The existing specialist research seed is:

`https://elite-dangerous.fandom.com/wiki/Category:Species`

The Commander has additionally supplied:

`https://github.com/EDDiscovery/EliteDangerousCore`

`https://github.com/EDDiscovery/EDDiscovery`

Also inspect maintained specialist exobiology sources where provenance,
freshness and licence permit their legitimate use as research/cross-reference
material.

`SCAVENGER_RESEARCH.md` A8 remains the specialist research instruction set for
occurrence-condition research.

Do not treat any external community source as live Frontier observation.

Preserve:

    authoritative live Frontier evidence
        !=
    trusted specialist occurrence Knowledge
        !=
    inference
        !=
    Judgement

Mature Elite community knowledge may be treated as strong specialist evidence
when corroborated, but disagreements must remain visible rather than being
silently reconciled.

## Definition of success

Do not define success as:

`add whatever species are currently missing from the source code`

The existing represented rules must also be audited.

A currently represented species may still have an occurrence rule that is too
coarse for fair cross-candidate prediction.

The desired end state is:

- every currently relevant Odyssey exobiology species is represented, or has an
  explicit documented reason why it cannot yet be represented;
- existing occurrence paths are audited against the research sources;
- supported body classes are represented correctly;
- supported atmospheres are represented correctly;
- temperature constraints are represented where supported;
- gravity constraints are represented where supported;
- volcanism constraints are represented where supported;
- atmospheric composition constraints are represented where supported;
- regional restrictions are represented where supported;
- stellar/environmental restrictions are represented where supported;
- unusual system/location restrictions are represented where supported;
- known source disagreements remain explicit;
- known incomplete empirical rules remain Partial rather than falsely Complete;
- missing Knowledge remains Unknown rather than false impossibility.

Do not hard-code a remembered species count into the architecture.

Establish the current biological field from the source audit.

## First mandatory step - repository reconnaissance

Before changing production code, inspect the exact repository state descended
from checkpoint:

`5afad14 - docs: pivot biological sweep destination flow`

Inspect at minimum:

- `ExobiologyOccurrenceCatalogue`;
- every existing genus/species occurrence shelf;
- occurrence conditions and evaluator semantics;
- `BodyEnvironmentFacts`;
- `BodyEnvironmentKnowledge`;
- GalacticRegion representation and plumbing;
- DSS genus evidence handling;
- current occurrence regression tests;
- journal fields already observed but not yet retained.

Produce a covered-versus-missing matrix before catalogue implementation.

The matrix must distinguish:

    species absent entirely
        !=
    species represented with incomplete paths
        !=
    species represented with strongly supported paths
        !=
    source disagreement / unresolved rule

## Potential model gaps to verify

Research performed before this checkpoint identified several possible
requirements that the current occurrence model may not yet express cleanly.

These are reconnaissance questions, not pre-approved architecture.

Verify whether the full catalogue actually earns support for:

- excluded galactic regions as well as allowed regions;
- distance from arrival star / stellar parent context;
- parent-star type or luminosity context;
- nebula proximity;
- exact-system restrictions;
- any other source-backed environmental dimension discovered during the audit.

Do not add fields or services merely because this TODO lists them.

Apply the Gain Test.

If existing ARGUS Knowledge can express a rule truthfully, reuse it.

If a new authoritative observation is required, determine whether Frontier
journal evidence already supplies it before introducing another provider.

## Evidence progression to preserve

Environmental occurrence Knowledge supports prediction before DSS.

Preserve:

    FSS / authoritative body environment
        ->
    environmental occurrence prediction
        ->
    DSS genus evidence narrows the candidate field
        ->
    ScanOrganic establishes stronger biological identity

DSS must not be treated as the origin of environmental prediction.

Environmental prediction must not be represented as presence proof.

## Implementation slices

Proceed in controlled checkpoints.

### CODEX-01 - Catalogue and Source Audit

Status:

**COMPLETE**

Completion checkpoint:

`86477829b93da3e39d0c2d9d69a7e68f2bbaa94a`

Verified result:

- 90 / 90 original Odyssey species audited;
- 46 / 46 existing production occurrence rules audited;
- 44 / 44 species absent from production at audit start audited;
- Radicoida Unica audited separately as a newer special case;
- all 8 / 8 CODEX-01 exit criteria passed;
- source provenance and disagreements preserved;
- required model/evidence dimensions identified;
- no production architecture expanded speculatively.

Durable evidence:

`docs/Research/CODEX_OCCURRENCE_AUDIT.md`

CODEX-01 made no production-code changes.

### CODEX-02 - Earned Evidence / Condition Model Extensions

Status:

**COMPLETE**

Completion implementation checkpoint:

`74815df`

Verified result:

- excluded atmosphere condition semantics implemented;
- excluded galactic-region condition semantics implemented;
- exact-system occurrence scope implemented using existing authoritative
  `SystemAddress`;
- bounded stellar/body relationship World Knowledge implemented;
- Frontier `Parents`, `SemiMajorAxis`, `StarType` and `Luminosity` evidence
  retained without collapsing it into planetary environment Knowledge;
- runtime composition and historical recovery implemented;
- missing relationship evidence remains Unknown;
- complete Core regression: **856 / 856 GREEN / GIG**;
- complete Windows solution: **GREEN / GIG**.

Explicit CODEX-02 deferrals:

- Clypeus Speculumi parent-star distance threshold / referent semantics remain
  disputed;
- Electricae Pluma qualifying stellar occurrence set remains disputed;
- Electricae Radialem nebula proximity has no defensible universal numeric
  radius.

Those deferrals are deliberate truth boundaries.

CODEX-02 does not require invented semantics merely to claim all six research
needs produced production conditions.

Detailed implementation/research closure evidence lives in:

`docs/Research/CODEX_OCCURRENCE_AUDIT.md`

Missing-species population remains CODEX-04.

### CODEX-03 - Existing Rule Audit

Status:

**COMPLETE / ALL FIVE REPRESENTED SHELVES RECONCILED**

CODEX-03 completed provenance-aware reconciliation of the 46 represented
production occurrence rules.

All represented rules remain `Partial`.

Accepted Tussock production refinements:

- Divisa:
  `e2577b6 - feat: add sourced Divisa Galactic Centre exclusion`;
- Serrati:
  `a4ac2e3 - feat: add sourced Serrati regional occurrence support`;
- Virgam:
  `f8fc131 - feat: add sourced Virgam occurrence refinement`;
- Capillum:
  `62f1bb8 - feat: add sourced Capillum Rocky-Ice occurrence path`.

Tussock closure state:

- **15 / 15** represented Tussock rules reconciled;
- complete Tussock regression: **36 / 36 GREEN / GIG**;
- complete Core regression: **939 / 939 GREEN / GIG**;
- forced test-project rebuild: **0 compiler warnings**;
- complete Windows solution: **GREEN / GIG**;
- no new occurrence evaluator primitive was required.

No additional Tussock production change was accepted merely to exhaust the
empirical dataset.

Deliberate retained disagreements / deferrals include:

- Ventusa and Ignis temperature breadth;
- Catena "Galactic Central regions" exclusion semantics;
- Pennatis and Propagito `<195 K` disagreement;
- the Tussock 0.27-g gravity boundary;
- weaker HMC/body-class observations;
- remaining regional/body empirical leads where production semantics are not
  stronger than preserving the current Partial core.

Detailed evidence and closure reasoning live in:

`docs/Research/CODEX_OCCURRENCE_AUDIT.md`

CODEX-03 is not a claim of complete biological truth.

Its completion means the existing represented shelf has been reconciled
truthfully and unresolved evidence remains explicit rather than silently
normalized.
### CODEX-04 - Missing Species / Occurrence Paths

Status:

**COMPLETE FOR BSR-08 GATE / 84 OF 90 REPRESENTED / SIX EXPLICIT TRUTH DEFERRALS**

CODEX-04 has removed sufficient catalogue-coverage bias for BSR-08 comparative Judgement.

Represented original-Odyssey occurrence field:

    84 / 90

Remaining explicit truth deferrals:

1. Aleoida Spica - exact canonical negative-region breadth unresolved.
2. Clypeus Speculumi - parent-star-distance semantics and threshold unresolved.
3. Concha Aureolas - specialist atmosphere evidence contradictory.
4. Electricae Pluma - qualifying stellar occurrence set unresolved.
5. Electricae Radialem - defensible nebula-proximity semantics absent.
6. Frutexa Flabellum - exact canonical negative-region breadth unresolved.

These six are not ordinary backlog candidates.

They remain Unknown because truth evidence does not currently earn stronger production claims.

Do not force 90 / 90.

CODEX-04 no longer blocks BSR-08.

### CODEX-05 - Broad Prediction Regression

Status:

**COMPLETE**

Regression checkpoint:

    17c90ba

Focused characterization:

    15 tests

Verified dimensions include materially varied:

- body class;
- atmosphere;
- temperature;
- gravity;
- pressure;
- volcanism;
- atmospheric composition;
- galactic region;
- exact-system scope;
- MissingFacts / Indeterminate behaviour;
- Partial mismatch versus Complete ineligibility.

Unknown remains distinct from NotEligible.

No production implementation change was required.

### CODEX-06 - DSS Narrowing Regression

Status:

**COMPLETE**

Regression checkpoint:

    17c90ba

Focused characterization:

    7 tests

Verified law:

    environment predicts possibilities
        ->
    DSS confirms genus evidence
        ->
    possibilities narrow truthfully

DSS does not manufacture environmental eligibility.

Incomplete specialist coverage remains incomplete.

Known candidate values do not manufacture a bounded body-value range when specialist coverage is incomplete.

Unknown DSS genus evidence does not invent species.

No production implementation change was required.

### CODEX-07 - Field Verification

Use genuine Frontier journal evidence where practical to validate assumptions
that depend on actual Elite telemetry or source vocabulary.

Do not require the Commander to personally discover every species before
specialist Knowledge may be used.

Live observation outranks conflicting derived knowledge when a conflict exists.

## BSR-08 gate

Status:

**SATISFIED / BSR-08 IMPLEMENTED AND SEALED**

The occurrence field was sufficiently reconciled for BSR-08 comparative
Judgement before the best-hit Commander path was implemented.

Accepted Commander language includes:

`Which one looks like the best hit?`

BSR-08 compares evidence-supported opportunity.

It must not manufacture calibrated probability.

It must not reward a candidate merely because its biology has better catalogue
coverage.

Unknown and Partial remain legitimate.

After BSR-08:

    Commander chooses candidate
        ->
    ARGUS resolves final system destination
        ->
    Presentation may copy the final known system name once
        ->
    Commander manually plots in Elite

Do not resume clipboard-per-waypoint as the default navigation experience.

## Handover rule

If Operation CODEX is deliberately reopened and a session ends during that work:

1. checkpoint completed work in Git;
2. update `SESSION_STATE.md` with the exact completed CODEX slice;
3. update this TODO with current status;
4. preserve the covered-versus-missing matrix or research evidence in an
   appropriate durable specialist document;
5. state the exact next species/rule/model question;
6. never make the next Mission Control reconstruct this operation from chat
   history.

Brain first.

Model last.

Truth outranks fluency.

Unknown outranks invention.

---
### BSR-09 - Dense Exploration Route Strategy

Status:

**DEFERRED - INSUFFICIENT PRESENT GAIN**

The Commander may prefer discovery density over fastest transit.

Representative language:

`Keep the jumps short.`

The semantic strategy remains valid research, but production work is deferred.

Current product reasoning:

- Elite retains route plotting and navigation execution authority;
- ARGUS currently cannot legitimately control Galaxy Map navigation;
- jump-by-jump recommendations would add interaction overhead where the Commander can already paste one final destination and let Elite plot the route;
- the present Commander gain does not justify production complexity.

Reconsider BSR-09 when one or more of the following earns it:

- legitimate external stellar candidate Knowledge creates a useful strategic planning case;
- read-only NavRoute awareness creates a concrete Commander-facing benefit;
- live gameplay demonstrates that dense-hop strategy adds meaningful value beyond Elite route plotting.

Preserve when reconsidered:

    ship capability
        !=
    Commander route strategy

and:

    recommendation capability
        !=
    execution authority

Do not define dense exploration as mathematically minimum jump distance.

Exact tuning must be earned from real Commander gameplay.

---

### VOICE-00 - Historical Harness Breadcrumb

Status:

**SUPERSEDED BY CURRENT ENGINEERING ORDER**

This section previously described the initial VOICE-00 reconnaissance/design
state.

Current Voice implementation truth and accepted ordering are owned by the
`CURRENT ENGINEERING ORDER` section at the top of this TODO.

Since that earlier design state:

- VOICE-00A local Commander speech input has been implemented and live accepted;
- VOICE-00B1 shadow natural Expression has been implemented and live accepted;
- local Qwen/Ollama machinery now exists only downstream as shadow Expression;
- Commander-facing model wording remains unearned.

Do not use historical claims from the earlier VOICE-00 design state such as
"no STT implementation" or "no language-model implementation" as current truth.

Git history preserves the original reconnaissance material.

---
### BSR-10 - External Stellar Map / Route Provider Gate

Status:

**PLANNED**

ARGUS's shared travel Knowledge can route through systems / connections it
already knows.

Planning novel routes through unknown intermediate stars requires legitimate
external galactic knowledge or a route provider.

Research later:

- stellar catalogue options;
- coordinates;
- route calculation;
- dense-exploration needs;
- local cache;
- provider availability and failure;
- provenance and updates.

Do not maintain a giant local galaxy database merely because one exists.

External providers supply data or candidate routes.

ARGUS retains ownership of:

- objective;
- route strategy;
- target selection;
- Judgement;
- authority;
- communication.

---

### BSR-11 - Elite NavRoute Awareness

Status:

**PLANNED**

When the Commander manually plots an Elite route, ARGUS may consume legitimate
read-only NavRoute / journal evidence.

Potential gain:

- understand Elite's actual plotted route;
- know remaining route systems;
- observe progress;
- detect route changes;
- reconcile ARGUS guidance with the route the Commander actually chose.

This is route Understanding.

It does not grant authority to alter the Galaxy Map.

---

## Operation BIOLOGICAL SWEEP hard boundaries

Preserve:

    biological World Knowledge
        !=
    sweep Memory

    current Commander objective
        !=
    sweep scope

    most biosignals
        !=
    closest candidate
        !=
    best opportunity

    geometric proximity
        !=
    route feasibility

    ship capability
        !=
    route strategy

    historical route
        !=
    currently executable route

    route recommendation
        !=
    execution authority

    external provider
        !=
    ARGUS cognition

    flexible language
        !=
    flexible truth

The Commander chooses intent.

ARGUS may understand, remember, compare, judge, plan and guide.

ARGUS does not become the pilot.

Brain first.

Model last.

## Intentional restraint - Bulk pin deletion

Status:

**NOT IMPLEMENTED BY PRODUCT CHOICE**

Do not add conversational:

- `Forget all pins.`
- `Clear all pins.`

The blast radius is too large for the current casual conversational surface.

The accepted bounded deletion command is:

`Forget last pin.`

It removes exactly one most-recently-created remembered-location pin.

Reconsider bulk deletion only if a future UX provides sufficiently explicit
scope and confirmation.

Mission Control may eventually be a better surface for destructive collection
management.

## Body-scoped FM-048 runtime continuity

Status:

**DEFERRED / SYSTEM-SCOPED SLICE COMPLETE**

Core already understands body-scoped return semantics.

Live runtime observation remains deliberately unwired for body-scoped open
loops.

Reason:

`CommanderState.CurrentBodyId`

does not yet have a proven lifecycle that makes retained body identity reliable
evidence of current body-local presence.

Reconsider only through a deliberate State lifecycle investigation with
authoritative journal evidence and regression coverage.

Do not weaken FM-048 truth boundaries merely to claim broader completion.

## Current-location Status freshness lease

Status:

**DEFERRED WATCH ITEM / NO ACCEPTED CODE DEFECT**

The ten-second location-Memory Status freshness lease remains unchanged.

An earlier delayed duplicate-body test produced silence.

That attempt was not separately instrumented to prove that Status freshness
expiry caused the silence.

Its timing was consistent with the current ten-second freshness lease.

Reselecting the same body provided fresh evidence and the duplicate path then
passed live.

Reconsider if ordinary gameplay or future Voice interaction demonstrates
repeated false-negative requests.

If reconsidered, investigate the correct evidence-liveness model rather than
simply allowing stale telemetry to look current.

## Status Destination provenance

Status:

**WATCH ITEM / NO CURRENT DEFECT CLAIM**

Elite may expose an existing Destination before the Commander deliberately
selects the intended body.

The corrected live acceptance harness therefore required an actual Destination
identity change before accepting the test target.

Current remembered-body Core consumes fresh same-system Destination evidence.

It does not independently preserve proof of the Commander's target-selection
gesture.

Reconsider only if normal Commander interaction demonstrates ambiguous or
incorrect target capture.

Do not convert selected Destination into:

- physical presence;
- shared-history evidence;
- navigation authority.

## CurrentBodyId lifecycle debt

Status:

**ACCEPTED STATE EVIDENCE DEBT / NOT AN OPPORTUNISTIC MEMORY FIX**

Repository inspection has not established a reliable lifecycle that clears
`CommanderState.CurrentBodyId` whenever body-local context ends.

Therefore:

    retained CurrentBodyId
        !=
    proven current body-local presence

Do not use CurrentBodyId alone for body-scoped FM-048 live observation.

Reconsider through a deliberate State lifecycle investigation with authoritative
journal evidence and regression tests.

## Prospective Memory

Status:

**ACCEPTED DIRECTION / NO GENERIC IMPLEMENTATION**

Potential future cases include:

- station-triggered reminders;
- module-update intentions;
- buy / sell intentions;
- biologically interesting revisit candidates.

Another concrete Commander-facing scenario must earn implementation.

Remembered intent does not grant execution authority.

Automatic retention based on biosignals would additionally require an explicit
Memory / Initiative policy.

Do not silently promote observed biosignals into Commander objectives.

## Current hard boundaries

Preserve:

    semantic referent
        !=
    factual identity

    selected Destination
        !=
    Commander current physical location

    remembered location
        !=
    unfinished return business

    direct Commander Memory control
        !=
    autonomous Initiative

    Memory
        !=
    execution authority

Do not introduce without a concrete capability earning them:

- generic `Memory<T>`;
- `MemoryManager`;
- vector / embedding storage;
- generic task frameworks;
- relationship graphs;
- universal reminder infrastructure.

Truth outranks fluency.

Unknown outranks invention.

Capability never automatically grants authority.

The Commander remains the protagonist.

Brain first.

Model last.

---
# PRESERVED POST-FSS BREADCRUMBS

Status:

**SUPERSEDED AS CURRENT DIRECTION / DEFERRED BREADCRUMBS RETAINED**

Completed implementation checkpoint:

`f563d38 - feat: add FSS behavioural significance and restraint`

The bounded FSS significance/restraint obligation that previously occupied
Priority 0 is complete.

It must not remain disguised as active work.

The original Post-FSS direction gate was resolved by later Era-2 work.

The material below remains only because it preserves still-valid deferred
breadcrumbs.

Current engineering order is owned by the top of this TODO.

## Option A - Continue earned Explorer cognition

Continue deepening ARGUS as an exploration crewmate only through a concrete
capability that earns its complexity.

Possible evidence and research breadcrumbs exist for broader Explorer cognition,
but none is automatically selected by this TODO.

Before implementation:

1. define the Commander-facing gain;
2. inspect current repository boundaries;
3. search the Commander historical journal mine;
4. search SCAVENGER / Warehouse material for solved plumbing and semantics;
5. write bounded behavioural scenarios where Judgement or communication is
   involved;
6. preserve Brain-first ownership.

Do not build a generic Explorer framework merely because several future
capabilities are imaginable.

## Option B - Reopen the parked Floating Eye

The Floating Eye remains the intended final Eye presentation form.

Reopening it is a deliberate presentation-engineering decision.

Use the existing parked experiment coordinates below.

Do not silently merge experimental Windows-host behaviour into the active branch.

Do not redesign the Eye identity merely because host behaviour is unresolved.

## Other Explorer breadcrumbs preserved, not auto-promoted

The following remain accepted future capability breadcrumbs:

- broader prospective Memory / unfinished-business cases beyond the implemented
  return-location foundation;
- discovered USS -> Commander chooses to investigate -> later arrival /
  completion arc;
- Commander expedition-intent awareness;
- broader capability-aware exploration opportunity reasoning.

These are not automatically the next task.

Do not create generic Memory, intent or exploration frameworks merely because
the future concepts exist.

## Parallel opportunistic FSS acceptance

Broad FSS live acceptance remains outstanding but does not block either direction.

When suitable live evidence naturally appears:

- verify fresh runtime Understanding;
- verify routine traffic remains silent;
- verify noteworthy FSS meaning reaches the intended Judgement path;
- record only behaviour actually observed.

Do not manufacture the field conditions.

## FSS follow-ups intentionally not auto-promoted

The current FSS capability deliberately leaves several possible future refinements
unselected:

- Distress Call behavioural significance;
- Weapons Fire behavioural significance;
- persistent system-level non-body FSS World Knowledge;
- richer Commander-intent-aware USS relevance;
- capability-aware Notable Stellar Phenomenon advice based on authoritative
  ship/loadout evidence.

For the NSP equipment breadcrumb:

Research Limpet capability may eventually refine advice when authoritative
current ship capability is available.

Do not infer missing equipment from absent or unrelated telemetry.

Do not build a giant Loadout subsystem merely to support one sentence.

These items remain deferred until a concrete capability gain earns them.

---
# PRIORITY 1 â€” FLOATING EYE HANDOFF / WINDOW BEHAVIOUR

Status:

**PARKED EXPERIMENT / EXPLICITLY REORDERED BEHIND CURRENT FSS COGNITION SLICE**

The Floating Eye is the intended final Eye presentation form.

This is not a request to redesign its visual identity.

The currently unresolved work is Windows host / interaction behaviour.

## Recovery coordinates

Experiment branch:

`experiment/eye-attached-host-probe`

Pinned recovery tag:

`checkpoint/floating-eye-handoff-2026-08-11`

Tag target:

`ffe1321 - wip: checkpoint floating eye foreground handoff`

Remote branch then advanced through:

`0b9b77d - wip: complete floating presentation handoff candidate`

to:

`b573d90 - docs: park floating eye pending Windows validation`

Use the remote branch history deliberately.

Do not assume the recovery tag itself points to the final parked commit.

## Foreground-handoff candidate

Recovered candidate work includes:

- native `:: M X D` controls;
- shared floating Eye / maintenance displacement;
- temporary native foreground ownership during maintenance interaction;
- restoration of previous foreground afterward;
- Dev Console removed from per-frame drag following;
- Dev Console reposition after drag completion.

Live evidence already established that Elite input behaviour differs from an
ordinary desktop window when Elite remains foreground.

Reopen this only with Windows and Elite available.

## Separate z-order / topmost defect

Commander observation:

the Eye may remain alive but disappear behind other windows.

Dragging it restores expected ordering.

Status:

**UNRESOLVED**

Do not silently conflate this with foreground input handoff.

First reproduce and identify:

- which HWND loses z-order;
- owner relationship;
- topmost state;
- what drag changes that restores visibility.

Do not solve this by globally forcing every ARGUS surface topmost unless evidence
earns that behaviour.

## Required live acceptance

When this work resumes:

- full Windows solution GIG;
- Eye remains genuinely click-through;
- maintenance interaction does not leak into Elite;
- Elite foreground returns correctly;
- `M`, `X`, `D` behave correctly;
- drag works;
- Dev Console does not thrash;
- z-order defect is separately reproduced and fixed;
- cockpit readability is evaluated before visual redesign.

---

# ACCEPTED FOLLOW-UP â€” BIOLOGICAL PRESENTATION RESPONSIVENESS

Status:

**DEFERRED / DEFECT NOT PROVEN**

Earlier live perception suggested final 3 / 3 biological resolution could appear
roughly 3â€“4 seconds after Elite's own notification.

Correctness remains accepted.

Do not change animation duration by feel.

First instrument:

journal Observation
    ->
semantic `VisualRequest` send
    ->
Eye pipe receive
    ->
renderer `Apply`

Only change the layer demonstrated to own the latency.

Do not change State, Knowledge, sample progression or freshness semantics to
hide a presentation-timing problem.

---

# ACCEPTED FOLLOW-UP â€” PRE-DSS BIOLOGICAL RECOMMENDATION

Status:

**NOT IMPLEMENTED**

ARGUS can derive bounded environmental biological possibility.

That does not automatically justify:

> worth checking out

Possible future path:

environmental opportunity
    ->
operational / Commander relevance
    ->
Judgement
    ->
recommendation or silence

Recommendation remains behaviour.

It is not telemetry truth.

Do not equate:

eligible biology
    with
valuable biology
    with
Commander priority.

---

# ACCEPTED FOLLOW-UP â€” FM-029 SURVEY MOMENTUM REFINEMENT

Status:

**ACCEPTED / NOT IMPLEMENTED**

Live FM-029 behaviour was correct but conservative.

Potential refinement:

first noteworthy body
    ->
one contemporaneous acknowledgement may be earned

second distinct comparable-or-better noteworthy body
    ->
may establish developing survey momentum once

later equivalent bodies
    ->
normally silent

materially stronger later body
    ->
may earn escalation

system completion
    ->
speak only if the final picture adds meaning not already acknowledged

Do not turn this into a body counter or chronological announcement queue.

---

# RANGE AUTONOMOUS COMMUNICATION

Status:

**CONTEXT IMPLEMENTED / AUTONOMOUS RANGE SPEECH NOT IMPLEMENTED**

ARGUS can deterministically establish genetic sample-separation Context from
fresh coherent evidence.

That does not decide whether newly cleared separation deserves communication.

Reconsider only after a bounded behavioural scenario determines:

- whether `BecameReady` deserves attention;
- whether visual acknowledgement is enough;
- whether speech helps;
- how repeat suppression / re-arm works;
- whether active sampling context matters;
- when silence is better.

Do not put communication policy in `ExobiologySeparationResolver`.

Context establishes circumstance.

Judgement establishes significance.

---

# GENERAL SURVEY WORLD KNOWLEDGE

Status:

**BIOLOGICAL BRIDGE COMPLETE / BROADER SURVEY KNOWLEDGE NOT IMPLEMENTED**

Do not reopen working biological FSS/DSS plumbing merely to support unrelated
signal domains.

Accepted future evidence categories include:

- geological body signals;
- other explicit body / surface signal categories;
- human / surface signals where Frontier supports them;
- ring / mining survey results;
- non-body FSS signals;
- USS / distress-type evidence;
- NavBeacon / system-survey evidence;
- body / ring / asteroid semantics;
- DSS mapping-performance facts.

Preserve scope:

system facts
    !=
body / ring facts
    !=
non-body signal facts
    !=
Commander current location

Do not stuff unrelated truth into `BiologicalSurveyKnowledge`.

## Notable Stellar Phenomena field breadcrumb

Live FSS evidence observed:

`event = FSSSignalDiscovered`

`SignalType = Codex`

`SignalName = $Fixed_Event_Life_Cloud;`

`SignalName_Localised = Notable stellar phenomena`

This is a concrete future Explorer-facing Knowledge candidate.

Before implementation:

- research relevant Codex / phenomenon variants;
- determine semantic identity;
- determine persistence scope;
- define duplicate / novelty handling;
- define a bounded curiosity scenario.

Do not infer from this event alone:

- rarity;
- value;
- strategic priority;
- Commander intent;
- a requirement to visit.

Warehouse first.

---

# SPECIALIST EXOBIOLOGY OCCURRENCE / CODEX KNOWLEDGE

Status:

**ACTIVE / IMMEDIATE PREREQUISITE FOR BSR-08**

The deterministic occurrence engine and an initial specialist knowledge
foundation already exist.

Current occurrence knowledge is intentionally partial.

Expansion is now concretely earned by the Biological Sweep / BSR-08 capability.

Immediate obligation:

- audit current occurrence coverage;
- identify missing Odyssey surface exobiology genera, species and occurrence
  paths;
- complete provenance-backed occurrence rules;
- represent every environmental dimension genuinely required by the source;
- preserve supported-path versus complete-coverage semantics;
- preserve Unknown / Partial when knowledge remains incomplete;
- regression-test environmental prediction broadly enough to expose omissions
  and incorrect filtering.

FSS / authoritative body environment must remain capable of supporting
prediction before DSS where the rules permit it.

DSS genus evidence narrows the candidate field.

Organic scan evidence establishes stronger biological identity.

Incomplete catalogue coverage must not masquerade as biological Judgement.
Potential dimensions include:

- atmosphere;
- body class;
- gravity;
- `SurfaceTemperature`;
- volcanism;
- stellar restrictions;
- nebular / regional restrictions;
- species narrowing;
- variant narrowing;
- colony separation;
- terrain-search heuristics;
- value;
- provenance;
- confidence;
- disagreement notes.

Required epistemic rule:

environment matches
    !=
organism confirmed present

Do not silently treat HUD temperature and journal `SurfaceTemperature` as
interchangeable evidence.

Radicoida colony-separation distance remains Unknown unless authoritative /
strong newer evidence establishes it.

Unknown is better than an invented number.

---

# EXOBIOLOGY EXPEDITION MEMORY

Status:

**FUTURE**

Potential gain:

- bodies surveyed;
- genera confirmed;
- completed specimens;
- sold biological data;
- unresolved survey work;
- what ARGUS and the Commander actually discovered together.

Required distinction:

Commander lifetime history
    !=
current expedition
    !=
ARGUS shared history

Historical Frontier evidence existing before ARGUS does not become shared
experience merely because ARGUS can read it later.

Reconsider when durable survey history improves Context, Judgement or
companionship enough to earn persistence.

---

# COMMANDER EXPERIENCE LEDGER / PATTERN MEMORY

Status:

**ACCEPTED FUTURE MEMORY CAPABILITY / NOT IMPLEMENTED**

Purpose:

allow accumulated experience to improve future Understanding and Judgement
without turning ARGUS into a statistics dashboard.

Evidence scopes must remain distinct:

Frontier lifetime statistics
    !=
ARGUS-observed events
    !=
shared ARGUS/Commander history

Potential retained measures include, when they pass the Gain Test:

- light-years observed while ARGUS has records;
- systems visited;
- exploration milestones;
- first footfalls;
- biological discoveries / completions;
- thermal episodes;
- hull-damage occurrences;
- deaths / rebuys where appropriate;
- DSS-efficiency outcomes after that mechanic is correctly implemented.

Counters must never directly trigger dialogue.

Required path:

authoritative evidence
    ->
Experience Ledger / Pattern Memory
    ->
longitudinal Understanding
    ->
Judgement
    ->
Expression

Possible future pattern meanings include:

- recurring fuel-scoop overheating;
- unusually frequent recent hull damage;
- meaningful improvement;
- recurrence after long absence;
- shared exploration milestones.

Habituation matters.

ARGUS must remember not only the pattern but whether he has already acknowledged
it.

Reconsider when Memory becomes an active strategic priority and at least one
bounded Commander-facing scenario earns the storage model.

---

# CAPABILITY-AWARE SHIP GUIDANCE

Status:

**FUTURE BREADCRUMB**

Potential future capability:

judge whether a ship/loadout upgrade creates a real gain for the Commander's
actual activity rather than acting like a generic ship-tier chatbot.

Example:

long-range transit explorer
    !=
dense local exobiology survey explorer

Potential evidence may include:

- authoritative `Loadout`;
- known ship capability;
- current activity;
- credits / constraints where legitimately established.

Reconsider only after ARGUS owns a bounded trustworthy capability projection and
Judgement can explain why the recommendation fits the Commander.

---

# ELITE DANGEROUS OPERATIONS

Status:

**RESEARCH PIN / NOT IMPLEMENTED**

First action:

perform an observability survey of a real Operation.

Establish legitimate evidence for:

- acceptance;
- Runner / instance;
- stages;
- objectives;
- deployment;
- death / redeployment;
- completion / failure;
- rewards.

Determine whether Operation death / redeployment changes assumptions around
existing death/reconstruction handling.

Target contextual operational awareness.

Do not build a walkthrough narrator.

---

# RHINO / SURFACE MINING

Status:

**RESEARCH PIN / NOT IMPLEMENTED**

Await reproducible legitimate gameplay evidence.

Capture actual:

- journal;
- Status;
- sidecar;

evidence before designing capability architecture.

Do not infer a mining system from assumptions.

---

# NAVROUTE

Status:

**RESEARCH EXISTS / NOT IMPLEMENTED**

Mature plumbing existing does not itself create an ARGUS capability.

Reconsider when route awareness provides a concrete gain to:

- Understanding;
- Judgement;
- Memory;
- Commander experience.

When earned, adapt proven schema/plumbing rather than rediscovering it.

---

# BROAD VOICE

Status:

**SUPERSEDED BY ACTIVE VOICE-00 / PARTIALLY IMPLEMENTED**

The old broad-Voice deferral is no longer current as a whole.

VOICE-00A has now implemented and live accepted:

- push-to-talk microphone input;
- local Whisper speech recognition;
- provider-neutral STT;
- the shared Commander Cognition input path.

Still deliberately unimplemented until separately earned:

- VAD;
- wake word;
- always-listening;
- interruption / barge-in;
- final natural TTS;
- final ARGUS vocal identity;
- broad model-assisted Commander-language interpretation.

Current active Voice ordering is owned by the top of this TODO.

Do not treat this preserved breadcrumb as a second active Voice plan.

---

# RENDERER / NEW EYES FOLLOW-ONS

Status:

**DEFERRED UNLESS EARNED**

The Microsoft Composition sidecar remains the current accepted active renderer.

Do not manufacture infrastructure merely because it would look architecturally
complete.

Do not add without a concrete need:

- universal renderer abstraction;
- two-way ACK protocol;
- giant IPC framework;
- elaborate packaging framework;
- another rendering rewrite;
- global topmost policy;
- Mission Control cognition ownership.

The current source already contains bounded broken-pipe / renderer-disappearance
handling.

Do not leave the old broken-pipe fix listed as active work.

The known Floating Eye z-order defect is a concrete future defect and should be
investigated when Floating Eye work intentionally resumes.

---

# ARCHITECTURAL DISCIPLINE

For every proposed capability ask:

1. What does the Commander gain?
2. What legitimate evidence exists?
3. Who owns the truth?
4. Is this State, Knowledge, Context, Understanding, Judgement, Expression or
   Presentation?
5. Has mature Elite tooling already solved the plumbing?
6. Does the complexity pass the Gain Test?

Truth outranks fluency.

Unknown outranks invention.

Capability never automatically grants authority.

The Commander remains the protagonist.

Brain first.

Model last.





---

<!-- GEOLOGICAL_SURVEY_UNDERSTANDING_GAP -->

# DEFERRED — Broader Surface Survey Understanding

Status:

**ACCEPTED OBSERVABILITY GAP / NOT IMPLEMENTED**

Live DSS acceptance exposed a body with three confirmed Geological signals while
the existing biological diagnostic correctly remained unable to describe those
signals as biological survey Knowledge.

This is not evidence that `BiologicalSurveyKnowledge` should absorb geology.

It is evidence that broader Explorer-facing body survey Understanding remains
missing.

Future work may earn separate semantic coverage for:

- Geological DSS signals;
- Human surface signals;
- other researched surface-signal categories;
- First Footfall / discovery opportunity state where authoritative evidence
  exists.

Preserve the hard boundary:

`Geological signal count`
    !=
`biological genus presence`

In particular:

`Geological signals`
    !=
`Fumerola`

Biological `Fumerola` catalogue / glyph support must remain separate from
geological `Fumarole` features.

Reconsider when broader Explorer World Knowledge becomes the active capability.

Do not create a generic survey subsystem merely because multiple Frontier
categories exist.

Apply the Gain Test.

---

<!-- BOUNDED_VISUAL_OBSERVATION -->

# DEFERRED — Bounded Visual Observation for Telemetry Blind Spots

Status:

**ACCEPTED CAPABILITY / NOT IMPLEMENTED**

Purpose:

Give ARGUS a narrowly bounded visual sense for important game facts that are
visible to the Commander but are not reliably exposed through the legitimate
journal / Status / sidecar telemetry currently available to ARGUS.

This must not become continuous screen watching or a generic computer-vision
layer.

The governing rule is:

    existing trusted telemetry
        ->
    use telemetry

    proven telemetry blind spot
        +
    concrete Commander gain
        ->
    a bounded visual observation may be earned

Visual evidence enters ARGUS through Perception / Observation.

Capture machinery must not directly mutate authoritative State, Knowledge,
Context or Judgement.

## Sensor constraints

The visual sensor must:

- remain inactive when no accepted observation trigger exists;
- keep captured frames in memory only by default;
- create no PNG, JPG, video or temporary screenshot files;
- operate for a short bounded observation window;
- inspect only the smallest useful HUD region where practical;
- avoid blocking the Mission Control UI thread;
- release capture / GPU / RAM resources immediately after success or timeout;
- report Confirmed / NotObserved / Unknown rather than inventing certainty;
- avoid duplicating journal / Status telemetry that ARGUS already receives
  reliably.

A future shared implementation may provide bounded capture infrastructure used
by multiple specialist observers.

Do not create a giant generic vision subsystem before these concrete uses earn
the necessary abstraction.

---

## Earned Use 1 — Genetic Sampler Burn / Discard Confirmation

Status:

**ACCEPTED / PROVEN OBSERVABILITY GAP**

Existing live research established that the Commander may manually burn /
discard an unfinished Genetic Sampler cartridge without ARGUS receiving a
reliable journal or Status reset signal.

Current conservative behaviour correctly preserves remembered unfinished
progress because Unknown outranks invention.

Candidate visual chain:

    authoritative unfinished sampler progress known
        +
    Commander action / sampler context earns observation
        ->
    short bounded sampler-HUD observation window
        ->
    visually confirmed cartridge discard / reset
        ->
    SamplerDiscardObserved
        ->
    normal ARGUS Perception / State / Knowledge ownership handles the result

A key press alone is not evidence that the sampler was successfully emptied.

Animation assumptions alone are not sufficient.

Before implementation, field research must identify a stable visual signature
for the actual discard / reset result.

---

## Earned Use 2 — First Footfall on Known Biological Worlds

Status:

**ACCEPTED / RESEARCH + IMPLEMENTATION DEFERRED**

First Footfall must not be inferred merely from `Disembark`.

The visual observer should wake only when contextual evidence earns the cost.

Candidate observation gate:

    Disembark
        +
    OnPlanet = true
        +
    current body identity known
        +
    BiologicalSurveyKnowledge says biological signals > 0
        +
    First Footfall status for this body = Unknown
        ->
    short bounded First Footfall visual observation window

Known zero-biological / geological-only bodies must not trigger this observer.

Unknown biological status must not silently be treated as confirmed biological
presence.

Prefer checking once per body unless the previous observation remained Unknown.

Candidate semantic chain:

    known biological signals
        +
    visually confirmed First Footfall
        ->
    high-value exobiology opportunity Context
        ->
    Judgement

Working behavioural nickname:

**ACHTUNG ALARM**

The nickname does not define canonical Expression.

First Footfall itself must not be represented as a credit payout.

Catalogue base value, possible First Logged bonus opportunity and realized
Vista Genomics payout remain separate truths.

---

## Candidate Use 3 — Module Malfunction Observation

Status:

**RESEARCH CANDIDATE / NOT YET ACCEPTED IMPLEMENTATION**

Existing telemetry research has not established a generic reliable live module
malfunction signal equivalent to the cockpit warning visible to the Commander.

A future bounded observer may be justified when existing telemetry provides
reason to suspect module deterioration or malfunction.

Do not continuously scan the cockpit for module warnings.

Do not infer specific damaged-module truth until a stable visual signature and
identity mapping have been field validated.

Keep separate:

    known thermal / combat condition
        !=
    visually observed malfunction
        !=
    authoritative module health percentage
        !=
    recommendation or delegated repair action

---

## Developer-Only Candidate — HUD Timing Instrumentation

A temporary in-memory visual observer may also be useful during engineering to
timestamp Elite's visible HUD state and compare it with:

    visible Elite event
        ->
    journal arrival
        ->
    ARGUS Perception
        ->
    Understanding
        ->
    presentation

This may help investigate observed presentation latency such as biological
completion timing.

It is diagnostic instrumentation, not automatically a permanent ARGUS sense.

Remove or disable it when the investigation no longer creates engineering gain.

---

## Reconsideration condition

Implement bounded visual observation when one of the accepted use cases becomes
the deliberate next capability and field evidence identifies the stable visual
signature required to make the observation trustworthy.

Before implementation:

- inspect the Commander Warehouse first;
- verify no stronger legitimate telemetry source has become available;
- prefer established Windows capture plumbing where appropriate;
- benchmark idle and active performance;
- prove that no image files are written;
- preserve Brain-first ownership boundaries.

Capability does not grant authority.

Visual availability does not grant permission for continuous surveillance.

Truth outranks fluency.

Unknown outranks invention.


---

# RESEARCH FOLLOW-UP - CARTOGRAPHIC EXPEDITION VALUATION

Status:

**FIELD CALIBRATION COMPLETE / MODEL INCOMPLETE / NOT READY FOR ARGUS VALUE CLAIMS**

Frozen blind prediction:

`5,787,677 Cr`

Authoritative Frontier base sale:

`8,099,538 Cr`

Observed underprediction:

`2,311,861 Cr`

Both `MultiSellExplorationData` transactions reported zero Bonus.

Therefore current deterministic cartographic valuation is materially
incomplete.

Retain the pre-sale manifest and raw mine until reconciliation work is complete.

Investigate the missing base valuation using journal evidence and mature,
transparent Elite valuation sources.

Do not apply an arbitrary correction multiplier.

Do not present cartographic value with the same confidence as the now
field-validated exobiology base valuation.
