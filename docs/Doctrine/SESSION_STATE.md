# ARGUS Session State

---

## Document Purpose

This document records one current engineering reality.

It is deliberately volatile.

It should tell a new Mission Control:

- where the repository is;
- what has actually been implemented;
- what has been verified;
- what is currently unfinished;
- what the exact immediate next step is.

Historical development belongs in Git history and the appropriate specialist or
frozen records.

---

# Current Repository Checkpoint

Branch:

`feature/explorer-open-loop-continuity`

Current accepted implementation checkpoint:

`7b370d85dbd2965449d1c0bb61aa07296b8a97f0`

Commit:

`feat: resolve known-route guidance waypoint`

Local HEAD and upstream were verified identical before the current continuity
reconciliation.

The known root evidence files remain deliberately untracked:

- `ARGUS_SOURCE_BUNDLE.txt`;
- `argus-live-console.txt`;
- `cartography-manifest.csv`;
- `cartography-mine.jsonl`.

Do not use:

`git add .`

---

# Verification

Complete Windows solution:

**GREEN / GIG**

Core regression:

**828 / 828 GREEN / GIG**

Current BSR regression evidence:

- BSR-07E1 semantic waypoint resolver: **6 / 6 GREEN / GIG**
- BSR-07D authoritative arrival progression: **10 / 10 GREEN / GIG**
- BSR-07C active guidance procedure: **7 / 7 GREEN / GIG**
- BSR-07B historical route establishment: **8 / 8 GREEN / GIG**
- BSR-06 Historical Backtrack Resolver: **12 / 12 GREEN / GIG**

BSR-06 genuine Frontier traversal recovery and historical backtracking were
previously live accepted.

---

# Current Engineering State

The Biological Sweep / Explorer continuity arc has established connected
capability across Memory, World Knowledge, State, Understanding and bounded
navigation assistance.

Implemented and verified capability includes:

## BSR-01 - Biological Sweep Directive

ARGUS can establish and persist a bounded biological sweep.

Duplicate start is idempotent.

The original `StartedAtUtc` is preserved.

## BSR-02 - Durable Sweep Candidate Capture

Bodies with authoritative biological evidence observed during the active sweep
can become durable sweep candidates.

Sweep Memory owns candidate membership only.

`BiologicalSurveyKnowledge` remains authoritative for biological truth.

## BSR-03 - Most Biosignals

ARGUS can compare retained sweep candidates by authoritative known biological
signal count.

Signal count is not represented as rarity, value, probability or best overall
opportunity.

## BSR-04 - Closest Biological Candidate

ARGUS can compare retained candidates by known star-system geometric distance.

System distance is not jump count, fuel cost or body-surface distance.

## BSR-05 - Ship Jump Capability

ARGUS retains current ordinary maximum jump capability from authoritative
`Loadout.MaxJumpRange` evidence.

Historical boost evidence does not become current boost capability.

## BSR-06 - Shared Historical Travel / Backtracking

ARGUS reconstructs historical star-system traversals from authoritative Frontier
journal evidence.

ARGUS can establish a conservative historical backtrack where:

- the retained traversal sequence is contiguous;
- the latest retained traversal terminates at the current system;
- each required leg is supported by historical evidence;
- current ordinary reported jump capability supports the leg.

ARGUS does not invent reverse observations, graph stitching, alternate routes,
fuel sufficiency or current boost capability.

## BSR-07A - Guidance Understanding

ARGUS understands the bounded representative meaning:

`Take me back there.`

The currently accepted meaning of `there` is deliberately narrow and may resolve
the current unresolved ReturnLocation Memory.

## BSR-07B - Historical Route Establishment

ARGUS can establish whether the BSR-06 historical backtrack supports reaching
the selected target.

The guidance layer does not repair, reroute or search alternate paths.

## BSR-07C - Active Guidance Procedure

ARGUS can hold process-local progress through an established historical route.

This procedure is not durable Memory and does not grant navigation authority.

## BSR-07D - Authoritative Arrival Progression

Fresh authoritative `FSDJump` evidence may advance the active procedure.

Accepted progression rules include:

- expected waypoint arrival advances;
- final-target arrival completes;
- unexpected arrival fails closed;
- duplicate accepted arrival does not advance twice.

## BSR-07E1 - Semantic Waypoint Resolution

ARGUS can resolve the current next waypoint from stable SystemAddress identity
and SystemPosition World Knowledge.

This is semantic destination information.

It is not clipboard state.

---

# BSR-07 Product-Flow Pivot

The originally proposed default Commander experience was:

    establish historical waypoint
        ->
    copy waypoint
        ->
    Commander plots single leg
        ->
    jump
        ->
    repeat

That workflow is no longer the preferred default experience.

It creates unnecessary Commander workload when Elite can already calculate and
plot an ordinary route to a final destination.

The accepted practical direction is now:

    ARGUS identifies or resolves a useful final destination
        ->
    ARGUS owns stable semantic destination truth
        ->
    Presentation copies the final known system name once
        ->
    Commander manually opens Galaxy Map
        ->
    Commander pastes / selects the system
        ->
    Elite performs route plotting

Historical waypoint-by-waypoint guidance remains implemented bounded capability.

It may still be meaningful for an explicit request such as:

`Take me back the way we came.`

It is not the default product path.

No further clipboard-per-waypoint implementation is currently justified.

Clipboard remains Presentation only.

Clipboard must never become:

- destination truth;
- route truth;
- procedure truth;
- Commander intent;
- navigation authority.

---

# Exobiology Prediction Foundation

ARGUS already owns a deterministic exobiology occurrence prediction foundation.

Authoritative body/environment evidence can support biological prediction before
DSS.

Relevant environmental dimensions may include established facts such as:

- body class;
- atmosphere;
- temperature;
- gravity;
- volcanism;
- galactic region;
- other proven occurrence conditions.

The intended evidence progression is:

    FSS / body environment
        ->
    environmental occurrence prediction
        ->
    DSS genus evidence narrows the possibilities
        ->
    organic scan evidence establishes stronger biological identity

DSS is not the origin of the prediction.

DSS provides stronger genus evidence that can narrow an existing environmental
prediction.

---

# Current Exobiology Knowledge Gap

The prediction engine exists.

The specialist occurrence catalogue is intentionally incomplete.

This is now a concrete blocker for BSR-08 comparative biological-opportunity
Judgement.

The key failure to prevent is knowledge-coverage bias.

Example:

    Candidate A matches biology ARGUS has modelled extensively.

    Candidate B matches biology whose occurrence paths ARGUS has not yet
    represented.

ARGUS must not rank Candidate A higher merely because ARGUS knows more about A.

That would measure catalogue coverage rather than biological opportunity.

Therefore the immediate prerequisite is completion of the earned specialist
occurrence knowledge foundation.

Unknown and Partial remain valid outcomes.

Missing catalogue knowledge must never silently become biological impossibility.

The occurrence engine is not considered broken.

The active problem is specialist knowledge coverage.

---

# Accepted Development Order

Current accepted order:

    audit current occurrence catalogue
        ->
    complete provenance-backed Odyssey exobiology occurrence coverage
        ->
    regression-test FSS/environment-driven prediction broadly
        ->
    verify DSS genus evidence narrows prediction correctly
        ->
    BSR-08 comparative biological-opportunity Judgement
        ->
    Commander selects a candidate
        ->
    one-shot destination clipboard handoff
        ->
    Commander manually plots destination in Elite

Read-only `NavRoute` awareness remains later work.

When earned, NavRoute may allow ARGUS to observe and understand the route the
Commander actually plotted.

It must not become Galaxy Map automation or route-planning authority.

---

# Explicitly Not Active

Do not currently implement:

- clipboard-per-waypoint as the default BSR-07 experience;
- automatic Galaxy Map interaction;
- keyboard or mouse simulation;
- Elite input injection;
- autonomous ship flight;
- broad NavRoute integration;
- a generic navigation framework;
- statistically invented biological probabilities;
- BSR-08 ranking over knowingly incomplete occurrence coverage;
- durable guidance-procedure persistence without a concrete requirement.

---

# Exact Immediate Continuation Point

The next engineering task is:

**Complete the specialist exobiology occurrence catalogue foundation required for
fair BSR-08 opportunity ranking.**

The Commander has indicated that a source exists which may allow the catalogue
to be completed or nearly completed in one focused pass.

Next-session procedure:

1. inspect the Commander-provided source;
2. inspect the current occurrence catalogue implementation;
3. inspect the current occurrence regression tests;
4. produce a covered-versus-missing matrix;
5. identify every environmental dimension required by the source;
6. preserve provenance;
7. preserve Partial / Unknown semantics where warranted;
8. implement the smallest complete evidence-supported catalogue expansion;
9. verify FSS/environment-only prediction;
10. verify DSS genus evidence narrows rather than creates prediction.

Do not implement BSR-08 comparative Judgement until this prerequisite is
reconciled.

Do not resume clipboard-per-waypoint work as the default BSR-07 path.

Brain first.

Model last.

Truth outranks fluency.

Unknown outranks invention.