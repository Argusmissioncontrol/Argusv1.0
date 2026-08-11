# ARGUS Engineering Backlog

This document tracks accepted actionable engineering work.

Repository truth belongs in `docs/Doctrine/SESSION_STATE.md`.

Completed historical work belongs in Git history and specialist records rather
than remaining forever in the active backlog.

Deferred work must preserve why it is deferred and what would justify
reconsideration.

---

# PRIORITY 0 - BIOLOGICAL CURIOSITY COMMUNICATION DISCIPLINE

Status:

**GRADED RICHNESS IMPLEMENTED / SPARSE LIVE ACCEPTED / RESTRAINT SCENARIOS NEXT**

Current functional checkpoint:

`1bb5ecd - feat: grade biological survey curiosity`

Current Core regression suite:

**305 / 305**

ARGUS now distinguishes the strongest known single-body biological signal count
into bounded semantic reasons:

- no positive count -> SystemSurveyCompleted
- 1 - 2 -> SparseBiologicalSignalCount
- 3 - 5 -> InterestingBiologicalSignalCount
- 6 - 11 -> StrongBiologicalSignalCount
- 12+ -> NoteworthyBiologicalSignalCount

Generic autonomous significance remains intentionally small:

- Routine
- Noteworthy

Biological grading therefore remains domain-specific rather than contaminating
every autonomous cognition domain.

## Live acceptance

Live Elite testing on 2026-08-10 confirmed:

- one-signal biology -> Sparse -> Routine -> Observe -> silence;
- four separate one-signal biological bodies in one completed system still
  resolve as Sparse;
- signal counts from separate bodies are not summed;
- Commander availability was Available;
- no Expression or Voice request followed the sparse Judgement.

This establishes live runtime evidence for:

body scope preservation
    +
graded semantic reason
    +
deliberate silence

The 3+, 6+ and 12+ communicating branches remain regression-covered but have not
yet occurred naturally in live field testing.

Do not force an artificial exploration trip to find them.

## Next accepted work

Before implementation, define Flight Manual scenarios for biological curiosity
communication discipline.

Required behavioural questions:

- first Interesting discovery during quiet travel;
- repeated similar Interesting discoveries;
- escalation from Interesting to Strong;
- escalation to unusually high richness;
- sparse biology and possible future dry commentary;
- Commander Limited availability;
- higher-priority Safety / ShipCondition displacement;
- whether any deferred curiosity truly needs retained state.

No chatter timer, cooldown, queue, Memory service or persistence mechanism is
accepted merely by naming these questions.

A mechanism must earn itself through the scenarios.

Important implementation truth:

current `Defer`
    !=
guaranteed later communication

and:

higher-priority attention wins now
    !=
biology is currently queued for later

Do not describe capabilities the code does not own.

## Behavioural invariant

Keep separate:

biological signal count
    ->
richness evidence

richness evidence
    ->
possible curiosity significance

curiosity significance
    ->
possible communication

Never collapse this into:

signal count
    ->
value

or:

signal count
    ->
Commander should land

or:

signal count
    ->
Commander intent

The goal is a crewmate who notices selectively.

Not a survey announcer.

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

**BRIDGE-FREE EYE PROVEN / HANDOFF CANDIDATE PREPARED /
WINDOWS + ELITE VALIDATION PENDING**

The original `DesktopChildSiteBridge` click-through defect is no longer the
active production problem.

Newer live Windows evidence established that the production Eye can use a
bridge-free direct desktop Composition target and remain:

- visible;
- animated;
- transparent;
- genuinely click-through;
- compatible with the existing ARGUS runtime and semantic Eye requests.

The remaining problem concerns interactive Commander-facing controls.

Established live evidence:

- interactive WPF maintenance controls disturb Elite foreground/input ownership;
- a pure native maintenance HWND can drag without creating the old reset-click
  problem;
- while Elite remains foreground, Elite can still consume the same physical
  mouse input even though ordinary desktop applications do not receive the
  click behind the native control;
- intentionally activating the native maintenance HWND prevents Elite from
  receiving that same physical click.

The current candidate therefore uses a bounded foreground handoff:

maintenance interaction begins
    ->
native ARGUS control temporarily activates
    ->
ARGUS consumes the maintenance interaction
    ->
previous foreground window is restored when interaction ends

Current branch:

`experiment/eye-attached-host-probe`

Current prepared checkpoint:

`0b9b77d`

Pinned recovery tag:

`checkpoint/floating-eye-handoff-2026-08-11`

Current prepared implementation includes:

- native `:: M X D` maintenance controls;
- shared floating displacement for Eye + maintenance strip;
- foreground restoration candidate logic;
- Dev Console removed from per-frame drag following;
- intended one-time Dev Console reposition after drag completion.

Do not perform additional speculative Floating Eye work in Codespaces.

Reconsider when:

the Commander is back on the Windows gaming machine with Elite Dangerous
available.

Required live acceptance:

- full Windows solution build;
- Eye remains visible and genuinely click-through;
- drag interaction does not leak into Elite;
- Elite foreground/input returns immediately after drag;
- `M` blocks the Elite click and then returns foreground;
- `X` closes ARGUS;
- `D` opens Dev Console correctly;
- Dev Console does not thrash while dragging;
- final Dev Console foreground policy is decided from live behaviour;
- cockpit readability is evaluated before changing Eye brightness, halo,
  backing or glow.

If the handoff candidate fails, debug from the pinned checkpoint.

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