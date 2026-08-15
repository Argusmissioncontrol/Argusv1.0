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

`f44502c - feat: wire live system return lifecycle`

Verified implementation commit:

`f44502caba08c060a593f59221f0ac04bd0493c8`

Previous continuity checkpoint:

`bff6ec0 - docs: close startup investigation and promote FM-048`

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

# Current Verification

Current Core regression:

**661 / 661 GREEN / GIG**

Complete Windows solution:

**GREEN / GIG**

FM-049 remembered-system live acceptance remains:

**PASS / PASS**

FM-047 explicit return-location creation remains:

**IMPLEMENTED / TESTED / LIVE ACCEPTED**

FM-048 system-scoped runtime lifecycle is now:

**IMPLEMENTED / TESTED / LIVE ACCEPTED END TO END**

Accepted live target:

`Praea Euq EE-I b0`

Stable target identity:

`SystemAddress = 673373169153`

Accepted departure evidence:

    FSDJump
        ->
    Praea Euq DE-I b0
        ->
    SystemAddress = 673104733697
        ->
    2026-08-15T20:22:54Z

The durable open loop transitioned:

    unresolved
        ->
    armed

with:

`ArmedAtUtc = 2026-08-15T20:22:54Z`

Armed durable SHA256:

`C1B227BBDA4C245898BD3F31AEC115C88D1CC88ABCB4AF964F72D537EAF6017C`

ARGUS was then shut down and restarted while the Commander remained in the
away system.

The armed durable record survived restart unchanged.

No synthetic startup transition occurred.

Accepted return evidence:

    FSDJump
        ->
    Praea Euq EE-I b0
        ->
    SystemAddress = 673373169153
        ->
    2026-08-15T20:25:50Z

The same durable open loop transitioned:

    armed
        ->
    resolved

with:

`ResolvedAtUtc = 2026-08-15T20:25:50Z`

Resolved durable SHA256:

`8A509E83723CB7100F82A08948BB0FC97FC78A17BB4C010A422E11D0650A0046`

The persisted transition timestamps exactly matched their authoritative Frontier
`FSDJump` evidence timestamps.

The accepted runtime composition is:

    fresh process-local FSDJump Observation
        +
    resulting authoritative CommanderState
        ->
    DurableReturnLocationMemory.Observe(...)

Mission Control supplies evidence.

Core remains the semantic owner of:

- no transition;
- departure / arming;
- return / resolution;
- durable persistence;
- rollback on persistence failure.

No navigation or execution authority is created.

This live acceptance proves the system-scoped runtime lifecycle only.

It does not claim:

- body-scoped runtime lifecycle completion;
- reconstruction of a departure that occurred entirely while ARGUS was offline;
- authority to navigate back automatically.

The existing CurrentBodyId evidence debt remains intentionally unresolved.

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

FM-048 Core semantic lifecycle remains:

**IMPLEMENTED / UNIT TESTED**

FM-048 system-scoped runtime observation is now:

**IMPLEMENTED / LIVE ACCEPTED**

Implementation checkpoint:

`f44502c - feat: wire live system return lifecycle`

The accepted system-scoped lifecycle is:

    explicit unfinished return Memory
        ->
    fresh later FSDJump to a different known SystemAddress
        ->
    armed
        ->
    ARGUS restart while away
        ->
    still armed
        ->
    fresh later FSDJump to the remembered SystemAddress
        ->
    resolved

Mission Control observes fresh process-local `FSDJump` evidence and supplies the
resulting authoritative Commander State to the existing durable Memory owner.

Mission Control does not decide whether the observation means departure or
return.

Core owns that semantic decision.

Historical journal reconstruction alone is not used to create a new lifecycle
transition.

Body-scoped live FM-048 observation remains intentionally deferred.

`CurrentBodyId` still has an accepted State lifecycle evidence debt, so this
implementation deliberately refuses to use retained body identity as proof of
current body-local presence.

Remembered location and unfinished return business remain separate semantic
capabilities.

Memory remains separate from authority.

# Not Yet Implemented

Still unfinished:

- body-scoped FM-048 live departure / return observation;
- authoritative body-classification support for `Remember this planet.`;
- plain contextual `Remember this place.` fulfilment outside FM-047;
- final Memory acknowledgement / refusal Expression;
- generic prospective reminders;
- delegated fulfilment of remembered operational intentions.

Body-scoped FM-048 must not be enabled by treating retained
`CommanderState.CurrentBodyId` as proof of current body-local presence.

ContextualBody / planet fulfilment must not treat:

`BodyID`

or a descriptive Destination label as proof of astronomical classification.

The earlier ARGUS-before-Elite investigation is closed.

The ten-second current-location Status freshness lease remains unchanged and is
only a deferred watch item unless normal live / Voice usage demonstrates a real
false-negative request.

Broad Voice remains downstream.

NavRoute research does not automatically justify implementation.

Bounded Visual Observation remains deferred until one of its proven telemetry
blind spots becomes the deliberate capability.

# Exact Immediate Continuation Point

FM-048 system-scoped runtime continuity is complete and live accepted at:

`f44502c`

Do not broaden the accepted claim to body-scoped continuity.

The exact next engineering action is:

**inspect the authoritative factual evidence required to fulfil
`Remember this planet.` without inventing body semantics or physical presence.**

Start with repository and Frontier evidence, not a new abstraction.

Determine:

1. which authoritative journal events provide stable body identity;
2. which authoritative evidence provides astronomical body classification;
3. whether that classification is already preserved anywhere in ARGUS State or
   Knowledge;
4. how selected Destination evidence differs from current physical presence;
5. whether the existing factual referent Context can truthfully fulfil the
   Commander-requested word `planet`;
6. whether any change to `CurrentBodyId` lifecycle is actually required.

Do not implement until that evidence chain is explicit.

Do not use retained `CurrentBodyId` alone as current body-local proof.

Do not infer planet classification from:

- BodyID;
- a body name;
- a Destination label.

If authoritative classification is available but not retained, add only the
smallest State / Context representation earned by the concrete capability.

If classification is not authoritatively available through the current
integration path, preserve Unknown rather than inventing fulfilment.

Prospective Memory remains behind this bounded ContextualBody investigation.

Preserve:

    State
        !=
    Context

    Context
        !=
    Judgement

    body identity
        !=
    body classification

    selected destination
        !=
    current physical location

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
