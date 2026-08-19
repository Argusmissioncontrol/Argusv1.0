# ARGUS Session State

---

## Document Purpose

This document records one current engineering reality.

It is deliberately volatile.

It should tell a new Mission Control:

- where the repository is;
- what has actually been implemented;
- what has been verified;
- what remains unresolved;
- what the exact immediate next step is.

Historical development belongs in Git history and the appropriate specialist or
frozen records.

---

# Current Repository Checkpoint

Branch:

`feature/explorer-open-loop-continuity`

Latest completed CODEX-04 production implementation checkpoint:

`740de23`

Commit:

`feat: add sourced Cactoida Vermis occurrence rule`

That checkpoint completes the first two CODEX-04 population slices:

- Aleoida: **4 / 5 represented / Partial**;
- Cactoida: **5 / 5 represented / Partial**.

Aleoida Spica remains deliberately deferred.

All five Cactoida species are now represented, but every Cactoida rule remains
`Partial`.

Therefore:

    five species represented
        !=
    exhaustive genus occurrence truth
        !=
    ExobiologyOccurrenceCoverage.Complete

The documentation-only Cactoida boundary closure follows the production
checkpoint above.

Its final Git hash cannot truthfully be embedded inside itself.

At resume, verify current HEAD with:

`git log -1 --oneline --decorate`

Known intentional untracked root evidence files remain:

- `ARGUS_SOURCE_BUNDLE.txt`;
- `argus-live-console.txt`;
- `cartography-manifest.csv`;
- `cartography-mine.jsonl`.

Do not stage or remove them as part of normal continuity work.

Do not use `git add .`.

---

# Verification

Complete Windows solution:

**GREEN / GIG**

Core regression:

**1047 / 1047 GREEN / GIG**

Cactoida verification:

- Lapis implementation slice: sealed;
- Peperatis implementation slice: sealed;
- Pullulanta implementation slice: sealed;
- Cortexum implementation slice: sealed;
- Vermis focused verification: **14 / 14 GREEN / GIG**;
- complete Cactoida regression: **66 / 66 GREEN / GIG**;
- complete Cactoida represented field: **5 / 5**;
- every Cactoida occurrence rule remains `Partial`;
- Cactoida genus Complete coverage remains false;
- forced production rebuilds completed with **0 compiler warnings**;
- complete Windows solution remained **GREEN / GIG**.

No new occurrence evaluator primitive was introduced by the Cactoida population
slice.

---

# Current Engineering State

Operation CODEX exists because BSR-08 comparative biological Judgement cannot
be trusted while specialist occurrence coverage remains knowingly uneven.

Current operation state:

    CODEX-01:
        COMPLETE

    CODEX-02:
        COMPLETE

    CODEX-03:
        COMPLETE

    CODEX-04:
        ACTIVE

    CODEX-05+:
        later broad prediction, DSS narrowing and field verification

    BSR-08:
        BLOCKED until catalogue-coverage bias is sufficiently removed

CODEX-04 owns missing-species / missing-occurrence-path population.

Its goal is not to maximize a species counter.

Its goal is to reduce catalogue-coverage bias using provenance-backed Partial
Knowledge while preserving disagreements and Unknown boundaries.

---

# CODEX-04 Current Coverage

Historical CODEX bookkeeping for the original Odyssey field:

    original audited field:
        90 species

    represented after CODEX-03:
        46 species

CODEX-04 accepted population so far:

    Aleoida:
        4 represented

    Cactoida:
        5 represented

Therefore the current original-Odyssey working field is:

    represented:
        55 / 90

    still missing normal production occurrence records:
        35 / 90

The number 90 remains historical/current audit bookkeeping.

It is not an architectural constant.

Radicoida Unica remains a separate newer special case and must not be silently
folded into the original-90 arithmetic.

---

# Completed CODEX-04 Aleoida Slice

Represented Partial:

- Aleoida Arcus;
- Aleoida Coronamus;
- Aleoida Gravis;
- Aleoida Laminiae.

Deliberately deferred:

- Aleoida Spica.

Spica's current specialist evidence agrees on the negative named-family
direction but the exact canonical excluded-region breadth remains unresolved.

ARGUS must not copy another predictor's broad computational region-family map
merely to claim Aleoida completion.

---

# Completed CODEX-04 Cactoida Slice

All five species now have provenance-backed production occurrence Knowledge:

- Cactoida Lapis;
- Cactoida Peperatis;
- Cactoida Pullulanta;
- Cactoida Cortexum;
- Cactoida Vermis.

Implementation checkpoints:

- `04a8eba` - Lapis;
- `50beeee` - Peperatis;
- `d59aa77` - Pullulanta;
- `1775faf` - Cortexum;
- `740de23` - Vermis.

Current-source reconciliation checkpoints preceding production:

- `9b57943` - reconcile Cactoida occurrence evidence;
- `19062cb` - deduplicate the Cactoida reconciliation note.

The Cactoida slice deliberately preserved source disagreements rather than
normalizing them:

- Lapis:
  bounded Sagittarius-Carina support; gravity/pressure edges remain
  provenance-sensitive;
- Peperatis:
  bounded Scutum-Centaurus support; broader foreign computational family maps
  are not imported;
- Pullulanta:
  conservative Carbon Dioxide path; CarbonDioxideRich and 195.39 / 197 K
  extensions remain unpromoted;
- Cortexum:
  conservative 180-195 K Carbon Dioxide path; the 158.67 K low-temperature
  canary, upper-temperature extensions and CarbonDioxideRich breadth remain
  explicit evidence rather than replacement law;
- Vermis:
  strong Water / Rocky-HMC baseline; no universal temperature, region or
  volcanism requirement was invented; the separately sourced Sulphur Dioxide
  branch remains unpromoted.

All remain `Partial`.

A failed represented path therefore does not prove biological impossibility.

---

# Retained CODEX Truth Boundaries

Important deferrals remain legitimate.

## Aleoida Spica

Exact canonical excluded-region breadth remains unresolved.

Do not import EDMC-BioScan family expansion wholesale.

## Clypeus Speculumi

Parent-star relationship Knowledge exists.

The biological distance threshold and exact referent semantics remain disputed.

Do not substitute `DistanceFromArrivalLS` for parent-star orbital distance.

## Electricae Pluma

Stellar relationship Knowledge exists.

The qualifying biological stellar set remains disputed.

Do not invent one universal star list.

## Electricae Radialem

Nebula proximity is a legitimate specialist concept.

No sufficiently defended universal numeric proximity radius exists.

Do not invent one.

## Cactoida empirical refinements

Unpromoted Cactoida empirical temperature, gravity, pressure, atmosphere and
volcanism refinements remain durable specialist evidence.

They may earn future additional Partial paths.

They do not retroactively make the conservative represented paths Complete.

---

# Architectural Result

CODEX-04 has so far expanded specialist Knowledge rather than rebuilding the
occurrence architecture.

No generic biological rule scripting engine was introduced.

No foreign cognition was imported.

No generative model owns occurrence truth.

Mission Control remains presentation/orchestration.

Authoritative State and Knowledge remain upstream.

Unknown remains distinct from impossible.

Brain first.

Model last.

---

# Exact Immediate Continuation Point

CODEX-04 remains active.

The next engineering task is:

**Perform a read-only current-source reconciliation of the Fonticulua genus,
using Fonticulua Campestris as the provisional first implementation candidate
only if the maintained specialist evidence still supports the existing audit
shape.**

Why Fonticulua is the next candidate:

- the current audit already records multiple ordinary environment-shaped
  occurrence rules;
- Fonticulua Campestris is recorded as a strong baseline candidate;
- its known shape fits existing atmosphere, body-class and gravity semantics;
- it does not currently depend on unresolved stellar, nebula, exact-system or
  parent-star-distance semantics;
- selecting it is based on evidence quality and architectural fit, not genus
  size alone.

Before changing production code:

1. verify HEAD and repository cleanliness;
2. recheck current Canonn / DSN / maintained empirical Fonticulua evidence;
3. reconcile the full Fonticulua shelf rather than trusting stale research
   wording blindly;
4. confirm the exact Campestris Codex identity and value from current
   repository truth;
5. confirm the supported Icy / Rocky-Ice and Argon baseline;
6. distinguish source-backed baseline conditions from empirical numeric
   refinements;
7. preserve every disagreement as provenance;
8. confirm no new evaluator primitive is required;
9. only then choose the smallest test-first production slice.

Fonticulua Campestris is a provisional candidate.

It is not pre-approved production truth.

BSR-08 remains blocked.

Do not manufacture calibrated biological probability.

Do not resurrect clipboard-per-waypoint navigation as the default route flow.

Brain first.

Model last.

Truth outranks fluency.

Unknown outranks invention.