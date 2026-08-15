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

Current pushed implementation checkpoint:

`37ebe32 - feat: separate memory request semantics`

Verified local / upstream checkpoint:

`37ebe32d752ebe931669ee5aca15eb9a5ef5408d`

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

Core regression:

**632 / 632 GREEN / GIG**

Complete Windows solution build:

**GREEN / GIG**

Return-location runtime acceptance:

**PASS / PASS**

Verified live:

    Elite closed
        +
    stale Status evidence
        ->
    explicit current-location return request
        ->
    NO Memory creation

and:

    Elite running
        +
    fresh Status evidence
        ->
    same explicit request
        ->
    durable Memory creation

Cross-session durable Memory reload was also verified live.

The current implementation checkpoint is therefore:

**IMPLEMENTED / REGRESSION TESTED / FULL-BUILD VERIFIED / LIVE ACCEPTED / PUSHED**

---

# Current Active Capability

Operation:

**EXPLORER OPEN-LOOP CONTINUITY**

ARGUS now owns a bounded durable return-location Memory capability.

The implemented vertical slice is:

    explicit Commander language
        ->
    Understanding
        ->
    authoritative current-location identity
        +
    fresh Status Context
        ->
    durable return-location open loop
        ->
    cross-session persistence

The Commander remains the protagonist.

Memory does not alter the continuing Commander objective.

Memory does not grant navigation or execution authority.

---

# Durable Return-Location Foundation

The first concrete durable Memory foundation remains implemented.

Core ownership includes:

- `ReturnLocationOpenLoop`;
- `ReturnLocationMemory`;
- `ReturnLocationMemoryFileStore`;
- `DurableReturnLocationMemory`.

Current durable path:

`%LOCALAPPDATA%\ARGUS\memory\return-location-open-loop.json`

Current bounded constraint:

**one unresolved return-location open loop at a time**

Existing unresolved Memory is not silently replaced.

Persistence failure does not leave semantic Memory pretending the write
succeeded.

Malformed durable Memory is not silently converted into invented empty history.

---

# FM-047 / FM-048 Position

FM-047:

**IMPLEMENTED / UNIT TESTED / LIVE ACCEPTED**

An explicit return-location request can create durable unfinished business.

The newly created open loop is not armed merely because the Commander is still
at the remembered location.

FM-048 semantic lifecycle:

**IMPLEMENTED / UNIT TESTED**

Core Memory already understands:

    create
        ->
    later proven departure
        ->
    armed
        ->
    later proven return
        ->
    resolved

Unknown evidence does not prove departure or return.

FM-048 runtime observation wiring is still unfinished.

The live journal / State observation path is not yet feeding those lifecycle
transitions into the application-lifetime durable Memory instance.

---

# Status Destination and Freshness

`EliteStatus` preserves factual Frontier Destination evidence:

- system identity;
- body identity;
- descriptive name.

Destination evidence means:

**selected navigation destination**

It does not mean:

**Commander current physical location**

For example:

    Commander State:
        current system X
        current body Unknown

    Status Destination:
        system X
        body 9

does not permit ARGUS to claim:

> the Commander is currently at body 9

Status freshness Context is also implemented.

Mission Control currently supplies a 10-second Status freshness lease.

That lease is bounded Context policy.

It is not permanent Elite game truth.

A reconstructed last-known Commander location cannot by itself satisfy a request
whose meaning is:

> where I am now

---

# Memory Request Semantic Contract

Commit:

`37ebe32 - feat: separate memory request semantics`

The previous fused semantic atom:

`RememberCurrentLocationForReturn`

has been separated into:

    Memory action
        +
    referent
        +
    optional future significance

Current semantic concepts are:

`CommanderMemoryAction`

`CommanderMemoryReferent`

`CommanderMemorySignificance`

`CommanderMemoryRequest`

Current bounded action:

`Remember`

Current bounded referents:

- `ContextualPlace`;
- `CurrentSystem`;
- `ContextualBody`.

Current bounded future significance:

`ReturnLater`

The canonical compatibility combination remains:

    Remember
        +
    ContextualPlace
        +
    ReturnLater

which equals:

`CommanderMemoryRequest.RememberCurrentLocationForReturn`

This preserves the already-proven FM-047 capability while removing the semantic
assumption that every future Memory request must be that one fused scenario.

---

# Current Understanding Behaviour

Understanding now recognises:

    "Remember this place."
        ->
    Remember
        +
    ContextualPlace
        +
    no future significance

    "Remember this system."
        ->
    Remember
        +
    CurrentSystem
        +
    no future significance

    "Remember this planet."
        ->
    Remember
        +
    ContextualBody
        +
    no future significance

    "Remember this place. I want to come back."
        ->
    Remember
        +
    ContextualPlace
        +
    ReturnLater

Unsupported referents such as:

`Remember this ship.`

remain Unknown.

Understanding does not establish factual identity.

In particular:

`ContextualBody`

does not itself mean:

- current body;
- selected Destination body.

That decision requires authoritative evidence and Context downstream.

---

# Current Capability Restraint

The existing durable return-location capability still fulfils only:

    Remember
        +
    ContextualPlace
        +
    ReturnLater

The following newly understood requests do not yet create durable Memory:

- `Remember this place.`
- `Remember this system.`
- `Remember this planet.`

Pipeline tests explicitly prove that broader Understanding does not silently
broaden Memory capability.

Those requests currently produce valid handled silence.

This is accepted as an intermediate engineering state.

Do not leave them silently unfulfilled indefinitely.

---

# Architectural Ownership

Current concrete ownership remains:

    Commander State
        ->
    authoritative current-location identity

    Status Perception
        ->
    factual live Status / Destination evidence

    Status Freshness Context
        ->
    temporal validity

    CommanderRequestInterpreter
        ->
    Commander-language meaning

    CognitivePipeline
        ->
    cognition routing

    ReturnLocationMemory
        ->
    semantic open-loop lifecycle

    ReturnLocationMemoryFileStore
        ->
    persistent bytes

    DurableReturnLocationMemory
        ->
    semantic / persistence coherence

    Mission Control
        ->
    application composition / lifetime / presentation

Do not collapse these merely to shorten method signatures.

Selected Destination evidence must never be written into Commander State as if
it were current-location truth.

---

# Not Yet Implemented

Still unfinished:

- factual Memory referent resolution;
- deterministic resolution of `CurrentSystem` into authoritative identity;
- deterministic resolution of `ContextualBody`;
- validated use of fresh selected Destination body identity;
- contextual-place factual resolution beyond the existing FM-047 path;
- persistent remembered-place history independent of return open loops;
- multiple simultaneous remembered places;
- multiple simultaneous prospective open loops;
- runtime FM-048 departure observation;
- runtime FM-048 return / resolution observation;
- final Memory acknowledgement / refusal Expression;
- generic prospective reminders;
- delegated execution of remembered operational intentions.

Do not silently treat any of these as implemented.

---

# Prospective Memory Direction

Broader prospective Memory remains an accepted direction.

Examples include future requests such as:

    remind me to update a module when we reach a station

    sell this when we dock

    buy that when we find somewhere that stocks it

These suggest a possible future pattern:

    retained Commander meaning
        ->
    future circumstance
        ->
    Context
        ->
    Judgement
        ->
    reminder / recommendation / silence
        ->
    possible resolution

This does not yet justify:

- `MemoryManager`;
- generic `Memory<T>`;
- a vector database;
- a relationship graph;
- a universal task engine;
- automatic delegated execution.

Another concrete scenario must earn any shared abstraction.

Capability never automatically grants authority.

---

# Current Accepted Deferrals

Broad Voice remains downstream.

Bounded Visual Observation remains accepted for proven telemetry blind spots but
is not automatically next.

Universal Cartographics valuation remains unresolved research.

Floating Eye host / z-order work remains parked.

NavRoute research does not automatically justify implementation.

Guardian / direct Commander-threat cognition remains a future bounded direction,
not the current task.

---

# Exact Immediate Continuation Point

The Memory request semantic separation is complete and pushed.

The exact next engineering task is:

**resolve bounded factual Memory location referents from authoritative evidence.**

First implementation target:

`CurrentSystem`

and:

`ContextualBody`

without changing persistent Memory storage yet.

The resolver must preserve these hard boundaries:

    semantic referent
        !=
    factual identity

    selected Destination body
        !=
    Commander current body

    descriptive label
        !=
    identity

For selected-body evidence, the first bounded rule requires:

    fresh Status Destination
        +
    Destination.System
        ==
    CommanderState.CurrentSystemAddress

before its body identity can be considered coherent with the current Commander
system Context.

If that evidence is absent, stale or incoherent:

**Unknown outranks invention.**

Do not mutate Commander State to make selected-body Memory easier.

Do not redesign persistence in this first resolver slice.

Do not introduce a generic Memory framework.

After factual referent resolution is proven:

1. integrate only the bounded Memory behaviour that the resolved referent earns;
2. preserve current-location vs selected-destination truth;
3. complete live FM-048 lifecycle observation;
4. generalise prospective Memory only when another real scenario earns it.

Truth outranks fluency.

Unknown outranks invention.

Capability never automatically grants authority.

The Commander remains the protagonist.

Brain first.

Model last.
