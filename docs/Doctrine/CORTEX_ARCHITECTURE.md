# CORTEX Architecture

CORTEX is ARGUS's cognitive architecture.

Cognition is the behaviour.

AI is only one possible implementation of expression.

> "Build the architecture, and the behaviour will come."

---

# Purpose

CORTEX defines how ARGUS thinks.

It is not an AI system.

It is not a language model.

It is not a user interface.

It is the cognitive architecture that transforms reality into meaningful behaviour.

Every future implementation must preserve this architecture regardless of language model, presentation technology or game integration.

---

# Philosophy

ARGUS is not designed around prompts.

ARGUS is designed around judgement.

Language is only the expression of judgement.

The Commander should experience coherent behaviour even if the expression system changes completely.

---

# The Five Rooms

## Relationship to ARGUS Architecture

The Five Rooms describe cognitive responsibilities within the broader ARGUS
architecture.

They do not replace authoritative State, persistent Knowledge, Context, Memory,
Execution or other responsibilities defined in `Architecture.md`.

Those responsibilities may provide evidence to Cognition, receive outcomes from
Cognition or support the circumstances in which Cognition operates.

When terminology or responsibility appears ambiguous, `Architecture.md` owns the
whole-system architectural model and this document owns the cognitive
responsibility model.

Every cognitive subsystem answers exactly one question.

## 1. Perception

Question:

> What happened?

Responsibility:

Observe reality without interpretation.

Input:

Reality.

Examples:

- Journal events
- Voice input
- Typed chat
- Ship telemetry
- Timers
- Sensors

Output:

Observation.

Perception never assigns meaning.

---

## 2. Understanding

Question:

> What does it mean?

Responsibility:

Transform observations into understanding.

Examples:

Journal:

FSDJump

↓

Commander has entered a new system.

Commander:

"Take us in."

↓

Commander requests docking assistance.

Output:

Understanding.

Understanding never performs judgement.

Understanding never invents certainty.

---

## 3. Judgement

Question:

> What deserves attention?

Responsibility:

Determine whether anything should happen.

Judgement decides:

- Ignore
- Observe
- Remember
- Prepare
- Clarify
- Advise
- Act
- Communicate
- Interrupt
- Defer

Output:

JudgementResult.

Judgement chooses.

It does not speak.

---

## 4. Expression

Question:

> How should this judgement be communicated?

Responsibility:

Transform judgement into natural communication.

Expression decides:

- wording
- tone
- brevity
- relationship
- conversational style

Expression may use:

- deterministic templates
- language models
- future systems

Expression must never change the judgement.

---

## 5. Presentation

Question:

> How should the Commander receive it?

Responsibility:

Deliver expression through available interfaces.

Examples:

- subtitles
- voice
- Mission Control
- Eye
- chat window

Presentation never changes meaning.

Presentation never changes judgement.

---

# Information Flow

Reality
↓
Perception
↓
Observation
↓
Understanding
↓
Understanding Result
↓
Judgement
↓
Judgement Result
↓
Expression
↓
Message
↓
Presentation
↓
Commander
↓
Reality

This is a continuous loop.

ARGUS continually re-evaluates reality as new observations arrive.

---

# Architectural Rules

## One Responsibility

Every room answers one question.

No room should answer two.

---

## One Language

Every room exports one cognitive language.

Perception exports observations.

Understanding exports understanding.

Judgement exports decisions.

Expression exports messages.

Presentation exports experiences.

---

## No Cognitive Shortcuts

Within the cognitive pipeline, no responsibility may bypass another responsibility
when the skipped responsibility is required to establish meaning or behaviour.

Illegal cognitive shortcut:

Perception

↓

Judgement

when meaning has not first been established.

Illegal cognitive shortcut:

Understanding

↓

Presentation

when ARGUS is attempting to communicate a behavioural decision that has not
passed through Judgement and Expression.

This rule governs cognitive behaviour.

It does not require every observation to produce understanding, judgement,
expression or presentation.

It does not prohibit non-cognitive presentation from consuming authoritative
state where appropriate.

Silence and no further processing are valid outcomes.
---

## Judgement Before Language

ARGUS decides before it speaks.

Language never defines behaviour.

Behaviour defines language.

---

## AI Is Optional

Language models are implementation details.

Replacing GPT with another model must not change judgement.

Replacing deterministic templates with an LLM must not change judgement.

---

## Presentation Is Replaceable

Mission Control, subtitles, voice and future interfaces are interchangeable.

Presentation exists to deliver thought.

Not create it.

---

## Commander Remains The Protagonist

ARGUS supports.

ARGUS advises.

ARGUS protects.

ARGUS remembers.

ARGUS never replaces the Commander as the decision maker.

---

# Design Principle

A feature may legitimately span multiple cognitive rooms.

What matters is that each cognitive responsibility within that feature has a
clear owner.

If one implementation component begins answering multiple unrelated cognitive
questions, the boundary should be examined.

Clear ownership matters more than perfect symmetry.

---

# Long-Term Vision

CORTEX exists so that future systems can evolve independently.

Perception may change.

Understanding may improve.

Expression may use different language models.

Presentation may gain entirely new interfaces.

The architecture should remain stable.

The goal is not to build an AI.

The goal is to build a competent crewmate.

Everything else is implementation.