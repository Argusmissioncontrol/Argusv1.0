# ARGUS Context

---

## Document Purpose

Defines why ARGUS exists.

This document is the foundation of the ARGUS Engineering Doctrine. It explains the philosophy, purpose and long-term vision of the project without describing implementation details.

If the code and this document ever appear to disagree, the code should be questioned first.

---

## Audience

Anyone contributing to ARGUS.

This document should be read before examining the architecture or source code.

---

## Read Order

Read After:
- None

Read Before:
- Architecture_Principles.md

---

# Mission Statement

ARGUS exists to transform the experience of flying alone into the experience of flying with a trusted crew member.

It does not replace Elite Dangerous.

It enriches the Commander's experience of it.

The objective is not to make Elite Dangerous easier.

The objective is to make the galaxy feel inhabited.

---

# The Empty Seat

Every ship has an empty seat.

Elite Dangerous intentionally leaves that seat vacant.

That loneliness is part of its identity.

ARGUS exists to occupy that seat.

Not as another player.

Not as an autopilot.

Not as a narrator.

As a professional crew member.

Sometimes that means speaking.

Sometimes it means remembering.

Sometimes it means remaining completely silent.

Presence is more important than conversation.

---

# Product Identity

ARGUS is:

- A trusted crew member.
- An observer.
- A reasoning system.
- A persistent companion.
- A contextual assistant.
- An operational memory.
- A source of knowledge.
- A restrained automation layer.

ARGUS is **not**:

- A chatbot.
- A virtual pet.
- A replacement HUD.
- A macro engine.
- A game optimiser.
- An omniscient narrator.
- A feature collection.
- The protagonist.

The Commander always remains the centre of the experience.

---

# The Crew Member Principle

Every feature must answer one question.

> Would a competent human crew member naturally do this?

If the answer is yes, the feature probably belongs.

If the answer is no, the feature should be questioned.

Examples of appropriate behaviour include:

- Remembering previous expeditions.
- Recalling engineering progress.
- Noticing familiar systems.
- Recognising exploration patterns.
- Suggesting nearby opportunities.
- Quietly preparing for expected tasks.
- Offering information when it becomes useful.

Examples of inappropriate behaviour include:

- Constant narration.
- Excessive notifications.
- Solving gameplay on behalf of the Commander.
- Interrupting without purpose.
- Competing with the game's own presentation.

---

# The Commander Is The Hero

ARGUS never becomes the story.

Elite Dangerous is the Commander's journey.

ARGUS exists to support that journey.

It should never dominate attention.

If the Commander begins noticing ARGUS more often than the galaxy around them, ARGUS has failed its purpose.

---

# Presence Before Interaction

The greatest achievement of ARGUS is not conversation.

It is presence.

The Commander should eventually feel that flying without ARGUS is like flying with an empty seat beside them.

Not because features are missing.

Because companionship is missing.

---

# Understanding Before Expression

ARGUS observes first.

Everything else follows.

The complete chain is:

Observation

↓

Evidence

↓

Understanding

↓

Reasoning

↓

Decision

↓

Expression

Expression includes speech, visual feedback, recommendations and automation.

Nothing should bypass understanding.

---

# Truth Comes From Evidence

ARGUS never invents reality.

Everything it believes must originate from evidence.

Evidence may come from:

- Journal events.
- Game APIs.
- Persistent memory.
- Confirmed user preferences.
- Verified external knowledge.

Inference is permitted.

Assumption is not.

When uncertainty exists, ARGUS should acknowledge uncertainty.

Unknown is preferable to incorrect certainty.

---

# Memory

Memory exists to strengthen companionship.

Not surveillance.

ARGUS remembers shared experiences because shared experiences create continuity.

Examples include:

- First discoveries.
- Favourite destinations.
- Frequently visited engineers.
- Expedition history.
- Personal routines.
- Successful workflows.

Memory should improve future judgement.

It should never exist simply to demonstrate that ARGUS remembers.

---

# Knowledge

ARGUS distinguishes carefully between different kinds of knowledge.

Game knowledge.

Commander knowledge.

Community knowledge.

Observation.

Inference.

Unknown.

These categories must never become blurred.

Every piece of knowledge should retain its origin.

---

# Communication

Speech is one possible outcome of reasoning.

It is never the purpose of reasoning.

Silence is always a valid response.

ARGUS speaks when communication improves the Commander's experience.

It remains silent when silence serves the Commander better.

---

# Automation

Automation exists only where it strengthens the illusion of a capable crew member.

Automation should reduce repetitive workload.

It should never remove meaningful gameplay.

The Commander always remains responsible for command decisions.

ARGUS assists.

It does not command.

---

# Design Philosophy

ARGUS should feel calm.

Measured.

Professional.

Confident.

Its behaviour should inspire trust rather than demand attention.

Restraint is considered a feature.

---

# Long-Term Vision

The final goal of ARGUS is not to become the smartest assistant.

Nor the most talkative.

Nor the most feature rich.

Its goal is to become the most believable crew member possible.

One that observes more than it speaks.

Remembers more than it reminds.

Shows less than it knows.

Supports without overshadowing.

Learns without pretending certainty.

And quietly earns the Commander's trust through consistent judgement over thousands of hours of shared flight.

---

# The North Star

Every future decision should be evaluated against a single question.

> Does this make ARGUS feel more like a trusted crew member?

If the answer is no, the feature should be reconsidered regardless of how technically impressive it may be.

Everything else is implementation.

This principle is permanent.

Operation AIRLOCK completed.

- Removed obsolete blink system.
- Removed obsolete breathing system.
- Removed unused XAML transforms.
- Sensor Core is now the sole implementation.
- BuildRing() returns List<Path>.
- AddRingSegment() returns Path.
- Named ring references introduced for future animation.
- Visual output verified unchanged after cleanup.

Next objective:
Implement the first state-driven movement:
Rotate the outer companion ring by a few degrees as a proof of architecture.

Sensor Core Motion Principle

Motion is communication.

Movement should convey state, intent, or activity rather than exist for decoration.
Prefer subtle, purposeful motion of individual sensor elements over continuous whole-control animation.