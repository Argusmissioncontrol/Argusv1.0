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

`feature/exobiology-holdings-value`

Current pushed implementation checkpoint:

`6f02483 - feat: add unsold exobiology holdings and expected value`

Immediate FSS foundation ancestors:

`3e06d7e - docs: hand off FSS signal understanding`

`b83494c - feat: understand FSS signal families`

Previous live-accepted DSS continuity checkpoint:

`4021417 - docs: accept DSS efficiency cognition live`

DSS FM-033 / FM-034 / FM-035 remain implemented, regression tested, runtime
wired and live accepted.

FM-036 broad non-body FSS signal-family Understanding remains implemented.

FM-037 through FM-041 now add bounded FSS behavioural significance, restraint,
cross-domain arbitration and deterministic Expression.

Current runtime path:

fresh `FSSSignalDiscovered`
    ->
generic journal Observation
    ->
Core-owned `FssSignalResolver`
    ->
`FssSignalUnderstanding`
    ->
Mission Control developer Understanding diagnostics
    ->
Core-owned FSS Judgement-context resolution
    ->
central autonomous-attention arbitration
    ->
Judgement
    ->
deterministic Expression where accepted
    ->
development Voice request where Judgement permits communication

Recognition still does not automatically create speech.

Current routine recognised FSS meaning normally resolves to Routine environmental
attention and therefore silent observation.

Current noteworthy FSS meanings are deliberately narrow:

Notable Stellar Phenomenon
    ->
`NotableStellarPhenomenonOpportunity`
    ->
Noteworthy
    ->
bounded curiosity / investigation recommendation when Commander availability
permits

Nonhuman Signal
    ->
`NonHumanSignalHazard`
    ->
Noteworthy
    ->
bounded caution when Commander availability permits

Nonhuman signal discovery is hazard-relevant.

The FSS discovery itself does not prove:

- current attack;
- immediate combat;
- exact hostile contact;
- exact ThreatLevel semantics;
- Commander intent to engage.

It therefore does not become Guardian / emergency attention merely because the
signal was discovered.

Notable Stellar Phenomenon Understanding does not invent:

- exact phenomenon contents;
- guaranteed research-sampling opportunity;
- canonical rarity;
- material value;
- Commander intent.

Current deterministic development Expression is:

`Notable stellar phenomenon. That's worth a look.`

and:

`Nonhuman signal. I'd treat that one with caution.`

Those strings are downstream Expression.

They are not game truth.

Unknown FSS meaning remains restrained.

Currently understood signal kinds without an accepted behavioural scenario,
including Distress Call and Weapons Fire, do not automatically claim autonomous
attention merely because their identity is known.

Same-batch FSS arbitration deliberately fails toward restraint when more than one
independently Noteworthy FSS candidate competes and no accepted FSS-internal
priority exists.

Current accepted cross-domain priority is:

established Safety / ShipCondition
    ->
fresh immediate accepted biological meaning
    ->
fresh noteworthy FSS meaning
    ->
fresh DSS efficiency-pattern meaning
    ->
older retained biological curiosity

Routine FSS meaning does not suppress stronger cognition.

Losing non-critical meanings are not automatically queued for later narration.

Mission Control remains orchestration / diagnostics / presentation.

It does not own:

- FSS classification;
- FSS behavioural significance;
- autonomous priority;
- Judgement;
- communication policy.

No persistent system-level FSS World Knowledge was introduced by this slice.

Broad live-runtime acceptance of the new FSS behaviour remains pending.

The Commander is currently in deep space.

Do not distort the expedition merely to manufacture populated-system FSS traffic.

Common FSS behaviour should be live accepted opportunistically when normal
gameplay supplies suitable evidence.

Another Notable Stellar Phenomenon is not a blocking acceptance requirement.

The Floating Eye experiment remains deliberately parked.

The completed FSS cognition slice now reaches the previously documented decision
gate:

continue earned Explorer cognition
    OR
deliberately reopen the parked Floating Eye work

No next capability should be silently selected merely because an implementation
breadcrumb exists.
---
# Current Verification

<!-- FSS_BEHAVIOURAL_SIGNIFICANCE_RESTRAINT_2026_08_14 -->

## FSS Behavioural Significance and Restraint - 2026-08-14

Implementation checkpoint:

`f563d38 - feat: add FSS behavioural significance and restraint`

Implemented scenarios:

- FM-037 — routine FSS discovery remains silent;
- FM-038 — Notable Stellar Phenomenon during quiet exploration;
- FM-039 — Nonhuman Signal is hazard-relevant without inventing immediate combat;
- FM-040 — higher-priority attention suppresses FSS opportunity;
- FM-041 — fresh FSS significance joins existing cognitive priority.

Verification before commit:

- targeted `FssSignalResolverTests`:
  **29 / 29 GREEN / GIG**;
- targeted `FssSignalJudgementContextResolverTests`:
  **20 / 20 GREEN / GIG**;
- targeted `AutonomousJudgementFssTests`:
  **16 / 16 GREEN / GIG**;
- targeted `FssSignalExpressionTests`:
  **3 / 3 GREEN / GIG**;
- complete Core regression suite:
  **528 / 528 GREEN / GIG**;
- complete Windows ARGUS solution build:
  **GREEN / GIG**;
- `git diff --check`:
  **GREEN / GIG**.

The implementation commit was pushed successfully.

Current runtime now supplies fresh FSS Understanding into autonomous Judgement.

Routine FSS traffic may reach Judgement and resolve silently.

Accepted noteworthy FSS meaning may reach deterministic Expression and the
development Voice path only after Judgement permits communication.

Safety / ShipCondition precedence remains regression protected.

Fresh biological meaning retains precedence over fresh noteworthy FSS meaning.

Fresh noteworthy FSS meaning retains precedence over DSS efficiency-pattern
banter and older retained biological curiosity.

Broad FSS live-runtime acceptance has NOT been claimed.

Automated regression and build proof remain distinct from live Elite acceptance.

`CORTEX_PROGRESS` should not gain a new FSS competency until operational reality
demonstrates the claimed behaviour through real runtime evidence.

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

Current pushed repository checkpoint:

`975965f - docs: add three-era ARGUS maturity model`

The working tree currently contains a substantial uncommitted Era-2 cognition
slice plus one live-proven exobiology state correction and current field
research documentation.

Do not treat the pushed checkpoint as the current implementation truth until
this working tree is reconciled and committed.

---

## Current Era-2 Commander Objective Slice

A first bounded continuing-objective capability is implemented.

New authoritative concept:

`CommanderObjective`

Current values:

- `Unknown`;
- `OpenExploration`;
- `BiologicalSearch`.

This is deliberately separate from the existing operational
`CommanderIntent`.

The distinction is:

    operational intent
        !=
    continuing objective

Operational intent remains suitable for delegated procedures such as Dock or
Land.

Continuing objective represents explicit session-scoped Commander purpose.

Current implementation includes:

- `CommanderObjective`;
- `CommanderObjectiveContext`;
- `CommanderObjectiveContextResolver`;
- deterministic `CommanderObjectiveInterpreter`;
- `CognitivePipeline` ownership and exposure of current objective;
- Mission Control propagation of Core-owned objective Context into live
  autonomous Judgement.

Current deterministic supported phrases intentionally remain narrow.

Examples include:

    "I'm hunting biologicals for a while."
        ->
    BiologicalSearch

    "We're looking for bios for a while."
        ->
    BiologicalSearch

    "Let's just see what we find."
        ->
    OpenExploration

    "Forget the bios. Let's just explore."
        ->
    OpenExploration

Do not infer continuing objective merely from:

- Artemis suit state;
- Genetic Sampler selection;
- repeated biology activity;
- observed Commander behaviour.

Explicit objective remains distinct from capability, Activity and Preference.

---

## FM-042 through FM-045

The Flight Manual now contains bounded behavioural scenarios for continuing
Commander objective.

Current accepted behaviour includes:

- explicit Biological Search objective retention;
- Open Exploration as a real objective rather than Unknown;
- replacement of an older explicit objective by a newer explicit objective;
- continuing objective affecting opportunity Judgement without changing world
  truth.

Current FM-045 behavioural contract:

    Notable Stellar Phenomenon
        +
    OpenExploration
        ->
    existing bounded noteworthy opportunity may communicate

while:

    Notable Stellar Phenomenon
        +
    BiologicalSearch
        ->
    same world truth remains
        ->
    conflicting side opportunity loses conversational attention
        ->
    silence

This does not change the classification or truth of the signal.

A Nonhuman hazard remains relevant under BiologicalSearch.

Unknown objective preserves existing behaviour.

Understanding does not decide silence.

Judgement owns behavioural significance.

---

## Objective-Aware FSS Judgement

`FssSignalJudgementContextResolver` now accepts
`CommanderObjectiveContext`.

Current bounded behaviour:

- NSP + OpenExploration -> noteworthy;
- NSP + BiologicalSearch -> suppressed from conversational attention;
- Nonhuman + BiologicalSearch -> remains hazard-relevant;
- Unknown objective -> preserves previous behaviour.

Batch arbitration also preserves routine fallback and hazard survival when an
objective suppresses an unrelated opportunity.

`AutonomousJudgementContextResolver` now carries the Core-owned continuing
objective into FSS autonomous Judgement.

Mission Control passes:

`_cognitivePipeline.CurrentObjective`

into the live autonomous path.

Mission Control does not own or reinterpret that objective.

---

## Current Objective Regression Evidence

Targeted Commander-objective regression coverage was previously verified:

- `CommanderObjectiveContextResolverTests`: 5 / 5 GREEN;
- `CommanderObjectiveInterpreterTests`: 9 / 9 GREEN;
- `CommanderObjectiveCognitivePipelineTests`: 5 / 5 GREEN;
- `FssObjectiveJudgementTests`: 7 / 7 GREEN.

These tests are included in the current full Core regression baseline.

---

## Populated-Space FSS Live Acceptance

The Commander naturally returned to populated space and provided opportunistic
live runtime acceptance for broad routine FSS recognition and restraint.

Current runtime live-observed families include:

Infrastructure:

- Nav Beacon;
- Outpost;
- Station.

Activity Site:

- Resource Extraction Site;
- Resource Extraction Site [Low];
- Resource Extraction Site [High];
- Resource Extraction Site [Hazardous].

Transient USS:

- Convoy Dispersal;
- Encoded Emissions;
- Degraded Emissions;
- Weapons Fire;
- Distress Call.

Routine populated-space traffic remained:

    Significance=Routine
    Behaviour=Observer
    Communicate=False
    Immediate=False

Raw Frontier threat-looking evidence was preserved without being converted
into unsupported Commander danger.

Observed examples included Distress Call and Weapons Fire with non-zero raw
ThreatLevel.

Current accepted distinction:

    remote threat-looking FSS evidence
        !=
    threat to Commander

This provides useful future negative-control evidence for a separate Guardian /
Commander-threat model.

This field session did NOT naturally encounter:

- Notable Stellar Phenomenon;
- Nonhuman Signal.

Therefore rare NSP / Nonhuman live acceptance remains opportunistic.

Do not manufacture rare gameplay merely to satisfy that acceptance.

The objective-sensitive NSP path remains regression-tested.

---

## Expedition Valuation Field Results

A live expedition valuation experiment was completed before sale and then
compared against authoritative Frontier transaction evidence.

### Exobiology

Blind reconstructed completed-holdings catalogue prediction:

`23,303,200 Cr`

Authoritative Frontier `SellOrganicData` base:

`23,303,200 Cr`

Observed base prediction error:

`0 Cr`

Frontier bonus:

`8,000,000 Cr`

Realized total:

`31,303,200 Cr`

This is the second independent live calibration in which ARGUS deterministic
completed-holdings catalogue base matched Frontier realized base exactly.

Previous independent validation:

`21,247,400 Cr predicted == 21,247,400 Cr Frontier base`

Current research status:

**FIELD VALIDATED TWICE / ZERO OBSERVED BASE ERROR**

This strongly supports a future Era-2 capability such as:

> How much are we sitting on in exoscans?

Safe answer semantics:

    reconstructed completed unsold biological holdings
        +
    deterministic catalogue valuation
        ->
    expected base value before bonuses

Expected base value must remain distinct from:

- First Logged eligibility;
- realized sale value;
- Commander credit balance.

### First Logged Sale Evidence

The current sale contained two 1,000,000 Cr rows with 4,000,000 Cr Frontier
bonuses.

For those directly observed rows:

    bonus = 4 x base

Do not generalize beyond evidence without verification.

The same transaction also contained duplicate biological identity examples
with different bonus outcomes.

Therefore completed biological holdings must not be deduplicated merely by
species or species + variant.

`SellOrganicData` does not provide originating BodyID.

Do not manufacture body provenance from sale-row similarity.

### Universal Cartographics

Frozen blind body-value prediction:

`5,787,677 Cr`

Authoritative Frontier base sale:

`8,099,538 Cr`

Observed underprediction:

`2,311,861 Cr`

Both `MultiSellExplorationData` transactions reported:

`Bonus = 0`

Therefore the missing value is inside the current cartographic base valuation
model rather than an omitted transaction bonus.

Current cartographic status:

**RESEARCH MODEL / MATERIALLY INCOMPLETE / NOT READY FOR RELIABLE ARGUS VALUE CLAIMS**

Do not apply an arbitrary correction multiplier.

Retain the raw calibration evidence until the valuation discrepancy is properly
reconciled.

---

## SellOrganicData Dormant Sampler Defect

Live field testing exposed a semantic defect.

Before Vista sale:

- ARGUS retained a known unfinished dormant Genetic Sampler state at 1 / 3.

After processing `SellOrganicData`:

- ARGUS incorrectly cleared that remembered live sampler state.

The defect was traced to one reconstruction flag carrying two different
semantics.

Previously:

    Died
        OR
    SellOrganicData
        ->
    VolatileExobiologyInvalidated
        ->
    CommanderKnowledge sampler state cleared

The corrected distinction is:

    Died
        ->
    strong volatile-state invalidation
        ->
    older Commander-held sampler state may be invalidated

while:

    SellOrganicData
        ->
    cold historical reconstruction boundary
        ->
    older pre-sale ScanOrganic evidence must not be resurrected

but:

    SellOrganicData
        !=
    proof that an already-known live unfinished sampler process was physically
    cleared

The reconstructor now separates these meanings.

`SellOrganicData` still blocks older pre-sale `ScanOrganic` evidence during cold
reverse reconstruction.

It no longer sets the strong
`VolatileExobiologyInvalidated` flag.

An older `Died` event behind a newer sale boundary also cannot reach forward
through that boundary and erase newer remembered live sampler state.

Current regression contracts prove:

1. known live unfinished sampler state survives `SellOrganicData`;
2. cold history does not resurrect an older pre-sale unfinished sampler;
3. an older death behind a newer sale boundary does not erase known live sampler
   state.

---

## Unsold Exobiology Holdings + Expected Base Value

Status:

**IMPLEMENTED / REGRESSION TESTED / RUNTIME WIRED / PUSHED**

The current working branch adds a dedicated persistent Knowledge owner:

`UnsoldBiologicalHoldingsKnowledge`

The owner reconstructs completed-but-unsold biological holding occurrences from
chronological Frontier journal evidence.

Current lifecycle:

    ScanOrganic:Analyse
        ->
    add one completed holding occurrence

    ScanOrganic:Log / Sample
        ->
    no completed holding

    SellOrganicData.BioData row
        ->
    reconcile one matching completed occurrence

    Died
        ->
    completed carried holdings cleared

Holding identity is occurrence-based.

Duplicate species / variant identities remain possible and are not collapsed.

The owner deliberately does not claim authoritative body provenance because
`SellOrganicData` does not return originating BodyID.

Catalogue valuation:

    completed holding
        +
    ExobiologyValueCatalogue
        ->
    catalogue base value where known

When every current holding has a trusted catalogue value:

`ExpectedCatalogueBaseValue`

is exact for the reconstructed holdings set.

When any holding has an unknown catalogue value:

`ExpectedCatalogueBaseValue = Unknown`

ARGUS retains the known subtotal internally but does not misrepresent it as the
complete carried value.

An empty holdings ledger is known zero.

### Recovery and live wiring

`CommanderBriefingService` owns the holdings Knowledge alongside existing World
and realized-sale Knowledge.

Mission Control startup recovery now uses the existing full chronological
`JournalHistoryReader.ReadAllHistory()` pass to recover holdings.

Subsequent bounded live `Build(...)` calls continue feeding new overlapping
evidence safely.

The existing bounded sampler reconstruction path remains separate.

Therefore:

    persistent expedition holdings Knowledge
        !=
    current Genetic Sampler State

This preserves the semantic boundary exposed by the earlier
`SellOrganicData` dormant-sampler defect.

### Commander information capability

The current deterministic information path now recognises:

> How much are we sitting on in exoscans?

> What are the biologicals worth with no bonus?

Resolution reads ARGUS-owned holdings Knowledge.

Mission Control supplies the Knowledge reference to Core cognition but does not
own or calculate the answer.

The language model does not own the arithmetic.

Current known-value expression shape:

> We're sitting on 23,303,200 credits in catalogue base value, before bonuses.

No-holdings expression:

> We don't currently have any completed unsold exobiology data.

Incomplete catalogue coverage:

> Exact unsold exobiology value is unavailable.

### Field-backed regression

The real 11-holding expedition fixture reconstructs:

`23,303,200 Cr`

This matches the authoritative Frontier base sale:

`23,303,200 Cr`

Observed error:

`0 Cr`

The suite also exercises every current `ExobiologyValueCatalogue` entry through
synthetic Analyse evidence and verifies that every catalogue entry resolves
through the holdings valuation mechanism.

That catalogue-wide test is mechanism coverage.

It is not a claim that every catalogue entry has been independently observed as
a real Commander `ScanOrganic` holding.

### Truth boundaries

Keep separate:

    unfinished sampler progress
        !=
    completed unsold holding
        !=
    catalogue base value
        !=
    possible First Logged bonus
        !=
    realized SellOrganicData transaction
        !=
    Commander credit balance

First Footfall / First Logged upside is not included in authoritative expected
base value.

The newly accepted Bounded Visual Observation capability is recorded in
`docs/TODO.md`.

It remains deferred and does not change the current holdings truth model.

---

## Current Verification Baseline

Current Core regression:

**578 / 578 GREEN / GIG**

Targeted holdings Knowledge:

**9 / 9 GREEN / GIG**

Targeted CommanderBriefingService holdings integration:

**3 / 3 GREEN / GIG**

Targeted information Understanding / Resolution / Expression:

**7 / 7 GREEN / GIG**

Targeted CognitivePipeline holdings acceptance:

**3 / 3 GREEN / GIG**

Current complete Windows solution build via VS Code Ctrl+Shift+B:

**GREEN / GIG**

`git diff --check` before documentation consolidation:

**No substantive whitespace errors**

Observed Git warnings remain ordinary Windows LF -> CRLF working-copy warnings.

The capability implementation is safely pushed.

Implementation checkpoint:

`6f02483 - feat: add unsold exobiology holdings and expected value`

---

## Current Untracked Evidence Files

Three deliberate raw evidence / calibration artifacts remain at repository root:

- `argus-live-console.txt`;
- `cartography-manifest.csv`;
- `cartography-mine.jsonl`.

Do not stage these files with the holdings capability.

`cartography-manifest.csv` and `cartography-mine.jsonl` remain useful because the
Universal Cartographics valuation discrepancy is unresolved.

Do not use:

`git add .`

Temporary exobiology seam / review dump files used during this implementation
should be deleted before staging.

---

# Immediate Engineering Continuation

Current branch:

`feature/exobiology-holdings-value`

Implemented capability checkpoint:

`6f02483 - feat: add unsold exobiology holdings and expected value`

The Unsold Exobiology Holdings + Expected Base Value capability is complete,
verified and pushed.

Verification evidence:

- 578 / 578 Core tests GREEN / GIG;
- complete Windows solution build GREEN / GIG;
- holdings Knowledge regression coverage GREEN;
- CommanderBriefingService integration GREEN;
- deterministic information-resolution / Expression coverage GREEN;
- CognitivePipeline Commander-question acceptance GREEN.

No feature implementation is currently in progress.

The repository is expected to retain only these intentional untracked evidence /
calibration artifacts:

- `argus-live-console.txt`;
- `cartography-manifest.csv`;
- `cartography-mine.jsonl`.

Do not stage them accidentally.

Do not use:

`git add .`

The next engineering session should deliberately select the next bounded
capability rather than extending the holdings feature automatically.

Accepted deferred work includes:

- Bounded Visual Observation for proven telemetry blind spots;
- Genetic Sampler burn / discard visual confirmation;
- First Footfall visual confirmation gated to bodies already known to have
  biological signals;
- possible module-malfunction visual observation research;
- unresolved Universal Cartographics valuation research;
- broader Guardian / combat-threat cognition.

Bounded Visual Observation is accepted but is not automatically the next task.

Cartographic value prediction remains research because its current blind model
materially underpredicts authoritative Frontier sale value.

Truth outranks fluency.

Unknown outranks invention.

Capability never automatically grants authority.

The Commander remains the protagonist.

Brain first.

Model last.
