# ARGUS Session State

---

## Document Purpose

This document records one current engineering reality.

It is deliberately volatile.

Historical implementation belongs in Git history and specialist records.

---

# Current Repository State

Branch:

    feature/explorer-open-loop-continuity

Latest production implementation:

    be45df1
        feat: add sourced Clypeus Margaritus occurrence rule

Full production commit:

    be45df1e4cc1fdc568e5873331014c73f816ada3

Production is intentionally local until continuity is sealed and pushed.

Expected final state after continuity seal:

    local HEAD equals origin/feature/explorer-open-loop-continuity
    tracked tree clean
    index clean
    exactly four known Commander evidence files remain untracked

Known intentional untracked evidence:

- ARGUS_SOURCE_BUNDLE.txt
- argus-live-console.txt
- cartography-manifest.csv
- cartography-mine.jsonl

Never use git add .

---

# Latest Verified Production Implementation

Clypeus Margaritus is represented in production.

Production files:

- src/Argus.Core/Exobiology/ClypeusOccurrenceRules.cs
- tests/Argus.Core.Tests/Exobiology/ClypeusMargaritusOccurrenceRulesTests.cs
- tests/Argus.Core.Tests/Exobiology/ClypeusOccurrenceRulesCoverageTests.cs

No new occurrence evaluator primitive was required.

Existing Clypeus shelf and catalogue wiring were reused.

---

# Clypeus Margaritus Production Boundary

Identity:

    $Codex_Ent_Clypeus_02
    Clypeus Margaritus
    11,873,200 Cr

Confidence:

    SpecialistReference

Coverage:

    Partial

Represented ConditionSets:

    High metal content body
    + CarbonDioxide atmosphere
    + SurfaceTemperatureK > 190 K
    + SurfaceGravityG <= 0.27 G inclusive

    OR

    High metal content body
    + Water atmosphere
    + SurfaceTemperatureK > 190 K
    + SurfaceGravityG <= 0.27 G inclusive

Not promoted:

- minimum gravity 0.04 G
- empirical 0.276-G maximum
- empirical 197-K maximum
- pressure
- mandatory no-volcanism
- CarbonDioxideRich
- WaterRich
- Rocky body
- galactic region
- parent-star or stellar occurrence context

Commander Warehouse:

    105 Frontier journals searched
    0 Margaritus text hits
    0 CodexEntry matching lines
    0 ScanOrganic matching lines

FieldCorroborated:

    NOT EARNED

---

# Current Verification Boundary

Genuine test-first RED:

    20 / 20 focused tests failed while production was absent

Focused Margaritus:

    20 / 20 GREEN / GIG

Broad Clypeus regression:

    GREEN / GIG

Complete Core regression:

    1449 / 1449 GREEN / GIG

Authoritative Windows solution:

    GREEN / GIG
    0 warnings
    0 errors

git diff --check:

    GREEN / GIG

---

# Operation CODEX Current State

CODEX-04:

    ACTIVE

BSR-08:

    BLOCKED until occurrence-coverage bias is sufficiently reduced

Original Odyssey occurrence field:

    77 / 90 represented
    13 / 90 missing

Incomplete genera in the remaining field:

    Aleoida: 4 / 5 represented; 1 missing
    Clypeus: 2 / 3 represented; 1 missing
    Concha: 1 / 4 represented; 3 missing
    Electricae: 0 / 2 represented; 2 missing
    Frutexa: 6 / 7 represented; 1 missing
    Fumerola: 1 / 4 represented; 3 missing
    Recepta: 1 / 3 represented; 2 missing

Remaining 13 species:

- Aleoida Spica
- Clypeus Speculumi
- Concha Aureolas
- Concha Labiata
- Concha Renibus
- Electricae Pluma
- Electricae Radialem
- Frutexa Flabellum
- Fumerola Aquatis
- Fumerola Carbosis
- Fumerola Extremus
- Recepta Conditivus
- Recepta Deltahedronix

---

# Active Truth Deferrals

1. Clypeus Speculumi - parent-star-distance semantics or threshold unresolved; do not substitute DistanceFromArrivalLS.
2. Aleoida Spica - excluded-region breadth remains unresolved.
3. Frutexa Flabellum - negative-region breadth remains unresolved.
4. Electricae Pluma - qualifying stellar context remains unresolved.
5. Electricae Radialem - nebula-proximity semantics remain unresolved.
6. Concha Aureolas - atmosphere-source conflict remains unresolved.
7. Concha Labiata - temperature-source conflict remains unresolved.
8. Fumerola Extremus - volcanism-source conflict remains unresolved.
9. Recepta Deltahedronix - game or Codex discrepancy remains unresolved.

---

# Exact Next Action

Perform a read-only CODEX-04 remaining-field prioritization across the 13 missing original-Odyssey species.

No next species is pre-approved.

Current non-deferred candidate field:

- Concha Renibus
- Fumerola Aquatis
- Fumerola Carbosis
- Recepta Conditivus

Do not automatically select another Clypeus.

Do not bypass any active truth deferral.

Do not begin BSR-08 yet.

Brain first.

Model last.

Truth outranks fluency.

Unknown outranks invention.
