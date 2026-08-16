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

`2e439a3d6b05c84c0ab4e1709d13a4431aebe1d9`

Commit:

`feat: wire biological sweep candidate capture runtime`

Core capability checkpoint immediately beneath it:

`6e33bbd2b262d7b3d342b67afb446a935c365b93`

Commit:

`feat: establish durable biological sweep candidate capture`

Local and upstream were verified identical before BSR-02 documentation
reconciliation.

Tracked working tree was clean.

Known deliberate untracked root evidence / research files remain:

- `ARGUS_SOURCE_BUNDLE.txt`;
- `argus-live-console.txt`;
- `cartography-manifest.csv`;
- `cartography-mine.jsonl`.

Do not casually stage these.

Do not use:

`git add .`

---
# Verification

Complete Windows solution:

**GREEN / GIG**

Core regression:

**704 / 704 GREEN / GIG**

BSR-01 live restart acceptance:

**PASS**

The active Biological Sweep directive remained durable across ARGUS restart,
preserved its original `StartedAtUtc`, and repeated semantic start remained
idempotent.

BSR-02 zero-candidate live startup acceptance:

**PASS**

Active sweep start:

`2026-08-16T02:53:26.8496226+00:00`

Read-only journal preflight found no qualifying biological evidence at or after
the sweep start.

ARGUS startup recovery then proved:

- historical biological World Knowledge did not contaminate the active sweep;
- zero candidates were captured;
- the legacy BSR-01 durable JSON remained byte-for-byte unchanged.

BSR-02 positive live + restart acceptance:

**PASS**

Genuine Frontier biological evidence produced durable sweep candidate:

`673373496833|5`

Forensic verification proved:

- the correct stable `SystemAddress + BodyID` identity entered Sweep Memory;
- the original `StartedAtUtc` remained unchanged;
- the candidate survived complete ARGUS restart;
- duplicate restart reconciliation did not rewrite durable state.

BSR-02 therefore satisfies its explicit completion requirement that candidate
tracking survive ARGUS restart.

The exact same-second boundary between Frontier journal timestamp precision and
ARGUS sweep-start precision remains unproven by live field evidence.

The deterministic implementation currently uses:

    ObservedAtUtc >= StartedAtUtc

Do not claim stronger clock-precision semantics than the evidence proves.

---
# Current Development Arc

Operation:

**BIOLOGICAL SWEEP / ROUTE GUIDANCE**

Completed slices:

- `BSR-01 - Explicit Biological Sweep Directive`;
- `BSR-02 - Durable Sweep Candidate Capture`.

Status:

**COMPLETED THROUGH BSR-02**

Next slice:

`BSR-03 - Query: Most Biosignals`

Status:

**PLANNED**

Do not skip directly to closest-body reasoning, routing, ship capability,
NavRoute or external providers.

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

The live acceptance created legitimate active runtime Memory at:

`%LOCALAPPDATA%\ARGUS\memory\biological-sweep.json`

Do not casually delete or rewrite it.

BSR-01 currently provides no Commander-facing end / clear operation.

Do not invent one opportunistically inside BSR-02.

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

BSR-02 is complete and live accepted.

The exact next engineering action is:

**read-only BSR-03 repository reconnaissance.**

BSR-03 owns:

`Query: Most Biosignals`

Representative meaning:

> Which one had the most biosignals?

Reconnaissance should determine:

1. how retained `SystemAddress + BodyID` sweep identities resolve into current
   authoritative `BiologicalSurveyKnowledge`;
2. which existing API exposes authoritative known biological signal count for a
   retained body;
3. how unknown or absent signal-count truth must be represented rather than
   guessed;
4. how equal maximum counts are represented without arbitrarily breaking ties;
5. where the semantic query belongs in Cognition without moving factual ranking
   into Expression or Mission Control;
6. how the result preserves exact body identity and known count;
7. how tests prove signal count is not misrepresented as rarity, monetary
   value, probability, guaranteed landing value or best overall opportunity.

BSR-03 remains:

**PLANNED**

until that repository reconnaissance is complete.

Do not implement BSR-04 or later routing/navigation slices during BSR-03.

The current active sweep and candidate `673373496833|5` are legitimate runtime
Memory and must not be reset merely to manufacture tests.

The Commander remains the protagonist.

Truth outranks fluency.

Unknown outranks invention.

Capability never automatically grants authority.

Brain first.

Model last.