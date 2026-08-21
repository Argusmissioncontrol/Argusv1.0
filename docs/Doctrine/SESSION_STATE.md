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

`a06a937`

`feat: add sourced Concha Biconcavis occurrence rule`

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

`a06a937`

`feat: add sourced Concha Biconcavis occurrence rule`

Production introduced exactly:

- `src/Argus.Core/Exobiology/ConchaOccurrenceRules.cs`;
- Concha shelf registration in `ExobiologyOccurrenceCatalogue`;
- focused Biconcavis occurrence regression;
- Concha shelf coverage regression.

No other Concha species was bundled.

No new occurrence evaluator primitive was introduced.

---

# Current Verification Boundary

Concha Biconcavis test-first proof:

    genuine RED:
        15 / 15 focused Concha tests failed while production was absent

    failure cause:
        no matching Biconcavis occurrence rule existed
        Concha shelf membership was empty

After production:

    focused Biconcavis / Concha:
        15 / 15 GREEN / GIG

    broad Concha:
        15 / 15 GREEN / GIG

Complete Core regression:

    1400 / 1400 GREEN / GIG

Complete Windows solution build:

    GREEN / GIG

    0 warnings
    0 errors

    built:
        Argus.Core
        Argus.Core.Tests
        Argus.MissionControl
        Argus.EyePrototype

`git diff --check`:

    GREEN / GIG

Verification-harness note:

A temporary Mission Control PowerShell wrapper using `Start-Process -Wait`
remained blocked after the Windows solution build had already completed.

Captured build output independently proved:

    Build succeeded.
    0 Warning(s)
    0 Error(s)

This was a wrapper/process-wait issue, not an ARGUS build failure.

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

    74 / 90 represented

Current original-Odyssey missing field:

    16 / 90

Current missing field by genus:

    Aleoida       1
    Clypeus       2
    Concha        3
    Electricae    2
    Frutexa       1
    Fumerola      4
    Recepta       3

Current production occurrence shelves:

    Aleoida
    Bacterium
    Cactoida
    Clypeus
    Concha
    Fonticulua
    Frutexa
    Fungoida
    Osseus
    Stratum
    Tubus
    Tussock

Concha:

    1 / 4 represented

Concha Biconcavis:

    REPRESENTED
    Partial
    SpecialistReference

Concha complete:

    false

---

# Concha Biconcavis Production Boundary

Identity:

    $Codex_Ent_Conchas_04
    Concha Biconcavis
    19,010,800 Cr

Confidence:

    SpecialistReference

Coverage:

    Partial

Exactly one represented ConditionSet:

    Nitrogen

    Rocky body OR High metal content body

    SurfaceGravityG <= 0.27 G inclusive

Explicitly not represented:

    minimum gravity
    temperature
    pressure
    volcanism
    region
    stellar occurrence
    material occurrence

Do not widen the represented gravity ceiling to 0.275 G.

Do not turn the observed / empirical 42-52 K population into universal law.

Do not promote the conflicting BioScan pressure ceiling.

Commander Warehouse:

    105 Frontier journals searched
    zero Biconcavis evidence

Therefore:

    FieldCorroborated:
        NOT EARNED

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
current 74 / 90 represented field and 16 missing original-Odyssey species.**

Evaluate:

    capability gain
    source confidence
    architectural cost
    unresolved semantic dependencies
    catalogue-bias reduction

No next species is production-approved by this Biconcavis closure.

Do not automatically select another Concha species.

Do not select a deferred truth-canary merely to reduce the missing count.

CODEX-04 remains active.

BSR-08 remains blocked.

Brain first.

Model last.

Truth outranks fluency.

Unknown outranks invention.
