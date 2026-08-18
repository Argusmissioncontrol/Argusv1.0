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

`62f1bb8`

Commit:

`feat: add sourced Capillum Rocky-Ice occurrence path`

CODEX-03 has now completed and verified all five represented existing-rule
shelves:

- Bacterium;
- Fungoida;
- Osseus;
- Stratum;
- Tussock.

The documentation-only Tussock / CODEX-03 closure commit containing this
handover follows that implementation checkpoint.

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

**939 / 939 GREEN / GIG**

Focused CODEX-03 Tussock verification:

- **15 / 15** production Tussock species remain represented;
- Divisa sourced Galactic Centre exclusion: **6 / 6 GREEN / GIG**;
- Serrati sourced regional support: **7 / 7 GREEN / GIG**;
- Virgam sourced HMC / Water refinement: **6 / 6 GREEN / GIG**;
- Capillum sourced Rocky-Ice path: **6 / 6 GREEN / GIG**;
- complete Tussock regression: **36 / 36 GREEN / GIG**;
- forced test-project rebuild: **0 compiler warnings**;
- complete Windows solution: **GREEN / GIG**.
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
        ACTIVE NEXT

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

CODEX-03 is complete.

All five represented production occurrence shelves have completed
provenance-aware reconciliation:

- Bacterium: **13 / 13**;
- Fungoida: **4 / 4**;
- Osseus: **6 / 6**;
- Stratum: **8 / 8**;
- Tussock: **15 / 15**.

All represented occurrence rules remain `Partial`.

The final Tussock implementation checkpoint is:

`62f1bb8 - feat: add sourced Capillum Rocky-Ice occurrence path`

Final verified Tussock regression:

**36 / 36 GREEN / GIG**

Final verified Core regression:

**939 / 939 GREEN / GIG**

Forced test-project rebuild:

**0 compiler warnings**

Complete Windows solution:

**GREEN / GIG**

The next engineering task is:

**Begin CODEX-04 with a read-only entry reconciliation of the researched
missing-species occurrence field against the current post-CODEX-03 production
model.**

CODEX-04 owns missing-species / missing-occurrence-path population.

Before adding catalogue production records:

1. use the completed CODEX audit as the research/provenance source;
2. inspect the current post-CODEX-03 occurrence catalogue and condition shapes;
3. confirm the researched absent-species field still maps truthfully onto the
   current evaluator;
4. preserve every recorded source disagreement and Unknown boundary;
5. identify the smallest defensible first genus/species population slice;
6. keep new catalogue Knowledge data-oriented where the existing architecture
   supports it;
7. protect the first accepted population slice test-first;
8. do not introduce another occurrence framework merely because CODEX-04 is
   larger in catalogue breadth.

Important Tussock deferrals carried forward as research evidence include:

- Ventusa and Ignis temperature disagreement;
- Catena's unresolved "Galactic Central regions" exclusion semantics;
- Pennatis and Propagito `<195 K` source disagreement;
- the provenance-sensitive Tussock 0.27-g boundary;
- HMC/body-class observations not strong enough to justify broader automatic
  production expansion;
- Pennata, Albata, Caputus and Triticum regional/body leads not promoted merely
  to exhaust the empirical dataset.

BSR-08 remains blocked.

CODEX-03 completion removes represented-rule reconciliation as a blocker, but
CODEX-04 must still remove enough missing-catalogue bias for comparative
biological Judgement to be fair.

Do not manufacture calibrated biological probability.

Do not resurrect clipboard-per-waypoint navigation as the default route flow.

Brain first.

Model last.

Truth outranks fluency.

Unknown outranks invention.