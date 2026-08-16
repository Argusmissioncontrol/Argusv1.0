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

`afab1ce062f7fec6f13695da22a48342265cd943`

Commit:

`feat: resolve historical backtracking`

BSR-06 implementation checkpoints beneath it:

Historical traversal Knowledge:

`0abbcdaf2d04b69e344088ac57d5e675c953bbb1`

`feat: establish historical traversal knowledge`

Core runtime composition:

`15abb5e4a344c102c5071e252b9ec06228567aa6`

`feat: compose historical traversal runtime`

Mission Control startup recovery:

`eba44d4b24c071fd11624b38012874662d815d5b`

`feat: recover historical traversals at startup`

Historical backtracking resolver:

`afab1ce062f7fec6f13695da22a48342265cd943`

`feat: resolve historical backtracking`

BSR-06 - Shared Travel Graph / Backtracking is:

**COMPLETE AND GENUINE-JOURNAL ACCEPTED**

Implementation truth lives in the implementation checkpoints above.

The continuity checkpoint created after this reconciliation records handover
state rather than replacing implementation ownership.

Local and upstream were verified identical at the BSR-06 backtracking
implementation checkpoint.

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

Core regression:

**788 / 788 GREEN / GIG**

BSR-06 Historical Traversal Knowledge:

**17 / 17 GREEN / GIG**

BSR-06 runtime integration:

**6 / 6 GREEN / GIG**

BSR-06 Historical Backtrack Resolver:

**12 / 12 GREEN / GIG**

Genuine Frontier journal traversal recovery:

**PASS / GREEN / GIG**

Genuine Frontier historical backtracking:

**PASS / GREEN / GIG**

---

# Current Engineering State

The Biological Sweep / Route Guidance engineering arc is now:

**COMPLETED THROUGH BSR-06**

Completed accepted slices:

- BSR-01 - Durable Biological Sweep Directive;
- BSR-02 - Durable Biological Sweep Candidate Capture;
- BSR-03 - Biological Sweep Most Biosignals;
- BSR-04 - Biological Sweep Closest Candidate;
- BSR-05 - Ship Jump Capability;
- BSR-06 - Shared Travel Graph / Backtracking.

Next accepted slice:

- BSR-07 - On-Demand Known-Route Guidance.

BSR-07 remains:

**PLANNED**

---

# BSR-06 â€” Accepted Historical Travel Knowledge

`HistoricalTraversalKnowledge` now owns authoritative retained historical
traversal observations reconstructed from Frontier journal evidence.

Each fact records one observed directed traversal:

    FromSystemAddress
        ->
    ToSystemAddress

with:

- Frontier `JumpDist`;
- nullable `Taxi`;
- nullable `Multicrew`;
- nullable `BoostUsed`;
- observation timestamp.

The fact deliberately does not mean:

- the reverse direction was historically observed;
- the same leg is guaranteed presently executable;
- the leg is currently recommended;
- ARGUS has navigation authority.

`SystemPositionKnowledge` remains the owner of galactic coordinate truth.

Coordinates are not copied into traversal facts.

Frontier journals remain durable authority.

No BSR-06 travel sidecar or private route database was added.

---

# BSR-06 â€” Runtime Ownership

`CommanderBriefingService` owns `HistoricalTraversalKnowledge`.

At startup:

    JournalHistoryReader.ReadAllHistory()
        ->
    RecoverHistoricalTraversals(...)
        ->
    HistoricalTraversalKnowledge

During normal runtime:

    bounded overlapping journal history
        ->
    CommanderBriefingService.Build(...)
        ->
    HistoricalTraversalKnowledge.Observe(...)

Exact evidence replay is idempotent.

Each `Observe(...)` batch establishes its own historical origin continuity.

Origin is not silently carried across separate observation batches.

Mission Control performs orchestration only.

It does not own historical travel truth or backtracking reasoning.

---

# BSR-06 â€” Backtracking Semantics

`HistoricalBacktrackResolver` owns deterministic factual backtracking
interpretation.

A historical observed sequence:

    A -> B -> C -> D -> E

may support the reverse semantic backtrack:

    E -> D -> C

while every original directed `HistoricalTraversalFact` remains unchanged.

Preserve:

    reverse semantic leg
        !=
    reverse historical observation

The resolver follows the most recent contiguous historical sequence only.

It does not:

- perform general graph search;
- stitch unrelated old edges together;
- search alternative paths;
- optimize route length;
- use `NavRoute`;
- use an external route provider.

Current Frontier-reported ordinary `MaxJumpRange` from
`ShipJumpCapabilityKnowledge` gates each historical separation.

A leg fitting inside that rating means only:

**supported by the current reported ordinary rating**

It does not mean:

**guaranteed presently executable**

Current fuel-limited reachability remains unmodelled.

Historical neutron or other boost provenance remains historical evidence.

It does not grant present boosted capability.

---

# BSR-06 â€” Genuine Frontier Acceptance

Genuine journal recovery produced:

- historical traversal observations: `312`;
- distinct directed edges: `286`;
- unsafe origins: `0`;
- exact independent-oracle fact-set agreement: `True`;
- overlapping full `Build(...)` replay remained `312 -> 312`.

Current accepted Commander system during backtracking acceptance:

`Praea Euq UC-J b0`

SystemAddress:

`673373496833`

Current Frontier-reported ordinary maximum jump range:

`42.519173 ly`

ARGUS established a genuine historical backtrack from:

`Praea Euq UC-J b0`

to:

`HIP 64317`

Result:

- `IsKnownRoute=True`;
- `StopReason=None`;
- `12` reverse semantic legs.

Each reverse semantic leg retained its original opposite-direction historical
evidence.

The next historical edge was genuinely observed as:

`HIP 65660 -> HIP 64317`

Frontier evidence:

- `JumpDist=156.417 ly`;
- `BoostUsed=4`.

That separation exceeds the current reported ordinary rating.

When asked to backtrack farther to `HIP 65660`, ARGUS correctly returned:

- `IsKnownRoute=False`;
- `StopReason=BeyondReportedOrdinaryRange`;
- supported prefix: `12` legs ending at `HIP 64317`.

The neutron traversal remained historical evidence.

It did not become current ordinary capability.

BSR-06 is therefore genuine-history accepted.

---

# Architectural Boundaries Preserved

Continue to preserve:

    authoritative historical fact
        !=
    derived backtracking interpretation

    reverse backtrack direction
        !=
    reverse historical observation

    previously flown
        !=
    guaranteed currently flyable

    reported ordinary maximum
        !=
    current fuel-limited reachability

    historical boost provenance
        !=
    present boost capability

    known historical path
        !=
    route recommendation
        !=
    execution authority

    external provider
        !=
    ARGUS cognition

Other existing restraints remain active:

- selected Destination is not physical presence;
- `CommanderState.CurrentBodyId` lifecycle debt remains unresolved;
- remembered-location Memory remains distinct from Biological Sweep Memory;
- Status freshness remains bounded evidence;
- Broad Voice remains downstream;
- bounded Visual Observation remains deferred;
- external route providers do not own ARGUS cognition;
- no BSR capability grants automatic navigation or ship control.

The Commander remains the protagonist.

Capability never automatically grants authority.

---

# Exact Immediate Continuation Point

BSR-06 is complete and genuine-journal accepted.

The exact next engineering action is:

**read-only BSR-07 On-Demand Known-Route Guidance repository reconnaissance.**

BSR-07 representative meaning remains:

`Take me back there.`

Before implementation, reconnaissance must establish the smallest truthful
runtime boundary for using already-earned route/backtracking Knowledge on
explicit Commander request.

Inspect:

1. how the current language / Understanding path can represent an explicit
   request for known-route guidance;
2. how the requested destination is resolved to a bounded authoritative system
   identity rather than guessed;
3. how BSR-06 `HistoricalBacktrackResolution` can be consumed without moving
   route truth into Mission Control or Expression;
4. what component should own active waypoint-guidance progress;
5. how one next waypoint is established and exposed;
6. where Windows clipboard presentation belongs without making the clipboard
   authoritative state;
7. how authoritative `FSDJump` arrival advances an active guidance procedure;
8. how deviation, missing evidence, stale capability or an unavailable next leg
   fail closed;
9. what requires Judgement versus what remains deterministic procedure state;
10. whether any new abstraction, persistence or external provider actually
    passes the Gain Test.

Do not implement during reconnaissance:

- automatic Galaxy Map input;
- keyboard or mouse injection;
- automatic ship control;
- automatic destination selection;
- broad route optimization;
- `NavRoute` ownership merely because the sidecar exists;
- external routing providers without a concrete earned need.

BSR-07 is explicitly on demand.

The Commander chooses the destination and remains the pilot.

Truth outranks fluency.

Unknown outranks invention.

Capability never automatically grants authority.

Brain first.

Model last.