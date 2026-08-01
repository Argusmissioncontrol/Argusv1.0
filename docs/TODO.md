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

## 3. Documentation reconciliation — IN PROGRESS

Bring project documentation into agreement with the actual implementation.

Required:

- Replace the obsolete historical TODO with this actionable backlog.
- Update README to describe the current ARGUS architecture and maturity.
- Update SESSION_STATE with the current operation and exact next step.
- Reconcile roadmap/history documents where they incorrectly describe
  completed work as future work.

## 4. Conversation UI defect — FIX NOW

Confirmed live defect:

As conversation history grows, transcript content can render/scroll beneath the
conversation input overlay.

Fix the layout/scroll boundary without expanding MainWindow responsibilities.

---

# Operation CONSTRUCTION — NEXT ARCHITECTURAL PRIORITY

Goal:

Make responsibilities in the ARGUS brain explicit before adding additional
journal capabilities.

Current concern:

`CommanderBriefingService` still combines too many responsibilities, including
journal-event interpretation, state mutation, reconstruction, persistent
knowledge and briefing projection.

Required direction:

Journal
    ↓
Observation
    ↓
State
    ↓
Context
    ↓
Understanding
    ↓
Communication

Work:

- Separate journal reconstruction from persistent ARGUS knowledge.
- Separate state mutation from briefing/presentation projection.
- Reduce `CommanderBriefingService` until its responsibility is obvious.
- Preserve `CommanderState` as the owner of current truth.
- Keep Cognition dependent on semantic state rather than UI strings.
- Add regression tests around extracted boundaries before expanding journal
  coverage.

Reconsider additional journal events only after this responsibility split is
stable.

---

# Operation CONTEXT — JUSTIFIED LATER

Wake up `Situation`.

Goal:

Teach ARGUS what is happening, not merely what event happened.

`Situation.cs` is currently an intentional breadcrumbed placeholder.

Begin CONTEXT after Operation CONSTRUCTION provides a clean state/knowledge
boundary.

---

# Foundational Journal Coverage — DEFERRED

Candidate events:

- LoadGame
- FSDTarget
- ApproachBody / LeaveBody refinements
- Scan
- SAASignalsFound
- MissionAccepted
- Cargo
- UnderAttack
- ShieldState
- HullDamage

Reason for deferral:

Adding event coverage before Operation CONSTRUCTION would increase the
responsibility and complexity of the existing reconstruction service.

Reconsider when:

Operation CONSTRUCTION is complete and new observations have an explicit,
tested ownership path.

---

# Operation VOICE — DEFERRED

Connect speech to ARGUS understanding rather than directly to journal events.

Targets include:

- Meaningful greetings.
- Contextual travel chatter.
- Exobiology sample callouts such as "One of three."
- Natural state announcements.

Reason for deferral:

Semantic state, context and cognition should be stable before voice becomes
another consumer.

Reconsider when:

CONSTRUCTION and the first useful CONTEXT model are stable.

---

# Operation OVERLAY — PARTLY DELIVERED

ARGUS already has Mission Control, the Eye and an interactive conversation
surface.

Immediate work is limited to confirmed defects such as the transcript/input
overlap.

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