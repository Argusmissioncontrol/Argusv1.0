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

    641eb27
        feat: add sourced Recepta Conditivus occurrence rule

Full production commit:

    641eb27077d4ed3ce40bf241cb4889af91cebf2e

Production is intentionally local until continuity is sealed and pushed.

Known intentional untracked Commander evidence:

- ARGUS_SOURCE_BUNDLE.txt
- argus-live-console.txt
- cartography-manifest.csv
- cartography-mine.jsonl

Never use git add .

---

# Latest Verified Production Implementation

Recepta Conditivus is represented in production.

Production files:

- src/Argus.Core/Exobiology/ReceptaOccurrenceRules.cs
- tests/Argus.Core.Tests/Exobiology/ReceptaConditivusOccurrenceRulesTests.cs
- tests/Argus.Core.Tests/Exobiology/ReceptaOccurrenceRulesCoverageTests.cs

No new occurrence evaluator primitive was required.

Existing Recepta catalogue wiring was reused.

---

# Recepta Conditivus Production Boundary

Identity:

    $Codex_Ent_Recepta_03
    Recepta Conditivus
    14,313,700 Cr

Confidence:

    SpecialistReference

Coverage:

    Partial

Represented occurrence path:

    SulphurDioxide atmosphere
    + Icy body OR Rocky ice body
    + SurfaceGravityG < 0.27 G
    + MaximumInclusive = false

Not promoted:

- minimum gravity
- temperature
- pressure
- volcanism
- galactic region
- atmospheric-composition threshold
- CarbonDioxide primary-atmosphere branch
- Oxygen primary-atmosphere branch
- Rocky body
- stellar or variant context

Commander Warehouse:

    105 Frontier journals searched
    zero Conditivus matches

FieldCorroborated:

    NOT EARNED

---

# Current Verification Boundary

Genuine test-first RED:

    16 / 16 focused tests failed while Conditivus production was absent

Focused Conditivus GREEN:

    16 / 16 passed

Broad Recepta regression:

    GREEN / GIG

Complete Core regression:

    GREEN / GIG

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

    78 / 90 represented
    12 / 90 missing

Incomplete genera:

    Aleoida: 4 / 5 represented; 1 missing
    Clypeus: 2 / 3 represented; 1 missing
    Concha: 1 / 4 represented; 3 missing
    Electricae: 0 / 2 represented; 2 missing
    Frutexa: 6 / 7 represented; 1 missing
    Fumerola: 1 / 4 represented; 3 missing
    Recepta: 2 / 3 represented; 1 missing

Remaining 12 species:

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

Perform read-only CODEX-04 prioritization across the 12 missing original-Odyssey species when catalogue work resumes.

No next species is pre-approved.

Current non-deferred candidate field:

- Concha Renibus
- Fumerola Aquatis
- Fumerola Carbosis

A live ARGUS verification session may occur before the next CODEX-04 species slice without changing these truth boundaries.

Do not begin BSR-08 completion work while its occurrence-bias blocker remains active.

Brain first.

Model last.

Truth outranks fluency.

Unknown outranks invention.
