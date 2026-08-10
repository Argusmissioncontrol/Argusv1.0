# ARGUS Engineering Backlog

This document tracks accepted actionable engineering work.

Repository truth belongs in `docs/Doctrine/SESSION_STATE.md`.

Completed historical work belongs in Git history and specialist records rather
than remaining forever in the active backlog.

Deferred work must preserve why it is deferred and what would justify
reconsideration.

---

# PRIORITY 0 - CONNECT PROVEN UNDERSTANDING TO JUDGEMENT

After retained-progress freshness completes Windows / Elite live acceptance,
return to the strategic cognition arc.

Review:

`src/Argus.Core/Cognition/Judgement/AutonomousJudgementContext.cs`

Then review:

- `AutonomousJudgementContextBuilder.cs`;
- Commander availability Context;
- current autonomous-attention inputs;
- `JudgementEngine.cs`;
- relevant cognition tests.

New input now available upstream:

fresh biological survey Understanding can establish:

- a newly discovered biological body;
- biological signal count;
- later DSS-confirmed genera;
- current-body relationship when authoritative locality is established.

Do not make the FSS/DSS resolver speak directly.

Target:

Understanding
    ->
Judgement significance / silence / prioritisation
    ->
Expression

Only later should a replaceable model phrase already-decided ARGUS meaning.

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

# RANGE AUTONOMOUS COMMUNICATION - DEFERRED PENDING JUDGEMENT REVIEW

Status:

**CONTEXT IMPLEMENTED / COMMUNICATION NOT IMPLEMENTED**

RANGE can establish deterministic sample-separation Context.

That capability does not automatically earn speech.

Reconsider when the autonomous Judgement review establishes:

- what biological situation currently owns attention;
- Commander communication availability;
- significance/relevance;
- suppression/re-arm behaviour;
- whether silence is preferable.

Do not put communication policy in the RANGE resolver.

---

# COMPOSITION EYE CLICK-THROUGH - DEFERRED / UNRESOLVED

Status:

**REAL TEMPORARY SUCCESS OBSERVED / NO REPRODUCIBLE PRODUCTION FIX**

Reason for deferral:

A dedicated investigation produced one or more successful live runtime states,
but attempts to promote the behaviour into a clean production implementation
were not reproducible.

Important retained evidence:

- visible `DesktopChildSiteBridge` participated in hit testing;
- mouse capture was not the cause;
- `RootVisual.IsHitTestVisible = false` did not solve it;
- `WM_SETCURSOR` did not solve it;
- `DesktopAttachedSiteBridge` caused the Eye to disappear;
- runtime mutation of an already-alive Eye produced genuine click-through;
- a later state where `_siteBridge.Disable()` executed before a failing native
  style mutation also produced a live session with:
    - visible animated Eye;
    - working Elite click-through;
    - hidden Elite cursor preserved;
    - Chat / Eye working;
    - Dev Console working;
- `SetWindowLongPtr` later failed with Win32 error 87;
- a clean `_siteBridge.Disable()`-only candidate did not reproduce the success;
- restoring the previous experimental source also did not reliably reproduce it.

Current production source is back on the accepted Eye-host baseline.

Reconsider when:

a dedicated presentation-host investigation can reproduce the issue and record
the exact HWND/style/input transition one variable at a time.

Do not reopen opportunistically during cognition work.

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
# SYSTEM BIOLOGICAL SURVEY EVALUATION - READY FOR IMPLEMENTATION

Status:

**PRACTICALLY CONFIRMED / READY FOR IMPLEMENTATION**

Purpose:

Allow ARGUS to understand biological survey information at both body and system
level without requiring a complete system FSS before useful cognition can occur,
while preserving Commander strategic authority and allowing bounded autonomous
curiosity.

## Body-level understanding

`FSSBodySignals` establishes biological survey facts for an individual body.

Each fresh result may update existing `BiologicalSurveyKnowledge` and
body-level Understanding.

A body-level survey result does not automatically:

- establish Commander intent;
- establish strategic priority;
- recommend visiting that body;
- require communication.

## Bounded curiosity

Some objectively unusual or rich biological survey results may independently
earn Curiosity Relevance.

Example:

a body with a notably high biological signal count may justify a brief
acknowledgement when Commander availability and higher-priority concerns permit.

This means:

high biological signal count
    ->
possible curiosity significance

It does NOT mean:

high biological signal count
    ->
Commander should visit the body

The initial threshold is ARGUS behavioural tuning, not Elite Dangerous game
truth, and must remain adjustable following practical experience.

Repeated evidence for the same already-acknowledged fact should not produce
repeated commentary.

Safety and higher operational concerns retain precedence over curiosity.

## System-level evaluation

`FSSAllBodiesFound` is the candidate authoritative boundary indicating that all
celestial bodies in the current system have been identified.

When observed, ARGUS may construct system-level biological survey Understanding
from the accumulated World Knowledge for that `SystemAddress`.

`FSSAllBodiesFound` triggers evaluation.

It does not automatically trigger communication.

## Partial-system fail-safe

ARGUS must not require `FSSAllBodiesFound` before reasoning about an already
known biological body.

If the Commander leaves FSS early, selects, approaches or otherwise makes a
known biological body operationally relevant, body-level Understanding remains
available to Context and Judgement immediately.

System completion enables whole-system evaluation.

It is not a prerequisite for local cognition.

## Commander intent

Biological richness does not establish Commander strategy.

For example:

one biological signal
    !=
unimportant to the Commander

many biological signals
    !=
Commander priority

Current Commander intent may instead be:

- survey everything;
- pursue a particular genus;
- prioritise value;
- ignore exobiology;
- another explicitly established temporary objective.

Explicit current intent must take precedence over older or broader inferred
preferences.

A temporary answer must not silently become a permanent Commander preference.

## Clarification

When current intent is genuinely unknown, ARGUS may clarify only when resolving
that ambiguity would materially change recommendation, prioritisation,
preparation or other behaviour.

Unknown intent alone is not sufficient reason to interrupt.

## Intended cognitive path

body survey evidence
    ->
BiologicalSurveyKnowledge
    ->
body-level Understanding
    ->
optional bounded Curiosity Relevance

and independently:

FSSAllBodiesFound
    ->
system-level survey Understanding
    ->
current Commander intent relevance
    ->
Judgement

If the system survey is incomplete but Commander behaviour makes a known body
relevant, local evaluation may proceed without waiting for system completion.

---

## Semantic novelty and repeat suppression

Live Elite evidence established that a newly emitted journal event does not
necessarily represent newly learned survey meaning.

Frontier was observed re-emitting:

- identical `SAASignalsFound` knowledge for an already-known body;
- `SAASignalsFound` again while approaching a previously surveyed body;
- `SAASignalsFound` during autonomous ship movement where
  `PlayerControlled=false`;
- duplicate `FSSAllBodiesFound` for an already-complete system.

Therefore:

fresh journal event
    !=
new semantic knowledge

Future survey cognition must compare incoming survey evidence with existing
Knowledge before allowing curiosity, clarification, recommendation or other
Judgement significance.

Examples:

same body
+
same biological signal count
+
same confirmed genera
    ->
no new survey significance

already-known system completion
+
repeated `FSSAllBodiesFound`
    ->
no second whole-system evaluation

`PlayerControlled=false` is useful supporting context for autonomous ship
movement.

It must not become a rule that blindly ignores survey evidence.

Semantic novelty is the gate.

## Curiosity strength

Biological richness may support graded Curiosity Relevance.

Conceptually:

routine
    ->
usually silence

noteworthy
    ->
brief acknowledgement may be appropriate

exceptional
    ->
stronger spontaneous acknowledgement may be appropriate

This remains behavioural tuning.

A high biological signal count may justify an:

> oh, look at that

or even an exceptional reaction without establishing:

- strategic priority;
- recommendation;
- Commander intent;
- an obligation to visit the body.

No theoretical maximum biological signal count is currently canonical ARGUS
game truth.

External claims such as a possible maximum of 14 remain research leads unless
stronger evidence establishes them.

### Practical confirmation - LIVE EVIDENCE ESTABLISHED

Live Elite testing on 2026-08-10 confirmed the required telemetry boundaries.

### Partial-system case

In `Wregoe HX-M b51-0`:

`FSSBodySignals`

established:

- body `Wregoe HX-M b51-0 7 a`;
- `SystemAddress = 671493334457`;
- `BodyID = 12`;
- Biological signal count = 2.

The system FSS was deliberately stopped before completion.

No `FSSAllBodiesFound` had yet occurred.

This proves body-level biological Knowledge is available without full-system
completion.

### Later whole-system completion

The same system later emitted:

`FSSAllBodiesFound`

with:

- `SystemAddress = 671493334457`;
- body count = 19.

The biological body had therefore been known more than five minutes before the
whole-system completion event.

This confirms:

body-level cognition
    does not require
`FSSAllBodiesFound`

while:

`FSSAllBodiesFound`
    may anchor
whole-system evaluation

### No-biology completion case

A completed FSS of `Wregoe WE-K b52-0` produced `FSSAllBodiesFound` for 10
bodies without biological body evidence.

A completed system with no known biological interest must not manufacture an
exobiology clarification or acknowledgement.

### Implementation gate

The practical telemetry gate is now satisfied.

Implementation may proceed through the smallest earned path:

`FSSAllBodiesFound`
    +
existing `BiologicalSurveyKnowledge`
    ->
system-level biological survey Understanding

Body-level Understanding must remain independently available before system
completion.

Semantic novelty / repeat suppression must be preserved before this capability
is connected to autonomous Judgement.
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