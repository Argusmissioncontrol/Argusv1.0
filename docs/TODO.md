# ARGUS Engineering Backlog

This document tracks actionable engineering work.

Completed historical phases belong in project history and session-state
documentation, not in the active backlog.

Deferred work must have a reason and a condition for reconsideration.

---

# CLEANUP GATE ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Â Current Priority

ARGUS has reached the point where architectural coherence takes priority over
adding new capability.

No new journal/event capability should be added until this gate is complete.

## 1. Operation PERSISTENCE II ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Â COMPLETE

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

## 2. Repository hygiene ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Â IN PROGRESS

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

## 3. Documentation reconciliation ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Â Completed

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

# Operation CONSTRUCTION ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Â FIRST OBJECTIVE COMPLETE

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

# Operation CONTEXT ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Â ACTIVE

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

The Context ÃƒÂ¢Ã¢â‚¬Â Ã¢â‚¬â„¢ Judgement boundary is implemented and regression tested.

Current evolution:

Context remains responsible for understanding what is happening.

Autonomous judgement now introduces an additional interpretation layer where
understood activity/context can be transformed into judgement-relevant meaning.

Example:

CommanderActivity
    ÃƒÂ¢Ã¢â‚¬Â Ã¢â‚¬Å“
CommanderAvailabilityResolver
    ÃƒÂ¢Ã¢â‚¬Â Ã¢â‚¬Å“
CommanderAvailability
    ÃƒÂ¢Ã¢â‚¬Â Ã¢â‚¬Å“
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

Deepen ARGUS into a context-aware crew member whose autonomous behaviour follows
understood significance rather than telemetry-to-speech rules.

## Current checkpoint

Implemented and verified cognition includes:

- autonomous low-fuel Safety / Guardian significance;
- bounded low-fuel + HeatDamage deterioration;
- transient Status uncertainty semantics;
- overheating onset understanding;
- approximately 10-second sustained thermal significance;
- approximately 30-second persistent thermal significance;
- one-shot thermal deterioration significance when supported by current
  overheating evidence;
- semantic autonomous attention reasons;
- deterministic autonomous Expression downstream of Judgement;
- silence during unchanged unresolved conditions;
- factual reset / re-arm behaviour;
- canopy-breach Safety / Guardian cognition.

Current Core regression checkpoint:

**151 / 151 GIG**

Persistent thermal behaviour is live verified.

Canopy breach cognition is regression proven with destructive live validation
deliberately deferred.

## Development Voice

**Status: IMPLEMENTED / LIVE PROVEN**

Purpose:

Give established ARGUS Expression an audible development output without creating
a second assistant or granting presentation machinery cognitive authority.

Implemented bounded scope:

- provider-neutral `ISpeechOutput` boundary;
- temporary Windows speech-synthesis provider;
- non-blocking speech delivery;
- serialized provider speech queue;
- provider failure contained downstream of Cognition;
- developer-console `VOICE` diagnostics;
- runtime enable / disable seam;
- only already-established autonomous ARGUS Expression enters speech.

Live operational proof:

A real overheating episode produced:

    OverHeatingStarted
        ↓
    Judgement: communicate
        ↓
    Expression: We're overheating.
        ↓
    VOICE requested
        ↓
    audible headset output

Approximately 10 seconds later the same live episode produced:

    SustainedOverHeating
        ↓
    Expression: We're still overheating.
        ↓
    VOICE requested
        ↓
    audible headset output

Both lines were heard through the Commander's headset.

This proves the current delivery chain:

    Elite evidence
        ↓
    ARGUS Cognition
        ↓
    Judgement
        ↓
    Expression
        ↓
    Mission Control speech boundary
        ↓
    development TTS
        ↓
    audio device

The temporary Microsoft voice is not ARGUS's final vocal identity.

Broad Voice remains deferred.

Still out of scope:

- STT;
- wake word;
- open microphone;
- final vocal identity;
- LLM rewriting;
- model-owned communication decisions.

The developer console remains permanent forensic evidence.

Voice is an experiential testing instrument.

## Accepted next cognition direction — Exobiology Expedition Understanding

**Status: NEXT**

Perform a source survey before adding abstractions.

Trace what ARGUS already possesses across:

    exploration discovery
        ↓
    FSS evidence
        ↓
    body biological interest
        ↓
    DSS / SAASignalsFound evidence
        ↓
    persistent system / body Knowledge
        ↓
    existing exobiology catalogue
        ↓
    ScanOrganic lifecycle
        ↓
    1 / 3 → 2 / 3 → 3 / 3
        ↓
    Judgement
        ↓
    Expression where warranted
        ↓
    Eye presentation

The survey must answer:

1. What FSS / exploration evidence is already ingested?
2. What `SAASignalsFound` or DSS evidence is already available?
3. What biological information is factual versus inferred?
4. What exobiology state is already persisted?
5. What species / genus / variant data does `ScanOrganic` already retain?
6. What value catalogue knowledge already exists?
7. What colony-distance / planetary-distance mechanics have already been
   researched?
8. What semantic Eye presentation machinery already exists?
9. What smallest vertical slice adds real expedition capability without
   rebuilding solved telemetry plumbing?

First visual proof candidate remains the three biological sample stages mapped
to the three primary Eye energy rings.

The Eye must consume established semantic progress.

It must not create gameplay meaning directly from raw journal telemetry.

Speech remains independently controlled by Judgement.

## Development method

Before building commodity Elite plumbing:

> Search the warehouse.

Use mature projects as reference mines for solved sensors, schemas, datasets,
readers, audio infrastructure and deterministic mechanics.

Verify behaviour, licence and provenance.

Adapt behind ARGUS-owned boundaries.

Do not import foreign cognition.

ARGUS owns the mind.

## Boundaries / deferrals

Do not implement NavRoute merely because research exists.

Do not promote Operations from research pin to architecture before an
observability experiment.

Do not implement Rhino / Surface Mining from announcement information.

Do not repeat destructive canopy or HeatDamage experiments merely for
curiosity.

Do not introduce a generic danger/severity model until accepted scenarios earn
one.

Do not broaden Development Voice into an LLM-owned assistant path.

# Foundational Journal Coverage ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Â DEFERRED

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

# Operation VOICE ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Â DEFERRED

Goal:

Give ARGUS a natural spoken presence without creating a parallel assistant or
transferring cognitive ownership to a model or voice provider.

Voice is not the current engineering priority.

It is nevertheless a first-class experience requirement because it will
eventually be one of the Commander's most persistent interfaces to ARGUS.

## Provider-neutral framework

Initial architecture should keep three replaceable boundaries distinct:

    Commander speech
        ÃƒÂ¢Ã¢â‚¬Â Ã¢â‚¬Å“
    ISpeechToText
        ÃƒÂ¢Ã¢â‚¬Â Ã¢â‚¬Å“
    ARGUS Understanding / Cognition

    ARGUS semantic communication
        ÃƒÂ¢Ã¢â‚¬Â Ã¢â‚¬Å“
    ILanguageModel
        ÃƒÂ¢Ã¢â‚¬Â Ã¢â‚¬Å“
    natural in-character phrasing

    final utterance
        ÃƒÂ¢Ã¢â‚¬Â Ã¢â‚¬Å“
    ITextToSpeech
        ÃƒÂ¢Ã¢â‚¬Â Ã¢â‚¬Å“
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

# Operation OVERLAY ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Â PARTLY DELIVERED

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

# Operation PERSONALITY ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Â DEFERRED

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

# Future Capability ÃƒÂ¢Ã¢â€šÂ¬Ã¢â‚¬Â ARGUS Session Launcher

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

# Research Pins

## Elite Dangerous Operations Ã¢â‚¬â€ observability research

**Status:** PINNED Ã¢â‚¬â€ do not implement automatically.

Operations may represent a strong ARGUS-specific niche: a context-aware crew member
that understands and accompanies the Commander through multi-stage Operations rather
than merely recording completion/rewards.

Before implementation, perform an observability experiment against one real Operation:

- capture the complete Journal;
- capture relevant `Status.json` snapshots and sidecars;
- timestamp visible objective/stage transitions;
- determine which stages, objectives, timers, rewards and transitions are authoritative
  telemetry;
- separate directly observed facts from derived understanding;
- investigate whether layouts/routes are stable enough for legitimate learned Knowledge;
- do not use memory reading, hidden game state or fabricated tactical knowledge.

Research question:

> What can ARGUS legitimately know while an Operation is in progress?

Do not promote this research into architecture or active engineering until evidence
shows a concrete capability.

## Rhino / Surface Mining Ã¢â‚¬â€ telemetry watch

**Status:** PINNED Ã¢â‚¬â€ await feature details/release.

Frontier revealed the Rhino SRV on 2026-08-06 and indicated that more information about
a new planetary Surface Mining system will follow.

When Surface Mining becomes testable:

- capture clean Journal / `Status.json` / sidecar evidence;
- identify new events, fields, flags, materials and progress semantics;
- compare before/after telemetry rather than assuming existing mining mechanics;
- inspect mature community implementations only after ARGUS establishes the telemetry
  questions it needs answered;
- treat new telemetry as evidence first, capability second.

Potential ARGUS value includes contextual mining assistance, learned site knowledge,
resource/progress awareness and future delegated crew support.

Do not implement from concept-reveal information alone.
