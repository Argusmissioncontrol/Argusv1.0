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

**IMPLEMENTED / REGRESSION TESTED / CROSS-BUILD VERIFIED**

Windows Eye live acceptance:

**PENDING**

ARGUS now distinguishes authoritative remembered unfinished exobiology progress
from process-local freshness.

Current initial freshness lease:

**10 minutes**

This is Context/presentation tuning, not Elite Dangerous game truth.

Established semantics:

- remembered unfinished progress after restart begins Dormant;
- fresh `ScanOrganic` evidence makes retained progress Fresh;
- after the lease expires without newer `ScanOrganic` evidence, retained progress
  becomes Dormant;
- Dormant retains the same 1 / 3 or 2 / 3 geometry;
- dormant presentation reduces biological-green semantic energy so the Eye's
  cyan mechanical geometry becomes dominant;
- later fresh `ScanOrganic:Sample` reactivates Fresh presentation and preserves
  valid progression;
- later fresh `ScanOrganic:Log` establishes a new 1 / 3 cycle;
- replayed older evidence cannot rearm the lease;
- death / completed progress still clear unfinished progress authoritatively;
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

Current automated evidence:

- Core: 266 / 266;
- Mission Control cross-build: GREEN.

Still required on Windows:

- full solution build;
- Eye runtime/visual acceptance;
- fresh 1 / 3;
- fresh 2 / 3;
- lease expiry -> dormant retained geometry;
- dormant -> fresh reactivation;
- restart -> dormant retained progress;
- death -> authoritative clear;
- visual tuning if dormant opacity is too strong or too weak.

Do not begin another implementation path until this acceptance gate is closed.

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

The retained exobiology presentation freshness feature has now completed every
engineering gate available in Linux Codespaces.

Current functional checkpoint:

`f0ea758 - feat: add retained exobiology freshness presentation`

Current automated evidence:

- Core regression suite: 266 / 266;
- Mission Control Windows-targeted cross-build from Linux Codespaces: GREEN;
- repository feature checkpoint committed and pushed.

Do NOT begin another implementation path yet.

The remaining work is a bounded Windows / Elite acceptance gate.

On the next home-machine session:

1. synchronize `feature/argus-core`;
2. build the full Windows solution;
3. run the Core regression suite and expect 266 / 266;
4. launch ARGUS / Composition Eye;
5. complete the retained-progress live acceptance scenarios below.

Required acceptance:

## Fresh 1 / 3

Create a fresh `ScanOrganic:Log`.

Expected:

- authoritative progress is 1 / 3;
- outer retained process ring is visible;
- retained presentation is Fresh;
- biological-green semantic energy is normal.

## Fresh 2 / 3

Create a valid later `ScanOrganic:Sample`.

Expected:

- authoritative progress is 2 / 3;
- outer + middle retained process rings are visible;
- retained presentation remains Fresh;
- freshness lease restarts from the new evidence.

## Completion 3 / 3

Complete the sampling cycle with a valid `ScanOrganic:Analyse`.

Expected:

- authoritative progress completes normally;
- retained unfinished process rings clear;
- completion / biological resolution behaviour remains intact;
- freshness Context resets because no unfinished retained progress remains;
- no dormant retained geometry survives a completed cycle.

## Lease expiry

Allow more than the current 10-minute freshness lease to pass without newer
`ScanOrganic` evidence.

Expected:

- authoritative 1 / 3 or 2 / 3 remains unchanged;
- retained stage geometry remains visible;
- biological-green semantic energy becomes subdued;
- cyan mechanical geometry becomes visually dominant;
- ARGUS does not claim the Genetic Sampler is empty.

The 10-minute duration is Context/presentation tuning.

It is not Elite Dangerous game truth.

## Dormant reactivation

After retained progress becomes Dormant, create a valid fresh
`ScanOrganic:Sample`.

Expected:

- authoritative progression remains valid;
- freshness immediately returns;
- normal biological-green retained presentation returns.

## New cycle

With older remembered unfinished progress present, create a fresh
`ScanOrganic:Log` for a new organism.

Expected:

- Frontier semantics establish a new 1 / 3 cycle;
- Fresh presentation returns;
- older 2 / 3 progress is not incorrectly continued.

## Restart

Restart ARGUS while unfinished progress remains remembered.

Expected:

- authoritative unfinished progress survives;
- retained presentation begins Dormant because no process-local ScanOrganic has
  freshly reconfirmed the physical sampling process.

## Death

Exercise the existing SECOND CHANCE invalidation path while unfinished progress
exists.

Expected:

- authoritative unfinished progress clears;
- retained presentation clears;
- freshness Context does not preserve invalidated progress.

## Visual tuning

Current dormant renderer opacity values are initial engineering values only.

If the dormant state is:

- too green;
- too faint;
- visually indistinguishable from no retained progress;

adjust presentation values only.

Do not change State, Knowledge or freshness semantics merely to improve the
appearance.

After successful Windows/live acceptance:

- mark retained exobiology freshness LIVE ACCEPTED;
- update `SESSION_STATE.md`;
- mark the corresponding TODO item complete;
- update `ARGUS_DESIGN.md` only if the dormant visual language is accepted as
  stable presentation doctrine;
- commit and push the acceptance reconciliation;
- only then begin the next engineering path.

After this feature is fully accepted, return to the strategic cognitive arc:

established survey Understanding
    ->
Judgement significance / silence / recommendation
    ->
Expression
    ->
eventual model phrasing and Voice

Do not connect raw telemetry directly to the LLM.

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