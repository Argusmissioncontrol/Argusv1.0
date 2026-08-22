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

`48c3f03`

`feat: add sourced Recepta Umbrux occurrence rule`

Full production commit:

`48c3f034eb91c05e463d5acd9aa46c7601b2ef00`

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

`48c3f03`

`feat: add sourced Recepta Umbrux occurrence rule`

Production introduced exactly:

- `src/Argus.Core/Exobiology/ReceptaOccurrenceRules.cs`;
- Recepta shelf registration in `ExobiologyOccurrenceCatalogue`;
- focused Recepta Umbrux occurrence regression;
- Recepta shelf coverage regression.

No other Recepta species was bundled.

No new occurrence evaluator primitive was introduced.

---

# Current Verification Boundary

Recepta Umbrux test-first proof:

    genuine RED:
        15 / 15 focused Recepta tests failed while production was absent

    failure cause:
        no matching Umbrux occurrence rule existed
        Recepta shelf membership was empty

After production:

    focused Umbrux / Recepta:
        15 / 15 GREEN / GIG

    broad Recepta:
        15 / 15 GREEN / GIG

Complete Core regression:

    1430 / 1430 GREEN / GIG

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

    76 / 90 represented

Current original-Odyssey missing field:

    14 / 90

Current missing field by genus:

    Aleoida       1
    Clypeus       2
    Concha        3
    Electricae    2
    Frutexa       1
    Fumerola      3
    Recepta       2

Concha:

    1 / 4 represented
    incomplete

Fumerola:

    1 / 4 represented
    incomplete

Recepta:

    1 / 3 represented
    incomplete

Recepta Umbrux:

    REPRESENTED
    Partial
    SpecialistReference

---

# Recepta Umbrux Production Boundary

Identity:

    $Codex_Ent_Recepta_01
    Recepta Umbrux
    12,934,900 Cr

Confidence:

    SpecialistReference

Coverage:

    Partial

Exactly one represented ConditionSet:

    SulphurDioxide atmosphere

    Rocky body
        OR High metal content body
        OR Icy body
        OR Rocky ice body

    SurfaceGravityG <= 0.27 G inclusive

Explicitly not represented:

    minimum gravity
    temperature
    pressure
    atmospheric-composition threshold
    CarbonDioxide primary-atmosphere branch
    Oxygen primary-atmosphere branch
    volcanism
    region
    parent-star / variant relationship

Commander Warehouse reconnaissance was performed.

The available session evidence does not earn a FieldCorroborated promotion.

Therefore production confidence remains SpecialistReference.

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
current 76 / 90 represented field and 14 missing original-Odyssey species.**

Evaluate:

    capability gain
    source confidence
    architectural cost
    unresolved semantic dependencies
    catalogue-bias reduction

No next species is production-approved by this Umbrux closure.

Do not automatically select another Recepta species.

Do not select a deferred truth-canary merely to reduce the missing count.

CODEX-04 remains active.

BSR-08 remains blocked.

Brain first.

Model last.

Truth outranks fluency.

Unknown outranks invention.
