# ARGUS Engineering Backlog

This document tracks actionable engineering work.

Completed historical phases belong in project history and session-state
documentation, not in the active backlog.

Deferred work must have a reason and a condition for reconsideration.

---

# CLEANUP GATE — Current Priority

ARGUS has reached the point where architectural coherence takes priority over
adding new capability.

No new journal/event capability should be added until this gate is complete.

## 1. Operation PERSISTENCE II — COMPLETE

Persistent exobiology reconstruction must not depend on an arbitrary number of
recent Elite journal files.

Completed:

- Removed the production `maximumJournalCount: 2` assumption.
- Journal history now searches backward to the newest journal containing
  persistent exobiology evidence.
- Selected history is reconstructed chronologically.
- Verified recovery of older 2/3 exobiology progress.
- Verified completed 3/3 progress remains completed.
- Verified newer species/progress takes precedence over older biological state.
- Regression suite: 39 tests green at completion.

Persistence and transient-state reconstruction remain separate architectural
concerns and should become more explicit during Operation CONSTRUCTION.

## 2. Repository hygiene — IN PROGRESS

Remove investigation/build artifacts that do not belong to the product.

Completed:

- Remove `before-stateless.txt`.
- Remove `after-stateless.txt`.
- Confirm `build.log` is not tracked.
- Make the VS Code default build task build `src/Argus.slnx`.

Remaining:

- Review working tree before cleanup checkpoint.
- Ensure repository documentation describes the authoritative build/test
  workflow.

## 3. Documentation reconciliation — Completed

Bring project documentation into agreement with the actual implementation.

Completed:

- Replaced the obsolete historical TODO with this actionable backlog.
- Rebuilt README as the front door to the Mission Control continuity package.
- Reconciled canonical and specialist doctrine with the current architectural
  responsibility model.
- Established explicit documentation ownership and continuity-maintenance rules
  in GIT_WORKFLOW.md.
- Retire superseded consolidation donors only after the surviving package has
  passed that check.
- Complete the final cross-document consistency check.


---

# Operation CONSTRUCTION — FIRST OBJECTIVE COMPLETE

Goal:

Make responsibilities in the ARGUS brain explicit before broad journal
capability expansion.

Completed first objective:

- Extracted authoritative State reconstruction into
  `CommanderStateReconstructor`.
- Established `CommanderKnowledge` ownership for selected persistent semantic
  knowledge.
- Established `CommanderBriefingProjector` ownership for presentation-facing
  briefing projection.
- Reduced `CommanderBriefingService` to coordination across those
  responsibilities.
- Preserved Cognition's dependency on semantic State rather than presentation
  strings.
- Added regression coverage around the extracted boundaries.

CONSTRUCTION remains an architectural discipline rather than a permanently
closed operation.

Do not allow responsibilities to collapse back into
`CommanderBriefingService`, Mission Control or another convenient coordinator.

Further extraction must be earned by a clear ownership problem rather than by
class size or architectural symmetry.

---

# Operation CONTEXT — ACTIVE

Goal:

Teach ARGUS what is happening, not merely what event happened.

Current proven capability:

`ReturnedToShip`

Context now evaluates:

- previous authoritative State;
- recent Observations;
- current authoritative State;
- fresh observed Activity where available.

`ContextResolution` currently carries:

- `Situation`;
- `RelevantActivity`.

Established rules:

- Situation is contextual meaning, not State 2.
- A Situation is not required to exist at all times.
- no Situation is distinct from Unknown.
- fresh observed Activity takes precedence when available;
- relevant previous Activity may survive when fresh Activity is Unknown;
- Context does not decide whether ARGUS should react.
- Context provides semantic understanding.
- Judgement owns behavioural decisions.

The Context → Judgement boundary is implemented and regression tested.

Current evolution:

Context remains responsible for understanding what is happening.

Autonomous judgement now introduces an additional interpretation layer where
understood activity/context can be transformed into judgement-relevant meaning.

Example:

CommanderActivity
    ↓
CommanderAvailabilityResolver
    ↓
CommanderAvailability
    ↓
Judgement

CommanderAvailability is not a replacement for Context.
It is a judgement input derived from understood context.

Established boundary:

- Context explains the situation.
- Context-derived resolvers provide semantic inputs.
- Judgement decides behavioural response.
- Communication remains downstream expression.

`ReturnedToShip` without additional significance currently resolves through
Judgement to observation without communication.

Current live/runtime work also incorporates Status.json-derived Perception and
Activity interpretation.

Do not add Situation definitions merely to populate a taxonomy.

Next CONTEXT work must be driven by an ARGUS capability that requires additional
contextual understanding.

---

# Operation COGNITION — ACTIVE

Goal:

Deepen ARGUS Judgement so autonomous behaviour is driven by understood
significance, timing, relevance and changing operational circumstances rather
than direct telemetry-to-speech rules.

## Current proven capability

The autonomous path now supports:

    factual evidence
        ↓
    Context / understood condition
        ↓
    autonomous attention + semantic reason
        ↓
    Judgement
        ↓
    deterministic semantic Expression
        ↓
    Mission Control developer diagnostics

Current proven reasons include:

- `LowFuel`;
- `WorseningLowFuelHeatDamage`;
- `OverHeatingStarted`;
- `SustainedOverHeating`.

Current deterministic autonomous Expression includes:

- "Fuel is low.";
- "Fuel is low, and we're taking heat damage.";
- "We're overheating.";
- "We're still overheating."

Expression is downstream of Judgement.

Expression does not inspect raw telemetry, infer its own reason, decide whether
ARGUS should speak, grant authority, or replace future Voice.

## Completed reliability and semantic work

Completed:

- transient missing `Status.json` snapshots now mean unknown, not factual
  recovery;
- low-fuel and thermal episode recognition survive polling gaps without false
  clear/re-arm behaviour;
- an unknown gap breaks proof of uninterrupted thermal duration rather than
  inventing continuous evidence;
- autonomous attention now preserves the semantic reason that caused the
  concern to matter;
- Judgement context carries that semantic reason downstream;
- deterministic autonomous Expression consumes established ARGUS meaning;
- Mission Control exposes autonomous reason and Expression only as developer
  diagnostics;
- live Elite validation proved distinct overheating-onset and sustained
  overheating reasons and expressions;
- continued unchanged overheating remained silent;
- cooling reset the episode;
- later overheating re-armed the onset and sustained sequence.

Current Core regression checkpoint before this documentation reconciliation:

**128 / 128 GIG**

## Accepted next slice — Persistent Thermal Significance

The next bounded engineering slice remains inside Operation COGNITION.

Accepted scenario:

    overheating begins
        ↓
    OverHeatingStarted

    continuous unresolved overheating reaches 10 seconds
        ↓
    SustainedOverHeating

    continuous unresolved overheating persists substantially longer
        ↓
    approximately 30 seconds total
        ↓
    PersistentOverHeating
        ↓
    one stronger unresolved-condition judgement
        ↓
    silence unless circumstances materially change

The approximately 30-second value is an ARGUS behavioural / contextual
threshold.

It must mean only:

> The factual overheating condition has remained continuously unresolved for
> this long.

It must not mean:

- Elite reported a particular heat percentage;
- module damage is definitely occurring;
- a universal danger threshold has been crossed;
- Guardian behaviour is automatically required.

The implementation should preserve the current caller-owned clock and current
unknown-gap truth semantics.

Cooling must reset and re-arm the temporal episode.

## Accepted next slice — Factual Thermal Deterioration

The same bounded slice should evaluate actual journal `HeatDamage` as new
thermal deterioration evidence when current thermal circumstances justify that
interpretation.

The implementation must not create a generic danger-combination engine.

Required regression boundaries include:

- one-shot thermal deterioration significance;
- no repeated spam from repeated `HeatDamage`;
- cooling / new-episode re-arm semantics where appropriate;
- correct behaviour across an unknown Status snapshot;
- precedence with the already-proven low-fuel + `HeatDamage` Safety scenario;
- no duplicate/conflicting autonomous communication when one observation could
  participate in more than one accepted concern;
- deterministic Expression for any newly accepted semantic reasons;
- silence whenever Judgement says not to communicate.

Live verification of the persistent-duration path may use ordinary controlled
overheating.

Do not deliberately inflict another destructive `HeatDamage` event merely to
repeat evidence already captured during the 2026-08-05 live experiment.

## Boundaries

Do not begin broad Voice work yet.

Do not add another telemetry source merely because Elite exposes it.

Do not implement NavRoute merely because research exists.

Do not introduce a general severity model until real accepted scenarios earn
one.

SCAVENGER findings are available to answer capability questions.

They do not choose the capability roadmap.

---

# Foundational Journal Coverage — DEFERRED

Candidate future coverage includes:

- FSDTarget
- ApproachBody / LeaveBody refinements
- Scan
- SAASignalsFound
- MissionAccepted
- Cargo
- UnderAttack
- ShieldState
- HullDamage

`LoadGame` already participates in reconstruction and currently provides a
bounded Activity fallback to `Idle` when no stronger Activity has been
reconstructed.

Existing handling of an event does not imply that every potentially useful
semantic interpretation of that event has been exhausted.


Reason for deferral:

The first CONSTRUCTION responsibility split is complete, but additional journal
coverage should still be driven by an earned ARGUS capability rather than by a
desire to support events for their own sake.

New observations must enter through an explicit semantic ownership path and
must not cause reconstruction, Context, Cognition or Mission Control
responsibilities to collapse back together.

Reconsider when:

A current ARGUS capability requires additional journal evidence and its
ownership, interpretation and regression boundary can be stated clearly.

---

# Operation VOICE — DEFERRED

Goal:

Give ARGUS a natural spoken presence without creating a parallel assistant or
transferring cognitive ownership to a model or voice provider.

Voice is not the current engineering priority.

It is nevertheless a first-class experience requirement because it will
eventually be one of the Commander's most persistent interfaces to ARGUS.

## Provider-neutral framework

Initial architecture should keep three replaceable boundaries distinct:

    Commander speech
        ↓
    ISpeechToText
        ↓
    ARGUS Understanding / Cognition

    ARGUS semantic communication
        ↓
    ILanguageModel
        ↓
    natural in-character phrasing

    final utterance
        ↓
    ITextToSpeech
        ↓
    audio presentation

Initial deployment should prefer free/local-capable implementations where they
are good enough to produce the required experience.

Candidate implementation families may include:

- Ollama;
- llama.cpp-compatible servers;
- LM Studio / OpenAI-compatible local endpoints;
- suitable Llama-family or other local models;
- suitable free hosted APIs;
- future providers that satisfy the same ARGUS-owned contracts.

No paid, proprietary or provider-specific capability may become an architectural
requirement for ARGUS cognition.

A provider/model should be replaceable without rewriting State, Context,
Judgement, Memory or semantic Communication.

## Brain First / Model Last

For operational communication, ARGUS establishes:

- truth;
- context;
- significance;
- whether communication is appropriate;
- semantic meaning;
- authority.

A generative language model may then phrase that meaning naturally.

Generative freedom may increase for invited casual/social conversation where
authoritative consequences are low, but ARGUS identity, known context and truth
boundaries remain in force.

The model must not become the hidden owner of ARGUS.

Deterministic Expression should remain available as a fallback when a language
model or provider is unavailable.

## Voice quality target

The desired quality bar is highly natural conversational speech in the class of
the Sesame conversational-voice experience rather than conventional synthetic
announcement TTS.

The engineering target is not a particular permanent provider.

The target is:

- natural conversational cadence;
- restrained emotional prosody;
- believable pauses and timing;
- consistent vocal identity;
- good short and long utterances;
- low enough latency for conversation;
- multi-hour listening comfort.

A voice that is impressive for thirty seconds but exhausting after two hours
fails the ARGUS experience requirement.

ARGUS should be pleasant to share a cockpit with for long sessions.

## Environmental presentation

ARGUS should have one recognisable vocal identity.

Environmental audio treatment may then represent the transmission medium:

- ship speakers;
- SRV communications;
- helmet communications.

The treatment should be subtle.

Changing environment must not sound like ARGUS became a different character.

## Open-microphone boundary

Open microphone access is a sensor.

It is not an invitation to answer everything that is heard.

Future Voice/Understanding should distinguish at least:

- direct address to ARGUS;
- contextual conversational opportunity strongly related to shared gameplay;
- ambient/self-directed speech;
- speech apparently directed at another human;
- background media / unrelated voices.

Ambient speech should default toward silence.

A future addressedness / conversational-opportunity interpretation must occur
before broad generative response.

The LLM must not receive every transcript with permission to decide whether
ARGUS should insert himself into the conversation.

Judgement retains the right to remain silent.

## Reconsider when

Operation COGNITION has established a sufficiently useful decision boundary for
spoken communication to consume and a focused Voice provider/audition slice is
ready to be accepted.

---

# Operation OVERLAY — PARTLY DELIVERED

ARGUS already has Mission Control, the Eye and an interactive conversation
surface.

The previously confirmed transcript/input overlap defect has been fixed and
live validated.

Further presentation work should be driven by an earned Commander-facing or
development-tooling need rather than opportunistic UI expansion.

Broader goal remains:

A clean, calm and glanceable cockpit companion where information takes priority
over decoration.

Do not perform opportunistic EyeControl refactoring merely because the control
is large. Significant Eye identity and choreography are intentional.

---

# Operation PERSONALITY — DEFERRED

Desired qualities:

- Dry humour.
- Timing.
- Silence.
- Presence.
- Context-sensitive variation.

Personality should emerge through Cognition/Communication rather than a growing
collection of hard-coded phrase exceptions.

Reconsider when:

ARGUS has sufficient Context and Voice capability to express personality
naturally.

---

# Future Capability — ARGUS Session Launcher

ARGUS should eventually become the natural entry point into an Elite Dangerous
session.

After Operation ARISE reaches Ready, when Elite Dangerous is not already
running, the Eye may expose a contextual launch control beneath it (working
text: "EXPLORE THE STARS").

Selecting it should delegate to an ARGUS-owned launch service rather than
launching Elite directly from Mission Control presentation code.

The implementation should support configurable launch methods/targets rather
than assuming one machine-specific executable path.

When Elite is detected as active, the launch control should disappear and ARGUS
should transition into normal session operation.

Do not introduce button-text randomization in the first implementation.

Reason for deferral:

This is useful product integration but does not unblock the current brain,
persistence or UI architecture.

Reconsider when:

The cleanup gate and core architectural work are complete.