# ARGUS Current Session State

<!-- ARGUS_WRAPUP_2026_08_11_FM030 -->

## Current Engineering Checkpoint — FM-028 through FM-030

Branch:

`feature/biological-curiosity-restraint`

Current biological survey arc status:

- FM-028 is implemented, regression tested, runtime wired, and Mission Control cross-build verified.
  - ARGUS may judge a noteworthy biological body when discovered during FSS rather than waiting for `FSSAllBodiesFound`.
  - Natural Elite live acceptance is still pending.

- FM-029 is regression proven through the FM-028 body-level path with no new production machinery required.
  - 323/323 Core tests passed before FM-030.
  - Existing `BiologicalCuriosityRestraint` correctly suppresses equal/weaker later discoveries, permits stronger escalation, and defers stronger curiosity while Commander availability is Limited.

- FM-030 is implemented and regression tested.
  - New Core-owned `BiologicalSurveyArcResolver` retains only short-lived shared survey context required to relate final system completion to biological discoveries ARGUS actually acknowledged during that same survey.
  - It is not durable Memory, telemetry truth, a speech queue, or Mission Control-owned cognition.
  - The completed survey can distinguish an earlier noteworthy body remaining the biological highlight from a system that ultimately contains multiple noteworthy biological bodies.
  - Same-batch body discovery plus completion does not manufacture a second immediate closing comment.
  - Established Safety attention still wins.
  - Deterministic Expression exists downstream of the semantic meaning.
  - Full Core suite passed at 333 tests.
  - Mission Control Codespaces cross-build passed.
  - Natural Elite live acceptance remains pending.

Immediate continuation:

1. Preserve the FM-030 functional checkpoint and this continuity checkpoint.
2. On the unrestricted Windows/home machine, pull the branch and build the full solution in Visual Studio/Windows.
3. Run natural Elite FSS acceptance covering FM-028 through FM-030 as one survey experience:
   - noteworthy body reaction occurs when the body is discovered;
   - equal/weaker later bodies do not become notification spam;
   - stronger later body may earn renewed curiosity;
   - completion can produce a distinct closing meaning when the final system picture changes the conversational meaning;
   - completion may remain silent when it adds no meaningful conversational value.
4. Record live field evidence before promoting this survey arc as fully live accepted.
5. Keep the Eye experiment parked until Windows/Elite validation is intentionally resumed.


This document owns the volatile current engineering checkpoint.

Repository evidence and tests outrank this document if development has continued.

For enduring identity and doctrine read `ARGUS.md`.

For whole-system ownership boundaries read `Architecture.md`.

For strategic capability direction read `Roadmap.md`.

For accepted active/deferred engineering work read `TODO.md`.

---

# Repository

Repository root:

`argus`

Primary / default branch:

`feature/argus-core`

Current working branch:

`feature/biological-curiosity-restraint`

Current cognition checkpoint:

`e59e86f - feat: judge biological body discoveries during FSS`

Scenario checkpoint immediately before implementation:

`5b2ba6b - docs: define biological survey arc judgement scenarios`

Current remote state at checkpoint:

- `e59e86f` is pushed to
  `origin/feature/biological-curiosity-restraint`;
- `origin/HEAD` remains `origin/feature/argus-core`;
- the separate Floating Eye experiment remains isolated from cognition work.

Current Codespaces validation on 2026-08-11:

- Core regression suite: **320 / 320 GREEN / GIG**;
- `Argus.MissionControl` Windows-targeted cross-build from Linux:
  **GREEN / GIG**;
- `Argus.Core.Tests` build: **GREEN / GIG**;
- full `Argus.slnx` Linux build reaches the Windows App SDK
  `Argus.EyePrototype` XAML compiler and is not an authoritative Eye build;
- the observed EyePrototype XAML compiler failure is an environment limitation,
  not evidence of an FM-028 cognition regression.

Full native Eye / Windows desktop acceptance remains a Windows responsibility.

A separate Floating Eye investigation remains parked on:

`experiment/eye-attached-host-probe`

at:

`b573d90 - docs: park floating eye pending Windows validation`

Pinned Eye recovery tag:

`checkpoint/floating-eye-handoff-2026-08-11`

The annotated recovery tag preserves the earlier WIP checkpoint at:

`ffe1321 - wip: checkpoint floating eye foreground handoff`

Do not merge or reopen the Eye branch merely to continue cognition work.

Repository evidence and tests outrank this document if development continues.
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


# Biological Survey Arc Judgement

Status:

**FM-028 IMPLEMENTED / REGRESSION TESTED / RUNTIME WIRED /
CODESPACES CROSS-BUILD VERIFIED / LIVE ELITE ACCEPTANCE PENDING**

Functional checkpoint:

`e59e86f - feat: judge biological body discoveries during FSS`

Accepted behavioural scenarios:

- FM-028 - timely noteworthy biological body discovery during FSS;
- FM-029 - developing biological survey after earlier curiosity;
- FM-030 - completed biological survey resolves the earlier survey arc.

FM-028 establishes an important temporal cognition rule:

> ARGUS does not need to wait for `FSSAllBodiesFound` before judging
> already-authoritative noteworthy body-level biological Understanding.

The current body-level path is:

    fresh FSSBodySignals
        ->
    BiologicalSurveyKnowledge
        ->
    BiologicalSurveyUpdateUnderstanding
        ->
    BiologicalSurveyUpdateJudgementContextResolver
        ->
    BiologicalCuriosityClassifier
        ->
    AutonomousJudgementContextResolver
        ->
    JudgementEngine
        ->
    BiologicalCuriosityRestraint
        ->
    Expression / development Voice

Mission Control carries established Understanding into Core-owned arbitration.

Mission Control does not:

- classify raw biological significance;
- decide that ARGUS should speak;
- own biological restraint;
- bypass Judgement;
- create a parallel FSS notification system.

`BiologicalCuriosityClassifier` now owns the shared behavioural grading used by
both timely body-level discovery and completed-system biological evaluation.

Current tuning remains:

- 1-2 biological signals -> Sparse / Routine;
- 3-5 -> Interesting / Noteworthy;
- 6-11 -> Strong / Noteworthy;
- 12+ -> highest current curiosity band / Noteworthy.

These are ARGUS behavioural bands.

They are not canonical Elite rarity, value, biological classification or
strategic recommendation.

Current autonomous arbitration is:

    already-established autonomous attention
        ->
    one fresh body-level biological Understanding
        ->
    one fresh completed-system biological Understanding
        ->
    one retained biological-curiosity candidate

Therefore:

- Safety / ShipCondition attention retains precedence;
- timely fresh body-level curiosity may be judged before system completion;
- fresh Understanding outranks older retained curiosity;
- multiple simultaneously eligible fresh body-level biological candidates
  currently fail toward restraint rather than being chosen arbitrarily;
- completed-system biological cognition remains supported;
- existing process-local biological acknowledgement/defer restraint remains the
  behavioural governor after generic Judgement.

Validation at `e59e86f`:

- targeted FM-028 judgement tests: GREEN / GIG;
- existing completed-system biological judgement regressions: GREEN / GIG;
- autonomous arbitration regressions: GREEN / GIG;
- complete Core suite: **320 / 320 GREEN / GIG**;
- Mission Control Windows-targeted Codespaces cross-build: GREEN / GIG.

FM-028 has NOT yet been live accepted in Elite Dangerous after this
implementation.

Do not claim live acceptance until a natural FSS session demonstrates that a
noteworthy body can trigger the intended contemporaneous cognition before
`FSSAllBodiesFound`.

FM-029 and FM-030 remain accepted behavioural requirements.

They are not yet declared implemented merely because some existing restraint
machinery may already satisfy part of their behaviour.

Test the scenarios against the actual body-level path first.

Only add new machinery if a regression test proves a semantic gap.

# Other Known Deferred Issues

## Composition Eye / Floating Eye presentation

Status:

**BRIDGE-FREE EYE PROVEN / FOREGROUND-HANDOFF CANDIDATE PARKED /
WINDOWS + ELITE LIVE ACCEPTANCE PENDING**

The earlier `DesktopChildSiteBridge` investigation remains useful historical
evidence, but its production limitation has been superseded by later live work.

The production Eye was migrated from the bridge / ContentIsland hosting path to:

native Win32 Eye HWND
    ->
Windows.UI.Composition.Desktop.DesktopWindowTarget
    ->
system-Composition-compatible Eye renderer

Live Windows evidence established that this bridge-free production Eye:

- renders normally;
- animates normally;
- plays its accepted boot sequence;
- receives existing semantic visual requests;
- remains transparent;
- is genuinely click-through;
- allows the underlying application's cursor behaviour to win;
- works through the normal ARGUS runtime.

Do not reopen `DirectNativeEyeHost` merely because Floating Eye presentation
still has unfinished interaction work.

The remaining problem moved outward from Eye hit testing into interactive
Commander-facing presentation.

The black Mission Control shell was successfully hidden while retaining the
floating Eye.

Interactive WPF maintenance controls were then proven unsuitable for use over
Elite Dangerous because ARGUS foreground ownership disturbed Elite input.

A pure native Win32 maintenance probe proved that native interaction can avoid
the old post-drag reset-click problem.

A further distinction was established:

- ordinary desktop applications do not receive a click behind the native
  maintenance surface;
- Elite can still consume the same physical mouse input while Elite remains
  foreground.

Therefore this is not ordinary Windows click-through.

A deliberate native activation proof established:

native maintenance interaction takes foreground
    ->
Elite no longer consumes the same physical click

The current prepared candidate therefore uses bounded foreground handoff:

Commander begins ARGUS maintenance interaction
    ->
native ARGUS maintenance HWND temporarily takes foreground
    ->
ARGUS consumes the interaction
    ->
previous foreground window is restored when interaction finishes

Current parked implementation includes:

- native `:: M X D` maintenance controls;
- one floating displacement shared by Eye and native maintenance strip;
- foreground restoration candidate logic;
- Dev Console removed from per-frame drag following;
- Dev Console intended to reposition once after drag completion.

Parked branch:

`experiment/eye-attached-host-probe`

Parked checkpoint:

`b573d90`

Pinned recovery tag:

`checkpoint/floating-eye-handoff-2026-08-11`

Required live acceptance when Windows and Elite are available:

1. full Windows solution build;
2. normal ARGUS startup;
3. verify Eye remains visible and genuinely click-through;
4. drag `::` over Elite;
5. verify Elite does not consume maintenance interaction;
6. verify foreground/input returns immediately after drag;
7. verify `M` blocks the Elite click and returns foreground;
8. verify `X` closes ARGUS;
9. verify `D` opens Dev Console correctly;
10. verify Dev Console does not thrash during drag;
11. decide final Dev Console foreground-return behaviour;
12. test actual cockpit readability before changing Eye brightness, halo or
    backing.

Floating Eye work is intentionally PARKED until that live environment exists.

## Other deferred work

Broad Voice remains deferred until Understanding/Judgement are sufficiently
deep.

NavRoute research exists but remains unimplemented until a concrete ARGUS
capability earns it.

Radicoida colony-separation distance remains Unknown unless newer repository
evidence explicitly establishes otherwise.

---

# Exact Immediate Continuation Point

Current working branch:

`feature/biological-curiosity-restraint`

Current pushed functional checkpoint:

`e59e86f - feat: judge biological body discoveries during FSS`

Current automated validation:

- Core regression suite: **320 / 320 GREEN / GIG**;
- Mission Control Windows-targeted Codespaces cross-build:
  **GREEN / GIG**.

FM-028 is implemented through the real runtime orchestration path but still
requires opportunistic Windows / Elite live acceptance.

Do not reopen telemetry plumbing for FM-029 or FM-030.

Fresh body-level `FSSBodySignals` evidence, body Knowledge, semantic freshness
and `BiologicalSurveyUpdateUnderstanding` already exist.

Exact next engineering action:

1. preserve `e59e86f` as the FM-028 implementation checkpoint;
2. add bounded regression coverage for FM-029 against the new body-level path;
3. verify that existing `BiologicalCuriosityRestraint` already suppresses an
   equal/weaker later body and permits a genuinely stronger later body;
4. change production code only if those FM-029 tests expose a real semantic
   gap;
5. once FM-029 is proven, evaluate FM-030 separately because system completion
   must be interpreted relative to curiosity already acknowledged while the
   survey was developing;
6. treat FM-028 live Elite evidence as required before declaring that scenario
   live accepted, but do not manufacture exceptional exploration solely to
   force it;
7. keep Floating Eye work parked until Windows / Elite presentation validation
   is intentionally resumed.

Important FM-030 boundary:

    new completed-system Knowledge
        !=
    automatically new conversational meaning

Do not allow `FSSAllBodiesFound` to repeat body-level curiosity merely because
the survey later completed.

The separate Commander-request / FM-006 issue remains outside this biological
survey arc slice.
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