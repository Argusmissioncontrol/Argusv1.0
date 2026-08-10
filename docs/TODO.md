# ARGUS Engineering Backlog

This document tracks accepted actionable engineering work.

Repository truth belongs in `docs/Doctrine/SESSION_STATE.md`.

Completed historical work belongs in Git history and specialist records rather
than remaining forever in the active backlog.

Deferred work must preserve why it is deferred and what would justify
reconsideration.

---

# PRIORITY 0 - BIOLOGICAL CURIOSITY RESTRAINT

Status:

**BEHAVIOURAL CONTRACT ACCEPTED / IMPLEMENTATION NEXT**

Relevant Flight Manual scenarios:

- FM-023 - first Interesting richness;
- FM-024 - repeated similar richness;
- FM-025 - richness escalation;
- FM-026 - curiosity during Commander concentration;
- FM-027 - Sparse richness.

Goal:

Add the smallest process-local Judgement/Cognition state required to prevent
biological curiosity from becoming repetitive narration.

Required behaviour:

first Interesting
    ->
may communicate

same acknowledged band again
    ->
silence

stronger band
    ->
may communicate once

noteworthy result while Commander availability is Limited
    ->
Defer
    ->
retain at most one strongest unacknowledged candidate

later suitable availability
    ->
reconsider if still relevant

Sparse
    ->
silent by default

Do not sum biological signal counts across bodies.

Do not add durable Memory, a database, a chronological queue or timer-based
re-arming.

First engineering action:

inspect the existing autonomous Judgement resolver and Mission Control
invocation cadence, then design the smallest Core-owned session state that can
support later reconsideration of one deferred candidate without requiring a new
system-completion event.

Safety retains precedence.

Expression remains downstream of Judgement.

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

# COMPOSITION EYE CLICK-THROUGH - DEFERRED / UNRESOLVED

Status:

**PARTIAL SUCCESS REPRODUCED / PRODUCTION FIX NOT ESTABLISHED**

Historical evidence remains valid:

- visible `DesktopChildSiteBridge` participates in hit testing;
- mouse capture was not the cause;
- `RootVisual.IsHitTestVisible = false` did not solve it;
- earlier `WM_SETCURSOR` handling did not solve it;
- previous `DesktopAttachedSiteBridge` conversion made the Eye disappear;
- earlier runtime mutation produced genuine temporary full click-through;
- `_siteBridge.Disable()` alone was never proven sufficient;
- previous native style mutation produced Win32 error 87.

New 2026-08-10 evidence:

Experimental branch:

`experiment/eye-clickthrough-island-input`

Checkpoint:

`7e535ca - experiment: disable eye content island input`

`ContentIsland.IsIslandEnabled = false` produced a repeatable partial-success
state:

- Eye visible and animated;
- Chat functional;
- Dev Console functional;
- clicks can pass through the Eye when another window owns foreground;
- clicking Elite outside the Eye restores that state;
- interacting with the Dev Console can also restore it;
- dragging / activating ARGUS causes the Eye to block again until foreground is
  moved elsewhere;
- Windows cursor still appears across the visible Eye.

A native probe established that the visible DesktopChildSiteBridge remains the
HWND returned by hit testing while foreground ownership changes.

Observed bridge/root styles did not change across those transitions.

Additional one-variable experiments:

- parent `WM_MOUSEACTIVATE -> MA_NOACTIVATE`: no fix;
- actual bridge HWND subclass with `WM_MOUSEACTIVATE -> MA_NOACTIVATE`: no fix;
- isolated `DesktopAttachedSiteBridge` probe: Eye not visible.

Current primary branch remains on the accepted production Eye-host baseline.

Do not merge `7e535ca` as a production fix.

Retain the experimental branch as evidence.

Important new distinction:

click pass-through
    !=
cursor / native hit-test transparency

Reconsider only during another dedicated Eye-host investigation.

The long-term target is a visually frameless or nearly frameless Composition Eye
surface, while Chat, Dev Console and future menus may remain separate interactive
presentation surfaces.

Do not rewrite Mission Control from WPF without a separately demonstrated gain.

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
# SYSTEM BIOLOGICAL SURVEY EVALUATION - GRADED BASELINE COMPLETE / FOLLOW-UP ACTIVE

Status:

**IMPLEMENTED / 305 REGRESSION TESTS GREEN / RUNTIME WIRED / SPARSE LIVE ACCEPTED**

Current functional checkpoint:

`1bb5ecd - feat: grade biological survey curiosity`

Completed baseline includes:

- semantic novelty for body survey evidence
- system completion Knowledge from `FSSAllBodiesFound`
- startup recovery of system survey Knowledge
- system-level biological survey Understanding
- duplicate completion suppression
- body-scope preservation
- graded biological richness reasons
- Routine / Noteworthy autonomous significance
- Commander availability handling
- Core-owned attention arbitration
- Safety / ShipCondition precedence
- deterministic bounded biological Expression
- Mission Control runtime wiring without cognition ownership

Current graded behavioural tuning:

- 1 - 2 signals on the strongest body -> Sparse / Routine
- 3 - 5 -> Interesting / Noteworthy
- 6 - 11 -> Strong / Noteworthy
- 12+ -> unusually high / Noteworthy

Counts from different bodies are never added together to manufacture richness.

Live field evidence confirmed:

four bodies with one signal each
    ->
highest single-body count = 1
    ->
Sparse
    ->
Routine
    ->
Observe
    ->
silence

Still active:

- live Interesting communication acceptance
- live Strong communication acceptance
- live 12+ communication acceptance
- biological curiosity repetition / habituation scenarios
- future Commander-intent relevance
- future recommendation or body prioritisation only when evidence and intent
  earn them

Current `Defer` has no guaranteed later-delivery mechanism.

Higher-priority attention suppressing biological curiosity in a cycle does not
currently imply a queued retry.

Do not invent either capability in documentation or Expression.

Do not reopen completed telemetry plumbing merely to deepen communication
discipline.

---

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