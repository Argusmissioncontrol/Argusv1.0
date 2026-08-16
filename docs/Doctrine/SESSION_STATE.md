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

eature/explorer-open-loop-continuity

Current accepted implementation checkpoint:

ccaf99047d6986ce71cf9f3bde5eb98e26365797

Commit:

eat: wire biological sweep query runtime

Core cognition/query checkpoint immediately beneath it:

9db7cfd

Commit:

eat: answer biological sweep maximum signals

Pure factual comparison checkpoint beneath that:

951804a

Commit:

eat: resolve biological sweep maximum signals

The BSR-03 documentation handover is intentionally recorded above those
implementation checkpoints rather than pretending the documentation commit is
the implementation owner.

Local and upstream were verified identical before BSR-03 documentation
reconciliation.

Tracked product/document state was clean. The known root evidence files remain
deliberately untracked and must not be staged casually:

- ARGUS_SOURCE_BUNDLE.txt;
- rgus-live-console.txt;
- cartography-manifest.csv;
- cartography-mine.jsonl.

---
# Verification

Complete Windows solution:

**GREEN / GIG**

Core regression:

**713 / 713 GREEN / GIG**

BSR-01 live restart acceptance:

**PASS**

The active Biological Sweep directive remains durable across ARGUS restart and
preserves its original StartedAtUtc.

BSR-02 candidate-capture live acceptance:

**PASS**

The active sweep start remains:

2026-08-16T02:53:26.8496226+00:00

The genuine retained candidate remains:

673373496833|5

BSR-03 focused factual/cognition verification:

**PASS**

Regression-proven semantics include:

- only retained sweep candidates participate;
- authoritative body/count truth comes from BiologicalSurveyKnowledge;
- the highest known biological signal count is resolved deterministically;
- equal maximum counts remain a tie;
- unknown count is never treated as zero;
- known results with unresolved candidates remain explicitly incomplete;
- all-unknown comparison is unavailable;
- an empty candidate set remains distinct from missing candidate truth;
- the query leaves Judgement uninvolved;
- Expression receives already-resolved semantic truth rather than owning the
  comparison.

BSR-03 live acceptance:

**PASS / GREEN / GIG**

Observed Commander query:

> Which one had the most biosignals?

Authoritative Frontier journal and in-game evidence:

- stable body identity:
  673373496833|5;
- body:
  Praea Euq UC-J b0 A 1;
- biological signal count:
  5.

ARGUS returned the same retained body and known count.

Durable Sweep Memory was verified byte-for-byte unchanged by the factual query.

SHA-256 before:

EF33B24DFC72BF08B63B82921473158811D7B4531F30C3DB2C9D2B486868B5D5

SHA-256 after:

EF33B24DFC72BF08B63B82921473158811D7B4531F30C3DB2C9D2B486868B5D5

StartedAtUtc before and after:

2026-08-16T02:53:26.8496226+00:00

Candidate count before and after:

1

The apparent Euq / Equ discrepancy seen during screenshot review was not a
product defect. Frontier journal evidence and direct in-game evidence both
confirm Praea Euq UC-J b0 A 1; the screenshot was initially misread during
review.

---
# Current Development Arc

Operation:

**BIOLOGICAL SWEEP / ROUTE GUIDANCE**

Completed slices:

- BSR-01 - Explicit Biological Sweep Directive;
- BSR-02 - Durable Sweep Candidate Capture;
- BSR-03 - Query: Most Biosignals.

Status:

**COMPLETED THROUGH BSR-03**

Next slice:

BSR-04 - Query: Closest Biological Candidate

Status:

**PLANNED**

Do not skip directly to routing, ship capability, NavRoute, external providers,
or broad autonomous navigation.

BSR-04 must first establish the truthful semantic meaning of "closest" from
authoritative coordinates while preserving:

closest by geometric distance != fewest jumps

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

BSR-03 is complete and live accepted.

The exact next engineering action is:

**read-only BSR-04 repository reconnaissance.**

BSR-04 owns:

Query: Closest Biological Candidate

Representative meaning:

> Which bio is closest to us?

Reconnaissance must determine, from current repository evidence:

1. which existing owner exposes authoritative galactic coordinates for the
   Commander's current system;
2. which existing owner exposes authoritative coordinates for systems
   containing retained Biological Sweep candidates;
3. how retained SystemAddress + BodyID membership maps to candidate-system
   identity without copying coordinate truth into Sweep Memory;
4. how unknown/missing coordinate truth is represented without guessing;
5. where geometric-distance comparison belongs in Cognition;
6. how equal geometric distances are represented without arbitrary tie-breaking;
7. how the result remains explicitly different from route planning, jump count,
   ship range, reachability and navigation authority;
8. whether the current repository already has sufficient coordinate truth before
   any new provider, sidecar, cache or abstraction is earned.

Do not implement NavRoute, routing, jump optimization, external providers or
ship-capability reasoning as part of reconnaissance merely because they may be
useful later.

---