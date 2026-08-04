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

Current proven capability:

ARGUS now has live-proven autonomous communication restraint, Guardian safety
judgement, bounded deteriorating-condition recognition and temporal
ship-condition understanding.

Current proven paths include:

    non-critical observation
        +
    Commander availability
        ↓
    Defer or Communicate

    verified LowFuelWarning
        ↓
    Safety attention
        ↓
    Judgement
        ↓
    Interrupt / Guardian

    active low fuel
        +
    first new HeatDamage
        ↓
    worsening operational condition
        ↓
    Safety attention
        ↓
    Interrupt / Guardian

and:

    overheating begins
        ↓
    ShipCondition attention
        ↓
    Communicate / Crewmate

    overheating remains unresolved for 10 seconds
        ↓
    sustained thermal Context
        ↓
    renewed ShipCondition attention once
        ↓
    Communicate / Crewmate

Completed:

- Reviewed `AutonomousJudgementContext` after the availability-model
  introduction.
- Added regression coverage proving `Unavailable` defers non-critical
  autonomous communication.
- Added safety arbitration proving Safety attention overrides ordinary
  communication availability.
- Added `AutonomousAttentionResolver`.
- Extended Status perception to preserve Elite `Flags`.
- Added low-fuel warning transition perception.
- Added first-snapshot active-warning handling.
- Added warning de-duplication and re-arm behaviour.
- Hardened `EliteStatusReader` against transient file locks, empty writes and
  incomplete JSON.
- Live verified LowFuelWarning → Safety → Interrupt → Guardian.
- Added bounded deteriorating-condition recognition:
  active low fuel + first new `HeatDamage` produces renewed Safety attention.
- Proved repeated `HeatDamage` during the same unresolved low-fuel episode does
  not repeatedly claim Safety attention.
- Preserved the deliberate rule that `HeatDamage` alone is not automatically
  promoted to autonomous Safety.
- Added factual Status recognition for Elite's OverHeating flag.
- Added `OverHeatingStarted` Status transition perception.
- Added `AttentionTarget.ShipCondition`.
- Added bounded thermal-onset cognition:
  overheating may claim ordinary Crewmate attention without becoming Guardian
  safety judgement.
- Added thermal episode de-duplication and cooling/re-arm behaviour.
- Added `ThermalConditionContext` and
  `ThermalConditionContextResolver`.
- Added caller-supplied temporal Context so sustained overheating can be
  recognised without hiding wall-clock ownership inside Core.
- Established the current ARGUS contextual persistence threshold at 10 seconds.
- Added one-shot significance when an overheating episode first becomes
  sustained.
- Preserved Safety precedence when a stronger accepted safety condition occurs
  in the same cycle.
- Prevented stale `HeatWarning` evidence from claiming thermal attention when
  current Status already reports that overheating has cleared.
- Wired temporal thermal Context into the live Mission Control polling path
  without giving Mission Control ownership of its interpretation.
- Live verified:
  - overheating onset produces one ShipCondition / Crewmate judgement;
  - continuous overheating produces one renewed judgement at approximately
    the 10-second threshold;
  - continued overheating does not spam;
  - cooling resets the thermal episode;
  - later overheating re-arms the concern.
- Verified implementation checkpoint:
  - 110 total Core tests;
  - 110 passed;
  - 0 failed;
  - authoritative solution build GIG.

Current boundaries:

- Perception reports factual evidence.
- Context may establish that a condition has persisted or changed meaning over
  time.
- Context does not decide whether ARGUS should communicate.
- Attention identifies the concern currently claiming cognitive focus.
- Judgement owns behavioural significance.
- `AttentionTarget.Safety` currently represents a bounded accepted safety
  concern, not a general danger score.
- `AttentionTarget.ShipCondition` represents a noteworthy operational condition
  without automatically making it an emergency.
- Mission Control orchestrates live inputs and exposes diagnostics but does not
  own cognition.
- Communication and future Voice remain downstream.
- Silence remains valid.
- Brain First / Model Last remains mandatory.

Important interpretation limits:

The 10-second overheating threshold is an ARGUS contextual threshold.

It is not an Elite Dangerous danger threshold and must not be presented as one.

Repeated `HeatWarning` journal events are not a reliable clock.

Event count must not be used as elapsed-time evidence.

Overheating does not automatically justify Guardian behaviour.

Overheating does not grant authority to deploy a heatsink.

Future heatsink recommendation or execution must consider actual capability,
remaining resources, operational circumstances and Commander authority.

ARGUS still does not possess a general ship-danger model.

Current unresolved limitations include:

- several simultaneous independent ship-condition concerns are not yet
  generally arbitrated;
- hull, module, oxygen, shields and other condition evidence have not earned a
  general autonomous significance model;
- Commander availability remains primarily Activity-derived;
- autonomous communication currently reaches developer diagnostics rather than
  completed Commander-facing autonomous Expression / Voice;
- the semantic reason for two judgements sharing the same attention target is
  not yet carried far enough downstream for future Expression to distinguish,
  for example, initial overheating from sustained overheating;
- a transient missing `Status.json` snapshot still requires an explicit
  regression scenario at the orchestration/context boundary.

Immediate next engineering work:

First define and regression-test the semantics of a transient missing Status
snapshot.

A failed Status read means:

    current fact unavailable

It must not silently mean:

    low fuel cleared
    overheating cleared
    thermal episode definitely ended

The implementation choice must follow the accepted scenario rather than
inventing a convenient assumption.

In particular, review the interaction between:

- `_previousEliteStatus`;
- `AutonomousAttentionResolver`;
- thermal episode state;
- a `null` result from `EliteStatusReader`.

Do not refactor this path until the regression scenario states the required
behaviour.

After that reliability boundary is secured, review the autonomous semantic
handoff into Judgement.

Thermal onset and sustained thermal persistence may both currently resolve to:

`AttentionTarget.ShipCondition`

but future Expression must not be forced to invent why ARGUS decided the
condition mattered.

Preserve semantic cause through ARGUS-owned cognition before expanding
Commander-facing autonomous Expression.

Do not begin broad Voice work yet.

Do not add another telemetry source merely because Elite exposes it.

Do not implement NavRoute merely because research exists.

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

Connect speech to ARGUS understanding rather than directly to journal events.

Targets include:

- Meaningful greetings.
- Contextual travel chatter.
- Exobiology sample callouts such as "One of three."
- Natural state announcements.

Reason for deferral:

The first CONSTRUCTION and CONTEXT foundations now exist.

The remaining gate is not basic plumbing.

ARGUS must deepen Judgement before Voice becomes another communication channel.

Voice should consume an ARGUS-owned semantic decision about whether and what to
communicate. It must not create a parallel assistant or give the
personality-bearing generative model authority to determine ARGUS's answer.

Reconsider when:

Roadmap step 3 — Deepen Judgement — has established a sufficiently useful and
tested decision boundary for natural spoken communication to consume.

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