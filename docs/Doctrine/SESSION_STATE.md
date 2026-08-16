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

`3646cd1f32c86b5c486a4954a0ef8f4a2619f74e`

Commit:

`feat: integrate biological sweep memory runtime`

Local and upstream were verified identical.

Tracked working tree was clean after live acceptance.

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

**696 / 696 GREEN / GIG**

BSR-01 live restart acceptance:

**PASS**

Elite Dangerous was completely off.

Accepted first start:

> Keep track of bios while we're out here.

ARGUS:

> Got it. I'll keep track of biological finds.

ARGUS was then closed completely and restarted.

Elite remained off.

Repeating the same semantic fixture produced:

> I'm already keeping track of biological finds.

Forensic verification proved:

- `biological-sweep.json` existed after the first start;
- durable Memory survived ARGUS restart;
- the original `StartedAtUtc` remained unchanged;
- the duplicate start did not rewrite the durable file.

---

# Current Development Arc

Operation:

**BIOLOGICAL SWEEP / ROUTE GUIDANCE**

Completed slice:

`BSR-01 - Explicit Biological Sweep Directive`

Status:

**COMPLETED**

Next slice:

`BSR-02 - Durable Sweep Candidate Capture`

Status:

**PLANNED**

Do not skip directly to routing, ship capability, NavRoute or external providers.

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

BSR-01 is complete.

The exact next engineering action is:

**read-only BSR-02 repository reconnaissance.**

The reconnaissance should determine:

1. how fresh `FSSBodySignals` / DSS biological evidence reaches
   `BiologicalSurveyKnowledge`;
2. what authoritative timestamps exist for relating evidence to
   `StartedAtUtc`;
3. how `SystemAddress + BodyID` candidate membership can be retained without
   copying biological truth;
4. whether candidate membership should be reconstructed, explicitly persisted,
   or use the smallest justified hybrid;
5. what repeated observations of the same body mean;
6. how restart recovery prevents pre-sweep biology becoming new sweep evidence;
7. how later queries resolve current authoritative World Knowledge for retained
   candidate identities.

BSR-02 remains:

**PLANNED**

until reconnaissance is complete and implementation begins.

Do not implement BSR-03 or later routing/query slices during BSR-02.

The Commander remains the protagonist.

Truth outranks fluency.

Unknown outranks invention.

Capability never automatically grants authority.

Brain first.

Model last.
