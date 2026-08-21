# ARGUS Session State

---

## Document Purpose

This document records one current engineering reality.

It is deliberately volatile.

It tells the next Mission Control:

- where the repository is;
- what has actually been implemented;
- what has been verified;
- what research/approval has completed;
- what remains unfinished;
- the exact immediate continuation point.

Historical implementation belongs in Git history and specialist records.

---

# Current Repository State

Branch:

`feature/explorer-open-loop-continuity`

Implementation / continuity checkpoint entering this handover:

`a32b1d1`

`docs: seal Clypeus Lacrimam production boundary`

The documentation-only Biconcavis handover commit containing this file follows
that checkpoint.

Its final Git hash cannot truthfully be embedded inside itself.

At resume, verify exact current HEAD and upstream with:

`git log -3 --oneline --decorate`

and:

`git status --short`

The expected final state after this handover is:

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

Latest production implementation commit:

`5c2b418`

`feat: add sourced Clypeus Lacrimam occurrence rule`

Subsequent commit:

`a32b1d1`

`docs: seal Clypeus Lacrimam production boundary`

No production code changed during:

- remaining-field prioritization;
- Concha Biconcavis current-source reconciliation;
- this Biconcavis approval handover.

---

# Current Verification Boundary

Clypeus Lacrimam production:

    focused:
        20 / 20 GREEN / GIG

    broad Clypeus filter:
        21 / 21 GREEN / GIG

    the extra broad-filter test is the pre-existing:
        ExobiologyGenusResolverRawIdentifierTests
        .Resolve_HistoricFrontierClypeusTypo_ReturnsClypeus

Complete Core regression:

    1385 / 1385 GREEN / GIG

Mission Control Windows build:

    GREEN / GIG

Those results are the current verified production baseline before introducing
Concha Biconcavis tests or production code.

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

    73 / 90 represented

Current original-Odyssey missing field:

    17 / 90

Current production occurrence shelves:

    Aleoida
    Bacterium
    Cactoida
    Clypeus
    Fonticulua
    Frutexa
    Fungoida
    Osseus
    Stratum
    Tubus
    Tussock

No Concha occurrence shelf exists yet.

---

# Work Completed Immediately Before This Handover

## Clypeus Lacrimam

The full Lacrimam chain is complete:

    current-source reconciliation
        ->
    production approval
        ->
    genuine test-first RED
        ->
    production implementation
        ->
    focused verification
        ->
    broad Clypeus verification
        ->
    complete Core regression
        ->
    Mission Control Windows build
        ->
    production commit
        ->
    continuity seal

Key commits:

`07afa0b`

`docs: approve Clypeus Lacrimam production path`

`5c2b418`

`feat: add sourced Clypeus Lacrimam occurrence rule`

`a32b1d1`

`docs: seal Clypeus Lacrimam production boundary`

Lacrimam production contract:

    SpecialistReference

    Partial

    Rocky

    CarbonDioxide OR Water

    SurfaceTemperatureK > 190 K

    SurfaceGravityG <= 0.27 G

Clypeus is:

    1 / 3 represented

Clypeus complete:

    false

Clypeus Margaritus remains absent.

Clypeus Speculumi remains deferred behind parent-star-distance truth.

Do not flatten parent-star distance into `DistanceFromArrivalLS`.

---

# Remaining-Field Prioritization

A read-only CODEX-04 prioritization derived the current field directly from
production code.

Verified:

    original Odyssey field:
        90

    represented:
        73

    missing:
        17

Missing by genus:

    Aleoida       1
    Clypeus       2
    Concha        4
    Electricae    2
    Frutexa       1
    Fumerola      4
    Recepta       3

Concha Biconcavis was selected as the next current-source target because it:

    opens a completely absent genus

    reduces catalogue bias more than another same-genus addition

    has a comparatively clean maintained baseline

    requires no new evaluator primitive

    avoids current parent-star / stellar / nebula blockers

Selection did not constitute production approval.

---

# Concha Biconcavis Current-Source Reconciliation

Identity:

    $Codex_Ent_Conchas_04

    Concha Biconcavis

    19,010,800 Cr

Current production state:

    ABSENT

Concha occurrence shelf:

    ABSENT

Concha catalogue wiring:

    ABSENT

Sources fetched successfully on 2026-08-21:

    Canonn Research

    Deep Space Network

    EDMC-BioScan

Commander Warehouse:

    105 journals searched

    0 raw Biconcavis hits

    0 parsed hits

    0 CodexEntry anchors

    0 exact body keys

FieldCorroborated:

    NOT EARNED

The recon's static Canonn marker extraction reported eleven misses.

Direct current Canonn source inspection confirmed the underlying information was
present; this was extraction drift rather than missing research data.

Current maintained/source picture:

Deep Space Network:

    thin Nitrogen atmosphere

    maximum gravity 0.27 G

Current Canonn:

    Rocky 98%
    High Metal Content 2%

    Nitrogen

    no volcanism in recorded population

    observed temperature 42.76-51.84 K

    observed gravity 0.05-0.27 G

    no obvious regional preference

Current BioScan:

    Rocky / High Metal Content

    Nitrogen

    empirical 42-52 K

    empirical minimum gravity 0.053 G

    empirical maximum gravity 0.275 G

    empirical pressure ceiling

    no volcanism

BioScan's value for Biconcavis disagrees with ARGUS and current Canonn.

That value discrepancy does not redefine ARGUS's catalogue.

---

# Approved Biconcavis Test-First Production Contract

Status:

    APPROVED FOR TEST-FIRST PRODUCTION

Confidence:

    SpecialistReference

Coverage:

    Partial

Represent exactly one ConditionSet:

    AtmosphereTypes:
        Nitrogen

    PlanetClasses:
        Rocky body
        High metal content body

    SurfaceGravityG:
        maximum 0.27
        inclusive true

Do not represent:

    minimum gravity

    minimum temperature

    maximum temperature

    pressure

    volcanism

    positive region

    excluded region

    stellar occurrence

    material occurrence

Do not widen gravity to:

    0.275 G

Do not promote observed 42-52 K into universal biological truth.

Do not promote the conflicting BioScan pressure ceiling.

Do not claim FieldCorroborated.

Do not create a new evaluator primitive.

Do not bundle other Concha species.

Concha must remain incomplete.

---

# Known Important Deferrals / Truth Canaries

Aleoida Spica:

    excluded-region family breadth unresolved

Frutexa Flabellum:

    exact negative-region scope still requires defended semantics

Clypeus Speculumi:

    parent-star-distance semantics unresolved
    source threshold disagreement remains

Electricae Pluma:

    stellar-context truth unresolved

Electricae Radialem:

    nebula-proximity truth unresolved

Concha Aureolas:

    ammonia / nitrogen source conflict

Concha Labiata:

    temperature-source disagreement

Fumerola Extremus:

    volcanism-source conflict

Recepta Deltahedronix:

    known game / Codex discrepancy

Do not resolve truth canaries merely to increase catalogue completeness.

---

# Exact Immediate Continuation Point

BEGIN CONCHA BICONCAVIS TEST-FIRST PRODUCTION.

First action in the next Mission Control session:

1. Read the continuity package.
2. Verify branch, HEAD, origin and exact four-file untracked evidence set.
3. Inspect current repository structure before proposing files.
4. Inspect the nearest current first-species shelf and coverage-test conventions,
   especially Clypeus.
5. Establish a genuine RED for the approved Biconcavis contract while Concha
   production remains absent.
6. Do not write Concha production code until the RED is proven genuine.

Expected minimal production shape after RED:

    new:
        src/Argus.Core/Exobiology/ConchaOccurrenceRules.cs

    modified:
        src/Argus.Core/Exobiology/ExobiologyOccurrenceCatalogue.cs

    focused Biconcavis tests

    Concha coverage regression

Exact filenames and test count must be verified against the current repository
before writing them.

After production:

    focused Biconcavis GREEN

    broad Concha GREEN

    complete Core GREEN

    Mission Control Windows GREEN

    git diff --check GREEN

    exact-file production commit

    separate continuity seal

If the repository shape contradicts this handover:

    repository/tests win

    identify the conflict

    do not silently force the handover assumption onto current code

CODEX-04 remains active after Biconcavis.

Do not automatically choose the next Concha species afterward.

BSR-08 remains blocked until occurrence coverage is sufficiently deep.

Brain first.

Model last.

Truth outranks fluency.

Unknown outranks invention.
