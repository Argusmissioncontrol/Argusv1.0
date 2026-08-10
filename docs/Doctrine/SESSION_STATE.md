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

`797beca - docs: define biological survey evaluation theory`

Latest accepted documentation checkpoints also include:

- `bd44a8c - docs: define commander experience ledger`
- `797beca - docs: define biological survey evaluation theory`

Latest functional code checkpoint at this handover:

`f0ea758 - feat: add retained exobiology freshness presentation`

Immediately preceding important session checkpoints include:

- `fc4891d - docs: reconcile biological survey session handover`
- `a1719c9 - feat: understand live biological survey updates`
- `94b2449 - fix: restore current body identity from startup location`
- `f69abf0 - feat: expose current body biology understanding diagnostics`
- `482f8d0 - feat: preserve authoritative current body identity`
- `580ee62 - fix: align Eye runtime identifier with build platform`

The Eye restore path was also hardened so ordinary restore preserves the
win-x86 / win-x64 / win-arm64 runtime targets required by the solution.

Current validation:

- Core regression suite: 266 / 266;
- Mission Control Windows-targeted cross-build from Linux Codespaces: GREEN;
- full WinUI Eye build/runtime is not available in the Linux Codespace;
- retained exobiology freshness Windows/Eye live acceptance remains pending;
- biological FSS/DSS survey Understanding remains live accepted.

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
- the Fresh / Dormant visual distinction was clearly readable in live use;
- current dormant visual tuning is accepted and does not require adjustment.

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

**PRACTICALLY CONFIRMED / IMPLEMENTATION NOT YET STARTED**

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

Future biological system evaluation should therefore produce silence when the
completed system contains no known biological interest.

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

Future survey cognition must compare incoming evidence with existing Knowledge.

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
- autonomous FSS/DSS communication;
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

Retained exobiology presentation freshness has completed its practical acceptance
gate.

Status:

**IMPLEMENTED / REGRESSION TESTED / CROSS-BUILD VERIFIED / LIVE FIELD ACCEPTED**

The 2026-08-10 Elite field session confirmed:

- remembered unfinished 1 / 3 progress begins Dormant after ARGUS restart;
- Dormant progress remains visible without pretending sampling is active;
- a later valid `ScanOrganic:Sample` restores Fresh presentation and progresses
  correctly to 2 / 3;
- valid `ScanOrganic:Analyse` completes 3 / 3 and clears retained unfinished
  presentation;
- a fresh new-organism `ScanOrganic:Log` establishes a new Fresh 1 / 3 cycle;
- the 10-minute freshness lease expires to Dormant without changing
  authoritative State or Knowledge;
- a later valid sample reactivates Dormant progress to Fresh;
- the accepted Fresh / Dormant visual distinction is readable in live use.

Live destructive death testing remains intentionally deferred because the
Commander was carrying unsold deep-space exobiology data.

The existing death invalidation path remains regression-covered.

Do not manufacture a destructive live scenario merely to satisfy that checkbox.

The separate startup-on-surface body restoration retest also remains pending
because Elite restored the Commander in orbit after the observed crash rather
than restoring the on-foot surface state.

Neither item blocks the next cognitive implementation path.

---

## Current cognitive continuation

The next accepted engineering direction is:

existing biological survey Knowledge
    +
newly established whole-system completion evidence
    ->
system-level biological survey Understanding
    ->
later Judgement significance

Live Elite testing on 2026-08-10 established the required telemetry model:

- `FSSBodySignals` may establish biological body knowledge before the system FSS
  is complete;
- body-level cognition therefore must not depend on `FSSAllBodiesFound`;
- `FSSAllBodiesFound` provides a suitable whole-system evaluation boundary;
- completed systems with no known biological interest must remain valid silent
  outcomes;
- Frontier may re-emit unchanged `SAASignalsFound`;
- Frontier may also duplicate `FSSAllBodiesFound`;
- therefore event novelty is not semantic novelty.

The exact next engineering action is:

1. inspect the current repository paths that own:
   - `FSSBodySignals`;
   - `BiologicalSurveyKnowledge`;
   - `BiologicalSurveyUpdateUnderstanding`;
   - journal observation ingestion;
2. verify whether any current `FSSAllBodiesFound` handling already exists;
3. identify the smallest Core-owned change required to represent semantically
   new whole-system survey completion;
4. add regression coverage before connecting the new understanding to
   autonomous Judgement.

The first implementation slice should stop at Understanding.

Do not add biological speech, autonomous recommendation or model phrasing in
the same slice.

Expected behavioural architecture:

body survey evidence
    ->
persistent biological Knowledge
    ->
body-level Understanding

independently:

semantically new `FSSAllBodiesFound`
    +
existing system survey Knowledge
    ->
system-level biological survey Understanding

later:

system-level biological survey Understanding
    +
current scoped Commander intent
    ->
Judgement
    ->
optional Expression

Semantic novelty must be established before curiosity, clarification,
recommendation or communication can be triggered.

Safety remains higher priority than biological curiosity.

Do not connect raw telemetry directly to Judgement, Expression or the LLM.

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