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

`feature/explorer-open-loop-continuity`

Current implementation checkpoint:

`c59e84d - feat: forget last remembered location`

Verified implementation commit:

`c59e84da2faae0dafab9313753906f3195f90583`

Recent capability commits:

- `4aead3a - feat: remember selected body locations`
- `6b44d5a - feat: acknowledge remembered locations`
- `c59e84d - feat: forget last remembered location`

The implementation checkpoint was pushed successfully.

Local and upstream were verified identical after push.

The tracked working tree was clean before this continuity reconciliation.

Four deliberate untracked evidence / research artifacts may remain at repository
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

Current Core regression:

**679 / 679 GREEN / GIG**

Complete Windows solution:

**GREEN / GIG**

Current remembered-location capability is:

**IMPLEMENTED / TESTED / LIVE ACCEPTED**

Current accepted Commander-facing requests include:

- `Remember this system.`
- `Remember this planet.`
- `Forget last pin.`

Current deterministic acknowledgement paths are also:

**IMPLEMENTED / TESTED / LIVE ACCEPTED**

---

# Explicit Remembered-Location Memory

ARGUS owns a durable remembered-location collection at:

`%LOCALAPPDATA%\ARGUS\memory\remembered-locations.json`

The semantic owner remains:

`RememberedLocationMemory`

Durability coordination remains:

`DurableRememberedLocationMemory`

Byte persistence remains:

`RememberedLocationMemoryFileStore`

Remembered-location Memory remains distinct from:

- authoritative Commander State;
- current navigation;
- return-location unfinished business;
- continuing Commander objectives;
- generic reminders;
- execution authority.

No generic `Memory<T>` or `MemoryManager` has been introduced.

---

# Remember Current System

The existing bounded request:

`Remember this system.`

remains live accepted.

Stable system identity is:

`SystemAddress`

A system name is descriptive metadata only.

Repeating the same stable system identity does not create another record and
does not rewrite durable storage.

This plain remembered-location request does not create FM-047 return-location
unfinished business.

---

# Remember Contextual Body

The request:

`Remember this planet.`

is now implemented and live accepted as:

    Remember
        +
    ContextualBody
        +
    no future significance

For this bounded remembered-location capability, the Commander's word
`planet` is treated as conversational language for the selected contextual body.

This Memory action does not perform astronomical taxonomy validation between
planet and moon.

Current admissible factual resolution uses:

    fresh Status Destination
        +
    Destination.System
        ==
    CommanderState.CurrentSystemAddress
        +
    Destination.Body

Stable body identity is:

    SystemAddress
        +
    BodyID

The Destination label remains descriptive metadata.

Selected Destination remains navigation evidence.

It does not become Commander current physical-location State.

Remembering a selected body does not prove:

- that the Commander physically visited that body;
- that ARGUS and the Commander discovered it together;
- that the Commander intends to return;
- that ARGUS may navigate there.

Live acceptance deliberately selected a planetary body before issuing the
Memory request.

The accepted target was:

`Praea Euq YS-I b0 2`

with:

`SystemAddress = 673373365761`

and:

`BodyID = 6`

The resulting durable remembered-location record used that exact stable
identity.

---

# Remembered-Location Acknowledgement

Deterministic Expression now confirms the result of an already-established
Memory operation.

For a new pin:

`Got it. I've pinned Praea Euq YS-I b0 2.`

was live accepted.

For a duplicate stable identity:

`Praea Euq YS-I b0 2 is already pinned.`

was live accepted.

The duplicate request:

- retained exactly one stable record;
- did not rewrite durable storage.

Accepted duplicate SHA256 remained:

`F5098AE61B764FCD0DB508DFF761DB96665A378778E062BAE465153F4A05325C`

Expression does not:

- choose the factual referent;
- decide whether persistence succeeded;
- create Memory;
- grant authority.

Core Memory / Cognition establish those truths first.

A future generative Expression layer may vary wording while preserving the exact
established target and outcome.

---

# Forget Last Pin

The bounded request:

`Forget last pin.`

is implemented, tested and live accepted.

Understanding establishes:

    Forget
        +
    LastPinnedLocation
        +
    no future significance

`LastPinnedLocation` means:

the most recently successfully created remembered-location pin.

It does not mean:

- the current navigation target;
- the most recently mentioned location;
- the most recent duplicate request;
- a return-location open loop;
- another Memory domain.

Duplicate remember requests do not reorder remembered-location creation order
because they do not rewrite the existing record.

The semantic Memory owner removes exactly one last-created entry.

The durable owner:

    snapshots previous collection
        ->
    performs semantic removal
        ->
    saves resulting collection
        ->
    restores previous collection if persistence fails

Persistence failure is surfaced.

ARGUS must not claim removal unless durable Memory succeeded.

Live acceptance proved:

`Praea Euq YS-I b0 2`

was removed first while older pins remained intact.

The accepted expression was:

`Removed Praea Euq YS-I b0 2 from your pins.`

The capability was live accepted with Elite Dangerous not running.

Therefore this operation correctly uses ARGUS-owned persistent Memory rather
than requiring current Status or journal evidence.

The Commander then used the same command to remove the remaining remembered
locations one at a time.

When no pins remained, ARGUS correctly responded:

`You don't have any pinned locations.`

No `Forget all pins.` or `Clear all pins.` capability exists.

Bulk deletion is intentionally not part of the current conversational Memory
surface.

---

# Status Destination Acceptance Caveat

Elite Dangerous may already expose a Destination before the Commander selects a
new intended target.

During live acceptance, the first harness captured an already-present target
before the intended planetary target was selected.

That was an acceptance-procedure timing error.

The corrected live procedure:

    records existing Destination as baseline
        ->
    Commander deliberately changes target
        ->
    waits for changed SystemAddress + BodyID
        ->
    immediately issues the Memory request

and passed.

Current Core resolution still consumes factual fresh Status Destination
evidence.

It does not maintain a separate historical claim that the Commander explicitly
performed the selection gesture.

Do not convert selected Destination into physical-presence or shared-history
truth.

---

# Current-Location Status Freshness Lease

Mission Control currently uses a ten-second bounded Status freshness lease for
location-Memory referent resolution.

The earlier ARGUS-before-Elite investigation remains:

**CLOSED / NO STARTUP-ORDER DEFECT PROVEN**

The lease remains unchanged.

During duplicate live testing, an earlier delayed request produced no Memory
response.

That attempt was not separately instrumented to prove the precise cause.

Its timing was consistent with the current ten-second freshness lease, but the
available evidence does not justify claiming that freshness expiry caused the
silence.

The Commander then deliberately reselected the same target, providing fresh
Status evidence, and the duplicate path passed live.

This is retained as a watch item rather than an accepted code defect.

Reconsider the liveness / freshness model if ordinary Commander interaction or
future Voice usage demonstrates repeated false-negative requests.

Do not simply make stale evidence look current.

---

# FM-047 / FM-048 Return-Location Memory

FM-047 remains:

**IMPLEMENTED / TESTED / LIVE ACCEPTED**

FM-048 system-scoped runtime lifecycle remains:

**IMPLEMENTED / TESTED / LIVE ACCEPTED END TO END**

The accepted lifecycle remains:

    explicit unfinished return Memory
        ->
    fresh later FSDJump to another known system
        ->
    armed
        ->
    ARGUS restart while away
        ->
    armed state survives
        ->
    fresh later FSDJump to target system
        ->
    resolved

Body-scoped FM-048 live observation remains intentionally deferred.

The remembered-location pin collection remains a separate semantic capability
from FM-047 / FM-048 unfinished business.

---

# CurrentBodyId Evidence Debt

`CommanderState.CurrentBodyId` remains an accepted State lifecycle debt.

Repository evidence has not established that it is reliably cleared whenever
body-local context ends.

Therefore:

    retained CurrentBodyId
        !=
    proven current body-local presence

Do not opportunistically repair this inside unrelated remembered-location work.

Body-scoped FM-048 runtime observation must not use retained CurrentBodyId alone
as current body-local proof.

---

# Not Yet Implemented

Still unfinished or deliberately deferred:

- body-scoped FM-048 live departure / return observation;
- plain contextual `Remember this place.` fulfilment outside FM-047;
- remembering or forgetting a specifically named existing pin;
- listing / reviewing remembered-location pins conversationally;
- generic prospective reminders;
- automatic biosignal-interest retention / Initiative policy;
- flexible generative-language mapping such as `pin that`;
- broad Voice;
- delegated fulfilment of remembered operational intentions.

`Forget all pins.` is intentionally not implemented.

NavRoute research does not automatically justify implementation.

Bounded Visual Observation remains deferred until a proven telemetry blind spot
becomes the deliberate capability.

---

# Exact Immediate Continuation Point

Operation BIOLOGICAL SWEEP / ROUTE GUIDANCE is the accepted current development
arc.

Current slice:

`BSR-01 - Explicit Biological Sweep Directive`

**IN PROGRESS**

Read-only BSR-01 repository reconnaissance is complete.

Reconnaissance checkpoint:

`36dbca7411aebd5ecfd8daa086ada470b19e2409`

The accepted smallest BSR-01 architecture is:

    Commander language
        ->
    bounded Biological Sweep directive Understanding
        ->
    dedicated Biological Sweep Memory
        ->
    durable active-sweep state

Biological Sweep is deliberately distinct from:

- `CommanderObjective`;
- remembered-location pins;
- return-location unfinished business;
- biological World Knowledge.

`BiologicalSurveyKnowledge` remains authoritative for biological body truth.

BSR-01 must not duplicate:

- biological signal counts;
- body environmental facts;
- candidate rankings;
- route data;
- ship capability.

The smallest durable BSR-01 state is:

    ActiveSweep
        ->
    StartedAtUtc

Presence of the record means the sweep is active.

Starting an already-active sweep must be idempotent and must preserve the
original start time.

The directive must not automatically force the continuing Commander objective to
`BiologicalSearch`.

Exact deterministic language introduced for tests / live acceptance remains a
semantic fixture, not permanent command syntax.

The exact next engineering action is:

**implement the BSR-01 Core vertical slice.**

Expected implementation responsibilities:

1. bounded Biological Sweep directive vocabulary / interpreter;
2. semantic Biological Sweep Memory;
3. file store under ARGUS durable Memory;
4. durable wrapper with rollback on persistence failure;
5. CognitivePipeline routing;
6. brief deterministic acknowledgement downstream of successful durable state;
7. Core regression coverage for:
   - new sweep;
   - duplicate start;
   - restart recovery;
   - persistence failure rollback;
   - objective independence;
8. Mission Control composition only after the Core path is green.

Do not implement candidate capture yet.

Candidate capture belongs to BSR-02.

Do not implement routing, coordinates, ship jump capability or external
providers yet.

Those remain later accepted BSR slices.

Truth outranks fluency.

Unknown outranks invention.

Flexible language does not create flexible truth.

Capability never automatically grants authority.

The Commander remains the protagonist.

Brain first.

Model last.
