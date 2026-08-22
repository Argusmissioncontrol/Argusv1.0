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
| Aleoida Laminiae | ABSENT / CURRENT SOURCES ALIGNED / PARTIAL CANDIDATE | Rocky / HMC | Ammonia | Current Canonn population: 152.00-176.66 K; current BioScan rule: 152-177 K | DSN summary: below ~0.27 g; current Canonn observations reach ~0.28 g; BioScan rule uses 0.276 g | Current Canonn observed maximum ~0.01334 atm; empirical, not promoted as universal | Current Canonn: volcanism insignificant; BioScan imposes no volcanism condition | None represented | Current Canonn: Orion-Cygnus Arm and Sagittarius-Carina Arm including Odin's Hold / Galactic Centre; current BioScan: `orion-cygnus` plus `sagittarius-carina` | None established | Current Canonn and BioScan now agree on the named regional families. The earlier CODEX-01 Scutum-Centaurus/BioScan disagreement is retained below as historical research evidence rather than current-source truth. Gravity and pressure boundaries remain provenance-sensitive. | Add a provenance-backed Partial path using existing ARGUS canonical regional precedent. Do not import BioScan's broader computational region-family expansion wholesale. Preserve the ~0.27/0.28-g edge and pressure extrema as non-universal evidence. |
| Aleoida Spica | ABSENT / CURRENT FAMILY DIRECTION ALIGNED / EXCLUSION SCOPE STILL PARTIAL | Rocky / HMC | Ammonia | Current Canonn population: 170.00-176.56 K; current BioScan rule: 170-177 K | DSN summary: below ~0.27 g; current Canonn observations reach ~0.28 g; BioScan rule uses 0.276 g | Current Canonn observed maximum ~0.01311 atm; empirical, not promoted as universal | Current Canonn: volcanism insignificant; BioScan imposes no volcanism condition | None represented | Current Canonn: NOT Orion-Cygnus Arm or Sagittarius-Carina Arm; current BioScan: `!orion-cygnus-core` plus `!sagittarius-carina-core` | None established | Current Canonn and BioScan now agree on the negative named-family direction, superseding the earlier CODEX-01 Scutum-Centaurus disagreement as current-source truth. Exact canonical exclusion breadth remains unresolved because BioScan expands those families across many Codex region IDs while ARGUS deliberately uses narrower canonical region semantics. | Defer production until the exact excluded-region scope is defended. Do not copy BioScan's region-family expansion wholesale merely to complete Aleoida. |

#### CODEX-04 Aleoida regional source reconciliation - 2026-08-19

CODEX-04 rechecked the two disputed Aleoida regional rows against current
specialist sources before production population.

The CODEX-01 audit had recorded:

    Aleoida Laminiae:
        Canonn -> Scutum-Centaurus Arm
        BioScan -> differing mapping

    Aleoida Spica:
        Canonn -> everywhere except Scutum-Centaurus Arm
        BioScan -> differing mapping

That remains historical audit evidence, but it is no longer an accurate
description of the current specialist-source state.

Current Canonn Aleoida research reports:

    Laminiae:
        Orion-Cygnus Arm
        Sagittarius-Carina Arm
        including Odin's Hold and Galactic Centre

    Spica:
        NOT Orion-Cygnus Arm
        NOT Sagittarius-Carina Arm

Current EDMC-BioScan master independently expresses the same named-family
direction:

    Laminiae:
        regions = ['orion-cygnus', 'sagittarius-carina']

    Spica:
        regions = ['!orion-cygnus-core', '!sagittarius-carina-core']

Sources rechecked:

    Canonn Research:
    https://canonn.science/codex/aleoida-2/

    EDMC-BioScan current Aleoida rules:
    https://github.com/Silarn/EDMC-BioScan/blob/master/src/bio_scan/bio_data/rulesets/aleoida.py

    EDMC-BioScan region-family expansion:
    https://github.com/Silarn/EDMC-BioScan/blob/master/src/bio_scan/bio_data/regions.py

This reconciliation does not authorize ARGUS to copy BioScan's region-family
implementation.

ARGUS already owns narrower canonical GalacticRegion semantics and production
precedents.

For Laminiae, the aligned positive named-family evidence is sufficient to
proceed with a provenance-backed Partial CODEX-04 population path using those
existing ARGUS semantics.

For Spica, negative family direction is now corroborated, but exact exclusion
breadth remains unresolved because BioScan's computational `*-core` groups span
many Codex region IDs.

Spica therefore remains deferred rather than converting another project's
region grouping into authoritative ARGUS Knowledge.

Current numeric evidence also retains a gravity-edge disagreement:

    older DSN baseline:
        below approximately 0.27 g

    current Canonn populations:
        observations reaching approximately 0.28 g

    current BioScan:
        0.276 g maximum rule

Do not average those into an invented universal number.

Laminiae and Spica remain Partial Knowledge candidates.
### Cactoida

The Batch-1 statement above that Cactoida was absent from production is
historical evidence of the original CODEX-01 audit checkpoint.

The table below is the living current CODEX-04 specialist state after production
population through `740de23`.

| Species | Current state | Body class | Atmosphere | Temperature | Gravity | Pressure | Volcanism | Composition | Region | Stellar/spatial context | Source agreement | Current CODEX disposition |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| Cactoida Cortexum | REPRESENTED / PARTIAL / CURRENT REGION ALIGNED / NUMERIC DISAGREEMENT | Rocky / HMC | Carbon Dioxide represented; DSN also carries Carbon Dioxide-rich breadth | Represented 180-195 K; current Canonn 158.67-196.74 K; BioScan 180-197 K | Represented strict below 0.27 g; current Canonn reaches the edge; BioScan uses 0.276 g | Current Canonn/BioScan empirical pressure refinements remain unpromoted | Current Canonn/BioScan report None but this is not promoted as a universal requirement | None represented | Bounded Galactic Centre / Odin's Hold / Orion-Cygnus support: IDs 1, 4, 16 | No additional stellar/spatial requirement | Named regional direction aligns; temperature, atmosphere breadth, gravity and pressure evidence is not identical | KEEP represented Partial. Preserve the 158.67 K low-temperature canary, upper extensions, CarbonDioxideRich breadth and numeric refinements as evidence rather than replacement universal law. |
| Cactoida Lapis | REPRESENTED / PARTIAL / CURRENT SOURCES ALIGNED | Rocky / HMC | Ammonia | Represented 160-177 K | Represented strict below 0.27 g; current Canonn reaches about 0.28 g; BioScan uses 0.276 g | Current Canonn/BioScan empirical maxima remain unpromoted | Current Canonn calls volcanism insignificant; BioScan imposes no universal volcanism requirement | None represented | Bounded Galactic Centre / Odin's Hold / Sagittarius-Carina support: IDs 1, 4, 21 | None established | Current Canonn and BioScan agree on the named regional family | KEEP represented Partial. Do not import BioScan's full computational region-family expansion or normalize the gravity/pressure edges. |
| Cactoida Peperatis | REPRESENTED / PARTIAL / CURRENT SOURCES ALIGNED | Rocky / HMC | Ammonia | Represented 160-177 K | Represented strict below 0.27 g; current Canonn reaches about 0.28 g; BioScan uses 0.276 g | Current Canonn/BioScan empirical maxima remain unpromoted | Current Canonn calls volcanism insignificant; BioScan imposes no universal volcanism requirement | None represented | Bounded Galactic Centre / Odin's Hold / Inner and Outer Scutum-Centaurus support: IDs 1, 4, 9, 26 | None established | Current Canonn and BioScan agree on the named Scutum-Centaurus family direction | KEEP represented Partial. Preserve gravity/pressure edges and do not import the foreign computational family expansion. |
| Cactoida Pullulanta | REPRESENTED / PARTIAL / CURRENT REGION ALIGNED / NUMERIC EDGE | Rocky / HMC | Carbon Dioxide represented; DSN also carries Carbon Dioxide-rich breadth | Represented 180-195 K; current Canonn reaches 195.39 K; BioScan reaches 197 K | Represented strict below 0.27 g; BioScan uses 0.276 g | Current Canonn/BioScan pressure refinements remain empirical | Current Canonn/BioScan report None but this is not promoted beyond the represented conservative path | None represented | Bounded Galactic Centre / Ryker's Hope / Perseus support: IDs 1, 3, 30 | None established | Core body/atmosphere and named regional direction align; upper numeric boundary differs | KEEP represented Partial. CarbonDioxideRich and the 195.39 / 197 K extensions remain explicit unpromoted evidence. |
| Cactoida Vermis | REPRESENTED / PARTIAL / STRONG WATER BASELINE | Rocky / HMC Water baseline; BioScan also carries a separately modelled Rocky SO2 branch | Water represented; BioScan additionally models Sulphur Dioxide | No universal Water-path temperature restriction represented; current Canonn Water population spans about 160.04-449.99 K; BioScan SO2 branch uses 160-210 K | Represented strict below 0.27 g; current Canonn reaches about 0.28 g; BioScan Water paths use 0.276 g; SO2 branch has separate empirical gravity semantics | Current Water population and SO2 branch carry empirical pressure refinements | No universal volcanism requirement represented; Canonn calls volcanism insignificant while BioScan distinguishes None / Water-volcanism paths | None represented | No regional restriction represented; current Canonn reports no preference and BioScan carries none | None established | Strong Water occurrence core agrees; SO2 and volcanism branches remain separately sourced evidence | KEEP represented Partial. Preserve the Water baseline; do not infer WaterRich, a temperature rule, regional restriction or mandatory volcanism. Keep the SO2 branch available for later separately sourced Partial refinement. |

#### CODEX-04 Cactoida current-source reconciliation - 2026-08-19

CODEX-04 rechecked all five Cactoida species against the maintained specialist
source set before production population.

Sources:

    Canonn Research:
    https://canonn.science/codex/cactoida/

    Deep Space Network:
    https://ed-dsn.net/en/cactoida_en/

    EDMC-BioScan current Cactoida rules:
    https://github.com/Silarn/EDMC-BioScan/blob/master/src/bio_scan/bio_data/rulesets/cactoida.py

    EDMC-BioScan region-family expansion:
    https://github.com/Silarn/EDMC-BioScan/blob/master/src/bio_scan/bio_data/regions.py

The earlier CODEX-01 regional rows for Lapis and Peperatis became stale relative
to the maintained current source set.

Current Canonn and BioScan now align on:

    Lapis:
        Sagittarius-Carina family

    Peperatis:
        Scutum-Centaurus family

That current-source correction supersedes the earlier regional conflict as
current research truth without erasing the historical audit evidence.

ARGUS did not import BioScan's broad computational region-family maps.

ARGUS translated named specialist relationships through its own bounded
canonical GalacticRegion semantics.

Empirical temperature, gravity and pressure extrema remain observations and
refinements.

They are not automatically universal biological eligibility boundaries.

#### CODEX-04 Cactoida production boundary - 2026-08-19

Cactoida production population is now complete at the representation level:

**5 / 5 REPRESENTED / PARTIAL**

Accepted production checkpoints:

    04a8eba
        feat: add sourced Cactoida Lapis occurrence rule

    50beeee
        feat: add sourced Cactoida Peperatis occurrence rule

    d59aa77
        feat: add sourced Cactoida Pullulanta occurrence rule

    1775faf
        feat: add sourced Cactoida Cortexum occurrence rule

    740de23
        feat: add sourced Cactoida Vermis occurrence rule

Verification boundary:

    Vermis:
        14 / 14 GREEN / GIG

    Cactoida:
        66 / 66 GREEN / GIG

    Core:
        1047 / 1047 GREEN / GIG

    complete Windows solution:
        GREEN / GIG

    compiler warnings:
        0

No new occurrence evaluator primitive was required.

Representation completeness does not change epistemic coverage.

Every Cactoida rule remains:

`ExobiologyOccurrenceCoverage.Partial`

Therefore:

    unmatched represented path
        !=
    proven biological impossibility

and:

    5 / 5 represented
        !=
    genus Complete coverage

The Cactoida slice reduced catalogue absence bias without manufacturing
certainty.

Current original-Odyssey CODEX-04 bookkeeping after Aleoida and Cactoida:

    represented:
        55 / 90

    missing:
        35 / 90

Aleoida Spica remains deliberately deferred.

BSR-08 remains blocked.

The next CODEX-04 slice must again be selected by evidence quality and
architectural fit rather than genus size or pressure to complete a spreadsheet.

The provisional next investigation target is Fonticulua, with Fonticulua
Campestris as the first candidate to recheck against maintained current sources.

That is an investigation coordinate.

It is not implementation approval.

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
## Batch 2 - Concha / Electricae / Fonticulua

Audit status:

**12 / 12 SPECIES RESEARCHED**

Production occurrence state at audit checkpoint:

**12 / 12 ABSENT**

No Concha, Electricae or Fonticulua occurrence shelf currently exists in
production.

### Concha

| Species | Current state | Body class | Atmosphere | Temperature | Gravity | Pressure | Volcanism | Region | Stellar/spatial context | Source agreement | Proposed action |
|---|---|---|---|---|---|---|---|---|---|---|---|
| Concha Renibus | ABSENT / EMPIRICAL EXTENSIONS | DSN does not establish body class; BioScan uses Rocky / HMC | DSN: Carbon Dioxide or Water | DSN: CO2 path 180-195 K | DSN: <= ~0.27 g | Empirical paths add pressure limits | Empirical paths distinguish none / water / silicate / metallic | No stable regional restriction established | None established | Strong DSN baseline; BioScan contains additional Ammonia and Methane empirical paths | Represent strong DSN CO2/Water baseline first; keep additional empirical branches separately sourced and Partial |
| Concha Aureolas | ABSENT / DISPUTED | DSN does not establish body class; BioScan uses Rocky / HMC | DSN occurrence condition: Ammonia; DSN description says nitrogen-based | BioScan: 152-177 K | DSN: <= ~0.27 g | BioScan adds maximum pressure | No stable special requirement established | No stable regional restriction established | None established | Direct contradiction exists inside specialist source material | Preserve disagreement explicitly; do not mark Complete |
| Concha Labiata | ABSENT / DISPUTED | DSN does not establish body class; BioScan uses Rocky / HMC | Carbon Dioxide | DSN: below 190 K; BioScan: 150-200 K | DSN: <= ~0.27 g | BioScan adds minimum pressure | DSN baseline does not add volcanism; BioScan requires none | No stable regional restriction established | None established | Temperature boundary differs materially | Add conservative source-attributed path; preserve empirical disagreement |
| Concha Biconcavis | ABSENT | DSN does not establish body class; BioScan uses Rocky / HMC | Nitrogen | BioScan: 42-52 K empirical | DSN: <= ~0.27 g | BioScan adds maximum pressure | BioScan: none | No stable regional restriction established | None established | Baseline atmosphere/gravity agree; empirical model adds narrower environmental bounds | Add strong baseline with separately sourced empirical refinements |

### Electricae

| Species | Current state | Body class | Atmosphere | Temperature | Gravity | Pressure | Volcanism | Region | Stellar/spatial context | Source agreement | Proposed action |
|---|---|---|---|---|---|---|---|---|---|---|---|
| Electricae Pluma | ABSENT / DISPUTED / SPECIAL | Icy | DSN: Helium / Neon / Argon; BioScan currently represents Argon / Neon | BioScan adds gas-specific empirical ranges | DSN: <= ~0.27 g | BioScan adds Neon-path maximum pressure | No stable volcanism requirement established | No stable galactic-region restriction established | Parent-star requirement | Both sources require stellar context, but exact accepted star set differs | CODEX-02 must investigate stellar World Knowledge; do not encode an exhaustive star set yet |
| Electricae Radialem | ABSENT / SPECIAL | Icy | DSN: Helium / Neon / Argon; BioScan currently represents Argon / Neon | BioScan adds gas-specific empirical ranges | DSN: <= ~0.27 g | BioScan adds Neon-path maximum pressure | No stable volcanism requirement established | No stable galactic-region restriction established | Nebula proximity | Sources agree nebula context matters, but no sufficiently defended ARGUS proximity definition exists yet | CODEX-02 must investigate nebula spatial Knowledge and provenance before implementation |

### Fonticulua

The Batch-2 production-state statement above remains historical evidence of the
CODEX-01 audit checkpoint.

The table below is the living CODEX-04 current-source state after rechecking the
maintained Fonticulua sources on 2026-08-19.

| Species | Current state | Body class | Atmosphere | Temperature | Gravity | Pressure | Volcanism | Region | Stellar/spatial context | Current source agreement | CODEX-04 disposition |
|---|---|---|---|---|---|---|---|---|---|---|---|
| Fonticulua Segmentatus | REPRESENTED / PARTIAL / BODY-BREADTH DISAGREEMENT | DSN: Icy / Rocky Ice; current Canonn: Icy; current BioScan: Icy | DSN/BioScan: Neon / Neon-rich; current Canonn population: Neon | Current Canonn 50.23-74.67 K; BioScan 50-75 K; empirical | DSN max 0.27 g; current Canonn 0.25-0.28 g; BioScan 0.25-0.276 g | Current Canonn empirical range; BioScan uses empirical max 0.006 atm | Current Canonn: insignificant; BioScan: None | No defended restriction established | None required for occurrence | Strong Icy/Neon core. NeonRich has DSN + BioScan support; Rocky-Ice breadth remains DSN-only in the maintained species models. | Keep represented Icy + Neon/NeonRich + strict-below-0.27-g Partial path. Rocky-Ice and empirical numeric refinements remain provenance-only. |
| Fonticulua Campestris | REPRESENTED / PARTIAL / STRONG BASELINE | Icy / Rocky Ice across maintained sources | Argon across DSN, Canonn and BioScan | Current Canonn 50.00-158.73 K; BioScan 50-150 K; empirical | DSN max 0.27 g; current Canonn reaches 0.28 g; BioScan uses 0.027-0.276 g | Empirical only | No mandatory requirement | No restriction | None required for occurrence | Strong cross-source Argon + Icy/Rocky-Ice baseline. | Keep represented Argon + Icy/Rocky-Ice + strict-below-0.27-g Partial path. Numeric refinements remain provenance-only. |
| Fonticulua Upupam | REPRESENTED / PARTIAL / CANONN INTERNAL ATMOSPHERE FIELD CONFLICT | Icy / Rocky Ice across DSN/BioScan and current Canonn population | ARGUS production: ArgonRich only. DSN/BioScan: Argon-rich. Current Canonn prose says argon-rich while its structured atmosphere field says plain Argon. | Current Canonn 60.76-123.13 K; BioScan 61-125 K; empirical | DSN max 0.27 g; current Canonn 0.21-0.28 g; BioScan 0.209-0.276 g | Current Canonn empirical range; BioScan minimum 0.0175 atm | No mandatory requirement | No restriction | None required for occurrence | Two independent maintained sources support ArgonRich and Canonn prose agrees, while Canonn structured data conflicts. | Keep ArgonRich-only Partial path. Plain Argon remains unrepresented. Preserve the Canonn contradiction explicitly; do not treat Argon and ArgonRich as synonyms. |
| Fonticulua Lapida | REPRESENTED / PARTIAL / LIVE BIOFORGE OUTLIER TAIL PRESERVED | Icy / Rocky Ice across maintained sources | Nitrogen across maintained core evidence | Current Canonn 50.00-89.50 K; BioScan 50-81 K; empirical and not promoted | DSN max 0.27 g; BioScan 0.19-0.276 g; live Bioforge population remains concentrated around the ordinary sub-0.28-g range while the Amethyst aggregate carries an isolated 0.620059549-g extreme | Live Bioforge ordinary variant pressure maxima are dramatically below the Amethyst aggregate 1492.063913-atm extreme; no production pressure rule is promoted | No mandatory requirement | No defended restriction | None required for occurrence | Strong Nitrogen / Icy-Rocky-Ice core. The live Bioforge distribution makes the 0.62-g value an extreme-tail observation rather than evidence that the whole Lapida population follows a broad high-gravity model. Aggregate data cannot prove whether the gravity and pressure extrema belong to the same body. | Keep represented Nitrogen + Icy/Rocky-Ice + strict-below-0.27-g Partial path. Higher-gravity known cases remain Indeterminate, not impossible. Do not add a second empirical path or promote temperature, pressure, volcanism or region. |
| Fonticulua Fluctus | REPRESENTED / PARTIAL / BODY-BREADTH DISAGREEMENT | DSN: Icy / Rocky Ice; current Canonn/BioScan: Icy | Oxygen | Current Canonn 143.80-199.44 K; BioScan 143-200 K; empirical | DSN max 0.27 g; current Canonn 0.24-0.27 g; BioScan 0.235-0.276 g | Empirical refinements | No mandatory requirement | No defended restriction | None required for occurrence | Oxygen/Icy core aligns strongly; Rocky-Ice breadth remains DSN-only in maintained species models. | Keep represented Oxygen + Icy + strict-below-0.27-g Partial path. Rocky-Ice and empirical numeric refinements remain provenance-only. |
| Fonticulua Digitos | REPRESENTED / PARTIAL / ATMOSPHERE-BREADTH + GRAVITY DISAGREEMENT | Icy / Rocky Ice across maintained evidence | DSN: Methane / Methane-rich; current Canonn/BioScan: Methane | Current Canonn 82.71-108.60 K; BioScan 83-109 K; empirical | DSN max 0.27 g; current Canonn 0.03-0.06 g; BioScan 0.025-0.07 g | Empirical refinements | No mandatory requirement | No restriction | None required for occurrence | Strong Methane + Icy/Rocky-Ice core; MethaneRich remains DSN-only and empirical gravity is much narrower. | Keep represented Methane + Icy/Rocky-Ice + strict-below-0.27-g Partial path. MethaneRich and narrow empirical refinements remain provenance-only. |

#### CODEX-04 Upupam atmosphere-conflict autopsy - 2026-08-19

Repository truth:

    $Codex_Ent_Fonticulus_03
    Fonticulua Upupam
    5,727,600 Cr

The focused autopsy resolves the production decision without pretending the
source contradiction disappeared.

Deep Space Network and current EDMC-BioScan independently support:

    ArgonRich
        +
    Icy / Rocky-Ice

Current Canonn descriptive prose also says argon-rich.

The same Canonn source's structured atmosphere field instead says:

    Argon

ARGUS does not treat those tokens as synonyms.

The accepted Partial production path therefore represents:

    ArgonRich
        +
    Icy / Rocky-Ice
        +
    gravity strictly below 0.27 g

Plain Argon is deliberately not promoted.

The Canonn structured-field contradiction remains durable provenance.

Current Canonn 60.76-123.13 K / 0.21-0.28 g observations and BioScan
61-125 K / 0.209-0.276 g / approximately 0.0175-atm minimum-pressure
refinements remain empirical evidence.

They are not promoted into universal eligibility law.

No mandatory volcanism, region, stellar or spatial condition is earned.

No new occurrence evaluator primitive is required.
#### CODEX-04 Lapida gravity-outlier autopsy - 2026-08-19

Repository truth:

    $Codex_Ent_Fonticulus_04
    Fonticulua Lapida
    3,111,000 Cr

The maintained evidence retains a strong occurrence core:

    Nitrogen
        +
    Icy / Rocky-Ice

Deep Space Network supplies the conservative specialist ceiling:

    strictly below 0.27 g

Current EDMC-BioScan independently supports the same body/atmosphere direction
while representing an empirical gravity range of approximately:

    0.19 - 0.276 g

The live Canonn Bioforge query reproduces the apparent extreme recorded by the
current Canonn summary.

The Amethyst variant aggregate reports approximately:

    maximum gravity:
        0.620059549 g

    maximum pressure:
        1492.063913 atm

The live response also exposes population distributions rather than only those
extrema.

The returned population remains concentrated around the ordinary sub-0.28-g
range, and ordinary returned variant maxima are around the familiar 0.27-g
edge rather than the Amethyst extreme.

The Amethyst aggregate also contains a tiny number of noncanonical atmosphere
categories alongside its dominant Thin Nitrogen population.

That makes the extreme tail data-quality-sensitive evidence.

It does not prove that an individual record is malformed.

The Bioforge response is variant-level aggregate data.

It therefore does not establish that:

    the 0.620059549-g maximum

and:

    the 1492.063913-atm maximum

belong to the same underlying body observation.

ARGUS must not invent that association.

No direct Commander-owned Frontier Fonticulua Lapida observation was found in
the local journal Warehouse during this autopsy.

Production disposition:

    REPRESENT

with the conservative Partial path:

    Nitrogen
        +
    Icy / Rocky-Ice
        +
    gravity strictly below 0.27 g

Do not promote:

- a replacement 0.276-g or 0.62-g universal ceiling;
- a second high-gravity empirical occurrence path;
- temperature bounds;
- pressure bounds;
- mandatory volcanism;
- galactic-region restrictions.

The rule remains Partial.

Therefore a known body above the represented gravity ceiling becomes:

    Indeterminate

not:

    biologically impossible

Lapida earns no new occurrence primitive.

#### CODEX-04 Fonticulua current-source reconciliation - 2026-08-19

Sources rechecked:

    Canonn Research:
    https://canonn.science/codex/fonticulua/

    Deep Space Network:
    https://ed-dsn.net/en/fonticulua_en/

    EDMC-BioScan current Fonticulua rules:
    https://github.com/Silarn/EDMC-BioScan/blob/master/src/bio_scan/bio_data/rulesets/fonticulua.py

Current repository truth independently confirms:

    Fonticulua Campestris:
        $Codex_Ent_Fonticulus_02
        base value 1,000,000 Cr

and confirms that no Fonticulua occurrence shelf is yet composed into
`ExobiologyOccurrenceCatalogue`.

The current evaluator already owns every condition shape required by the
Fonticulua research field.

Fonticulua therefore still earns:

    new specialist catalogue Knowledge

not:

    a new occurrence framework

Campestris remains the smallest defensible first production slice because its
cross-source core is unusually clean:

    Argon
        AND
    Icy or Rocky-Ice body
        AND
    conservative specialist gravity boundary

No universal Campestris temperature, pressure, volcanism, region, stellar or
spatial condition is currently earned.

The exact 0.27-g comparator semantics must follow defended ARGUS/source
precedent rather than being guessed from typography.

Observed Canonn and BioScan temperature, gravity and pressure extrema remain
provenance-bearing empirical refinement evidence.

They are not automatically universal biological law.

Campestris is now approved as the first Fonticulua CODEX-04 implementation
candidate.

It remains Partial Knowledge.

---

## Batch 2 Architecture Findings

### Stellar World Knowledge is concretely earned for investigation

Electricae Pluma cannot be represented truthfully from body-local environment
alone.

The specialist occurrence model depends on the stellar parent context.

Current ARGUS production reconnaissance found no stellar World Knowledge owner
for `StarType` or `Luminosity`.

Do not place stellar facts inside `BodyEnvironmentFacts`.

CODEX-02 should inspect:

- authoritative star Scan evidence;
- stable stellar identity;
- parent relationship requirements;
- `StarType`;
- luminosity / luminosity-class evidence;
- whether the actual biological rule refers to the immediate parent star or
  another system-level stellar relationship.

No new stellar abstraction is approved until that ownership question is
resolved.

### Electricae Pluma remains disputed

Deep Space Network currently supports:

    A-type parent with luminosity class V or more
        OR
    Neutron star

and identifies additional bright/compact star classes as requiring
confirmation.

The maintained empirical predictor uses a broader, different parent-star set.

ARGUS must not silently merge those into an apparently authoritative list.

### Nebula proximity is concretely earned for investigation

Electricae Radialem requires nebula context.

This is not body-local environmental truth.

Current ARGUS production reconnaissance found no nebula spatial Knowledge owner.

The research sources do not yet give ARGUS a sufficiently defended universal
meaning for:

    near a nebula

CODEX-02 must determine:

- provenance for a nebula catalogue;
- spatial identity;
- coordinates or region representation;
- proximity threshold semantics;
- whether different nebula classes require different treatment.

Do not invent a numeric radius merely because another predictor has one.

### Fonticulua does not earn a new condition type

The broad Fonticulua model uses dimensions the current evaluator already knows:

- atmosphere;
- body class;
- gravity;
- temperature;
- pressure;
- volcanism where an empirical refinement requires it.

Its missing capability is catalogue Knowledge, not a new occurrence engine.

### Concha Aureolas remains a source-conflict canary

The specialist source itself contains conflicting atmosphere language.

This row is valuable because it proves the CODEX audit must preserve provenance
at species/path level.

Do not resolve the contradiction merely to make the catalogue neat.

---

## Batch 2 Completion State

Concha:

**4 / 4 AUDITED**

Electricae:

**2 / 2 AUDITED**

Fonticulua:

**6 / 6 AUDITED**

Batch total:

**12 / 12 AUDITED**

Cumulative audited original-Odyssey species:

**25 / 90 AUDITED**

Production implementation remains unchanged.

CODEX-02 now has two additional concrete evidence questions:

- stellar parent context;
- nebula proximity.

The per-species audit must continue before production catalogue population.

---
#### CODEX-04 Fonticulua production boundary - 2026-08-19

Fonticulua production population is now complete at the representation level:

**6 / 6 REPRESENTED / PARTIAL**

Accepted production checkpoints:

    439fec0
        feat: add sourced Fonticulua Campestris occurrence rule

    7af2467
        feat: add sourced Fonticulua Segmentatus occurrence rule

    08a2854
        feat: add sourced Fonticulua Fluctus occurrence rule

    7f971b8
        feat: add sourced Fonticulua Digitos occurrence rule

    fd6a553
        feat: add sourced Fonticulua Upupam occurrence rule

    b37ff08
        feat: add sourced Fonticulua Lapida occurrence rule

Boundary verification:

    Fonticulua:
        78 / 78 GREEN / GIG

    Core:
        1125 / 1125 GREEN / GIG

    complete Windows solution rebuild:
        GREEN / GIG

    compiler warnings:
        0

All six production occurrence records remain:

    Partial

Fonticulua genus Complete coverage remains:

    false

Therefore:

    six represented species
        !=
    exhaustive Fonticulua occurrence truth

Known source-sensitive evidence remains explicit rather than being normalized
away:

- Segmentatus Rocky-Ice body breadth;
- Fluctus Rocky-Ice body breadth;
- Digitos MethaneRich breadth and narrow empirical gravity population;
- Upupam's Canonn internal Argon versus ArgonRich conflict;
- Lapida's live Bioforge extreme-tail gravity / pressure aggregates;
- empirical temperature, gravity and pressure refinements throughout the genus.

The Upupam and Lapida focused autopsies above remain durable provenance.

The earlier Batch-2 and pre-production Fonticulua reconciliation statements
above are historical research checkpoints where they describe Fonticulua as
unrepresented or Campestris as the next production candidate.

They must not be read as the current implementation state after `b37ff08`.

Current implementation truth is the six-rule
`FonticuluaOccurrenceRules` production shelf.

No new occurrence evaluator primitive was introduced.

Current original-Odyssey working coverage after this boundary is:

    represented:
        61 / 90

    missing:
        29 / 90

Radicoida Unica remains separate from the original-90 arithmetic.## Batch 3 - Frutexa / Fumerola / Recepta

Audit status:

**14 / 14 SPECIES RESEARCHED**

Production occurrence state at audit checkpoint:

**14 / 14 ABSENT**

No Frutexa, Fumerola or Recepta occurrence shelf currently exists in
production.

### Frutexa

| Species | Current state | Body class | Atmosphere | Temperature | Gravity | Pressure | Volcanism | Region | Source agreement | Proposed action |
|---|---|---|---|---|---|---|---|---|---|---|
| Frutexa Acus | ABSENT / STRONG BASELINE | Rocky | Carbon Dioxide | DSN: below 195 K; BioScan: 146-197 K | DSN: <= ~0.27 g; BioScan narrower max | BioScan adds minimum | Canonn/BioScan: None | Orion-Cygnus Arm | Core atmosphere/body/region agree; empirical numeric boundaries differ slightly | Add provenance-backed regional path as Partial; retain empirical bounds separately |
| Frutexa Collum | ABSENT / DISPUTED REFINEMENT | Canonn/BioScan: Rocky / HMC; DSN: Rocky | Sulphur Dioxide | BioScan adds narrow empirical bands | DSN: <= ~0.27 g | BioScan adds maximum | No stable universal requirement | Everywhere | Rocky path agrees; HMC breadth is not represented consistently across sources | Add strong Rocky baseline; keep HMC empirical path separately sourced and Partial |
| Frutexa Fera | ABSENT / STRONG BASELINE | Rocky | Carbon Dioxide | DSN: below 195 K; BioScan: 146-197 K | DSN: <= ~0.27 g | BioScan adds minimum | Canonn/BioScan: None | Outer Arm | Core occurrence and region agree | Add provenance-backed Outer-Arm path as Partial |
| Frutexa Flabellum | ABSENT / NEGATIVE REGION | Rocky | Ammonia | BioScan: 152-177 K | DSN: <= ~0.27 g | BioScan adds maximum | No stable special requirement | Everywhere except Scutum-Centaurus Arm | Canonn and BioScan agree on excluded region | Requires excluded-region support; strong CODEX-02 evidence |
| Frutexa Flammasis | ABSENT / STRONG BASELINE | Rocky | Ammonia | BioScan: 152-177 K | DSN: <= ~0.27 g | BioScan adds maximum | No stable special requirement | Scutum-Centaurus Arm | Canonn and BioScan agree on region | Add provenance-backed regional path as Partial |
| Frutexa Metallicum | ABSENT / SOURCE BREADTH DIFFERENCE | HMC | DSN: Ammonia / Carbon Dioxide; Canonn also Water; BioScan additionally has small empirical Methane/Water paths | DSN: CO2 below 195 K; BioScan adds broader empirical ranges | DSN: <= ~0.27 g | BioScan adds path-specific bounds | Canonn: None; BioScan mostly None | Everywhere | HMC identity agrees; atmosphere breadth differs by source | Represent strong Ammonia/CO2 baseline first; keep Water/Methane additions source-attributed and Partial |
| Frutexa Sponsae | ABSENT / STRONG BASELINE | Rocky | Water | No stable baseline temperature band | DSN: <= ~0.27 g; BioScan has much lower empirical maximum | No stable baseline requirement | Canonn: None or Minor Water Magma; BioScan supports None or Water volcanism | Everywhere | Main occurrence agrees; empirical gravity is substantially narrower | Add Water/Rocky baseline with explicit alternative volcanism paths; retain narrower empirical gravity separately |

### Fumerola

| Species | Current state | Body class | Atmosphere | Temperature | Gravity | Pressure | Volcanism | Region | Source agreement | Proposed action |
|---|---|---|---|---|---|---|---|---|---|---|
| Fumerola Aquatis | ABSENT / SPECIAL / SOURCE BREADTH DIFFERENCE | DSN: Icy / Rocky Ice; Canonn and empirical paths also support Rocky | Canonn: any except Helium | Path-specific empirical ranges | DSN: <= ~0.27 g | Empirical paths add bounds | Water-based | Everywhere | Volcanism agrees; body-class breadth differs | Requires excluded-atmosphere support; encode source-backed Water-volcanism paths as Partial |
| Fumerola Carbosis | ABSENT / DISPUTED REFINEMENT | DSN: Icy / Rocky Ice; Canonn: Icy / Rocky; empirical paths vary | Canonn: any except Helium | Path-specific empirical ranges | DSN: <= ~0.27 g | Empirical paths add bounds | Carbon / Methane based | Everywhere | Volcanism family agrees; body-class/path breadth differs | Requires excluded-atmosphere support; preserve body-class disagreement per path |
| Fumerola Extremus | ABSENT / DISPUTED / SPECIAL | DSN: Rocky / HMC; Canonn also Rocky Ice; empirical paths vary | Canonn: any except Helium | Path-specific empirical ranges | DSN: <= ~0.27 g | Empirical paths add bounds | DSN/BioScan: Silicate / Iron-Metallic / Rocky; Canonn row reports ammonia/nitrogen-magma wording | Everywhere | Direct volcanism-source conflict | Do not normalize conflicting volcanism families; keep Partial and source-attributed |
| Fumerola Nitris | ABSENT / DISPUTED REFINEMENT | DSN: Icy / Rocky Ice; Canonn/BioScan: Icy | Canonn: any except Helium | Path-specific empirical ranges | DSN: <= ~0.27 g | Empirical paths add bounds | Nitrogen / Ammonia based | Everywhere | Volcanism agrees; Rocky-Ice breadth differs | Requires excluded-atmosphere support; keep body-class breadth explicitly Partial |

### Recepta

| Species | Current state | Body class | Primary atmosphere / composition | Temperature | Gravity | Pressure | Volcanism | Region | Source agreement | Proposed action |
|---|---|---|---|---|---|---|---|---|---|---|
| Recepta Conditivus | ABSENT / DISPUTED | DSN: Icy / Rocky Ice; Canonn: Rocky / Icy; BioScan paths broader | DSN/Codex: Sulphur Dioxide; Canonn/BioScan also CO2/Oxygen cases | BioScan adds path-specific ranges | DSN: <= ~0.27 g | BioScan adds path-specific bounds | Canonn: None; BioScan contains None and Water paths | Everywhere | Primary-atmosphere and body-class models differ | Preserve DSN SO2 baseline and separately sourced empirical composition paths; do not mark Complete |
| Recepta Deltahedronix | ABSENT / DISPUTED / BUGGED | DSN: Rocky / HMC; Canonn also Icy; BioScan paths vary | Codex/DSN: Sulphur Dioxide; Canonn explicitly marks CO2 occurrence as bugged; BioScan models CO2 and SO2 with SO2 component threshold | BioScan adds path-specific ranges | DSN: <= ~0.27 g | BioScan adds path-specific bounds | Mostly None; empirical Water path exists | Everywhere | Known game/Codex discrepancy | Preserve discrepancy explicitly; atmospheric composition machinery can represent empirical branch without redefining Frontier truth |
| Recepta Umbrux | ABSENT / DISPUTED REFINEMENT | DSN spans Rocky/HMC/Icy/Rocky Ice; Canonn and BioScan differ in detailed paths | Codex/DSN: Sulphur Dioxide; Canonn/BioScan also CO2 and Oxygen-related empirical paths | BioScan adds path-specific ranges | DSN: <= ~0.27 g | BioScan adds path-specific bounds | Path-dependent empirical treatment | Everywhere | SO2 relationship is strong; primary-atmosphere breadth differs | Add strong SO2 baseline as Partial; retain non-SO2 primary-atmosphere paths with explicit composition provenance |

---

## Batch 3 Architecture Findings

### Excluded atmosphere support is concretely earned

The Canonn occurrence model describes all four Fumerola species using an
atmospheric relationship equivalent to:

    any qualifying thin atmosphere
    except Helium

The current occurrence condition vocabulary supports allowed atmosphere lists
but not excluded atmosphere lists.

Enumerating every currently known non-Helium atmosphere would make the rule
depend on ARGUS knowing the complete atmosphere vocabulary.

CODEX-02 should therefore investigate a narrow:

    ExcludedAtmosphereTypes

condition.

This extension is now earned by multiple concrete species rather than by
architectural speculation.

### Excluded region support receives independent corroboration

Frutexa Flabellum is represented by Canonn and the maintained empirical model
as occurring everywhere except the Scutum-Centaurus Arm.

This independently corroborates the negative-region requirement already found
for Aleoida Spica.

CODEX-02 should prefer explicit excluded-region semantics over enumerating every
other galactic region.

### Recepta validates existing atmosphere-composition support

The maintained empirical Recepta model contains occurrence branches where the
primary atmosphere is not Sulphur Dioxide but a sulphur-dioxide constituent
threshold is represented.

ARGUS already owns:

    MinimumAtmosphereComponentPercent

with explicit Unknown handling.

Recepta therefore does not currently earn a new atmospheric-composition
condition type.

Before importing any empirical numeric threshold, CODEX must verify the source
unit and provenance.

### Recepta must preserve primary-atmosphere disagreement

Deep Space Network describes Recepta as sulphur-dioxide-atmosphere biology.

Canonn records observed Carbon Dioxide and Oxygen paths for some species while
retaining Sulphur Dioxide as the Codex atmosphere description.

The maintained empirical model attempts to reconcile some of those observations
through atmospheric constituent requirements.

ARGUS must preserve those as separately sourced specialist paths.

Do not rewrite the disagreement into a single invented biological law.

### Fumerola does not require a new volcanism mechanism

The current occurrence evaluator already supports:

- no volcanism;
- any volcanism;
- volcanism containing selected specialist terms.

That is sufficient in shape for the known Fumerola families.

The difficult part is specialist rule accuracy and source disagreement, not a
new volcanism engine.

### Fumerola Extremus remains a truth canary

Deep Space Network and the maintained empirical model associate Extremus with
silicate, iron/metallic or rocky volcanism.

The current Canonn requirements row reports different ammonia/nitrogen-magma
wording while noting the Codex itself describes an arbitrary preference.

Do not mark Extremus Complete merely to finish the catalogue.

---

## Batch 3 Completion State

Frutexa:

**7 / 7 AUDITED**

Fumerola:

**4 / 4 AUDITED**

Recepta:

**3 / 3 AUDITED**

Batch total:

**14 / 14 AUDITED**

Cumulative audited original-Odyssey species:

**39 / 90 AUDITED**

Production implementation remains unchanged.

CODEX-02 condition-model candidates now have repeated species evidence for:

- excluded atmosphere types;
- excluded galactic regions.

Existing atmospheric-composition and volcanism support remain adequate in
shape for the Batch-3 species.

The per-species audit must continue before production catalogue population.

---
## CODEX-04 Frutexa Current-Source Reconciliation - 2026-08-19

This section owns the living CODEX-04 Frutexa state.

Historical Batch-3 audit material remains preserved below as historical
evidence and must not be rewritten to appear current.

Current hard implementation checkpoint:

    2c5c4ad
        feat: add sourced Frutexa Collum occurrence rule

Previous Collum approval checkpoint:

    01452ed
        docs: approve Frutexa Collum production path

Verified Collum implementation boundary:

    original test-first RED:
        0 pass / 20 fail

    Collum:
        20 / 20 GREEN

    Frutexa coverage ownership:
        1 / 1 GREEN

    complete Frutexa:
        46 / 46 GREEN

    Core:
        1273 / 1273 GREEN / GIG

    full serial solution rebuild:
        GREEN

    compiler warnings:
        0

Current original-Odyssey working field:

    represented:
        68 / 90

    missing:
        22 / 90

Current Frutexa representation:

    2 / 7 represented

Frutexa epistemic Complete coverage:

    false

No new occurrence evaluator primitive was required.

### Frutexa Acus - REPRESENTED / FIELD CORROBORATED / PARTIAL

Identity:

    $Codex_Ent_Shrubs_02
    Frutexa Acus
    7,774,700 Cr

Implementation checkpoint:

    da8aef0

Represented conservative path:

    Rocky body
        +
    CarbonDioxide
        +
    temperature < 195 K
        +
    gravity <= 0.27 g

No regional occurrence condition is represented.

Commander Frontier evidence directly corroborates two exact Acus bodies in
canonical region 18 / Inner Orion Spur.

Those observations establish compatibility there rather than a universal
regional requirement.

### Frutexa Collum - REPRESENTED / SPECIALIST REFERENCE / PARTIAL

Identity:

    $Codex_Ent_Shrubs_07
    Frutexa Collum
    1,639,800 Cr

Implementation checkpoint:

    2c5c4ad

Confidence:

    SpecialistReference

Coverage:

    Partial

Exactly one conservative production path is represented:

    Rocky body
        +
    SulphurDioxide
        +
    gravity <= 0.27 g

Gravity maximum:

    0.27 g

Gravity maximum inclusive:

    true

No minimum gravity is represented.

No temperature condition is represented.

No pressure condition is represented.

No mandatory volcanism requirement is represented.

No galactic-region condition is represented.

No excluded-region condition is represented.

No stellar occurrence condition is represented.

Deep Space Network detailed Collum material supplies the maintained
species-level Rocky / SulphurDioxide / maximum-0.27-g baseline.

Current Canonn reports observed Collum population breadth of approximately:

    90% Rocky
    10% High Metal Content

Current EDMC-BioScan also contains a separately shaped HMC empirical path.

That HMC evidence remains explicit provenance.

High Metal Content is not represented as a production body class by this
Collum slice.

High Metal Content is also not declared impossible.

Because Collum coverage remains Partial, HMC nonmatches remain Indeterminate.

Empirical Canonn/BioScan temperature, pressure, minimum-gravity, approximately
0.276/0.28-g extensions and volcanism observations remain provenance rather
than promoted universal biological law.

Commander Frontier Warehouse reconciliation found:

    journals searched:
        105

    raw Collum token/name hits:
        0

    CodexEntry anchors:
        0

    exact Collum body keys:
        0

Therefore Collum remains SpecialistReference rather than FieldCorroborated.

Collum production is complete for this CODEX-04 slice.

### Remaining Frutexa selection result - Sponsae selected for focused disposition

Selection operation:

    read-only

Production approval created by the selection operation:

    none

Repository writes during the selection operation:

    none

Warehouse writes during the selection operation:

    none

Source set successfully refreshed:

    Canonn Research
    Deep Space Network
    EDMC-BioScan

EDMC-BioScan Frutexa source checkpoint:

    05ebd72dd0a94a29218723d8a5deb179b07f4d92
    2025-02-22
    Requirement updates / pass 6

Source retrieval represented by this selection decision:

    2026-08-19T22:28:14Z

Commander Warehouse searched:

    105 Frontier journals

Commander exact evidence for all four active candidates:

    Fera:
        0 raw hits
        0 CodexEntry anchors
        0 exact body keys

    Flammasis:
        0 raw hits
        0 CodexEntry anchors
        0 exact body keys

    Metallicum:
        0 raw hits
        0 CodexEntry anchors
        0 exact body keys

    Sponsae:
        0 raw hits
        0 CodexEntry anchors
        0 exact body keys

No active candidate earns FieldCorroborated confidence from this selection pass.

Selection ranking:

    1. Sponsae
    2. Metallicum
    3. Flammasis
    4. Fera

Flabellum remains deferred outside this ranking.

#### Why Sponsae is selected next

Deep Space Network supplies a maintained species-level Sponsae baseline:

    thin Water atmosphere
        +
    Rocky planet
        +
    maximum gravity 0.27 g

Current Canonn independently corroborates:

    Rocky body
    Water atmosphere

and reports current observed population values including:

    temperature:
        approximately 392.62-451.95 K

    gravity:
        approximately 0.04-0.06 g

    pressure:
        approximately 0.052855360-0.098688606 atm

    galactic-arm preference:
        No Preference

Current Canonn's fetched species page reports:

    Volcanism:
        Insignificant

Current EDMC-BioScan contains two Sponsae empirical paths.

Both use:

    Water
    Rocky body
    minimum gravity 0.04 g
    maximum gravity 0.056 g

The two empirical paths differ in volcanism treatment:

    None
        OR
    water-family volcanism

The BioScan gravity ceiling is substantially narrower than the maintained DSN
maximum.

ARGUS must not silently convert the observed/empirical approximately 0.056 g
population boundary into universal biological law.

The current Canonn temperature and pressure extrema are observations.

They do not automatically establish universal minimum or maximum occurrence
requirements.

No positive or excluded galactic-region requirement is earned by the current
Sponsae evidence.

No new occurrence evaluator primitive appears necessary for the likely
conservative shape.

The narrowest plausible future Partial production shape, if the focused
disposition approves it, is:

    Rocky
        +
    Water
        +
    maximum gravity 0.27 g

That shape is NOT production-approved by this selection seal.

#### Sponsae source wording that requires focused reconciliation

The frozen/historical Batch-3 audit row records older Canonn-oriented volcanism
wording equivalent to:

    None or Minor Water Magma

The freshly fetched current Canonn species page instead reports:

    Insignificant

Current EDMC-BioScan separately represents:

    None
        OR
    water-family volcanism

ARGUS must not silently rewrite these into one mandatory volcanism law.

The focused Sponsae disposition must explicitly determine whether volcanism
remains provenance-only.

The current evidence does not justify making mandatory no-volcanism or
mandatory water volcanism part of ARGUS production truth.

#### Why Metallicum ranks second

Metallicum has strong maintained HMC identity.

Deep Space Network supports:

    High Metal Content
        +
    Ammonia
        OR
    Carbon Dioxide

with:

    Carbon Dioxide temperature below 195 K
    maximum gravity 0.27 g

However, EDMC-BioScan adds separately shaped empirical Methane and Water paths.

A future Metallicum slice therefore requires deliberate branch and provenance
handling rather than one simple production condition set.

#### Why Flammasis ranks third

Flammasis has a strong environmental baseline:

    Rocky
        +
    Ammonia
        +
    maximum gravity 0.27 g

Current source evidence also attaches a positive Scutum-Centaurus relationship.

ARGUS already owns positive regional condition machinery.

The blocker is not architecture.

The blocker is defending the exact canonical ARGUS region-ID meaning before
making foreign region-family language authoritative production Knowledge.

#### Why Fera ranks fourth

Fera has a strong environmental baseline:

    Rocky
        +
    CarbonDioxide
        +
    temperature below 195 K
        +
    maximum gravity 0.27 g

Current Canonn and EDMC-BioScan attach Outer-family regional semantics.

ARGUS must not convert the foreign `outer` family directly into canonical
region truth.

The exact positive canonical region set therefore requires focused regional
research before production approval.

#### Frutexa Flabellum

Status:

    deferred

Reason:

    exact canonical breadth of the negative Scutum-Centaurus relationship
    remains unresolved

Existing ExcludedGalacticRegionIds capability does not itself settle that
semantic question.

### Frutexa Sponsae - REPRESENTED / PRODUCTION SEALED

Identity:

    $Codex_Ent_Shrubs_06
    Frutexa Sponsae
    5,988,000 Cr

Approval checkpoint:

    9124732
        docs: approve Frutexa Sponsae production path

Production checkpoint:

    c2622d0
        feat: add sourced Frutexa Sponsae occurrence rule

Production verification:

    Sponsae:
        20 / 20 GREEN

    Frutexa:
        66 / 66 GREEN

    Core:
        1293 / 1293 GREEN / GIG

    Mission Control:
        Linux Codespaces cross-build GREEN

Known Codespaces presentation limitation:

    the Windows App SDK XAML compiler for the Eye prototype may fail under
    Linux because the XAML compiler does not produce its Windows-targeted
    output.json.

That Linux-only XAML compiler failure is not treated as evidence of a Sponsae
Core regression.

Production disposition:

    REPRESENTED

Confidence:

    SpecialistReference

Coverage:

    Partial

Production ConditionSet:

    Rocky body
        +
    Water
        +
    gravity <= 0.27 g

Maximum gravity:

    0.27 g

Maximum inclusive:

    true

Not promoted:

    minimum gravity 0.04 g
    BioScan maximum gravity 0.056 g
    Canonn observed maximum gravity approximately 0.06 g
    temperature
    pressure
    mandatory no-volcanism
    mandatory water volcanism
    positive regions
    excluded regions
    stellar occurrence truth

No new evaluator primitive was added.

The dedicated Frutexa coverage regression now owns exactly:

    Frutexa Acus
    Frutexa Collum
    Frutexa Sponsae

Frutexa Complete coverage remains:

    false

Commander Warehouse:

    prior sealed 105-journal selection pass
    zero Sponsae exact body keys

Therefore the implemented confidence remains:

    SpecialistReference

not:

    FieldCorroborated

Partial coverage preserves:

    Indeterminate

outside the represented conservative path.

It does not manufacture:

    Impossible

Current CODEX-04 catalogue state:

    original Odyssey field:
        69 / 90 represented

    original missing:
        21 / 90

    Frutexa:
        3 / 7 represented

    Frutexa Complete:
        false

Remaining Frutexa candidates from the sealed earlier selection work:

    Metallicum
    Flammasis
    Fera
    Flabellum

Existing next-candidate ordering after Sponsae:

    Metallicum
        before
    Flammasis
        before
    Fera

Flabellum remains deferred pending defended exact canonical excluded-region
breadth for its negative Scutum-Centaurus direction.

### Frutexa Metallicum - REPRESENTED / PRODUCTION SEALED

Identity:

    $Codex_Ent_Shrubs_03
    Frutexa Metallicum
    1,632,500 Cr

Approval checkpoint:

    5bb09f3
        docs: approve Frutexa Metallicum production paths

Production checkpoint:

    5fd1eb8
        feat: add sourced Frutexa Metallicum occurrence rules

Production verification:

    Metallicum:
        24 / 24 GREEN

    Frutexa:
        90 / 90 GREEN

    Core:
        1317 / 1317 GREEN / GIG

    Mission Control:
        Linux Codespaces cross-build GREEN

Production disposition:

    REPRESENTED

Confidence:

    SpecialistReference

Coverage:

    Partial

Exactly two conservative production ConditionSets are represented.

#### Production ConditionSet A - Ammonia

    High metal content body
        +
    Ammonia
        +
    gravity <= 0.27 g

Gravity maximum:

    0.27 g

Maximum inclusive:

    true

Ammonia temperature requirement:

    NONE

#### Production ConditionSet B - Carbon Dioxide

    High metal content body
        +
    CarbonDioxide
        +
    temperature < 195 K
        +
    gravity <= 0.27 g

Gravity maximum:

    0.27 g

Maximum inclusive:

    true

Temperature maximum:

    195 K

Temperature maximum inclusive:

    false

The 195-K condition applies only to the represented CarbonDioxide path.

No new occurrence evaluator primitive was added.

#### Explicitly unpromoted evidence

The production rule does NOT promote:

    minimum gravity 0.04 g

    BioScan maximum gravity 0.276 g

    Canonn observed maximum gravity approximately 0.28 g

    BioScan Ammonia temperature envelope

    BioScan CarbonDioxide extension through 197 K

    Canonn aggregate temperature extrema as per-atmosphere law

    path-specific BioScan pressure bounds

    mandatory no-volcanism

    Methane production path

    Water production path

    positive galactic regions

    excluded galactic regions

    stellar class as occurrence truth

BioScan Methane and Water remain empirical-source breadth only.

The historical Batch-3 `Canonn also Water` statement remains preserved as
historical evidence.

It is superseded for current Metallicum planning by the focused 2026-08-20
species-level Canonn retrieval, which lists:

    Ammonia
    Carbon Dioxide

not Water.

#### Commander Warehouse

The sealed remaining-Frutexa selection searched:

    105 Frontier journals

For Metallicum it found:

    0 raw hits
    0 CodexEntry anchors
    0 exact body keys

Therefore:

    FieldCorroborated:
        NOT EARNED

    SpecialistReference:
        PRESERVED

#### Epistemic behavior

Coverage remains:

    Partial

Outside represented production paths:

    Indeterminate

not:

    Impossible

#### Catalogue state after production

Frutexa represented:

    4 / 7

Frutexa Complete:

    false

Original Odyssey field represented:

    70 / 90

Original Odyssey field missing:

    20 / 90

Current represented Frutexa:

    Acus
    Collum
    Metallicum
    Sponsae

Remaining Frutexa candidates from the sealed earlier selection work:

    Flammasis
    Fera
    Flabellum

Existing candidate order after Metallicum:

    Flammasis
        before
    Fera

Flabellum remains deferred pending defended exact canonical excluded-region
breadth for its negative Scutum-Centaurus direction.

### Frutexa Flammasis - REPRESENTED / PRODUCTION SEALED

Identity:

    $Codex_Ent_Shrubs_04
    Frutexa Flammasis
    10,326,000 Cr

Approval checkpoint:

    5e10e67
        docs: approve Frutexa Flammasis production path

Production checkpoint:

    b109fe8
        feat: add sourced Frutexa Flammasis occurrence rule

Test-first boundary:

    24 total
    1 passed
    23 failed

The single passing RED test was:

    Flammasis_ValueIdentityAndFrutexaCompletenessRemainCorrect

That test validates the pre-existing value-catalogue identity and
Frutexa Complete=false state and therefore does not depend on the
Flammasis occurrence rule.

The remaining 23 behavior tests failed while Flammasis was absent.

Therefore the test-first RED boundary is defended.

Production verification:

    Flammasis:
        24 / 24 GREEN

    Frutexa coverage:
        1 / 1 GREEN

    Frutexa:
        114 / 114 GREEN

    Core:
        1341 / 1341 GREEN / GIG

    Mission Control:
        Codespaces cross-build GREEN

Confidence:

    SpecialistReference

Coverage:

    Partial

Represented ConditionSet:

    Rocky body
        +
    Ammonia
        +
    gravity <= 0.27 g
        +
    GalacticRegionIds [1, 4, 9, 26]

Gravity maximum:

    0.27 g

Maximum inclusive:

    true

Positive canonical regions:

    1:
        Galactic Centre

    4:
        Odin's Hold

    9:
        Inner Scutum-Centaurus Arm

    26:
        Outer Scutum-Centaurus Arm

Not promoted:

    minimum gravity 0.04 g

    BioScan maximum gravity 0.276 g

    observed 152-177-K temperature envelope

    pressure

    mandatory Insignificant/no-volcanism

    excluded galactic regions

    stellar occurrence truth

Commander Warehouse:

    sealed 105-journal pass

    zero Flammasis exact body keys

Therefore:

    FieldCorroborated:
        NOT EARNED

    SpecialistReference:
        PRESERVED

No new occurrence evaluator primitive was added.

Outside represented Partial Knowledge:

    Indeterminate

not:

    Impossible

Catalogue state after production:

    Frutexa:
        5 / 7 represented

    Frutexa Complete:
        false

    original Odyssey field:
        71 / 90 represented

    original Odyssey field missing:
        19 / 90

Current represented Frutexa:

    Acus
    Collum
    Flammasis
    Metallicum
    Sponsae

Remaining Frutexa:

    Fera
    Flabellum

Existing sealed candidate order selects Fera next.

Flabellum remains deferred pending defended exact canonical excluded-region
breadth for its negative Scutum-Centaurus direction.

### Continuation completed

The read-only Frutexa Fera focused disposition has now been completed at the
`c80f829` repository checkpoint.

Current specialist evidence and the Commander Warehouse result are sealed in
the Fera approval section below.

The former Fera research-only continuation point is superseded.

### Frutexa Fera - REPRESENTED / PRODUCTION SEALED

Identity:

    $Codex_Ent_Shrubs_05
    Frutexa Fera
    1,632,500 Cr

Production implementation checkpoint:

    eb8c961
        feat: add sourced Frutexa Fera occurrence rule

Production approval checkpoint:

    cd9105c
        docs: approve Frutexa Fera production path

Focused source-disposition checkpoint:

    c80f829
        docs: seal Frutexa Flammasis production boundary

Focused disposition:

    COMPLETE / READ ONLY

Production implementation:

    COMPLETE / VERIFIED

Confidence:

    SpecialistReference

Coverage:

    Partial

Exactly one ConditionSet is represented:

    Rocky body
        +
    CarbonDioxide
        +
    SurfaceTemperatureK < 195 K
        +
    SurfaceGravityG <= 0.27 g
        +
    GalacticRegionIds [1, 2, 27]

Canonical positive regions:

    1:
        Galactic Centre

    2:
        Empyrean Straits

    27:
        Outer Arm

Temperature semantics:

    maximum:
        195 K

    maximum inclusive:
        false

Gravity semantics:

    maximum:
        0.27 g

    maximum inclusive:
        true

Do NOT promote:

    minimum gravity 0.04 g

    BioScan 0.276-g maximum

    empirical 146-197-K temperature envelope as replacement law

    Canonn observations at / above 195 K as replacement law

    pressure

    mandatory no-volcanism

    mandatory Insignificant volcanism

    excluded galactic regions

    stellar class as occurrence truth

Source provenance remains:

    Canonn Research
    Deep Space Network
    EDMC-BioScan

Focused source semantic drift:

    NONE DETECTED

Commander Warehouse during focused disposition:

    105 journals searched
    0 Fera raw hits
    0 CodexEntry anchors
    0 exact body keys
    0 candidate-hit JSON failures

Therefore:

    FieldCorroborated:
        NOT EARNED

    SpecialistReference:
        RETAINED

Production verification:

    genuine RED:
        25 / 25 focused cases failed as designed while Fera was absent

    test assembly:
        GREEN

    focused Fera / Frutexa coverage:
        25 / 25 GREEN / GIG after production rule

    all-Frutexa regression:
        GREEN / GIG

    complete Core regression:
        1365 / 1365 GREEN / GIG

    Mission Control Windows build:
        GREEN / GIG

Mission Control note:

    The first Windows build encountered BG1002 missing generated .baml files
    under the Mission Control obj tree.

    That failure was generated-build-artifact state rather than Fera code.

    Mission Control bin/obj were removed and the project was rebuilt cleanly.

    The clean Windows rebuild passed.

No new evaluator primitive was required.

Partial rule misses remain:

    Indeterminate

not:

    Impossible

Production occurrence state:

    REPRESENTED

Current catalogue state:

    Frutexa:
        6 / 7 represented

    Frutexa Complete:
        false

    original Odyssey field:
        72 / 90 represented

    original Odyssey field missing:
        18 / 90

Remaining Frutexa:

    Flabellum

Frutexa Flabellum remains:

    DEFERRED

Reason:

    the exact canonical excluded-region breadth for its negative
    Scutum-Centaurus direction remains insufficiently defended.

Historical Batch-3 research rows describing Fera as absent remain historical
evidence and are not rewritten to pretend Fera was represented at that earlier
checkpoint.

### Exact next action

Perform a read-only CODEX-04 remaining-field prioritization against the current
post-Fera production model.

The prioritization must:

    inspect the 18 remaining original-Odyssey missing species

    preserve existing source disagreements and deferrals

    select the smallest defensible next non-deferred missing-species or
    occurrence-path slice

    state the exact next species/rule question before production implementation

Do not automatically select Frutexa Flabellum merely because it is the final
missing Frutexa species.

Do not weaken or silently resolve the Flabellum excluded-region uncertainty in
order to mark Frutexa Complete.

Do not mark Frutexa Complete.

CODEX-04 remains active.

Do not begin BSR-08.


---

## Batch 4 - Tubus

Audit status:

**5 / 5 SPECIES RESEARCHED**

Production occurrence state at audit checkpoint:

**5 / 5 ABSENT**

No Tubus occurrence shelf currently exists in production.

### Tubus

| Species | Current state | Body class | Atmosphere | Temperature | Gravity | Pressure | Volcanism | Region | Source agreement | Proposed action |
|---|---|---|---|---|---|---|---|---|---|---|
| Tubus Cavas | ABSENT / STRONG CORE / NUMERIC DISAGREEMENT | Rocky | Carbon Dioxide | DSN: 160-190 K; Canonn observed 160-196.25 K; BioScan: 160-197 K | DSN max 0.15 g; Canonn observed 0.04-0.15 g; BioScan max 0.152 g | Canonn/BioScan support empirical minimum near 0.003 atm | None | Scutum-Centaurus family including Odin's Hold / Galactic Centre | Body, atmosphere, volcanism and region strongly agree; upper numeric boundaries differ | Add provenance-backed regional rule as Partial; preserve empirical numeric refinements separately |
| Tubus Compagibus | ABSENT / DISPUTED TEMPERATURE BOUNDARY | Rocky | Carbon Dioxide | DSN: 160-190 K; Canonn observed ~150.96-196.74 K; BioScan: 160-197 K | DSN max 0.15 g; Canonn observed to ~0.16 g; BioScan max 0.153 g | Canonn/BioScan support empirical minimum near 0.003 atm | None | Sagittarius-Carina family including Odin's Hold / Galactic Centre | Core identity and region agree; observed temperature/gravity extend beyond simplified baseline | Add strong regional/environmental path as Partial; do not encode disputed lower/upper boundary as exhaustive |
| Tubus Conifer | ABSENT / DISPUTED TEMPERATURE BOUNDARY | Rocky | Carbon Dioxide | DSN: 160-190 K; Canonn observed ~150.96-196.10 K; BioScan: 160-197 K | DSN max 0.15 g; Canonn observed 0.04-0.15 g; BioScan max 0.153 g | Canonn/BioScan support empirical minimum near 0.003 atm | None | Perseus family including Ryker's Hope / Galactic Centre | Core identity and region agree; observed temperature extends below DSN summary | Add strong regional/environmental path as Partial; preserve boundary disagreement |
| Tubus Rosarium | ABSENT / STRONG CORE / VOLCANISM NUANCE | Rocky | Ammonia | DSN: above 160 K; Canonn observed 160-176.67 K; BioScan: 160-177 K | DSN max 0.15 g; Canonn observed 0.04-0.16 g; BioScan max 0.153 g | Canonn/BioScan support empirical maximum near 0.0135 atm | Canonn reports low numbers with mainly particulate volcanism, suggesting tolerance rather than preference | No preference | Core body/atmosphere/temperature model broadly agrees; volcanism is tolerance nuance rather than a simple requirement | Add Ammonia/Rocky baseline as Partial; do not convert observed volcanic tolerance into mandatory volcanism |
| Tubus Sororibus | ABSENT / STRONG MULTI-PATH BASELINE | HMC | Ammonia or Carbon Dioxide | DSN: 160-190 K; Canonn observed 160-194.61 K; BioScan splits Ammonia 160-177 K and CO2 160-195 K | DSN max 0.15 g; Canonn observed 0.05-0.15 g; BioScan max ~0.152 g | BioScan adds path-specific pressure refinement | Canonn calls volcanism insignificant; BioScan CO2 path uses None | No preference | Body and atmosphere paths strongly agree; path-specific numeric refinement differs | Represent separate Ammonia and CO2 paths as Partial; preserve empirical numeric/volcanism refinements by provenance |

---

#### CODEX-04 Tubus current-source reconciliation - 2026-08-19

CODEX-04 rechecked the five Tubus species against the maintained specialist
source set before production population.

Sources rechecked:

    Deep Space Network
    Canonn Research
    current EDMC-BioScan Tubus rules
    current Canonn Bioforge aggregates where available

Repository identities remain:

    $Codex_Ent_Tubus_01
        Tubus Conifer
        2,415,500 Cr

    $Codex_Ent_Tubus_02
        Tubus Sororibus
        5,727,600 Cr

    $Codex_Ent_Tubus_03
        Tubus Cavas
        11,873,200 Cr

    $Codex_Ent_Tubus_04
        Tubus Rosarium
        2,637,500 Cr

    $Codex_Ent_Tubus_05
        Tubus Compagibus
        7,774,700 Cr

No Tubus production occurrence shelf exists at this reconciliation checkpoint.

### Atmosphere breadth

The DSN genus-level material carries Carbon Dioxide-rich breadth around part of
the Carbon-Dioxide Tubus grouping.

The detailed DSN Cavas, Compagibus and Conifer entries describe Carbon Dioxide.

Current Canonn species evidence likewise uses Carbon Dioxide.

Current EDMC-BioScan species rules likewise use CarbonDioxide.

Therefore the maintained cross-source Cavas atmosphere core is:

    CarbonDioxide

CarbonDioxideRich remains source-sensitive DSN genus-level breadth.

It is not promoted into the first Cavas production path.

ARGUS does not treat CarbonDioxide and CarbonDioxideRich as interchangeable.

### Gravity semantics

Maintained Tubus evidence includes:

    DSN:
        maximum gravity 0.15 g

    Canonn genus-level wording:
        less than 0.17 G

    Canonn species observations:
        approximately 0.15 - 0.16 G upper extrema

    current BioScan:
        approximately 0.152 - 0.153 G maxima

Those values must not be averaged.

For Cavas specifically:

    DSN:
        maximum gravity 0.15 g

    current Canonn observed population:
        reaches approximately 0.15 g

    current BioScan:
        maximum approximately 0.152 g

The conservative first Cavas Partial path therefore represents:

    maximum gravity 0.15 g inclusive

The inclusive edge reflects the source wording "Maximum gravity: 0.15" and the
current observed Cavas population reaching that boundary.

This does not establish that a known body above 0.15 g is biologically
impossible.

Because coverage remains Partial, a known nonmatching higher-gravity case
remains Indeterminate.

The Canonn genus-level 0.17-G statement and BioScan approximately-0.152-g
refinement remain explicit provenance.

### Temperature semantics

For Cavas:

    DSN:
        160 - 190 K

    current Canonn:
        observed approximately 160.00 - 196.25 K

    current BioScan:
        160 - 197 K

The 160-K lower boundary aligns.

The upper boundary does not.

The conservative first Cavas Partial path therefore represents:

    160 - 190 K inclusive

The empirical 196.25 / 197-K extensions remain provenance.

A known body above the represented temperature ceiling remains Indeterminate
under Partial coverage.

Compagibus and Conifer remain more disputed because current Canonn contains
observations below the simplified 160-K baseline.

They require separate production decisions later.

### Positive region semantics

Current Canonn and current BioScan continue to corroborate:

    Tubus Cavas
        -> Scutum-Centaurus family

    Tubus Compagibus
        -> Sagittarius-Carina family

    Tubus Conifer
        -> Perseus family

ARGUS maps those relationships through its own bounded canonical GalacticRegion
semantics.

For Cavas the approved bounded positive region set is:

    1
        Galactic Centre

    4
        Odin's Hold

    9
        Inner Scutum-Centaurus Arm

    26
        Outer Scutum-Centaurus Arm

ARGUS does not import a foreign computational region-family expansion wholesale.

Later bounded candidates remain:

    Compagibus:
        1, 4, 21

    Conifer:
        1, 3, 30

Those later species are not yet approved for production.

### Pressure and volcanism

Current Canonn and BioScan contain useful empirical pressure evidence.

It remains refinement evidence.

No pressure condition is promoted into the first Cavas path.

Current Canonn and BioScan describe no-volcanism Cavas cases.

That agreement remains provenance.

The maintained DSN detailed Cavas evidence does not independently establish
mandatory no-volcanism semantics.

Therefore no mandatory volcanism condition is promoted.

### Rosarium

Current production state:

    Tubus Cavas
        REPRESENTED / PARTIAL
        implementation commit 1a92ed4

    Tubus Rosarium
        REPRESENTED / FIELD-CORROBORATED / PARTIAL
        implementation commit 64524fe

Current Tubus production coverage:

    2 / 5 represented

Current original-Odyssey working coverage:

    represented:
        63 / 90

    missing normal production occurrence records:
        27 / 90

Rosarium's represented production path is:

    Rocky body
        +
    Ammonia
        +
    temperature strictly greater than 160 K
        +
    maximum gravity 0.15 g inclusive

Confidence:

    FieldCorroborated

Coverage:

    Partial

No upper-temperature ceiling is represented.

No pressure condition is represented.

No mandatory volcanism condition is represented.

No positive or negative GalacticRegion condition is represented.

No stellar-class occurrence requirement is represented.

No Rosarium-specific evaluator primitive was required.

#### Commander Frontier field corroboration

Commander-owned Frontier journal evidence directly corroborates Rosarium on:

    System:
        Wregoe LY-H c26-0

    SystemAddress:
        84256101090

    BodyID:
        30

    species:
        Tubus Rosarium

    variant:
        Maroon

The exact same body has two agreeing Frontier Detailed Scan records reporting:

    PlanetClass:
        Rocky body

    AtmosphereType:
        Ammonia

    SurfaceTemperature:
        162.611588 K

    SurfaceGravity:
        approximately 0.140899798 g

    SurfacePressure:
        122.718399

    Volcanism:
        none recorded / empty Frontier value

That same-body observation directly strengthens compatibility of the
represented Rosarium path.

It does not establish universal temperature, gravity, pressure, volcanism,
regional or stellar occurrence law.

#### Preserved source disagreement

Maintained Deep Space Network evidence describes:

    temperature:
        superior to 160 K

    maximum gravity:
        0.15 g

Current empirical evidence includes:

    temperature:
        observations at the 160-K edge

    gravity:
        observations above 0.15 g
        current BioScan approximately 0.153 g
        broader maintained population evidence above that conservative edge

ARGUS does not average those values.

ARGUS does not silently change the maintained DSN comparator from:

    greater than 160 K

to:

    greater than or equal to 160 K

Known cases at exactly 160 K remain unsupported by this represented Partial
path and therefore evaluate Indeterminate rather than biologically impossible.

Known cases above 0.15 g likewise remain unsupported by this represented
Partial path and therefore evaluate Indeterminate rather than biologically
impossible.

Empirical 176.67 / 177-K observations remain provenance.

They are not promoted into a universal upper-temperature ceiling.

Pressure observations remain provenance.

Mixed no-volcanism / volcanic observations remain tolerance evidence rather
than a mandatory volcanism condition.

Stellar class remains colour-variant Knowledge rather than occurrence
eligibility.

#### Planet-A regression consequence

Adding Rosarium legitimately widened the synthetic Planet-A eligible candidate
set.

The existing exact-list catalogue regression therefore required one expected
candidate addition:

    Tubus Rosarium

ARGUS did not weaken or broaden the Rosarium rule to satisfy the old test.

The regression was updated because authoritative catalogue Knowledge changed.

Verification at implementation checkpoint 64524fe:

    Planet-A catalogue regression:
        1 / 1 GREEN

    Rosarium:
        16 / 16 GREEN

    complete Tubus:
        34 / 34 GREEN

    Core:
        1159 / 1159 GREEN

    full serial solution rebuild:
        GREEN

    compiler warnings:
        0

Rosarium production is complete for this CODEX-04 slice.

Remaining unrepresented Tubus species are:

- Tubus Conifer;
- Tubus Sororibus;
- Tubus Compagibus.

None is automatically approved for production by Rosarium completion.

Tubus Sororibus is not yet production-approved.

### Sororibus

Current CODEX-04 production state:

    Tubus Cavas
        REPRESENTED / SpecialistReference / Partial

    Tubus Rosarium
        REPRESENTED / FieldCorroborated / Partial

    Tubus Sororibus
        REPRESENTED / SpecialistReference / Partial
        implementation commit 0b9885f

Current Tubus production coverage:

    3 / 5 represented

Current original-Odyssey working coverage:

    represented:
        64 / 90

    missing normal production occurrence records:
        26 / 90

Sororibus production verification at implementation checkpoint:

    0b9885f
        feat: add sourced Tubus Sororibus occurrence rule

    repaired Rosarium-era Tubus coverage regression:
        1 / 1 GREEN

    Sororibus:
        20 / 20 GREEN

    complete Tubus:
        54 / 54 GREEN

    Core:
        1179 / 1179 GREEN

    full serial solution rebuild:
        GREEN

    compiler warnings:
        0

#### Represented Sororibus production Knowledge

Species identity:

    $Codex_Ent_Tubus_02
    Tubus Sororibus
    5,727,600 Cr

Confidence:

    SpecialistReference

Coverage:

    Partial

Two separate ConditionSets are represented.

Path A:

    High Metal Content body
        +
    Ammonia
        +
    temperature 160 - 190 K inclusive
        +
    maximum gravity 0.15 g inclusive

Path B:

    High Metal Content body
        +
    CarbonDioxide
        +
    temperature 160 - 190 K inclusive
        +
    maximum gravity 0.15 g inclusive

The paths remain structurally separate even though their initial conservative
numeric baseline is identical.

That preserves path-specific provenance and avoids flattening two separately
maintained atmosphere paths into one ambiguous condition.

#### Preserved source disagreement

The production paths deliberately retain the conservative maintained DSN
baseline rather than replacing it with empirical extrema.

Current empirical evidence remains provenance for:

Ammonia path:

    temperature:
        approximately 160 - 177 K

    gravity:
        approximately 0.045 - 0.152 g

    pressure:
        empirical maximum approximately 0.0135 atm

Carbon Dioxide path:

    temperature:
        approximately 160 - 195 K

    gravity:
        approximately 0.045 - 0.152 g

    volcanism:
        no-volcanism refinement

Current Canonn population evidence extends the combined Sororibus temperature
population to approximately 194.61 K.

ARGUS does not average or substitute those empirical values into replacement
universal occurrence law.

Known bodies outside the represented 160 - 190-K interval or above 0.15 g
remain Indeterminate under Partial coverage.

They are not biologically disproven.

#### Explicit non-promotions

Sororibus production does not promote:

- CarbonDioxideRich;
- Rocky body;
- minimum gravity;
- pressure limits;
- 177 K as an Ammonia universal upper ceiling;
- 194.61 K as a universal upper ceiling;
- 195 K as a Carbon Dioxide universal upper ceiling;
- approximately 0.152 g as replacement gravity law;
- mandatory no-volcanism;
- positive GalacticRegion restrictions;
- excluded GalacticRegion restrictions;
- stellar-class occurrence conditions.

No Commander-owned Sororibus biological observation was found during the
focused Warehouse disposition.

Sororibus therefore remains SpecialistReference rather than FieldCorroborated.

No new evaluator primitive was required.

Existing ConditionSets own the alternative-path semantics.

#### Regression consequence

Adding Sororibus legitimately expanded the represented Tubus shelf from:

    2 species

to:

    3 species

The Rosarium-era exact Tubus coverage regression correctly detected that
catalogue growth.

ARGUS updated the stale expectation to include:

    Tubus Sororibus

while preserving the assertion that Tubus genus coverage remains Partial.

ARGUS did not weaken Sororibus to satisfy the older count.

Sororibus production is complete for this CODEX-04 slice.

Remaining unrepresented Tubus species are:

- Tubus Conifer;
- Tubus Compagibus.

Neither is automatically approved for production by Sororibus completion.

Tubus Conifer disposition is now complete.

### Conifer

Current CODEX-04 production state:

    Tubus Cavas
        REPRESENTED / SpecialistReference / Partial

    Tubus Rosarium
        REPRESENTED / FieldCorroborated / Partial

    Tubus Sororibus
        REPRESENTED / SpecialistReference / Partial

    Tubus Conifer
        REPRESENTED / SpecialistReference / Partial
        implementation commit a68fdec

Current Tubus production coverage:

    4 / 5 represented

Current original-Odyssey working coverage:

    represented:
        65 / 90

    missing normal production occurrence records:
        25 / 90

Conifer production verification at implementation checkpoint:

    a68fdec
        feat: add sourced Tubus Conifer occurrence rule

    Conifer:
        21 / 21 GREEN

    complete Tubus:
        75 / 75 GREEN

    Core:
        1200 / 1200 GREEN

    full serial solution rebuild:
        GREEN

    compiler warnings:
        0

#### Represented Conifer production Knowledge

Species identity:

    $Codex_Ent_Tubus_01
    Tubus Conifer
    2,415,500 Cr

Confidence:

    SpecialistReference

Coverage:

    Partial

One ConditionSet is represented:

    Rocky body
        +
    CarbonDioxide
        +
    temperature 160 - 190 K inclusive
        +
    maximum gravity 0.15 g inclusive
        +
    GalacticRegionIds:
        1
        3
        30

ARGUS canonical region meaning:

    1
        Galactic Centre

    3
        Ryker's Hope

    30
        Perseus Arm

#### Preserved source disagreement

Deep Space Network supplies the conservative maintained Conifer interval:

    160 - 190 K
    maximum gravity 0.15 g

Current specialist evidence also contains empirical population edges including:

    Canonn:
        approximately 150.96 - 196.10 K
        gravity reaching approximately 0.15 g

    EDMC-BioScan:
        160 - 197 K
        maximum gravity approximately 0.153 g
        empirical pressure refinement
        no-volcanism refinement

ARGUS does not average those values.

The production path preserves the conservative maintained specialist interval
while retaining wider empirical values as provenance.

Because coverage remains Partial, a known body outside the represented numeric
range remains:

    Indeterminate

not:

    biologically impossible

#### Explicit non-promotions

Conifer production does not promote:

- CarbonDioxideRich;
- the approximately 150.96-K empirical low as universal occurrence law;
- the approximately 196.10-K empirical high as universal occurrence law;
- the 197-K BioScan upper edge as replacement production truth;
- empirical minimum gravity;
- approximately 0.153 g as replacement universal gravity law;
- empirical pressure thresholds;
- mandatory no-volcanism;
- region-family expansion outside bounded IDs 1, 3 and 30;
- stellar-class occurrence semantics.

No Commander-owned Conifer biological observation was found during the focused
Warehouse disposition.

Conifer therefore remains SpecialistReference rather than FieldCorroborated.

No new evaluator primitive was required.

Existing ConditionSet and GalacticRegion semantics own the represented path.

#### Regression ownership cleanup

Adding Conifer legitimately expanded the represented Tubus shelf from:

    3 species

to:

    4 species

The dedicated Tubus catalogue coverage regression now owns exact represented
shelf membership and count.

A duplicated global Tubus shelf-count assertion embedded inside the Sororibus
species test was removed during the Conifer implementation checkpoint.

Sororibus still tests its own:

    two separate occurrence paths
    provenance
    Partial coverage
    genus-incomplete semantic

It no longer owns the global number of represented Tubus species.

This prevents every later Tubus species from forcing an unrelated Sororibus
species test to be renumbered.

Conifer production is complete for this CODEX-04 slice.

Remaining unrepresented Tubus species:

- Tubus Compagibus.

Tubus Compagibus disposition is now complete.

### Compagibus

Current CODEX-04 production state:

    Tubus Cavas
        REPRESENTED / SpecialistReference / Partial

    Tubus Rosarium
        REPRESENTED / FieldCorroborated / Partial

    Tubus Sororibus
        REPRESENTED / SpecialistReference / Partial

    Tubus Conifer
        REPRESENTED / SpecialistReference / Partial

    Tubus Compagibus
        REPRESENTED / FieldCorroborated / Partial
        implementation commit e16623e

Current Tubus production representation:

    5 / 5 represented

Tubus epistemic coverage:

    Partial

Tubus Complete genus coverage:

    false

Representation completeness does not establish exhaustive occurrence
Knowledge.

Current original-Odyssey working coverage:

    represented:
        66 / 90

    missing normal production occurrence records:
        24 / 90

Compagibus production verification:

    e16623e
        feat: add field-corroborated Tubus Compagibus occurrence rule

    original test-first RED:
        0 pass / 27 fail

    Compagibus:
        27 / 27 GREEN

    complete Tubus:
        102 / 102 GREEN

    Core:
        1227 / 1227 GREEN

    full serial solution rebuild:
        GREEN

    compiler warnings:
        0

#### Represented Compagibus production Knowledge

Identity:

    $Codex_Ent_Tubus_05
    Tubus Compagibus
    7,774,700 Cr

Confidence:

    FieldCorroborated

Coverage:

    Partial

One ConditionSet is represented:

    Rocky body
        +
    CarbonDioxide
        +
    temperature 160 - 190 K inclusive
        +
    maximum gravity 0.15 g inclusive
        +
    GalacticRegionIds:
        1
        4
        18
        21

ARGUS canonical regional meaning:

    1
        Galactic Centre

    4
        Odin's Hold

    18
        Inner Orion Spur

    21
        Sagittarius-Carina Arm

#### Commander Frontier corroboration

Focused Warehouse evidence established:

    journals searched:
        105

    biological Compagibus records:
        18

    distinct biological body keys:
        3

    correlated exact-body Scan records:
        12

    parse failures:
        0

Three Commander-owned exact-body correlations independently corroborate the
represented Rocky / CarbonDioxide environmental core:

    HIP 60247 8 a
        SystemAddress 182309701995
        BodyID 13
        178.259674 K
        approximately 0.049504877 g
        region 18 / Inner Orion Spur

    Wregoe QH-G c25-8 1 a
        SystemAddress 2283211657946
        BodyID 9
        162.598724 K
        approximately 0.094282043 g
        region 18 / Inner Orion Spur

    Wregoe NX-E c26-5 1 f
        SystemAddress 1458376676066
        BodyID 15
        165.779816 K
        approximately 0.116184834 g
        region 18 / Inner Orion Spur

All three field bodies are Eligible under the represented Compagibus path.

Those observations earn FieldCorroborated confidence.

They do not establish exhaustive universal numeric or regional boundaries.

#### Preserved source-sensitive disagreement

Deep Space Network supplies the represented conservative baseline:

    temperature 160 - 190 K
    maximum gravity 0.15 g

Current Canonn population evidence extends approximately:

    150.96 - 196.74 K
    gravity to approximately 0.16 g

Current BioScan uses approximately:

    160 - 197 K
    maximum gravity 0.153 g

ARGUS does not average those values.

Known observations outside the represented numeric envelope remain
Indeterminate under Partial coverage.

#### Regional result

The earlier specialist-only bounded candidate:

    [1,4,21]

was superseded before production.

Commander-owned Frontier evidence directly established positive Compagibus
support in:

    region 18
    Inner Orion Spur

The represented positive bounded union is therefore:

    [1,4,18,21]

That set combines named specialist support with direct Commander field support.

It is not an exhaustive galactic distribution law.

Other regions remain Indeterminate under Partial coverage unless evidence earns
additional represented Knowledge.

#### Explicit non-promotions

Compagibus production does not promote:

- CarbonDioxideRich;
- approximately 150.96 K as universal minimum temperature;
- approximately 196.74 K as universal maximum temperature;
- 197 K as replacement universal maximum temperature;
- approximately 0.153 g as replacement gravity law;
- approximately 0.16 g as replacement gravity law;
- empirical pressure thresholds;
- mandatory no-volcanism;
- Bioforge's broad empirical region population as exhaustive regional law;
- foreign region-family computation;
- stellar-class occurrence eligibility.

No new occurrence evaluator primitive was required.

Existing ExobiologyOccurrenceConditionSet semantics own the represented
Compagibus Knowledge.

#### Tubus representation boundary

Compagibus completes the Tubus catalogue at the representation level:

    5 / 5 represented

It does not complete Tubus epistemically.

All five represented rules remain Partial.

Therefore:

    5 / 5 represented
        !=
    Complete occurrence Knowledge

The dedicated Tubus coverage regression owns exact catalogue membership/count.

Species-specific tests do not own duplicate global Tubus censuses.

Tubus Complete genus coverage remains false.

Compagibus production is complete for this CODEX-04 slice.

CODEX-04 remains active.

The original-Odyssey working field now contains:

    66 / 90 represented
    24 / 90 missing

The next CODEX-04 step is not automatically another alphabetic species.

The next action is a read-only remaining-field selection pass to identify the
best next missing-species slice using:

    evidence quality
    architecture fit
    expected capability gain
    unresolved source risk
    efficient catalogue-bias reduction

No next species is production-approved by this Tubus closure.

### Stellar-class evidence

Specialist Tubus material associates colour variants with stellar class.

That is variant Knowledge.

It is not occurrence eligibility.

No stellar-class occurrence condition is promoted.

### Architecture result

Tubus earns:

    specialist occurrence Knowledge

not:

    a new occurrence framework

No new occurrence evaluator primitive is required.

### First production decision

The smallest defensible first Tubus production slice is:

    Tubus Cavas

Approved first Partial path:

    Rocky body
        +
    CarbonDioxide
        +
    temperature 160 - 190 K inclusive
        +
    maximum gravity 0.15 g inclusive
        +
    GalacticRegionIds:
        1
        4
        9
        26

Do not promote:

- CarbonDioxideRich;
- the Canonn genus-level 0.17-G ceiling;
- BioScan's approximately-0.152-g ceiling as replacement production truth;
- empirical minimum gravity;
- empirical pressure limits;
- mandatory No Volcanism;
- empirical 196.25 / 197-K upper-temperature extensions;
- stellar-class colour-variant determinants.

Coverage remains Partial.

Known nonmatching cases remain Indeterminate rather than impossible.

## Batch 4 Architecture Findings

### Tubus does not earn a new occurrence-condition type

Every Tubus occurrence dimension found in the current research is already
expressible by the ARGUS condition evaluator:

- body class;
- atmosphere;
- temperature;
- gravity;
- pressure;
- volcanism;
- positive galactic region.

The missing capability is specialist occurrence Knowledge.

Do not create new architecture for this genus.

### Tubus reinforces provenance-sensitive numeric boundaries

The simplified DSN occurrence summary commonly uses:

    160 K - 190 K
    maximum gravity approximately 0.15 g

Canonn's newer empirical observations include examples outside parts of that
simplified temperature range and small differences around the gravity ceiling.

The maintained empirical predictor also uses somewhat different numeric
boundaries.

ARGUS must not blend those into one falsely authoritative number.

Where the broad biological path is well supported but an exact numeric boundary
is disputed, keep the path Partial and preserve source provenance.

### Tubus regional restrictions are strongly corroborated

Three Tubus species have stable regional relationships across the current
specialist cross-reference set:

    Tubus Cavas
        -> Scutum-Centaurus family

    Tubus Compagibus
        -> Sagittarius-Carina family

    Tubus Conifer
        -> Perseus family

Tubus Rosarium and Tubus Sororibus currently have no represented regional
preference.

These requirements use the existing positive GalacticRegion condition shape.

### Stellar class is a variant determinant, not occurrence truth

Specialist Tubus material maps colour variants to stellar class.

That does not establish a stellar-class requirement for Tubus occurrence.

Operation CODEX is currently auditing occurrence eligibility.

Do not add stellar context to Tubus occurrence rules merely because stellar
class influences colour variation.

Variant Knowledge is a separate future capability if earned.

---

## Batch 4 Completion State

Tubus:

**5 / 5 AUDITED**

Batch total:

**5 / 5 AUDITED**

Cumulative audited original-Odyssey species:

**44 / 90 AUDITED**

Previously absent occurrence field:

**44 / 44 AUDITED**

This is a CODEX-01 milestone.

Every species absent from the production occurrence catalogue at the audit
start now has a research row.

Production implementation remains unchanged.

The remaining original-Odyssey audit work is the existing production field:

    Bacterium   13
    Fungoida     4
    Osseus       6
    Stratum      8
    Tussock     15
                --
                46

Those 46 existing rules must now be classified as:

- REPRESENTED / COARSE;
- REPRESENTED / STRONG;
- DISPUTED / SPECIAL;

before CODEX-01 can close.

Do not assume existing representation means correct or exhaustive occurrence
Knowledge.

---
## Batch 5 - Bacterium

Audit status:

**13 / 13 SPECIES AUDITED**

Production occurrence state at audit checkpoint:

**13 / 13 REPRESENTED / PARTIAL**

All Bacterium records remain Partial.

This batch audits existing ARGUS Knowledge.

It does not authorize production-rule changes.

### Research Cross-Reference

Sources reviewed for this batch:

- Deep Space Network Bacterium genus and occurrence material;
- current Canonn Bacteria research page, data stated as at
  30 September 3311;
- historical Canonn "Where Bacteria Roam" material where it preserves
  explicit uncertainty around rare volcanic Bacterium;
- current EDMC-BioScan project and release notes as an empirical
  cross-reference only.

EDMC-BioScan is not copied into ARGUS.

Its maintained criteria are useful corroborating or conflicting evidence,
not an additional authority layer.

Observed empirical minima and maxima below describe the source dataset.

They are not automatically universal biological eligibility boundaries.

### Bacterium

| Species | Production rule | Current specialist audit | Classification | CODEX action |
|---|---|---|---|---|
| Bacterium Aurasus | Carbon Dioxide or Carbon Dioxide Rich | DSN summary supports both CO2 and CO2-rich, while its detailed species entry names thin CO2. Current Canonn observations are HMC/Rocky with CO2; observed 115.22-399.83 K and up to 0.61 g. | REPRESENTED / STRONG CORE / BREADTH REVIEW | Preserve CO2 core. Keep CO2-rich provenance-sensitive until the source disagreement is intentionally resolved. Do not promote observed extrema to hard universal limits. |
| Bacterium Nebulus | Helium | DSN supports thin Helium. Current Canonn population is Icy with Helium; observed 20.00-20.79 K and 0.39-0.56 g. | REPRESENTED / STRONG CORE / COARSE | Retain Partial. Body and empirical numeric refinement may be considered later without claiming exhaustive bounds. |
| Bacterium Scopulum | Neon or Neon Rich plus Carbon/Methane volcanism | DSN matches the represented Neon/Neon-rich plus Carbon/Methane-volcanism baseline. Current Canonn observations also include Argon, Helium, Methane and other atmosphere cases while retaining carbon/methane volcanic association. | REPRESENTED / COARSE / INCOMPLETE | Existing rule is a defensible conservative DSN path, not an exhaustive occurrence model. Future refinement should use alternative condition paths rather than widening one flat atmosphere list without provenance. |
| Bacterium Acies | Neon or Neon Rich | DSN supports Neon/Neon-rich. Current Canonn observations are overwhelmingly Icy with a small Rocky-Ice population and report Neon; observed 20.00-138.48 K. | REPRESENTED / STRONG CORE / COARSE | Keep Partial. Neon-rich remains source-supported even though the current empirical population shown by Canonn is Neon. |
| Bacterium Vesicula | Argon or Argon Rich | DSN summary supports Argon/Argon-rich. Current Canonn observations report Argon across predominantly Icy and Rocky-Ice bodies; observed 45.18-266.21 K and up to 0.51 g. | REPRESENTED / STRONG CORE / COARSE | Preserve current atmospheric baseline. Treat body and numeric observations as empirical refinement evidence. |
| Bacterium Alcyoneum | Ammonia plus Rocky or HMC | DSN supports thin Ammonia. Current Canonn observations are Rocky/HMC with Ammonia; observed 57.61-187.16 K and up to 0.38 g. ARGUS also owns direct Planet-A field corroboration for the represented path. | REPRESENTED / STRONG / FIELD-CORROBORATED CORE | Preserve the Planet-A canary and current conservative body/atmosphere path. Local Frontier corroboration does not prove universal catalogue completeness. |
| Bacterium Tela | Known thin atmospheres plus Helium/Iron/Silicate/Ammonia volcanism | DSN describes an any-thin-atmosphere volcanic baseline. Canonn explicitly reports Tela across multiple atmosphere and volcanism combinations and also on bodies with no evident volcanic activity. Historical Canonn research already warned that the volcanism relationship was unresolved. | DISPUTED / SPECIAL | Treat Tela as a truth canary. Do not strengthen mandatory-volcanism semantics. CODEX-03 must preserve source disagreement and investigate separate volcanic and no-volcanism paths before refinement. |
| Bacterium Informem | Nitrogen | DSN and current Canonn agree on Nitrogen. Current Canonn observations span HMC, Icy, Rocky and Rocky-Ice bodies; observed 42.76-167.28 K and up to 0.62 g. Maintained BioScan research separately records a volcanism/body-type nuance. | REPRESENTED / STRONG CORE / COARSE | Keep Nitrogen core. Audit body-specific volcanism nuance during refinement rather than treating all observed volcanism as one universal rule. |
| Bacterium Volu | Oxygen | DSN and current Canonn agree on Oxygen. Current Canonn observations span HMC, Icy, Rocky and Rocky-Ice bodies; observed 143.80-245.82 K and up to 0.60 g. | REPRESENTED / STRONG CORE / COARSE | Retain Partial and preserve Oxygen core. Numeric/body refinements require provenance-aware implementation. |
| Bacterium Bullaris | Methane or Methane Rich | DSN supports both Methane and Methane-rich. Current Canonn observations strongly support Methane across several body classes; observed 50.49-140.78 K and up to 0.61 g. | REPRESENTED / STRONG CORE / COARSE | Preserve both source-supported atmospheric paths while keeping empirical limits non-authoritative. |
| Bacterium Omentum | Neon or Neon Rich plus Nitrogen/Ammonia volcanism | DSN matches the represented Neon/Neon-rich volcanic baseline. Current Canonn observations include Argon, Helium, Methane and Neon while retaining Nitrogen/Ammonia volcanic association. Maintained BioScan release evidence also records Nitrogen-atmosphere occurrence. | REPRESENTED / COARSE / INCOMPLETE | Existing production path is conservative but not exhaustive. CODEX-03 should model supported alternative atmosphere paths explicitly and preserve provenance. |
| Bacterium Cerbrus | Water, Water Rich or Sulphur Dioxide | DSN summary supports Water, Water-rich and Sulphur Dioxide. Current Canonn observations are overwhelmingly Sulphur Dioxide with a smaller Water population across HMC, Rocky and Rocky-Ice bodies; observed 132.00-499.99 K and up to 0.61 g. | REPRESENTED / STRONG CORE / COARSE | Preserve current atmospheric baseline. Do not convert empirical population proportions or extrema into hard occurrence truth. |
| Bacterium Verrata | Neon or Neon Rich plus Water volcanism | DSN matches the represented Neon/Neon-rich plus Water-volcanism baseline. Current Canonn observations include Ammonia, Argon, Helium, Neon and other atmospheres while retaining Water magma/geyser association. | REPRESENTED / COARSE / INCOMPLETE | Keep the current DSN path as Partial specialist Knowledge. Future refinement should add independently supported alternative atmosphere paths rather than silently replacing the baseline. |

---

## Batch 5 Architecture Findings

### Bacterium earns no new evaluator primitive

The divergences exposed by this audit use condition shapes ARGUS already owns:

- atmosphere;
- body class;
- temperature;
- gravity;
- pressure;
- volcanism;
- alternative condition paths.

Bacterium therefore does not justify a new occurrence abstraction.

The work earned by this batch is Knowledge refinement.

### Conservative representation is not exhaustive truth

Several existing production rules intentionally encode a conservative DSN
baseline.

Current specialist empirical evidence shows broader occurrence for some
species, especially:

- Bacterium Scopulum;
- Bacterium Omentum;
- Bacterium Verrata;
- Bacterium Tela.

That does not make every existing rule false.

Because these records remain Partial, an unmatched represented path must not
be interpreted as proof of biological impossibility.

CODEX-03 should refine supported paths without destroying this epistemic
boundary.

### Bacterium Tela is a direct source-conflict canary

Tela is the strongest Bacterium disagreement.

The represented DSN baseline requires qualifying volcanism.

Canonn research reports Tela both near varied volcanic activity and on bodies
with no evident volcanic activity.

ARGUS must preserve that disagreement.

Do not silently normalize the sources into one mandatory condition.

Do not mark Tela Complete.

### Omentum, Scopulum and Verrata expose alternative atmosphere paths

The current production rules preserve narrow DSN atmospheric baselines.

Current empirical research reports additional atmosphere types for all three.

The existing OR condition-set model is sufficient in shape.

Any later additions must retain per-path provenance rather than flattening all
observed atmospheres into an unexplained universal list.

### Empirical extrema are not universal biological boundaries

Canonn supplies useful observed body, temperature, pressure and gravity ranges.

Those values prove observations in the dataset.

They do not automatically prove that:

    observed minimum = biological minimum

or:

    observed maximum = biological maximum

CODEX-03 may adopt numeric boundaries only where the source semantics and
cross-source evidence justify them.

### Variant determinant is not occurrence eligibility

Bacterium variant research includes both:

- parent-star class determinants;
- planetary-material determinants.

Those facts describe colour variation.

They do not independently establish whether a species may occur.

Do not introduce stellar occurrence requirements merely because stellar class
selects an Aurasus, Alcyoneum or Cerbrus colour variant.

### Planet-A corroboration remains bounded evidence

Bacterium Alcyoneum retains direct ARGUS field corroboration on the established
Planet-A canary path.

That proves the observed organism and represented path were compatible in that
field case.

It does not prove:

- every Alcyoneum occurrence condition;
- every possible Alcyoneum body class;
- Bacterium genus completeness.

The production rule must remain Partial during CODEX-01.

---

## Batch 5 Completion State

Bacterium:

**13 / 13 AUDITED**

Batch total:

**13 / 13 AUDITED**

Cumulative audited original-Odyssey species:

**57 / 90 AUDITED**

Existing production occurrence field:

**13 / 46 AUDITED**

Previously absent occurrence field:

**44 / 44 AUDITED**

Remaining represented production rules:

    Fungoida     4
    Osseus       6
    Stratum      8
    Tussock     15
                --
                33

Production implementation remains unchanged.

Bacterium remains explicitly Partial.

CODEX-01 continues with the remaining represented production shelves.

---
## Batch 6 - Fungoida

Audit status:

**4 / 4 SPECIES AUDITED**

Production occurrence state at audit checkpoint:

**4 / 4 REPRESENTED / PARTIAL**

All four Fungoida production records remain Partial.

This batch audits existing ARGUS Knowledge.

It does not authorize production-rule changes.

### Research Cross-Reference

Sources reviewed for this batch:

- Deep Space Network Fungoida occurrence material;
- current Canonn Fungoida research material using biological records through
  30 September 3311;
- maintained EDMC-BioScan criteria and release history as an empirical
  cross-reference only.

EDMC-BioScan is not copied into ARGUS.

It is useful corroborating or conflicting evidence.

It is not an additional authority layer.

Observed empirical minima, maxima and population percentages describe the
underlying community dataset.

They are not automatically universal biological eligibility boundaries.

### Fungoida

| Species | Production rule | Current specialist audit | Classification | CODEX action |
| --- | --- | --- | --- | --- |
| Fungoida Setisis | Ammonia, Methane or Methane-rich atmosphere with represented maximum gravity 0.27 g. Planet-A path is field corroborated. | Deep Space Network supports the represented atmosphere and gravity core. Canonn observations are dominated by Ammonia with a smaller Methane population and include High Metal Content, Rocky and a small Rocky-Ice population. Maintained BioScan research records later volcanism-criteria refinement. | REPRESENTED / STRONG CORE / COARSE | Preserve the conservative represented path and Planet-A corroboration. Keep Partial. Audit body, numeric and volcanism refinements during CODEX-03 without treating empirical extrema as universal limits. |
| Fungoida Stabitis | Water or Water-rich up to 0.27 g, or Carbon Dioxide / Carbon Dioxide-rich at 180-195 K up to 0.27 g. | Deep Space Network supports the represented Water and Carbon Dioxide core. Canonn reports a positive Orion-Cygnus regional preference including Odin's Hold and Galactic Centre. Maintained BioScan research also reports Argon and Argon-rich occurrence paths. | REPRESENTED / COARSE / INCOMPLETE / REGION GAP | Preserve existing paths as Partial. CODEX-03 must investigate the positive regional condition and additional atmosphere paths with explicit provenance. |
| Fungoida Bullarum | Argon or Argon-rich atmosphere with represented maximum gravity 0.27 g. | Deep Space Network supports the represented Argon and Argon-rich core. Canonn's current population includes a small Nitrogen component and contains observations slightly above the represented 0.27 g maximum. | REPRESENTED / STRONG CORE / INCOMPLETE / NUMERIC DISAGREEMENT | Preserve the Argon core. Investigate the Nitrogen occurrence path and gravity-boundary disagreement without converting empirical extrema directly into biological law. |
| Fungoida Gelata | Water or Water-rich up to 0.27 g, or Carbon Dioxide / Carbon Dioxide-rich at 180-195 K up to 0.27 g. | Deep Space Network supports the represented Water and Carbon Dioxide core. Canonn reports no strong regional preference and characterizes volcanism as insignificant in its population analysis. Maintained BioScan criteria instead describe a strong major-volcanism relationship. These sources are not presently aligned. | REPRESENTED / COARSE / DISPUTED / INCOMPLETE | Preserve the current conservative paths as Partial. Keep the volcanism disagreement explicit. Do not silently select or average the competing specialist models. |

---

## Batch 6 Architecture Findings

### Fungoida earns no new evaluator primitive

Nothing exposed by this batch requires a wholly new occurrence-condition
mechanism.

Existing ARGUS condition concepts can already express:

- atmosphere;
- body class;
- temperature;
- gravity;
- pressure;
- volcanism;
- positive galactic-region support;
- alternative condition paths.

The audit exposes missing, coarse or disputed Knowledge.

It does not justify a new abstraction.

### Stabitis exposes a positive-region completeness gap

The current production Stabitis rule contains no galactic-region condition.

Canonn reports positive regional support centred on the Orion-Cygnus family,
including Odin's Hold and Galactic Centre.

ARGUS already owns positive GalacticRegion matching.

Therefore this is primarily a CODEX-03 Knowledge-refinement question.

It is not evidence for a new evaluator feature.

Coverage remains Partial.

An unmatched region must therefore not become an unsupported claim that
Stabitis is biologically impossible there.

### Stabitis also exposes additional atmosphere paths

The current production Stabitis rule represents Water and Carbon Dioxide
families.

Maintained empirical research also reports Argon and Argon-rich occurrence.

The existing alternative-condition-set mechanism is sufficient in shape.

Any later production addition must preserve the provenance of the additional
path rather than flattening every atmosphere observation into an unexplained
universal list.

### Bullarum exposes an additional atmosphere path

The represented Bullarum rule currently owns Argon and Argon-rich paths.

Current Canonn population evidence also includes Nitrogen observations.

That does not authorize an immediate production-rule expansion.

It does establish that the represented shelf is not exhaustive and that a
Nitrogen path deserves explicit CODEX-03 investigation.

### Bullarum also exposes a numeric-boundary disagreement

The conservative represented rule uses a 0.27 g maximum.

Current empirical observations contain Bullarum slightly above that boundary.

That evidence must not be ignored.

It also must not be converted automatically into a replacement universal
maximum.

The proper CODEX-03 question is:

    what does each source claim the bound means?

not:

    what is the largest number in the dataset?

### Gelata is a volcanism disagreement canary

Current specialist sources do not describe Gelata volcanism consistently.

Canonn's population analysis treats volcanism as insignificant.

Maintained BioScan criteria instead describe Gelata as strongly associated with
major volcanism appropriate to the atmosphere path.

ARGUS must preserve that disagreement.

Do not silently normalize it into one definitive occurrence condition.

Do not mark Gelata Complete.

The safe rule remains:

    source disagreement
        !=
    permission to average sources
        !=
    permission to invent certainty

### Empirical extrema remain observations, not universal boundaries

Community datasets provide useful observed ranges for:

- temperature;
- gravity;
- pressure;
- body class;
- atmosphere;
- volcanism;
- region.

Those observations are valuable research evidence.

They do not automatically establish that:

    observed minimum = biological minimum

or:

    observed maximum = biological maximum

Numeric production conditions require defensible source semantics, not merely
precise-looking numbers.

### Material variant determinant is not occurrence eligibility

Canonn identifies planetary Material as an important determinant for Fungoida
variant appearance.

That concerns which variant may appear after the organism exists.

It does not independently establish whether the species itself is eligible to
occur.

ARGUS must preserve:

    occurrence eligibility
        !=
    confirmed species presence
        !=
    variant determination

Do not add a material-based occurrence requirement merely because material
helps determine colour variation.

### Planet-A Setisis corroboration remains bounded evidence

Fungoida Setisis retains direct ARGUS field corroboration on the existing
Planet-A canary path.

That proves the observed organism and represented environmental path were
compatible in that field case.

It does not prove:

- every Setisis occurrence condition;
- every possible Setisis body class;
- every Setisis volcanism relationship;
- complete Fungoida genus coverage.

The production rule remains Partial during CODEX-01.

---

## Batch 6 Completion State

Fungoida:

**4 / 4 AUDITED**

Batch total:

**4 / 4 AUDITED**

Cumulative audited original-Odyssey species:

**61 / 90 AUDITED**

Existing production occurrence rules audited:

**17 / 46 AUDITED**

Previously absent occurrence field:

**44 / 44 AUDITED**

Remaining represented production rules:

    Osseus       6
    Stratum      8
    Tussock     15
               ---
                29

Production implementation remains unchanged.

Fungoida remains explicitly Partial.

CODEX-01 continues with the remaining represented production shelves.

---
## Batch 7 - Osseus

Audit status:

**6 / 6 SPECIES AUDITED**

Production occurrence state at audit checkpoint:

**6 / 6 REPRESENTED / PARTIAL**

All six Osseus production records remain Partial.

This batch audits existing ARGUS Knowledge.

It does not authorize production-rule changes.

### Research Cross-Reference

Sources reviewed for this batch:

- Deep Space Network Osseus occurrence material;
- current Canonn Osseus population and occurrence analysis using biological
  records through 30 September 3311;
- the existing ARGUS production rules and regression canaries.

Observed population extrema remain empirical observations.

They are not automatically universal biological eligibility limits.

Source disagreement is retained explicitly rather than silently reconciled.

### Osseus

| Species | Production rule | Current specialist audit | Classification | CODEX action |
| --- | --- | --- | --- | --- |
| Osseus Fractus | Carbon Dioxide or Carbon Dioxide-rich; Rocky or High Metal Content; maximum represented gravity 0.27 g. No production temperature or region restriction. | Deep Space Network's summary gives 180-190 K while its detailed Fractus section gives 180-195 K. Canonn's current population is Carbon Dioxide on Rocky/HMC bodies, reaches 190 K at the upper end, contains a low empirical temperature outlier below the DSN summary range, and reports NOT Perseus Arm while including Odin's Hold and Empyrean Straits. | REPRESENTED / STRONG CORE / DISPUTED TEMPERATURE / EXCLUDED-REGION GAP | Preserve the conservative body/atmosphere core and keep Partial. Do not invent one temperature band from conflicting source text. Carry the not-Perseus finding into the already-earned excluded-region investigation. |
| Osseus Discus | Water or Water-rich; Rocky or High Metal Content; maximum represented gravity 0.27 g. | Deep Space Network supports the Water-family baseline. Canonn reports a predominantly Water population but also Methane, Ammonia and a small unclassified other-atmosphere population, plus a small Rocky-Ice population. Volcanism appears tolerated across several states rather than establishing one simple requirement. | REPRESENTED / STRONG CORE / COARSE / INCOMPLETE | Preserve the Water path. CODEX-03 should investigate named alternate atmosphere and Rocky-Ice paths with explicit provenance. Do not create an unexplained catch-all "other atmosphere" rule. |
| Osseus Spiralis | Ammonia; Rocky or High Metal Content; maximum represented gravity 0.27 g. Direct Planet-A field corroboration retained. | Deep Space Network supports Ammonia, Rocky/HMC and the 0.27 g specialist ceiling. Canonn confirms the same atmosphere/body core but contains empirical observations reaching approximately 0.28 g and reports no galactic-arm preference. | REPRESENTED / STRONG / FIELD-CORROBORATED CORE / NUMERIC DISAGREEMENT | Preserve the Planet-A canary and current conservative path. Keep Partial. Investigate the 0.27-versus-0.28 g evidence without converting an observed maximum directly into a universal biological limit. |
| Osseus Pumice | Argon or Argon-rich, Methane or Methane-rich, or Nitrogen; Rocky, High Metal Content or Rocky-Ice; maximum represented gravity 0.27 g. | Deep Space Network supports the represented atmosphere families and uniquely includes Rocky-Ice for Pumice. Canonn strongly corroborates Argon, Methane and Nitrogen across Rocky/HMC/Rocky-Ice bodies, reports no galactic-arm preference, and contains empirical gravity observations reaching approximately 0.28 g. | REPRESENTED / STRONG CORE / NUMERIC DISAGREEMENT | Preserve the broad represented source-backed paths. Keep Partial. Investigate the gravity boundary later while retaining DSN versus empirical provenance. |
| Osseus Cornibus | Carbon Dioxide or Carbon Dioxide-rich; Rocky or High Metal Content; 180-195 K; maximum represented gravity 0.27 g; positive Galactic Centre, Ryker's Hope and Perseus Arm support. | Deep Space Network supports the CO2-family Rocky/HMC core and 180-195 K interval. Canonn reports Carbon Dioxide, no volcanism, and a Perseus Arm preference including Ryker's Hope and Galactic Centre. Its empirical temperature population extends slightly beyond the represented upper boundary. | REPRESENTED / STRONG / REGION-CORROBORATED / MINOR NUMERIC EDGE | Preserve the existing positive regional and temperature path as Partial specialist Knowledge. Do not promote an empirical edge observation into a revised hard limit without stronger semantics. |
| Osseus Pellebantus | Carbon Dioxide or Carbon Dioxide-rich; Rocky or High Metal Content; maximum represented gravity 0.27 g. No production temperature or region restriction. | Deep Space Network's summary gives 190-195 K while its detailed Pellebantus section gives 180-195 K. Canonn's population is Carbon Dioxide on Rocky/HMC bodies, concentrated around the low 190s but extending above 195 K, and reports NOT Perseus Arm while including Odin's Hold and Empyrean Straits. | REPRESENTED / STRONG CORE / DISPUTED TEMPERATURE / EXCLUDED-REGION GAP | Preserve the conservative core and intentional absence of a narrow production temperature rule. Carry the not-Perseus finding into excluded-region research without silently declaring every non-listed region impossible. |

---

## Batch 7 Architecture Findings

### Osseus earns no wholly new evaluator primitive

The six-species audit uses occurrence dimensions ARGUS already owns or has
already earned for CODEX-02 investigation:

- atmosphere;
- body class;
- temperature;
- gravity;
- volcanism;
- positive galactic region;
- alternative condition paths;
- excluded galactic region.

Fractus and Pellebantus independently strengthen the previously identified need
to represent negative regional Knowledge.

They do not create a new category of condition.

### Fractus and Pellebantus are temperature-source canaries

Deep Space Network is internally inconsistent for both species.

Its summary table gives:

    Fractus:
        180-190 K

    Pellebantus:
        190-195 K

while the detailed species entries state:

    Fractus:
        180-195 K

    Pellebantus:
        180-195 K

Canonn adds empirical evidence that does not cleanly remove the ambiguity.

Therefore the current ARGUS decision to omit narrow temperature conditions for
Fractus and Pellebantus remains epistemically defensible during CODEX-01.

ARGUS must not manufacture certainty by averaging or selecting whichever range
is most convenient.

### Fractus and Pellebantus corroborate excluded-region Knowledge

Canonn reports both species as:

    NOT Perseus Arm

while also recording them in areas including:

    Odin's Hold
    Empyrean Straits

This is a negative occurrence constraint.

The current production evaluator owns positive GalacticRegion support but does
not yet own excluded-region semantics.

That model gap was already earned by earlier CODEX research.

Osseus now provides independent corroboration that the gap is not species-local.

Implementation remains deferred to CODEX-02.

### Cornibus validates the existing positive-region shape

Cornibus already carries represented positive support for:

    Galactic Centre
    Ryker's Hope
    Perseus Arm

Canonn continues to describe the species as preferring the Perseus family,
including Ryker's Hope and Galactic Centre.

The current condition shape is therefore useful.

Coverage still remains Partial.

A region outside that represented set must not be translated into unsupported
proof that Cornibus cannot occur there.

### Discus exposes additional occurrence paths

The production Discus path is deliberately conservative:

    Water / Water-rich
    Rocky / HMC

Canonn's population also contains:

    Methane
    Ammonia
    Rocky-Ice

and a small residual group described only as other atmospheres.

The named paths deserve later provenance-backed investigation.

The residual "other" category does not justify a wildcard production rule.

Unknown outranks invention.

### Spiralis and Pumice expose a gravity-boundary disagreement

Deep Space Network states a maximum gravity of 0.27 g for Osseus.

Current Canonn population data contains observations reaching approximately
0.28 g for both Spiralis and Pumice.

That is genuine disagreement evidence.

It is not automatic permission to replace 0.27 with 0.28.

Possible causes include:

- source semantics;
- rounding;
- measurement representation;
- empirical edge cases;
- incomplete specialist knowledge.

CODEX-03 must determine what the numbers mean before changing production truth.

### Variant determinant remains separate from occurrence eligibility

Osseus contains two variant-determinant families.

Cornibus, Fractus, Pellebantus and Spiralis use stellar-class relationships for
colour variation.

Discus and Pumice use planetary-material relationships for colour variation.

Those relationships concern variant appearance.

They do not independently prove biological occurrence eligibility.

ARGUS must preserve:

    occurrence eligibility
        !=
    confirmed species presence
        !=
    variant determination

No stellar-class or material occurrence requirement is earned by this batch.

### Planet-A Spiralis corroboration remains bounded

Osseus Spiralis retains direct ARGUS field corroboration on the established
Planet-A path.

That proves the observed organism and represented environmental path were
compatible in that field case.

It does not prove:

- every Spiralis temperature;
- every Spiralis pressure;
- every gravity boundary;
- complete Osseus occurrence coverage.

The production rule remains Partial.

---

## Batch 7 Completion State

Osseus:

**6 / 6 AUDITED**

Batch total:

**6 / 6 AUDITED**

Cumulative audited original-Odyssey species:

**67 / 90 AUDITED**

Existing production occurrence rules audited:

**23 / 46 AUDITED**

Previously absent occurrence field:

**44 / 44 AUDITED**

Remaining represented production rules:

    Stratum      8
    Tussock     15
               ---
                23

Production implementation remains unchanged.

Osseus remains explicitly Partial.

CODEX-01 continues with the remaining represented production shelves.

---
## Batch 8 - Stratum

Audit status:

**8 / 8 SPECIES AUDITED**

Production occurrence state at audit checkpoint:

**8 / 8 REPRESENTED / PARTIAL**

All eight Stratum production records remain Partial.

This batch audits existing ARGUS Knowledge.

It does not authorize production-rule changes.

### Research Cross-Reference

Sources reviewed for this batch:

- Deep Space Network Stratum occurrence material;
- current Canonn Stratum population and occurrence analysis using biological
  records through 30 September 3311;
- existing ARGUS Stratum production rules and regression canaries.

Deep Space Network remains the source of the conservative represented
body-local occurrence shelf.

Canonn provides useful empirical distribution, region and edge-case evidence.

Observed empirical minima and maxima remain observations.

They do not automatically become universal biological eligibility boundaries.

Where the specialist sources disagree, ARGUS records the disagreement rather
than silently selecting or averaging a result.

### Stratum

| Species | Production rule | Current specialist audit | Classification | CODEX action |
| --- | --- | --- | --- | --- |
| Stratum Excutitus | Rocky; Carbon Dioxide, Carbon Dioxide-rich or Sulphur Dioxide; 165-190 K. | Deep Space Network supports the represented body, atmosphere and temperature band. Canonn closely corroborates it with a recorded 165.00-190.00 K population and reports Orion-Cygnus Arm preference including Odin's Hold and Galactic Centre. | REPRESENTED / STRONG CORE / POSITIVE-REGION GAP | Preserve the current environmental path as Partial. CODEX-03 should investigate the positive regional refinement using the existing GalacticRegion condition shape. |
| Stratum Paleas | Rocky; Ammonia, Water, Water-rich, Carbon Dioxide or Carbon Dioxide-rich; above 165 K. ARGUS currently carries FieldCorroborated confidence for this represented path. | Deep Space Network supports the represented body, atmosphere and greater-than-165 K model. Canonn reports the same principal atmosphere families and no galactic-arm preference, but its empirical population contains a minimum of 158.67 K. | REPRESENTED / FIELD-CORROBORATED CORE / TEMPERATURE DISAGREEMENT | Preserve the current source-backed path and FieldCorroborated status. Keep Partial. Investigate the sub-165 K observation without turning one empirical edge into a replacement universal threshold. |
| Stratum Laminamus | Rocky; Ammonia; above 165 K. | Deep Space Network supports the represented path. Canonn strongly supports Rocky plus Ammonia but contains a 57.61 K empirical minimum despite a mode near 169 K. Canonn describes its regional tendency only as probably Sagittarius-Carina including Odin's Hold and Galactic Centre, with significant presence in Izanami. | REPRESENTED / STRONG CORE / DISPUTED TEMPERATURE / TENTATIVE REGION | Preserve the conservative rule. Treat the low-temperature observation and qualified regional hypothesis as research evidence, not immediate production truth. |
| Stratum Araneamus | Rocky; Sulphur Dioxide; above 165 K. | Deep Space Network supports the represented path. Canonn reports Rocky, Sulphur Dioxide, a minimum of 165.01 K and no galactic-arm preference. | REPRESENTED / STRONG | Preserve the represented path as Partial. No additional occurrence condition is presently earned strongly enough to alter production. |
| Stratum Limaxus | Rocky; Carbon Dioxide, Carbon Dioxide-rich or Sulphur Dioxide; 165-190 K. | Deep Space Network supports the represented body, atmosphere and temperature band. Canonn closely corroborates 165.00-190.00 K and reports Scutum-Centaurus Arm preference while excluding Odin's Hold and Galactic Centre. | REPRESENTED / STRONG CORE / REGION AND EXCLUSION GAP | Preserve the current environmental path. Carry both positive and excluded regional evidence into CODEX-02/03 using provenance-aware region semantics. |
| Stratum Cucumisis | Rocky; Carbon Dioxide, Carbon Dioxide-rich or Sulphur Dioxide; above 190 K. | Deep Space Network supports the represented greater-than-190 K model. Canonn reports Rocky with Carbon Dioxide and Sulphur Dioxide but contains a 174.78 K empirical minimum, while its mode is above 190 K. Canonn reports Sagittarius-Carina Arm preference including Odin's Hold and Galactic Centre. | REPRESENTED / STRONG CORE / DISPUTED TEMPERATURE / POSITIVE-REGION GAP | Preserve the conservative DSN path as Partial. Investigate the sub-190 K observation and positive regional evidence without inventing a blended threshold. |
| Stratum Tectonicas | High Metal Content; Oxygen, Ammonia, Water, Water-rich, Carbon Dioxide, Carbon Dioxide-rich or Sulphur Dioxide; above 165 K. | Deep Space Network supports the High Metal Content body class, broad thin-atmosphere family and greater-than-165 K model. Canonn confirms HMC and the principal Ammonia, Carbon Dioxide, Sulphur Dioxide and Water populations but contains a 61.48 K empirical minimum and a small residual group labelled only as other atmospheres. No galactic-arm preference is reported. | REPRESENTED / STRONG CORE / DISPUTED TEMPERATURE / EMPIRICAL BREADTH | Preserve the represented DSN shelf. Do not turn an anonymous other-atmosphere bucket into a wildcard production condition. Investigate the low-temperature evidence separately. |
| Stratum Frigus | Rocky; Carbon Dioxide, Carbon Dioxide-rich or Sulphur Dioxide; above 190 K. | Deep Space Network supports the represented body, atmosphere and greater-than-190 K model. Canonn closely corroborates it with a recorded minimum of 191.01 K and reports Perseus Arm preference including Ryker's Hope while excluding Galactic Centre. | REPRESENTED / STRONG CORE / REGION AND EXCLUSION GAP | Preserve the current environmental path as Partial. Carry both positive Perseus-family and excluded Galactic Centre evidence into provenance-aware regional refinement. |

---

## Batch 8 Architecture Findings

### Stratum earns no wholly new evaluator primitive

The audit uses condition dimensions ARGUS already owns or has already earned
for CODEX-02 investigation:

- atmosphere;
- body class;
- temperature;
- gravity;
- pressure;
- volcanism;
- positive galactic region;
- excluded galactic region;
- alternative condition paths.

Stratum therefore does not justify a new occurrence abstraction.

Its remaining work is primarily specialist Knowledge refinement and
disagreement handling.

### Excutitus validates positive-region refinement

Canonn reports Excutitus with an Orion-Cygnus Arm preference including:

    Odin's Hold
    Galactic Centre

The production rule currently owns only body-local environmental conditions.

ARGUS already has a positive GalacticRegion condition shape.

Therefore this is an earned CODEX-03 Knowledge refinement rather than a new
architectural capability.

Coverage remains Partial.

A body outside the represented region must not become unsupported proof of
impossibility until the regional semantics are sufficiently defended.

### Limaxus and Frigus independently corroborate excluded-region Knowledge

Canonn reports Limaxus as associated with:

    Scutum-Centaurus Arm

while excluding:

    Odin's Hold
    Galactic Centre

Canonn reports Frigus as associated with:

    Perseus Arm
    Ryker's Hope

while excluding:

    Galactic Centre

Negative region semantics were already earned earlier in Operation CODEX.

Stratum independently confirms that this need is not confined to one genus or
species family.

Implementation remains deferred to CODEX-02.

### Cucumisis adds another positive-region path

Canonn reports Cucumisis with Sagittarius-Carina preference including:

    Odin's Hold
    Galactic Centre

The current production rule has no regional component.

The existing positive-region model is sufficient in shape.

The remaining question is Knowledge provenance and confidence, not evaluator
architecture.

### Laminamus regional evidence is deliberately weaker

Canonn describes Laminamus regional distribution using qualified language:

    probably Sagittarius-Carina

with significant presence in:

    Izanami

ARGUS must preserve that uncertainty.

A probabilistic or qualified community conclusion must not silently become an
authoritative hard exclusion elsewhere.

No hard regional production condition is authorized by CODEX-01.

### Temperature disagreements must remain visible

Four species contain empirical observations below the conservative Deep Space
Network temperature threshold represented by ARGUS:

    Stratum Paleas
    Stratum Laminamus
    Stratum Cucumisis
    Stratum Tectonicas

The disagreement strength is not identical for all four.

Laminamus and Tectonicas contain especially extreme low observations compared
with the source rule.

Cucumisis contains a smaller but still material conflict.

Paleas contains a more modest sub-threshold observation.

ARGUS must not resolve these by:

    choosing the largest dataset automatically

or:

    averaging the temperatures

or:

    changing the production rule to the lowest observed value

Observed data may contain genuine biological discoveries, data quality issues,
representation effects or exceptional cases.

CODEX-03 must determine what the evidence means before changing authoritative
specialist Knowledge.

### Tectonicas residual atmosphere data is not a wildcard

Canonn's Tectonicas population contains a small category labelled only as:

    Other Atmospheres

That proves the dataset contains records outside its named principal
atmosphere groups.

It does not identify which atmosphere types are biologically valid.

ARGUS therefore must not implement:

    any thin atmosphere

merely to absorb an anonymous residual category.

Unknown outranks invention.

### Canonn gravity evidence is refinement evidence, not automatic law

Canonn summarizes recorded Stratum occurrence at less than approximately
0.62 g.

Its species populations remain below that level in the current dataset.

This is useful empirical evidence for later refinement.

It is not by itself proof that:

    0.62 g = universal biological maximum

The current Stratum production shelf does not need to acquire a hard gravity
rule during CODEX-01.

### Stellar class remains a variant determinant

Canonn identifies Stellar Class as the Stratum variant determinant.

Deep Space Network likewise describes coloured variants in relation to parent
star type.

That concerns appearance after biological occurrence.

It does not independently establish whether a Stratum species may occur.

ARGUS must preserve:

    occurrence eligibility
        !=
    confirmed species presence
        !=
    variant determination

No stellar occurrence condition is earned by this batch.

### Paleas field corroboration remains bounded

ARGUS currently carries Stratum Paleas as FieldCorroborated specialist
Knowledge for its represented path.

That strengthens the path observed by ARGUS.

It does not prove:

- every Paleas temperature boundary;
- every possible atmosphere path;
- every regional distribution;
- complete Stratum genus coverage.

The rule remains Partial during CODEX-01.

---

## Batch 8 Completion State

Stratum:

**8 / 8 AUDITED**

Batch total:

**8 / 8 AUDITED**

Cumulative audited original-Odyssey species:

**75 / 90 AUDITED**

Existing production occurrence rules audited:

**31 / 46 AUDITED**

Previously absent occurrence field:

**44 / 44 AUDITED**

Remaining represented production rules:

    Tussock     15
               ---
                15

Production implementation remains unchanged.

Stratum remains explicitly Partial.

Only the Tussock production shelf remains in the original 90-species
CODEX-01 audit.

---
## Batch 9 - Tussock

Audit status:

**15 / 15 SPECIES AUDITED**

Production occurrence state at audit checkpoint:

**15 / 15 REPRESENTED / PARTIAL**

All fifteen Tussock production records remain Partial.

This batch audits existing ARGUS Knowledge.

It does not authorize production-rule changes.

### Research Cross-Reference

Sources reviewed for this batch:

- Deep Space Network Tussock occurrence material;
- Canonn Tussock population and occurrence analysis using recorded data through
  30 September 3311;
- Canonn Odyssey Family data-quality and outlier guidance;
- existing ARGUS Tussock production rules and regression canaries.

Deep Space Network supplies the conservative represented occurrence baseline.

Canonn supplies broader empirical body-class, regional, environmental and
edge-case evidence.

Canonn explicitly warns that some low-count body, temperature, pressure and
gravity observations may be erroneous or require re-verification.

Therefore precise-looking empirical extrema are not automatically promoted into
universal biological boundaries.

Source disagreement remains disagreement until sufficiently strong evidence
earns a production decision.

### Tussock

| Species | Production rule | Current specialist audit | Classification | CODEX action |
| --- | --- | --- | --- | --- |
| Tussock Pennata | Rocky; Carbon Dioxide or Carbon Dioxide-rich; 145-155 K; represented gravity below 0.27 g. | Deep Space Network supports the represented atmosphere, body and temperature band. Canonn records Carbon Dioxide on mostly Rocky bodies with a small HMC population, 145.72-154.00 K, and Sagittarius-Carina plus Perseus-family regional support while excluding Galactic Centre from the latter pattern. | REPRESENTED / STRONG CORE / BODY AND REGION GAP | Preserve the temperature/atmosphere core as Partial. Investigate HMC and regional refinement without treating Canonn population percentages as eligibility law. |
| Tussock Ventusa | Rocky; Carbon Dioxide or Carbon Dioxide-rich; 155-160 K; represented gravity below 0.27 g. | Deep Space Network supports 155-160 K. Canonn records mostly Rocky plus some HMC, but its empirical temperature population spans 56.47-187.16 K. It reports Sagittarius-Carina and Perseus-family support with Galactic Centre exclusion. | REPRESENTED / STRONG CORE / MAJOR TEMPERATURE DISAGREEMENT / BODY AND REGION GAP | Preserve the conservative DSN rule. Treat the extreme empirical temperature spread as a truth canary requiring re-verification, not permission to widen the production band automatically. |
| Tussock Ignis | Rocky; Carbon Dioxide or Carbon Dioxide-rich; 160-170 K; represented gravity below 0.27 g. | Deep Space Network supports 160-170 K. Canonn records Rocky and HMC bodies with Carbon Dioxide but reports 150.96-187.16 K, substantially wider than the DSN band, plus Sagittarius-Carina and Perseus-family regional structure excluding Galactic Centre. | REPRESENTED / STRONG CORE / TEMPERATURE DISAGREEMENT / BODY AND REGION GAP | Keep Partial. Preserve the DSN band until CODEX-03 determines whether the empirical breadth is genuine occurrence evidence, data error or another edge condition. |
| Tussock Cultro | Rocky; Ammonia; represented positive GalacticRegion IDs 1, 2, 4, 16 and 18; gravity below 0.27 g; FieldCorroborated. | Deep Space Network supports Ammonia on Rocky bodies. Canonn records a substantial HMC population, gravity observations reaching about 0.28 g, and Orion-Cygnus support including Odin's Hold, Empyrean Straits and Galactic Centre. | REPRESENTED / FIELD-CORROBORATED CORE / BODY AND GRAVITY GAP | Preserve the existing field-corroborated path and positive regional Knowledge. Investigate HMC and gravity semantics during CODEX-03 without converting empirical maxima directly into hard limits. |
| Tussock Catena | Rocky; Ammonia; represented positive GalacticRegion IDs 9 and 26; gravity below 0.27 g. | Deep Space Network supports the Rocky/Ammonia core. Canonn records HMC as well as Rocky, gravity observations reaching about 0.28 g, Scutum-Centaurus preference, and exclusion of Galactic Central regions. | REPRESENTED / STRONG CORE / BODY AND GRAVITY GAP / EXCLUDED-REGION GAP | Preserve existing positive regional support as Partial. Carry HMC, gravity and negative central-region evidence into provenance-aware refinement. |
| Tussock Pennatis | Rocky; Carbon Dioxide or Carbon Dioxide-rich; represented gravity below 0.27 g; no production temperature condition. | Deep Space Network gives a less-than-195 K condition that production does not currently encode. Canonn records Rocky plus HMC, 146.61-195.40 K, and Outer Arm support including Empyrean Straits and Galactic Centre. | REPRESENTED / COARSE / TEMPERATURE AND REGION GAP / BODY GAP | CODEX-03 should investigate the missing source-backed temperature ceiling, HMC path and regional condition. Do not simply copy the empirical 195.40 K maximum into production. |
| Tussock Serrati | Rocky; Carbon Dioxide or Carbon Dioxide-rich; 170-175 K; represented gravity below 0.27 g. | Deep Space Network supports 170-175 K. Canonn closely corroborates the temperature core at 171-174 K, while recording HMC as well as Rocky and Sagittarius-Carina plus Perseus-family regional support with Galactic Centre exclusion. | REPRESENTED / STRONG CORE / BODY AND REGION GAP | Preserve the temperature core as Partial. Investigate HMC and regional refinement using existing condition shapes. |
| Tussock Albata | Rocky; Carbon Dioxide or Carbon Dioxide-rich; 175-180 K; represented gravity below 0.27 g. | Deep Space Network supports 175-180 K. Canonn records HMC as well as Rocky and reports 172.71-180.00 K, placing empirical observations below the represented lower boundary. It also reports Sagittarius-Carina plus Perseus-family support with Galactic Centre exclusion. | REPRESENTED / STRONG CORE / MINOR TEMPERATURE DISAGREEMENT / BODY AND REGION GAP | Preserve the DSN path. Record the sub-175 K observations for CODEX-03 rather than lowering the boundary merely to fit the dataset. |
| Tussock Propagito | Rocky; Carbon Dioxide or Carbon Dioxide-rich; represented gravity below 0.27 g; no production temperature condition. | Deep Space Network describes Propagito below 195 K, which production does not currently encode. Canonn records HMC as well as Rocky, 145.59-196.25 K, and Scutum-Centaurus support including Odin's Hold and Galactic Centre. | REPRESENTED / COARSE / TEMPERATURE DISAGREEMENT / BODY AND REGION GAP | Investigate the missing DSN temperature condition and the empirical observations above 195 K together. Do not fabricate a blended threshold. |
| Tussock Divisa | Rocky; Ammonia; represented positive GalacticRegion IDs 3 and 30; gravity below 0.27 g. | Deep Space Network supports the Rocky/Ammonia core. Canonn records a large HMC population, gravity observations reaching about 0.28 g, Perseus Arm support including Ryker's Hope, and exclusion of Galactic Centre. | REPRESENTED / STRONG REGIONAL CORE / BODY AND GRAVITY GAP / EXCLUDED-REGION GAP | Preserve the current positive regional path as Partial. Carry HMC, gravity and Galactic Centre exclusion into CODEX-03 refinement. |
| Tussock Caputus | Rocky; Carbon Dioxide or Carbon Dioxide-rich; 180-190 K; represented gravity below 0.27 g. | Deep Space Network supports 180-190 K. Canonn records Rocky plus HMC but contains a 158.67 K empirical minimum, while the population mode remains within the represented band. It reports Sagittarius-Carina and Perseus-family regional support with Galactic Centre exclusion. | REPRESENTED / STRONG CORE / TEMPERATURE CANARY / BODY AND REGION GAP | Keep the DSN band Partial. The 158.67 K observation must remain visible but requires re-verification before it can alter specialist production Knowledge. |
| Tussock Triticum | Rocky; Carbon Dioxide or Carbon Dioxide-rich; 190-195 K; represented gravity below 0.27 g. | Deep Space Network supports 190-195 K. Canonn records Rocky plus substantial HMC, 191.00-196.74 K, and Sagittarius-Carina plus Perseus-family regional support with Galactic Centre exclusion. | REPRESENTED / STRONG CORE / UPPER TEMPERATURE EDGE / BODY AND REGION GAP | Preserve the source-backed band. Investigate the empirical observations above 195 K without treating the highest observed value as a universal replacement ceiling. |
| Tussock Stigmasis | Rocky; Sulphur Dioxide; represented gravity below 0.27 g. | Deep Space Network supports the Sulphur Dioxide Rocky path. Canonn records a small HMC population, broad empirical temperatures, gravity observations reaching about 0.28 g, insignificant volcanism and no regional preference. | REPRESENTED / STRONG CORE / BODY AND GRAVITY GAP | Preserve the atmospheric core as Partial. HMC and gravity refinement are earned; no regional restriction is supported by this dataset. |
| Tussock Virgam | Rocky; Water or Water-rich; represented gravity below 0.27 g. | Deep Space Network supports Water and Water-rich. Canonn's recorded population is Water on Rocky and substantial HMC bodies, with insignificant volcanism, very low gravity and no regional preference. | REPRESENTED / STRONG CORE / BODY GAP | Preserve the source-backed Water-family core. Investigate HMC as an additional body-class path. Canonn's absence of Water-rich observations does not invalidate the DSN Water-rich path. |
| Tussock Capillum | Rocky; Argon or Argon-rich, or Methane or Methane-rich; represented gravity below 0.27 g. | Deep Space Network supports the represented atmosphere families on Rocky bodies. Canonn instead records Capillum overwhelmingly on Rocky-Ice, with a small Rocky population, Argon or Methane, gravity reaching about 0.28 g, varied volcanism and no regional preference. | REPRESENTED / STRONG ATMOSPHERE CORE / MAJOR BODY-CLASS GAP / GRAVITY GAP | Capillum is the clearest Tussock body-class completeness canary. CODEX-03 must investigate a Rocky-Ice path explicitly rather than preserving a misleading Rocky-only shelf. |

---

## Batch 9 Architecture Findings

### Tussock earns no wholly new evaluator primitive

The final original-production shelf uses occurrence dimensions ARGUS already
owns or has already earned for CODEX-02 investigation:

- atmosphere;
- body class;
- temperature;
- gravity;
- pressure;
- volcanism;
- positive galactic region;
- excluded galactic region;
- alternative condition paths.

Tussock therefore does not justify another occurrence abstraction.

The batch earns substantial Knowledge refinement.

### Rocky-only production coverage is demonstrably incomplete

Every current Tussock production condition uses Rocky body.

Canonn reports High Metal Content observations for most species.

Capillum is stronger still:

    Rocky-Ice:
        dominant recorded body class

    Rocky:
        small recorded minority

This does not mean every empirical body class should be copied directly into
production.

It does prove that the existing Rocky-only shelf is not exhaustive.

That conclusion is consistent with the rules remaining Partial.

### Capillum is the strongest Tussock body-class canary

The production Capillum rule owns:

    Rocky
    +
    Argon / Argon-rich

or:

    Rocky
    +
    Methane / Methane-rich

Canonn's recorded Capillum population is overwhelmingly Rocky-Ice while
retaining Argon and Methane as the principal atmosphere families.

The atmosphere Knowledge therefore remains useful while the body-class
Knowledge is materially incomplete.

This is exactly why occurrence dimensions must remain independently owned.

### Pennatis and Propagito expose missing DSN temperature semantics

Deep Space Network describes both:

    Tussock Pennatis
    Tussock Propagito

with a less-than-195 K condition.

The current production rules represent their atmosphere, Rocky body class and
gravity but do not encode that temperature ceiling.

Canonn then introduces a second problem:

    Pennatis:
        empirical observations slightly above 195 K

    Propagito:
        empirical observations above 195 K

CODEX-03 therefore must not blindly add the DSN limit or blindly replace it
with the empirical maximum.

The source disagreement must remain visible.

### Ventusa and Ignis are major temperature canaries

Deep Space Network gives narrow bands:

    Ventusa:
        155-160 K

    Ignis:
        160-170 K

Canonn's empirical population includes observations substantially outside both
bands.

Ventusa is especially extreme.

Canonn's broader Odyssey analysis explicitly warns that low-count temperature
and other environmental outliers may require re-verification.

Therefore these records are research canaries.

They are not automatic production corrections.

### Caputus, Albata and Triticum add boundary disagreement evidence

Canonn also contains less dramatic boundary conflicts:

    Caputus:
        observations below the 180 K production minimum

    Albata:
        observations below the 175 K production minimum

    Triticum:
        observations above the 195 K production maximum

These should remain separate from the more extreme Ventusa and Ignis cases.

Not every disagreement has equal evidential strength.

CODEX-03 should preserve that distinction.

### Tussock strongly corroborates excluded-region Knowledge

Multiple Tussock species show positive arm preferences combined with explicit
absence from Galactic Centre or broader Galactic Central regions.

Examples include:

    Catena
    Divisa
    Pennata
    Ignis
    Serrati
    Albata
    Caputus
    Triticum
    Ventusa

Negative-region semantics were already earned earlier in Operation CODEX.

Tussock now supplies broad independent corroboration across a large genus.

No new abstraction is needed.

The existing model gap is real and should be addressed in CODEX-02.

### Existing Catena, Cultro and Divisa positive-region paths remain useful

ARGUS already represents bounded positive GalacticRegion support for:

    Catena
    Cultro
    Divisa

Canonn continues to report strong regional structure for all three.

The production representation therefore has useful specialist signal.

Because coverage remains Partial, positive support must not be transformed into
unsupported universal exclusion outside those represented regions.

### The 0.27 g boundary remains provenance-sensitive

The current production Tussock shelf represents gravity below 0.27 g.

Deep Space Network gives a 0.27 g maximum.

Canonn's genus analysis describes recorded occurrence below approximately
0.29 g and contains individual observations near 0.28 g for species including:

    Catena
    Cultro
    Divisa
    Stigmasis
    Capillum

This is genuine numeric disagreement evidence.

Possible explanations include:

- source boundary semantics;
- rounding;
- empirical edge cases;
- body-data quality;
- incomplete occurrence knowledge.

CODEX-03 must establish what the boundary means before changing production
truth.

### Stellar class remains a variant determinant

Tussock variant research identifies stellar class as the determinant of colour
variation.

That concerns organism appearance after occurrence.

It does not independently establish biological eligibility.

ARGUS must continue to preserve:

    occurrence eligibility
        !=
    species confirmation
        !=
    variant determination

No stellar occurrence condition is earned by Tussock.

### Cultro field corroboration remains bounded

Tussock Cultro remains FieldCorroborated in ARGUS for its represented
Commander-observed path.

That strengthens that path.

It does not prove:

- every Cultro body class;
- every Cultro gravity limit;
- every Cultro region;
- complete Tussock occurrence coverage.

The production rule remains Partial.

### Empirical extrema remain observations

Canonn explicitly warns that its biological dataset may contain erroneous body
data and low-count environmental outliers requiring re-verification.

Therefore ARGUS must not equate:

    dataset minimum
        =
    biological minimum

or:

    dataset maximum
        =
    biological maximum

Precision is not authority.

Truth outranks convenient numerics.

---

## Batch 9 Completion State

Tussock:

**15 / 15 AUDITED**

Batch total:

**15 / 15 AUDITED**

Cumulative audited original-Odyssey species:

**90 / 90 AUDITED**

Existing production occurrence rules audited:

**46 / 46 AUDITED**

Previously absent original occurrence field:

**44 / 44 AUDITED**

Remaining original-90 species:

**0**

Production implementation remains unchanged.

Every represented production occurrence rule remains Partial.

The original 90-species Odyssey occurrence audit phase is now complete.

This does not by itself declare all of CODEX-01 closed.

Before CODEX-02 begins, the audit must still perform a cross-batch exit review:

- consolidate earned evaluator/model gaps;
- consolidate source disagreements and truth canaries;
- distinguish strong refinements from provisional empirical leads;
- preserve all Partial / Unknown boundaries;
- explicitly account for Radicoida Unica as a newer special case without
  changing the original 90-species arithmetic;
- confirm the CODEX-01 exit criteria against the completed evidence base.

Only after that review should production condition-model changes begin.

---
## CODEX-01 Cross-Batch Exit Review

**CODEX-01 EXIT VERDICT: PASS**

**CODEX-01: COMPLETE**

This verdict closes the catalogue-and-source audit layer.

It does not authorize speculative production expansion.

It does not make Partial occurrence Knowledge Complete.

It does not change the original Odyssey 90-species arithmetic.

It does not begin CODEX-02 automatically.

Brain first.

Model last.

Truth outranks fluency.

Unknown outranks invention.

---

## Audit Scope Reconciliation

The original Odyssey occurrence field audited by Operation CODEX remains:

**90 / 90 original species audited**

Of those:

**46 / 46 existing production occurrence rules audited**

and:

**44 / 44 originally absent species audited**

The original field therefore has:

**0 original species remaining**

Radicoida Unica is a newer current biological special case.

It is audited separately below.

It does not retroactively transform the original 90-species working baseline
into an architectural constant.

For current audit bookkeeping only:

    original Odyssey field:
        90

    newer Radicoida special species:
         1

    current working species field:
        91

The number 91 is not an architectural constant.

Future Frontier discoveries may change the relevant biological field.

---

## Radicoida Unica - Separate Current Species Audit

Radicoida is already a distinct semantic genus in ARGUS research.

Radicoida Unica is the currently known species requiring separate treatment
from assumptions built around the original Odyssey occurrence field.

| Species | Current production occurrence state | Strong current occurrence evidence | Classification | CODEX action |
| --- | --- | --- | --- | --- |
| Radicoida Unica | No normal production occurrence rule. | Official Frontier reporting describes Radicoida Unica as found exclusively within HIP 87621. Canonn independently records Radicoida as currently containing one known species and reports Unica only within HIP 87621. Canonn also records body/environment observations from four known bodies but explicitly cautions that those observations may not represent the organism's general growing conditions. | SPECIAL / CURRENT / EXACT-SYSTEM RESTRICTION / GENERAL ENVIRONMENTAL BOUNDS UNKNOWN | Preserve HIP 87621 system scope as strong specialist Knowledge. Do not promote the observed four-body temperature, gravity, pressure, atmosphere, body-class or volcanism extrema into universal occurrence bounds. CODEX-02 may establish only the minimal system-scope evidence/condition model that this case actually requires. CODEX-04 may later add the missing occurrence record once the earned model exists. |

### Radicoida provenance

Official source:

    Frontier Developments
    GalNet:
    Radicoida Unica Begins Blooming as New Research Initiative Announced
    02 April 3312

    https://www.elitedangerous.com/news/galnet/radicoida-unica-begins-blooming-new-research-initiative-announced

The official source describes Radicoida Unica as exclusive to HIP 87621.

Specialist cross-reference:

    Canonn Research
    Radicoida
    initial research dated 16 November 3311
    later updated with 3312 reproductive-phase observations

    https://canonn.science/codex/radicoida/

Canonn records one currently known Radicoida species and reports Unica only
within HIP 87621.

Canonn also records the known bodies as including High Metal Content and Rocky
worlds with hot thin Carbon Dioxide atmospheres and a range of temperature,
gravity, pressure and volcanism observations.

Those environmental observations come from only four known bodies in one
system.

Canonn explicitly cautions that they may not accurately describe the species'
general growing conditions.

Therefore ARGUS must preserve:

    exact-system occurrence evidence:
        STRONG

while preserving:

    universal Radicoida body-class eligibility:
        UNKNOWN

    universal Radicoida atmosphere eligibility:
        UNKNOWN

    universal Radicoida temperature bounds:
        UNKNOWN

    universal Radicoida gravity bounds:
        UNKNOWN

    universal Radicoida pressure bounds:
        UNKNOWN

    universal Radicoida volcanism requirements:
        UNKNOWN

### Radicoida exact-system restriction is concretely earned

Radicoida Unica supplies a concrete occurrence rule requiring system identity.

The occurrence question is not merely:

    does this body environment look compatible?

It also includes:

    is this body in HIP 87621?

That requirement is supported directly by official Frontier reporting and
independently by specialist research.

This earns exact-system scope as a CODEX-02 condition/evidence requirement.

It does not pre-decide its implementation.

CODEX-02 must inspect existing State, Knowledge and occurrence-context ownership
before deciding whether the minimal implementation is:

- a condition over existing authoritative system identity;
- an extension to occurrence context;
- a specialist Knowledge field;
- or another smaller representation already justified by repository evidence.

Do not introduce a generic location framework merely because one exact-system
case exists.

### Radicoida colony-separation distance remains Unknown

Occurrence eligibility and genetic-sample separation distance are different
facts.

The current ARGUS TODO deliberately preserves Radicoida separation distance as
Unknown unless authoritative or sufficiently strong newer evidence establishes
it.

This audit does not manufacture a separation number.

The rule remains:

    Unknown
        >
    invented precision

---

## Consolidated Existing Occurrence Capability

Before CODEX-02, the existing ARGUS occurrence evaluator already owns condition
shapes for:

- allowed atmosphere type;
- body class;
- minimum temperature;
- maximum temperature;
- minimum gravity;
- maximum gravity;
- minimum pressure;
- maximum pressure;
- volcanism:
  - None;
  - Any;
  - ContainsAny;
- minimum atmospheric component percentage;
- positive GalacticRegion identity;
- multiple conditions combined as AND;
- alternative condition paths combined as OR;
- MissingFacts / Indeterminate behaviour.

Those existing mechanisms remain useful.

A large majority of the audit refinements fit those existing shapes.

The audit therefore does not justify replacing the evaluator with a broader
generic rule engine.

---

## Consolidated Earned CODEX-02 Requirements

CODEX-01 has identified six occurrence/evidence needs that are not safely
covered by the current production model.

Each has at least one concrete species rule that earns investigation.

### 1. Excluded atmosphere type

Primary concrete earners:

    Fumerola Aquatis
    Fumerola Carbosis
    Fumerola Extremus
    Fumerola Nitris

The Fumerola field repeatedly uses:

    any supported atmosphere
        except Helium

This cannot be represented faithfully by only a positive allowed-atmosphere
list without either enumeration or negative semantics.

CODEX-02 may investigate a minimal excluded-atmosphere condition.

### 2. Excluded galactic region

Initial concrete earners include:

    Aleoida Spica
    Frutexa Flabellum

Independent corroboration later appears across:

    Osseus Fractus
    Osseus Pellebantus
    Stratum Limaxus
    Stratum Frigus
    multiple Tussock species

The audit therefore establishes negative regional Knowledge as a recurring
occurrence concept rather than a one-species curiosity.

CODEX-02 may investigate a minimal excluded-region condition.

### 3. Parent-star / orbital relationship

Concrete earner:

    Clypeus Speculumi

Specialist sources describe Speculumi using distance from the relevant parent
star.

The reported numerical threshold is disputed.

More importantly, the correct referent cannot safely be assumed to be
journal DistanceFromArrivalLS.

For planets or moons associated with secondary stars, distance from system
arrival and distance from biological parent star are not necessarily the same
fact.

CODEX-02 must investigate authoritative hierarchy/orbital evidence before
choosing a field or calculation.

No specific journal property is pre-approved by CODEX-01.

### 4. Stellar context

Concrete earner:

    Electricae Pluma

Pluma occurrence research requires stellar-context reasoning beyond body-local
environment facts.

The exact qualifying stellar set remains disputed between specialist sources.

CODEX-02 may investigate the minimal authoritative stellar World Knowledge
required to express the supported relationship.

Do not import a broad stellar taxonomy merely because one species requires
bounded stellar context.

### 5. Nebula proximity

Concrete earner:

    Electricae Radialem

Radialem occurrence research includes proximity to a nebula.

The audit does not possess a sufficiently defended universal numerical meaning
for:

    near a nebula

CODEX-02 may investigate how ARGUS could represent authoritative nebula spatial
Knowledge.

It must not invent a radius.

The occurrence condition remains unusable as a hard production rule until its
spatial semantics are defensible.

### 6. Exact-system scope

Concrete earner:

    Radicoida Unica

Official Frontier evidence and specialist research independently restrict the
currently known species to:

    HIP 87621

This is stronger than an empirical environmental correlation.

It is a location-scope occurrence fact.

CODEX-02 may investigate the smallest authoritative way to express a required
system identity.

---

## Requirements That Do Not Need New Occurrence Primitives

Several important audit findings are substantial Knowledge work but already fit
existing evaluator shapes.

These include:

- additional allowed atmosphere paths;
- additional body-class paths;
- revised or disputed temperature bounds;
- revised or disputed gravity bounds;
- pressure refinements;
- volcanism refinements using existing None / Any / ContainsAny semantics;
- minimum atmospheric composition thresholds;
- additional positive galactic regions;
- alternative environmental paths.

These belong primarily to CODEX-03 and CODEX-04 once CODEX-02 has supplied only
the genuinely missing model capability.

---

## Explicitly Un-Earned Architecture

CODEX-01 does not justify:

- a generic biological rules scripting engine;
- a generic Explorer framework;
- a universal spatial-relation framework;
- automatic import of community predictor code;
- a universal stellar occurrence requirement;
- a universal material occurrence requirement;
- a wildcard rule for unnamed "other atmospheres";
- universal temperature bounds derived from observed dataset extrema;
- universal gravity bounds derived from observed dataset extrema;
- automatic treatment of DistanceFromArrivalLS as parent-star distance;
- an invented numeric nebula-proximity radius;
- a new volcanism abstraction beyond the current mechanism;
- converting all Partial occurrence rules to Complete;
- making Mission Control authoritative game truth;
- moving occurrence cognition into a generative model.

The Gain Test remains active.

Every CODEX-02 addition must solve one of the concrete earned requirements
above.

---

## Consolidated Truth Canaries and Source Disagreements

The following cases must remain visible during later implementation.

### Clypeus Speculumi

The parent-star distance threshold is disputed across specialist sources.

The referent itself also matters.

Do not flatten:

    parent-star distance

into:

    DistanceFromArrivalLS

without authoritative evidence.

### Concha Aureolas

Specialist source material contains an ammonia-versus-nitrogen occurrence
conflict.

Preserve the disagreement.

### Concha Labiata

Temperature ranges disagree between specialist sources.

Do not average them into invented precision.

### Electricae Pluma

The qualifying stellar-context set differs between specialist models.

Stellar context is earned.

One universal star list is not yet earned.

### Electricae Radialem

Nebula proximity is supported conceptually.

A universal numerical definition of "near" is not established.

### Fumerola Extremus

Volcanism/body-path descriptions disagree materially between specialist
sources.

Preserve separate provenance.

### Recepta

Specialist sources disagree over primary Sulphur Dioxide occurrence versus
other primary atmospheres with Sulphur Dioxide composition relationships.

Do not collapse primary atmosphere and atmospheric composition into one fact.

### Bacterium Tela

Specialist evidence conflicts over whether qualifying volcanism is mandatory.

Tela remains a direct truth canary.

### Fungoida Gelata

Specialist evidence disagrees over volcanism significance.

Do not silently pick one model.

### Osseus Fractus and Pellebantus

Deep Space Network contains internal summary-versus-detail temperature
differences for both species.

The absence of narrow production temperature rules remains defensible until
the source conflict is resolved.

### Stratum temperature cases

Empirical observations conflict with conservative source thresholds for
species including:

    Paleas
    Laminamus
    Cucumisis
    Tectonicas

Especially extreme observations require re-verification rather than automatic
production changes.

### Tussock temperature cases

Major and minor disagreements include:

    Ventusa
    Ignis
    Caputus
    Albata
    Triticum
    Pennatis
    Propagito

The strength of disagreement differs by species.

Do not treat every outlier as equally authoritative.

### Gravity around the 0.27 g boundary

Several community observations appear around approximately 0.28 g where
specialist occurrence summaries use a 0.27 g ceiling.

This occurs across more than one genus.

The audit therefore treats the numeric boundary as provenance-sensitive.

Do not simply replace 0.27 with the largest observed number.

---

## Strong Findings Versus Provisional Leads

### Strong enough to carry into CODEX-02

The following model needs have concrete recurring evidence:

- excluded atmosphere semantics;
- excluded galactic-region semantics;
- parent-star/orbital relationship reasoning;
- stellar-context Knowledge;
- nebula-proximity Knowledge;
- exact-system scope.

"Strong enough to carry into CODEX-02" means:

    investigate and implement only if the repository confirms a minimal
    necessary representation

It does not mean:

    every proposed class, field or interface is already approved

### Strong enough for later rule refinement

Examples include:

- named additional body-class paths repeatedly observed and source-supported;
- named additional atmosphere paths with explicit provenance;
- existing positive regional conditions receiving independent corroboration;
- existing atmospheric-composition support validated by Recepta research.

These belong primarily to CODEX-03 or CODEX-04.

### Provisional empirical leads

These remain research evidence rather than production truth:

- isolated dataset minima or maxima;
- very-low-count temperature outliers;
- approximate gravity edges;
- tentative regional language such as "probably";
- unnamed residual "other atmosphere" buckets;
- unverified body-data anomalies;
- colour-variant determinant relationships;
- unresolved numerical nebula proximity;
- unresolved Speculumi threshold;
- Radicoida four-body environmental extrema.

Unknown remains a valid result.

---

## Variant Determinants Remain Separate

Multiple genera use relationships such as:

- stellar class;
- planetary material;

to determine organism colour or variant appearance.

Those facts do not automatically establish occurrence eligibility.

ARGUS must preserve:

    environmental occurrence prediction
        !=
    DSS genus confirmation
        !=
    ScanOrganic species confirmation
        !=
    colour / variant determination

A stellar or material variant relationship does not become an occurrence rule
without independent occurrence evidence.

---

## Evidence Authority Remains Layered

The completed audit preserves distinct evidence roles.

### Frontier observation

Live or historical Frontier journal evidence may establish what the Commander
actually observed.

That is not interchangeable with specialist occurrence Knowledge.

### Specialist occurrence Knowledge

Curated community research may describe occurrence conditions and uncertainty.

That is predictive Knowledge.

It is not a live observation that an organism is present on the current body.

### Environmental prediction

ARGUS may evaluate body/environment facts against specialist Knowledge.

A positive prediction means:

    candidate supported by known conditions

It does not mean:

    organism confirmed present

### DSS narrowing

DSS genus confirmation may narrow candidate interpretation.

It must not manufacture environmental eligibility.

### ScanOrganic species confirmation

A genuine ScanOrganic species observation is authoritative confirmation of the
observed organism.

Later prediction logic must not contradict confirmed Frontier observation merely
because a Partial community rule failed.

---

## Partial Coverage Remains Deliberate

Every current production occurrence rule remains Partial.

That is not unfinished bookkeeping to be erased casually.

It encodes an epistemic boundary.

For a Partial rule:

    represented path matched
        ->
    positive specialist support

but:

    represented path not matched
        -/->
    biological impossibility

This distinction must survive CODEX-02, CODEX-03 and CODEX-04.

Complete genus coverage may only be claimed when evidence actually earns it.

---

## CODEX-01 Exit Criteria Verdict

| Criterion | Verdict | Evidence |
| --- | --- | --- |
| 1 | PASS | All 90 original Odyssey species have species-level audit coverage, and the newer currently relevant Radicoida Unica now has a separate species matrix row without corrupting the original-90 arithmetic. |
| 2 | PASS | All five existing production occurrence shelves have been audited: Bacterium 13, Fungoida 4, Osseus 6, Stratum 8 and Tussock 15, totalling 46 / 46 represented production rules. |
| 3 | PASS | The originally absent genera/species field was enumerated and researched, reaching 44 / 44 originally absent species. Radicoida is separately enumerated as a newer special genus/species. |
| 4 | PASS | Each research batch records source provenance and explicitly distinguishes Frontier evidence, specialist research and empirical cross-reference material. |
| 5 | PASS | Known source disagreements and truth canaries are recorded rather than silently reconciled, including Speculumi, Concha, Electricae, Fumerola, Recepta, Tela, Gelata, Osseus temperature cases, Stratum cases and Tussock cases. |
| 6 | PASS | Every occurrence/evidence dimension required by the currently audited field has been identified: existing body-local dimensions plus excluded atmosphere, excluded region, parent-star/orbital relationship, stellar context, nebula proximity and exact-system scope. |
| 7 | PASS | Every proposed CODEX-02 model/evidence extension has at least one concrete species rule that earns it; recurring gaps have independent corroboration where available. |
| 8 | PASS | CODEX-01 changed research documentation only. Production occurrence architecture and production occurrence rules were not expanded during the audit. |

**EXIT CRITERIA PASSED: 8 / 8**

---

## CODEX-01 Closure Declaration

**CODEX-01: COMPLETE**

The catalogue-and-source audit has completed its owned responsibility.

Its durable result is not:

    a finished biological predictor

Its durable result is:

    a provenance-aware map of what ARGUS knows,
    what ARGUS does not know,
    where existing occurrence Knowledge is incomplete,
    where sources disagree,
    and exactly which missing evidence/condition dimensions have earned
    architectural investigation

No production rule has become authoritative merely because it appears in a
community dataset.

No model gap has been filled speculatively.

No unresolved source conflict has been silently normalized.

The next strategic slice is:

    CODEX-02
        =
    Earned Evidence / Condition Model Extensions

CODEX-02 may address only the minimal model/evidence gaps established by this
audit.

It must not begin by rewriting the 46 represented rules.

That remains CODEX-03.

It must not begin by populating all missing species.

That remains CODEX-04.

---

## CODEX-02 Entry Contract

Before changing production code, CODEX-02 must inspect current repository
ownership and determine the smallest correct representation for each earned
need.

The allowed investigation field is:

1. excluded atmosphere semantics;
2. excluded galactic-region semantics;
3. parent-star / orbital relationship evidence;
4. stellar-context Knowledge;
5. nebula-proximity Knowledge;
6. exact-system scope.

This list identifies earned needs.

It does not pre-approve six new classes or six new abstractions.

Some needs may reuse existing authoritative State or Knowledge.

Some may require a small extension.

Some may remain deferred if the available evidence cannot support correct
semantics.

For each proposed change apply the Gain Test:

    meaningful capability
        or
    clearer ownership
        or
    stronger reliability
        or
    reduced ambiguity

must exceed its added complexity.

Production code begins only after that repository-level review.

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

---

# CODEX-02 Closure Addendum - 2026-08-18

**CODEX-02 VERDICT: COMPLETE**

CODEX-02 has completed the repository/evidence responsibility earned by the
CODEX-01 audit.

Its completion does not mean every biological disagreement has been converted
into a production rule.

Its completion means every one of the six earned needs was investigated and
either:

- implemented with the smallest defensible representation; or
- deliberately deferred because available evidence does not support truthful
  production semantics.

## Implemented minimal extensions

### Excluded atmosphere

Implemented at:

`4bafa2d`

ARGUS now owns explicit excluded-atmosphere occurrence semantics.

Missing atmosphere evidence remains Indeterminate.

No generic negation language was introduced.

### Excluded galactic region

Implemented at:

`603f9a0`

ARGUS now owns explicit excluded-region occurrence semantics.

Region evidence is protected by authoritative system identity.

Partial occurrence coverage remains Partial.

### Exact-system scope

Implemented at:

`db2658d`

ARGUS now owns minimal exact-system occurrence scope using existing stable
`SystemAddress`.

No generic spatial/location framework was introduced.

### Parent / stellar World Knowledge

Implemented through:

- `c0e59ff` - stellar relationship World Knowledge;
- `2b7bd38` - relationship hardening;
- `74815df` - runtime composition and recovery.

The implemented factual owner preserves bounded Frontier evidence for:

- ordered `Parents`;
- body `SemiMajorAxis` when supplied;
- stellar `StarType`;
- stellar `Luminosity`;
- `SystemAddress + BodyID` correlation.

It may resolve the first explicit stellar ancestor represented by Frontier when
the referenced stellar scan is actually known.

It does not invent missing scans or missing parents.

It does not treat `DistanceFromArrivalLS` as parent-star distance.

It does not decide biological occurrence.

## Frontier Warehouse evidence

Read-only investigation of the Commander's genuine Frontier journal archive
covered:

- 105 journal files;
- 3,266 `Scan` events;
- 0 malformed matching lines.

The latest-body family-tree audit found:

- 1,946 planetary bodies;
- 1,842 with an explicit stellar ancestor;
- 1,834 referenced stellar scans resolved;
- 1,834 / 1,834 resolved stars supplied `StarType`;
- 1,834 / 1,834 resolved stars supplied `Luminosity`;
- 702 immediate `Planet` parent cases;
- 699 parent planets resolved;
- 699 / 699 resolved parent planets supplied `SemiMajorAxis`;
- 699 / 699 resolved parent planets agreed with the represented stellar
  ancestor;
- 35 multiple-stellar-ancestor cases;
- 8 unresolved stellar references;
- 3 unresolved immediate planet parents.

The unresolved cases establish an important production boundary:

    hierarchy reference exists
        !=
    referenced body evidence is known

ARGUS must preserve Unknown when the referenced observation is unavailable.

## Clypeus Speculumi

CODEX-02 successfully established authoritative hierarchy/orbital evidence
ownership.

It did not establish a defensible hard Speculumi biological distance rule.

The specialist parent-star distance threshold remains disputed.

The distance referent remains important.

Do not substitute:

`DistanceFromArrivalLS`

for:

`parent-star distance`

without stronger authoritative semantics.

The occurrence condition remains deferred.

## Electricae Pluma

CODEX-02 successfully established bounded stellar World Knowledge for
`StarType`, `Luminosity` and represented stellar ancestry.

The qualifying biological stellar set remains disputed between specialist
sources.

No universal hard-coded Pluma star list is authorized.

The occurrence refinement remains deferred pending stronger semantics.

## Electricae Radialem

Nebula proximity remains conceptually supported specialist occurrence evidence.

Available research still does not establish a defensible universal numerical
meaning for:

`near a nebula`

CODEX-02 therefore did not introduce:

- an invented proximity radius;
- speculative nebula World Knowledge;
- a generic spatial-relation framework.

This is a deliberate Gain-Test result.

Unknown outranks invented geometry.

## CODEX-02 verification

Final production implementation checkpoint:

`74815df`

Complete Core regression:

**856 / 856 GREEN / GIG**

Complete Windows solution:

**GREEN / GIG**

## CODEX-02 exit boundary

CODEX-02 is complete.

The next engineering slice is:

    CODEX-03
        =
    provenance-aware reconciliation and refinement of the 46 represented
    occurrence rules

### CODEX-03 Bacterium Shelf Closure

The represented Bacterium shelf has now completed its CODEX-03 reconciliation.

Verified production state:

- **13 / 13** Bacterium species remain represented;
- all Bacterium occurrence records remain `Partial`;
- existing conservative DSN baselines were preserved;
- condition-path provenance metadata is now available without changing
  evaluator eligibility semantics.

Production refinements accepted during the shelf:

#### Bacterium Omentum

Existing DSN path preserved:

    Neon / NeonRich
        +
    Nitrogen / Ammonia volcanism

Added separately sourced alternative:

    Nitrogen atmosphere
        +
    Icy body
        +
    Nitrogen / Ammonia volcanism

Path provenance:

    EDMC-BioScan + Canonn Research

No empirical numeric extrema were promoted.

#### Bacterium Scopulum

Existing DSN path preserved:

    Neon / NeonRich
        +
    Carbon / Methane volcanism

Added separately sourced alternative:

    Argon atmosphere
        +
    Icy body / Rocky ice body
        +
    Carbon Dioxide / Methane volcanism

Path provenance:

    EDMC-BioScan + Canonn Research

No empirical numeric extrema were promoted.

#### Bacterium Verrata

Existing DSN path preserved:

    Neon / NeonRich
        +
    Water volcanism

Added separately sourced alternative:

    Argon atmosphere
        +
    Icy body / Rocky ice body
        +
    Water volcanism

Path provenance:

    EDMC-BioScan + Canonn Research

No empirical numeric extrema were promoted.

#### Bacterium Tela

No production refinement was accepted.

Tela remains a direct source-conflict canary because specialist evidence does
not establish one defensible universal mandatory-volcanism model.

Preserve the disagreement.

Do not mark Tela Complete.

#### Remaining Bacterium rules

The other represented Bacterium rules were retained without CODEX-03 production
change.

Conservative representation remains distinct from exhaustive biological truth.

Shelf verification:

- Bacterium production species: **13 / 13**;
- Bacterium-focused regression: **GREEN / GIG**;
- complete Core regression: **872 / 872 GREEN / GIG**;
- complete Windows solution: **GREEN / GIG**.

Production checkpoints:

    5481b8c
        feat: add occurrence path provenance metadata

    5432ae3
        feat: add sourced Omentum nitrogen occurrence path

    d158a22
        feat: add sourced Scopulum argon occurrence path

    5b43fda
        feat: add sourced Verrata argon occurrence path

### CODEX-03 Fungoida Shelf Closure

The represented Fungoida shelf has now completed its CODEX-03 reconciliation.

Verified production state:

- **4 / 4** Fungoida species remain represented;
- all four Fungoida occurrence records remain `Partial`;
- existing conservative DSN baselines were preserved;
- no new occurrence evaluator primitive was required.

Production refinements accepted during the shelf:

#### Fungoida Bullarum

Existing DSN path preserved:

    Argon / ArgonRich
        +
    represented maximum gravity 0.27 g

Added separately sourced alternative:

    Nitrogen atmosphere
        +
    Rocky ice body
        +
    no volcanism

Path provenance:

    EDMC-BioScan + Canonn Research

Empirical temperature and gravity extrema were not promoted into universal
biological boundaries.

The existing 0.27 g represented baseline remains a source-backed Partial path,
not a claim that every occurrence above that value is impossible.

#### Fungoida Stabitis

Both existing DSN paths were preserved:

    Water / WaterRich
        +
    represented maximum gravity 0.27 g

and:

    CarbonDioxide / CarbonDioxideRich
        +
    180-195 K represented temperature window
        +
    represented maximum gravity 0.27 g

Both represented paths gained bounded positive regional support for:

    1   Galactic Centre
    4   Odin's Hold
    16  Orion-Cygnus Arm

Path provenance records the DSN body-local occurrence core separately from the
Canonn positive-region support.

Because coverage remains `Partial`, another known region means:

    unsupported by the represented path

not:

    biologically impossible

The separately researched Stabitis Argon / Argon-rich evidence was not promoted
into production during this shelf.

The maintained specialist criteria and current population evidence do not yet
provide one sufficiently aligned, independently supported condition path that
ARGUS can encode without manufacturing certainty.

Preserve that evidence as a research lead.

#### Fungoida Setisis

No CODEX-03 production refinement was accepted.

The conservative represented path and direct Planet-A field corroboration remain
bounded evidence.

They do not establish exhaustive Setisis occurrence truth.

#### Fungoida Gelata

No production refinement was accepted.

Gelata remains a source-conflict canary because specialist evidence disagrees
over volcanism significance.

Do not silently select or average the competing models.

Do not mark Gelata Complete.

### Fungoida CODEX-03 Architecture Result

Fungoida earned no new occurrence evaluator primitive.

The accepted refinements use condition concepts ARGUS already owns:

- atmosphere;
- body class;
- volcanism;
- positive galactic-region support;
- alternative condition paths;
- path-level provenance metadata.

Shelf verification:

- Fungoida production species: **4 / 4**;
- Bullarum focused regression: **5 / 5 GREEN / GIG**;
- Stabitis focused regression: **6 / 6 GREEN / GIG**;
- complete Fungoida regression: **17 / 17 GREEN / GIG**;
- complete Core regression: **883 / 883 GREEN / GIG**;
- complete Windows solution: **GREEN / GIG**.

Production checkpoints:

    6c48bd6
        feat: add sourced Bullarum nitrogen occurrence path

    61b69b2
        feat: add sourced Stabitis regional occurrence support

### CODEX-03 Osseus Shelf Closure

The represented Osseus shelf has now completed its CODEX-03 reconciliation.

Verified production state:

- **6 / 6** Osseus species remain represented;
- all six Osseus occurrence records remain `Partial`;
- existing conservative source-backed baselines were preserved;
- no new occurrence evaluator primitive was required.

Production refinement accepted during the shelf:

#### Osseus Fractus

Existing environmental core preserved:

    CarbonDioxide / CarbonDioxideRich
        +
    Rocky / High Metal Content
        +
    represented maximum gravity 0.27 g

Added:

    NOT Perseus Arm

using:

    ExcludedGalacticRegionIds = [30]

The exclusion is separately provenance-backed.

The conflicting specialist temperature ranges remain deliberately unrepresented.

#### Osseus Pellebantus

Existing environmental core preserved:

    CarbonDioxide / CarbonDioxideRich
        +
    Rocky / High Metal Content
        +
    represented maximum gravity 0.27 g

Added:

    NOT Perseus Arm

using:

    ExcludedGalacticRegionIds = [30]

The conflicting specialist temperature ranges remain deliberately unrepresented.

#### Osseus Discus

No CODEX-03 production refinement was accepted.

The conservative Water / Water-rich Rocky/HMC path remains production Knowledge.

Broader atmosphere and Rocky-Ice observations remain research evidence.

They do not justify an unexplained wildcard or flattened universal path.

#### Osseus Spiralis

No production refinement was accepted.

The direct Planet-A canary remains bounded field corroboration.

The approximately-0.28 g empirical observations do not automatically replace
the represented 0.27 g source-backed ceiling.

#### Osseus Pumice

No production refinement was accepted.

The broad source-backed atmosphere/body path remains intact.

The gravity-boundary disagreement remains research evidence rather than an
automatic new hard limit.

#### Osseus Cornibus

No production refinement was accepted.

The existing positive regional support for Galactic Centre, Ryker's Hope and
Perseus Arm remains represented.

The existing 180-195 K path remains source-backed Partial Knowledge.

Minor empirical edge observations were not promoted into a replacement limit.

### Osseus CODEX-03 Architecture Result

Osseus earned no new occurrence evaluator primitive.

The accepted refinement uses excluded-region semantics already introduced during
CODEX-02.

Shelf verification:

- Osseus production species: **6 / 6**;
- focused exclusion regression: **6 / 6 GREEN / GIG**;
- complete Osseus regression: **14 / 14 GREEN / GIG**;
- complete Core regression: **889 / 889 GREEN / GIG**;
- complete Windows solution: **GREEN / GIG**.

Production checkpoint:

    b7713f7
        feat: add sourced Osseus Perseus exclusions

### CODEX-03 Stratum Shelf Closure

The represented Stratum shelf has now completed its CODEX-03 reconciliation.

Verified production state:

- **8 / 8** Stratum species remain represented;
- all eight Stratum occurrence records remain `Partial`;
- conservative source-backed environmental baselines were preserved;
- no new occurrence evaluator primitive was required.

Production refinements accepted during the shelf:

#### Stratum Excutitus

The represented:

    Rocky
    +
    Carbon Dioxide / Carbon Dioxide-rich / Sulphur Dioxide
    +
    165-190 K

environmental core was preserved.

Added sourced positive regional support for:

    Galactic Centre
    Odin's Hold
    Orion-Cygnus Arm

Production checkpoint:

    fd847ba
        feat: add sourced Excutitus regional occurrence support

#### Stratum Frigus

The represented:

    Rocky
    +
    Carbon Dioxide / Carbon Dioxide-rich / Sulphur Dioxide
    +
    >190 K

environmental core was preserved.

Added positive regional support for:

    Ryker's Hope
    Perseus Arm

and explicit exclusion of:

    Galactic Centre

Production checkpoint:

    0810d0e
        feat: add sourced Frigus regional occurrence support

#### Stratum Limaxus

The represented 165-190 K environmental path was preserved.

Canonn's broad Scutum-Centaurus wording was reconciled against ARGUS's
authoritative Elite region vocabulary and established production precedent.

Added positive support for:

    Inner Scutum-Centaurus Arm
    Outer Scutum-Centaurus Arm

and exclusions for:

    Galactic Centre
    Odin's Hold

Production checkpoint:

    3a0cd5e
        feat: add sourced Limaxus regional occurrence support

#### Stratum Cucumisis

The represented greater-than-190 K environmental path was preserved.

Added positive regional support for:

    Galactic Centre
    Odin's Hold
    Sagittarius-Carina Arm

The empirical 174.78 K observation remains explicit disagreement evidence.

It was not converted into a new production threshold.

Production checkpoint:

    7e1ff32
        feat: add sourced Cucumisis regional occurrence support

### Preserved Stratum Disagreements and Non-Changes

#### Stratum Paleas

The source-backed greater-than-165 K FieldCorroborated path was preserved.

The empirical 158.67 K observation remains research evidence rather than a
replacement universal threshold.

#### Stratum Laminamus

The conservative Rocky / Ammonia / greater-than-165 K path was preserved.

The extreme low-temperature observation remains unresolved.

The qualified regional wording:

    probably Sagittarius-Carina

was not promoted into a hard production condition.

#### Stratum Araneamus

No production refinement was accepted.

The represented Rocky / Sulphur Dioxide / greater-than-165 K path remains
strong source-backed Partial Knowledge.

#### Stratum Tectonicas

The conservative High Metal Content / named-atmosphere /
greater-than-165 K path was preserved.

The extreme low-temperature observation remains unresolved.

The anonymous Canonn category:

    Other Atmospheres

was not converted into a wildcard production condition.

Unknown outranks invention.

### Other Stratum Evidence Boundaries

Empirical gravity observations were not promoted into one universal biological
gravity limit.

Stellar-class variant relationships remain variant Knowledge rather than
occurrence eligibility.

Stratum therefore required Knowledge refinement, not a new occurrence engine.

Test-hygiene checkpoint:

    0ebaf85
        test: remove stratum regional nullability warnings

Shelf verification:

- Stratum production species: **8 / 8**;
- complete Stratum regression: **32 / 32 GREEN / GIG**;
- complete Core regression: **914 / 914 GREEN / GIG**;
- forced test-project rebuild: **0 compiler warnings**;
- complete Windows solution: **GREEN / GIG**.

Latest Stratum production checkpoint:

    7e1ff32
        feat: add sourced Cucumisis regional occurrence support

The next CODEX-03 shelf is Tussock.

Begin with a read-only comparison of all fifteen represented Tussock production
rules against the completed specialist audit before changing production code.

The audit already establishes several important Tussock truth canaries:

- Rocky-only production coverage is demonstrably incomplete;
- Capillum is the strongest body-class canary because recorded occurrence is
  dominated by Rocky-Ice;
- Pennatis and Propagito have missing or disputed less-than-195 K semantics;
- Ventusa and Ignis contain major temperature disagreement;
- Caputus, Albata and Triticum contain additional boundary disagreement;
- multiple species corroborate positive and excluded regional Knowledge;
- the represented 0.27 g boundary remains provenance-sensitive.

Do not copy population proportions or dataset extrema directly into production.

Do not assume Capillum is automatically the first implementation change merely
because it is the clearest canary.

Reconcile the whole fifteen-rule shelf first.

CODEX-04 remains responsible for missing-species population.

BSR-08 remains blocked until occurrence coverage is sufficiently reconciled that
comparative Judgement will not merely compare catalogue completeness.

Brain first.

Model last.

Truth outranks fluency.

Unknown outranks invention.
### CODEX-03 Tussock Shelf Closure

The represented Tussock shelf has completed its CODEX-03 reconciliation.

Verified production state:

- **15 / 15** Tussock species remain represented;
- all fifteen Tussock occurrence records remain `Partial`;
- existing conservative DSN baselines were preserved where source disagreement
  prevents stronger truth;
- no new occurrence evaluator primitive was required.

Accepted production refinements:

#### Tussock Divisa

Production checkpoint:

`e2577b6 - feat: add sourced Divisa Galactic Centre exclusion`

The existing Rocky / Ammonia / Ryker's Hope / Perseus Arm path was preserved.

Canonn's explicit Galactic Centre exclusion is now represented with
path-level provenance.

HMC and approximately-0.28-g evidence remain unresolved.

#### Tussock Serrati

Production checkpoint:

`a4ac2e3 - feat: add sourced Serrati regional occurrence support`

The source-backed Rocky / Carbon-Dioxide-family / 170-175 K core was preserved.

Added sourced positive support for:

- Sagittarius-Carina Arm;
- Ryker's Hope;
- Perseus Arm.

Added sourced exclusion for:

- Galactic Centre.

HMC evidence remains separate unresolved body-class evidence.

#### Tussock Virgam

Production checkpoint:

`f8fc131 - feat: add sourced Virgam occurrence refinement`

The existing DSN Rocky / Water / Water-rich / below-0.27-g path was preserved.

A separately sourced HMC / Water path was added.

Water-rich was not copied onto the HMC path without evidence.

The conservative gravity intersection does not claim higher-gravity Virgam is
impossible because coverage remains `Partial`.

#### Tussock Capillum

Production checkpoint:

`62f1bb8 - feat: add sourced Capillum Rocky-Ice occurrence path`

The existing DSN Rocky / Argon-family and Rocky / Methane-family paths were
preserved with their represented below-0.27-g ceiling.

A separate Canonn path now represents:

- Rocky ice body;
- Argon or Methane.

The new empirical Rocky-Ice path deliberately has no hard gravity condition.

Canonn's approximately-0.28-g observation and DSN's 0.27-g Tussock ceiling
remain a recorded disagreement rather than being averaged or silently replaced.

Argon-rich and Methane-rich were not copied onto the empirical Rocky-Ice path
without source support.

### Tussock Rules Preserved Without Further Production Change

#### Pennata

No additional production refinement was accepted.

The represented DSN atmosphere / body / temperature core remains strong.

The small HMC population and regional-distribution evidence remain useful
research leads, but the current evidence does not require another production
path to complete CODEX-03 reconciliation.

#### Ventusa

No production refinement was accepted.

The DSN 155-160 K band remains represented.

The much broader empirical temperature population remains a major truth canary.

#### Ignis

No production refinement was accepted.

The DSN 160-170 K band remains represented.

The broader empirical temperature population remains unresolved.

#### Cultro

No production refinement was accepted.

The existing FieldCorroborated Rocky / Ammonia / positive-region path remains
bounded useful Knowledge.

HMC and approximately-0.28-g evidence remain unresolved.

#### Catena

No production refinement was accepted.

Existing Scutum-Centaurus positive support remains useful.

The specialist phrase:

`Galactic Central regions`

does not currently have a sufficiently defended finite mapping to Elite region
IDs.

ARGUS therefore does not invent an exclusion set.

HMC and gravity disagreement also remain visible.

#### Pennatis

No production refinement was accepted.

DSN describes a below-195-K relationship that is absent from production, while
the empirical population contains observations slightly above 195 K.

That conflict remains explicit.

#### Albata

No production refinement was accepted.

The represented 175-180 K DSN path remains Partial.

Sub-175-K empirical observations remain boundary-disagreement evidence.

#### Propagito

No production refinement was accepted.

DSN below-195-K semantics conflict with empirical observations above that
boundary.

No blended threshold was invented.

#### Caputus

No production refinement was accepted.

The represented 180-190 K DSN path remains Partial.

The 158.67-K empirical observation remains a temperature truth canary.

#### Triticum

No production refinement was accepted.

The represented 190-195 K DSN path remains Partial.

Empirical observations above 195 K remain an unresolved upper-edge case.

#### Stigmasis

No production refinement was accepted.

The Rocky / Sulphur-Dioxide core remains represented.

The small HMC population and approximately-0.28-g gravity evidence are not
promoted into a new universal production path.

### Tussock CODEX-03 Architecture Result

Tussock earned no new occurrence evaluator primitive.

The accepted work uses existing ARGUS concepts:

- alternative condition paths;
- body class;
- atmosphere;
- temperature;
- gravity;
- positive region;
- excluded region;
- path-level provenance.

The shelf preserves the central CODEX law:

    empirical observation
        !=
    universal biological boundary

and:

    Partial unmatched path
        !=
    biological impossibility

Final verification:

- Tussock production species: **15 / 15**;
- complete Tussock regression: **36 / 36 GREEN / GIG**;
- complete Core regression: **939 / 939 GREEN / GIG**;
- forced test-project rebuild: **0 compiler warnings**;
- complete Windows solution: **GREEN / GIG**.

### CODEX-03 Closure Declaration

**CODEX-03: COMPLETE**

All five represented production occurrence shelves have completed
provenance-aware reconciliation:

- Bacterium: 13 / 13;
- Fungoida: 4 / 4;
- Osseus: 6 / 6;
- Stratum: 8 / 8;
- Tussock: 15 / 15.

Total represented production field reconciled:

**46 / 46**

CODEX-03 completion does not mean all occurrence Knowledge is Complete.

Every represented production rule remains `Partial`.

Known disagreement remains disagreement.

Unknown remains preferable to invention.

The next Operation CODEX slice is:

    CODEX-04
        =
    missing-species / missing-occurrence-path population

Begin CODEX-04 with a read-only entry reconciliation against the current
post-CODEX-03 production model before selecting the first population slice.

BSR-08 remains blocked until CODEX-04 removes enough catalogue-coverage bias for
comparative biological Judgement to be meaningful.

Brain first.

Model last.

Truth outranks fluency.

Unknown outranks invention.

---

### Clypeus Lacrimam - APPROVED FOR TEST-FIRST PRODUCTION

Identity:

    $Codex_Ent_Clypeus_01
    Clypeus Lacrimam
    8,418,000 Cr

Repository checkpoint entering focused disposition:

    2b84f89
        docs: seal Frutexa Fera production boundary

Current hard implementation checkpoint:

    eb8c961
        feat: add sourced Frutexa Fera occurrence rule

Focused disposition:

    COMPLETE / READ ONLY

Retrieved UTC:

    2026-08-21T10:32:40.7789158+00:00

Repository verification:

    Core:
        1365 / 1365 GREEN / GIG

    repository writes:
        NONE

    Warehouse writes:
        NONE

Current specialist retrieval:

    Canonn Research:

        HTTP 200

        SHA256:
            caef35c0ff0104a6a4c14b08cf233314f4639a106123deb81656bf8aa8babed9

    Deep Space Network:

        HTTP 200

        SHA256:
            805a41d1552033ae6b4fcb483f9ffe9f27c9f66f01b0cd4c05b963ab28e71fec

    EDMC-BioScan:

        HTTP 200

        SHA256:
            0071d7111443a50ba031be23810b7065f4a13632c18c74ae96eaad0e0147857a

Current source extraction issues:

    NONE DETECTED

Commander Warehouse:

    journals searched:
        105

    raw Clypeus hits:
        0

    parsed Clypeus hits:
        0

    CodexEntry anchors:
        0

    distinct exact body keys:
        0

    candidate-hit JSON failures:
        0

Therefore:

    FieldCorroborated:
        NOT EARNED

    SpecialistReference:
        APPROVED

Production approval:

    APPROVED FOR TEST-FIRST PRODUCTION

Confidence:

    SpecialistReference

Coverage:

    Partial

Exactly two ConditionSets are approved.

Approved ConditionSet 1:

    Rocky body
        +
    CarbonDioxide
        +
    SurfaceTemperatureK > 190 K
        +
    SurfaceGravityG <= 0.27 g

Approved ConditionSet 2:

    Rocky body
        +
    Water
        +
    SurfaceTemperatureK > 190 K
        +
    SurfaceGravityG <= 0.27 g

Temperature representation:

    minimum:
        190 K

    minimum inclusive:
        false

    maximum:
        none

Temperature provenance and disagreement:

    Deep Space Network currently states:

        Mean temperature superior to 190 K

    Deep Space Network presents that condition beneath the combined:

        Carbon Dioxide or Water

    occurrence statement.

    Current Canonn population evidence includes observations displayed at:

        190.00 K

    Current EDMC-BioScan represents:

        CarbonDioxide:
            minimum temperature 190 K

        Water:
            no temperature minimum

ARGUS does not average those source forms.

ARGUS does not silently convert:

    > 190 K

into:

    >= 190 K

merely because empirical observations or another predictor reach the boundary.

ARGUS uses the maintained DSN greater-than-190-K baseline conservatively for
both approved atmosphere paths while preserving the current empirical
disagreement in provenance.

Because Coverage remains Partial, an exact-190-K nonmatch is:

    Indeterminate

not:

    Impossible

Gravity representation:

    maximum:
        0.27 g

    maximum inclusive:
        true

    minimum:
        none

Gravity provenance:

    Deep Space Network maintained maximum:
        0.27 g

    EDMC-BioScan empirical maximum:
        0.276 g

    Canonn genus-level wording:
        less than 0.28 g

Do NOT widen the maintained rule to 0.276 or 0.28 g merely from empirical or
rounded community boundaries.

Body-class provenance:

    Current Canonn Lacrimam population:
        Rocky

    Current EDMC-BioScan:
        Rocky body

Approved body class:

    Rocky body

Atmosphere provenance:

    Deep Space Network:
        Carbon Dioxide or Water

    Current Canonn:
        Carbon Dioxide or Water

    Current EDMC-BioScan:
        CarbonDioxide and Water paths

The two approved atmosphere paths remain separate ConditionSets so future
path-specific provenance can be refined without flattening them into one
unexplained rule.

Do NOT promote:

    minimum gravity 0.04 g

    BioScan maximum gravity 0.276 g

    Canonn genus-level 0.28-g wording as a replacement maximum

    pressure

    mandatory no-volcanism

    Water volcanism

    Insignificant volcanism

    maximum temperature

    galactic-region restriction

    stellar class as occurrence eligibility

Pressure remains:

    provenance only

Volcanism remains:

    provenance only

Current Canonn galactic-arm result:

    No Preference

Therefore no positive or excluded galactic-region condition is approved.

Stellar class remains:

    colour-variant context

not:

    occurrence eligibility

No new evaluator primitive is required.

Existing ARGUS condition semantics already support:

    alternative ConditionSets

    minimum numeric boundaries with explicit inclusivity

    maximum numeric boundaries with explicit inclusivity

Outside represented Partial Knowledge:

    Indeterminate

not:

    Impossible

This approval does NOT mean Lacrimam is represented yet.

Production occurrence state remains:

    ABSENT

Clypeus production catalogue remains:

    0 / 3 represented

Original Odyssey field remains:

    72 / 90 represented

Original Odyssey field missing remains:

    18 / 90

Clypeus Margaritus remains:

    CANDIDATE / NOT APPROVED BY THIS SLICE

Reason:

    it is a related but separate species contract and is not required to earn
    the smallest defensible Lacrimam implementation slice.

Clypeus Speculumi remains:

    DEFERRED / SPECIAL

Reason:

    Deep Space Network still requires parent-star distance.

    EDMC-BioScan still carries a distance rule.

    Current Canonn species material does not currently state that distance
    requirement.

    ARGUS does not yet own a defended parent-star-distance occurrence fact.

Do not flatten Speculumi parent-star distance into:

    DistanceFromArrivalLS

The original CODEX-01 Clypeus audit row remains historical evidence and is not
rewritten to pretend Lacrimam was already approved at that earlier checkpoint.

### Exact next action

Perform a read-only Clypeus Lacrimam production-shape reconnaissance.

The reconnaissance must inspect:

    how a currently absent genus receives a new occurrence-rule shelf

    how that shelf is added to ExobiologyOccurrenceCatalogue

    the current ConditionSet construction pattern

    the nearest existing tests for a new genus / first represented species

    whether a genus-level coverage test already exists or must be earned

After repository shape is verified:

    create focused Lacrimam tests
        ->
    establish genuine RED while Lacrimam is absent
        ->
    add exactly the two approved Partial ConditionSets
        ->
    focused GREEN
        ->
    Clypeus regression
        ->
    complete Core regression
        ->
    Mission Control Windows build
        ->
    exact production commit
        ->
    continuity reconciliation

Do not widen the approved contract during implementation.

Do not bundle Margaritus into the Lacrimam production commit.

Do not implement Speculumi.

Do not invent parent-star distance semantics.

CODEX-04 remains active.

Do not begin BSR-08.

---

### Clypeus Lacrimam - REPRESENTED / PRODUCTION SEALED

Production implementation checkpoint:

    5c2b418
        feat: add sourced Clypeus Lacrimam occurrence rule

Approval checkpoint:

    07afa0b
        docs: approve Clypeus Lacrimam production path

Status:

    REPRESENTED / PRODUCTION SEALED

Identity:

    $Codex_Ent_Clypeus_01
    Clypeus Lacrimam
    8,418,000 Cr

Confidence:

    SpecialistReference

Coverage:

    Partial

Production representation:

    exactly two ConditionSets

ConditionSet 1:

    Rocky body
        +
    CarbonDioxide
        +
    SurfaceTemperatureK > 190 K
        +
    SurfaceGravityG <= 0.27 g

ConditionSet 2:

    Rocky body
        +
    Water
        +
    SurfaceTemperatureK > 190 K
        +
    SurfaceGravityG <= 0.27 g

Temperature semantics:

    minimum:
        190 K

    minimum inclusive:
        false

Gravity semantics:

    maximum:
        0.27 g

    maximum inclusive:
        true

Not promoted into production occurrence law:

    minimum gravity 0.04 g

    BioScan maximum gravity 0.276 g

    Canonn less-than-0.28-g wording as a replacement maximum

    pressure

    mandatory volcanism

    maximum temperature

    galactic-region restriction

    stellar class as occurrence eligibility

Commander Warehouse:

    journals searched:
        105

    Clypeus raw hits:
        0

    parsed hits:
        0

    CodexEntry anchors:
        0

    exact body keys:
        0

Therefore:

    FieldCorroborated:
        NOT EARNED

Verification evidence:

    genuine test-first RED:
        20 / 20 focused tests failed while Lacrimam production was absent

    focused Lacrimam:
        20 / 20 GREEN / GIG

    broad Clypeus filter:
        21 / 21 GREEN / GIG

    broad-filter extra pre-existing test:
        ExobiologyGenusResolverRawIdentifierTests
        .Resolve_HistoricFrontierClypeusTypo_ReturnsClypeus

    complete Core:
        1385 / 1385 GREEN / GIG

    Mission Control Windows build:
        GREEN / GIG

    git diff --check:
        GREEN

Production files:

    src/Argus.Core/Exobiology/ClypeusOccurrenceRules.cs

    src/Argus.Core/Exobiology/ExobiologyOccurrenceCatalogue.cs

Test files:

    tests/Argus.Core.Tests/Exobiology/ClypeusLacrimamOccurrenceRulesTests.cs

    tests/Argus.Core.Tests/Exobiology/ClypeusOccurrenceRulesCoverageTests.cs

Current Clypeus state:

    Clypeus Lacrimam:
        REPRESENTED

    Clypeus Margaritus:
        ABSENT

    Clypeus Speculumi:
        ABSENT / DEFERRED / SPECIAL

    Clypeus:
        1 / 3 represented

    CompleteGenusCoverage:
        false for Clypeus

Current original-Odyssey field:

    73 / 90 represented

Current original-Odyssey missing:

    17 / 90

Clypeus Speculumi remains deferred because:

    Deep Space Network currently retains a parent-star-distance requirement.

    EDMC-BioScan currently retains a distance rule.

    current Canonn species material does not state the same requirement.

    ARGUS does not currently own a defended parent-star-distance occurrence fact.

Do not substitute:

    DistanceFromArrivalLS

for parent-star distance.

Clypeus Margaritus remains:

    a possible future candidate

not:

    the automatically selected next implementation

The fact that Margaritus is adjacent to Lacrimam in the same genus is not
sufficient reason to choose it.

CODEX-04 remains active.

### Exact next action

Perform a read-only CODEX-04 remaining-field prioritization.

Evaluate the current 73 / 90 represented field and 17 remaining original-Odyssey species.

The prioritization must consider:

    capability gain

    source confidence

    architectural cost

    unresolved semantic dependencies

    whether implementation would reduce catalogue bias meaningfully

Do not automatically choose Margaritus merely because Lacrimam has just been
implemented.

Do not automatically choose Flabellum merely because it is the remaining
Frutexa species.

Do not manufacture catalogue completeness.

Do not begin BSR-08 until CODEX-04 has reduced the accepted occurrence-coverage
bias sufficiently.

Brain first.

Model last.

Truth outranks fluency.

Unknown outranks invention.

---

### Concha Biconcavis - CURRENT-SOURCE RECONCILED / APPROVED FOR TEST-FIRST PRODUCTION

Date:

    2026-08-21

Repository checkpoint used for reconciliation:

    a32b1d1
        docs: seal Clypeus Lacrimam production boundary

Identity:

    $Codex_Ent_Conchas_04
    Concha Biconcavis
    19,010,800 Cr

State at reconciliation checkpoint:

    ABSENT FROM PRODUCTION

    no Concha occurrence shelf

    no Concha occurrence catalogue wiring

Current-source reconciliation:

    COMPLETE

Production approval created by this handover:

    YES
        TEST-FIRST PRODUCTION ONLY

No production code is changed by this documentation seal.

#### Current source provenance

Canonn Research:

    retrieved 2026-08-21

    source SHA256:
        71d604b05f132f11727f3172218b027a108964e78c4e57dff17085763fd37fed

Deep Space Network:

    retrieved 2026-08-21

    source SHA256:
        03ff514543ac11ff4d212af90e3e60b4122a90ea2800e1987213563c4a62f54e

EDMC-BioScan:

    retrieved 2026-08-21

    source SHA256:
        2b5e7be6e0ccf2ac9a8d671067d5943464f18100068dae0e6a4b332134dd2371

The automated reconciliation reported eleven missing static Canonn extraction
markers.

That was extraction drift, not evidence that the current Canonn data was absent.

Direct current source inspection confirmed the Biconcavis section contains:

    Planetary Body Type:
        High Metal Content 2%
        Rocky 98%

    Atmosphere:
        Nitrogen

    Volcanism:
        None

    observed temperature:
        42.76 K to 51.84 K

    observed pressure:
        0.000988365 atm to 0.009542105 atm

    observed gravity:
        0.05 G to 0.27 G

    Galactic Arm Preference:
        No obvious preference
        low discovery volume noted

Deep Space Network currently establishes the maintained broad occurrence core:

    thin Nitrogen atmosphere
        +
    maximum gravity 0.27 G

Deep Space Network does not state a Biconcavis-specific:

    body class
    temperature window
    minimum gravity
    pressure ceiling
    volcanism requirement
    regional restriction

Current EDMC-BioScan represents:

    Nitrogen
    Rocky body / High metal content body
    minimum gravity 0.053 G
    maximum gravity 0.275 G
    temperature 42 K to 52 K
    maximum pressure 0.0047
    volcanism None

BioScan also carries a current value:

    16,777,215 Cr

which disagrees with:

    ARGUS:
        19,010,800 Cr

    current Canonn:
        19,010,800 Cr

The BioScan value discrepancy does not redefine the ARGUS value catalogue.

#### Commander Warehouse

Current Commander Warehouse search:

    Frontier journals searched:
        105

    raw Biconcavis hits:
        0

    parsed hits:
        0

    CodexEntry anchors:
        0

    exact body keys:
        0

Therefore:

    FieldCorroborated:
        NOT EARNED

#### Production disposition

Approved confidence:

    SpecialistReference

Approved coverage:

    Partial

Approved represented ConditionSet:

    AtmosphereTypes:
        Nitrogen

    PlanetClasses:
        Rocky body
        High metal content body

    SurfaceGravityG:
        maximum 0.27
        maximum inclusive true

No minimum gravity.

No temperature constraint.

No pressure constraint.

No volcanism requirement.

No galactic-region restriction.

No stellar occurrence requirement.

No material occurrence requirement.

No new evaluator primitive.

Rationale:

    Nitrogen + maximum 0.27 G is the maintained Deep Space Network core.

    Current Canonn and current BioScan independently align on Rocky / HMC body
    classes.

    Deep Space Network does not contradict those body classes; it simply does
    not state them in the Biconcavis species conditions.

    The rule remains Partial, so ARGUS does not claim exhaustive Biconcavis
    biology.

Do not promote as universal law:

    observed / empirical 42-52 K temperature range

    observed / empirical minimum gravity

    BioScan 0.275-G extension

    BioScan pressure ceiling

    Canonn observed pressure extrema

    no-volcanism population correlation

    low-volume regional observations

The current Canonn population exceeds the BioScan pressure ceiling.

Pressure therefore specifically remains provenance rather than represented
universal occurrence truth.

Variant-material relationships remain variant determinants.

They are not occurrence eligibility.

#### Catalogue state remains unchanged until production code exists

Original Odyssey field:

    73 / 90 represented

Original Odyssey missing:

    17 / 90

Concha:

    0 / 4 represented

Concha complete:

    false

CODEX-04:

    ACTIVE

BSR-08:

    BLOCKED

#### Exact next action

Begin Concha Biconcavis test-first production from the approved contract.

Before writing production code:

    verify repository HEAD and worktree

    inspect current occurrence-shelf and coverage-test conventions

    establish a genuine RED while Concha production remains absent

The expected production slice should remain minimal:

    one Concha Biconcavis occurrence rule
    one Concha occurrence shelf
    catalogue wiring
    focused Biconcavis regression
    Concha coverage regression

Do not bundle:

    Concha Renibus
    Concha Aureolas
    Concha Labiata

Do not mark Concha complete.

Do not introduce new occurrence architecture.

After genuine RED:

    implement only the approved Partial Biconcavis rule

    run focused Biconcavis tests

    run broad Concha regression

    run complete Core regression

    run Mission Control Windows build

    run git diff --check

    commit production separately

    reconcile continuity again after verified production

Brain first.

Model last.

Truth outranks fluency.

Unknown outranks invention.

---

## CODEX-04 Production Closure - Concha Biconcavis

Date:

    2026-08-21

Production implementation:

    a06a937
        feat: add sourced Concha Biconcavis occurrence rule

The earlier Concha research and approval sections remain historical evidence
of the research and pre-production checkpoints.

This closure records the current production result.

### Production result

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
        +
    Rocky body OR High metal content body
        +
    SurfaceGravityG <= 0.27 G inclusive

Explicit non-promotions:

    empirical minimum gravity
    observed / empirical 42-52 K temperature range
    BioScan 0.275-G extension
    BioScan pressure ceiling
    volcanism
    positive or excluded galactic region
    stellar occurrence
    material occurrence

Commander Warehouse:

    105 Frontier journals searched
    zero Biconcavis evidence

Therefore:

    FieldCorroborated:
        NOT EARNED

No new evaluator primitive was required.

### Test-first evidence

Before production:

    focused Concha regressions:
        15 / 15 RED

    failure cause:
        Biconcavis absent from ExobiologyOccurrenceCatalogue
        Concha shelf membership empty

After production:

    focused Biconcavis / Concha:
        15 / 15 GREEN / GIG

    broad Concha:
        15 / 15 GREEN / GIG

    complete Core:
        1400 / 1400 GREEN / GIG

    complete Windows solution:
        GREEN / GIG
        0 warnings
        0 errors

    git diff --check:
        GREEN / GIG

### Catalogue state after production

Original Odyssey field:

    74 / 90 represented

Original Odyssey missing:

    16 / 90

Concha:

    1 / 4 represented

Concha complete:

    false

CODEX-04:

    ACTIVE

BSR-08:

    BLOCKED

### Exact next action

Perform a read-only CODEX-04 remaining-field prioritization against the
current 16 missing original-Odyssey species.

Do not automatically select another Concha species.

Do not bypass an explicit source conflict or semantic deferral merely to
reduce the missing count.

No next species is production-approved by this closure.

Brain first.

Model last.

Truth outranks fluency.

Unknown outranks invention.

---

## CODEX-04 Production Closure - Fumerola Nitris

Date:

    2026-08-22

Production implementation:

    4651428
        feat: add sourced Fumerola Nitris occurrence rule

Earlier Fumerola research remains historical evidence.

This closure records the current production result.

### Production result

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
        +
    Icy body
        +
    nitrogen OR ammonia volcanism
        +
    SurfaceGravityG <= 0.27 G inclusive

Explicit non-promotions:

    Rocky-Ice body
    Rocky body
    Neon and other atmosphere families
    empirical minimum gravity
    empirical temperature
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

No new evaluator primitive was required.

### Test-first evidence

Before production:

    focused Fumerola regressions:
        15 / 15 RED

    failure cause:
        Nitris absent from ExobiologyOccurrenceCatalogue
        Fumerola shelf membership empty

After production:

    focused Nitris / Fumerola:
        15 / 15 GREEN / GIG

    broad Fumerola:
        15 / 15 GREEN / GIG

    complete Core:
        1415 / 1415 GREEN / GIG

    complete Windows solution:
        GREEN / GIG
        0 warnings
        0 errors

    git diff --check:
        GREEN / GIG

### Catalogue state after production

Original Odyssey field:

    75 / 90 represented

Original Odyssey missing:

    15 / 90

Fumerola:

    1 / 4 represented

Fumerola complete:

    false

CODEX-04:

    ACTIVE

BSR-08:

    BLOCKED

### Exact next action

Perform a read-only CODEX-04 remaining-field prioritization against the
current 15 missing original-Odyssey species.

Do not automatically select another Fumerola species.

Do not bypass explicit source conflicts or semantic deferrals merely to
reduce the missing count.

No next species is production-approved by this closure.

Brain first.

Model last.

Truth outranks fluency.

Unknown outranks invention.

---

## CODEX-04 Production Closure - Recepta Umbrux

Date:

    2026-08-22

Production implementation:

    48c3f03
        feat: add sourced Recepta Umbrux occurrence rule

Full production commit:

    48c3f034eb91c05e463d5acd9aa46c7601b2ef00

Earlier Recepta research remains historical evidence.

This closure records the current production result.

### Production result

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
        +
    Rocky body
        OR High metal content body
        OR Icy body
        OR Rocky ice body
        +
    SurfaceGravityG <= 0.27 G inclusive

Explicit non-promotions:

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

The available session evidence does not earn FieldCorroborated.

Production therefore remains SpecialistReference / Partial.

No new evaluator primitive was required.

### Test-first evidence

Before production:

    focused Recepta regressions:
        15 / 15 RED

    failure cause:
        Umbrux absent from ExobiologyOccurrenceCatalogue
        Recepta shelf membership empty

After production:

    focused Umbrux / Recepta:
        15 / 15 GREEN / GIG

    broad Recepta:
        15 / 15 GREEN / GIG

    complete Core:
        1430 / 1430 GREEN / GIG

    complete Windows solution:
        GREEN / GIG
        0 warnings
        0 errors

    git diff --check:
        GREEN / GIG

### Catalogue state after production

Original Odyssey field:

    76 / 90 represented

Original Odyssey missing:

    14 / 90

Recepta:

    1 / 3 represented

Recepta complete:

    false

CODEX-04:

    ACTIVE

BSR-08:

    BLOCKED

### Exact next action

Perform a read-only CODEX-04 remaining-field prioritization against the
current 14 missing original-Odyssey species.

Do not automatically select another Recepta species.

Do not bypass explicit source conflicts or semantic deferrals merely to
reduce the missing count.

No next species is production-approved by this closure.

Brain first.

Model last.

Truth outranks fluency.

Unknown outranks invention.

---

## CODEX-04 Production Closure - Clypeus Margaritus

Date:

    2026-08-22

Production commit:

    be45df1
        feat: add sourced Clypeus Margaritus occurrence rule

Full production commit:

    be45df1e4cc1fdc568e5873331014c73f816ada3

Status:

    REPRESENTED / PRODUCTION VERIFIED / CONTINUITY SEAL PENDING

Identity:

    $Codex_Ent_Clypeus_02
    Clypeus Margaritus
    11,873,200 Cr

Confidence:

    SpecialistReference

Coverage:

    Partial

Represented production occurrence law:

    ConditionSet 1:
        High metal content body
        CarbonDioxide atmosphere
        SurfaceTemperatureK > 190 K
        SurfaceGravityG <= 0.27 G inclusive

    ConditionSet 2:
        High metal content body
        Water atmosphere
        SurfaceTemperatureK > 190 K
        SurfaceGravityG <= 0.27 G inclusive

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

Commander Warehouse evidence:

    105 Frontier journals searched
    0 Margaritus text hits
    0 CodexEntry matching lines
    0 ScanOrganic matching lines

Therefore:

    FieldCorroborated: NOT EARNED

Verification:

    genuine test-first RED: 20 / 20 failed while production was absent
    focused Margaritus: 20 / 20 GREEN / GIG
    broad Clypeus regression: GREEN / GIG
    complete Core: 1449 / 1449 GREEN / GIG
    authoritative Windows solution: GREEN / GIG
    warnings: 0
    errors: 0
    git diff --check: GREEN / GIG

Architecture result:

    no new occurrence evaluator primitive
    existing Clypeus shelf and catalogue wiring reused

Occurrence-field result:

    77 / 90 represented
    13 / 90 missing
    Clypeus 2 / 3 represented / incomplete

Clypeus Speculumi remains deferred.

CODEX-04 remains active.

BSR-08 remains blocked.

Exact next action:

    read-only CODEX-04 remaining-field prioritization across the 13 missing original-Odyssey species

No next species is approved by this closure.

Do not automatically continue Clypeus.

Do not bypass active truth deferrals.

---

## CODEX-04 Production Closure - Recepta Conditivus

Date:

    2026-08-22

Production commit:

    641eb27
        feat: add sourced Recepta Conditivus occurrence rule

Full production commit:

    641eb27077d4ed3ce40bf241cb4889af91cebf2e

Status:

    REPRESENTED / PRODUCTION VERIFIED / CONTINUITY SEAL PENDING

Identity:

    $Codex_Ent_Recepta_03
    Recepta Conditivus
    14,313,700 Cr

Confidence:

    SpecialistReference

Coverage:

    Partial

Represented production occurrence law:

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

Commander Warehouse evidence:

    105 Frontier journals searched
    zero Conditivus matches

FieldCorroborated:

    NOT EARNED

Verification:

    genuine test-first RED: 16 / 16 failed while production was absent
    focused Conditivus GREEN: 16 / 16 passed
    broad Recepta regression: GREEN / GIG
    complete Core regression: GREEN / GIG
    authoritative Windows solution: GREEN / GIG
    warnings: 0
    errors: 0
    git diff --check: GREEN / GIG

Architecture result:

    no new occurrence evaluator primitive
    existing Recepta catalogue wiring reused

Occurrence-field result:

    78 / 90 represented
    12 / 90 missing
    Recepta 2 / 3 represented / incomplete

Recepta Deltahedronix remains deferred.

CODEX-04 remains active.

BSR-08 remains blocked.

Exact next catalogue action:

    read-only CODEX-04 prioritization across the remaining 12 species

No next species is approved by this closure.

A live ARGUS verification session may occur before catalogue work resumes.

---

## CODEX-04 Production Closure - Renibus, Aquatis and Carbosis

Date:

    2026-08-22

Production commit:

    e87b132
        feat: add sourced Renibus Aquatis and Carbosis occurrence rules

Full production commit:

    e87b132e8d81da908fff5797d03ec104734615d3

Status:

    REPRESENTED / PRODUCTION VERIFIED

### Concha Renibus

Identity:

    $Codex_Ent_Conchas_01
    Concha Renibus
    4,572,400 Cr

Confidence:

    SpecialistReference

Coverage:

    Partial

Represented paths:

    CarbonDioxide
    + Rocky body OR High metal content body
    + 180 K <= temperature <= 195 K
    + gravity <= 0.27 G

    OR

    Water
    + Rocky body OR High metal content body
    + gravity <= 0.27 G

CarbonDioxideRich and WaterRich remain unpromoted because current source wording is internally broader at genus-summary level than at species-specific level.

Ammonia, Methane, minimum gravity, pressure, volcanism, region and variant or material relationships remain unpromoted.

Commander Warehouse:

    105 Frontier journals searched
    zero Renibus matches

FieldCorroborated:

    NOT EARNED

### Fumerola Aquatis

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
    + gravity <= 0.27 G

Rocky-body breadth and empirical temperature, pressure and minimum-gravity refinements remain unpromoted.

Commander Warehouse:

    105 Frontier journals searched
    zero Aquatis matches

FieldCorroborated:

    NOT EARNED

### Fumerola Carbosis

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
    + gravity <= 0.27 G

Additional body/path breadth and empirical temperature, pressure and minimum-gravity refinements remain unpromoted.

Commander Warehouse:

    105 Frontier journals searched
    zero Carbosis matches

FieldCorroborated:

    NOT EARNED

### Verification

    genuine test-first batch RED: 42 / 42 failed while production was absent
    focused batch GREEN: 42 / 42 passed
    broad Concha / Fumerola regression: GREEN / GIG
    complete Core regression: GREEN / GIG
    authoritative Windows solution: GREEN / WARNING-CLEAN / GIG
    git diff --check: GREEN / GIG

Architecture result:

    no new occurrence evaluator primitive
    existing Concha and Fumerola catalogue wiring reused

Occurrence-field result:

    81 / 90 represented
    9 / 90 missing
    Concha 2 / 4 represented / incomplete
    Fumerola 3 / 4 represented / incomplete

All nine remaining missing species are active truth-canaries:

- Aleoida Spica
- Clypeus Speculumi
- Concha Aureolas
- Concha Labiata
- Electricae Pluma
- Electricae Radialem
- Frutexa Flabellum
- Fumerola Extremus
- Recepta Deltahedronix

CODEX-04 remains active.

BSR-08 remains blocked pending occurrence-bias reassessment.

Exact next action:

    perform one read-only truth-canary resolution campaign across all nine remaining species

No remaining species is production-approved by this closure.

---

## CODEX-04 Production Closure - Labiata, Extremus and Deltahedronix

Date:

    2026-08-22

Production commit:

    0cc65e7
        feat: add sourced Labiata Extremus and Deltahedronix occurrence rules

Full production commit:

    0cc65e799ea8d3ad90e564108b9265b85fe904a9

### Verification

    genuine test-first RED: 42 / 42
    focused GREEN: 42 / 42
    broad Concha / Fumerola / Recepta regression: GREEN / GIG
    complete Core regression: GREEN / GIG
    authoritative Windows solution: GREEN / WARNING-CLEAN / GIG
    git diff --check: GREEN / GIG

### Concha Labiata

    $Codex_Ent_Conchas_03
    2,352,400 Cr
    SpecialistReference / Partial

Represented:

    CarbonDioxide + Rocky/HMC + temperature < 190 K + gravity <= 0.27 G

The wider empirical temperature envelope and additional disputed refinements remain unpromoted.

Commander observations exist, but environmental-path corroboration is not yet established.

FieldCorroborated: NOT EARNED

### Fumerola Extremus

    $Codex_Ent_Fumerolas_02
    16,202,800 Cr
    SpecialistReference / Partial

Represented:

    non-Helium + Rocky/HMC + silicate/iron/metallic/rocky volcanism + gravity <= 0.27 G

Conflicting ammonia/nitrogen volcanic wording remains unpromoted.

FieldCorroborated: NOT EARNED

### Recepta Deltahedronix

    $Codex_Ent_Recepta_02
    16,202,800 Cr
    SpecialistReference / Partial

Represented:

    SulphurDioxide + Rocky/HMC + gravity <= 0.27 G

Known CarbonDioxide occurrence remains an explicit game/Codex discrepancy.

FieldCorroborated: NOT EARNED

### Occurrence-field result

    84 / 90 represented
    6 / 90 missing

Fumerola has 4 / 4 species represented but occurrence Knowledge remains Partial.

Recepta has 3 / 3 species represented but occurrence Knowledge remains Partial.

Remaining unresolved truth-canaries:

- Aleoida Spica
- Clypeus Speculumi
- Concha Aureolas
- Electricae Pluma
- Electricae Radialem
- Frutexa Flabellum

CODEX-04 remains active.

BSR-08 remains blocked pending the explicit six-canary occurrence-bias impact reassessment.

Do not force 90 / 90.

Exact next action:

    perform one read-only six-canary BSR impact and capability assessment

---

## CODEX-05/06 Regression Closure and BSR-08 Gate Decision

Date:

    2026-08-22

Test-only checkpoint:

    17c90ba
        test: close CODEX-05 and CODEX-06 regression gate

### CODEX-05

Status:

    COMPLETE

Focused broad-prediction characterization:

    15 tests

The regression deliberately exercises varied environmental dimensions rather than relying on one Planet-A-style happy path.

It protects the distinction:

    Unknown / Indeterminate
        !=
    biological ineligibility

### CODEX-06

Status:

    COMPLETE

Focused DSS-narrowing characterization:

    7 tests

Verified:

    environmental opportunity
        ->
    DSS genus evidence
        ->
    truthful narrowing

DSS does not manufacture occurrence eligibility.

Incomplete specialist coverage does not manufacture bounded catalogue-value certainty.

Combined focused regression:

    22 / 22 GREEN / GIG

Broader verification:

    broad occurrence + DSS regression: GREEN / GIG
    complete Core regression: GREEN / GIG
    authoritative Windows solution: GREEN / WARNING-CLEAN / GIG
    production-code changes: ZERO

### CODEX-04 BSR-gate disposition

Original Odyssey occurrence field:

    84 / 90 represented
    6 / 90 explicit truth deferrals

Remaining deferred species:

- Aleoida Spica
- Clypeus Speculumi
- Concha Aureolas
- Electricae Pluma
- Electricae Radialem
- Frutexa Flabellum

The remaining six are deliberately Unknown because available evidence does not earn stronger production truth.

Do not force 90 / 90.

### BSR-08 gate decision

The catalogue-coverage blocker is removed.

BSR-08 is now allowed to proceed because:

- catalogue bias has been materially reduced;
- unresolved omissions are explicit rather than hidden;
- Partial mismatch remains non-impossibility;
- DSS narrowing is regression-proven not to manufacture eligibility;
- incomplete specialist coverage cannot masquerade as bounded value certainty.

BSR-08 must still preserve:

- Unknown and Partial;
- incomplete comparison;
- Commander authority;
- deterministic ARGUS-owned semantic Judgement;
- Brain first, model last.

CODEX-07 field verification remains useful future evidence work.

It is not required as a blanket prerequisite for BSR-08.

Exact next action:

    enter BSR-08 through a read-only repository inspection of current Biological Sweep, occurrence-understanding and Judgement ownership
