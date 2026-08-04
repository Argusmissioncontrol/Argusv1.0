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


---

# Operation COGNITION — ACTIVE

Goal:

Deepen ARGUS Judgement so autonomous behaviour is driven by understood
significance, timing, relevance and competing concerns rather than direct
telemetry-to-speech rules.

Current proven capability:

ARGUS now has live-proven autonomous communication restraint and a first
autonomous Guardian safety path.

Current proven paths include:

    non-critical observation
        +
    Commander availability
        ↓
    Defer or Communicate

and:

    verified LowFuelWarning
        ↓
    Safety attention
        ↓
    Judgement
        ↓
    Interrupt / Guardian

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
- Wired the proven autonomous safety path into the live Mission Control polling
  integration without giving Mission Control ownership of Judgement.
- Hardened `EliteStatusReader` against transient file locks, empty writes and
  incomplete JSON.
- Reproduced the live Status-file sharing failure and verified the hardened
  reader against subsequent live Elite operation.
- Live verified low-fuel Safety → Interrupt → Guardian judgement.
- Live verified no repeated warning while the condition remained active.
- Live verified clear → re-trigger lifecycle.
- Verified regression checkpoint:
  - 87 total tests;
  - 87 passed;
  - 0 failed.

Established boundaries:

- Perception reports factual evidence.
- Context/Understanding converts evidence into judgement-relevant meaning.
- Availability represents non-critical communication suitability.
- Attention identifies the primary concern.
- Judgement decides behavioural response.
- Mission Control exposes diagnostics but does not own cognition.
- Communication and future Voice remain downstream.
- Safety significance does not justify bypassing Brain First / Model Last.

Current limitation:

`AttentionTarget.Safety` is currently a bounded accepted safety concern.

ARGUS does not yet model:

- safety severity;
- several competing safety concerns;
- deteriorating ship condition as one combined situation;
- duplicate-warning suppression against existing Elite UI/COVAS output;
- richer operational workload beyond current Activity-derived availability.

Next:

- Define the smallest accepted scenario for autonomous significance/arbitration
  during a deteriorating ship condition.
- Use scenario need to decide whether heat, hull, module, fuel-rate or other
  evidence earns implementation.
- Do not add warning telemetry merely because Elite exposes it.
- Prefer one meaningful ARGUS judgement over several independent warning
  narrations.
- Keep Voice deferred until ARGUS-owned Judgement determines whether and what
  should be communicated.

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