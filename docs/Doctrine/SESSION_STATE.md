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

`e29664d - feat: wire remembered location memory into mission control`

Verified checkpoint:

`e29664de2878a12ae1eed9b4e2b6e184a70c9d91`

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

# Live Runtime Observation Requiring Reproduction

FM-049 live acceptance exposed a separate runtime observation that is not yet
explained.

Observed sequence:

    ARGUS already running
        ->
    Elite session / current journal begins later
        ->
    fresh live Status evidence established
        ->
    "Remember this system."
        ->
    no remembered-location record

After ARGUS itself was restarted while the Elite session was already active:

    fresh live Status
        +
    same Commander request
        ->
    remembered-location record created successfully

The failing ARGUS process was already running the current Mission Control build.

Therefore this must not be explained away as an old-binary problem.

The evidence suggests a possible live State / journal-session acquisition issue,
but the cause is not proven.

Possible boundaries include:

- discovery of a new journal created after ARGUS startup;
- reconstruction or continuation of `CommanderState.CurrentSystemAddress`;
- journal rollover / active-file transition;
- another live composition boundary not yet observed.

Do not change Memory semantics to hide this.

Reproduce the startup ordering deliberately before making a code change.

Unknown outranks invention.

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

- reproduction / diagnosis of the ARGUS-before-Elite State acquisition
  observation;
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

The first FM-049 remembered-system vertical slice is complete and sealed at:

`e29664d`

Do not extend Memory semantics yet.

The exact next engineering action is:

**reproduce the live ARGUS-before-Elite State acquisition observation.**

First reproduction should deliberately use this startup order:

    start ARGUS
        ->
    confirm no active Elite session
        ->
    start Elite
        ->
    allow a new live journal / Location event to appear
        ->
    establish fresh Status
        ->
    inspect whether ARGUS acquires current-system State
        ->
    issue "Remember this system."

Do not patch before reproduction.

If the problem reproduces, inspect the live journal discovery / rollover and
Commander State update boundary and add the smallest diagnostic needed to
identify the owner.

If the problem does not reproduce, record that result rather than inventing a
cause.

Once this reliability question is resolved or disproven, the next accepted
capability work is live FM-048 lifecycle observation.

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
