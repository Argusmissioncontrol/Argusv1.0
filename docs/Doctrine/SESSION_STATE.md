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

`ba455de` — `feat: add live low fuel guardian cognition`

Remote:

`origin/feature/argus-core`

Repository condition immediately before this documentation reconciliation:

**CLEAN / PUSHED / SYNCHRONIZED**

A documentation-only checkpoint may sit above the implementation commit after
this file is reconciled.

When taking the con, verify the live repository with:

    git status
    git log -1 --oneline

Authoritative solution build:

**GREEN / GIG**

Core regression suite:

**87 total**
**87 passed**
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

ARGUS has now progressed beyond an autonomous-judgement foundation.

He has a first live-proven autonomous safety judgement path driven by real
Elite Dangerous telemetry.

---

# Established Cognitive Foundations

Existing proven responsibilities remain intact.

## Perception

ARGUS can receive evidence from:

- Elite journal events;
- live `Status.json`.

Perception preserves factual evidence.

It does not decide meaning, importance, communication or behaviour.

## Authoritative State

`CommanderState` remains semantic game/Commander truth consumed by Cognition.

Mission Control does not own a parallel authoritative State.

## Persistent Knowledge

`CommanderKnowledge` remains responsible for selected longer-lived semantic
knowledge.

Current proven persistent domain:

- exobiology species and sampling progress.

Persistent Knowledge does not automatically define current Activity.

## Context

The first proven contextual Situation remains:

`ReturnedToShip`

Context may preserve relevant Activity when fresh evidence is Unknown.

Context does not decide whether ARGUS should speak.

## Judgement

Judgement owns behavioural significance.

Silence remains a valid judgement result.

---

# Operation COGNITION

## Status

**ACTIVE / LIVE-PROVEN**

ARGUS now has both communication-restraint judgement and a first autonomous
Guardian safety path.

---

## Commander Availability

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

It is contextual understanding.

It is not itself Judgement.

Current proven restraint behaviour includes:

- non-critical autonomous communication defers when the Commander is
  `Unavailable`;
- an interesting Commander-focused observation defers while availability is
  `Limited`;
- an interesting Commander-focused observation may communicate while
  availability is `Available`.

---

# Autonomous Safety Judgement

ARGUS now has a first scenario where significance overrides ordinary
communication restraint.

Current proven rule:

    AttentionTarget.Safety
        ↓
    JudgementEngine
        ↓
    Outcome: Interrupt
    Behaviour: Guardian
    ShouldCommunicate: true
    RequiresImmediateAttention: true

Safety currently wins regardless of ordinary Commander communication
availability.

Automated coverage includes the safety path while Commander availability is
`Unavailable`.

Live Elite validation demonstrated the same Guardian outcome while availability
resolved separately to both:

- `Limited`;
- `Available`.

This proves that the current safety decision is not dependent on the Commander
being considered free for ordinary conversation.

---

# Live Low-Fuel Guardian Path

## Status

**IMPLEMENTED, REGRESSION TESTED AND LIVE VERIFIED**

The first live autonomous safety capability is Elite's low-fuel warning.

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
    AutonomousJudgementContextBuilder
        ↓
    AutonomousJudgementContext
        ↓
    JudgementEngine
        ↓
    Interrupt / Guardian
        ↓
    Mission Control AUTO diagnostic

Mission Control displays the result.

Mission Control does not decide that low fuel is Safety and does not decide the
Guardian outcome.

---

# Low-Fuel Perception Behaviour

`StatusPerception` detects activation of Elite's low-fuel Status flag.

Current behaviour:

- inactive → active:
  emits `LowFuelWarning`;
- active → active:
  emits no duplicate warning;
- first valid ARGUS snapshot already active:
  emits one `LowFuelWarning`;
- warning clears and later activates again:
  the capability re-arms and may emit again.

Live validation confirmed:

- the first active warning triggered immediately;
- the warning did not spam while remaining active;
- fuel recovery above the threshold cleared the condition;
- dropping below the threshold again successfully triggered a second autonomous
  Guardian judgement.

---

# Status.json Reader Resilience

## Status

**IMPLEMENTED, REGRESSION TESTED AND LIVE VERIFIED**

Live validation exposed a real telemetry-acquisition defect.

Elite rewrote `Status.json` while ARGUS attempted to read it, producing:

`System.IO.IOException`

The failure occurred in telemetry acquisition before Cognition.

`EliteStatusReader` now treats transient live-file failures as local acquisition
failures rather than fatal application errors.

Current behaviour includes bounded retry handling for:

- temporary file-access / sharing failures;
- empty intermediate reads;
- incomplete or temporarily invalid JSON.

If a usable snapshot cannot be acquired after the bounded attempts, the reader
returns no snapshot for that poll.

ARGUS then tries again on a later polling cycle.

Missing one transient snapshot is acceptable.

Crashing ARGUS is not.

Dedicated regression coverage protects:

- locked `Status.json`;
- incomplete JSON.

The subsequent live low-fuel test completed without recurrence of the crash.

---

# Autonomous Attention

Current implementation includes:

`AutonomousAttentionResolver`

Current accepted mapping:

    LowFuelWarning
        ↓
    AttentionTarget.Safety

This is deliberately narrow.

The resolver does not yet arbitrate several simultaneous concerns.

No severity taxonomy has been introduced.

No generic priority score has been introduced.

Additional attention/significance concepts must be earned by accepted
behavioural scenarios.

---

# Developer Diagnostics

Mission Control remains a presentation/orchestration surface.

Current diagnostics include forms such as:

    CTX
    <Situation> | Activity=<RelevantActivity>

    JUDGE
    <Outcome> | Communicate=<true/false>

    AUTO
    <Attention> |
    Activity=<RelevantActivity> |
    Availability=<CommanderAvailability> |
    <Outcome> |
    Behaviour=<BehaviourMode> |
    Communicate=<true/false> |
    Immediate=<true/false>

The `Activity=` field was added so Mission Control can observe what ARGUS
actually understood when resolving Commander availability.

Diagnostics must not be mistaken for Commander-facing ARGUS communication.

They expose Cognition.

They do not own Cognition.

---

# Current Limits

The current safety implementation is intentionally bounded.

ARGUS does not yet possess a general ship-danger model.

Current limitations include:

- low fuel is the only live safety observation currently mapped into autonomous
  Safety attention;
- `AttentionTarget.Safety` currently represents an accepted safety concern but
  does not express degrees of severity;
- multiple simultaneous ship-condition concerns are not yet arbitrated;
- heat, hull damage, module condition and other danger evidence are not yet part
  of this autonomous path;
- Commander availability is still derived primarily from understood Activity
  and may be too coarse for future high-workload ship conditions;
- immediate safety attention currently produces communication in the proven
  rule;
- ARGUS does not yet determine whether its spoken contribution would merely
  duplicate Elite's existing UI/COVAS warning;
- Voice and model-based Expression remain deferred.

Do not interpret the current low-fuel rule as the final safety communication
model.

---

# Live B8 Research Evidence

The live low-fuel validation session also produced useful real Elite journal
evidence for future Danger / Condition Understanding.

Observed evidence includes:

- `HeatWarning`;
- `HeatDamage`;
- `HullDamage` with an authoritative `Health` value;
- repeated `ReservoirReplenished` events exposing changing `FuelMain` and
  `FuelReservoir`;
- `FuelScoop` with scooped and resulting total fuel;
- `FSDTarget`;
- `StartJump`;
- `FSDJump` with `FuelUsed` and `FuelLevel`;
- `ModuleInfo`.

The test journal demonstrated hull health values around:

- `0.795176`;
- `0.594539`.

`ModuleInfo` was observed after damaging operation, but the journal event by
itself did not establish which module failed.

Do not invent module-failure semantics from that event without additional
evidence.

These findings are research evidence.

They are not automatic implementation commitments.

---

# SCAVENGER Position

SCAVENGER remains a source of proven sensors, telemetry knowledge and peripheral
engineering.

It does not own the development roadmap.

Current first B8 extraction:

**Low-fuel safety evidence — IMPLEMENTED AND LIVE VERIFIED**

The previously tagged real-time reader resilience principle has also now been
implemented for `Status.json`.

Other B8 evidence remains available research until a Cognition scenario earns
it.

NavRoute remains research and is not automatically next.

---

# Proven Cognition

Current proven bounded cognition includes:

- contextual Commander questions against authoritative State;
- exobiology progress responses;
- bounded docking/delegation judgement;
- `ReturnedToShip` contextual understanding;
- communication restraint;
- Commander-availability interpretation;
- autonomous defer-vs-communicate judgement;
- autonomous safety significance overriding ordinary communication
  availability;
- live autonomous Guardian judgement from real Elite low-fuel telemetry.

`CORTEX_PROGRESS.md` owns formally demonstrated cognitive competencies.

---

# Current Research Interpretation

The latest live test suggests a valuable future Cognition problem:

several factual warnings may describe one deteriorating operational situation.

Example evidence may include:

    HeatWarning
        +
    HeatDamage
        +
    falling Hull Health
        +
    rapid fuel depletion

Future ARGUS should not automatically treat those as several unrelated reasons
to speak.

The important Judgement question is whether ARGUS can recognise and prioritise
the meaningful situation rather than becoming another warning narrator.

This is not yet implemented.

---

# Immediate Next Step

Remain inside:

**Operation COGNITION**

Do not add another telemetry source or danger event merely because evidence now
exists.

The exact next engineering action is:

1. Review the relevant Judgement / Flight Manual safety scenarios.
2. Define the smallest accepted autonomous scenario that forces ARGUS to judge
   significance or arbitration across a deteriorating ship condition.
3. Decide what ARGUS should do before deciding what new telemetry or cognitive
   input is required.
4. Only then implement the minimum evidence/model expansion earned by that
   scenario.

Candidate problem:

> When several ship-condition warnings describe one worsening operational
> situation, what deserves ARGUS's attention and communication?

The next implementation should deepen Judgement.

It should not become a telemetry enumeration exercise.

---

# Evidence Checkpoint

Implementation checkpoint:

`ba455de` — `feat: add live low fuel guardian cognition`

Verification:

- authoritative solution build: GIG;
- Core regression suite: 87 / 87 GIG;
- live low-fuel Guardian path: verified;
- persistent low-fuel condition: no duplicate autonomous warning;
- clear → re-trigger lifecycle: verified;
- transient Status file-lock failure: reproduced, fixed and live revalidated.

---

# Handover Rule

A new Mission Control should be able to determine from this file:

    where ARGUS is
        ↓
    what was just proven
        ↓
    what remains deliberately unresolved
        ↓
    what happens next
        ↓
    where the evidence lives

Do not make the Commander reconstruct the current engineering state from chat
history.