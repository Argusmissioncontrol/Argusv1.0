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

    e87b132
        feat: add sourced Renibus Aquatis and Carbosis occurrence rules

The continuity commit containing this document is the seal directly above production e87b132.

Known intentional untracked Commander evidence:

- ARGUS_SOURCE_BUNDLE.txt
- argus-live-console.txt
- cartography-manifest.csv
- cartography-mine.jsonl

Never use git add .

---

# Latest Verified Production Implementation

CODEX-04 added three sourced Partial occurrence rules in one verified production batch:

- Concha Renibus
- Fumerola Aquatis
- Fumerola Carbosis

Production commit:

    e87b132

Production/test files:

- src/Argus.Core/Exobiology/ConchaOccurrenceRules.cs
- src/Argus.Core/Exobiology/FumerolaOccurrenceRules.cs
- tests/Argus.Core.Tests/Exobiology/ConchaOccurrenceRulesCoverageTests.cs
- tests/Argus.Core.Tests/Exobiology/FumerolaOccurrenceRulesCoverageTests.cs
- tests/Argus.Core.Tests/Exobiology/ConchaRenibusOccurrenceRulesTests.cs
- tests/Argus.Core.Tests/Exobiology/FumerolaAquatisOccurrenceRulesTests.cs
- tests/Argus.Core.Tests/Exobiology/FumerolaCarbosisOccurrenceRulesTests.cs

No new occurrence-evaluator primitive was required.

Existing Concha and Fumerola catalogue wiring was reused.

---

# Three-Species Production Boundary

## Concha Renibus

Identity:

    $Codex_Ent_Conchas_01
    Concha Renibus
    4,572,400 Cr

Confidence:

    SpecialistReference

Coverage:

    Partial

Represented paths:

    CarbonDioxide atmosphere
    + Rocky body OR High metal content body
    + 180 K <= SurfaceTemperatureK <= 195 K
    + SurfaceGravityG <= 0.27 G

    OR

    Water atmosphere
    + Rocky body OR High metal content body
    + SurfaceGravityG <= 0.27 G

Not promoted:

- CarbonDioxideRich
- WaterRich
- Ammonia
- Methane
- minimum gravity
- pressure
- volcanism
- galactic region
- variant or material relationships

Commander Warehouse:

    105 Frontier journals searched
    zero Renibus matches

FieldCorroborated:

    NOT EARNED

## Fumerola Aquatis

Identity:

    $Codex_Ent_Fumerolas_04
    Fumerola Aquatis
    6,284,600 Cr

Confidence:

    SpecialistReference

Coverage:

    Partial

Represented path:

    non-Helium atmosphere
    + Icy body OR Rocky ice body
    + water volcanism
    + SurfaceGravityG <= 0.27 G

Rocky-body breadth, temperature, pressure, minimum gravity, region, material and site-local placement remain unpromoted.

Commander Warehouse:

    105 Frontier journals searched
    zero Aquatis matches

FieldCorroborated:

    NOT EARNED

## Fumerola Carbosis

Identity:

    $Codex_Ent_Fumerolas_01
    Fumerola Carbosis
    6,284,600 Cr

Confidence:

    SpecialistReference

Coverage:

    Partial

Represented path:

    non-Helium atmosphere
    + Icy body OR Rocky ice body
    + carbon-dioxide OR methane volcanism
    + SurfaceGravityG <= 0.27 G

Additional body/path breadth, temperature, pressure, minimum gravity, region, material and site-local placement remain unpromoted.

Commander Warehouse:

    105 Frontier journals searched
    zero Carbosis matches

FieldCorroborated:

    NOT EARNED

---

# Current Verification Boundary

Genuine test-first batch RED:

    42 / 42 focused tests failed while all three production rules were absent

Focused batch GREEN:

    42 / 42 passed

Broad Concha / Fumerola regression:

    GREEN / GIG

Complete Core regression:

    GREEN / GIG

Authoritative Windows solution:

    GREEN / WARNING-CLEAN / GIG

git diff --check:

    GREEN / GIG

---

# Operation CODEX Current State

CODEX-04:

    ACTIVE

BSR-08:

    BLOCKED until occurrence-coverage bias is sufficiently reduced

Original Odyssey occurrence field:

    81 / 90 represented
    9 / 90 missing

Incomplete genera:

    Aleoida: 4 / 5 represented; 1 missing
    Clypeus: 2 / 3 represented; 1 missing
    Concha: 2 / 4 represented; 2 missing
    Electricae: 0 / 2 represented; 2 missing
    Frutexa: 6 / 7 represented; 1 missing
    Fumerola: 3 / 4 represented; 1 missing
    Recepta: 2 / 3 represented; 1 missing

Remaining 9 species:

- Aleoida Spica
- Clypeus Speculumi
- Concha Aureolas
- Concha Labiata
- Electricae Pluma
- Electricae Radialem
- Frutexa Flabellum
- Fumerola Extremus
- Recepta Deltahedronix

There are no ordinary non-deferred CODEX-04 candidates remaining.

Every remaining missing species is an active truth-canary.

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

Conduct one read-only CODEX-04 truth-canary resolution campaign across the nine remaining missing species.

For each canary, determine whether current evidence now supports a conservative production boundary or whether the deferral must remain.

No remaining species is production-approved by this checkpoint.

Do not force 90 / 90 by converting unresolved evidence into invented game truth.

After the truth-canary campaign has reduced or characterized the remaining occurrence bias, reassess the BSR-08 blocker.

Brain first.

Model last.

Truth outranks fluency.

Unknown outranks invention.
