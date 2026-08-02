# ARGUS Session State

---

## Status

🟢 Stable engineering checkpoint.

Operation CONSTRUCTION has completed its first major architectural objective.

ARGUS now has explicit ownership boundaries between journal reconstruction,
authoritative Commander state, persistent exobiology knowledge and briefing
presentation.

The confirmed Mission Control conversation-layout defect is also fixed.

The next architectural operation is CONTEXT.
---

## Current Branch

`feature/argus-core`

## Last Clean Pushed Checkpoint

`7df4930` — `fix: restore exobiology persistence across ARGUS restarts`

At that checkpoint:

- local and remote branches were synchronized;
- working tree was clean;
- build succeeded;
- 35 automated Core tests passed.

The working tree has changed since that checkpoint as part of the current
cleanup operation.

---

# Current Operation

## Operation CONTEXT — NEXT

Operation CONSTRUCTION established the state/knowledge/presentation boundaries
required before ARGUS begins modelling situations.

Next engineering direction:

1. Begin Operation CONTEXT.
2. Wake the intentional `Situation.cs` breadcrumb at an earned architectural
   seam.
3. Teach ARGUS to represent what is happening, not merely which journal event
   occurred.
4. Keep Context dependent on semantic Commander state rather than journal or UI
   strings.
5. Reconsider broader journal coverage only through explicit, tested ownership
   paths.

Do not treat this ordering as a rigid waterfall.

Journal coverage may expand after CONSTRUCTION where ownership is explicit and
tested. VOICE remains gated on a useful CONTEXT model. OVERLAY already exists
and continues to mature as a presentation consumer.

## Operation PERSISTENCE II

Status: COMPLETE.

The previous restart-recovery implementation used:

`maximumJournalCount: 2`

That was sufficient for the original live test but did not represent the actual
persistence requirement.

ARGUS must be able to recover the newest relevant persistent exobiology
knowledge even when that evidence exists more than two Elite journal files in
the past.

### Current behaviour

Journal history discovery now:

1. Starts at the newest Elite journal.
2. Searches backward through journal files.
3. Stops after including the newest journal containing `ScanOrganic`.
4. Returns the selected journal history in chronological order.
5. Allows normal reconstruction to recover the newest relevant biological
   knowledge.

Production no longer depends on an arbitrary two-journal limit.

### Regression coverage

Verified:

- biological evidence can be recovered across multiple newer journals;
- historical 2/3 progress reconstructs correctly;
- completed 3/3 progress remains completed;
- newer biological species/progress takes precedence over older biological
  history;
- older biological history beyond the newest relevant biological journal is
  not unnecessarily included.

Current Core regression result:

**39 tests passed, 0 failed.**

Build: GIG.

Tests: GIG.

---

# Repository Cleanup

Completed:

- `before-stateless.txt` removed.
- `after-stateless.txt` removed.
- Confirmed `build.log` is not tracked.
- VS Code default build task now builds the authoritative solution:
  `src/Argus.slnx`.
- Added an explicit ARGUS Core test task.
- `docs/GIT_WORKFLOW.md` now records the working repository ZIP/archive command.
- `docs/TODO.md` has been replaced with an actionable engineering backlog.
- README has been expanded into an actual project entry point.

Do not restore investigation artifacts merely for historical reference.
Git history already provides that history.

---

# Current Architecture

## Journal

Journal infrastructure belongs to `Argus.Core`.

Relevant components include:

- `JournalLocator`
- `JournalReader`
- `JournalHistoryReader`

`JournalLocator` no longer belongs to Mission Control presentation/services.

Historical journal recovery exists to reconstruct relevant knowledge across
ARGUS restarts.

---

## State

`CommanderState` represents authoritative semantic Commander/game state.

Cognition consumes structured state directly.

Do not create parallel state inside Mission Control.

Do not use `CommanderBriefing` presentation strings as cognitive truth.

### Reconstruction ownership

`CommanderStateReconstructor` owns reconstruction of authoritative
`CommanderState` from journal history.

It owns:

- reverse journal replay,
- journal-event dispatch and interpretation,
- reconstruction completion policy,
- activity-resolution bookkeeping,
- semantic state mutation during reconstruction.

`CommanderBriefingService` no longer owns journal interpretation.

It is now a thin coordinator:

1. request reconstructed state from `CommanderStateReconstructor`,
2. project the per-build `CommanderBriefing`,
3. preserve and restore longer-lived knowledge through `CommanderKnowledge`,
4. expose the authoritative resulting `CommanderState`.

`CommanderKnowledge` owns selected semantic knowledge that must survive
individual reconstruction passes. Current persistent knowledge includes
exobiology species and sample progress.

`CommanderBriefingProjector` owns the transformation from semantic
`CommanderState` into presentation-facing `CommanderBriefing` values.

The ordering inside `CommanderBriefingService.Build()` is intentional:

1. reconstruct state,
2. project the per-build briefing,
3. preserve/restore longer-lived knowledge.

Do not move knowledge restoration before briefing projection without
reconsidering the existing no-state-leak contract.

---

## CommanderBriefingService

`CommanderBriefingService` remains a responsibility hotspot.

It currently participates in several concerns including:

- journal-event interpretation;
- state reconstruction;
- state mutation;
- persistent exobiology knowledge;
- briefing/presentation projection.

Do not add broad new journal-event capability to this service before Operation
CONSTRUCTION.

Persistent knowledge, reconstruction and presentation need clearer ownership.

---

## Cognition

Current Cognition areas include:

- Understanding
- Information
- Judgement
- Communication
- Concepts
- `CognitivePipeline`

These currently represent real implemented responsibilities.

The filesystem is not doctrine.

Do not create additional Cognition folders merely because an architectural noun
exists.

`Concepts/` should continue to be watched for junk-drawer growth, but should not
be reorganized without an earned ownership boundary.

---

## Situation

`Situation.cs` remains an intentional placeholder for future Operation CONTEXT.

Its breadcrumb comments are deliberate.

Do not remove it as dead code and do not prematurely implement CONTEXT during
the cleanup gate.

---

# Proven Cognition

ARGUS has completed the FIRST CONTACT vertical slice.

Live cockpit proof established:

Commander language
→ CognitivePipeline
→ Understanding
→ authoritative CommanderState
→ information/judgement
→ Communication
→ Mission Control response

Examples already proven include:

`how many samples left?`

with known biological progress producing contextual answers such as:

`One sample remaining.`

Operational cognition has also been proven with contextual docking behaviour.

Mission Control must remain presentation/orchestration rather than becoming the
owner of request meaning or operational judgement.

---

# Proven Persistence

Exobiology state has been live verified across:

- unrelated state changes;
- Elite shutdown;
- Elite restart;
- ARGUS restart.

A live 2/3 biological sample state successfully reconstructed after ARGUS
restart and produced:

`One sample remaining.`

Operation PERSISTENCE II subsequently removed the arbitrary two-journal recovery
limit and added regression coverage for deeper history.

---

# Mission Control

Mission Control currently provides:

- ARGUS Eye presentation;
- Commander text input;
- conversation history;
- cognition integration;
- journal polling/orchestration;
- briefing/state presentation.

`MainWindow.xaml.cs` is now a responsibility hotspot.

Do not expand its responsibilities casually.

A future cleanup should extract responsibilities only when a clear ownership
boundary has been established.

---

# Resolved Presentation Defect

## Conversation transcript/input overlap

The confirmed Mission Control conversation-layout defect is fixed.

Changes:

- conversation history now reserves bottom space so transcript content does not
  render underneath the Commander input overlay;
- the input overlay position was adjusted downward for better visual alignment;
- live validation confirmed the transcript and input no longer overlap.

The fix is presentation-only and does not alter cognition behaviour.

Build and tests remained green after the change.
---

# Eye Status

The ARGUS Eye has an established visual identity and semantic presentation
architecture.

Operation AWAKENING startup choreography is considered intentional and should
not be casually replaced.

`EyeControl.xaml.cs` is large, but size alone is not justification for
refactoring it during the current cleanup.

Do not perform opportunistic Eye restructuring while fixing unrelated Core or
Mission Control issues.

Future visual work should preserve the established Eye identity.

---

# Deferred Work

Deferred work is tracked in `docs/TODO.md`.

Major deferred operations include:

- Operation CONSTRUCTION
- Operation CONTEXT
- expanded journal coverage
- Operation VOICE
- broader OVERLAY development
- Operation PERSONALITY
- ARGUS session launcher

Deferral must remain intentional.

Each deferred capability should have a reason and a condition for
reconsideration in the active backlog.

---

# Development Routine

For code changes:

EDIT
→ SAVE
→ CHECK IDE DIAGNOSTICS
→ BUILD
→ TEST
→ GIG

Authoritative solution build:

`dotnet build ./src/Argus.slnx`

Authoritative Core test command:

`dotnet test ./tests/Argus.Core.Tests/Argus.Core.Tests.csproj`

VS Code `Ctrl+Shift+B` is configured to build the solution rather than only the
Mission Control project.

---

# End-of-Session Protocol

Before ending an ARGUS coding session:

1. Build the authoritative solution.
2. Run the Core regression suite.
3. Update this Session State with:
   - current branch;
   - completed work;
   - architectural decisions;
   - known issues;
   - exact next step;
   - build/test status.
4. Run `git status`.
5. Review all staged changes.
6. Commit with a descriptive message.
7. Push.
8. Verify local and remote branch state.

Do not leave the next Mission Control dependent on chat history.

---


## Documentation Reconciliation

Status: COMPLETE.

The Doctrine continuity package has been audited and reconciled.

Completed:

- removed stale implementation/progress material from enduring doctrine;
- clarified the Doctrine directory as the Mission Control continuity package;
- separated current state, roadmap, historical record, research and doctrine responsibilities;
- preserved CARTOGRAPHER as a frozen architectural study;
- preserved CARTOGRAPHER research as its historical investigation record;
- formalized CORTEX_PROGRESS as the proven cognitive competency ledger;
- removed empty COGNITIVE_SESSIONS.md and SCRATCHPAD.md;
- classified COMMANDER_LOG.md as historical development record;
- reconciled Architecture with CARTOGRAPHER knowledge semantics;
- reconciled CORTEX, Judgement, Personality, Design and Flight Manual responsibility boundaries.

Documentation should now distinguish clearly between enduring principles, current
engineering state, future direction, historical development and research.

# Next Exact Step

Fix the confirmed Mission Control conversation transcript/input overlap defect.

Do not begin Operation CONSTRUCTION until that presentation defect is resolved
and the resulting checkpoint is green.

After the UI defect is resolved:

Begin **Operation CONSTRUCTION**.

Primary CONSTRUCTION objective:

Separate reconstruction, persistent knowledge and presentation responsibilities
that currently accumulate inside `CommanderBriefingService`.

Do not expand journal coverage before that boundary is established.