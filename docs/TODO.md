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

`b83494c - feat: understand FSS signal families`

Current regression baseline:

**489 Core tests GREEN / GIG**

FM-033 / FM-034 / FM-035 DSS efficiency cognition remains live accepted.

FM-036 broad FSS signal-family Understanding is now:

**IMPLEMENTED / RUNTIME DIAGNOSTICS WIRED / REGRESSION TESTED / BUILD GIG /
LIVE RUNTIME ACCEPTANCE PENDING**

The Commander has explicitly reordered the parked Floating Eye behind the
current bounded FSS cognition work.

Current accepted order:

broad FSS signal-family Understanding
    ->
COMPLETE at `b83494c`
    ->
FSS behavioural significance + restraint
    ->
opportunistic live acceptance as suitable signals become available
    ->
deliberate next decision:
continue earned Explorer cognition OR reopen parked Floating Eye

Do not turn FSS event volume into commentary volume.

Near civilization, a relatively small set of FSS signal families may occur many
times in one system.

Occurrence count is not semantic variety.

Understanding all recognised families does not mean speaking about all recognised
families.

The Commander historical journal mine is the first-stop evidence source for
future FSS telemetry questions.

The exact journal count is not tracked because the archive grows during normal
play.

---
# PRIORITY 0 — FSS SIGNAL SIGNIFICANCE AND RESTRAINT

Status:

**NEXT / FM-036 UNDERSTANDING FOUNDATION COMPLETE**

Implementation checkpoint:

`b83494c - feat: understand FSS signal families`

## What already exists

ARGUS can recognise currently evidenced FSS signal families without relying on
localized display text or a generative model to invent meaning.

Current broad domains:

- Infrastructure;
- ActivitySite;
- TransientUss;
- Phenomenon;
- Unknown.

The current resolver preserves raw Frontier identity and selected optional USS
evidence.

Unknown values remain Unknown.

Mission Control exposes development diagnostics.

No FSS autonomous attention or communication is implemented yet.

## Next required capability

Establish a bounded behavioural significance layer.

The design must answer:

- which recognised FSS meanings are always routine;
- which may become opportunities;
- which may become unusual/risk-relevant;
- which require additional Context before they matter;
- how repeated discoveries are restrained;
- how higher-priority Safety / ShipCondition attention wins;
- when silence remains the correct result.

At minimum evaluate:

### Routine / normally silent

- stations;
- outposts;
- installations;
- megaships;
- carriers;
- Nav Beacons;
- ordinary RES/activity-site discoveries.

### Potential contextual opportunity

- Distress Calls;
- Degraded / Encoded / High Grade emissions;
- convoy signals;
- Power-related signals.

Recognition alone does not prove Commander interest or intent.

### Distinct unusual evidence

- Nonhuman Signal Source;
- Notable Stellar Phenomenon.

Do not automatically equate:

Nonhuman Signal
    with
immediate danger

or:

Notable Stellar Phenomenon
    with
rarity/value/material contents

without stronger evidence.

## Repetition rule

Populated systems may emit many repeated instances of the same signal families.

Do not create:

FSSSignalDiscovered
    ->
autonomous speech

as a generic rule.

A future FSS restraint mechanism must operate on semantic novelty/relevance, not
merely changing event identity or system address.

## Historical evidence strategy

Search the Commander local historical journal mine before arranging a contrived
live telemetry hunt.

The archive is continuously growing.

Do not track its exact journal count.

Use it to recover:

- genuine Frontier JSON shapes;
- raw/localized identifier relationships;
- USS subtype examples;
- threat/time fields;
- event sequences;
- edge cases;
- regression fixtures.

The Commander is currently in deep space.

Common populated-system FSS signals may therefore be unavailable for immediate
live acceptance.

That does not block deterministic cognition work supported by historical
evidence.

Live-accept common families opportunistically when the Commander eventually
returns toward civilization.

Do not require another Notable Stellar Phenomenon as a blocking field test.

## Architectural boundary

`FssSignalResolver`
    ->
Understanding

NOT:

`FssSignalResolver`
    ->
speech

Context and Judgement must own behavioural meaning.

Expression remains downstream.

Brain first.

Model last.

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
