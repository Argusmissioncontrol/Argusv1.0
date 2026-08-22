# ARGUS Session State

---

## Document Purpose

This document records one current engineering reality.

It is deliberately volatile.

It tells the next Mission Control:

- where the repository is;
- what has actually been implemented;
- what has been verified;
- what remains unfinished;
- the exact immediate continuation point.

Historical implementation belongs in Git history and specialist records.

---

# Current Repository State

Branch:

`feature/explorer-open-loop-continuity`

Latest production implementation:

`4651428`

`feat: add sourced Fumerola Nitris occurrence rule`

The continuity-seal commit containing this file follows that production
checkpoint.

Its final Git hash cannot truthfully be embedded inside itself.

At resume, verify exact HEAD and upstream with:

`git log -3 --oneline --decorate`

and:

`git status --short`

Expected final handover condition after continuity commit and push:

    local HEAD == origin/feature/explorer-open-loop-continuity

    tracked:
        clean

    staged:
        clean

    untracked:
        exactly four known Commander evidence files

Known intentional untracked files:

- `ARGUS_SOURCE_BUNDLE.txt`
- `argus-live-console.txt`
- `cartography-manifest.csv`
- `cartography-mine.jsonl`

Do not use:

`git add .`

---

# Latest Verified Production Implementation

Production commit:

`4651428`

`feat: add sourced Fumerola Nitris occurrence rule`

Production introduced exactly:

- `src/Argus.Core/Exobiology/FumerolaOccurrenceRules.cs`;
- Fumerola shelf registration in `ExobiologyOccurrenceCatalogue`;
- focused Fumerola Nitris occurrence regression;
- Fumerola shelf coverage regression.

No other Fumerola species was bundled.

No new occurrence evaluator primitive was introduced.

---

# Current Verification Boundary

Fumerola Nitris test-first proof:

    genuine RED:
        15 / 15 focused Fumerola tests failed while production was absent

    failure cause:
        no matching Nitris occurrence rule existed
        Fumerola shelf membership was empty

After production:

    focused Nitris / Fumerola:
        15 / 15 GREEN / GIG

    broad Fumerola:
        15 / 15 GREEN / GIG

Complete Core regression:

    1415 / 1415 GREEN / GIG

Complete Windows solution build:

    GREEN / GIG
    0 warnings
    0 errors

`git diff --check`:

    GREEN / GIG

---

# Operation CODEX Current State

CODEX-01:

    COMPLETE

CODEX-02:

    COMPLETED TO THE EXTENT CURRENT IMPLEMENTATION HAS EARNED

CODEX-03:

    COMPLETE

CODEX-04:

    ACTIVE

CODEX-05+:

    NOT YET ACTIVE

BSR-08:

    BLOCKED UNTIL OCCURRENCE-COVERAGE BIAS IS SUFFICIENTLY REDUCED

Current original-Odyssey occurrence field:

    75 / 90 represented

Current original-Odyssey missing field:

    15 / 90

Current missing field by genus:

    Aleoida       1
    Clypeus       2
    Concha        3
    Electricae    2
    Frutexa       1
    Fumerola      3
    Recepta       3

Concha:

    1 / 4 represented
    incomplete

Fumerola:

    1 / 4 represented
    incomplete

Fumerola Nitris:

    REPRESENTED
    Partial
    SpecialistReference

---

# Fumerola Nitris Production Boundary

Identity:

    $Codex_Ent_Fumerolas_03
    Fumerola Nitris
    7,500,900 Cr

Confidence:

    SpecialistReference

Coverage:

    Partial

Exactly one represented ConditionSet:

    Nitrogen atmosphere

    Icy body

    nitrogen OR ammonia volcanism

    SurfaceGravityG <= 0.27 G inclusive

Explicitly not represented:

    Rocky-Ice body
    Rocky body
    Neon and other atmosphere families
    minimum gravity
    temperature
    pressure
    region
    material occurrence
    site-local fumarole placement

Commander Warehouse:

    105 Frontier journals searched
    zero Nitris evidence

Therefore:

    FieldCorroborated:
        NOT EARNED

Coverage remains Partial.

Unsupported represented-path misses remain Indeterminate rather than
invented biological impossibility.

---

# Active Truth Deferrals

Clypeus Speculumi:
    parent-star distance unresolved

Aleoida Spica:
    excluded-region family breadth unresolved

Frutexa Flabellum:
    exact negative-region breadth unresolved

Electricae Pluma:
    stellar occurrence context unresolved

Electricae Radialem:
    nebula proximity unresolved

Concha Aureolas:
    atmosphere-source conflict unresolved

Concha Labiata:
    temperature-source conflict unresolved

Fumerola Extremus:
    volcanism-source conflict unresolved

Recepta Deltahedronix:
    known game / Codex discrepancy unresolved

Do not implement a deferred rule merely because research exists.

Do not manufacture genus completeness.

---

# Exact Immediate Continuation Point

The next engineering task is:

**Perform a read-only CODEX-04 remaining-field prioritization against the
current 75 / 90 represented field and 15 missing original-Odyssey species.**

Evaluate:

    capability gain
    source confidence
    architectural cost
    unresolved semantic dependencies
    catalogue-bias reduction

No next species is production-approved by this Nitris closure.

Do not automatically select another Fumerola species.

Do not select a deferred truth-canary merely to reduce the missing count.

CODEX-04 remains active.

BSR-08 remains blocked.

Brain first.

Model last.

Truth outranks fluency.

Unknown outranks invention.
