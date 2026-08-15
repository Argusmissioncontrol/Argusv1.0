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

Current pushed checkpoint:

`7265c34 - docs: define durable remembered location memory`

Verified local / upstream checkpoint:

`7265c346a381f5651ebe5e86979d7e7a0892583f`

Local and upstream are identical.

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

Factual Memory referent resolver targeted tests:

**9 / 9 GREEN / GIG**

Current Core regression:

**641 / 641 GREEN / GIG**

The complete Windows solution build has not been re-run after the factual
referent resolver slice.

Do not represent the current `7265c34` checkpoint as full-solution verified
until that build is deliberately run again.

Existing live return-location acceptance remains:

**PASS / PASS**

Previously verified live behaviour includes:

    stale / absent current Status evidence
        ->
    no current-location return Memory creation

and:

    fresh live Status evidence
        ->
    explicit return-location request
        ->
    durable return-location Memory creation

Cross-session durable return-location Memory reload has also been verified live.

---

# Current Active Direction

Operation:

**EXPLORER MEMORY CONTINUITY**

ARGUS now has three deliberately separate pieces of the developing Memory path:

    Commander Memory meaning
        ->
    factual referent Context
        ->
    concrete Memory capability

Understanding and factual resolution have broadened.

Durable Memory fulfilment remains deliberately narrower.

The Commander remains the protagonist.

Memory does not grant navigation or execution authority.

---

# Memory Request Semantic Contract

Implemented at:

`37ebe32 - feat: separate memory request semantics`

Commander Memory requests now separate:

    action
        +
    semantic referent
        +
    optional future significance

Current bounded concepts include:

`CommanderMemoryAction.Remember`

Referents:

- `ContextualPlace`;
- `CurrentSystem`;
- `ContextualBody`.

Future significance:

- `ReturnLater`;
- no significance / Unknown.

The canonical FM-047 combination remains:

    Remember
        +
    ContextualPlace
        +
    ReturnLater

This continues to route through the existing durable return-location open-loop
capability.

---

# Factual Memory Referent Context

Implemented at:

`f4739e0 - feat: resolve factual memory location referents`

Core types:

- `MemoryLocationReferentSource`;
- `MemoryLocationReferentContext`;
- `MemoryLocationReferentResolver`.

The resolver preserves:

    semantic referent
        !=
    factual identity

and:

    selected navigation destination
        !=
    Commander current physical location

## CurrentSystem

A `CurrentSystem` referent may resolve when:

    fresh live Status Context
        +
    known CommanderState.CurrentSystemAddress

establish current-system evidence.

Stable `SystemAddress` owns identity.

The system label is descriptive metadata only.

## ContextualBody

The current bounded resolver may establish a selected body identity only from:

    fresh Status Destination
        +
    Destination.System
        ==
    CommanderState.CurrentSystemAddress

The result preserves provenance:

`SelectedNavigationDestination`

It does not mutate Commander State.

It does not claim physical presence at that body.

---

# CurrentBodyId Evidence Debt

Repository inspection exposed an important State limitation.

`CommanderState.CurrentBodyId` is established from authoritative body-local
journal evidence.

However, its lifecycle does not currently prove that the value is reliably
cleared when body-local context ends.

Therefore:

    CurrentBodyId known
        +
    fresh Status

is not currently sufficient proof that the Commander is still body-local.

The factual Memory referent resolver deliberately does not trust retained
`CurrentBodyId` alone for `ContextualBody`.

This is an evidence-backed State semantic debt.

Do not opportunistically repair it inside unrelated Memory work.

Revisit it only through a deliberate State lifecycle capability / defect slice
with authoritative event evidence and regression tests.

---

# FM-047 / FM-048 Return-Location Memory

Existing durable return-location Memory remains implemented.

Core ownership includes:

- `ReturnLocationOpenLoop`;
- `ReturnLocationMemory`;
- `ReturnLocationMemoryFileStore`;
- `DurableReturnLocationMemory`.

Storage:

`%LOCALAPPDATA%\ARGUS\memory\return-location-open-loop.json`

FM-047:

**IMPLEMENTED / TESTED / LIVE ACCEPTED**

FM-048 semantic lifecycle:

**IMPLEMENTED / UNIT TESTED**

Core Memory understands:

    create
        ->
    later proven departure
        ->
    armed
        ->
    later proven return
        ->
    resolved

FM-048 runtime observation wiring remains unfinished.

Remembered location and unfinished business must not collapse into the same
concept merely because the first durable Memory slice used an open loop.

---

# FM-049 Durable Remembered Location

Defined at:

`7265c34 - docs: define durable remembered location memory`

FM-049 establishes:

    remembered location
        !=
    return-location open loop

A plain Remember request may create durable retained location Memory without:

- return intent;
- departure / return lifecycle;
- continuing objective;
- navigation target;
- visit priority;
- execution authority.

FM-049 is explicitly not a one-slot Memory.

Distinct stable remembered-location identities may coexist.

Repeating the same stable identity must not create duplicate records.

A later remembered location must not silently destroy an earlier distinct
Commander-requested location.

No generic `Memory<T>` or `MemoryManager` is earned by this scenario.

---

# First FM-049 Implementation Boundary

The first implementation target is deliberately narrower than the whole scenario.

Eligible first request:

`Remember this system.`

Flow:

    Commander language
        ->
    Remember + CurrentSystem + no future significance
        ->
    fresh factual CurrentSystem resolution
        ->
    durable RememberedLocation
        ->
    no return-location open loop

Stable `SystemAddress` owns identity.

A descriptive system name may be stored as metadata.

The first implementation should support:

- more than one distinct remembered system;
- stable-identity deduplication;
- durable restart persistence;
- no objective mutation;
- no navigation mutation;
- no return open loop;
- no execution authority.

---

# ContextualBody / Planet Restraint

Understanding already recognises:

`Remember this planet.`

as:

    Remember
        +
    ContextualBody
        +
    no future significance

The factual resolver may establish a selected body identity.

However:

`BodyID`

does not by itself prove astronomical classification.

A descriptive Destination label also does not prove classification.

Therefore the first FM-049 implementation must not claim durable fulfilment of
the Commander-requested word:

`planet`

unless authoritative evidence proves that the resolved body satisfies that
meaning.

For now:

    body identity may resolve
        !=
    requested planet semantics fulfilled

This request may remain understood but unfulfilled.

That is valid restraint.

It is not language misunderstanding.

Unknown outranks invention.

---

# Architectural Ownership

Current concrete ownership remains:

    Commander State
        ->
    authoritative State facts

    Status Perception
        ->
    factual live telemetry / Destination

    Status Freshness Context
        ->
    temporal validity

    CommanderRequestInterpreter
        ->
    Commander-language meaning

    MemoryLocationReferentResolver
        ->
    bounded factual referent Context

    ReturnLocationMemory
        ->
    return-location unfinished-business semantics

    ReturnLocationMemoryFileStore
        ->
    return-location persistent bytes

    DurableReturnLocationMemory
        ->
    return-location semantic / persistence coherence

    Mission Control
        ->
    application composition / lifetime / presentation

The next concrete RememberedLocation types must preserve these ownership
boundaries.

Do not mutate Commander State to simplify Memory.

Do not make persistence define semantic meaning.

Do not make Mission Control own Memory truth.

---

# Not Yet Implemented

Still unfinished:

- durable `RememberedLocation` semantic record;
- durable remembered-location collection;
- remembered-location file store;
- semantic / persistence coherence for remembered locations;
- pipeline fulfilment for `Remember this system.`;
- Mission Control lifetime composition for remembered-location Memory;
- live acceptance for plain remembered-system Memory;
- authoritative body-classification support for `Remember this planet.`;
- contextual `Remember this place.` fulfilment outside FM-047;
- runtime FM-048 departure observation;
- runtime FM-048 return / resolution observation;
- final Memory acknowledgement / refusal Expression;
- generic prospective reminders;
- delegated fulfilment of remembered operational intentions.

Do not silently treat these as implemented.

---

# Current Accepted Deferrals

Broad Voice remains downstream.

Bounded Visual Observation remains accepted for proven telemetry blind spots but
is not automatically next.

Universal Cartographics valuation remains unresolved research.

Floating Eye host / z-order work remains parked.

NavRoute research does not automatically justify implementation.

Guardian / direct Commander-threat cognition remains a future bounded direction.

Prospective Memory remains accepted direction but must be earned through another
concrete scenario.

---

# Exact Immediate Continuation Point

Factual Memory referent resolution is complete.

FM-049 is defined and pushed.

The exact next implementation slice is:

**durable remembered-system Memory for `Remember this system.`**

The first code should establish the concrete semantic Memory model and durable
collection before pipeline or Mission Control wiring.

Required first-slice behaviour:

    resolved CurrentSystem
        +
    explicit Remember
        +
    no future significance
        ->
    durable remembered system

Distinct stable system identities may coexist.

Duplicate stable identity must not produce duplicate Memory.

Persistence failure must not leave semantic Memory pretending durability
succeeded.

This slice must not:

- create return unfinished business;
- fulfil `Remember this planet.` yet;
- change Commander State;
- change the Commander objective;
- change navigation;
- add generic Memory infrastructure;
- add task infrastructure;
- grant execution authority.

Truth outranks fluency.

Unknown outranks invention.

Capability never automatically grants authority.

The Commander remains the protagonist.

Brain first.

Model last.
