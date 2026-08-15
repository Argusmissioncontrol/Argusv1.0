# ARGUS Current Session State

---

## Document Purpose

This document records one current engineering reality.

It is deliberately volatile.

It should tell a new Mission Control:

- where the repository is;
- what has actually been implemented;
- what has been verified;
- what remains unfinished;
- what the exact immediate continuation point is.

Historical implementation detail belongs in Git history, specialist records,
research archives and the Roadmap.

Truth outranks fluency.

Unknown outranks invention.

Brain first.

Model last.

---

# Current Repository Checkpoint

Current working branch:

`refactor/repository-structure`

Current pushed structural implementation checkpoint:

`45be3e4 - refactor: retire obsolete repository placeholders`

That structural checkpoint was verified local and upstream identical at:

`45be3e411f66df033c0c10818bff4d0f5b931501`

The tracked working tree is clean.

Four deliberate untracked evidence / research artifacts remain at repository
root:

- `ARGUS_SOURCE_BUNDLE.txt`;
- `argus-live-console.txt`;
- `cartography-manifest.csv`;
- `cartography-mine.jsonl`.

Do not stage these casually.

Do not use:

`git add .`

while these files are present.

---

# Current Verification

Core regression:

**580 / 580 GREEN / GIG**

Complete Windows solution build:

**GREEN / GIG**

The final repository-structure cleanup was verified after all physical moves,
legacy removal and placeholder retirement.

The current structural checkpoint is therefore:

**IMPLEMENTED / REGRESSION TESTED / FULL-BUILD VERIFIED / PUSHED**

---

# Repository Structure Refactor

The repository-ownership audit is complete.

The previous `src/Argus.Core` root had accumulated unrelated production
responsibilities as the architecture matured.

The test-project root had accumulated corresponding structural drift.

The refactor preserved behaviour and intentionally left existing C# namespaces
unchanged.

Current `Argus.Core` physical responsibility homes are:

    Briefing/
    Cognition/
    Exobiology/
    Galaxy/
    Journal/
    Knowledge/
    State/
    Telemetry/
    ThirdParty/

The Core production root now contains no stray `.cs` files.

The Core test root now contains no stray `.cs` files.

Tests mirror production responsibility where practical.

## State

Commander State and reconstruction files now live under:

`src/Argus.Core/State/`

Matching reconstruction tests live under:

`tests/Argus.Core.Tests/State/`

## Knowledge

Persistent Knowledge owners now live under:

`src/Argus.Core/Knowledge/`

Matching direct Knowledge tests live under:

`tests/Argus.Core.Tests/Knowledge/`

## Exobiology

Specialist deterministic exobiology rules, catalogues, value and occurrence
logic now live under:

`src/Argus.Core/Exobiology/`

Matching specialist tests live under:

`tests/Argus.Core.Tests/Exobiology/`

## Galaxy

Galactic region domain logic now lives under:

`src/Argus.Core/Galaxy/`

## Briefing

Presentation-facing Commander briefing projection / service logic now lives
under:

`src/Argus.Core/Briefing/`

Matching tests live under:

`tests/Argus.Core.Tests/Briefing/`

## Existing responsibility alignment

Previously established Cognition, Journal and Telemetry production homes were
retained.

Misplaced tests were moved so they now align with those responsibilities.

`SituationType` remains live and now resides under:

`src/Argus.Core/Cognition/Concepts/`

---

# Retired Structural Archaeology

`Situation.cs` was proven unused through repository reference checks and was
removed.

The complete solution continued to build and all 580 Core tests remained green
after removal.

The following speculative empty project-boundary placeholders were retired because no
current capability or project dependency justified them:

- `Argus.Data`;
- `Argus.Elite`.

This does not prohibit a future persistence or Elite-integration boundary.

Such a boundary must be created only when a concrete capability earns it.

The old `Argus.Modules.Exobiology` placeholder boundary was also retired.

Its historical field evidence was preserved intact at:

`docs/Research/EXOBIOLOGY_FIELD_LOG.md`

The historical sentence inside that field log referring to preserving
`Argus.Modules.Exobiology` remains historical evidence and was not rewritten to
pretend the earlier architectural intent never existed.

All obsolete tracked `.gitkeep` scaffolding was removed.

The locally generated Mission Control `_wpftmp.csproj` observed during the
audit is ignored build machinery, not tracked repository ownership.

---

# Permanent Repository-Structure Guardrail

`docs/GIT_WORKFLOW.md` now requires Mission Control to refresh the live Git
repository map at the start of an engineering session before proposing or
creating files.

Repository structure is part of engineering continuity.

New files must be placed according to established responsibility ownership.

If no truthful existing home exists, ownership must be decided deliberately
rather than defaulting to a project root.

Do not perform opportunistic mass restructuring during unrelated capability
work.

---

# Current Implemented Cognitive Position

ARGUS remains Brain-first.

Authoritative State, persistent Knowledge, Context, Understanding, Judgement,
behavioural intent and semantic answers remain ARGUS-owned.

Mission Control remains presentation / orchestration.

A generative model remains downstream Expression machinery.

Capability does not automatically grant authority.

The Commander remains the protagonist.

Current significant implemented capability includes:

- bounded authoritative Commander State reconstruction;
- body and system biological Understanding;
- biological curiosity restraint;
- broad FSS signal-family Understanding;
- bounded FSS behavioural significance and silence;
- autonomous attention arbitration;
- objective-aware FSS Judgement;
- explicit session-scoped continuing Commander objective;
- persistent completed unsold exobiology holdings Knowledge;
- deterministic expected catalogue base valuation where coverage is complete;
- deterministic Commander information answers for current unsold exobiology
  holdings;
- current Genetic Sampler state kept separate from persistent completed
  holdings.

Current continuing Commander objective values include:

- `Unknown`;
- `OpenExploration`;
- `BiologicalSearch`.

Continuing objective remains separate from operational `CommanderIntent`.

Objective is established from explicit Commander evidence.

It is not inferred merely from equipment, Activity or recent telemetry.

---

# MaterialCollected Reconstruction Truth Boundary

The previously corrected reconstruction rule remains current:

    MaterialCollected
        ->
    acquisition evidence

    MaterialCollected
        !=
    authoritative proof of MaterialProspecting

`CommanderStateReconstructor` does not resolve historical Activity from
`MaterialCollected` alone.

It also does not stop reverse reconstruction at that event, allowing older
stronger evidence to establish Activity.

No replacement `WakeScanning`, `Salvaging` or generic acquisition Activity was
invented.

Relevant live field evidence has already been preserved in the project research
continuity.

Unknown remains preferable to unsupported meaning.

---

# Current Accepted Deferrals

Broad Voice remains downstream of deeper Understanding and Judgement.

Bounded Visual Observation is accepted for proven telemetry blind spots but is
not automatically the next capability.

Universal Cartographics valuation remains unresolved research.

Floating Eye Windows-host / z-order work remains parked separately.

NavRoute research does not automatically justify NavRoute implementation.

Guardian / direct Commander-threat cognition remains a worthwhile future bounded
direction but is not automatically next.

---

# Strategic Direction

The broader development direction remains:

    Observation
        ->
    Understanding / Context
        ->
    Judgement
        ->
    Conversation / Voice
        ->
    Memory expansion
        ->
    Initiative
        ->
    Companionship

Current bias:

**DEEPLY UNDERSTAND FIRST.**

**JUDGE SECOND.**

**EXPRESS THIRD.**

Era-2 continuity increasingly values:

- explicit continuing Commander objective;
- useful persistent Knowledge / Memory;
- unfinished business / open loops;
- cross-time Context;
- shared expedition history where legitimately earned.

New complexity must pass the Gain Test.

It must provide meaningful capability, clearer ownership, stronger reliability,
improved Commander experience or reduced ambiguity.

---

# Exact Immediate Continuation Point

The repository-structure refactor is complete.

No feature implementation is currently active.

After this continuity reconciliation is committed and pushed:

1. verify the branch is synchronized and only the four deliberate evidence /
   research artifacts remain untracked;
2. deliberately choose the next bounded Era-2 capability from the accepted
   backlog and current evidence;
3. create a dedicated capability branch before implementation;
4. protect the current checkpoint before substantial changes.

Do not reopen repository restructuring merely for visual symmetry.

Do not automatically implement USS, neutron, NavRoute, Voice or Visual
Observation capability merely because evidence or research exists.

The next capability must be earned by Commander-facing gain, authoritative
evidence and clear ownership.

Truth outranks fluency.

Unknown outranks invention.

Capability never automatically grants authority.

The Commander remains the protagonist.

Brain first.

Model last.
