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

`bc3783f - feat: wire fresh live status into return-location memory`

Full verified local / upstream checkpoint:

`bc3783ffc891c9a20638daaca557ae75c43d0083`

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

**626 / 626 GREEN / GIG**

Complete Windows solution build:

**GREEN / GIG**

The current Explorer Memory branch has also received live runtime acceptance.

Verified live behaviour:

    Elite closed
        +
    stale retained Status.json
        +
    "Remember this place. I want to come back."
        ->
    NO new return-location Memory

and:

    Elite running
        +
    recent Status.json
        +
    same explicit Commander request
        ->
    durable return-location Memory created

Cross-session persistence was also verified live:

    durable Memory created
        ->
    ARGUS closed
        ->
    ARGUS restarted
        ->
    same unresolved Memory restored

The current checkpoint is therefore:

**IMPLEMENTED / REGRESSION TESTED / FULL-BUILD VERIFIED / LIVE ACCEPTED / PUSHED**

---

# Active Capability

Operation:

**EXPLORER OPEN-LOOP CONTINUITY**

This branch introduced the first concrete durable ARGUS Memory capability.

The bounded proven scenario is:

    explicit Commander request
        ->
    Understanding
        ->
    authoritative location identity
        +
    verified-recent live Status Context
        ->
    durable return-location open loop
        ->
    cross-session persistence

The existing Flight Manual contracts are:

- FM-047 - explicit return-location unfinished business;
- FM-048 - later return resolves remembered unfinished business.

FM-047 has now crossed from unit-tested design into live runtime acceptance.

FM-048 semantic lifecycle behaviour is implemented and unit tested, but its
journal-driven runtime observation path is not yet wired.

---

# Implemented Return-Location Memory Foundation

## Flight Manual contract

Commit:

`7becaa9 - docs: define return-location open-loop memory`

Established:

- explicit Commander request creates unfinished return-location business;
- the newly created loop does not immediately resolve merely because the
  Commander is still there;
- later proven departure arms the loop;
- later proven return resolves it;
- Unknown evidence never proves departure;
- body-scoped return requires matching body identity;
- system-scoped return requires matching system identity.

## Semantic Memory and persistence

Commit:

`80c71b8 - feat: add durable return-location memory`

Core types include:

- `ReturnLocationOpenLoop`;
- `ReturnLocationMemory`;
- `ReturnLocationMemoryFileStore`.

Current first-slice storage location:

`%LOCALAPPDATA%\ARGUS\memory\return-location-open-loop.json`

Current first-slice constraint:

**one unresolved return-location open loop at a time**

Existing unresolved Memory is never silently replaced.

Missing persistent storage means empty Memory.

Malformed / semantically impossible persisted Memory is not silently converted
into invented empty history.

## Understanding

Commit:

`930833e - feat: understand explicit return-location memory request`

Current deterministic phrase:

`Remember this place. I want to come back.`

Current semantic request remains:

`CommanderMemoryRequest.RememberCurrentLocationForReturn`

This fused semantic shape is now intentionally considered transitional.

It proved the first vertical slice.

It is not the intended final Memory language model.

## Valid handled silence

Commit:

`c944507 - fix: preserve valid cognitive silence in conversation`

Mission Control no longer converts valid null communication from Cognition into
a false:

`I don't understand that yet.`

Silence remains a valid handled outcome.

## Durable semantic / persistence coherence

Commit:

`42101bd - feat: coordinate durable return-location memory`

`DurableReturnLocationMemory` now owns coherence between:

- semantic `ReturnLocationMemory`;
- byte persistence through `ReturnLocationMemoryFileStore`.

If semantic mutation succeeds but persistence fails:

- in-memory semantic Memory is rolled back;
- the failure is surfaced;
- ARGUS does not claim durable Memory that was never durably stored.

## Cognition routing

Commit:

`43a2092 - feat: route return-location memory requests through cognition`

`CognitivePipeline` routes recognised Memory requests to the concrete durable
Memory capability.

The pipeline does not own:

- Memory semantics;
- JSON persistence;
- storage paths;
- Mission Control presentation.

Memory requests do not change the continuing Commander objective.

## Status Destination Perception

Commit:

`ac1065e - feat: preserve status navigation destination`

`EliteStatus` now preserves factual Frontier `Status.json` navigation destination
evidence:

- `System`;
- `Body`;
- `Name`.

This evidence is represented by:

`EliteStatusDestination`

Perception does not claim:

- the Commander is physically at the selected body;
- the selected destination is automatically the intended Memory referent;
- navigation selection grants authority.

Live field evidence established the useful distinction:

    Commander current locality
        ->
    system known
    body Unknown

while simultaneously:

    Status.json Destination
        ->
    same system
    specific selected body known

Current locality and selected navigation referent remain separate truths.

## Status freshness Context

Commit:

`f43ac90 - feat: resolve status snapshot freshness`

Core Context now distinguishes:

- no Status snapshot;
- recent Status evidence;
- stale Status evidence;
- temporally Unknown / invalid Status timestamp.

`EliteStatusFreshnessResolver` receives a caller-supplied bounded freshness
lease.

Current runtime lease:

**10 seconds**

This is contextual policy, not permanent Elite game truth.

Perception owns the timestamp.

Context owns temporal validity.

## Freshness gate for current-location Memory

Commit:

`bdff7f9 - fix: require fresh status evidence for location memory`

A reconstructed last-known `CommanderState` is no longer sufficient by itself to
create a Memory whose meaning is:

> where I am now

The current bounded rule is:

    authoritative location identity known
        +
    verified-recent Status Context
        ->
    eligible current-location evidence

Stale or absent Status evidence blocks Memory creation.

This directly fixes the live-discovered defect where an old journal-reconstructed
system could otherwise be remembered while Elite was not running.

## Mission Control runtime composition

Commit:

`bc3783f - feat: wire fresh live status into return-location memory`

Mission Control now owns only application composition / lifetime for this
capability.

At Commander request time it supplies:

- current authoritative `CommanderState`;
- the long-lived `DurableReturnLocationMemory`;
- request-time `Status.json` acquisition;
- Core-resolved freshness Context;
- request timestamp.

Mission Control does not decide:

- what should be remembered;
- what a destination means;
- whether a location identity matches;
- whether an open loop is armed or resolved;
- whether persistence is semantically valid.

Brain-first ownership remains intact.

---

# Current Semantic Truth

The current Memory implementation distinguishes location scope correctly.

Example:

    SystemAddress = known
    BodyId = null
        ->
    valid system-scoped Memory

`BodyId = null` does not mean the Memory is broken.

It means body-local identity is not currently established.

A body identity may be absent while the Commander is legitimately in open space.

Current location identity and selected destination identity are separate.

For example:

    Current State:
        system X
        body Unknown

    Status Destination:
        system X
        body 9

does not permit ARGUS to claim:

> the Commander is at body 9

It only establishes that body 9 is the selected navigation destination.

---

# Architectural Ownership

Current concrete ownership is:

    CommanderBriefingService
        ->
    authoritative Commander State / Knowledge exposure

    EliteStatusParser / EliteStatusReader
        ->
    factual Status telemetry acquisition

    EliteStatusDestination
        ->
    factual selected-navigation identity

    EliteStatusFreshnessResolver
        ->
    temporal Context

    CommanderRequestInterpreter
        ->
    Commander-language meaning

    CognitivePipeline
        ->
    routing between proven cognition paths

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
    application lifetime / composition / presentation

Do not collapse these merely to shorten call signatures.

---

# Important Capability Learning

The narrow return-location slice proved the machinery, but Commander discussion
has now exposed the broader semantic direction.

The current fused concept:

`RememberCurrentLocationForReturn`

combines three separable ideas:

    action
        ->
    REMEMBER

    referent
        ->
    what the Commander means by "this"

    significance
        ->
    why it matters later

Examples now considered strategically important include:

    "remember this system"
        ->
    retain current system referent

    "remember this planet"
        ->
    retain a specifically established body referent

    "remember this place"
        ->
    contextual referent resolution

    "remember this planet; I want to come back"
        ->
    retained referent
        +
    unfinished return significance

The enduring direction is therefore:

**Memory is broader than an open loop.**

A remembered fact / referent may persist after an associated unfinished task
has been resolved.

An open loop represents something that still matters or remains unfinished.

Do not permanently fuse these concepts merely because the first implementation
did.

---

# Prospective Memory Direction

Commander examples have also established a credible future family:

    "when we reach a station, remind me to update this module"

    "sell this when we dock"

    "buy that when we find somewhere that stocks it"

These resemble prospective Memory:

    something matters now
        ->
    it remains relevant across time
        ->
    a future circumstance makes it relevant again
        ->
    Context notices the circumstance
        ->
    Judgement decides whether to surface it
        ->
    the loop may resolve

This direction is accepted as architectural learning.

It is **not yet permission to build**:

- `MemoryManager`;
- `Memory<T>`;
- a universal reminder framework;
- a relationship graph;
- a vector database;
- a generic task engine;
- automatic delegated execution.

Concrete scenarios must continue to earn abstractions.

Capability never automatically grants authority.

A remembered instruction to sell or buy something does not itself grant ARGUS
authority to execute the transaction.

---

# Not Yet Implemented

The following remain unfinished:

- broad `Remember` action semantics;
- separate Memory referent semantics;
- optional future-significance semantics;
- deterministic `"remember this system"` handling;
- deterministic `"remember this planet"` / selected-body handling;
- contextual `"remember this place"` referent resolution;
- use of fresh `Status.json Destination` as a validated selected-body referent;
- persistent remembered-place history independent of open-loop completion;
- multiple simultaneous remembered places;
- multiple simultaneous prospective open loops;
- runtime journal-driven FM-048 departure observation;
- runtime journal-driven FM-048 return / resolution observation;
- Judgement / Expression for Memory acceptance, refusal or failure;
- generic prospective reminders;
- delegated fulfilment of remembered operational intentions.

Do not silently treat any of these as already implemented.

---

# Current Accepted Deferrals

Broad Voice remains downstream of deeper Understanding and Judgement.

Bounded Visual Observation remains accepted for proven telemetry blind spots but
is not automatically next.

Universal Cartographics valuation remains unresolved research.

Floating Eye Windows-host / z-order work remains parked separately.

NavRoute research does not automatically justify NavRoute implementation.

Guardian / direct Commander-threat cognition remains a worthwhile future bounded
direction but is not automatically next.

---

# Exact Immediate Continuation Point

The current runtime return-location Memory checkpoint is complete and pushed.

The exact next engineering task is:

**broaden the Commander Memory-language semantic contract without introducing a
generic Memory framework.**

First bounded design target:

    Remember action
        +
    explicit / contextual referent
        +
    optional future significance

Initial referents should be limited to evidence ARGUS can already establish
truthfully:

- current system;
- current body when authoritative body identity exists;
- selected navigation body from fresh Status Destination only when its
  system identity matches current authoritative Commander system State;
- contextual place resolved from those proven facts.

Initial future significance should remain bounded to the already-proven:

- return later / unfinished return business.

The first coding slice should focus on Understanding / semantic contracts and
deterministic tests.

It should not yet alter persistent storage or invent a universal Memory schema.

After that semantic separation is proven:

1. connect fresh selected-body evidence to the appropriate referent;
2. preserve current-location vs selected-destination truth boundaries;
3. then wire live FM-048 departure / return observation;
4. only generalize prospective Memory when multiple real scenarios justify the
   shared abstraction.

Truth outranks fluency.

Unknown outranks invention.

Capability never automatically grants authority.

The Commander remains the protagonist.

Brain first.

Model last.
