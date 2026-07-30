# TODO

## 🚨 High Priority — World Model

### 🚨 Operation CARTOGRAPHER — Phase I: Current-State Audit

Objective

Audit ARGUS's current understanding.

Tasks

- [ ] List every handled journal event.
- [ ] Identify where each event is processed.
- [ ] Record what understanding each event produces.
- [ ] Record which World Model fields change.
- [ ] Identify duplicate logic.
- [ ] Identify missing understanding.
- [ ] Produce an event inventory.

Deliverable

A complete inventory of ARGUS's current observational capabilities.

---

### Operation CARTOGRAPHER — Phase II: Coverage

- [ ] List every important journal event not yet handled.
- [ ] Decide which missing events ARGUS should care about.
- [ ] Record the understanding each missing event could provide.

---

### Operation CARTOGRAPHER — Phase III: Classification

- [ ] Categorize events by architectural responsibility.
- [ ] Assign ownership across Observation, Evidence, World Model and Understanding.
- [ ] Identify events that should be ignored deliberately.

---

### Architecture Compliance

- [ ] Verify CommanderBriefingService only performs understanding.
- [ ] Identify decision-making or presentation logic that does not belong there.


- [ ] List every important journal event not yet handled.
- [ ] Categorize events by responsibility (Observation, Evidence, World Model, etc.).
- [ ] Verify CommanderBriefingService only performs understanding.

---

## 🚨 High Priority — Commander State

- [ ] Review CommanderStatus transitions.
- [ ] Verify impossible states cannot occur.
- [ ] Review Unknown defaults.
- [ ] Verify state transitions remain deterministic.

---

## 🚨 High Priority — Activity Recognition

Current activities to verify:

- [ ] Travelling
- [ ] Docking
- [ ] Landed
- [ ] On Foot
- [ ] SRV
- [ ] Biological Sampling

Activities still missing:

- [ ] Prospecting
- [ ] Salvage
- [ ] Combat
- [ ] Trading
- [ ] Mining
- [ ] Exploration (non-exobiology)

---

## 🟡 Medium Priority — Event Coverage

Review:

- [ ] FSDJump
- [ ] SupercruiseEntry
- [ ] SupercruiseExit
- [ ] Docked
- [ ] Undocked
- [ ] Liftoff
- [ ] ApproachBody
- [ ] Scan
- [ ] SAAScanComplete
- [ ] Cargo events
- [ ] Material events
- [ ] Combat events

Document missing understanding.

---

## 🟡 Medium Priority — World Model Expansion

Current World Model knows:

- Commander State
- Activity
- Species
- Progress

Potential additions:

- [ ] Current Body
- [ ] Current Planet
- [ ] Current Star
- [ ] Current Vehicle
- [ ] Current Settlement
- [ ] Current Target
- [ ] Current Expedition
- [ ] Current Mission

---

## 🟢 Future

- [ ] Overlay redesign.
- [ ] Mission Control redesign.
- [ ] Speech improvements.
- [ ] Voice variation.
- [ ] Attention Engine.
- [ ] Conversation Planner.