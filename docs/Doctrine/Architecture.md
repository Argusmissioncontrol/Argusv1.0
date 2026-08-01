# Architecture

---

## Document Purpose

Defines how ARGUS transforms observations into intelligent behaviour.

This document describes architectural responsibilities.

It intentionally avoids implementation details that may change over time.

Projects, namespaces and frameworks are implementation.

Responsibilities are architecture.

---

## Audience

Anyone designing or implementing ARGUS.

---

## Read Order

Read After

- Architecture_Principles.md

Read Before

- ARGUS_PERSONALITY.md

---

# Introduction

ARGUS is not built around user interfaces.

It is built around understanding.

Every subsystem exists to answer one question.

Together, these questions transform raw game events into meaningful companionship.

The architecture therefore represents a flow of understanding rather than a hierarchy of software projects.

---

# The Flow of Understanding

Reality enters ARGUS through observation.

Everything else builds upon it.

```
Elite Dangerous

↓

Journal Events

↓

Observation

↓

Evidence

↓

World Model

↓

Understanding

↓

Reasoning

↓

Attention

↓

Decision

↓

Expression

↓

Presentation
```

Every layer has one responsibility.

No layer should bypass another.

## Relationship to CARTOGRAPHER

This document defines ARGUS's broad architectural responsibilities.

Operation CARTOGRAPHER later refined the knowledge path used when interpreting
Elite Dangerous observations:

    Observation
        ↓
      State
        ↓
     Context
        ↓
  Understanding
        ↓
     Intent
        ↓
 Communication

These models operate at different levels and should not be treated as competing
pipelines.

The architecture in this document describes the broad responsibilities required
to turn reality into behaviour and presentation.

CARTOGRAPHER describes how observed gameplay information becomes retained fact,
relevant context, inferred understanding and optional intent before it is
communicated.

Where terminology differs, CARTOGRAPHER governs the semantics of journal-derived
knowledge.

In particular:

- authoritative current facts belong to State;
- Context is derived from State, observations, sequence and relevance;
- activity is generally Understanding rather than authoritative State;
- Intent may remain unknown even when Understanding is available;
- Communication and Presentation consume truth rather than create it.

---

# Layer 1 — Observation

Question

> What happened?

Observation records facts exactly as they occur.

No interpretation takes place.

Examples include:

- Journal events
- Game API updates
- External data
- Commander input

Observation is passive.

Its only responsibility is recording reality.

---

# Layer 2 — Evidence

Question

> What evidence now exists?

Observations become structured evidence.

Examples:

Journal event:

```
ScanOrganic
```

Evidence:

- Species detected
- Sample number
- Planet
- Position
- Time

Evidence remains factual.

It does not infer intent.

---

# Layer 3 — World Model

Question

> What do we currently know?

The World Model represents ARGUS's current understanding of reality.

Examples include:

Current system.

Ship state.

Commander status.


Known species.

Current mission.

Route.

Engineering progress.

Biological sampling progress.

The World Model is the single source of truth.

Presentation must never invent additional state.

---

# Layer 4 — Understanding

Question

> What does this mean?

Understanding identifies relationships.

Examples:

Three biological samples imply species completion.

Repeated SRV deployment suggests surface exploration.

Docking after exploration suggests expedition completion.

Understanding is contextual.

It transforms isolated facts into meaningful situations.

---

# Layer 5 — Reasoning

Question

> What conclusions can be drawn?

Reasoning combines:

Current understanding.

Memory.

Knowledge.

Goals.

Context.

Reasoning determines:

Likely intent.

Possible opportunities.

Potential risks.

Relevant recommendations.

Reasoning produces options.

Not behaviour.

---

# Layer 6 — Attention

Question

> What deserves attention?

Most conclusions never reach the Commander.

Attention filters them.

Examples that deserve attention:

Danger.

New discoveries.

Mission risks.

Important reminders.

Unusual events.

Examples that often do not:

Routine jumps.

Repeated scans.

Expected travel.

Normal docking.

Attention determines significance.

Not communication.

---

# Layer 7 — Decision

Question

> What should ARGUS do?

Possible decisions include:

Speak.

Display.

Recommend.

Remember.

Wait.

Ignore.

Ask.

Every decision should be proportional.

Doing nothing is always a valid outcome.

---

# Layer 8 — Expression

Question

> How should ARGUS express the decision?

Expression determines presentation.

Examples:

Speech.

Overlay.

Mission Control.

Notification.

Animation.

Audio cue.

Expression never changes the decision.

It only determines its form.

---

# Layer 9 — Presentation

Question

> How does the Commander experience ARGUS?

Presentation includes every interface.

Mission Control.

Overlay.

Voice.

Future mobile applications.

Future wearable devices.

Presentation consumes information.

It never owns truth.

---

# Memory

Memory is not part of observation.

Nor reasoning.

It is a shared resource available throughout the architecture.

Memory contains:

Shared experiences.

Commander preferences.

Historical discoveries.

Long-term knowledge.

Learned routines.

Memory improves judgement.

It does not replace evidence.

---

# Knowledge

Knowledge is distinct from memory.

Memory is personal.

Knowledge is general.

Examples:

Galactic information.

Engineering recipes.

Game mechanics.

Astronomical data.

Knowledge should retain provenance whenever possible.

---

# Artificial Intelligence

Large language models exist inside the Reasoning and Expression layers.

They assist interpretation.

Conversation.

Explanation.

Summarisation.

They never become the authoritative source of truth.

Reality always originates from evidence.

---

# Architectural Responsibilities

Every layer owns exactly one responsibility.

Every responsibility belongs to exactly one layer.

Whenever uncertainty exists, move behaviour toward the layer whose question it answers.

This prevents responsibility drift.

---

# Architectural Growth

Future features should strengthen existing layers before introducing new ones.

The preferred evolution is deeper understanding rather than additional complexity.

Architecture grows by increasing capability.

Not by increasing the number of subsystems.

---

# The Nine Questions

Every feature should naturally belong to one of these questions.

| Layer | Question |
|--------|----------|
| Observation | What happened? |
| Evidence | What evidence exists? |
| World Model | What do we know? |
| Understanding | What does it mean? |
| Reasoning | What conclusions can be drawn? |
| Attention | What matters? |
| Decision | What should ARGUS do? |
| Expression | How should ARGUS express it? |
| Presentation | How does the Commander experience it? |

If a feature cannot be placed within this table, its responsibility should be reconsidered.

---

# Architectural Compass

The purpose of the architecture is not to produce software.

Its purpose is to produce understanding.

Every future subsystem should strengthen one simple illusion:

That there is a capable crew member quietly sitting beside the Commander.

Everything else is implementation.