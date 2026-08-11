# ARGUS Engineering Backlog

<!-- ARGUS_TODO_2026_08_11_FM030 -->

## Biological Survey Arc — Live Acceptance Next

Current status:

- FM-028 — implemented / regression tested / runtime wired / live acceptance pending.
- FM-029 — regression proven through existing restraint machinery; no new production capability required.
- FM-030 — implemented / regression tested / Mission Control cross-build verified / live acceptance pending.

Next accepted work:

- Perform natural Windows/Elite FSS acceptance of FM-028 through FM-030 as one continuous survey.
- Confirm ARGUS feels like a crewmate following the survey rather than a biological-signal notification feed.
- Specifically observe:
  - timing of first noteworthy body acknowledgement;
  - silence for equivalent/weaker later discoveries;
  - renewed response only when the developing survey meaning materially escalates;
  - final `FSSAllBodiesFound` reaction relative to what ARGUS already acknowledged during the survey;
  - silence when completion adds no conversationally meaningful conclusion.

Do not add durable survey Memory, queues, cooldown managers, or broader Voice machinery unless live evidence or a new accepted scenario earns them.

Eye work remains parked for separate Windows/Elite validation.


This document tracks accepted actionable engineering work.

Repository truth belongs in `docs/Doctrine/SESSION_STATE.md`.

Completed historical work belongs in Git history and specialist records rather
than remaining forever in the active backlog.

Deferred work must preserve why it is deferred and what would justify
reconsideration.

---

# STARTUP BODY RESTORATION - LIVE RETEST PENDING

Status:

**IMPLEMENTED / REGRESSION TESTED / POST-FIX LIVE ACCEPTANCE PENDING**

Commit:

`94b2449 - fix: restore current body identity from startup location`

Regression coverage protects fresh Odyssey `Location` events with:

- `OnFoot=true`;
- stable `SystemAddress`;
- stable `BodyID`;
- no latitude / longitude requirement merely to establish body identity.

Next convenient live surface startup should verify ARGUS resolves the current
body before a later SRV/Embark/body-local event is needed.

Do not rebuild the fix.

Only complete the live acceptance.

---

# RANGE AUTONOMOUS COMMUNICATION - DEFERRED / NEEDS BOUNDED SCENARIO

Status:

**CONTEXT IMPLEMENTED / GENERIC JUDGEMENT FOUNDATION EXISTS / RANGE COMMUNICATION NOT IMPLEMENTED**

RANGE can establish deterministic sample-separation Context.

The completed autonomous Judgement review has established generic machinery
for:

- primary autonomous attention
- significance
- Commander availability
- ordinary defer / silence
- safety precedence
- Core-owned arbitration

That does not automatically make RANGE speech correct.

Reconsider RANGE communication only when an accepted bounded scenario proves:

- what newly cleared genetic separation means behaviourally
- whether that meaning deserves attention
- whether it deserves communication or only visual acknowledgement
- how repeat suppression / re-arm should work
- whether the Commander is actively sampling
- whether silence would be better

Do not put communication policy in `ExobiologySeparationResolver`.

Context establishes the circumstance.

Judgement owns behavioural significance.

---

# FLOATING EYE / NATIVE MAINTENANCE HANDOFF - LIVE ACCEPTANCE PENDING

Status:

**BRIDGE-FREE EYE PROVEN / HANDOFF CANDIDATE PARKED /
WINDOWS + ELITE VALIDATION PENDING**

The original `DesktopChildSiteBridge` click-through defect is no longer the
active production problem.

Live Windows evidence established a bridge-free direct desktop Composition Eye
that is visible, animated and genuinely click-through.

The remaining issue concerns interactive Commander-facing controls over Elite
Dangerous.

Established evidence:

- WPF maintenance interaction can disturb Elite foreground/input ownership;
- a native maintenance surface avoids ordinary desktop click-through;
- Elite can still consume the same physical mouse input while Elite remains
  foreground;
- deliberately activating the native maintenance HWND prevents Elite from
  receiving that same input.

The current candidate uses a bounded foreground handoff:

maintenance interaction begins
    ->
native ARGUS control temporarily activates
    ->
ARGUS consumes interaction
    ->
previous foreground is restored when interaction ends

Parked branch:

`experiment/eye-attached-host-probe`

Parked checkpoint:

`b573d90`

Pinned recovery tag:

`checkpoint/floating-eye-handoff-2026-08-11`

Current candidate includes:

- native `:: M X D` controls;
- shared floating Eye / control displacement;
- foreground restoration logic;
- Dev Console removed from per-frame drag following.

Do not perform additional speculative Eye work in Codespaces.

Reconsider when Windows and Elite Dangerous are available.

Required live acceptance:

- full Windows solution build;
- Eye remains genuinely click-through;
- maintenance interaction does not leak into Elite;
- Elite foreground returns immediately afterward;
- `M`, `X` and `D` behave correctly;
- Dev Console does not thrash during drag;
- final Dev Console foreground policy is decided;
- cockpit readability is evaluated before visual tuning.

Do not reopen `DesktopChildSiteBridge` experiments unless new evidence points
back to the Eye host itself.

---

# BIOLOGICAL PRESENTATION RESPONSIVENESS - DEFERRED / UNPROVEN

Observation:

The Commander felt that ScanOrganic process-ring updates and final biological
resolution may be slower than previously.

Evidence:

- `CompositionEyeRenderer.cs` was unchanged from checkpoint `4227643`;
- existing process pulse is approximately 1430 ms;
- existing biological resolution choreography is approximately 2100 ms;
- no request-delivery regression has been demonstrated.

Reason for deferral:

No proven defect.

Reconsider when:

a natural presentation/performance pass occurs.

First instrument:

journal observation
    ->
VisualRequest send
    ->
Eye pipe receive
    ->
renderer Apply

before changing animation timings.

---
# RETAINED EXOBIOLOGY / FIELD GUIDE PRESENTATION TUNING - ACCEPTED FOLLOW-UP

Status:

**FUNCTIONALLY ACCEPTED / VISUAL TUNING EARNED BY LIVE FIELD USE**

Live Windows / Elite use on 2026-08-10 established:

- Dormant 1 / 3 retained progress remains reasonably readable
- Dormant 2 / 3 blends too closely into cyan mechanical structure
- the retained-progress geometry and freshness semantics are correct
- only presentation contrast / energy treatment should be reconsidered
- the current Stratum FIELD GUIDE treatment also needs visual tuning

Do not change State, Knowledge, sample progression or freshness semantics to fix
these presentation findings.

For Dormant 2 / 3, seek stronger at-a-glance separation between remembered
biological progress and cyan mechanical Eye structure without making dormant
progress look freshly active.

For Stratum, tune or create dedicated morphology only during an earned FIELD
GUIDE presentation pass.

Generic fallback remains valid until dedicated morphology is accepted.

This is not Priority 0 cognition work.

---

# GENERAL SURVEY WORLD KNOWLEDGE - ACCEPTED FOLLOW-UP

Status:

**BIOLOGICAL BRIDGE COMPLETE / BROADER SURVEY KNOWLEDGE NOT IMPLEMENTED**

The biological FSS/DSS bridge is implemented, regression tested and live
accepted.

Do not reopen that plumbing merely to add unrelated signal categories.

Future survey Knowledge should preserve additional explicit Frontier evidence
such as:

- geological body signals;
- other body/surface signal categories;
- human/surface signal evidence;
- ring/mining survey results;
- non-body FSS signals including USS/distress-type observations;
- NavBeacon/system survey evidence;
- broader planet/ring/asteroid facts;
- DSS mapping-action/performance facts including `ProbesUsed` and
  `EfficiencyTarget`.

Live field breadcrumb - Notable Stellar Phenomena, 2026-08-11:

A real Elite Dangerous FSS session exposed explicit journal evidence:

`event = FSSSignalDiscovered`

`SignalType = Codex`

`SignalName = $Fixed_Event_Life_Cloud;`

`SignalName_Localised = Notable stellar phenomena`

The corresponding FSS target represented a non-body system phenomenon rather
than biological richness attached to a planet.

This is a concrete future Explorer-facing Knowledge candidate.

Potential future path:

authoritative non-body FSS signal
    ->
system survey Knowledge
    ->
Context / Understanding
    ->
Judgement
    ->
optional concise curiosity acknowledgement

Do not jump directly from the signal existing to dialogue.

Before implementation:

- research relevant `FSSSignalDiscovered` Codex / phenomenon variants;
- establish how the signal should be identified and retained;
- establish whether repeated sightings require restraint;
- define a bounded Judgement scenario for when simple explorer curiosity is
  appropriate.

Do not infer from this signal alone:

- biological value;
- rarity;
- credit value;
- strategic priority;
- Commander intent;
- a requirement to visit the phenomenon.

Architectural constraints:

- do not put geological truth inside `BiologicalSurveyKnowledge`;
- preserve `SystemAddress + BodyID` where body identity is established;
- keep system-level, body/ring-level and non-body-signal facts distinct;
- Knowledge existence does not automatically earn speech;
- use Warehouse research before inventing telemetry plumbing;
- reuse Frontier event/sidecar semantics already solved by mature Elite
  projects when provenance and fit are established.

DSS efficiency commentary is specifically NOT implemented.

Before ARGUS judges:

> efficiency bonus achieved

verify the exact Elite rule from authoritative or sufficiently strong
Warehouse evidence.
---

# PRIORITY 1 - CODEX OCCURRENCE / ENVIRONMENT KNOWLEDGE

Continue provenance-backed biological specialist research when it provides a
concrete Commander capability.

Research topics include:

- atmosphere requirements;
- body class;
- gravity;
- body SurfaceTemperature;
- volcanism;
- stellar / nebular / regional restrictions;
- species narrowing;
- variant narrowing;
- colony separation discrepancies;
- values;
- terrain-search heuristics;
- provenance;
- confidence;
- disagreement notes.

Required rule:

environment matches
    !=
organism confirmed present

Fresh field evidence shows HUD temperature and journal body
`SurfaceTemperature` must not be treated as interchangeable without evidence.

Radicoida colony separation remains Unknown.

Do not invent a value.

---

# BIOLOGICAL GLYPH CATALOGUE - ACCEPTED FOLLOW-UP

FIELD GUIDE foundation exists and stable upstream biological identity now makes
completion of the visual catalogue a concrete presentation gain.

Accepted dedicated active Composition glyphs currently include:

- Bacterium;
- Aleoida;
- Cactoida;
- Clypeus;
- Electricae;
- Fonticulua.

Dedicated morphology remains outstanding for:

- Concha;
- Frutexa;
- Fumerola;
- Fungoida;
- Osseus;
- Recepta;
- Stratum;
- Tubus;
- Tussock;
- Radicoida.

Generic fallback remains valid until a dedicated glyph is accepted.

Commander-supplied morphology research aid:

`https://elite-dangerous.fandom.com/wiki/Category:Species`

The page/images are a design research reference.

They are not automatically authoritative telemetry or permission to copy
copyrighted artwork.

Design abstract ARGUS instrument glyphs from stable organism morphology rather
than reproducing source imagery.

Reconsider/order this work during the next earned FIELD GUIDE / Presentation
closure pass.

---

# EXOBIOLOGY EXPEDITION MEMORY - FUTURE

Potential future capability:

- what bodies have been surveyed;
- what biological genera were confirmed;
- what was completed;
- what was sold;
- what remains unresolved;
- what ARGUS and the Commander actually discovered together.

Keep separate:

Commander lifetime history
    !=
current expedition
    !=
ARGUS shared history

Do not create generic Memory merely because historical journals exist.

Reconsider when retained history improves Context, Judgement or companionship.

---

# CAPABILITY-AWARE SHIP GUIDANCE - FUTURE BREADCRUMB

The current field session exposed a useful future Commander-facing capability:

ARGUS may eventually compare the Commander's actual activity style, ship,
loadout, credits and known constraints and judge whether an upgrade provides a
real capability gain.

Example distinction:

long-range transit explorer
    !=
dense local survey / exobiology explorer

Potential evidence includes legitimate `Loadout` snapshots and other
authoritative Commander State.

Do not implement this as a generic ship-tier chatbot.

Reconsider when ARGUS has a bounded trustworthy ship-capability projection and
Judgement can explain why a recommendation fits the Commander's actual activity.

---
# SYSTEM BIOLOGICAL SURVEY ARC - FM-028 IMPLEMENTED / FM-029-030 ACTIVE

Status:

**FM-023 LIVE ACCEPTED / FM-024-027 REGRESSION COVERED /
FM-028 IMPLEMENTED AND CROSS-BUILD VERIFIED /
FM-029-030 ACCEPTED NEXT WORK**

Relevant checkpoints:

`04f3d4c - feat: add biological curiosity session restraint`

`e0b8f9d - feat: wire deferred biological curiosity reconsideration`

`5b2ba6b - docs: define biological survey arc judgement scenarios`

`e59e86f - feat: judge biological body discoveries during FSS`

## Established baseline

Completed capability includes:

- semantic novelty for body survey evidence;
- body-level biological Knowledge from `FSSBodySignals`;
- system completion Knowledge from `FSSAllBodiesFound`;
- startup recovery of system survey Knowledge;
- body-level `BiologicalSurveyUpdateUnderstanding`;
- completed-system `SystemBiologicalSurveyUnderstanding`;
- duplicate/stale semantic suppression;
- body-scope preservation;
- shared biological-curiosity grading;
- Routine / Noteworthy autonomous significance;
- Commander availability handling;
- Core-owned attention arbitration;
- Safety / ShipCondition precedence;
- deterministic bounded biological Expression;
- process-local acknowledgement restraint;
- at most one strongest unacknowledged deferred curiosity candidate;
- later reconsideration through the existing cognition cadence;
- Mission Control runtime orchestration without cognition ownership.

Current biological behavioural tuning remains:

- 1-2 signals -> Sparse / Routine;
- 3-5 -> Interesting / Noteworthy;
- 6-11 -> Strong / Noteworthy;
- 12+ -> highest current curiosity band / Noteworthy.

Counts from separate bodies are never summed to manufacture biological richness.

## FM-028 - timely body discovery

Status:

**IMPLEMENTED / REGRESSION TESTED / RUNTIME WIRED /
CODESPACES CROSS-BUILD VERIFIED / LIVE ELITE ACCEPTANCE PENDING**

ARGUS can now submit fresh noteworthy body-level biological Understanding to
autonomous Judgement before the system survey completes.

`FSSAllBodiesFound` is not required for this body-level cognition.

Current arbitration:

    established autonomous attention
        ->
    one fresh body-level biological Understanding
        ->
    one fresh completed-system biological Understanding
        ->
    retained biological curiosity

Safety and ShipCondition retain precedence.

Mission Control supplies already-resolved Understanding.

It does not own biological significance or communication policy.

Automated checkpoint evidence:

- Core regression suite: **320 / 320 GREEN / GIG**;
- Mission Control Windows-targeted Codespaces cross-build:
  **GREEN / GIG**.

Required remaining acceptance:

- natural Windows / Elite FSS validation showing a noteworthy individual body
  can produce the intended contemporaneous cognition before
  `FSSAllBodiesFound`.

Do not manufacture unusual exploration solely to force this field example.

## FM-029 - developing survey restraint

Status:

**ACCEPTED / NEXT REGRESSION TARGET**

Goal:

Prove that the new timely body-level path behaves like a crewmate following a
developing survey rather than a body-by-body narrator.

Required behaviour:

- equal or weaker already-acknowledged curiosity -> Observe / silence;
- materially stronger unacknowledged body -> may Communicate;
- stronger result while Commander availability is Limited -> Defer through the
  existing restraint contract;
- different BodyID, name or raw count inside the same curiosity band does not
  reset conversational novelty;
- authoritative Knowledge for every body is retained regardless of silence.

Implementation rule:

Test the existing `BiologicalCuriosityRestraint` through the new FM-028 path
first.

Do not add new state, queues, cooldowns or survey managers unless those tests
prove the existing restraint cannot express FM-029 correctly.

## FM-030 - completed survey resolves the earlier arc

Status:

**ACCEPTED / AFTER FM-029**

Goal:

Allow completed-system Understanding to be interpreted in relation to what
ARGUS already noticed while the survey was developing.

Required distinction:

    new completed-system Knowledge
        !=
    automatically new conversational meaning

Completion must not simply replay already-acknowledged body curiosity.

A closing observation is earned only when completion adds bounded,
conversationally meaningful information.

Do not solve FM-030 by:

- suppressing every system completion unconditionally;
- replaying the strongest body because completion occurred;
- creating a chronological FSS announcement history;
- moving this policy into telemetry or Mission Control;
- inventing rarity, value, Commander intent or strategic priority.

## Existing opportunistic evidence

FM-023 remains live accepted.

FM-024 through FM-027 remain deterministic regression coverage and
opportunistic future field evidence.

Natural Strong and 12+ examples remain opportunistic.

No artificial long-distance exploration is required merely to satisfy a test
matrix.

Still separately earned:

- Commander-intent relevance;
- recommendations or body prioritisation;
- conversational dry commentary for Sparse;
- durable expedition / relationship Memory;
- FM-006 direct Commander-request revision.

Do not reopen solved FSS telemetry plumbing to deepen this Judgement work.
# COMMANDER EXPERIENCE LEDGER / PATTERN MEMORY - FUTURE

Status:

**ACCEPTED FUTURE MEMORY CAPABILITY / NOT IMPLEMENTED**

Purpose:

Give ARGUS durable empirical awareness of the Commander's career, shared
history, habits, recurring patterns and meaningful milestones so future
Understanding and Judgement can draw on experience accumulated over long
periods of flying together.

This is not intended to become a vocal statistics dashboard.

The value is:

past experience
    ->
better future Understanding
    ->
better Judgement
    ->
more natural familiarity, restraint, humour and companionship

## Evidence scopes must remain distinct

ARGUS must distinguish:

Frontier authoritative lifetime statistics
    !=
events ARGUS has personally observed
    !=
shared history accumulated while ARGUS and the Commander flew together

Example:

Frontier may establish a lifetime number of systems visited.

ARGUS may separately know how many systems have been visited since his own
records began.

Do not silently describe ARGUS-observed history as the Commander's complete
lifetime career.

## Experience Ledger

Potential durable metrics include facts such as:

- light-years jumped while ARGUS has records;
- systems visited;
- Earth-like worlds discovered where authoritative survey evidence supports it;
- first discoveries / first maps where supported;
- first footfalls;
- biological discoveries and completed sampling;
- heat-warning occurrences;
- sustained/persistent thermal episodes;
- hull-damage occurrences;
- deaths / rebuys where appropriate;
- DSS efficiency successes once the exact mechanic is verified;
- other future metrics that pass the Gain Test.

Do not collect metrics merely because they are countable.

A retained metric must improve future Understanding, Judgement, continuity,
relationship or Commander experience.

## Commander Pattern Memory

Longitudinal evidence may allow ARGUS to recognise recurring behaviour.

Examples:

repeated heat warnings
    +
fuel-scooping Context
    ->
possible recurring fuel-scoop heat pattern

repeated hull damage
    ->
frequent hull-damage pattern

Hull damage alone does NOT prove:

> the Commander crashed

A stronger interpretation such as poor driving / landing requires evidence that
actually establishes the relevant context.

Related data is not interchangeable data.

## Suggested bounded record shape

Do not create an unlimited raw analytics warehouse by default.

A useful pattern record may preserve concepts such as:

Metric
TotalObserved
FirstObservedAt
LastObservedAt
RecentOccurrences
RelevantContextCounts
NotableMaximumOrStreak
LastPatternAcknowledgedAt
RecordingScope / provenance

Keep only enough recent occurrence evidence to recognise meaningful frequency,
change or recurrence.

Older detail may collapse into durable aggregates when no capability requires
the individual records.

## Understanding before Judgement

Counters must never directly trigger dialogue.

Required path:

authoritative observations / State / Knowledge
    ->
Experience Ledger / Pattern Memory
    ->
longitudinal Understanding
    ->
Judgement
    ->
Expression

Examples of possible Understanding:

- recurring fuel-scoop overheating;
- unusually frequent recent hull damage;
- a long period without a previously common thermal mistake;
- a shared exploration milestone;
- meaningful improvement or deterioration in an established pattern.

Judgement must still decide whether the pattern deserves:

- silence;
- acknowledgement;
- advice;
- humour;
- concern;
- a milestone observation.

## Habituation and conversational freshness

ARGUS should remember that he has already acknowledged a recurring pattern.

The same habit continuing should usually produce silence.

A later acknowledgement should require something meaningfully new, such as:

- escalation;
- a notable milestone;
- substantial time since the previous acknowledgement;
- a changed context;
- meaningful improvement;
- recurrence after a long absence.

This allows ARGUS to notice both:

> You keep doing this.

and eventually:

> You haven't done that in a while.

without becoming a repetitive notification system.

## Expression boundary

Pattern Memory and Judgement establish the semantic reason for communication.

A future generative Expression layer may provide fresh wording and personality.

The model must not invent:

- the pattern;
- its frequency;
- its context;
- its significance;
- the Commander's history.

Brain first.

Model last.

## Relationship to existing research

SCAVENGER career/lifetime-awareness and milestone research are supporting
breadcrumbs for this capability.

Frontier `Statistics` may provide authoritative lifetime snapshots for selected
metrics.

ARGUS-owned observations may provide additional lower-level or seemingly
"unimportant" events that Frontier does not retain but which become valuable to
shared history and behavioural pattern recognition.

## Reconsider for implementation when

Long-term Memory work becomes an active engineering priority and at least one
bounded Commander-facing scenario earns the storage model.

Strong first candidates include:

- recurring fuel-scoop heat behaviour;
- shared exploration milestones;
- repeated thermal behaviour with improvement recognition.

Do not begin implementation while the retained-exobiology freshness Windows /
Elite acceptance gate remains open.

---

# ELITE DANGEROUS OPERATIONS - RESEARCH PIN

Status:

**NOT IMPLEMENTED**

First action remains an observability survey of a real Operation.

Determine legitimate evidence for:

- acceptance;
- Runner / instance lifecycle;
- stages;
- objectives;
- deployment;
- death / redeployment;
- completion / failure;
- rewards.

Also determine whether Operation death / redeployment changes assumptions around
existing `Died` / `Resurrect` handling.

Target contextual operational awareness and Judgement.

Do not build a walkthrough narrator.

---

# RHINO / SURFACE MINING - RESEARCH PIN

Status:

**NOT IMPLEMENTED**

Await reproducible gameplay evidence.

Capture legitimate journal / Status / sidecar telemetry before designing the
capability.

Do not infer a mining architecture from assumptions.

---

# NAVROUTE - DEFERRED

Status:

**RESEARCH EXISTS / NOT IMPLEMENTED**

Reason:

Availability of mature plumbing does not itself create an ARGUS capability.

Reconsider when route awareness produces a concrete gain to Understanding,
Judgement, Memory or Commander experience.

When earned, adapt mature NavRoute schema knowledge instead of rediscovering it.

---

# BROAD VOICE - DEFERRED

Development speech output is live proven.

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

Voice must stay downstream of ARGUS-owned cognition.

---

# NEW EYES FOLLOW-ONS - DEFERRED

The Composition sidecar remains the accepted presentation renderer.

Do not add without an earned need:

- universal renderer abstraction;
- two-way acknowledgement protocol;
- elaborate packaging;
- global topmost behaviour;
- another rendering framework;
- Mission Control cognition ownership.

The confirmed broken-pipe shutdown defect is not speculative architecture.

It is an earned bounded reliability fix and is therefore Priority 0B.

---

# ARCHITECTURAL DISCIPLINE

For every proposed capability ask:

1. What does the Commander gain?
2. What evidence exists?
3. Who owns the truth?
4. Is this State, Knowledge, Context, Understanding, Judgement, Expression or
   Presentation?
5. Has somebody already solved the plumbing?
6. Does new complexity pass the Gain Test?

Truth outranks fluency.

Unknown outranks invention.

Capability never automatically grants authority.

The Commander remains the protagonist.