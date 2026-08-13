# ARGUS Current Session State

---

## Document Purpose

This document records one current engineering reality.

It is deliberately volatile.

It should tell a new Mission Control:

- where the repository is;
- what has actually been implemented;
- what has been verified;
- what remains unfinished;
- what the exact immediate continuation point is.

Do not append another current state beneath this one.

Rewrite this document whenever the checkpoint materially changes.

Historical implementation detail belongs in Git history, specialist records,
research archives and the Roadmap.

---

# Recovery Note â€” 2026-08-13

This Session State was forcefully reconciled after two consecutive development
sessions ended without a clean continuity handover.

Recovery evidence included:

- the current repository source;
- Git history;
- the current regression suite;
- a native Windows solution build;
- the most recent SESSION_STATE and TODO;
- specialist continuity documents;
- the parked Floating Eye branch;
- surviving directional conversation evidence;
- Commander confirmation of the latest live field acceptance.

Repository evidence and tests were treated as implementation truth.

Documents and surviving conversation were used to recover intent, accepted
follow-up work and live-validation context where they did not conflict with the
repository.

Truth outranks fluency.

Unknown outranks invention.

---

# Current Repository Checkpoint

Working branch:

`feature/biological-curiosity-restraint`

Current pushed FSS implementation checkpoint:

`b83494c - feat: understand FSS signal families`

Previous live-accepted DSS continuity checkpoint:

`4021417 - docs: accept DSS efficiency cognition live`

DSS FM-033 / FM-034 / FM-035 remain implemented, regression tested, runtime
wired and live accepted.

The current new capability is FM-036 broad non-body FSS signal Understanding.

Implemented path:

fresh `FSSSignalDiscovered`
    ->
generic journal Observation
    ->
Core-owned `FssSignalResolver`
    ->
`FssSignalUnderstanding`
    ->
Mission Control developer diagnostics

ARGUS can now deterministically classify currently evidenced FSS signal families
into broad semantic domains:

- Infrastructure;
- ActivitySite;
- TransientUss;
- Phenomenon;
- Unknown.

Currently represented signal kinds include:

- Fleet Carrier;
- Station;
- Outpost;
- Installation;
- Megaship;
- Nav Beacon;
- Resource Extraction Site;
- Conflict Zone;
- Distress Call;
- Degraded Emissions;
- Encoded Emissions;
- High Grade Emissions;
- Weapons Fire;
- Convoy Dispersal;
- Ceremonial Comms;
- Power Wreckage;
- Power Convoy;
- Power Weapons Fire;
- Power Convoy Distress;
- Nonhuman Signal;
- Notable Stellar Phenomenon;
- Unknown.

The resolver preserves raw Frontier identity alongside ARGUS classification.

For USS evidence it may preserve available raw facts such as:

- `USSType`;
- localized USS name;
- `ThreatLevel`;
- `TimeRemaining`;
- spawning faction/state;
- Power metadata.

Those fields remain evidence.

ARGUS does not yet reinterpret numeric ThreatLevel into its own danger model.

ARGUS does not yet assign a unit or behavioural expiry policy to TimeRemaining
inside this capability.

One important historical-journal finding is protected explicitly:

Encoded Emissions and High Grade Emissions may share the same raw
`SignalName="$USS_HighGradeEmissions;"`.

ARGUS therefore uses the evidenced `USSType` distinction rather than assuming
the shared SignalName establishes the exact USS kind.

Unknown Frontier signal or USS identities remain Unknown while their raw
evidence is preserved.

FM-036 currently owns Understanding only.

It does NOT yet establish:

- autonomous FSS significance;
- recommendation;
- visit intent;
- Commander objective;
- danger severity;
- material payout;
- rarity;
- persistent FSS World Knowledge;
- autonomous FSS speech.

Mission Control remains diagnostic/orchestration machinery.

It does not own FSS classification.

The current source therefore preserves:

recognition
    !=
significance
    !=
recommendation
    !=
communication

The Floating Eye experiment remains parked.

During this session the Commander explicitly chose to deepen broad FSS Explorer
cognition before reopening the parked Eye.

That reorder is intentional project direction, not an accidental omission.

---
# Current Verification

<!-- FSS_SIGNAL_UNDERSTANDING_FOUNDATION_2026_08_13 -->

## FSS Signal Understanding Foundation - 2026-08-13

Implementation checkpoint:

`b83494c - feat: understand FSS signal families`

Verification before commit:

- targeted `FssSignalResolverTests`: **29 GREEN / GIG**;
- complete Core regression suite: **489 GREEN / GIG**;
- complete ARGUS solution build: **GREEN / GIG**;
- `git diff --check`: **GREEN / GIG**.

Runtime wiring is present.

Mission Control now supplies fresh Observations to the Core-owned FSS resolver
and exposes resulting Understanding in the Dev Console.

The current runtime path deliberately stops before autonomous Judgement.

No FSS-specific autonomous speech was added.

No FSS signal family has yet been claimed as live-runtime accepted through this
new FM-036 production path.

That distinction is deliberate:

build/regression proof
    !=
live Elite runtime acceptance

`CORTEX_PROGRESS` should therefore not gain a new FSS competency until operational
reality validates the implemented path.

### Historical Commander journal mine

A substantial and continuously growing local archive of the Commander's real
Elite Dangerous journals exists on the development PC.

The exact journal-file count is deliberately not project truth.

Normal gameplay continually creates additional journals.

This archive is now an enduring first-stop evidence source whenever ARGUS needs
to establish questions such as:

- does Elite emit event X?
- which fields has event X actually carried?
- which raw identifiers correspond to a localized signal?
- what event sequences have occurred around a discovery?
- has the Commander previously encountered a useful edge case?
- can real Frontier evidence supply a regression fixture?

The journal mine is especially valuable for FSS because populated systems
produce large numbers of repeated signal occurrences.

Important interpretation discovered during this session:

large FSS occurrence count
    !=
large semantic taxonomy

Many historical events are repeated instances of the same relatively small set
of signal families:

stations, carriers, installations, Nav Beacons, RES sites, USS families and
similar populated-system objects.

The value of the mine is therefore:

coverage
    +
repetition
    +
real field shapes
    +
edge cases

not the raw count of FSS events.

Historical evidence currently includes examples of:

- routine infrastructure;
- activity sites;
- Distress Calls;
- Degraded Emissions;
- Encoded Emissions;
- High Grade Emissions;
- Weapons Fire;
- convoy-related USS;
- Power-related USS;
- Nonhuman Signal Sources;
- Codex / Notable stellar phenomena.

Notable stellar phenomena are sufficiently uncommon that live acceptance should
not require the Commander to hunt for another one.

The Commander is currently in deep space, where populated-system FSS/USS traffic
is naturally sparse.

Do not redirect the expedition merely to manufacture live FSS acceptance.

Common FSS families can be validated opportunistically when the Commander
eventually returns toward civilization to sell exploration / exobiology data.

Historical journal evidence proves what Elite actually emitted during those
recorded sessions.

It does not prove exhaustiveness, current State or eternal schema stability.

Unknown remains valid.

DSS implementation checkpoint:

`a88da74 - feat: understand DSS mapping efficiency patterns`

Pre-live regression verification:

**460 / 460 Core tests GREEN / GIG**

Mission Control Debug build:

**GREEN / GIG**

`git diff --check`:

**GREEN / GIG**

## Live Elite Dangerous acceptance - 2026-08-13

FM-033 / FM-034 / FM-035 were exercised through the real journal, runtime
cognition, autonomous Judgement, deterministic development Expression and Voice
path.

Observed sequence:

first efficient mapping:
    ->
exact-target `2 / 2`
    ->
Margin `0`
    ->
Result `Achieved`
    ->
Meaning `Routine`
    ->
Consecutive `1`
    ->
silent

second efficient mapping:
    ->
exact-target `2 / 2`
    ->
Margin `0`
    ->
Result `Achieved`
    ->
Meaning `Routine`
    ->
Consecutive `2`
    ->
silent

third consecutive efficient mapping:
    ->
Meaning `StreakEstablished`
    ->
Consecutive `3`
    ->
`DssEfficiencyStreakEstablished`
    ->
Noteworthy
    ->
Communicate
    ->
development Voice spoken

fourth consecutive efficient mapping:
    ->
exact-target `4 / 4`
    ->
Margin `0`
    ->
Result `Achieved`
    ->
Meaning `Routine`
    ->
Consecutive `4`
    ->
silent

next applicable mapping:
    ->
`5 / 4`
    ->
Margin `-1`
    ->
Result `Missed`
    ->
Meaning `StreakBroken`
    ->
PreviousStreak `4`
    ->
Consecutive `0`
    ->
`DssEfficiencyStreakBroken`
    ->
Noteworthy
    ->
Communicate
    ->
development Voice spoken

The development Expression observed for establishment was:

`Three for three. You're on a roll.`

The development Expression observed for the break was:

`Ah, there it is. The streak was getting dangerous.`

Those strings remain downstream Expression.

They are not Core game truth.

An unrelated surface detour between the third and fourth DSS mappings included
landing / First Footfall activity.

The process-local DSS streak remained intact and the next applicable mapping
continued at Consecutive `4`.

This supports the intended capability-specific Context boundary.

The non-positive-target `NotApplicable` branch was not separately exercised
during this live sequence.

Safety-precedence behaviour remains regression protected rather than deliberately
provoked during this DSS field acceptance.

No contrary live evidence was observed.

---
# Recovered Post-c3529ed Chronology

The previous top-level Session State stopped at:

`c3529ed - feat: wire DSS biological opportunity into runtime`

Git proves four later commits reached the current branch.

## `369b154`

`docs: reconcile exobiology opportunity live acceptance`

Reconciled:

- FM-031 DSS biological-opportunity live acceptance;
- FM-032 exact species/value live acceptance;
- Planet A / Planet B field evidence;
- accepted DSS-efficiency separation.

## `800d834`

`feat: distinguish dormant biological progress visually`

Changed the active Composition Eye so remembered dormant biological progress no
longer visually masquerades as fresh sampling.

Current behaviour:

- fresh sampling uses the active biological process rings;
- dormant retained progress turns the active rings off;
- dedicated quiet retained-memory lanes carry the remembered 1 / 3 or 2 / 3
  stage;
- later fresh `ScanOrganic` evidence restores active sampling presentation.

Commander live confirmation:

**IMPLEMENTED / LIVE ACCEPTED**

The earlier Dormant 2 / 3 readability defect is closed.

## `ccd6e74`

`fix: prevent legacy briefing flash at startup`

Mission Control startup presentation was corrected so the legacy briefing
surface does not briefly flash during current startup presentation.

Status:

**IMPLEMENTED**

The current full Windows solution builds successfully with this fix present.

No separate later live-acceptance claim is manufactured here.

## `5a4614c`

`feat: complete biological field guide glyph catalogue`

Completed the dedicated active Composition FIELD GUIDE genus catalogue.

Current dedicated biological vocabulary includes:

- Aleoida;
- Bacterium;
- Cactoida;
- Clypeus;
- Concha;
- Electricae;
- Fonticulua;
- Frutexa;
- Fumerola;
- Fungoida;
- Osseus;
- Recepta;
- Stratum;
- Tubus;
- Tussock;
- Radicoida.

Unknown / unrecognised biological identity retains a generic biological fallback.

Stratum therefore no longer depends on the previous generic upright morphology.

Status:

**IMPLEMENTED / CURRENT HEAD / FULL SOLUTION GIG**

---

# Current Cognitive Position

ARGUS now has a live cognitive path spanning:

Elite journal / Status.json
    ->
Perception / Observation
    ->
authoritative State + persistent / world Knowledge
    ->
Context / Understanding
    ->
Core-owned autonomous attention
    ->
Judgement
    ->
deterministic Expression where currently implemented
    ->
Presentation / development Voice

Mission Control remains orchestration and diagnostics.

It does not own:

- game truth;
- biological significance;
- Commander intent;
- autonomous Judgement;
- communication policy.

The active development emphasis remains:

Understand first.

Judge second.

Express third.

---

# Biological Survey Arc â€” FM-028 through FM-030

Status:

**IMPLEMENTED / REGRESSION TESTED / RUNTIME WIRED / LIVE ELITE ACCEPTED**

ARGUS has live-proven temporal biological-survey cognition rather than a simple
FSS completion notifier.

## FM-028 â€” Timely noteworthy body discovery

A fresh noteworthy body-level `FSSBodySignals` result may reach autonomous
Judgement before `FSSAllBodiesFound`.

Live field evidence:

- one five-signal body produced fresh body-level Understanding;
- current curiosity grading resolved it as
  `InterestingBiologicalSignalCount / Noteworthy`;
- ARGUS communicated while the system survey was still in progress.

This proves that already-authoritative body meaning does not need to wait for
whole-system completion.

## FM-029 â€” Developing survey restraint

A later separate five-signal body produced valid new Understanding but resolved
to:

`Observe / Communicate=False`

ARGUS retained the world fact without becoming a body-by-body narration feed.

The existing FM-029 behaviour is live accepted.

A later field refinement remains accepted but unimplemented:

a second distinct same-band noteworthy body may itself establish survey momentum
once.

That future refinement must not create commentary for every later equivalent
body.

## FM-030 â€” Survey-arc closure

When the system later completed, ARGUS resolved a distinct whole-survey meaning:

`BiologicalSurveyMultipleNoteworthyBodies`

That closing meaning could communicate without simply replaying the first
noteworthy-body observation.

Important law:

event novelty
    !=
semantic novelty

Repeated Frontier survey events do not automatically recreate curiosity or
communication when accepted Knowledge has not materially changed.

---

# Biological Curiosity and Restraint

Current bounded biological curiosity includes:

- body-scope preservation;
- no summing unrelated bodies into one fictional richness value;
- Sparse / Interesting / Strong / highest-current curiosity bands;
- Routine / Noteworthy significance;
- Commander availability;
- Safety / ShipCondition precedence;
- process-local acknowledgement restraint;
- one strongest unacknowledged deferred biological-curiosity candidate;
- later reconsideration when Commander availability permits;
- silence for already-acknowledged equal or weaker curiosity;
- escalation when genuinely stronger meaning appears.

Current behavioural tuning:

1 - 2 signals
    ->
Sparse / Routine

3 - 5
    ->
Interesting / Noteworthy

6 - 11
    ->
Strong / Noteworthy

12+
    ->
highest current curiosity band / Noteworthy

These are ARGUS behavioural bands.

They are not Frontier rarity, monetary value, strategic priority, Commander
intent or a claimed theoretical maximum.

---

# Startup Current-Body Restoration

Status:

**IMPLEMENTED / REGRESSION TESTED / LIVE ACCEPTED**

Checkpoint:

`94b2449 - fix: restore current body identity from startup location`

Live field evidence established that a fresh startup `Location` containing:

- `OnFoot=true`;
- `SystemAddress`;
- `BodyID`;
- body identity;

can establish the current body without requiring:

- latitude / longitude;
- later `Embark`;
- SRV entry;
- another body-local transition.

The accepted live body was:

`Wregoe LY-H c26-0 4 c`

`SystemAddress=84256101090`

`BodyID=28`

Historical journal reconstruction may establish the same body before fresh login
evidence arrives.

Duplicate diagnostics are therefore not required when the fresh event merely
confirms already-established truth.

---

# Biological FSS / DSS Evidence Scope

The existing live-proven survey bridge remains:

fresh `FSSBodySignals`
    ->
body biological signal evidence
    keyed by `SystemAddress + BodyID`

fresh `SAASignalsFound`
    ->
survey-confirmed genus Knowledge
    for that same body identity

Neither remote survey event automatically establishes:

`CommanderState.CurrentBodyId`

Remote world Knowledge and the Commander's physical current-body State remain
separate responsibilities.

Current-body biological Understanding may later join:

authoritative body-local Commander State
    +
already-established BiologicalSurveyKnowledge

The Dev Console may display this relationship for development diagnostics.

It does not own the truth.

`SAAScanComplete` is a separate DSS mapping-action event.

Do not collapse:

DSS mapping action
    !=
DSS biological world facts
    !=
Commander current-body location

This distinction is the immediate architectural boundary for the next
probe-efficiency capability.

---
# Exobiological Opportunity Intelligence â€” FM-031 / FM-032

Status:

**IMPLEMENTED / REGRESSION TESTED / RUNTIME WIRED / LIVE ELITE ACCEPTED**

ARGUS now supports a progressive certainty model instead of collapsing survey
prediction and specimen truth.

Accepted certainty ladder:

FSS / environmental body facts
    ->
possible biological candidates and value opportunity

DSS `SAASignalsFound`
    ->
confirmed genera and narrowed candidate / value space

fresh first `ScanOrganic`
    ->
exact species and exact catalogue base value

completed sample
    ->
completed unsold holding

`SellOrganicData`
    ->
Frontier transaction truth

Environment matching never proves organism presence.

DSS genus confirmation never automatically proves exact species.

Catalogue estimates never become sale transaction truth.

---

# Specialist Occurrence Knowledge

ARGUS owns provenance-backed specialist exobiology occurrence Knowledge behind
Core boundaries.

Current occurrence coverage remains intentionally partial.

Important consequence:

a represented rule mismatch may mean:

> ARGUS does not have a supported candidate path.

It does not automatically mean:

> This organism is impossible here.

Likewise, complete species representation for a genus does not automatically
mean ARGUS has complete occurrence-rule coverage for that genus.

When occurrence coverage cannot safely bound the whole body, the correct result
remains:

`Unbounded`

Do not manufacture a finite value range merely because a more fluent answer
would be attractive.

---

# Planet A â€” Manual Opportunity Control

Body:

`Wregoe LY-H c26-0 4 c`

Authoritative environmental evidence included:

- Rocky body;
- thin ammonia atmosphere;
- `SurfaceTemperature=166.831711 K`;
- approximately 0.13 g;
- no volcanism;
- five biological signals.

DSS confirmed:

- Bacterium;
- Fungoida;
- Osseus;
- Stratum;
- Tussock.

Post-DSS bounded prediction:

- Bacterium -> Alcyoneum;
- Fungoida -> Setisis;
- Osseus -> Spiralis;
- Stratum -> Paleas or Laminamus;
- Tussock -> Catena, Cultro or Divisa.

Fresh surface `ScanOrganic` evidence subsequently established:

- Bacterium Alcyoneum;
- Fungoida Setisis;
- Osseus Spiralis;
- Stratum Paleas;
- Tussock Cultro.

Post-DSS predicted completed catalogue base range:

`8,861,900 - 10,288,200 Cr`

Resolved exact completed catalogue base:

`8,861,900 Cr`

This proved that specialist environmental knowledge can safely narrow a
candidate space without pretending prediction is confirmation.

---

# Planet B â€” Live FM-031 / FM-032 Acceptance

Untouched live validation body:

`Wregoe LY-H c26-0 4 d`

`SystemAddress=84256101090`

`BodyID=30`

Frontier DSS confirmed genera:

- Bacterium;
- Fungoida;
- Osseus;
- Tubus;
- Tussock.

FM-031 produced:

- Bacterium -> Alcyoneum Eligible;
- Fungoida -> Setisis Eligible;
- Osseus -> Spiralis Eligible;
- Tubus -> Unknown;
- Tussock -> Cultro Eligible.

Whole-body value remained correctly:

`Unbounded`

No fictional `KnowledgeConflict` was created merely because Tubus was outside
the currently represented specialist occurrence coverage.

Fresh surface `ScanOrganic` then established exact specimen truth.

Confirmed:

`Tubus Rosarium`

Catalogue base value:

`2,637,500 Cr`

This proved:

predictive Unknown
    ->
authoritative exact confirmation

Fresh `ScanOrganic` also confirmed:

`Tussock Cultro`

Catalogue base value:

`1,766,600 Cr`

This proved:

represented prediction
    ->
authoritative exact confirmation

Commander confirmation during recovery establishes that this DSS-to-surface
species/value path was the latest completed live exobiology field test.

---

# Exact Species Value Judgement

Fresh exact species confirmation may establish exact catalogue base value.

Current cognition distinguishes:

- exact routine value that remains silent before autonomous Judgement;
- noteworthy / high exact value that may earn autonomous attention;
- already-established Safety / ShipCondition attention, which retains
  precedence.

Exact monetary meaning therefore does not automatically create speech.

Value Understanding and Judgement remain separate responsibilities.

---

# Retained Exobiology Freshness

Status:

**IMPLEMENTED / REGRESSION TESTED / LIVE ACCEPTED**

ARGUS distinguishes:

authoritative remembered unfinished sample progress
    !=
proof of current BiologicalSampling Activity
    !=
fresh process-local sampling evidence

Historical unfinished progress may remain known while current Activity is Idle.

Current initial freshness lease:

**10 minutes**

This lease is ARGUS Context / presentation tuning.

It is not Elite Dangerous game truth.

The current runtime uses a ten-minute retained-progress freshness lease.

Fresh `ScanOrganic` evidence establishes process-local freshness.

Elapsed time may make the retained process presentation Dormant.

Elapsed time does not erase or rewrite authoritative sample progress.

Current accepted Composition presentation:

Fresh
    ->
active biological process rings

Dormant
    ->
active biological rings off
    +
quiet retained biological memory lanes

Later fresh sampling evidence restores active presentation.

Dormant 2 / 3 readability was explicitly live accepted after `800d834`.

---

# Genetic Sampler Manual Burn / Discard Observability

A live field experiment established an important observability limitation.

The Commander can manually burn / discard an unfinished Genetic Sampler
cartridge and leave the sampler empty without taking another sample.

During the dedicated live burn window:

- no journal event was emitted;
- no meaningful `Status.json` sampler-state field changed;
- investigated mature community tooling / research did not reveal a reliable
  authoritative discard/reset signal.

ARGUS therefore cannot authoritatively know that a manual burn occurred.

Do not invent an empty sampler state from:

- elapsed time;
- key presses alone;
- Genetic Sampler selection;
- animation assumptions;
- unrelated Status changes.

Current conservative behaviour remains:

authoritative unfinished progress
    ->
remains remembered

elapsed time without fresh `ScanOrganic`
    ->
presentation / Context becomes Dormant

later fresh `ScanOrganic:Sample`
    ->
Frontier confirms progression
    ->
normal progression resumes

later fresh `ScanOrganic:Log`
    ->
Frontier establishes a new sample cycle
    ->
new 1 / 3 begins

Timer expiry must never manufacture:

> the sampler is empty

`SECOND CHANCE` remains an authoritative invalidation boundary when legitimate
Commander death evidence occurs.

Current regression coverage proves Commander-held volatile exobiology is cleared
across that death boundary while world biological survey Knowledge survives.

A deliberately destructive live death test was previously deferred while the
Commander carried unsold deep-space exobiology data.

Do not create high-risk live validation merely to satisfy a checkbox.

---
# FIELD GUIDE Presentation

Status:

**DEDICATED GENUS CATALOGUE COMPLETE AT CURRENT HEAD**

The Composition renderer now contains dedicated FIELD GUIDE glyphs for the
currently recognised Odyssey genera.

Visual ownership remains downstream:

authoritative / understood biological identity
    ->
semantic `VisualSymbol`
    ->
Composition FIELD GUIDE glyph

The renderer does not infer species.

It does not interpret environmental occurrence.

It does not perform Judgement.

Generic biological fallback remains valid for genuinely Unknown or unsupported
identity.

Do not casually reopen completed genus morphology work without new live evidence
that the current visual language communicates a wrong or materially unclear
meaning.

---

# Biological Presentation Responsiveness

Status:

**DEFERRED / DEFECT NOT YET PROVEN**

Live use previously suggested that final 3 / 3 biological semantic resolution
may appear roughly 3â€“4 seconds after Elite's own completion notification.

Correctness is accepted.

No current evidence proves whether the perceived delay belongs to:

- journal observation arrival;
- Mission Control cadence;
- semantic resolution;
- pipe delivery;
- renderer choreography.

Before changing animation timings, instrument the path:

journal observation
    ->
VisualRequest send
    ->
Eye pipe receive
    ->
renderer Apply

Do not change State, Knowledge, freshness semantics or sample progression to
solve an unproven presentation-latency problem.

---

# Current Composition Eye on the Active Branch

The active `feature/biological-curiosity-restraint` branch currently contains
the Microsoft Composition Eye sidecar.

Current production host on THIS branch:

native transparent Win32 host
    ->
Windows App SDK `ContentIsland`
    ->
`DesktopChildSiteBridge`
    ->
`Microsoft.UI.Composition`
    ->
Composition Eye renderer

This is confirmed by the current `NativeEyeHost` implementation.

Do not describe the bridge-free experimental host as the current production
implementation on this branch.

The Composition sidecar remains presentation machinery only.

Mission Control owns lifecycle, placement and semantic presentation requests.

The sidecar does not own telemetry or cognition.

---

# Floating Eye â€” Intended End Presentation Form

The Floating Eye remains the intended final presentation form of the Eye.

The Commander's current product direction does NOT require a new visual-identity
redesign before this work resumes.

The unresolved work is currently Windows presentation / host / interaction
engineering.

Fine details of the intended final Floating Eye experience should be refreshed
with the Commander when that work is intentionally reopened rather than
invented from incomplete historical notes.

---

# Parked Floating Eye / Native Maintenance Handoff

Status:

**EXPERIMENT PARKED / WINDOWS + ELITE LIVE ACCEPTANCE STILL REQUIRED**

Experiment branch:

`experiment/eye-attached-host-probe`

Pinned recovery tag:

`checkpoint/floating-eye-handoff-2026-08-11`

The tag points to:

`ffe1321 - wip: checkpoint floating eye foreground handoff`

The remote experiment subsequently advanced through:

`0b9b77d - wip: complete floating presentation handoff candidate`

and then:

`b573d90 - docs: park floating eye pending Windows validation`

Important archaeological correction:

the recovery tag does NOT point directly to `b573d90`.

The remote parked branch does.

The prepared candidate contains work around:

- native `:: M X D` maintenance controls;
- one floating displacement shared by Eye and maintenance controls;
- bounded foreground acquisition during maintenance interaction;
- restoration of the previous foreground window;
- removal of Dev Console from per-frame drag following;
- intended Dev Console reposition after drag completion.

Recovered live investigation established:

- WPF maintenance interaction could disturb Elite input ownership;
- a native surface avoids the ordinary desktop click-through problem;
- Elite may still consume the same physical mouse input while Elite remains
  foreground;
- deliberately activating ARGUS's native maintenance HWND prevents Elite from
  receiving that same physical interaction.

Candidate handoff:

maintenance interaction begins
    ->
native ARGUS control temporarily takes foreground
    ->
ARGUS consumes interaction
    ->
previous foreground returns when interaction ends

This candidate has not been accepted as merged production behaviour.

Do not silently merge the parked experiment into the current cognition branch.

---

# Floating Eye Known Unresolved Defect â€” Z-Order / Topmost

Commander live observation:

the Floating Eye may remain alive and rendering but slip behind other windows.

Dragging the Eye can restore the expected foreground/topmost presentation.

Status:

**UNRESOLVED / NOT YET ROOT-CAUSED**

Treat this separately from the native foreground-handoff problem.

Foreground input ownership and Eye z-order may interact, but they are not
automatically the same defect.

When Floating Eye work resumes:

- reproduce the z-order failure;
- establish which HWND loses ordering;
- inspect owner/topmost relationships;
- determine why drag restores ordering;
- fix the smallest proven cause.

Do not introduce global permanent topmost architecture merely because the defect
exists.

---

# Floating Eye Live Acceptance Gate

When the parked work is intentionally reopened on Windows with Elite available,
validate at minimum:

1. full native Windows solution build;
2. normal ARGUS startup;
3. Eye remains visible and genuinely click-through;
4. drag `::` over Elite;
5. Elite does not consume ARGUS maintenance interaction;
6. foreground/input returns immediately after drag;
7. `M` blocks the Elite click and restores foreground appropriately;
8. `X` closes ARGUS;
9. `D` opens Dev Console correctly;
10. Dev Console does not thrash during drag;
11. final Dev Console foreground-return behaviour is decided;
12. the z-order/topmost loss is reproduced and resolved separately;
13. cockpit readability is evaluated before changing Eye brightness, halo or
    backing.

---

# DSS Probe-Efficiency Cognition â€” Exact Next Capability

Status:

**NOT IMPLEMENTED**

Planet B preserved a real Frontier `SAAScanComplete` event containing:

`ProbesUsed=3`

`EfficiencyTarget=4`

Those fields are evidence.

ARGUS has NOT yet accepted an interpretation of what that pair semantically
means.

Do not infer:

`3 < 4 therefore success`

or any other bonus rule from intuition.

Mapping performance is a separate semantic concern from biological opportunity.

The accepted intended ownership chain is:

`SAAScanComplete`
    ->
Perception / journal evidence
    ->
ARGUS-owned semantic DSS mapping-performance result
    ->
Understanding
    ->
Judgement only if the result deserves attention
    ->
Expression

Current source/test audit found no established production handling for:

- `SAAScanComplete`;
- `ProbesUsed`;
- `EfficiencyTarget`;

as a dedicated mapping-performance semantic capability.

Before implementation:

1. verify Frontier's exact efficiency semantics from authoritative or
   sufficiently strong Warehouse evidence;
2. inspect the current DSS journal/perception seams;
3. inspect how current biological DSS Understanding receives its facts without
   coupling the two capabilities;
4. define the smallest semantic mapping-performance result;
5. regression-test truth boundaries;
6. only then decide whether any result deserves autonomous Judgement or
   communication.

A likely semantic downstream shape may eventually express concepts such as:

- achieved / missed;
- margin;

rather than leaking raw Frontier field names forever.

That design is NOT locked until the evidence and existing seams are inspected.

No feature-by-telepathy.

---

# Important Accepted Future Boundaries

## Pre-DSS recommendation

Environmental prediction does not currently produce an autonomous:

> worth checking out

recommendation.

That requires a separately earned Understanding / Judgement path.

Prediction is not recommendation.

## FM-029 survey momentum refinement

A second distinct same-band noteworthy biological body may eventually establish
survey momentum once.

Later equivalent bodies should normally remain silent.

A stronger later body may legitimately re-earn attention.

This refinement is accepted but not implemented.

## RANGE autonomous communication

Genetic colony-separation Context exists.

Autonomous RANGE communication does not.

Context must not own the policy for whether newly cleared separation deserves:

- silence;
- visual acknowledgement;
- advice;
- speech.

A bounded Flight Manual scenario must earn that behaviour.

## Broader survey World Knowledge

The current completed survey bridge is biological.

Broader survey cognition is not implemented merely because Elite emits more
data.

Potential future evidence includes:

- geological signals;
- other body/surface signal categories;
- ring/mining survey evidence;
- non-body FSS signals;
- USS / distress evidence;
- NavBeacon/system survey evidence;
- broader body/ring/asteroid survey semantics;
- DSS mapping-performance facts.

A real field breadcrumb already exists for:

`FSSSignalDiscovered`

with:

`SignalType = Codex`

and:

`SignalName_Localised = Notable stellar phenomena`

That is a future Explorer-facing Knowledge candidate.

It is not automatically a dialogue trigger.

## Specialist occurrence expansion

Continue provenance-backed CODEX / occurrence research only where a concrete
Commander capability earns it.

Environment match remains prediction evidence.

Radicoida colony-separation distance remains Unknown unless newer repository
evidence proves otherwise.

## Memory

Future Memory must distinguish:

Commander lifetime history
    !=
current expedition
    !=
ARGUS shared history

ARGUS must not pretend pre-ARGUS Commander history was personally shared.

The accepted Commander Experience Ledger / Pattern Memory concept remains
future work.

## Voice

Development speech output exists.

Broad Voice remains deferred.

STT, VAD, wake word, addressedness, final natural TTS, interruption/barge-in and
broad generative Expression remain downstream of deeper cognition.

## NavRoute

Research and mature plumbing knowledge exist.

NavRoute is not implemented merely because the data exists.

Reconsider only when route awareness creates a concrete capability gain.

## Operations

Elite Dangerous Operations remain a research pin.

First perform an observability survey.

Do not build a walkthrough narrator.

## RHINO / surface mining

Research pin only.

Wait for reproducible legitimate telemetry before designing architecture.

---

# Exact Immediate Continuation Point

Current working branch:

`feature/biological-curiosity-restraint`

Current pushed implementation checkpoint:

`b83494c - feat: understand FSS signal families`

FM-036 broad FSS signal-family Understanding is implemented and regression/build
verified.

It is not yet live-runtime accepted and it does not yet participate in autonomous
Judgement.

The Commander has intentionally prioritised the next bounded FSS cognition slice
ahead of the parked Floating Eye work.

The exact next engineering action is:

> **Define and implement FSS signal behavioural significance and restraint on top
> of the existing FM-036 Understanding without turning FSS into a narration
> feed.**

Next-session startup:

1. verify branch, HEAD and clean working tree;
2. read SESSION_STATE and TODO;
3. inspect the current `FssSignalUnderstanding` / `FssSignalResolver`;
4. inspect the current autonomous attention / Judgement arbitration at the actual
   repository HEAD before modifying it;
5. use the Commander historical journal mine as the first evidence source when a
   signal semantic or Frontier field is uncertain;
6. define behavioural Flight Manual scenarios before adding FSS speech.

The behavioural design must cover the whole already-recognised vocabulary, but
not every kind should become noteworthy.

Starting semantic policy to evaluate:

routine infrastructure
    ->
understand
    ->
normally silence

routine activity sites
    ->
understand
    ->
normally silence

ordinary salvage / convoy USS
    ->
understand
    ->
normally silence unless later Context earns relevance

Distress Call
    ->
potential opportunity meaning
    ->
Judgement candidate only after an accepted scenario

Nonhuman Signal
    ->
distinct unusual / possible-risk meaning
    ->
Judgement candidate only after evidence-backed policy

Notable Stellar Phenomenon
    ->
Explorer phenomenon / curiosity meaning
    ->
Judgement candidate with strong repetition restraint

Encoded / High Grade Emissions
    ->
known signal identity
    ->
do not automatically claim Commander interest, material need or visit priority

Unknown
    ->
preserve evidence
    ->
silence rather than invention

Do not map raw `ThreatLevel` directly into an ARGUS danger model without an
evidence-backed semantic contract.

Do not let `TimeRemaining` create expiry behaviour until its semantics required
by ARGUS are explicitly established.

Do not put communication policy inside `FssSignalResolver`.

Understanding owns identity.

Context may establish relevance.

Judgement owns significance and silence.

Expression owns wording only after Judgement.

Safety / ShipCondition attention remains sovereign.

Repeated populated-system discoveries must not create event-by-event chatter.

Live acceptance strategy:

- do not wait in deep space for populated-system signals before continuing
  bounded cognition work;
- use historical real journal fixtures for deterministic regression coverage;
- validate common FSS/USS families opportunistically when the Commander returns
  toward civilization;
- do not make another Notable Stellar Phenomenon a blocking acceptance gate.

After the bounded FSS significance/restraint slice reaches a safe checkpoint,
deliberately choose whether to:

- continue the next earned Explorer cognition step; or
- reopen the parked Floating Eye experiment.

Floating Eye recovery coordinates remain:

branch:
`experiment/eye-attached-host-probe`

parked checkpoint:
`b573d90`

pinned recovery tag:
`checkpoint/floating-eye-handoff-2026-08-11`

The separate unresolved Eye z-order defect remains parked and must not be
silently converted into a blanket permanent-topmost policy.

Other Explorer breadcrumbs preserved from this session remain future work:

- broader Geological surface-survey Understanding;
- Human surface-signal Understanding;
- First Footfall / discovery opportunity reasoning;
- known-place / open-loop Memory such as logging a wreck for later;
- broader FSS opportunity/risk arcs such as discovered USS -> Commander visits;
- eventual ship-capability-aware opportunity Judgement.

The geological semantic boundary remains:

Geological signal
    !=
biological Fumerola

and:

Fumarole
    !=
Fumerola

The Commander historical journal archive remains the first-stop local telemetry
evidence mine.

Its changing file count is deliberately not tracked.

Truth outranks fluency.

Unknown outranks invention.

Brain first.

Model last.