# ARGUS Current Session State

This document owns the volatile current engineering checkpoint.

Repository evidence and tests outrank this document if development has continued.

For enduring identity and doctrine read `ARGUS.md`.

For whole-system ownership boundaries read `Architecture.md`.

For strategic capability direction read `Roadmap.md`.

For accepted active/deferred engineering work read `TODO.md`.

---

# Repository

Repository root:

`C:\Users\any4t\argus`

Branch:

`feature/argus-core`

Current repository checkpoint:

`1bb5ecd - feat: grade biological survey curiosity`

Immediately preceding checkpoints include:

- `520c03a - docs: reconcile system biological judgement field evidence`
- `0f19383 - feat: connect system biological understanding to judgement`
- `a719a44 - feat: add biological survey significance judgement`
- `9e8eefc - feat: add autonomous attention significance judgement`
- `044fb24 - docs: define biological curiosity judgement scenarios`
- `c6adbca - feat: expose system biological survey understanding diagnostics`

Current validation:

- Core regression suite: **305 / 305**
- full Windows solution build: **GREEN**
- graded biological curiosity implementation committed and pushed
- live sparse biological cognition accepted against real Elite telemetry
- live 3+ biological communication branches remain pending natural or
  controlled runtime acceptance
- local `feature/argus-core` matched `origin/feature/argus-core` at `1bb5ecd`

Repository evidence and tests outrank this document if development continues.

---

# Current Strategic Position

The strategic direction remains:

Understanding / Context
    ->
Judgement
    ->
Expression
    ->
replaceable model / Voice

The important current engineering lesson is:

ARGUS already owns substantial reliable telemetry, State and Knowledge.

The next maturity gains increasingly come from connecting established facts into
Understanding, then allowing Judgement to determine significance, rather than
adding journal-event notifications directly to dialogue.

Brain first.

Model last.

---

# Retained Exobiology Progress Freshness

Status:

**IMPLEMENTED / REGRESSION TESTED / CROSS-BUILD VERIFIED / LIVE FIELD ACCEPTED**

ARGUS now distinguishes authoritative remembered unfinished exobiology progress
from process-local freshness.

Current initial freshness lease:

**10 minutes**

This remains Context / presentation tuning.

It is not Elite Dangerous game truth.

Established semantics:

- remembered unfinished progress after restart begins Dormant;
- fresh `ScanOrganic` evidence makes retained progress Fresh;
- after the lease expires without newer `ScanOrganic` evidence, retained
  progress becomes Dormant;
- Dormant retains the same 1 / 3 or 2 / 3 stage geometry;
- dormant presentation subdues biological-green semantic energy so cyan
  mechanical geometry becomes dominant;
- later fresh `ScanOrganic:Sample` reactivates Fresh presentation while
  preserving valid progression;
- later fresh `ScanOrganic:Log` establishes a new 1 / 3 cycle;
- replayed older evidence cannot rearm the lease;
- completed progress clears retained unfinished presentation;
- timer expiry never mutates Commander State or Knowledge and never proves the
  Genetic Sampler is empty.

Current implementation path:

Core Context
    ->
Mission Control presentation
    ->
Eye wire Dormant flag
    ->
Eye host
    ->
Composition renderer

Automated evidence at the functional checkpoint:

- Core regression suite: 266 / 266;
- Mission Control Windows-targeted cross-build from Linux Codespaces: GREEN.

## Live field acceptance - 2026-08-10

Live Windows / Elite testing confirmed:

- ARGUS startup with remembered unfinished 1 / 3 progress began Dormant;
- Dormant retained progress remained visibly present rather than being cleared;
- a valid later `ScanOrganic:Sample` progressed Dormant 1 / 3 to Fresh 2 / 3;
- a valid later `ScanOrganic:Analyse` completed 3 / 3 normally;
- completion cleared retained unfinished rings without dormant leftovers;
- a fresh new `ScanOrganic:Log` established Fresh 1 / 3;
- more than the 10-minute lease elapsed without newer ScanOrganic evidence;
- authoritative 1 / 3 progress remained unchanged while presentation became
  Dormant;
- the same retained stage geometry remained visible after expiry;
- a later valid `ScanOrganic:Sample` reactivated Dormant 1 / 3 to Fresh 2 / 3;
- the Fresh / Dormant distinction is functionally established;
- later field comparison refined the visual finding:
  - Dormant 1 / 3 remains reasonably readable;
  - Dormant 2 / 3 blends too closely into the Eye's cyan mechanical language;
  - multi-ring dormant readability therefore remains a presentation-tuning
    follow-up rather than a State, Knowledge or freshness-semantics defect.

The live presentation therefore demonstrated the intended rule:

remembered unfinished progress
    !=
current active sampling

and:

Dormant
    !=
sampler empty

## Death acceptance

The existing SECOND CHANCE death invalidation path remains regression-covered.

Live destructive death testing was intentionally deferred because the Commander
was carrying unsold deep-space exobiology data.

Do not manufacture a high-risk live test merely to satisfy a checkbox.

Death remains authoritative invalidation when legitimate evidence occurs.

---

# Current Body Identity / Biology Understanding

ARGUS now preserves stable current-body identity through:

`SystemAddress + BodyID`

when authoritative body-local Commander State establishes it.

Current-body biological Understanding resolves:

authoritative current body identity
    +
BiologicalSurveyKnowledge
    ->
biological facts relevant to the body the Commander is actually at

This does not infer biology and does not make Mission Control authoritative.

Live field validation proved this relationship on real bodies.

## Startup Location defect

A live Odyssey startup while already standing on:

`HIP 63141 BC 1 h`

produced:

- `Location`
- `OnFoot=true`
- `SystemAddress=10494249331`
- `BodyID=52`
- `BodyType=Planet`

but the old reconstruction path ignored body locality because latitude /
longitude were absent.

A later `Embark` event happened to establish the body.

The defect was fixed in:

`94b2449 - fix: restore current body identity from startup location`

Regression coverage proves fresh `Location` + `OnFoot=true` can establish the
current body without requiring latitude / longitude.

Status:

**IMPLEMENTED / REGRESSION TESTED**

Still required:

**post-fix live startup-on-surface acceptance**

Do not call that specific fix live accepted until the fresh startup scenario is
repeated after the fix.

---

# Biological FSS / DSS Survey Bridge

Status:

**IMPLEMENTED / REGRESSION TESTED / LIVE RUNTIME ACCEPTED**

Regression suite at biological survey live acceptance:

**258 / 258**

ARGUS now understands fresh remote biological survey discoveries independently
from the Commander's physical current-body State.

## FSS semantics

Fresh:

`FSSBodySignals`

with a biological entry can establish:

- stable body identity via `SystemAddress + BodyID`;
- biological signal presence/count.

Mental model:

> FSS = THERE IS BIOLOGY ON THAT BODY.

This does not establish genus, species, variant or current physical location.

## DSS semantics

Fresh:

`SAASignalsFound`

can upgrade the same body Knowledge with survey-confirmed genus identities.

Mental model:

> DSS = WHICH BIOLOGICAL GENUS / GENERA ARE THERE.

`SAAScanComplete` remains a separate DSS mapping-action event.

Do not collapse:

DSS action
    !=
surface-signal world facts
    !=
Commander current-body location

## Live acceptance

Live runtime acceptance on 2026-08-09 proved:

- fresh biological FSS discoveries produce immediate survey Understanding;
- no CurrentBodyId is required;
- multiple bodies in one system remain separated by stable body identity;
- distinct signal counts remain attached to the correct body;
- fresh DSS / SAASignalsFound upgrades the same body with confirmed genera;
- remote FSS/DSS events do not falsely establish CurrentBodyId;
- later authoritative body-local evidence allows CurrentBodyBiologyUnderstanding
  to join current State with the already acquired survey Knowledge.

Live examples include:

`Wregoe YZ-J b52-1 2 a`
- SystemAddress `2870784632257`
- BodyID `25`
- FSS biological signals `1`
- DSS confirmed `Bacterium`

`Wregoe NX-E c26-5 1 f`
- FSS biological signals `4`
- DSS confirmed:
  - Bacterium
  - Stratum
  - Tubus
  - Tussock

A wider live FSS pass in `Wregoe NX-E c26-5` also proved multiple independent
biological bodies and signal counts in one system.

The Dev Console diagnostic is development presentation only.

It does not own biological truth.

---

# Genetic Sampler Manual Burn / Discard

A live field experiment established an important observability limitation.

The Commander can manually burn/discard an unfinished Genetic Sampler cartridge
and leave the sampler empty without taking another sample.

During the dedicated burn window:

- no journal event was emitted;
- no meaningful `Status.json` sampler-state field changed;
- known community tooling/research did not reveal a reliable authoritative
  discard/reset signal.

Therefore ARGUS cannot authoritatively know that a manual burn occurred.

Do not invent an empty sampler state from:

- elapsed time;
- key presses alone;
- sampler selection;
- animation assumptions;
- unrelated Status changes.

Existing newer `ScanOrganic:Log` behaviour correctly starts a new 1/3 cycle
rather than incorrectly advancing an old organism to 2/3.

This prevents biological-progress corruption.

## Implemented mitigation

Do NOT clear authoritative sample State/Knowledge on a timer.

ARGUS now uses a presentation/context freshness lease, current initial lease : 10 minutes

remembered sampling progress.

Intended semantics:

fresh unfinished ScanOrganic evidence
    ->
retained ring is visually fresh / green

long inactivity without confirming sampling evidence
    ->
retained ring becomes visually dormant / cyan-biased

authoritative remembered 1/3 or 2/3 remains preserved internally

later valid ScanOrganic:Sample
    ->
Frontier confirms progression
    ->
normal progression resumes immediately

later ScanOrganic:Log
    ->
Frontier establishes a new sample cycle
    ->
new 1/3 begins

Death remains an authoritative invalidation path through SECOND CHANCE.

Timer expiry must never manufacture:

> sampler is empty

Exact timeout and dormant visual treatment require field tuning.

---
# System Biological Survey Evaluation Evidence

Status:

**IMPLEMENTED / REGRESSION TESTED / RUNTIME WIRED / PARTIALLY LIVE ACCEPTED**

Live Elite testing on 2026-08-10 confirmed the telemetry assumptions behind the
accepted System Biological Survey Evaluation theory.

## Partial-system biological evidence

In:

`Wregoe HX-M b51-0`

Frontier emitted:

`12:15:20Z - FSSBodySignals`

for:

`Wregoe HX-M b51-0 7 a`

with:

- `SystemAddress = 671493334457`
- `BodyID = 12`
- Biological signal count = 2

The Commander deliberately stopped the FSS before completing the system.

At that point no `FSSAllBodiesFound` had yet occurred for the system.

This proves:

body-level biological survey knowledge
    can exist
without
whole-system FSS completion

ARGUS must therefore never require `FSSAllBodiesFound` before reasoning about an
already-known biological body.

## Whole-system completion

The same system was later completed.

Frontier emitted:

`12:20:35Z - FSSAllBodiesFound`

with:

- `SystemAddress = 671493334457`
- `Count = 19`

The biological body had therefore been known more than five minutes before
whole-system completion.

This supports:

`FSSAllBodiesFound`
    ->
whole-system evaluation boundary

but NOT:

`FSSAllBodiesFound`
    ->
prerequisite for body-level cognition

A separate no-biology full-system case was also observed in:

`Wregoe WE-K b52-0`

where `FSSAllBodiesFound` reported 10 bodies and no biological body evidence had
been observed.

Current biological system evaluation produces a valid Routine / Observe / silent outcome when the completed system contains no known biological interest.

## Event novelty is not semantic novelty

Live testing also demonstrated that Frontier may re-emit survey information.

Observed examples include:

- identical `SAASignalsFound` knowledge being emitted again for an already-known
  body;
- repeated `FSSAllBodiesFound` for the same already-complete system;
- repeated `SAASignalsFound` during autonomous ship movement where
  `Liftoff` / `Touchdown` carried `PlayerControlled=false`;
- repeated `SAASignalsFound` again while approaching a previously surveyed
  body.

Therefore:

fresh journal event
    !=
newly learned survey meaning

Current survey cognition compares incoming evidence with accepted Knowledge before allowing new Understanding or significance.

Unchanged body signal count, unchanged genus identities or an already-known
system-complete fact must not independently retrigger:

- curiosity;
- recommendation;
- clarification;
- acknowledgement;
- repeated communication.

`PlayerControlled=false` is useful supporting context for autonomous ship
movement.

It must not become a rule that blindly ignores survey evidence.

Semantic novelty remains the authoritative gate.

---

# Broader Survey Knowledge

The completed bridge is specifically biological.

Do not describe broader Elite survey cognition as implemented.

Accepted future World-Knowledge directions include:

- geological body signals;
- other explicit body/surface signal categories;
- human/surface signal evidence where Frontier supplies it;
- ring/mining survey results;
- non-body FSS signals / USS / distress-type signals;
- NavBeacon/system survey evidence;
- body/ring/asteroid survey semantics;
- DSS mapping performance facts such as `ProbesUsed` and `EfficiencyTarget`.

Architectural rule:

Do not stuff unrelated survey truth into `BiologicalSurveyKnowledge`.

Preserve the evidence scope that Frontier actually establishes:

system facts
    !=
body/ring facts
    !=
non-body signal facts
    !=
Commander current location

Warehouse first before implementing new telemetry plumbing.

---

# Biological Glyph Catalogue

The active Composition FIELD GUIDE still has incomplete dedicated genus glyph
coverage.

Accepted dedicated active Composition glyphs currently include:

- Bacterium
- Aleoida
- Cactoida
- Clypeus
- Electricae
- Fonticulua

Dedicated morphology remains outstanding for:

- Concha
- Frutexa
- Fumerola
- Fungoida
- Osseus
- Recepta
- Stratum
- Tubus
- Tussock
- Radicoida

The Commander-supplied Species wiki/category research seed contains organism
images useful as morphology reference.

It remains a research/reference source, not authoritative game truth.

Generic biological fallback remains valid until a dedicated glyph is accepted.

---

# Exobiology Knowledge Still Not Implemented

Do not confuse today's live survey completion with the following research /
future capability:

- environmental occurrence eligibility;
- genus/species prediction from body conditions;
- variant prediction;
- live terrain-search guidance;
- broader expedition/shared Memory;
- survey-value Judgement and body prioritisation;
- DSS efficiency Judgement;
- broad autonomous FSS/DSS commentary beyond the bounded completed-system biological path;
- final LLM/Voice expression.

The certainty ladder remains:

possible
    ->
predicted
    ->
genus survey-confirmed
    ->
species confirmed
    ->
variant confirmed
    ->
sample complete
    ->
sold
    ->
shared history

Environment matching is not presence proof.

---

# Other Known Deferred Issues

Composition Eye click-through remains:

**UNRESOLVED / DEFERRED**

Do not reopen it opportunistically during cognition work.

Broad Voice remains deferred until Understanding/Judgement are sufficiently
deep.

NavRoute research exists but remains unimplemented until a real ARGUS capability
earns it.

Radicoida colony-separation distance remains Unknown unless newer repository
evidence explicitly establishes otherwise.

---

# Exact Immediate Continuation Point

Current functional checkpoint:

`1bb5ecd - feat: grade biological survey curiosity`

Current automated evidence:

- Core regression suite: **305 / 305**
- full Windows solution build: **GREEN**
- feature checkpoint committed and pushed

The completed biological cognition path remains:

accepted biological Knowledge
    +
semantically new system completion
    ->
SystemBiologicalSurveyUnderstanding
    ->
biological richness interpretation
    ->
Core autonomous-attention arbitration
    ->
Judgement
    ->
optional deterministic Expression
    ->
existing development Voice path

## Current graded biological curiosity

Current ARGUS behavioural tuning uses the highest known biological signal count
on any one body.

It does NOT sum unrelated bodies.

Current bands:

no known positive count
    ->
SystemSurveyCompleted
    ->
Routine
    ->
silence

1 - 2 signals on the strongest single body
    ->
SparseBiologicalSignalCount
    ->
Routine
    ->
silence

3 - 5 signals on the strongest single body
    ->
InterestingBiologicalSignalCount
    ->
Noteworthy
    ->
ordinary communication eligible when Commander availability permits

6 - 11 signals on the strongest single body
    ->
StrongBiologicalSignalCount
    ->
Noteworthy
    ->
ordinary communication eligible when Commander availability permits

12+ signals on the strongest single body
    ->
NoteworthyBiologicalSignalCount
    ->
Noteworthy
    ->
ordinary communication eligible when Commander availability permits

These thresholds are ARGUS behavioural tuning.

They are not canonical Elite Dangerous classifications, value boundaries,
rarity claims, theoretical maxima, strategic recommendations or Commander
intent.

## Live graded-curiosity acceptance - 2026-08-10

A later live Windows / Elite field session after `1bb5ecd` confirmed the new
Sparse path through the real runtime seam.

Observed completed-system cases included:

- one known biological body with one biological signal;
- another completed system containing four known biological bodies, each with
  one biological signal.

ARGUS produced:

`Reason=SparseBiologicalSignalCount`

with:

- `Attention=Environment`
- `Significance=Routine`
- `Availability=Available`
- `Outcome=Observe`
- `Behaviour=Observer`
- `Communicate=False`
- `Immediate=False`
- no autonomous Expression
- no Voice request

The four-body case is especially important.

Real field evidence demonstrated:

1 + 1 + 1 + 1 across four different bodies
    !=
one body with four biological signals

ARGUS correctly evaluated the strongest individual body as one signal.

Body scope therefore remained intact through real system-level Understanding
and Judgement.

Approximately twenty ordinary exploration jumps did not naturally produce a
single body in the 3+ bands during this field session.

That is not a failed acceptance.

Do not manufacture a long-distance expedition merely to force the remaining
runtime cases.

Still pending natural or controlled live acceptance:

- 3 - 5 -> Interesting -> Communicate when available
- 6 - 11 -> Strong -> Communicate when available
- 12+ -> Noteworthy high count -> Communicate when available

Those branches remain regression-covered.

## Important current restraint limitation

The current implementation distinguishes semantic richness, but it does not yet
own a general chatter budget, habituation model or durable deferred-curiosity
queue.

Therefore:

`Defer`
    currently means
do not communicate now

It must NOT yet be described as:

guaranteed later delivery

Likewise, if higher-priority autonomous attention wins the same cognitive cycle,
biological curiosity does not currently have a proven queued retry mechanism.

Do not claim that it "waits" unless a future capability actually retains it.

## Exact next engineering action

Before adding another cognition abstraction, inspect the current Flight Manual
and define the smallest accepted biological-curiosity restraint scenarios.

The next review should answer:

1. First interesting biological completion during quiet travel:
   should one concise observation be permitted?

2. Another similar interesting completion shortly afterwards:
   should ARGUS usually remain silent?

3. Later escalation from Interesting to Strong or unusually high:
   does the changed significance re-earn communication?

4. Sparse biology:
   should it remain silently understood by default while future occasional dry
   commentary requires a separately earned conversational condition?

5. Noteworthy biology discovered while Commander availability is Limited:
   is silence-now sufficient, or does a real capability require remembered
   deferred significance?

6. Biological curiosity displaced by Safety or ShipCondition:
   is losing the immediate communication opportunity acceptable, or must the
   meaning be retained for later reconsideration?

Do not introduce persistent Memory merely because these questions exist.

First establish the behavioural scenarios.

Then apply the Gain Test to any proposed retained-state or habituation mechanism.

The objective is:

competent curiosity
    +
restraint
    +
semantic novelty

not:

FSS Narrator 3000

Do not begin broad Voice expansion.

Brain first.

Model last.

---

# Handover Rule

A future Mission Control should not need the previous chat transcript.

This file, `TODO.md`, specialist records and Git history must be sufficient to
determine:

where ARGUS is
    ->
what is proven
    ->
what is only implemented
    ->
what remains deferred
    ->
what happens next
    ->
why