# ARGUS Session State

---

## Document Purpose

This document records one current engineering reality.

It is deliberately volatile.

It should tell a new Mission Control:

- where the repository is;
- what has actually been implemented;
- what has been verified;
- what is currently unfinished;
- what the exact immediate next step is.

Do not append a second current state beneath this one.

Rewrite this document whenever the checkpoint materially changes.

Historical development belongs in Git history, frozen research records,
`COMMANDER_LOG.md` and the Roadmap.

---

# Current Repository Checkpoint

Branch:

`feature/argus-core`

Latest proven implementation checkpoint:

`43cf75f` — `feat: track sustained thermal conditions`

Immediately preceding Cognition implementation checkpoints:

- `ad182aa` — `feat: recognize autonomous thermal concerns`
- `d4447a3` — `feat: recognize worsening low fuel condition`

Remote:

`origin/feature/argus-core`

The implementation checkpoint is committed and pushed.

A documentation-only reconciliation commit may sit above the implementation
checkpoint after the continuity package is updated.

When taking the con, verify the live repository with:

    git status
    git log -3 --oneline

Authoritative solution build:

**GREEN / GIG**

Core regression suite:

**110 total**
**110 passed**
**0 failed**

---

# Current Engineering Position

ARGUS remains inside:

**Operation COGNITION**

The active strategic direction remains:

    Perception
        ↓
    Understanding / Context
        ↓
    Judgement
        ↓
    Expression / Voice later

Brain First / Model Last remains unchanged.

ARGUS has now progressed beyond a first autonomous safety path.

The current implementation demonstrates bounded cognition in which ARGUS can:

- recognise factual ship conditions;
- distinguish onset from persistence;
- recognise one accepted worsening-condition relationship;
- suppress repeated unresolved evidence;
- re-arm after factual resolution;
- separate ordinary ship-condition significance from Guardian safety
  significance;
- use elapsed time as Context without making time itself a danger score;
- decide that communication is warranted without yet owning Commander-facing
  autonomous Expression or Voice.

---

# Established Cognitive Foundations

Existing responsibility boundaries remain intact.

## Perception

ARGUS receives factual evidence from:

- Elite journal events;
- live `Status.json`.

Perception preserves evidence.

It does not decide importance, behavioural significance, communication or
action.

## Authoritative State

`CommanderState` remains semantic game / Commander truth consumed by Cognition.

Mission Control does not own a parallel authoritative State.

## Persistent Knowledge

`CommanderKnowledge` remains responsible for selected longer-lived semantic
knowledge.

Current proven persistent domain includes:

- exobiology species and sampling progress.

Persistent Knowledge does not automatically determine current Activity,
Context or Judgement.

## Context

Context identifies meaningful circumstances.

Existing contextual capability includes:

- `ReturnedToShip`;
- preservation of relevant Activity where appropriate;
- temporal thermal condition understanding.

Context does not decide whether ARGUS should speak.

## Judgement

Judgement owns behavioural significance.

Silence remains a valid result.

---

# Commander Availability

Current interpretation path:

    CommanderActivity
        ↓
    CommanderAvailabilityResolver
        ↓
    CommanderAvailability

Current availability states:

- `Unavailable`;
- `Limited`;
- `Available`.

Availability describes suitability for non-critical communication.

Current proven restraint behaviour includes:

- non-critical autonomous communication defers when the Commander is
  `Unavailable`;
- an interesting Commander-focused observation defers while availability is
  `Limited`;
- an interesting Commander-focused observation may communicate while
  availability is `Available`.

Availability is an input into Judgement.

It is not itself Judgement.

---

# Autonomous Attention

Current implementation includes:

`AutonomousAttentionResolver`

Current meaningful attention targets include:

- `Safety`;
- `ShipCondition`.

These have deliberately different behavioural meaning.

## Safety

Current accepted Safety judgement:

    AttentionTarget.Safety
        ↓
    JudgementEngine
        ↓
    Outcome: Interrupt
    Behaviour: Guardian
    ShouldCommunicate: true
    RequiresImmediateAttention: true

Safety currently overrides ordinary Commander communication availability.

This remains a bounded accepted rule.

It is not a general danger-severity model.

## ShipCondition

Current accepted non-emergency ship-condition judgement:

    AttentionTarget.ShipCondition
        ↓
    JudgementEngine
        ↓
    Outcome: Communicate
    Behaviour: Crewmate
    ShouldCommunicate: true
    RequiresImmediateAttention: false

A noteworthy ship condition therefore does not automatically become Guardian
behaviour.

---

# Live Low-Fuel Guardian Path

## Status

**IMPLEMENTED / REGRESSION TESTED / LIVE VERIFIED**

Current path:

    Elite Status.json
        ↓
    EliteStatusReader
        ↓
    EliteStatusParser
        ↓
    EliteStatus.Flags
        ↓
    StatusPerception
        ↓
    Observation: LowFuelWarning
        ↓
    AutonomousAttentionResolver
    ↓
    AttentionTarget.Safety
    ↓
    CommanderAvailabilityResolver
    ↓
    CommanderAvailability
    ↓
    AutonomousJudgementContextBuilder
    ↓
    AutonomousJudgementContext
    ↓
    JudgementEngine
        ↓
    Interrupt / Guardian
        ↓
    Mission Control AUTO diagnostic

Current proven lifecycle:

- first active low-fuel condition emits one warning;
- continued active condition does not spam;
- recovery clears the episode;
- later low fuel re-arms the concern.

Live validation proved this lifecycle.

Mission Control exposes the result.

Mission Control does not own the Safety interpretation or Guardian judgement.

---

# Worsening Low-Fuel Condition

## Status

**IMPLEMENTED / REGRESSION TESTED / LIVE VERIFIED**

ARGUS now recognises one bounded worsening-condition relationship.

Accepted scenario:

    low fuel already active
        +
    first new HeatDamage
        ↓
    worsening operational condition
        ↓
    AttentionTarget.Safety
        ↓
    Interrupt / Guardian

Current behaviour:

- `HeatDamage` alone is not automatically promoted to Safety;
- active low fuel plus the first new `HeatDamage` may claim renewed Safety
  attention;
- repeated `HeatDamage` during the same unresolved low-fuel episode does not
  repeatedly claim Safety;
- clearing low fuel resets the bounded deterioration episode;
- a later valid episode may re-arm;
- Safety wins if stronger Safety evidence and lower-level thermal significance
  occur in the same resolution cycle.

This is deliberately not a generic danger-combination engine.

It is one accepted and proven relationship.

---

# Thermal Ship-Condition Understanding

## Status

**IMPLEMENTED / REGRESSION TESTED / LIVE VERIFIED**

ARGUS now understands the beginning and persistence of an overheating episode.

Elite factual evidence currently used:

- Status flag bit 20: `Over Heating (>100%)`;
- journal `HeatWarning`;
- journal `HeatDamage` where relevant to the bounded low-fuel deterioration
  scenario.

`EliteStatus.OverHeatingActive` represents factual current telemetry.

It is not itself a danger judgement.

---

# Thermal Onset

`StatusPerception` normalises the factual transition into:

`OverHeatingStarted`

Current lifecycle:

- not overheating → overheating:
  emits the transition;
- first valid ARGUS snapshot already overheating:
  may establish the active episode;
- overheating → overheating:
  does not repeatedly emit the transition;
- cooling ends the factual active episode.

The attention resolver may interpret valid current overheating evidence as:

`AttentionTarget.ShipCondition`

This produces ordinary Crewmate communication judgement rather than Guardian
interruption.

A stale journal `HeatWarning` does not claim new thermal attention when current
Status already reports that overheating has cleared.

---

# Temporal Thermal Context

Current implementation includes:

- `ThermalConditionContext`;
- `ThermalConditionContextResolver`.

The resolver tracks one active overheating episode.

Current contextual properties include:

- whether overheating is active;
- elapsed episode duration;
- whether the condition is sustained;
- whether the sustained threshold was crossed on this resolution.

Time is supplied by the caller.

Core does not secretly read its own wall clock.

Mission Control currently supplies the live polling time.

Current ARGUS contextual persistence threshold:

**10 seconds**

This means:

    overheating begins
        ↓
    ShipCondition attention once

    overheating remains active
        ↓
    elapsed contextual time reaches 10 seconds
        ↓
    sustained condition becomes newly significant
        ↓
    ShipCondition attention once again

    overheating remains active beyond that
        ↓
    no repeated autonomous spam

    overheating clears
        ↓
    temporal episode resets

    later overheating
        ↓
    concern may re-arm

---

# Thermal Live Validation

The full thermal lifecycle has been proven against live Elite telemetry.

Observed live behaviour included:

- overheating onset produced one
  `ShipCondition / Crewmate / Communicate=True / Immediate=False` judgement;
- remaining above the overheating threshold for approximately 10 seconds
  produced one renewed ShipCondition judgement;
- remaining hot after that produced no additional autonomous spam;
- cooling reset the episode;
- a later overheating episode produced the same onset + sustained sequence
  again.

Observed example timing:

    23:45:44  initial ShipCondition
    23:45:54  sustained ShipCondition

    cooling / reset

    23:47:59  new initial ShipCondition
    23:48:09  new sustained ShipCondition

The repeated approximately 10-second spacing provides live evidence that the
temporal Context is operating rather than repeated journal-event count being
used as a clock.

---

# Thermal Interpretation Boundaries

The 10-second threshold is an:

**ARGUS contextual threshold**

It is not an Elite Dangerous danger threshold.

Do not claim:

    10 seconds overheating = emergency

Do not infer thermal duration from the number of `HeatWarning` events.

Repeated journal events are not a reliable clock.

Overheating currently means:

    noteworthy ship condition

It does not automatically mean:

    Guardian emergency
    deploy heatsink
    take control
    commander error

Future heatsink advice or delegated execution must independently establish:

- fitted capability;
- functional state;
- available heatsink ammunition;
- operational circumstances;
- expected benefit;
- Commander authority.

Capability never grants authority.

---

# Status.json Reader Resilience

## Status

**IMPLEMENTED / REGRESSION TESTED / LIVE VERIFIED**

`EliteStatusReader` treats transient live-file acquisition failures as local
sensor failures rather than application-fatal errors.

Current bounded handling includes:

- temporary file access / sharing failures;
- empty intermediate reads;
- incomplete or temporarily invalid JSON.

If no usable snapshot can be acquired after bounded attempts, the reader
returns:

`null`

for that polling cycle.

Dedicated tests cover locked and incomplete Status data.

Live Elite operation subsequently verified that the original file-sharing crash
did not recur.

---

# Unresolved Status Snapshot Semantics

The next reliability boundary is now explicit.

A missing Status snapshot means:

    current factual reading unavailable

It does not prove:

    low fuel cleared
    overheating cleared
    thermal episode ended

The current orchestration path still requires a regression-defined rule for how
`null` Status should interact with:

- `_previousEliteStatus`;
- low-fuel episode state;
- thermal episode state;
- `AutonomousAttentionResolver`;
- temporal Context.

Do not silently treat sensor absence as factual recovery.

Also do not invent uninterrupted condition evidence across an unknown interval
without stating and testing the required semantics.

The scenario must define the truth model first.

Implementation follows afterward.

---

# Developer Diagnostics

Mission Control remains presentation and orchestration.

Current diagnostic families include:

    CTX
    JUDGE
    AUTO

Current autonomous diagnostic output exposes information such as:

- Attention;
- relevant Activity;
- Commander Availability;
- Judgement outcome;
- Behaviour;
- `Communicate`;
- `Immediate`.

Diagnostics expose Cognition.

They do not own Cognition.

`Communicate=True` currently means Judgement wants communication.

It does not mean ARGUS has already delivered autonomous Commander-facing
Expression or Voice.

---

# Current Cognition Limits

ARGUS still does not possess a general ship-danger model.

Current deliberate limitations include:

- several independent simultaneous ship-condition concerns are not yet
  generally arbitrated;
- hull, module, shield, oxygen and other evidence do not yet have a general
  autonomous significance model;
- Commander availability remains primarily Activity-derived;
- thermal persistence is contextual significance, not quantified danger;
- autonomous communication currently terminates at developer diagnostics;
- Commander-facing autonomous Expression / Voice remains deferred;
- the semantic reason for two judgements sharing the same Attention target is
  not yet carried far enough downstream for future Expression to distinguish,
  for example, thermal onset from sustained thermal persistence;
- delegated physical actions remain bounded and require explicit authority and
  post-action verification.

Do not expand telemetry simply to make this list shorter.

New evidence must be earned by a capability.

---

# Proven Cognition

Current bounded proven cognition includes:

- contextual Commander questions against authoritative State;
- exobiology progress responses;
- bounded docking / delegation judgement;
- `ReturnedToShip` contextual understanding;
- communication restraint;
- Commander-availability interpretation;
- autonomous defer-vs-communicate judgement;
- autonomous Safety significance overriding ordinary availability;
- live low-fuel Guardian judgement;
- bounded worsening-condition recognition from low fuel plus first new
  `HeatDamage`;
- ordinary thermal ship-condition recognition;
- temporal understanding of sustained overheating;
- one-shot significance when that persistence threshold is crossed;
- silence during an unchanged unresolved thermal condition;
- factual cooling reset and later re-arm.

`CORTEX_PROGRESS.md` owns formal cognitive competencies and should record only
behaviour that has earned competency status.

---

# SCAVENGER Position

Operation SCAVENGER remains a research and salvage mine.

Its primary reference projects include:

- EDDiscovery;
- COVAS:NEXT.

The operation served both as ecosystem / capability research and as a search
for solved peripheral engineering that ARGUS could responsibly reuse or adapt.

SCAVENGER may contribute:

- telemetry knowledge;
- deterministic mechanics;
- datasets;
- resilient reader patterns;
- solved peripheral plumbing.

SCAVENGER does not own:

- ARGUS architecture;
- ARGUS cognition;
- Judgement;
- authoritative semantic State;
- model authority;
- the development roadmap.

ARGUS is not an EDDiscovery fork.

ARGUS is not a COVAS:NEXT fork.

Their useful solved engineering may be scavenged when an ARGUS-owned capability
earns it.

Current examples of SCAVENGER-derived or informed work include:

- exobiology catalogue knowledge;
- organic-sampling lifecycle research;
- Status delta/perception patterns;
- resilient real-time telemetry-reader principles.

NavRoute remains available research.

It is not automatically next.

---

# Immediate Next Engineering Action

Remain inside:

**Operation COGNITION**

Do not begin broad Voice work.

Do not add another telemetry source merely because one is available.

The exact next engineering problem is:

**define the truth semantics of a transient missing `Status.json` snapshot.**

First create the regression scenario.

The scenario must answer:

> If ARGUS knew a factual condition was active, then one Status polling cycle
> provides no valid snapshot, what may ARGUS truthfully conclude?

At minimum, test interaction with:

- low-fuel episode state;
- overheating episode state;
- temporal thermal Context;
- `_previousEliteStatus`;
- autonomous attention de-duplication / re-arm behaviour.

The implementation must distinguish:

    unknown because evidence is temporarily absent

from:

    known false because Elite reported recovery

Do not choose a convenient implementation before the scenario establishes the
required semantics.

After that boundary is secured, review semantic cause propagation into
Judgement.

Thermal onset and sustained thermal persistence currently both reach:

`AttentionTarget.ShipCondition`

Future Expression must not be forced to invent which cognitive reason caused
that judgement.

Preserve that reason in ARGUS-owned cognition before expanding autonomous
Commander-facing Expression.

---

# Evidence Checkpoint

Latest proven implementation:

`43cf75f` — `feat: track sustained thermal conditions`

Immediate predecessor:

`ad182aa` — `feat: recognize autonomous thermal concerns`

Earlier deterioration checkpoint:

`d4447a3` — `feat: recognize worsening low fuel condition`

Verification:

- authoritative solution build: GIG;
- Core regression suite: 110 / 110 GIG;
- live low-fuel Guardian path: verified;
- low-fuel clear / re-trigger lifecycle: verified;
- bounded low-fuel + HeatDamage deterioration: verified;
- thermal onset: live verified;
- 10-second sustained thermal significance: live verified;
- continued-hot silence: live verified;
- cooling reset: live verified;
- thermal re-trigger / re-arm: live verified;
- transient Status file-lock resilience: previously reproduced, fixed and live
  revalidated.

---

# Handover Rule

A new Mission Control should be able to determine from this file:

    where ARGUS is
        ↓
    what was just completed
        ↓
    what has actually been proven
        ↓
    what remains deliberately unresolved
        ↓
    what happens next
        ↓
    where the evidence lives

Do not make the Commander reconstruct the current engineering state from chat
history.