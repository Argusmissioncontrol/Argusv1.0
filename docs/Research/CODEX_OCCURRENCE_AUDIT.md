# Operation CODEX - Exobiology Occurrence Audit

Status:

**CODEX-01 IN PROGRESS**

Repository checkpoint at audit start:

`a6259aa59702fbc25cece874cb7a3413d8c5613c`

`docs: define operation codex completion plan`

---

## Document Purpose

This document is the living research and coverage audit for Operation CODEX.

It owns:

- the covered-versus-missing occurrence matrix;
- source provenance used for occurrence Knowledge;
- known source disagreements;
- identified condition-model gaps;
- CODEX-01 audit conclusions;
- the evidence basis for future CODEX implementation slices.

It does not own:

- live Frontier observations;
- Commander field notes;
- authoritative current game State;
- Judgement;
- dialogue;
- implementation checkpoint state.

`EXOBIOLOGY_FIELD_LOG.md` remains the home for attributable field observations.

`SCAVENGER_RESEARCH.md` remains the broader specialist research mine and source
seed.

`SESSION_STATE.md` remains the volatile current engineering checkpoint.

`TODO.md` remains the owner of accepted work and ordering.

---

# Truth and Provenance Rule

Preserve:

    Frontier journal observation
        !=
    specialist community Knowledge
        !=
    environmental prediction
        !=
    DSS genus confirmation
        !=
    ScanOrganic species confirmation
        !=
    Judgement

Community occurrence material may be strong specialist Knowledge.

It must not be represented as live Frontier observation.

Known disagreements must remain visible.

Unknown outranks invention.

---

# Research Sources

## Existing ARGUS research seed

Elite Dangerous community species catalogue:

`https://elite-dangerous.fandom.com/wiki/Category:Species`

The existing SCAVENGER A8 research instructions identify this as a source for
species-level occurrence conditions.

## Commander-supplied cross-reference repositories

EliteDangerousCore:

`https://github.com/EDDiscovery/EliteDangerousCore`

EDDiscovery:

`https://github.com/EDDiscovery/EDDiscovery`

These are particularly useful for Frontier/Codex vocabulary, identifiers,
values and implementation cross-reference.

Do not treat EDDiscovery and EliteDangerousCore as two fully independent
biological sources where one directly consumes the other.

## Specialist occurrence cross-references

Deep Space Network occurrence conditions:

`https://ed-dsn.net/en/conditions-of-emergence-of-exobiological-species-on-planets-a-atmosphere-fine/`

Canonn / community Codex requirements material:

`https://docs.google.com/spreadsheets/d/1nV_UD_0kIxkWAHhAqvf62ILHpbYzdZpJ53CqPHn3qlA/`

Maintained prediction implementations may be inspected as empirical
cross-reference material where licence permits.

Do not copy third-party cognition or architecture.

Record source disagreements rather than silently choosing one.

---

# Live Repository Reconnaissance

Audit performed against:

`a6259aa59702fbc25cece874cb7a3413d8c5613c`

Current production occurrence shelves:

- Bacterium;
- Fungoida;
- Osseus;
- Stratum;
- Tussock.

Current represented occurrence-rule counts:

| Genus | Rules |
|---|---:|
| Bacterium | 13 |
| Fungoida | 4 |
| Osseus | 6 |
| Stratum | 8 |
| Tussock | 15 |
| **Total** | **46** |

Every current production occurrence rule remains:

`ExobiologyOccurrenceCoverage.Partial`

`CompleteGenusCoverage` is currently empty.

Therefore representation of a species does not currently mean ARGUS claims
exhaustive occurrence Knowledge for that species or genus.

---

# Working Biological Field

Current ARGUS genus identity supports:

- Aleoida;
- Bacterium;
- Cactoida;
- Clypeus;
- Concha;
- Electricae;
- Fonticulua;
- Frutexa;
- Fumerola;
- Fungoida;
- Osseus;
- Recepta;
- Stratum;
- Tubus;
- Tussock;
- Radicoida.

The established Odyssey field represented by the existing specialist/value
sources contains the following working species counts:

| Genus | Working species count | Current occurrence state |
|---|---:|---|
| Aleoida | 5 | ABSENT |
| Bacterium | 13 | REPRESENTED / AUDIT REQUIRED |
| Cactoida | 5 | ABSENT |
| Clypeus | 3 | ABSENT / SPECIAL CASES |
| Concha | 4 | ABSENT / SOURCE DISAGREEMENT EXISTS |
| Electricae | 2 | ABSENT / SPECIAL CONTEXT REQUIRED |
| Fonticulua | 6 | ABSENT |
| Frutexa | 7 | ABSENT |
| Fumerola | 4 | ABSENT |
| Fungoida | 4 | REPRESENTED / AUDIT REQUIRED |
| Osseus | 6 | REPRESENTED / AUDIT REQUIRED |
| Recepta | 3 | ABSENT |
| Stratum | 8 | REPRESENTED / AUDIT REQUIRED |
| Tubus | 5 | ABSENT |
| Tussock | 15 | REPRESENTED / AUDIT REQUIRED |
| **Original Odyssey field** | **90** | **46 represented / 44 absent** |
| Radicoida | 1 known special species | SPECIAL / SEPARATE AUDIT |

The counts above are a working audit baseline.

They are not architectural constants.

Future biology must not require changing a hard-coded assumption that there are
exactly this many organisms.

---

# Coverage Classification

Each species must end CODEX-01 in one of these states.

## ABSENT

No production occurrence rule exists.

## REPRESENTED / COARSE

ARGUS has one or more useful supported occurrence paths, but source-backed
conditions are known to be omitted or simplified.

## REPRESENTED / STRONG

The current ARGUS rule substantially represents the supported specialist
occurrence model.

This does not automatically mean `Complete`.

## DISPUTED / SPECIAL

One or more of the following applies:

- trusted sources disagree;
- observed game behaviour differs from Codex wording;
- a known rule appears bugged;
- occurrence requires unusual stellar or spatial context;
- confidence is insufficient for exhaustive coverage.

---

# Existing Condition Vocabulary

The current occurrence evaluator can already represent:

- allowed atmosphere types;
- allowed planet/body classes;
- minimum and maximum surface temperature;
- minimum and maximum surface gravity;
- minimum and maximum surface pressure;
- no volcanism;
- any volcanism;
- volcanism containing selected terms;
- minimum atmospheric constituent percentages;
- positive/allowed galactic-region restrictions;
- multiple AND conditions inside one occurrence path;
- multiple OR alternative occurrence paths;
- explicit missing-fact / Indeterminate semantics.

Do not replace this evaluator without concrete evidence that the existing model
cannot express the required capability.

---

# Evidence Not Currently Retained for Occurrence Prediction

Repository reconnaissance found no current production owner for:

- `DistanceFromArrivalLS`;
- planetary `Parents`;
- stellar `StarType`;
- stellar `Luminosity`;
- nebula proximity Knowledge.

A synthetic `StarType` value exists in a BodyEnvironmentKnowledge regression
test only to prove that star scans do not become planetary environment facts.

That boundary is correct.

Do not solve stellar occurrence requirements by collapsing star Knowledge into
`BodyEnvironmentFacts`.

---

# Candidate Condition-Model Gaps

These are research findings to verify during CODEX-01.

They are not automatically approved implementation.

## Excluded atmosphere types

Some specialist rules are more naturally represented as:

    any supported thin atmosphere
    EXCEPT selected atmosphere types

The current condition vocabulary only directly represents allowed atmosphere
lists.

Enumerating every possible allowed atmosphere may be brittle.

Investigate an explicit excluded-atmosphere condition.

## Excluded galactic regions

Current rules support positive allowed-region lists.

Some specialist occurrence rules are naturally expressed as:

    everywhere EXCEPT region X

Investigate explicit excluded-region semantics.

## Distance from arrival star

Clypeus Speculumi is reported with an additional minimum distance-from-arrival
condition.

Frontier Scan evidence can contain `DistanceFromArrivalLS`.

ARGUS does not currently retain this fact.

Verify source threshold and boundary semantics before implementation.

## Stellar context

Electricae Pluma is reported with stellar-type/luminosity context.

ARGUS currently owns no production stellar World Knowledge suitable for this
rule.

Verify the exact specialist rule before earning a stellar Knowledge concept.

## Nebula proximity

Electricae Radialem is associated with nebula proximity.

This is external spatial Knowledge, not a body-local environmental fact.

Verify source definitions and usable provenance before designing an owner.

## Exact-system restriction

Radicoida Unica is a special system-scoped biological case rather than a normal
generic atmosphere/body occurrence rule.

Represent this separately if the audit confirms that model.

---

# Known Disagreement / Irregularity Queue

Do not promote these rows to exhaustive `Complete` knowledge without resolving
or explicitly preserving the disagreement.

## Clypeus Speculumi

Special arrival-distance requirement exists.

Exact published/empirical threshold requires reconciliation.

## Concha Aureolas

Community material records a discrepancy between Codex-style atmosphere
description and observed occurrence behaviour.

Preserve the disagreement.

## Electricae Pluma

Stellar-context requirement appears unusual and has been described by community
research as imperfect or bug-prone.

Do not overclaim precision.

## Bacterium Tela

Community prediction material describes this species as difficult or irregular
to predict.

Do not force a falsely neat exhaustive rule merely to obtain Complete coverage.

## Fumerola

Occurrence paths depend heavily on volcanism and may contain empirically
incomplete branches.

Audit every species individually.

## Radicoida Unica

Newer special biology.

Keep separate from assumptions derived from the original Odyssey 90-species
field until occurrence, value and other specialist facts are independently
reconciled.

---

# Per-Species Matrix

Each audited species is classified as:

- `ABSENT`;
- `REPRESENTED / COARSE`;
- `REPRESENTED / STRONG`;
- `DISPUTED / SPECIAL`.

`REPRESENTED / STRONG` does not automatically mean
`ExobiologyOccurrenceCoverage.Complete`.

The matrix records specialist Knowledge and research disagreement.

It does not establish live organism presence.

---

## Batch 1 - Aleoida / Cactoida / Clypeus

Audit status:

**13 / 13 SPECIES RESEARCHED**

Production occurrence state at audit checkpoint:

**13 / 13 ABSENT**

No Aleoida, Cactoida or Clypeus occurrence shelf currently exists in production.

### Aleoida

| Species | Current state | Body class | Atmosphere | Temperature | Gravity | Pressure | Volcanism | Composition | Region | Stellar/spatial context | Source agreement | Proposed action |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| Aleoida Arcus | ABSENT | Rocky / HMC | Carbon Dioxide | DSN: 175-180 K | DSN: below ~0.27 g | Empirical minimum exists; not yet baseline | Canonn/BioScan: None | None represented | Everywhere | None established | Core conditions broadly agree; BioScan adds min gravity/pressure | Add provenance-backed rule; keep richer empirical refinements explicit |
| Aleoida Coronamus | ABSENT | Rocky / HMC | Carbon Dioxide | DSN: 180-190 K | DSN: below ~0.27 g | Empirical minimum exists; not yet baseline | Canonn/BioScan: None | None represented | Everywhere | None established | Core conditions broadly agree; BioScan adds min gravity/pressure | Add provenance-backed rule; keep richer empirical refinements explicit |
| Aleoida Gravis | ABSENT | Rocky / HMC | Carbon Dioxide | DSN: 190-195 K; BioScan extends to 197 K | DSN: below ~0.27 g | Empirical minimum exists; not yet baseline | Canonn/BioScan: None | None represented | Everywhere | None established | Upper temperature boundary differs | Add conservative supported path; preserve temperature disagreement |
| Aleoida Laminiae | ABSENT / DISPUTED | Rocky / HMC | Ammonia | BioScan: 152-177 K; DSN summary does not provide species band | DSN: below ~0.27 g | Empirical maximum exists; not yet baseline | No stable special requirement established | None represented | Canonn: Scutum-Centaurus Arm; BioScan mapping differs | None established | Regional sources disagree | Add only after region mapping is reconciled or explicitly Partial |
| Aleoida Spica | ABSENT / DISPUTED | Rocky / HMC | Ammonia | BioScan: 170-177 K; DSN summary does not provide species band | DSN: below ~0.27 g | Empirical maximum exists; not yet baseline | No stable special requirement established | None represented | Canonn: everywhere except Scutum-Centaurus Arm; BioScan mapping differs | None established | Regional sources disagree | Requires excluded-region support plus explicit disagreement handling |

### Cactoida

| Species | Current state | Body class | Atmosphere | Temperature | Gravity | Pressure | Volcanism | Composition | Region | Stellar/spatial context | Source agreement | Proposed action |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| Cactoida Cortexum | ABSENT | Rocky / HMC | Carbon Dioxide | DSN: 180-195 K; BioScan to 197 K | DSN: below ~0.27 g | Empirical minimum exists; not yet baseline | None | None represented | Orion-Cygnus Arm | None established | Region agrees; upper empirical temperature differs slightly | Add provenance-backed regional rule; preserve empirical refinements separately |
| Cactoida Lapis | ABSENT / DISPUTED | Rocky / HMC | Ammonia | BioScan: 160-177 K | DSN: below ~0.27 g | Empirical maximum exists; not yet baseline | No stable special requirement established | None represented | Canonn: Scutum-Centaurus Arm; BioScan: Sagittarius-Carina | None established | Direct regional disagreement | Do not choose a region silently; remain Partial pending reconciliation |
| Cactoida Peperatis | ABSENT / DISPUTED | Rocky / HMC | Ammonia | BioScan: 160-177 K | DSN: below ~0.27 g | Empirical maximum exists; not yet baseline | No stable special requirement established | None represented | Canonn: Norma / Outer Arm; BioScan: Scutum-Centaurus | None established | Direct regional disagreement | Do not choose a region silently; remain Partial pending reconciliation |
| Cactoida Pullulanta | ABSENT | Rocky / HMC | Carbon Dioxide | DSN: 180-195 K; BioScan to 197 K | DSN: below ~0.27 g | Empirical minimum exists; not yet baseline | None | None represented | Perseus Arm | None established | Core conditions and region broadly agree | Add provenance-backed regional rule; preserve richer empirical refinements |
| Cactoida Vermis | ABSENT / SPECIAL | Rocky / HMC baseline | Water baseline; empirical SO2 path also reported | No stable baseline species window | DSN: below ~0.27 g | Empirical SO2 path adds narrow pressure constraint | Canonn: None or Minor Water Magma; empirical paths distinguish Water volcanism | None represented | Everywhere | None established | Water baseline agrees; empirical SO2 path is additional and unusual | Represent strong Water path first; retain empirical SO2 branch as separately sourced Partial knowledge |

### Clypeus

| Species | Current state | Body class | Atmosphere | Temperature | Gravity | Pressure | Volcanism | Composition | Region | Stellar/spatial context | Source agreement | Proposed action |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| Clypeus Lacrimam | ABSENT | Canonn/BioScan: Rocky | Carbon Dioxide / Water | DSN: above 190 K for CO2 grouping; BioScan CO2 minimum 190 K | DSN/BioScan: below ~0.27 g | BioScan CO2 path has empirical minimum | Canonn: None; BioScan also has Water-volcanism path | None represented | Everywhere | None established | Canonn/BioScan body class agrees; DSN summary is broader | Add conservative Rocky paths; keep empirical pressure/Water-volcanism refinement explicit |
| Clypeus Margaritus | ABSENT | Canonn/BioScan: HMC | Carbon Dioxide / Water | DSN: above 190 K for CO2 grouping; BioScan CO2 190-197 K | DSN/BioScan: below ~0.27 g | BioScan CO2 path has empirical minimum | None | None represented | Everywhere | None established | Canonn/BioScan body class agrees; DSN summary is broader | Add conservative HMC paths; preserve empirical refinements |
| Clypeus Speculumi | ABSENT / DISPUTED / SPECIAL | Canonn/BioScan: Rocky | Carbon Dioxide / Water | DSN: above 190 K for CO2 grouping; BioScan CO2 190-197 K | DSN/BioScan: below ~0.27 g | BioScan CO2 path has empirical minimum | Canonn: None; BioScan also has Water-volcanism path | None represented | Everywhere | Parent-star distance requirement | Canonn: parent star >5 AU; DSN: >2500 ls; BioScan rule uses 2000.0 distance | Do not implement distance threshold or telemetry derivation until parent-star semantics are proven |

---

## Batch 1 Architecture Findings

### Excluded galactic region is now concretely earned

Aleoida Spica requires a naturally negative regional expression in the Canonn
research model:

    everywhere except Scutum-Centaurus Arm

The current occurrence evaluator only owns positive allowed-region lists.

This is a concrete CODEX-02 candidate.

It is not yet implementation approval.

### Clypeus Speculumi requires parent-star reasoning

Do not reduce the specialist requirement to:

    DistanceFromArrivalLS > threshold

The research requirement is expressed relative to the parent star.

Frontier body hierarchy and orbital evidence must be inspected before ARGUS
claims it can derive that fact truthfully.

Relevant concepts may include:

- body parent hierarchy;
- orbital semi-major axis;
- stellar parent identity;
- arrival-point distance only where proven equivalent.

No one telemetry field is pre-approved as the answer.

### Speculumi threshold remains disputed

Current source forms include:

- Codex/Canonn: parent-star distance greater than 5 AU;
- DSN summary: greater than approximately 2500 ls;
- maintained empirical BioScan rule: `distance = 2000.0`.

These must not be silently normalized into one authoritative threshold.

### Empirical pressure and minimum-gravity refinements remain separate

The maintained prediction implementation contains useful additional pressure,
minimum-gravity and sometimes volcanism constraints.

Those refinements are valuable corroborating evidence.

They are not automatically promoted above the broader specialist baseline.

CODEX must preserve provenance per path rather than blending different sources
into an apparently certain rule.

---

## Batch 1 Completion State

Aleoida:

**5 / 5 AUDITED**

Cactoida:

**5 / 5 AUDITED**

Clypeus:

**3 / 3 AUDITED**

Batch total:

**13 / 13 AUDITED**

Production implementation remains unchanged.

Next research batch should continue the per-species matrix rather than begin
catalogue population prematurely.

---
# CODEX-01 Exit Criteria

CODEX-01 is complete only when:

1\. every currently relevant species has a matrix row;
2\. all five existing production shelves have been audited;
3\. all currently absent genera have been enumerated;
4\. source provenance is recorded;
5\. known disagreements are recorded;
6\. every required environmental dimension is identified;
7\. each proposed new condition/evidence dimension has a concrete species rule
   that earns it;
8\. no production architecture has been expanded speculatively.

After CODEX-01:

    CODEX-02
        =
    only the evidence / condition-model extensions proven necessary by this
    audit

Then:

    CODEX-03
        =
    refine existing 46 represented occurrence rules

Then:

    CODEX-04
        =
    add the missing occurrence field

Then:

    CODEX-05+
        =
    broad prediction and DSS-narrowing regression

BSR-08 remains blocked until catalogue-coverage bias is sufficiently removed.

Brain first.

Model last.

Truth outranks fluency.

Unknown outranks invention.
