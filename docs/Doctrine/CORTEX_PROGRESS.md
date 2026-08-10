# CORTEX Progress

---

## Document Purpose

Records cognitive competencies that ARGUS has actually demonstrated.

This is not a roadmap, TODO list or implementation log.

A competency belongs here only after ARGUS has proven the behaviour through
working cognition and validated operational reality.

Competencies describe what ARGUS can reliably understand or decide, not which
classes or services implement that capability.

Do not add speculative or planned competencies.

---

# Competency 001 â€” Bounded Procedure Delegation

ARGUS can determine when it is appropriate to accept or decline a delegated
procedural task based on interpreted Commander intent and validated operational
reality.

---

# Competency 002 â€” Autonomous Safety Interruption

ARGUS can independently recognise a verified low-fuel safety condition and
allow that safety significance to override ordinary non-critical communication
availability.

The proven judgement is:

- primary attention: Safety;
- outcome: Interrupt;
- behaviour: Guardian;
- communication required;
- immediate attention required.

The competency is operationally validated against live Elite Dangerous
telemetry.

Live validation proved:

- the condition does not repeatedly trigger while continuously active;
- factual recovery clears the episode;
- a later recurrence produces a new autonomous Guardian judgement.

The competency has been deepened with one bounded worsening-condition scenario:

- while low fuel remains active, the first new `HeatDamage` observation may
  renew Safety significance and produce a new Guardian interruption;
- repeated `HeatDamage` during the same unresolved low-fuel episode does not
  repeatedly interrupt;
- `HeatDamage` by itself is not automatically promoted to Safety;
- factual low-fuel recovery resets the bounded deterioration episode and allows
  a later valid episode to re-arm.

This extends the proven autonomous safety-interruption capability without
establishing a general danger-combination or severity model.

This competency does not imply that ARGUS already understands every danger,
severity level or deteriorating ship condition.

It proves bounded autonomous safety significance, interruption discipline and
re-arm behaviour from real operational evidence.

---

# Competency 003 — Temporal Ship-Condition Understanding

ARGUS can recognise that the significance of a live operational condition may
change through persistence, factual deterioration and resolution rather than
treating every telemetry event as an independent reason to react.

The live-proven temporal thermal behaviour is:

    overheating begins
        ↓
    OverHeatingStarted
        ↓
    ShipCondition significance
        ↓
    Communicate / Crewmate

    overheating remains continuously proven active
        ↓
    approximately 10 seconds
        ↓
    SustainedOverHeating
        ↓
    renewed ShipCondition significance once

    overheating remains continuously proven active
        ↓
    approximately 30 seconds total
        ↓
    PersistentOverHeating
        ↓
    renewed ShipCondition significance once

    overheating remains unchanged
        ↓
    no repeated autonomous narration

    factual cooling
        ↓
    episode resolves and resets

    later overheating
        ↓
    a genuinely new episode may become significant again

ARGUS therefore distinguishes:

- condition onset;
- continuing unresolved condition;
- newly meaningful sustained persistence;
- newly meaningful longer persistence;
- unchanged persistence;
- factual resolution;
- a genuinely new episode.

Elapsed time is supplied to Cognition explicitly rather than hidden inside the
Core model.

Repeated journal `HeatWarning` events are not used as a clock.

The currently validated temporal milestones are:

- approximately 10 seconds for `SustainedOverHeating`;
- approximately 30 seconds total for `PersistentOverHeating`.

Both values are ARGUS contextual thresholds.

They are not Elite Dangerous danger thresholds.

They do not establish hidden heat percentages, guaranteed damage or universal
emergency severity.

Operational validation against live Elite Dangerous telemetry demonstrated:

- one `OverHeatingStarted` autonomous reason when overheating began;
- deterministic semantic Expression: `We're overheating.`;
- one `SustainedOverHeating` reason approximately 10 seconds later;
- deterministic semantic Expression: `We're still overheating.`;
- one `PersistentOverHeating` reason approximately 30 seconds after onset;
- deterministic semantic Expression: `Overheating is persisting.`;
- continued silence while the already-recognised persistent condition remained
  unchanged;
- factual cooling resetting the temporal episode;
- a later overheating episode re-arming thermal significance.

Transient missing Status evidence does not establish recovery.

An unknown polling gap may break proof of uninterrupted duration without
inventing factual cooling.

This competency does not grant autonomous control authority.

It does not mean that ARGUS may deploy a heatsink merely because overheating is
persistent.

Recommendation, authority, execution and observed success remain separate
responsibilities.

The separately implemented thermal `HeatDamage` rule and canopy-breach Guardian
rule do not broaden this competency into a generic severity model.

Canopy-breach cognition is not promoted as a CORTEX competency here because its
destructive live operational validation remains deliberately deferred.

This competency demonstrates bounded temporal understanding and communication
discipline from real operational evidence.


<!-- CORTEX_SURVEY_UNDERSTANDING_2026_08_09 -->

---

# Biological Survey Understanding Field Checkpoint - 2026-08-09

Status:

**IMPLEMENTED / REGRESSION TESTED / LIVE RUNTIME ACCEPTED**

ARGUS now possesses a fresh biological-survey Understanding path.

The established pattern is:

fresh journal Observation
    +
already accepted BiologicalSurveyKnowledge
    ->
BiologicalSurveyUpdateUnderstanding

Freshness and truth remain separate responsibilities.

Observation establishes:

> this survey event just happened

BiologicalSurveyKnowledge establishes:

> these are the accepted body biological facts

The resolver does not require or mutate CurrentBodyId.

Accepted live FSS meaning:

`FSSBodySignals`
    ->
body has N biological signals

Accepted live DSS meaning:

`SAASignalsFound`
    ->
survey-confirmed genus identities for that body

Mission Control currently exposes this through developer diagnostics for field
acceptance.

Presentation does not own the meaning.

Judgement is now connected for the bounded completed-system biological survey
path.

Routine understood biology may reach Judgement and deliberately end in silence.

A semantically new completed-system Understanding may now continue through:

biological significance
    ->
Core autonomous-attention arbitration
    ->
Judgement
    ->
optional deterministic Expression

The next cognitive maturation step after the bounded presentation-freshness
closure is to determine when survey discoveries deserve attention,
recommendation, prioritisation or silence.

Do not route raw FSS/DSS events directly to Expression or an LLM.

<!-- CORTEX_ENVIRONMENTAL_SURVEY_JUDGEMENT_2026_08_10 -->

---

# Competency 004 — Environmental Survey Significance and Deliberate Silence

Status:

**IMPLEMENTED / REGRESSION TESTED / PARTIALLY LIVE RUNTIME ACCEPTED**

Checkpoint:

`0f19383 - feat: connect system biological understanding to judgement`

Core regression suite:

**293 / 293**

ARGUS can now take freshly established completed-system biological Understanding
and evaluate whether it is merely Routine or sufficiently Noteworthy to become
eligible for ordinary autonomous communication.

The bounded path is:

semantically new system completion
    +
accepted system and biological Knowledge
    ->
SystemBiologicalSurveyUnderstanding
    ->
biological significance
    ->
Core autonomous-attention arbitration
    ->
JudgementEngine

Current outcomes include:

Routine
    ->
Observe / Observer / silence

Noteworthy
    +
Commander available
    ->
Communicate / Crewmate

Noteworthy
    +
Commander not ordinarily available
    ->
Defer / Observer / silence

Safety or already-established ship-condition attention retains primary focus
over biological curiosity in the same cognitive cycle.

This arbitration belongs to Core.

Mission Control does not decide cognitive precedence.

## Current biological tuning

The initial proof treats:

- any known single-body biological signal count of 12 or more as Noteworthy
- lower counts as Routine

This threshold is ARGUS behavioural tuning.

It is not Elite Dangerous game truth and does not establish:

- a theoretical maximum
- rarity
- value
- strategic priority
- Commander intent
- an obligation to investigate

## Live operational evidence — 2026-08-10

Live Elite testing confirmed:

- two completed systems with no known biological bodies reached Routine
  environmental Judgement and remained silent
- Commander availability was Available, proving silence came from Judgement
- an ordinary completed biological system with known body counts of 6 and 4
  reached Routine / Observe / silence
- no Expression or Voice request followed those silent Judgements
- body-level biological Understanding remained available before system
  completion
- a previously resolved system emitted `FSSDiscoveryScan Progress=1` without a
  fresh `FSSAllBodiesFound` and produced no fabricated system-completion
  cognition

This is the first live environmental cognition path demonstrating:

> ARGUS may understand a meaningful environmental fact, evaluate it, and
> deliberately decide not to speak.

## Remaining acceptance and maturation

Live 12+ Noteworthy communication remains pending.

Regression coverage already protects that semantic path.

The next maturation step is graded biological curiosity.

Preserve:

biological richness
    !=
strategic relevance
    !=
Commander intent

and:

understanding
    !=
obligation to communicate

Brain first.

Model last.
