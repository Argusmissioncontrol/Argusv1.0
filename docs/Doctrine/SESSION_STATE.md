# ARGUS Current Session State

---

## Document Purpose

This document records the current volatile engineering checkpoint.

It should let a new Mission Control determine:

- where the repository is;
- what is actually implemented;
- what has been verified;
- what remains unfinished;
- what the exact next action is.

Truth outranks fluency.

Unknown outranks invention.

Brain first.

Model last.

---

# Current Repository Checkpoint

Branch:

`feature/explorer-open-loop-continuity`

Current accepted implementation checkpoint:

`a9600e4535d4e6801b6ab58d5975590f446c2254`

Commit:

`feat: wire ship jump capability runtime`

Ship Jump Capability Knowledge foundation immediately beneath it:

`48bcc126bbea67d52e401df732f738f1c273753d`

Commit:

`feat: establish ship jump capability knowledge`

BSR-05 is complete and genuine-journal accepted.

Implementation truth lives in the implementation checkpoints above.

The continuity checkpoint created after reconciliation records handover state.

Local and upstream were verified identical at the BSR-05 runtime checkpoint.

Tracked product state was clean before continuity reconciliation.

The known root evidence files remain deliberately untracked and must not be
staged casually:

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

Warnings:

**0**

Core regression:

**753 / 753 GREEN / GIG**

BSR-05 Ship Jump Capability Knowledge:

**13 / 13 GREEN / GIG**

BSR-05 runtime integration:

**5 / 5 GREEN / GIG**

BSR-05 genuine Frontier journal acceptance:

**PASS / GREEN / GIG**

Accepted recovered values:

    ARGUS_SHIP_ID=8
    ARGUS_SHIP_TYPE=mandalay
    ARGUS_RANGE=42.519173
    ARGUS_OBSERVED=2026-08-16T14:41:47.0000000+00:00
    ARGUS_CHANGED=2026-08-11T01:48:29.0000000+00:00

Accepted interpretation:

- newest genuine timestamped Loadout was recovered;
- ordinary Frontier `MaxJumpRange` is `42.519173 ly`;
- newer identical Loadout evidence advanced `ObservedAtUtc`;
- `ChangedAtUtc` remained at the last semantic change;
- historical `FSDJump` distance did not become ordinary capability truth;
- neutron / `JetConeBoost` history did not contaminate ordinary range;
- guaranteed present reachable distance remains Unknown.

Earlier Biological Sweep acceptance remains valid:

- BSR-01: **PASS**;
- BSR-02: **PASS**;
- BSR-03: **PASS**;
- BSR-04: **PASS**.

---
# Current Development Arc

Operation:

**BIOLOGICAL SWEEP / ROUTE GUIDANCE**

Completed slices:

- BSR-01 - Explicit Biological Sweep Directive;
- BSR-02 - Durable Sweep Candidate Capture;
- BSR-03 - Query: Most Biosignals;
- BSR-04 - Query: Closest Biological Candidate;
- BSR-05 - Ship Jump Capability.

Status:

**COMPLETED THROUGH BSR-05**

Next slice:

BSR-06 - Shared Travel Graph / Backtracking

Status:

**PLANNED**

BSR-05 established narrow authoritative Knowledge for Frontier-reported ordinary
maximum jump capability.

Preserve:

    ordinary reported maximum range
        !=
    transient boosted capability
        !=
    guaranteed present reachable distance
        !=
    route feasibility

BSR-06 may investigate historical travel Knowledge from authoritative jump
evidence.

Preserve:

    previously flown
        !=
    guaranteed currently flyable

Do not skip directly to BSR-07 guidance, NavRoute, external route providers,
route optimization, Galaxy Map automation or ship-control authority.

---
# BSR-01 Accepted Semantic Boundary

Biological Sweep is dedicated operational Memory.

Current durable state is intentionally minimal:

    ActiveSweep
        +
    StartedAtUtc

Presence of the record means a sweep is active.

Runtime storage:

`%LOCALAPPDATA%\ARGUS\memory\biological-sweep.json`

Repeated start is idempotent.

The original start time is preserved.

Persistence failure rolls semantic state back.

Biological Sweep is not:

- `CommanderObjective`;
- remembered-location Memory;
- return-location unfinished business;
- biological World Knowledge;
- navigation;
- ship capability.

Mission Control supplies capabilities.

Core Cognition owns semantic routing.

Expression owns wording only.

The accepted exact Commander phrase is a semantic fixture rather than permanent
command syntax.

Global Natural Language Law remains authoritative:

    flexible language
        !=
    flexible truth

The Crewmate Test remains authoritative.

---

# Biological World Knowledge Boundary

`BiologicalSurveyKnowledge` remains authoritative for biological world facts.

Biological Sweep Memory must not become a second owner of:

- signal counts;
- surveyed genera;
- environment;
- species identity;
- biological value;
- occurrence truth.

Stable body identity remains:

    SystemAddress
        +
    BodyID

BSR-02 may retain membership in the active sweep.

It must not copy biological truth merely for convenience.

---

# Historical Journal Test Opportunity

Existing Commander journal history contains real biological evidence useful for
later testing.

Some bodies were FSS / DSS surveyed while only part of their biological
organisms were subsequently sampled.

Preserve the distinction:

    biological signals reported
        !=
    biological organisms completed

Historical evidence predating the active sweep must not silently become part of
the current sweep merely because ARGUS can reconstruct it.

If historical replay is used for engineering acceptance, use a disposable
engineering/test boundary rather than corrupting real runtime Memory.

Unknown remains Unknown.

---

# Current Runtime Biological Sweep

Legitimate active runtime Memory exists at:

`%LOCALAPPDATA%\ARGUS\memory\biological-sweep.json`

Do not casually delete or rewrite it.

Current accepted sweep start:

`2026-08-16T02:53:26.8496226+00:00`

Current retained candidate membership:

`673373496833|5`

Current retained candidate count:

`1`

Authoritative body identity resolved from World Knowledge / Frontier evidence:

`Praea Euq UC-J b0 A 1`

Sweep Memory SHA-256 at BSR-04 live acceptance:

`EF33B24DFC72BF08B63B82921473158811D7B4531F30C3DB2C9D2B486868B5D5`

BSR-04 live acceptance proved the closest-candidate query did not rewrite this
Memory.

Sweep Memory owns operation membership.

It does not own biological facts or galactic coordinate truth.

There is still no accepted Commander-facing sweep end / clear operation.

If sweep termination becomes necessary for correct lifecycle semantics, earn and
document that capability explicitly.

---

# Existing Important Restraints

Continue to preserve:

- selected Destination is not physical presence;
- `CommanderState.CurrentBodyId` lifecycle debt remains unresolved;
- remembered-location Memory remains distinct from Biological Sweep;
- Status freshness remains bounded evidence;
- Broad Voice remains downstream;
- bounded Visual Observation remains deferred;
- external route providers do not own ARGUS cognition;
- no BSR capability currently grants automatic navigation or ship control.

---

# Exact Immediate Continuation Point

BSR-05 is complete and genuine-journal accepted.

The exact next engineering action is:

**read-only BSR-06 Shared Travel Graph / Backtracking repository reconnaissance.**

BSR-06 must begin with repository and genuine-journal evidence.

Determine:

1. how authoritative `FSDJump` evidence currently enters ARGUS;
2. whether any existing owner already retains historical travel;
3. what stable system identities exist for both ends of an actual jump;
4. whether existing `SystemPositionKnowledge` already owns all coordinate truth;
5. what `FSDJump.JumpDist` can truthfully establish about a flown leg;
6. what temporal/session boundaries prevent invented adjacency;
7. what neutron / jet-cone provenance can legitimately establish historically;
8. whether historical traversal evidence should be directional;
9. how BSR-05 ordinary reported capability may later constrain reasoning without
   becoming guaranteed present reachability;
10. whether any new persistent graph or sidecar passes the Gain Test.

Preserve:

    previously flown
        !=
    guaranteed currently flyable

and:

    known historical path
        !=
    current route recommendation
        !=
    execution authority

Do not implement during reconnaissance:

- BSR-07 waypoint guidance;
- clipboard guidance;
- NavRoute ownership;
- external route providers;
- route optimization;
- automatic destination selection;
- Galaxy Map automation;
- input injection;
- ship-control authority.

The Commander remains the protagonist.

Truth outranks fluency.

Unknown outranks invention.

Capability never automatically grants authority.

Brain first.

Model last.