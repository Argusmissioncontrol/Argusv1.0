\# Operation CODEX - Exobiology Occurrence Audit



Status:



\*\*CODEX-01 IN PROGRESS\*\*



Repository checkpoint at audit start:



`a6259aa59702fbc25cece874cb7a3413d8c5613c`



`docs: define operation codex completion plan`



\---



\## Document Purpose



This document is the living research and coverage audit for Operation CODEX.



It owns:



\- the covered-versus-missing occurrence matrix;

\- source provenance used for occurrence Knowledge;

\- known source disagreements;

\- identified condition-model gaps;

\- CODEX-01 audit conclusions;

\- the evidence basis for future CODEX implementation slices.



It does not own:



\- live Frontier observations;

\- Commander field notes;

\- authoritative current game State;

\- Judgement;

\- dialogue;

\- implementation checkpoint state.



`EXOBIOLOGY\_FIELD\_LOG.md` remains the home for attributable field observations.



`SCAVENGER\_RESEARCH.md` remains the broader specialist research mine and source

seed.



`SESSION\_STATE.md` remains the volatile current engineering checkpoint.



`TODO.md` remains the owner of accepted work and ordering.



\---



\# Truth and Provenance Rule



Preserve:



&#x20;   Frontier journal observation

&#x20;       !=

&#x20;   specialist community Knowledge

&#x20;       !=

&#x20;   environmental prediction

&#x20;       !=

&#x20;   DSS genus confirmation

&#x20;       !=

&#x20;   ScanOrganic species confirmation

&#x20;       !=

&#x20;   Judgement



Community occurrence material may be strong specialist Knowledge.



It must not be represented as live Frontier observation.



Known disagreements must remain visible.



Unknown outranks invention.



\---



\# Research Sources



\## Existing ARGUS research seed



Elite Dangerous community species catalogue:



`https://elite-dangerous.fandom.com/wiki/Category:Species`



The existing SCAVENGER A8 research instructions identify this as a source for

species-level occurrence conditions.



\## Commander-supplied cross-reference repositories



EliteDangerousCore:



`https://github.com/EDDiscovery/EliteDangerousCore`



EDDiscovery:



`https://github.com/EDDiscovery/EDDiscovery`



These are particularly useful for Frontier/Codex vocabulary, identifiers,

values and implementation cross-reference.



Do not treat EDDiscovery and EliteDangerousCore as two fully independent

biological sources where one directly consumes the other.



\## Specialist occurrence cross-references



Deep Space Network occurrence conditions:



`https://ed-dsn.net/en/conditions-of-emergence-of-exobiological-species-on-planets-a-atmosphere-fine/`



Canonn / community Codex requirements material:



`https://docs.google.com/spreadsheets/d/1nV\_UD\_0kIxkWAHhAqvf62ILHpbYzdZpJ53CqPHn3qlA/`



Maintained prediction implementations may be inspected as empirical

cross-reference material where licence permits.



Do not copy third-party cognition or architecture.



Record source disagreements rather than silently choosing one.



\---



\# Live Repository Reconnaissance



Audit performed against:



`a6259aa59702fbc25cece874cb7a3413d8c5613c`



Current production occurrence shelves:



\- Bacterium;

\- Fungoida;

\- Osseus;

\- Stratum;

\- Tussock.



Current represented occurrence-rule counts:



| Genus | Rules |

|---|---:|

| Bacterium | 13 |

| Fungoida | 4 |

| Osseus | 6 |

| Stratum | 8 |

| Tussock | 15 |

| \*\*Total\*\* | \*\*46\*\* |



Every current production occurrence rule remains:



`ExobiologyOccurrenceCoverage.Partial`



`CompleteGenusCoverage` is currently empty.



Therefore representation of a species does not currently mean ARGUS claims

exhaustive occurrence Knowledge for that species or genus.



\---



\# Working Biological Field



Current ARGUS genus identity supports:



\- Aleoida;

\- Bacterium;

\- Cactoida;

\- Clypeus;

\- Concha;

\- Electricae;

\- Fonticulua;

\- Frutexa;

\- Fumerola;

\- Fungoida;

\- Osseus;

\- Recepta;

\- Stratum;

\- Tubus;

\- Tussock;

\- Radicoida.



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

| \*\*Original Odyssey field\*\* | \*\*90\*\* | \*\*46 represented / 44 absent\*\* |

| Radicoida | 1 known special species | SPECIAL / SEPARATE AUDIT |



The counts above are a working audit baseline.



They are not architectural constants.



Future biology must not require changing a hard-coded assumption that there are

exactly this many organisms.



\---



\# Coverage Classification



Each species must end CODEX-01 in one of these states.



\## ABSENT



No production occurrence rule exists.



\## REPRESENTED / COARSE



ARGUS has one or more useful supported occurrence paths, but source-backed

conditions are known to be omitted or simplified.



\## REPRESENTED / STRONG



The current ARGUS rule substantially represents the supported specialist

occurrence model.



This does not automatically mean `Complete`.



\## DISPUTED / SPECIAL



One or more of the following applies:



\- trusted sources disagree;

\- observed game behaviour differs from Codex wording;

\- a known rule appears bugged;

\- occurrence requires unusual stellar or spatial context;

\- confidence is insufficient for exhaustive coverage.



\---



\# Existing Condition Vocabulary



The current occurrence evaluator can already represent:



\- allowed atmosphere types;

\- allowed planet/body classes;

\- minimum and maximum surface temperature;

\- minimum and maximum surface gravity;

\- minimum and maximum surface pressure;

\- no volcanism;

\- any volcanism;

\- volcanism containing selected terms;

\- minimum atmospheric constituent percentages;

\- positive/allowed galactic-region restrictions;

\- multiple AND conditions inside one occurrence path;

\- multiple OR alternative occurrence paths;

\- explicit missing-fact / Indeterminate semantics.



Do not replace this evaluator without concrete evidence that the existing model

cannot express the required capability.



\---



\# Evidence Not Currently Retained for Occurrence Prediction



Repository reconnaissance found no current production owner for:



\- `DistanceFromArrivalLS`;

\- planetary `Parents`;

\- stellar `StarType`;

\- stellar `Luminosity`;

\- nebula proximity Knowledge.



A synthetic `StarType` value exists in a BodyEnvironmentKnowledge regression

test only to prove that star scans do not become planetary environment facts.



That boundary is correct.



Do not solve stellar occurrence requirements by collapsing star Knowledge into

`BodyEnvironmentFacts`.



\---



\# Candidate Condition-Model Gaps



These are research findings to verify during CODEX-01.



They are not automatically approved implementation.



\## Excluded atmosphere types



Some specialist rules are more naturally represented as:



&#x20;   any supported thin atmosphere

&#x20;   EXCEPT selected atmosphere types



The current condition vocabulary only directly represents allowed atmosphere

lists.



Enumerating every possible allowed atmosphere may be brittle.



Investigate an explicit excluded-atmosphere condition.



\## Excluded galactic regions



Current rules support positive allowed-region lists.



Some specialist occurrence rules are naturally expressed as:



&#x20;   everywhere EXCEPT region X



Investigate explicit excluded-region semantics.



\## Distance from arrival star



Clypeus Speculumi is reported with an additional minimum distance-from-arrival

condition.



Frontier Scan evidence can contain `DistanceFromArrivalLS`.



ARGUS does not currently retain this fact.



Verify source threshold and boundary semantics before implementation.



\## Stellar context



Electricae Pluma is reported with stellar-type/luminosity context.



ARGUS currently owns no production stellar World Knowledge suitable for this

rule.



Verify the exact specialist rule before earning a stellar Knowledge concept.



\## Nebula proximity



Electricae Radialem is associated with nebula proximity.



This is external spatial Knowledge, not a body-local environmental fact.



Verify source definitions and usable provenance before designing an owner.



\## Exact-system restriction



Radicoida Unica is a special system-scoped biological case rather than a normal

generic atmosphere/body occurrence rule.



Represent this separately if the audit confirms that model.



\---



\# Known Disagreement / Irregularity Queue



Do not promote these rows to exhaustive `Complete` knowledge without resolving

or explicitly preserving the disagreement.



\## Clypeus Speculumi



Special arrival-distance requirement exists.



Exact published/empirical threshold requires reconciliation.



\## Concha Aureolas



Community material records a discrepancy between Codex-style atmosphere

description and observed occurrence behaviour.



Preserve the disagreement.



\## Electricae Pluma



Stellar-context requirement appears unusual and has been described by community

research as imperfect or bug-prone.



Do not overclaim precision.



\## Bacterium Tela



Community prediction material describes this species as difficult or irregular

to predict.



Do not force a falsely neat exhaustive rule merely to obtain Complete coverage.



\## Fumerola



Occurrence paths depend heavily on volcanism and may contain empirically

incomplete branches.



Audit every species individually.



\## Radicoida Unica



Newer special biology.



Keep separate from assumptions derived from the original Odyssey 90-species

field until occurrence, value and other specialist facts are independently

reconciled.



\---



\# Per-Species Matrix



This section will be populated during CODEX-01.



Required columns:



| Species | Genus | Current state | Body class | Atmosphere | Temperature | Gravity | Pressure | Volcanism | Composition | Region | Stellar/spatial context | Source agreement | Proposed action |

|---|---|---|---|---|---|---|---|---|---|---|---|---|---|



Do not begin production catalogue population until this matrix is sufficiently

complete to distinguish:



&#x20;   absent knowledge

&#x20;       !=

&#x20;   coarse existing knowledge

&#x20;       !=

&#x20;   strong existing knowledge

&#x20;       !=

&#x20;   disputed knowledge



\---



\# CODEX-01 Exit Criteria



CODEX-01 is complete only when:



1\. every currently relevant species has a matrix row;

2\. all five existing production shelves have been audited;

3\. all currently absent genera have been enumerated;

4\. source provenance is recorded;

5\. known disagreements are recorded;

6\. every required environmental dimension is identified;

7\. each proposed new condition/evidence dimension has a concrete species rule

&#x20;  that earns it;

8\. no production architecture has been expanded speculatively.



After CODEX-01:



&#x20;   CODEX-02

&#x20;       =

&#x20;   only the evidence / condition-model extensions proven necessary by this

&#x20;   audit



Then:



&#x20;   CODEX-03

&#x20;       =

&#x20;   refine existing 46 represented occurrence rules



Then:



&#x20;   CODEX-04

&#x20;       =

&#x20;   add the missing occurrence field



Then:



&#x20;   CODEX-05+

&#x20;       =

&#x20;   broad prediction and DSS-narrowing regression



BSR-08 remains blocked until catalogue-coverage bias is sufficiently removed.



Brain first.



Model last.



Truth outranks fluency.



Unknown outranks invention.
