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

Latest CODEX-03 production implementation checkpoint:

`61b69b2`

Commit:

`feat: add sourced Stabitis regional occurrence support`

CODEX-03 has completed and verified the Bacterium and Fungoida existing-rule
shelves.

The documentation-only Fungoida shelf closure commit containing this handover
follows that implementation checkpoint.

Its final Git hash cannot truthfully be embedded inside itself.
At resume, verify current HEAD with:

`git log -1 --oneline --decorate`

No production code is changed by the continuity closure.

Known intentional untracked root evidence files remain:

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

**883 / 883 GREEN / GIG**

Focused CODEX-03 Fungoida verification:

- **4 / 4** production Fungoida species present;
- Bullarum sourced Nitrogen refinement: **5 / 5 GREEN / GIG**;
- Stabitis sourced regional support: **6 / 6 GREEN / GIG**;
- all Fungoida regression: **17 / 17 GREEN / GIG**.
The complete Core suite and Windows solution are green at the Fungoida
CODEX-03 shelf-closure checkpoint.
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
        ACTIVE / BACTERIUM + FUNGOIDA SHELVES COMPLETE / OSSEUS NEXT

    CODEX-04:
        PLANNED AFTER CODEX-03

    CODEX-05+:
        later broad prediction, DSS narrowing and field verification

    BSR-08:
        BLOCKED until catalogue-coverage bias is sufficiently removed

CODEX-01 established the research/provenance audit.

CODEX-02 then investigated the six evidence/model needs earned by that audit and
implemented only the smallest representations supported by repository and
Frontier evidence.

---

# CODEX-02 Completed Capability

## Excluded atmosphere semantics

Implemented and regression protected.

Occurrence conditions may now express explicitly excluded atmosphere types
without enumerating every other atmosphere.

Missing authoritative atmosphere evidence remains Indeterminate.

Implementation checkpoint:

`4bafa2d`

## Excluded galactic-region semantics

Implemented and regression protected.

Occurrence conditions may express explicitly excluded galactic regions.

Galactic-region evidence is accepted only when it belongs to the same
`SystemAddress` as the evaluated body.

Partial occurrence coverage remains Partial.

Implementation checkpoint:

`603f9a0`

## Exact-system occurrence scope

Implemented and regression protected.

Occurrence conditions may require an exact authoritative `SystemAddress`.

The implementation reuses existing stable system identity.

No generic location framework was introduced.

Implementation checkpoint:

`db2658d`

## Stellar / parent relationship World Knowledge

Implemented and regression protected.

`StellarRelationshipKnowledge` retains bounded Frontier `Scan` evidence for:

- ordered `Parents` hierarchy;
- body `SemiMajorAxis` when supplied;
- stellar `StarType`;
- stellar `Luminosity`;
- stable `SystemAddress + BodyID` correlation.

It can resolve the nearest explicitly represented stellar ancestor when the
required Frontier evidence is actually known.

It does not invent missing parents or missing stellar scans.

It does not reinterpret `DistanceFromArrivalLS` as parent-star distance.

Implementation checkpoints:

- `c0e59ff` - factual World Knowledge owner;
- `2b7bd38` - relationship hardening;
- `74815df` - runtime composition and historical recovery.

The Knowledge remains separate from Commander State, planetary
`BodyEnvironmentKnowledge`, biological occurrence decisions and Judgement.

---

# Frontier Warehouse Evidence

CODEX-02 used the Commander's genuine Elite Dangerous journal archive as the
primary empirical warehouse for parent/stellar evidence.

Read-only reconnaissance covered:

- 105 journal files;
- 3,266 `Scan` events;
- 0 malformed matching lines.

The latest-body relationship audit found:

- 1,946 unique planetary bodies;
- 1,842 with an explicit stellar ancestor;
- 1,834 referenced stellar scans resolved;
- all 1,834 resolved stellar scans supplied `StarType`;
- all 1,834 supplied `Luminosity`;
- 702 bodies with immediate `Planet` parent;
- 699 parent planets resolved;
- all 699 resolved parent planets had `SemiMajorAxis`;
- all 699 agreed with the moon's represented stellar ancestor;
- 35 examples contained multiple represented stellar ancestors;
- 8 stellar references could not be resolved from retained scan evidence;
- 3 immediate planet parents could not be resolved.

Those incomplete cases are deliberate Unknown boundaries.

They are not permission to infer missing hierarchy.

---

# CODEX-02 Explicit Deferrals

CODEX-02 is complete without manufacturing unsupported biological semantics.

## Clypeus Speculumi

Authoritative parent/orbital evidence now has an ARGUS-owned factual home.

The biological parent-star distance rule remains unresolved.

The specialist threshold is disputed.

`DistanceFromArrivalLS` must not be substituted for parent-star distance.

No Speculumi hard occurrence condition was added.

## Electricae Pluma

Authoritative stellar context now has an ARGUS-owned factual home.

The qualifying biological stellar set remains disputed between specialist
sources.

No universal Pluma star list was invented.

## Electricae Radialem

Nebula proximity remains a legitimate specialist concept.

Available evidence does not establish a defensible universal numerical meaning
for "near a nebula".

No nebula radius, `NebulaKnowledge` owner or generic spatial framework was
introduced merely to make the requirement look complete.

Unknown outranks invention.

---

# Architectural Result

CODEX-02 did not replace the occurrence evaluator with a generic rules engine.

It did not collapse stellar facts into planetary environment Knowledge.

It did not make Mission Control authoritative game truth.

It did not give a generative model ownership of occurrence truth.

It added complexity only where concrete capability and evidence earned it.

Brain first.

Model last.

---

# Exact Immediate Continuation Point

CODEX-03 remains active.

Completed represented shelves:

- Bacterium: **13 / 13** reconciled;
- Fungoida: **4 / 4** reconciled.

The Fungoida shelf is complete:

- all four represented Fungoida rules remain `Partial`;
- Fungoida Setisis retains its conservative represented path and bounded
  Planet-A corroboration without new production refinement;
- Fungoida Bullarum gained one separately sourced Nitrogen / Rocky-Ice /
  no-volcanism alternative path;
- the existing Bullarum Argon / Argon-rich baseline and represented 0.27 g
  maximum were preserved;
- empirical Bullarum numeric extrema were not promoted into universal
  biological limits;
- both represented Fungoida Stabitis paths gained bounded positive regional
  support for Galactic Centre, Odin's Hold and Orion-Cygnus Arm;
- a known Stabitis region outside those supported regions remains unsupported,
  not disproven, because coverage remains `Partial`;
- Stabitis Argon / Argon-rich research was not promoted into production because
  the available specialist evidence did not provide a sufficiently aligned,
  independently supported condition path;
- Fungoida Gelata remains deliberately disputed and unchanged because specialist
  evidence disagrees over volcanism significance;
- Fungoida earned no new occurrence evaluator primitive;
- complete Fungoida regression is **17 / 17 GREEN / GIG**;
- complete Core regression is **883 / 883 GREEN / GIG**;
- complete Windows solution is **GREEN / GIG**.

The next engineering task is:

**Perform a read-only CODEX-03 reconciliation of the six represented Osseus
production rules against the completed specialist audit.**

For each represented Osseus rule:

1. locate the exact current production condition path;
2. locate its corresponding CODEX audit row and provenance;
3. classify it as:
   - keep as currently represented;
   - provenance-backed refinement candidate;
   - disputed / preserve without change;
4. preserve `Partial` semantics;
5. distinguish empirical observations from defensible biological boundaries;
6. identify whether existing condition shapes already express any earned
   refinement;
7. only then begin the smallest defensible test-first production checkpoint.

The completed specialist audit already records a direct temperature-source
disagreement for Osseus Fractus and Osseus Pellebantus.

Do not silently resolve that disagreement.

Do not begin CODEX-04 missing-species population.

Do not begin BSR-08 comparative biological Judgement.

Do not resurrect clipboard-per-waypoint navigation as the default route flow.

Brain first.

Model last.

Truth outranks fluency.

Unknown outranks invention.