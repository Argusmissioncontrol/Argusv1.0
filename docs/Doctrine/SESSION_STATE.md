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

`0f19383 - feat: connect system biological understanding to judgement`

Immediately preceding cognition checkpoints include:

- `a719a44 - feat: add biological survey significance judgement`
- `9e8eefc - feat: add autonomous attention significance judgement`
- `044fb24 - docs: define biological curiosity judgement scenarios`
- `c6adbca - feat: expose system biological survey understanding diagnostics`
- `e734285 - feat: recover system survey knowledge at startup`
- `526d81f - feat: add system biological survey understanding`
- `ae90c43 - feat: add system survey completion knowledge`
- `57b8fc5 - fix: suppress duplicate biological survey understanding`

Current validation:

- Core regression suite: **293 / 293**
- full Windows solution build: **GREEN**
- completed-system biological Understanding -> significance -> arbitration ->
  Judgement -> deterministic Expression is runtime connected
- live acceptance has confirmed the deliberate-silence branches
- live 12+ biological-signal communication acceptance remains pending
- local `feature/argus-core` matched `origin/feature/argus-core` at `0f19383`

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

`0f19383 - feat: connect system biological understanding to judgement`

Current automated evidence:

- Core regression suite: **293 / 293**
- full Windows solution build: **GREEN**
- repository feature checkpoint committed and pushed

The completed bounded cognition path is now:

body survey evidence
    ->
BiologicalSurveyKnowledge
    ->
body-level Understanding

independently:

semantically new `FSSAllBodiesFound`
    +
SystemSurveyKnowledge
    +
accepted BiologicalSurveyKnowledge
    ->
SystemBiologicalSurveyUnderstanding
    ->
biological significance
    ->
Core autonomous-attention arbitration
    ->
Judgement
    ->
optional deterministic Expression
    ->
existing development Voice path

Mission Control orchestrates this path.

It does not own biological truth or Judgement.

## Current significance proof

The currently implemented biological-richness rule is deliberately small:

single-body biological signal count below 12
    ->
Routine

single-body biological signal count 12 or above
    ->
Noteworthy

The value `12` is ARGUS behavioural tuning.

It is not canonical Elite Dangerous game truth, a claimed biological maximum,
a value estimate, a strategic recommendation or proof of Commander intent.

The current binary split proved the architecture.

It is not intended to be the final richness / curiosity model.

## Live field acceptance - 2026-08-10

Live Windows / Elite testing after `0f19383` confirmed:

- two independent completed systems with no known biological bodies produced:
  - `Attention=Environment`
  - `Reason=SystemSurveyCompleted`
  - `Significance=Routine`
  - `Outcome=Observe`
  - `Behaviour=Observer`
  - `Communicate=False`
  - no `EXPR`
  - no `VOICE`
- Commander availability was Available during those tests, proving the silence
  came from Judgement rather than workload suppression
- body-level biological Understanding still occurred before whole-system
  completion
- a completed biological system containing known bodies with biological signal
  counts of 6 and 4 produced system-level Understanding, then:
  - `Reason=SystemSurveyCompleted`
  - `Significance=Routine`
  - `Outcome=Observe`
  - `Communicate=False`
  - no `EXPR`
  - no `VOICE`
- this proves that known biological presence does not automatically become
  autonomous narration
- in previously resolved `Wregoe KC-F c26-4`, Frontier emitted
  `FSSDiscoveryScan` with `Progress=1.000000` and `BodyCount=16` but no fresh
  `FSSAllBodiesFound`
- ARGUS produced no new system-completion Understanding or autonomous reaction
  in that case
- this supports the evidence law that related data is not interchangeable data:
  `FSSDiscoveryScan Progress=1` is not silently promoted into the specific
  completion evidence owned by `FSSAllBodiesFound`

The live 12+ branch remains:

**IMPLEMENTED / REGRESSION TESTED / LIVE RUNTIME ACCEPTANCE PENDING**

Do not send the Commander thousands of light-years merely to satisfy that
checkbox.

A natural 12+ encounter or a later controlled acceptance method may close it.

## Presentation field notes

Retained-progress freshness remains functionally accepted.

Later live comparison refined presentation tuning:

- Dormant 1 / 3 reads adequately
- Dormant 2 / 3 loses too much distinction against cyan mechanical structure
- tune presentation only; do not alter retained progress or freshness semantics
- the current Stratum FIELD GUIDE treatment also needs visual tuning before it
  should be regarded as final accepted morphology

The separate startup-on-surface body restoration retest remains pending.

Canopy-breach autonomous cognition remains regression protected.

A convenient safe live canopy-breach acceptance may be performed later if a
safe enough in-game test method is confirmed.

Neither item blocks current cognition work.

## Exact next engineering action

The next Priority 0 cognition task is to deepen biological curiosity without
turning ARGUS into a survey narrator.

The current binary `Routine / Noteworthy` model should be treated as the
architectural proof.

Next determine the smallest earned model that can distinguish richer degrees of
biological interest while preserving:

- semantic novelty
- safety precedence
- Commander availability
- silence
- biological richness as distinct from strategic relevance
- Commander intent as distinct from biological richness
- no recommendation from signal count alone

Field experience already shows why this matters:

a body with six biological signals can be interesting enough for a competent
crew member to notice,

while:

biology exists
    !=
ARGUS must speak

and:

low biological signal count
    !=
worthless body

The next implementation should begin with accepted behavioural scenarios and
Core regression tests.

Do not begin broad Voice expansion.

Do not route raw telemetry directly to Expression or a model.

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