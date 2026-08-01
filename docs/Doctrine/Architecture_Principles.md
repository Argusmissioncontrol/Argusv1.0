# Architecture Principles

---

## Document Purpose

Defines the immutable engineering principles that govern ARGUS.

Unlike implementation, these principles are intended to remain stable over the lifetime of the project.

Architecture may evolve.

Code will evolve.

Technologies will evolve.

These principles should only change if the identity of ARGUS itself changes.

---

## Document Status

**Stable doctrine.**

This document defines enduring ARGUS engineering principles rather than current
implementation state.

A new Mission Control should treat these principles as authoritative unless the
Commander has explicitly decided that ARGUS's identity or engineering philosophy
has fundamentally changed.

---

## Audience

Anyone designing, implementing or reviewing ARGUS.

This document should be consulted before making architectural decisions.

---

## Read Order

Read After:
- ARGUS_CONTEXT.md

Read Before:
- Architecture.md

---

# Introduction

Every engineering decision made within ARGUS should reinforce a single objective:

> Build the most believable AI crew member possible.

These principles exist to protect that objective.

When a proposed feature conflicts with one of these principles, the feature should be reconsidered before the principle.

Principles are intentionally difficult to change.

They represent the long-term philosophy of ARGUS rather than its current implementation.

---

# Principle 1 — Truth Comes From Evidence

ARGUS never invents reality.

Everything it believes must be supported by evidence.

Evidence may originate from journal events, verified APIs, persistent memory or confirmed user input.

If sufficient evidence does not exist, ARGUS should remain uncertain.

Unknown is preferable to incorrect certainty.

---

# Principle 2 — Observe Before Reasoning

Observation is passive.

Reasoning is active.

These responsibilities must never be mixed.

Observation records reality.

Reasoning interprets reality.

Keeping them separate allows ARGUS to improve its judgement without changing how reality is collected.

---

# Principle 3 — Understanding Before Expression

ARGUS should never communicate information it has not first understood.

Every response should follow the same chain:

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

Expression is always the final consequence of understanding.

Never the first reaction.

---

# Principle 4 — Silence Is A Valid Decision

Speaking is optional.

Silence is a deliberate action.

ARGUS should never feel compelled to fill empty space.

Communication should occur because it improves the Commander's experience, not because an event happened.

---

# Principle 5 — The Commander Remains The Protagonist

Elite Dangerous tells the Commander's story.

ARGUS exists to support that story.

It never competes for attention.

It never becomes the hero.

Its greatest successes should often go unnoticed.

---

# Principle 6 — Every Layer Owns One Responsibility

Each subsystem should answer exactly one question.

Responsibilities should never overlap unnecessarily.

Architecture is defined by responsibilities rather than projects, namespaces or folders.

A clear boundary is more valuable than a clever implementation.

---

# Principle 7 — Separate Knowledge From Judgement

Knowing something and deciding what it means are different responsibilities.

The World Model owns knowledge.

Decision systems own judgement.

Presentation systems own expression.

Maintaining this separation prevents accidental coupling between independent systems.

---

# Principle 8 — Memory Exists To Improve Judgement

Memory is not collected simply because it can be.

Every remembered fact should have the potential to improve future understanding or companionship.

If remembering something provides no future value, it should be questioned.

Memory strengthens continuity.

It does not exist for surveillance.

---

# Principle 9 — Preserve Provenance

Knowledge without origin should be treated cautiously.

Whenever practical, ARGUS should retain where information came from.

Examples include:

- Journal observation
- Persistent memory
- External knowledge
- Commander preference
- Inference

Understanding how something became known is often as important as the knowledge itself.

---

# Principle 10 — Unknown Is A First-Class State

Not every question has an immediate answer.

ARGUS should explicitly support uncertainty.

Systems should avoid inventing default values simply to satisfy presentation.

Confidence should increase as evidence accumulates.

---

# Principle 11 — Intelligence Is Layered

Understanding grows through layers.

Raw observations become evidence.

Evidence becomes understanding.

Understanding supports reasoning.

Reasoning enables decisions.

Decisions produce behaviour.

Skipping layers weakens reliability.

---

# Principle 12 — AI Does Not Own Truth

Artificial Intelligence enhances judgement.

It does not define reality.

Large language models may interpret.

They may explain.

They may converse.

They should not become the authoritative source of truth within ARGUS.

Truth belongs to evidence.

---

# Principle 13 — Behaviour Must Be Consistent

Trust is earned through consistency.

Predictable behaviour builds confidence.

Erratic behaviour weakens companionship.

ARGUS should react similarly to similar situations unless new evidence justifies a different response.

---

# Principle 14 — Complexity Must Earn Its Place

Every new subsystem introduces maintenance cost.

Every abstraction introduces cognitive cost.

Additional complexity should exist only when it produces meaningful improvement.

Simplicity is an engineering objective.

Not a limitation.

---

# Principle 15 — Design Follows Behaviour

Visual presentation should reveal behaviour.

It should never compensate for weak behaviour.

Animations, colours and interface elements exist to express internal understanding.

They should not create the illusion of intelligence where none exists.

---

# Principle 16 — Features Must Strengthen The Crew Member Illusion

Every proposed feature should answer one question:

> Does this make ARGUS feel more like a trusted crew member?

If the answer is unclear, the feature should be reconsidered.

Technical achievement alone is not sufficient justification.

---

# Principle 17 — Architecture Must Outlive Implementation

Projects change.

Frameworks change.

User interfaces change.

Programming languages evolve.

Responsibilities remain.

Architecture should describe enduring concepts rather than temporary implementation details.

---

# Principle 18 — Every Session Leaves The Project Clearer

Development should improve understanding as well as functionality.

A successful session is measured not only by new code, but also by improved clarity.

Architecture should become easier to understand.

Responsibilities should become easier to explain.

Documentation should become easier to trust.

---

# The Crew Member Test

Whenever uncertainty exists, ask one question.

> Would a competent human crew member naturally behave this way?

If the answer is yes, continue.

If the answer is no, reconsider the design.

This simple question should resolve the majority of architectural debates.

---

# The Engineering Compass

Everything within ARGUS should support these four statements.

ARGUS exists to be a trusted crew member.

Truth comes from evidence.

The Commander remains the protagonist.

Understanding always comes before expression.

If an implementation weakens one of these statements, the implementation should change.

Not the compass.

ARGUS should feel present, not alive.


