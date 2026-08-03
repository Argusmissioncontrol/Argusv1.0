# ARGUS Session State

---

## Document Purpose

This document records one current engineering reality.

It is deliberately volatile.

It should tell a new Mission Control:

- where the repository is;
- what has actually been implemented;
- what has been verified;
- what is currently unfinished;
- what the exact immediate next step is.

Do not append a second current state beneath this one.

Rewrite this document whenever the checkpoint materially changes.

Historical development belongs in Git history, `COMMANDER_LOG.md`, frozen
research records and the Roadmap.

---

# Current Repository Checkpoint

Branch:

`feature/argus-core`

Current HEAD:

`33193a2` — `feat: add developer diagnostic console`

At the beginning of the current documentation-reconciliation checkpoint:

- `HEAD` and `origin/feature/argus-core` were synchronized at `33193a2`;
- the working tree was intentionally dirty with current engineering and
  documentation work;
- authoritative solution build: GREEN;
- Core regression suite: **73 total, 73 passed, 0 failed**.

The current uncommitted work must not be treated as safely checkpointed until it
has passed the full end-of-session protocol and been committed and pushed.

---

# Current Engineering State

ARGUS has progressed beyond the original first CONTEXT vertical slice.

The current working implementation now includes a live path spanning:

    Elite journal / Status.json
        ↓
    Perception
        ↓
    authoritative State and observed Activity
        ↓
    Context
        ↓
    Judgement
        ↓
    diagnostic / presentation integration

The current work remains deliberately bounded.

It does not represent a complete implementation of every CORTEX responsibility
or every future gameplay domain.

---

# Operation CONSTRUCTION

## Status

First major architectural objective: **COMPLETE**

CONSTRUCTION established clearer ownership between:

- historical journal reconstruction;
- authoritative Commander State;
- persistent semantic Knowledge;
- presentation-facing briefing projection.

Current established responsibilities include:

### `CommanderStateReconstructor`

Owns reconstruction of authoritative semantic Commander State from journal
history.

### `CommanderKnowledge`

Owns selected longer-lived semantic knowledge that must survive individual
reconstruction passes.

Current proven persistent domain:

- exobiology species and sampling progress.

Persistent Knowledge does not automatically define current Activity.

### `CommanderBriefingProjector`

Owns transformation from semantic Commander State into presentation-facing
briefing values.

### `CommanderBriefingService`

Acts as coordinator around reconstructed State, projection and longer-lived
Knowledge.

It should not silently reacquire journal interpretation, cognitive Judgement or
presentation ownership.

CONSTRUCTION is not interpreted as "finished architecture forever."

Its completed objective was establishing the first major responsibility split
needed for continued cognitive development.

---

# Operation CONTEXT

## Status

**ACTIVE AND LIVE-PROVEN**

The first contextual Situation remains:

`ReturnedToShip`

It is established from:

    previous State: OnFoot
        +
    Observation: Embark
        +
    current State: InShip
        ↓
    Situation: ReturnedToShip

Context relies on authoritative semantic State rather than attempting to
reinterpret raw occupancy evidence independently.

Context does not decide whether ARGUS should react.

That responsibility belongs to Judgement.

---

# ContextResolution

`ContextResolution` now carries:

- `Situation`;
- `RelevantActivity`.

Current contract:

    SituationType? Situation
    CommanderActivity RelevantActivity

Relevant Activity uses fresh observed Activity when available.

When fresh Activity is Unknown, Context may retain the previous authoritative
Activity when it remains relevant.

Regression coverage verifies:

- `ReturnedToShip` after Biological Sampling retains BiologicalSampling as
  relevant Activity;
- fresh observed Activity overrides older Activity;
- existing negative Situation cases remain protected.

This is a richer Context boundary than the original first vertical slice.

---

# Context → Judgement Boundary

## Status

**IMPLEMENTED AND REGRESSION TESTED**

`JudgementEngine` now accepts a `ContextResolution`.

The currently proven `ReturnedToShip` path deliberately resolves to:

- Outcome: `Observe`;
- Behaviour: `Observer`;
- ShouldCommunicate: `false`;
- RequiresImmediateAttention: `false`.

Dedicated regression coverage verifies:

`Evaluate_ReturnedToShipWithoutAdditionalSignificance_ObservesWithoutCommunicating`

This establishes an important responsibility boundary:

> Context may identify a meaningful circumstance without deciding that ARGUS
> should speak.

Judgement determines significance.

Silence remains a valid result.

---

# SCAVENGER Extraction State

SCAVENGER is a source of proven parts, not an alternative ARGUS architecture.

Current extraction state:

## A1 — Exobiology Value Catalogue

**EXTRACTED**

Current implementation includes:

`ExobiologyValueCatalogue`

This provides deterministic exobiology value knowledge without making the
catalogue an owner of cognition or gameplay truth.

## A2 — Organic Sampling Lifecycle

**EXTRACTED AND LIVE VERIFIED**

The current exobiology lifecycle distinguishes persistent biological Knowledge
from current Activity.

Unfinished sampling knowledge may survive after the Commander stops actively
sampling.

## A3 — Status.json Perception

**EXTRACTED, REGRESSION TESTED AND LIVE VERIFIED**

Current implementation includes:

- `EliteStatusReader`;
- `EliteStatusParser`;
- `EliteStatus`;
- `StatusPerception`.

`Status.json` is now an established live evidence source alongside the journal.

## A4 — Genetic Sampler Evidence

**EXTRACTED, REGRESSION TESTED AND LIVE VERIFIED**

Current implementation includes:

`ActivityInterpreter`

Genetic Sampler evidence may establish:

`CommanderActivity.BiologicalSampling`

when supported by current Status evidence.

An unarmed state does not automatically invent another specialised Activity.

## A5 — NavRoute

**TAGGED — NOT IMPLEMENTED**

NavRoute remains available research.

It is not automatically the next capability.

## A6 — Additional Sidecars

**TAGGED — IMPLEMENT ONLY WHEN EARNED**

Do not add sidecars merely because Elite exposes them.

ARGUS architecture determines what evidence a capability requires.

SCAVENGER provides proven parts when those needs arise.

---

# Current Status.json Runtime Integration

Mission Control currently integrates live Status processing into its polling
path.

Current flow includes:

    EliteStatusReader
        ↓
    EliteStatusParser
        ↓
    StatusPerception
        ↓
    Observation
        ↓
    ActivityInterpreter
        ↓
    ContextResolver
        ↓
    JudgementEngine

The runtime preserves previous Status evidence so meaningful changes may be
observed.

Fresh interpreted Activity is supplied to Context.

When no fresh recognised Activity exists, current logic may retain relevant
previous Activity rather than inventing a new one.

This runtime integration is part of the current uncommitted working tree.

---

# Reconstruction Changes in Current Working Tree

`CommanderStateReconstructor` has also changed beyond the last pushed
checkpoint.

Current verified changes include:

- `LoadGame` may resolve Activity to `Idle` when no stronger Activity has
  already been reconstructed;
- JSON string retrieval now explicitly rejects non-string values rather than
  treating every property as a valid string.

These changes are covered by the current green regression checkpoint but remain
part of the uncommitted working tree until the final checkpoint is created.

---

# Developer Diagnostics

Developer diagnostic capability now exists at the pushed checkpoint
`33193a2`.

Current working integration emits diagnostic information for the developing
Context/Judgement path, including forms such as:

    CTX > <Situation> | Activity=<RelevantActivity>

and:

    JUDGE > <Outcome> | Communicate=<true/false>

Diagnostics are development tooling.

They are not Commander-facing ARGUS communication.

Cognition should remain independent of presentation-specific diagnostic
surfaces.

---

# Mission Control

Mission Control remains presentation and orchestration.

It currently participates in responsibilities including:

- Eye / Sensor presentation;
- Commander text interaction;
- conversation history;
- journal polling;
- Status polling;
- cognition integration;
- briefing/state presentation;
- developer diagnostics.

Mission Control must not become authoritative Commander truth or the owner of
Understanding and Judgement merely because runtime integration currently passes
through it.

`MainWindow.xaml.cs` remains a responsibility hotspot.

Do not extract responsibilities merely because the file is large.

Extract when an ownership boundary has earned implementation.

---

# Proven Cognition

ARGUS has proven more than request/response plumbing.

Established bounded cognition includes:

- contextual Commander questions against authoritative State;
- exobiology progress responses such as `One sample remaining`;
- contextual docking behaviour;
- `ReturnedToShip` Context resolution;
- preservation of relevant Activity through Context;
- Context entering Judgement without automatically producing speech.

`CORTEX_PROGRESS.md` remains the specialist ledger for cognitive competencies
that have formally earned that status.

Do not automatically promote every working pipeline connection into a new
competency.

---

# Proven Persistence

Persistent exobiology recovery no longer depends on an arbitrary fixed number
of recent journal files.

Journal-history discovery searches backward until the newest journal containing
relevant `ScanOrganic` evidence has been included and returns selected history
chronologically for reconstruction.

Verified behaviour includes:

- recovery of historical 2/3 sampling progress;
- completed 3/3 progress remaining complete;
- newer species/progress taking precedence over older biological state;
- biological evidence surviving Elite and ARGUS restart scenarios.

Persistence and current Activity remain different responsibilities.

---

# Brain First. Model Last.

This is now a non-negotiable project invariant.

ARGUS determines the semantic answer through ARGUS-owned cognition before the
personality-bearing generative language model is invoked.

The generative model is primarily downstream Expression machinery.

It may render an established ARGUS meaning naturally.

It does not independently own:

- authoritative State;
- persistent Knowledge or Memory;
- Understanding;
- Judgement;
- behavioural authority;
- intended action;
- identity;
- the semantic answer.

The Commander must never receive a general-purpose model's answer disguised as
ARGUS's answer.

> **ARGUS thinks. The model expresses.**

The Mushroom Pie Flight Manual scenario explicitly protects this boundary.

---

# Documentation Reconciliation

## Status

**IN PROGRESS — FINAL CONSOLIDATION PASS**

The documentation package has undergone a full evidence-led audit.

Current canonical/groomed documents include:

- `README.md`;
- `ARGUS.md`;
- `Architecture.md`;
- `Roadmap.md`;
- `CORTEX_ARCHITECTURE.md`;
- `ARGUS_JUDGEMENT.md`;
- `ARGUS_FLIGHT_MANUAL.md`;
- `ARGUS_DESIGN.md`;
- `GIT_WORKFLOW.md`.

Current documentation work has:

- rebuilt README as the Mission Control front door;
- established explicit document ownership and lifecycle categories;
- introduced continuity-maintenance rules;
- reconciled CORTEX with whole-system Architecture;
- reconciled Judgement and Flight Manual with Brain First / Model Last;
- strengthened Mushroom Pie as an architectural boundary acceptance test;
- consolidated duplicated visual doctrine;
- preserved SCAVENGER provenance;
- identified frozen historical records that should remain untouched.

Superseded consolidation donors retired after final cross-document
verification:

- `ARGUS_CONTEXT.md`;
- `Architecture_Principles.md`;
- `ARGUS_PERSONALITY.md`.

The surviving continuity package now owns the active architectural,
behavioural, visual and project identity responsibilities.

Historical reasoning remains available through Git history.

---

# Documentation Lifecycles

Current package model:

## Canonical

Must describe current ARGUS.

## Specialist

Maintained when the owned specialist domain changes.

## Operational

Maintained when development procedure changes.

## Frozen

Preserved as historical evidence and not rewritten to appear current.

Current implementation truth belongs here in `SESSION_STATE.md`.

Accepted active and intentionally deferred obligations belong in `TODO.md`.

---

# Current Known Cleanup

Before the final checkpoint:

- review formatting introduced during active Context/Judgement edits;
- resolve `git diff --check` findings;
- ensure files end with normal newlines where required;
- review every modified, added and deleted file;
- ensure no investigation artifact is accidentally staged;
- complete final documentation consistency review;
- retire superseded donor documents only after replacement is confirmed;
- update TODO if final repository verification changes any active/deferred
  obligation.

Formatting cleanup must not be used as an excuse for unrelated refactoring.

---

# Current Validation

Verified during the present reconciliation session:

Branch:

`feature/argus-core`

HEAD before final consolidation commit:

`33193a2` — `feat: add developer diagnostic console`

Remote state at that checkpoint:

`HEAD` and `origin/feature/argus-core` synchronized.

Authoritative build:

**GREEN / GIG**

Core regression suite:

**73 total**
**73 passed**
**0 failed**

Working tree:

**DIRTY BY DESIGN**

The dirty tree contains current implementation and documentation work that has
not yet been committed.

---

# Immediate Next Step

Finish the current documentation/repository reconciliation before beginning new
product capability.

The exact sequence is:

1. Save this rebuilt `SESSION_STATE.md`.
2. Reconcile `TODO.md` against the verified current implementation state.
3. Perform the final cross-document consistency check.
4. Retire only confirmed superseded donor documents.
5. Run:
   - `git diff --check`
   - `git status`
6. Review all modified, added and deleted files deliberately.
7. Run the authoritative solution build.
8. Run the authoritative Core regression suite.
9. Update this Session State if the final validation result differs from the
   checkpoint recorded above.
10. Stage deliberately.
11. Commit with a descriptive consolidation/checkpoint message.
12. Push.
13. Verify local and remote branch state.

Do not begin another implementation operation before this checkpoint is safely
committed and pushed.

---

# Next Engineering Direction After Consolidation

Do not infer the next engineering operation from stale historical Session State.

The following work is already complete or underway and must not be incorrectly
restarted:

- the first major CONSTRUCTION responsibility split;
- the first CONTEXT vertical slice;
- `ReturnedToShip`;
- Context → Judgement integration;
- SCAVENGER A1 through A4 extraction;
- Status.json / Genetic Sampler Perception.

A5 NavRoute remains research and is not automatically next.

The exact next product-engineering objective must be selected from the
reconciled `TODO.md` and Roadmap after this consolidation checkpoint.

The next operation should be chosen because ARGUS architecture and product need
earn it, not because an old document once listed it as future work.

---

# Handover Rule

This document must leave the next Mission Control able to answer:

    where ARGUS is
        ↓
    what was just completed
        ↓
    what remains unresolved
        ↓
    what happens next
        ↓
    where the evidence lives

If it cannot do that, rewrite it before handover.

Do not make the Commander reconstruct the present from conversation history.