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

`1d0dda4 - docs: record remembered location live acceptance`

Verified checkpoint:

`1d0dda4ad4cdb46deec4654ed087732920e1a60f`

Implementation checkpoint immediately beneath the continuity handoff:

`e29664d - feat: wire remembered location memory into mission control`

Local and upstream were verified identical after push.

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

Remembered-location semantic / persistence foundation targeted verification:

**12 / 12 GREEN / GIG**

Combined remembered-location / return-location Cognition pipeline targeted
verification:

**19 / 19 GREEN / GIG**

Current Core regression:

**661 / 661 GREEN / GIG**

Complete Windows solution:

**GREEN / GIG**

Command used for the Windows solution verification:

`dotnet build .\src\Argus.slnx --configuration Debug --no-restore`

Existing FM-047 live return-location acceptance remains:

**PASS / PASS**

Cross-session durable return-location Memory reload remains:

**VERIFIED LIVE**

FM-049 remembered-system live acceptance is now:

**PASS / PASS**

Verified live behaviour includes:

    explicit "Remember this system."
        +
    fresh current evidence
        ->
    durable remembered system

and:

    ARGUS restart
        ->
    durable Memory reload
        ->
    same stable SystemAddress requested again
        ->
    no duplicate
        ->
    no file rewrite

The accepted live remembered identity was:

`SystemAddress = 673373169153`

The remembered-location file SHA256 after creation was:

`E97B6754528E1C484CA2C6F0125ACCBC0110F5A338B9F18E71307732CB152747`

The existing return-location file remained byte-for-byte unchanged throughout
FM-049 acceptance.

Its SHA256 remained:

`B4A6153242B23205FD3FE99E964639314BEC403D31B867CB8D4D3FFDBF8CC1ED`

This proves the first plain remembered-location capability did not silently
become FM-047 unfinished return business.

---

# Current Active Direction

Operation:

**EXPLORER MEMORY CONTINUITY**

The first durable plain remembered-system vertical slice is now implemented,
tested, composed into Mission Control and live accepted.

The developing Memory path now preserves:

    Commander language meaning
        ->
    factual referent Context
        ->
    concrete semantic Memory
        ->
    durable persistence

The Commander remains the protagonist.

Memory does not grant navigation or execution authority.

Remembered location remains distinct from unfinished business.

---

# FM-049 Durable Remembered Location

FM-049 is implemented for the deliberately bounded first request:

`Remember this system.`

Core foundation:

`d21e6ff - feat: add durable remembered location memory`

Cognition routing:

`0228d66 - feat: route remembered system memory through cognition`

Mission Control composition:

`e29664d - feat: wire remembered location memory into mission control`

Current concrete Core ownership includes:

- `RememberedLocation`;
- `RememberedLocationMemory`;
- `RememberedLocationMemoryFileStore`;
- `DurableRememberedLocationMemory`;
- `LocationMemoryRequestResources`;
- `MemoryLocationReferentResolver`.

Storage:

`%LOCALAPPDATA%\ARGUS\memory\remembered-locations.json`

The current supported flow is:

    Remember
        +
    CurrentSystem
        +
    no future significance
        ->
    fresh factual CurrentSystem resolution
        ->
    durable remembered system

Stable `SystemAddress` owns system identity.

System name is descriptive metadata only.

The collection supports multiple distinct remembered systems.

Repeating the same stable system identity does not create a duplicate and does
not rewrite durable storage.

Persistence failure rolls semantic Memory back rather than pretending
durability succeeded.

FM-049 does not:

- create a return-location open loop;
- mutate Commander State;
- mutate the Commander objective;
- mutate navigation;
- grant execution authority;
- create generic task infrastructure.

No generic `Memory<T>` or `MemoryManager` has been introduced.

---

# Startup-Order Investigation

Status:

**CLOSED / NO CODE DEFECT PROVEN**

The previously unexplained ARGUS-before-Elite observation was deliberately
investigated on 2026-08-15.

Controlled startup established:

    ARGUS started first
        ->
    Elite was absent
        ->
    Elite started later
        ->
    Frontier created a new journal
        ->
    Location established:
        StarSystem = Praea Euq EE-I b0
        SystemAddress = 673373169153
        ->
    Status.json became live

An initial:

`Remember this system.`

request did not create durable remembered-location Memory.

That test was subsequently found to be confounded by the current location-Memory
Status freshness requirement.

Mission Control currently uses a ten-second bounded freshness lease for this
request path.

The initial request was not proven to have occurred while Status.json remained
inside that lease.

Without restarting ARGUS, the Commander then initiated and cancelled
FSD / supercruise activity.

Observed Frontier journal sequence included:

    19:53:36Z  StartJump
    19:53:41Z  SupercruiseEntry
    19:53:45Z  SupercruiseExit

The same still-running ARGUS process then accepted:

`Remember this system.`

and created valid durable remembered-location Memory at:

`2026-08-15T19:53:52.0554202+00:00`

for:

`SystemAddress = 673373169153`

The successful Memory occurred approximately seven seconds after the final live
transition and therefore inside the current ten-second freshness lease.

Conclusion:

The investigation did not prove a defect in journal discovery, Commander State
acquisition or FM-049 Memory semantics.

No code change is justified from the available evidence.

The ten-second freshness lease remains unchanged.

Its duration may be reconsidered later only if normal live gameplay or future
Voice interaction demonstrates real false-negative current-location requests.

Do not widen the lease merely to satisfy an artificial idle-startup test.

---
# Factual Memory Referent Context

The factual Memory referent resolver remains implemented and verified.

It preserves:

    semantic referent
        !=
    factual identity

and:

    selected navigation destination
        !=
    Commander current physical location

For `CurrentSystem`, current bounded evidence requires:

    fresh Status Context
        +
    known CommanderState.CurrentSystemAddress

Stable `SystemAddress` owns identity.

For `ContextualBody`, a fresh same-system selected Destination may establish
selected body identity.

That does not prove current physical presence at the body.

---

# CurrentBodyId Evidence Debt

`CommanderState.CurrentBodyId` remains an accepted State lifecycle debt.

Repository evidence has not established that it is reliably cleared whenever
body-local context ends.

Therefore:

    retained CurrentBodyId
        +
    fresh Status

is not sufficient proof of current body-local presence.

Do not opportunistically repair this inside unrelated Memory work.

Revisit it through a deliberate State lifecycle investigation with authoritative
journal evidence and regression tests.

---

# ContextualBody / Planet Restraint

Understanding recognises:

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

does not prove astronomical classification.

A Destination label does not prove astronomical classification.

Therefore durable fulfilment of the Commander-requested word:

`planet`

remains intentionally unsupported until authoritative evidence establishes the
classification.

Body identity may be known while requested planet semantics remain unfulfilled.

That is valid restraint.

---

# FM-047 / FM-048 Return-Location Memory

FM-047 remains:

**IMPLEMENTED / TESTED / LIVE ACCEPTED**

FM-048 semantic lifecycle remains:

**IMPLEMENTED / UNIT TESTED**

Core understands:

    create
        ->
    later proven departure
        ->
    armed
        ->
    later proven return
        ->
    resolved

FM-048 live runtime observation wiring remains unfinished.

Remembered location and unfinished return business remain separate semantic
capabilities.

---

# Not Yet Implemented

Still unfinished:

- runtime FM-048 departure observation;
- runtime FM-048 return / resolution observation;
- authoritative body-classification support for `Remember this planet.`;
- plain contextual `Remember this place.` fulfilment outside FM-047;
- final Memory acknowledgement / refusal Expression;
- generic prospective reminders;
- delegated fulfilment of remembered operational intentions.

Broad Voice remains downstream.

NavRoute research does not automatically justify implementation.

Bounded Visual Observation remains deferred until one of its proven telemetry
blind spots becomes the deliberate capability.

---

# Exact Immediate Continuation Point

The first FM-049 remembered-system vertical slice is complete.

Current continuity checkpoint:

`1d0dda4`

Implementation checkpoint:

`e29664d`

The ARGUS-before-Elite reliability investigation is closed without a code
change.

The exact next engineering action is:

**complete live FM-048 return-location lifecycle observation wiring.**

Core already understands the semantic lifecycle:

    create
        ->
    later proven departure
        ->
    armed
        ->
    later proven return
        ->
    resolved

The next work must connect authoritative live Commander State observations to
the same application-lifetime durable return-location Memory instance so that
this already-proven semantic lifecycle can occur during real play.

Required live behaviour remains:

- observe authoritative departure;
- persist the armed transition;
- preserve armed state across ARGUS restart;
- observe authoritative return;
- persist resolution;
- leave communication policy to Judgement.

Do not broaden Memory semantics while doing this.

Do not turn remembered unfinished business into navigation authority.

Do not opportunistically implement contextual-planet fulfilment, generic
reminders, generic Memory infrastructure, Voice or NavRoute.

Preserve:

    State
        !=
    Context

    Context
        !=
    Judgement

    remembered thing
        !=
    unfinished business

    Memory
        !=
    execution authority

Truth outranks fluency.

Unknown outranks invention.

Capability never automatically grants authority.

The Commander remains the protagonist.

Brain first.

Model last.