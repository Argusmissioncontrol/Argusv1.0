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

# Competency 001 — Bounded Procedure Delegation

ARGUS can determine when it is appropriate to accept or decline a delegated
procedural task based on interpreted Commander intent and validated operational
reality.

---

# Competency 002 — Autonomous Safety Interruption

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
change through persistence and resolution rather than treating each telemetry
event as an independent reason to react.

The proven thermal behaviour is:

    overheating begins
        ↓
    OverHeatingStarted
        ↓
    ShipCondition significance
        ↓
    Communicate / Crewmate

    overheating remains continuously active
        ↓
    contextual duration accumulates

    current ARGUS sustained-condition threshold is crossed
        ↓
    SustainedOverHeating
        ↓
    renewed ShipCondition significance once

    overheating remains active
        ↓
    no repeated autonomous narration

    factual cooling
        ↓
    episode resolves and resets

    later overheating
        ↓
    a new episode may become significant again

ARGUS therefore distinguishes:

- condition onset;
- continuing unresolved condition;
- newly meaningful persistence;
- unchanged persistence;
- factual resolution;
- a genuinely new episode.

Elapsed time is supplied to Cognition explicitly rather than hidden inside the
Core model.

Repeated journal `HeatWarning` events are not used as a clock.

The currently validated sustained-overheating threshold is 10 seconds.

That value is an ARGUS contextual threshold.

It is not an Elite Dangerous danger threshold and does not mean that 10 seconds
of overheating constitutes an emergency.

Operational validation against live Elite Dangerous telemetry demonstrated:

- one `OverHeatingStarted` autonomous reason when overheating began;
- deterministic semantic Expression: `We're overheating.`;
- one `SustainedOverHeating` autonomous reason approximately 10 seconds later;
- deterministic semantic Expression: `We're still overheating.`;
- silence while the already-recognised sustained condition continued;
- cooling resetting the episode;
- a later overheating episode re-arming both meanings.

ARGUS therefore preserves not merely that a ship condition deserves attention,
but the bounded semantic reason why the current thermal condition became
significant.

That meaning reaches deterministic Expression without requiring Expression to
reconstruct the telemetry or invent the cause.

This competency does not grant autonomous control authority.

It does not imply that ARGUS should deploy a heatsink, interrupt the Commander,
or treat sustained overheating as Guardian-level danger.

It demonstrates temporal contextual understanding and preserved autonomous
semantic meaning for a bounded live ship condition.

Natural Voice and broad model-based conversational realization remain
downstream future capability.
