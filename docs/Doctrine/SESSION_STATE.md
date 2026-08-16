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

`d33c0e8e070c88d86414631c9f32f3054f4a8f65`

Commit:

`feat: wire biological sweep closest query runtime`

Commander cognition/query checkpoint immediately beneath it:

`bc67872`

Commit:

`feat: answer biological sweep closest candidate`

Pure closest-candidate resolver checkpoint beneath that:

`63b3020`

Commit:

`feat: resolve biological sweep closest candidate`

System-position World Knowledge foundation beneath that:

`791a6df`

Commit:

`feat: establish system position knowledge`

Local and upstream were verified identical at the BSR-04 runtime checkpoint.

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

**735 / 735 GREEN / GIG**

BSR-04 Commander Understanding:

**1 / 1 GREEN / GIG**

BSR-04 CognitivePipeline:

**4 / 4 GREEN / GIG**

BSR-03 pipeline regression during BSR-04 verification:

**3 / 3 GREEN / GIG**

BSR-01 live restart acceptance:

**PASS**

BSR-02 candidate-capture live acceptance:

**PASS**

BSR-03 most-biosignals live acceptance:

**PASS**

BSR-04 closest-candidate live acceptance:

**PASS**

Observed Commander query:

> Which bio is closest to us?

Observed ARGUS reply:

> Praea Euq UC-J b0 A 1 is in our current system, so it's closest by system distance.

The accepted result is geometric star-system proximity.

It does not claim body-surface distance, metres, fewest jumps, fuel cost,
route feasibility or current reachability.

The active sweep remained read-only during the query.

Sweep Memory SHA-256 before and after:

`EF33B24DFC72BF08B63B82921473158811D7B4531F30C3DB2C9D2B486868B5D5`

StartedAtUtc before and after:

`2026-08-16T02:53:26.8496226+00:00`

Candidate membership before and after:

`673373496833|5`

Candidate count before and after:

`1`

Frontier journal and direct in-game evidence identify that candidate as:

`Praea Euq UC-J b0 A 1`

---

# Current Development Arc

Operation:

**BIOLOGICAL SWEEP / ROUTE GUIDANCE**

Completed slices:

- BSR-01 - Explicit Biological Sweep Directive;
- BSR-02 - Durable Sweep Candidate Capture;
- BSR-03 - Query: Most Biosignals;
- BSR-04 - Query: Closest Biological Candidate.

Status:

**COMPLETED THROUGH BSR-04**

Next slice:

BSR-05 - Ship Jump Capability

Status:

**PLANNED**

BSR-04 established deterministic star-system geometric proximity without
granting routing or navigation semantics.

Preserve:

    geometric proximity
        !=
    fewest jumps
        !=
    current reachability
        !=
    route strategy

Do not skip directly to NavRoute, external route providers, route optimization
or broad autonomous navigation.

BSR-05 must first determine what trustworthy ship-jump capability already exists
in the repository and what smallest additional model later route reasoning
actually earns.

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

BSR-04 is complete and live accepted.

The exact next engineering action is:

**read-only BSR-05 Ship Jump Capability repository reconnaissance.**

BSR-05 must begin by inspecting current repository evidence rather than
inventing a new ship-capability subsystem.

Reconnaissance must determine:

1. what current Loadout, ship, FSD and jump-range evidence already enters ARGUS;
2. which existing owner, if any, holds authoritative ship-capability facts;
3. which facts describe reported / rated maximum jump capability versus
   presently executable reachability;
4. which relevant fuel, cargo, mass, loadout, boost or transient conditions are
   currently known, Unknown or deliberately unmodelled;
5. what historical successful jumps can legitimately establish without treating
   them as proof that the same leg is currently executable;
6. what smallest deterministic capability model later route reasoning actually
   earns;
7. whether any new persistent Knowledge, sidecar, provider or abstraction is
   justified by concrete gain.

Do not implement NavRoute, external routing providers, route optimization,
fewest-jump planning, automatic destination selection or ship-control authority
during reconnaissance.

BSR-05 remains:

**PLANNED**

until reconnaissance establishes the truthful implementation boundary.

The Commander remains the protagonist.

Truth outranks fluency.

Unknown outranks invention.

Capability never automatically grants authority.

Brain first.

Model last.
