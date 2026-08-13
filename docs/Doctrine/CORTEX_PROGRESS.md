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

# Competency 004 â€” Environmental Survey Significance and Deliberate Silence

Status:

**IMPLEMENTED / 305 REGRESSION TESTS GREEN / SPARSE LIVE RUNTIME ACCEPTED**

Current checkpoint:

`1bb5ecd - feat: grade biological survey curiosity`

ARGUS can take freshly established completed-system biological Understanding,
preserve individual body scope, interpret bounded biological richness and submit
that meaning to autonomous Judgement.

The path remains:

semantically new system completion
    +
accepted system and biological Knowledge
    ->
SystemBiologicalSurveyUnderstanding
    ->
single-body richness interpretation
    ->
Core autonomous-attention arbitration
    ->
JudgementEngine
    ->
optional Expression

Mission Control orchestrates.

It does not own significance.

## Graded richness vocabulary

Current bounded reasons are:

- `SparseBiologicalSignalCount`
- `InterestingBiologicalSignalCount`
- `StrongBiologicalSignalCount`
- `NoteworthyBiologicalSignalCount`

Current tuning:

1 - 2
    ->
Sparse
    ->
Routine

3 - 5
    ->
Interesting
    ->
Noteworthy

6 - 11
    ->
Strong
    ->
Noteworthy

12+
    ->
unusually high
    ->
Noteworthy

No positive biological count remains an ordinary system-completion reason.

These bands are ARGUS behavioural tuning.

They do not establish Elite rarity, value, a theoretical maximum, strategic
priority or Commander intent.

## Body-scope law

Biological richness is evaluated using the strongest known individual body.

Different bodies are not summed.

Therefore:

body A = 1
body B = 1
body C = 1
body D = 1

does NOT become:

one four-signal biological body

## Live operational evidence â€” 2026-08-10

Live Elite field testing after `1bb5ecd` confirmed:

- one-signal biological completion produced
  `SparseBiologicalSignalCount`;
- Significance remained Routine;
- Commander availability was Available;
- Judgement produced Observe / Observer / silence;
- no Expression or Voice request occurred;
- a separate completed system contained four biological bodies with one signal
  each;
- ARGUS still classified the system as Sparse rather than summing those counts.

This proves the graded semantic reason and body-scope rule through the real
runtime seam.

Natural exploration during approximately twenty jumps did not provide a
single-body 3+ case.

The absence of that random field case is not a capability failure.

Regression coverage remains the evidence for the unobserved communicating
branches until natural or controlled runtime acceptance occurs.

## Current restraint boundary

ARGUS does not yet possess a general biological chatter budget, habituation
model or guaranteed deferred-curiosity queue.

`Defer` currently means communication is withheld now.

It does not promise later delivery.

Likewise, biological curiosity displaced by a higher-priority attention claim
is not currently proven to be retained for later reconsideration.

Do not document an imaginary queue.

## Next maturation

The next work begins with behavioural scenarios, not infrastructure.

Define when:

- first biological curiosity deserves speech;
- repetition should become silence;
- escalation should re-earn attention;
- sparse facts may someday support occasional dry commentary;
- deferred curiosity deserves retention, if ever.

Only then decide whether a new stateful mechanism passes the Gain Test.

Understanding before Judgement.

Judgement before Expression.

Silence remains a valid result.

Brain first.

Model last.
<!-- CORTEX_RECOVERY_COMPETENCIES_2026_08_13 -->

---

# Competency 005 — Biological Survey Arc Judgement and Conversational Restraint

ARGUS can recognise biological survey meaning while that meaning develops over
time rather than treating each Frontier survey event as an independent reason
to speak.

This competency is live validated through FM-028, FM-029 and FM-030.

The proven behavioural arc is:

fresh noteworthy body-level FSS evidence
    ->
timely body Understanding
    ->
autonomous Judgement
    ->
one contemporaneous acknowledgement

later separate comparable body
    ->
valid new world Knowledge
    ->
Observe / silence

system completion
    ->
distinct whole-survey Understanding
    ->
communication only when the completed picture adds new meaning

This proves that ARGUS distinguishes:

- event novelty;
- semantic novelty;
- body-level meaning;
- developing survey context;
- whole-survey closure;
- conversational repetition.

A fresh journal event is not automatically a fresh conversational event.

ARGUS may retain newly learned biological Knowledge while deliberately remaining
silent because the meaning is no longer novel enough to deserve the Commander's
attention.

The competency also includes process-local biological curiosity restraint:

- equal or weaker already-acknowledged curiosity becomes silent observation;
- stronger curiosity may re-earn attention;
- one strongest unacknowledged deferred biological-curiosity candidate may be
  reconsidered when Commander availability improves;
- Safety and ShipCondition attention remain sovereign.

This competency does not establish a general conversational-memory system.

It does not establish durable expedition Memory.

It does not grant strategic authority to recommend landing or investigation
from biological richness alone.

A later accepted field refinement — allowing a second distinct same-band
noteworthy body to establish survey momentum once — remains future behaviour and
is not claimed by this competency.

---

# Competency 006 — Progressive Exobiological Opportunity Understanding

ARGUS can progressively refine exobiological opportunity from bounded specialist
knowledge while preserving the difference between prediction and Frontier
confirmation.

This competency is live validated through FM-031 and FM-032.

The proven certainty progression is:

authoritative body environment
    ->
possible specialist biological candidates

DSS genus evidence
    ->
confirmed genus
    +
narrowed candidate space
    +
bounded or deliberately Unbounded catalogue-value opportunity

fresh `ScanOrganic`
    ->
exact species
    +
exact catalogue base value

ARGUS therefore understands that:

environmental eligibility
    !=
organism presence

DSS genus
    !=
exact species

catalogue base value
    !=
realized sale transaction

Partial specialist occurrence coverage is represented honestly.

When ARGUS cannot safely bound a candidate space, the result may remain Unknown
or Unbounded rather than inventing a complete answer.

Planet-B live acceptance demonstrated both important epistemic paths:

represented prediction
    ->
authoritative exact confirmation

and:

predictive Unknown
    ->
authoritative exact confirmation

Fresh `ScanOrganic` confirmed `Tubus Rosarium` after DSS-stage Tubus prediction
remained Unknown, and confirmed `Tussock Cultro` after the existing specialist
path predicted Cultro.

The exact species/value path also demonstrates that newly precise knowledge does
not automatically require communication.

Routine exact value may remain silent.

Higher-value exact meaning may enter autonomous Judgement while existing
Safety / ShipCondition attention keeps precedence.

This competency does not establish DSS probe-efficiency cognition.

`SAAScanComplete` mapping performance remains a separate future semantic
capability.

It also does not establish an autonomous pre-DSS recommendation that a body is
"worth checking out".

Recommendation remains a Judgement responsibility that must be earned
separately.

<!-- CORTEX_DSS_EFFICIENCY_2026_08_13 -->

---

# Competency 007 — DSS Mapping Performance and Short-Term Pattern Judgement

Status:

**IMPLEMENTED / 460 REGRESSION TESTS GREEN / LIVE RUNTIME ACCEPTED**

Implementation checkpoint:

`a88da74 - feat: understand DSS mapping efficiency patterns`

ARGUS can deterministically interpret Detailed Surface Scanner mapping
performance from fresh Frontier `SAAScanComplete` evidence without allowing
Expression or a generative model to own the mechanic.

For an applicable positive efficiency target:

`ProbesUsed <= EfficiencyTarget`
    ->
Achieved

`ProbesUsed > EfficiencyTarget`
    ->
Missed

ARGUS derives:

`Margin = EfficiencyTarget - ProbesUsed`

The interpretation remains Understanding.

It does not itself imply communication.

ARGUS also owns a deliberately bounded process-local Context that recognises a
short-term mapping-performance pattern:

first efficient mapping
    ->
Routine
    ->
silence

second consecutive efficient mapping
    ->
Routine
    ->
silence

third consecutive efficient mapping
    ->
StreakEstablished
    ->
new Noteworthy Environment meaning
    ->
optional crewmate communication

later equivalent successes
    ->
continue the count
    ->
silence

first applicable miss after an established streak
    ->
StreakBroken
    ->
previous streak length retained semantically
    ->
active streak reset
    ->
new Noteworthy Environment meaning
    ->
optional crewmate communication

Live Elite Dangerous acceptance demonstrated:

- exact-target `2 / 2` as Achieved with Margin `0`;
- a second exact-target result remaining Routine and silent;
- the third consecutive efficient map establishing the streak and reaching
  autonomous communication;
- the fourth efficient map continuing the streak while remaining silent;
- exact-target `4 / 4` remaining Achieved with Margin `0`;
- `5 / 4` becoming Missed with Margin `-1`;
- that miss breaking the established four-map streak;
- broken-streak meaning reaching autonomous communication;
- unrelated landing / First Footfall activity not corrupting the process-local
  DSS streak between mappings.

This competency demonstrates longitudinal meaning without durable Memory.

ARGUS noticed a pattern across separate Commander actions, reacted when the
pattern became meaningful, habituated to its continuation, and reacted again
only when that established pattern changed.

The competency does not establish:

- lifetime DSS statistics;
- expedition performance history;
- persistent Pattern Memory;
- efficiency-bonus credit amounts;
- a DSS-specific workload model;
- biological opportunity;
- geological survey Understanding;
- authority to direct the Commander's mapping behaviour.

A non-positive efficiency target remains `NotApplicable` rather than a
manufactured failure.

That branch is regression protected but was not separately field-exercised
during the 2026-08-13 live acceptance sequence.

Existing higher-priority Safety / ShipCondition arbitration remains sovereign.

Brain first.

Model last.
