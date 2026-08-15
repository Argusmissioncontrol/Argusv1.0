# ARGUS Engineering Backlog

---

## Document Purpose

This document tracks accepted actionable engineering work.

It owns:

- active work;
- accepted ordering;
- intentional deferrals;
- reasons for deferral;
- conditions for reconsideration.

Completed historical implementation does not remain in the active backlog.

Implementation truth belongs in `SESSION_STATE.md`.

Strategic direction belongs in `Roadmap.md`.

---

# CURRENT ENGINEERING ORDER

Current pushed implementation checkpoint:

`bc3783f - feat: wire fresh live status into return-location memory`

Current working branch:

`feature/explorer-open-loop-continuity`

Current verified Core regression:

**626 / 626 GREEN / GIG**

Current complete Windows solution build:

**GREEN / GIG**

Live return-location acceptance:

**PASS / PASS**

Verified:

    stale Status
        ->
    no current-location Memory creation

    fresh live Status
        ->
    durable Memory creation

Cross-session durable Memory reload:

**VERIFIED LIVE**

## Priority 0 - Broaden Memory request semantics

Status:

**ACTIVE / EXACT NEXT CAPABILITY SLICE**

The first durable return-location Memory vertical slice is implemented and
verified.

The current fused semantic value:

`RememberCurrentLocationForReturn`

was useful scaffolding for the first vertical slice.

It must not become the final definition of ARGUS Memory.

The next bounded task is to separate:

    Memory action
        +
    referent
        +
    optional future significance

Initial accepted action:

`Remember`

Initial referents must remain bounded to evidence ARGUS can already establish
truthfully:

- current system;
- current body when authoritative current body identity exists;
- selected navigation body when fresh `Status.json Destination` establishes
  it and its system identity matches current authoritative Commander system
  State;
- contextual place resolved only from proven current / selected evidence.

Initial accepted future significance:

- return later / unfinished return business.

Examples:

    "remember this system"
        ->
    Remember
        +
    current system

    "remember this planet"
        ->
    Remember
        +
    validated body referent

    "remember this place"
        ->
    Remember
        +
    contextual place

    "remember this place; I want to come back"
        ->
    Remember
        +
    contextual place
        +
    return-later significance

The first implementation slice should focus on Understanding / semantic
contracts and deterministic tests.

Do not redesign persistence merely because the language contract broadens.

Do not introduce:

- generic `Memory<T>`;
- `MemoryManager`;
- vector / embedding storage;
- relationship graphs;
- generic task frameworks;
- universal reminder infrastructure.

Complexity must be earned by concrete capabilities.

## Priority 1 - Validate selected-body Memory referents

Status:

**ACCEPTED NEXT AFTER SEMANTIC CONTRACT**

`Status.json Destination` Perception is implemented.

Status freshness Context is implemented.

A future referent resolver may use a fresh Destination to establish an
explicitly requested selected planet / body.

For this first bounded body-selection slice:

    Destination.System
        ==
    CommanderState.CurrentSystemAddress

is required.

If the system identities do not cohere, the requested body referent remains
Unknown.

Hard truth boundary:

    selected body
        !=
    Commander current body

A selected navigation body must never overwrite current-location truth.

Explicit current-system wording must not be hijacked by a selected body.

If the Commander explicitly asks ARGUS to remember a planet / body and the
required evidence is absent, stale or incoherent, Unknown is preferable to
silently remembering a different referent.

Contextual `"this place"` behaviour must be specified and tested.

## Priority 2 - Complete live FM-048 lifecycle observation

Status:

**SEMANTIC LIFECYCLE IMPLEMENTED / RUNTIME OBSERVATION NOT YET WIRED**

`ReturnLocationMemory.Observe(...)` already implements and tests:

- departure arming;
- system-scoped return;
- body-scoped return;
- resolution;
- Unknown evidence restraint.

`DurableReturnLocationMemory.Observe(...)` already persists lifecycle
transitions and rolls semantic state back if persistence fails.

Still required:

- feed appropriate authoritative live State changes into the same
  application-lifetime durable Memory instance;
- persist proven departure;
- preserve armed state across restart;
- persist proven return / resolution;
- prevent Unknown evidence from proving departure or return;
- leave communication policy to Judgement.

Do not infer completion from elapsed time or display labels.

## Priority 3 - Prospective Memory after another concrete scenario

Status:

**ACCEPTED DIRECTION / NOT YET IMPLEMENTATION**

Commander examples establish a broader prospective-Memory direction:

- remind me to update a module when we reach a station;
- sell something when we dock;
- buy something when an appropriate supplier is available.

Potential common shape:

    explicit Commander meaning
        ->
    retained intention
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

This is not yet enough evidence for a universal task or reminder framework.

Implement another concrete prospective scenario before deciding whether a
shared abstraction has actually been earned.

Remembered intent does not automatically grant execution authority.

## Current capability boundaries

Current ownership remains:

    Perception
        ->
    factual Status / Destination evidence

    Context
        ->
    Status freshness

    Understanding
        ->
    Commander request meaning

    Cognition
        ->
    routing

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

## Current accepted limitations

The current implementation deliberately supports:

- one unresolved return-location open loop;
- durable cross-session persistence;
- system-scoped or body-scoped identity;
- explicit return-location request;
- verified-recent Status gating.

It does not yet support:

- arbitrary remembered entities;
- multiple simultaneous open loops;
- broad remembered-place history;
- selected-body Memory semantics;
- generic prospective reminders;
- live FM-048 observation wiring;
- autonomous execution;
- final Memory acknowledgement dialogue.

Truth outranks fluency.

Unknown outranks invention.

Capability never automatically grants authority.

The Commander remains the protagonist.

Brain first.

Model last.

---
# PRESERVED POST-FSS BREADCRUMBS

Status:

**SUPERSEDED AS CURRENT DIRECTION / DEFERRED BREADCRUMBS RETAINED**

Completed implementation checkpoint:

`f563d38 - feat: add FSS behavioural significance and restraint`

The bounded FSS significance/restraint obligation that previously occupied
Priority 0 is complete.

It must not remain disguised as active work.

The original Post-FSS direction gate was resolved by later Era-2 work.

The material below remains only because it preserves still-valid deferred
breadcrumbs.

Current engineering order is owned by the top of this TODO.

## Option A - Continue earned Explorer cognition

Continue deepening ARGUS as an exploration crewmate only through a concrete
capability that earns its complexity.

Possible evidence and research breadcrumbs exist for broader Explorer cognition,
but none is automatically selected by this TODO.

Before implementation:

1. define the Commander-facing gain;
2. inspect current repository boundaries;
3. search the Commander historical journal mine;
4. search SCAVENGER / Warehouse material for solved plumbing and semantics;
5. write bounded behavioural scenarios where Judgement or communication is
   involved;
6. preserve Brain-first ownership.

Do not build a generic Explorer framework merely because several future
capabilities are imaginable.

## Option B - Reopen the parked Floating Eye

The Floating Eye remains the intended final Eye presentation form.

Reopening it is a deliberate presentation-engineering decision.

Use the existing parked experiment coordinates below.

Do not silently merge experimental Windows-host behaviour into the active branch.

Do not redesign the Eye identity merely because host behaviour is unresolved.

## Other Explorer breadcrumbs preserved, not auto-promoted

The following remain accepted future capability breadcrumbs:

- broader prospective Memory / unfinished-business cases beyond the implemented
  return-location foundation;
- discovered USS -> Commander chooses to investigate -> later arrival /
  completion arc;
- Commander expedition-intent awareness;
- broader capability-aware exploration opportunity reasoning.

These are not automatically the next task.

Do not create generic Memory, intent or exploration frameworks merely because
the future concepts exist.

## Parallel opportunistic FSS acceptance

Broad FSS live acceptance remains outstanding but does not block either direction.

When suitable live evidence naturally appears:

- verify fresh runtime Understanding;
- verify routine traffic remains silent;
- verify noteworthy FSS meaning reaches the intended Judgement path;
- record only behaviour actually observed.

Do not manufacture the field conditions.

## FSS follow-ups intentionally not auto-promoted

The current FSS capability deliberately leaves several possible future refinements
unselected:

- Distress Call behavioural significance;
- Weapons Fire behavioural significance;
- persistent system-level non-body FSS World Knowledge;
- richer Commander-intent-aware USS relevance;
- capability-aware Notable Stellar Phenomenon advice based on authoritative
  ship/loadout evidence.

For the NSP equipment breadcrumb:

Research Limpet capability may eventually refine advice when authoritative
current ship capability is available.

Do not infer missing equipment from absent or unrelated telemetry.

Do not build a giant Loadout subsystem merely to support one sentence.

These items remain deferred until a concrete capability gain earns them.

---
# PRIORITY 1 â€” FLOATING EYE HANDOFF / WINDOW BEHAVIOUR

Status:

**PARKED EXPERIMENT / EXPLICITLY REORDERED BEHIND CURRENT FSS COGNITION SLICE**

The Floating Eye is the intended final Eye presentation form.

This is not a request to redesign its visual identity.

The currently unresolved work is Windows host / interaction behaviour.

## Recovery coordinates

Experiment branch:

`experiment/eye-attached-host-probe`

Pinned recovery tag:

`checkpoint/floating-eye-handoff-2026-08-11`

Tag target:

`ffe1321 - wip: checkpoint floating eye foreground handoff`

Remote branch then advanced through:

`0b9b77d - wip: complete floating presentation handoff candidate`

to:

`b573d90 - docs: park floating eye pending Windows validation`

Use the remote branch history deliberately.

Do not assume the recovery tag itself points to the final parked commit.

## Foreground-handoff candidate

Recovered candidate work includes:

- native `:: M X D` controls;
- shared floating Eye / maintenance displacement;
- temporary native foreground ownership during maintenance interaction;
- restoration of previous foreground afterward;
- Dev Console removed from per-frame drag following;
- Dev Console reposition after drag completion.

Live evidence already established that Elite input behaviour differs from an
ordinary desktop window when Elite remains foreground.

Reopen this only with Windows and Elite available.

## Separate z-order / topmost defect

Commander observation:

the Eye may remain alive but disappear behind other windows.

Dragging it restores expected ordering.

Status:

**UNRESOLVED**

Do not silently conflate this with foreground input handoff.

First reproduce and identify:

- which HWND loses z-order;
- owner relationship;
- topmost state;
- what drag changes that restores visibility.

Do not solve this by globally forcing every ARGUS surface topmost unless evidence
earns that behaviour.

## Required live acceptance

When this work resumes:

- full Windows solution GIG;
- Eye remains genuinely click-through;
- maintenance interaction does not leak into Elite;
- Elite foreground returns correctly;
- `M`, `X`, `D` behave correctly;
- drag works;
- Dev Console does not thrash;
- z-order defect is separately reproduced and fixed;
- cockpit readability is evaluated before visual redesign.

---

# ACCEPTED FOLLOW-UP â€” BIOLOGICAL PRESENTATION RESPONSIVENESS

Status:

**DEFERRED / DEFECT NOT PROVEN**

Earlier live perception suggested final 3 / 3 biological resolution could appear
roughly 3â€“4 seconds after Elite's own notification.

Correctness remains accepted.

Do not change animation duration by feel.

First instrument:

journal Observation
    ->
semantic `VisualRequest` send
    ->
Eye pipe receive
    ->
renderer `Apply`

Only change the layer demonstrated to own the latency.

Do not change State, Knowledge, sample progression or freshness semantics to
hide a presentation-timing problem.

---

# ACCEPTED FOLLOW-UP â€” PRE-DSS BIOLOGICAL RECOMMENDATION

Status:

**NOT IMPLEMENTED**

ARGUS can derive bounded environmental biological possibility.

That does not automatically justify:

> worth checking out

Possible future path:

environmental opportunity
    ->
operational / Commander relevance
    ->
Judgement
    ->
recommendation or silence

Recommendation remains behaviour.

It is not telemetry truth.

Do not equate:

eligible biology
    with
valuable biology
    with
Commander priority.

---

# ACCEPTED FOLLOW-UP â€” FM-029 SURVEY MOMENTUM REFINEMENT

Status:

**ACCEPTED / NOT IMPLEMENTED**

Live FM-029 behaviour was correct but conservative.

Potential refinement:

first noteworthy body
    ->
one contemporaneous acknowledgement may be earned

second distinct comparable-or-better noteworthy body
    ->
may establish developing survey momentum once

later equivalent bodies
    ->
normally silent

materially stronger later body
    ->
may earn escalation

system completion
    ->
speak only if the final picture adds meaning not already acknowledged

Do not turn this into a body counter or chronological announcement queue.

---

# RANGE AUTONOMOUS COMMUNICATION

Status:

**CONTEXT IMPLEMENTED / AUTONOMOUS RANGE SPEECH NOT IMPLEMENTED**

ARGUS can deterministically establish genetic sample-separation Context from
fresh coherent evidence.

That does not decide whether newly cleared separation deserves communication.

Reconsider only after a bounded behavioural scenario determines:

- whether `BecameReady` deserves attention;
- whether visual acknowledgement is enough;
- whether speech helps;
- how repeat suppression / re-arm works;
- whether active sampling context matters;
- when silence is better.

Do not put communication policy in `ExobiologySeparationResolver`.

Context establishes circumstance.

Judgement establishes significance.

---

# GENERAL SURVEY WORLD KNOWLEDGE

Status:

**BIOLOGICAL BRIDGE COMPLETE / BROADER SURVEY KNOWLEDGE NOT IMPLEMENTED**

Do not reopen working biological FSS/DSS plumbing merely to support unrelated
signal domains.

Accepted future evidence categories include:

- geological body signals;
- other explicit body / surface signal categories;
- human / surface signals where Frontier supports them;
- ring / mining survey results;
- non-body FSS signals;
- USS / distress-type evidence;
- NavBeacon / system-survey evidence;
- body / ring / asteroid semantics;
- DSS mapping-performance facts.

Preserve scope:

system facts
    !=
body / ring facts
    !=
non-body signal facts
    !=
Commander current location

Do not stuff unrelated truth into `BiologicalSurveyKnowledge`.

## Notable Stellar Phenomena field breadcrumb

Live FSS evidence observed:

`event = FSSSignalDiscovered`

`SignalType = Codex`

`SignalName = $Fixed_Event_Life_Cloud;`

`SignalName_Localised = Notable stellar phenomena`

This is a concrete future Explorer-facing Knowledge candidate.

Before implementation:

- research relevant Codex / phenomenon variants;
- determine semantic identity;
- determine persistence scope;
- define duplicate / novelty handling;
- define a bounded curiosity scenario.

Do not infer from this event alone:

- rarity;
- value;
- strategic priority;
- Commander intent;
- a requirement to visit.

Warehouse first.

---

# SPECIALIST EXOBIOLOGY OCCURRENCE / CODEX KNOWLEDGE

Status:

**ACTIVE KNOWLEDGE FOUNDATION EXISTS / FURTHER EXPANSION EARNED PER CAPABILITY**

Current occurrence knowledge is intentionally partial.

Continue provenance-backed research where it supports a concrete Commander
capability.

Potential dimensions include:

- atmosphere;
- body class;
- gravity;
- `SurfaceTemperature`;
- volcanism;
- stellar restrictions;
- nebular / regional restrictions;
- species narrowing;
- variant narrowing;
- colony separation;
- terrain-search heuristics;
- value;
- provenance;
- confidence;
- disagreement notes.

Required epistemic rule:

environment matches
    !=
organism confirmed present

Do not silently treat HUD temperature and journal `SurfaceTemperature` as
interchangeable evidence.

Radicoida colony-separation distance remains Unknown unless authoritative /
strong newer evidence establishes it.

Unknown is better than an invented number.

---

# EXOBIOLOGY EXPEDITION MEMORY

Status:

**FUTURE**

Potential gain:

- bodies surveyed;
- genera confirmed;
- completed specimens;
- sold biological data;
- unresolved survey work;
- what ARGUS and the Commander actually discovered together.

Required distinction:

Commander lifetime history
    !=
current expedition
    !=
ARGUS shared history

Historical Frontier evidence existing before ARGUS does not become shared
experience merely because ARGUS can read it later.

Reconsider when durable survey history improves Context, Judgement or
companionship enough to earn persistence.

---

# COMMANDER EXPERIENCE LEDGER / PATTERN MEMORY

Status:

**ACCEPTED FUTURE MEMORY CAPABILITY / NOT IMPLEMENTED**

Purpose:

allow accumulated experience to improve future Understanding and Judgement
without turning ARGUS into a statistics dashboard.

Evidence scopes must remain distinct:

Frontier lifetime statistics
    !=
ARGUS-observed events
    !=
shared ARGUS/Commander history

Potential retained measures include, when they pass the Gain Test:

- light-years observed while ARGUS has records;
- systems visited;
- exploration milestones;
- first footfalls;
- biological discoveries / completions;
- thermal episodes;
- hull-damage occurrences;
- deaths / rebuys where appropriate;
- DSS-efficiency outcomes after that mechanic is correctly implemented.

Counters must never directly trigger dialogue.

Required path:

authoritative evidence
    ->
Experience Ledger / Pattern Memory
    ->
longitudinal Understanding
    ->
Judgement
    ->
Expression

Possible future pattern meanings include:

- recurring fuel-scoop overheating;
- unusually frequent recent hull damage;
- meaningful improvement;
- recurrence after long absence;
- shared exploration milestones.

Habituation matters.

ARGUS must remember not only the pattern but whether he has already acknowledged
it.

Reconsider when Memory becomes an active strategic priority and at least one
bounded Commander-facing scenario earns the storage model.

---

# CAPABILITY-AWARE SHIP GUIDANCE

Status:

**FUTURE BREADCRUMB**

Potential future capability:

judge whether a ship/loadout upgrade creates a real gain for the Commander's
actual activity rather than acting like a generic ship-tier chatbot.

Example:

long-range transit explorer
    !=
dense local exobiology survey explorer

Potential evidence may include:

- authoritative `Loadout`;
- known ship capability;
- current activity;
- credits / constraints where legitimately established.

Reconsider only after ARGUS owns a bounded trustworthy capability projection and
Judgement can explain why the recommendation fits the Commander.

---

# ELITE DANGEROUS OPERATIONS

Status:

**RESEARCH PIN / NOT IMPLEMENTED**

First action:

perform an observability survey of a real Operation.

Establish legitimate evidence for:

- acceptance;
- Runner / instance;
- stages;
- objectives;
- deployment;
- death / redeployment;
- completion / failure;
- rewards.

Determine whether Operation death / redeployment changes assumptions around
existing death/reconstruction handling.

Target contextual operational awareness.

Do not build a walkthrough narrator.

---

# RHINO / SURFACE MINING

Status:

**RESEARCH PIN / NOT IMPLEMENTED**

Await reproducible legitimate gameplay evidence.

Capture actual:

- journal;
- Status;
- sidecar;

evidence before designing capability architecture.

Do not infer a mining system from assumptions.

---

# NAVROUTE

Status:

**RESEARCH EXISTS / NOT IMPLEMENTED**

Mature plumbing existing does not itself create an ARGUS capability.

Reconsider when route awareness provides a concrete gain to:

- Understanding;
- Judgement;
- Memory;
- Commander experience.

When earned, adapt proven schema/plumbing rather than rediscovering it.

---

# BROAD VOICE

Status:

**DEFERRED**

Development speech output is proven downstream machinery.

Still deferred:

- STT;
- VAD;
- wake word;
- addressedness;
- final natural TTS;
- interruption;
- barge-in;
- broad conversation;
- generative natural Expression.

Reason:

deeper Understanding and Judgement remain the strategic priority.

Voice must remain downstream of ARGUS-owned cognition.

A language model may express ARGUS.

It must not become ARGUS.

---

# RENDERER / NEW EYES FOLLOW-ONS

Status:

**DEFERRED UNLESS EARNED**

The Microsoft Composition sidecar remains the current accepted active renderer.

Do not manufacture infrastructure merely because it would look architecturally
complete.

Do not add without a concrete need:

- universal renderer abstraction;
- two-way ACK protocol;
- giant IPC framework;
- elaborate packaging framework;
- another rendering rewrite;
- global topmost policy;
- Mission Control cognition ownership.

The current source already contains bounded broken-pipe / renderer-disappearance
handling.

Do not leave the old broken-pipe fix listed as active work.

The known Floating Eye z-order defect is a concrete future defect and should be
investigated when Floating Eye work intentionally resumes.

---

# ARCHITECTURAL DISCIPLINE

For every proposed capability ask:

1. What does the Commander gain?
2. What legitimate evidence exists?
3. Who owns the truth?
4. Is this State, Knowledge, Context, Understanding, Judgement, Expression or
   Presentation?
5. Has mature Elite tooling already solved the plumbing?
6. Does the complexity pass the Gain Test?

Truth outranks fluency.

Unknown outranks invention.

Capability never automatically grants authority.

The Commander remains the protagonist.

Brain first.

Model last.





---

<!-- GEOLOGICAL_SURVEY_UNDERSTANDING_GAP -->

# DEFERRED — Broader Surface Survey Understanding

Status:

**ACCEPTED OBSERVABILITY GAP / NOT IMPLEMENTED**

Live DSS acceptance exposed a body with three confirmed Geological signals while
the existing biological diagnostic correctly remained unable to describe those
signals as biological survey Knowledge.

This is not evidence that `BiologicalSurveyKnowledge` should absorb geology.

It is evidence that broader Explorer-facing body survey Understanding remains
missing.

Future work may earn separate semantic coverage for:

- Geological DSS signals;
- Human surface signals;
- other researched surface-signal categories;
- First Footfall / discovery opportunity state where authoritative evidence
  exists.

Preserve the hard boundary:

`Geological signal count`
    !=
`biological genus presence`

In particular:

`Geological signals`
    !=
`Fumerola`

Biological `Fumerola` catalogue / glyph support must remain separate from
geological `Fumarole` features.

Reconsider when broader Explorer World Knowledge becomes the active capability.

Do not create a generic survey subsystem merely because multiple Frontier
categories exist.

Apply the Gain Test.

---

<!-- BOUNDED_VISUAL_OBSERVATION -->

# DEFERRED — Bounded Visual Observation for Telemetry Blind Spots

Status:

**ACCEPTED CAPABILITY / NOT IMPLEMENTED**

Purpose:

Give ARGUS a narrowly bounded visual sense for important game facts that are
visible to the Commander but are not reliably exposed through the legitimate
journal / Status / sidecar telemetry currently available to ARGUS.

This must not become continuous screen watching or a generic computer-vision
layer.

The governing rule is:

    existing trusted telemetry
        ->
    use telemetry

    proven telemetry blind spot
        +
    concrete Commander gain
        ->
    a bounded visual observation may be earned

Visual evidence enters ARGUS through Perception / Observation.

Capture machinery must not directly mutate authoritative State, Knowledge,
Context or Judgement.

## Sensor constraints

The visual sensor must:

- remain inactive when no accepted observation trigger exists;
- keep captured frames in memory only by default;
- create no PNG, JPG, video or temporary screenshot files;
- operate for a short bounded observation window;
- inspect only the smallest useful HUD region where practical;
- avoid blocking the Mission Control UI thread;
- release capture / GPU / RAM resources immediately after success or timeout;
- report Confirmed / NotObserved / Unknown rather than inventing certainty;
- avoid duplicating journal / Status telemetry that ARGUS already receives
  reliably.

A future shared implementation may provide bounded capture infrastructure used
by multiple specialist observers.

Do not create a giant generic vision subsystem before these concrete uses earn
the necessary abstraction.

---

## Earned Use 1 — Genetic Sampler Burn / Discard Confirmation

Status:

**ACCEPTED / PROVEN OBSERVABILITY GAP**

Existing live research established that the Commander may manually burn /
discard an unfinished Genetic Sampler cartridge without ARGUS receiving a
reliable journal or Status reset signal.

Current conservative behaviour correctly preserves remembered unfinished
progress because Unknown outranks invention.

Candidate visual chain:

    authoritative unfinished sampler progress known
        +
    Commander action / sampler context earns observation
        ->
    short bounded sampler-HUD observation window
        ->
    visually confirmed cartridge discard / reset
        ->
    SamplerDiscardObserved
        ->
    normal ARGUS Perception / State / Knowledge ownership handles the result

A key press alone is not evidence that the sampler was successfully emptied.

Animation assumptions alone are not sufficient.

Before implementation, field research must identify a stable visual signature
for the actual discard / reset result.

---

## Earned Use 2 — First Footfall on Known Biological Worlds

Status:

**ACCEPTED / RESEARCH + IMPLEMENTATION DEFERRED**

First Footfall must not be inferred merely from `Disembark`.

The visual observer should wake only when contextual evidence earns the cost.

Candidate observation gate:

    Disembark
        +
    OnPlanet = true
        +
    current body identity known
        +
    BiologicalSurveyKnowledge says biological signals > 0
        +
    First Footfall status for this body = Unknown
        ->
    short bounded First Footfall visual observation window

Known zero-biological / geological-only bodies must not trigger this observer.

Unknown biological status must not silently be treated as confirmed biological
presence.

Prefer checking once per body unless the previous observation remained Unknown.

Candidate semantic chain:

    known biological signals
        +
    visually confirmed First Footfall
        ->
    high-value exobiology opportunity Context
        ->
    Judgement

Working behavioural nickname:

**ACHTUNG ALARM**

The nickname does not define canonical Expression.

First Footfall itself must not be represented as a credit payout.

Catalogue base value, possible First Logged bonus opportunity and realized
Vista Genomics payout remain separate truths.

---

## Candidate Use 3 — Module Malfunction Observation

Status:

**RESEARCH CANDIDATE / NOT YET ACCEPTED IMPLEMENTATION**

Existing telemetry research has not established a generic reliable live module
malfunction signal equivalent to the cockpit warning visible to the Commander.

A future bounded observer may be justified when existing telemetry provides
reason to suspect module deterioration or malfunction.

Do not continuously scan the cockpit for module warnings.

Do not infer specific damaged-module truth until a stable visual signature and
identity mapping have been field validated.

Keep separate:

    known thermal / combat condition
        !=
    visually observed malfunction
        !=
    authoritative module health percentage
        !=
    recommendation or delegated repair action

---

## Developer-Only Candidate — HUD Timing Instrumentation

A temporary in-memory visual observer may also be useful during engineering to
timestamp Elite's visible HUD state and compare it with:

    visible Elite event
        ->
    journal arrival
        ->
    ARGUS Perception
        ->
    Understanding
        ->
    presentation

This may help investigate observed presentation latency such as biological
completion timing.

It is diagnostic instrumentation, not automatically a permanent ARGUS sense.

Remove or disable it when the investigation no longer creates engineering gain.

---

## Reconsideration condition

Implement bounded visual observation when one of the accepted use cases becomes
the deliberate next capability and field evidence identifies the stable visual
signature required to make the observation trustworthy.

Before implementation:

- inspect the Commander Warehouse first;
- verify no stronger legitimate telemetry source has become available;
- prefer established Windows capture plumbing where appropriate;
- benchmark idle and active performance;
- prove that no image files are written;
- preserve Brain-first ownership boundaries.

Capability does not grant authority.

Visual availability does not grant permission for continuous surveillance.

Truth outranks fluency.

Unknown outranks invention.


---

# RESEARCH FOLLOW-UP - CARTOGRAPHIC EXPEDITION VALUATION

Status:

**FIELD CALIBRATION COMPLETE / MODEL INCOMPLETE / NOT READY FOR ARGUS VALUE CLAIMS**

Frozen blind prediction:

`5,787,677 Cr`

Authoritative Frontier base sale:

`8,099,538 Cr`

Observed underprediction:

`2,311,861 Cr`

Both `MultiSellExplorationData` transactions reported zero Bonus.

Therefore current deterministic cartographic valuation is materially
incomplete.

Retain the pre-sale manifest and raw mine until reconciliation work is complete.

Investigate the missing base valuation using journal evidence and mature,
transparent Elite valuation sources.

Do not apply an arbitrary correction multiplier.

Do not present cartographic value with the same confidence as the now
field-validated exobiology base valuation.
