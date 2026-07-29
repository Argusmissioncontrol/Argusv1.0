# ARGUS Roadmap

> *"Build the brain first. Everything else is simply another way for the brain to communicate."*

---

# Vision

ARGUS is not intended to be a Mission Control application.

Mission Control is simply the first presentation layer used while developing the ARGUS Brain.

The long-term goal is a voice-assisted Elite Dangerous copilot capable of understanding the commander's situation, reasoning about it, and communicating naturally.

---

# Core Architecture

```text
Elite Journal
        │
        ▼
JournalReader
        │
        ▼
CommanderBriefingService
        │
        ▼
CommanderBriefing
        │
        ▼
ARGUS Brain
        │
        ├── Situation
        ├── Intent
        ├── Knowledge
        ├── Recommendations
        └── Decision Layer
                 │
        ┌────────┼────────┐
        ▼        ▼        ▼
 Mission     Overlay    Speech
 Control
```

The presentation layer should never contain game logic.

Its responsibility is only to present what the brain already understands.

---

# Phase 1 — Foundation

Goal:

Create a reliable reconstruction of the commander's current state.

Completed:

- Live Journal Reader
- CommanderBriefing reconstruction
- Status reconstruction
- Activity reconstruction
- DockSRV reconstruction
- Material Prospecting activity
- Automated unit testing
- Initial regression test suite

Future additions:

- Expand reconstruction coverage.
- Increase automated test coverage.
- Continue validating reconstruction with live Elite sessions.

---

# Phase 1.5 — Confidence

Before we build the Brain, I want to be able to say:

"I trust CommanderBriefing."

That means:

Live-tested
Unit-tested
Stable
Predictable

Because the Brain is only as good as the information it receives.

Updated Phase 2 --- Commander Activities

Goal

Teach ARGUS what the commander is actually doing.

Core Principle

Physical state does not determine activity.

Instead, ARGUS should infer activities from evidence gathered through:

Journal events

Targets

Scans

Interactions

Recent event sequences

Examples

The following should not automatically imply an activity:

Landed

does not mean:

Exobiology

Likewise:

SRV

does not mean:

Material Prospecting

Activities are confirmed only when sufficient evidence exists.

Example Triggers

Organic Scan
→ Biological Sampling

Material Collected
→ Material Prospecting

Targeted or Scanned Wreck
→ Salvage / Exploration

Hardpoints + Combat Events
→ Combat

Current activities:

Biological Sampling

Material Prospecting

Future activities:

Mining

Trading

Surface Combat

Settlement Operations

Salvage

Rescue

Exploration

Cargo Operations

Additional activities as required

Every activity should include:

Trigger detection

Journal reconstruction

Confidence evaluation

Unit tests

Live validation

Mission Control presentation

---

#Updated Phase 3 --- Situation Awareness

Goal

Move beyond reconstruction into reasoning.

ARGUS should reason using layers of understanding rather than reactingdirectly to journal events.

Journal Events
        │
        ▼
Physical State
(On Foot, SRV, Ship, Docked...)

        │
        ▼
Evidence
(Targets, Scans, Interactions,
Recent Event History)

        │
        ▼
Activity Detection
(What is happening?)

        │
        ▼
Intent
(What is the commander trying to achieve?)

        │
        ▼
Priority Resolver
(Which activity currently owns ARGUS?)

        │
        ▼
Decision Layer

Rather than assuming intent from state, ARGUS should infer intent usingaccumulated evidence.

Examples

Landed

↓

Planetary Context

↓

Unknown Intent

becomes

Organic Scan

↓

Biological Sampling

or

Target Wreck

↓

Salvage

or

Hardpoints + Incoming Fire

↓

Combat

When evidence is insufficient, ARGUS should remain neutral rather thanguessing.

Reasoning outputs may include:

Situation

Evidence

Confidence

Activity

Intent

Recommendations

This is the beginning of the ARGUS Brain.
---

# Phase 4 — Knowledge

Goal:

Separate temporary state from long-term knowledge.

Examples:

Static knowledge:

- Exobiology database
- Planet information
- Game mechanics

Commander knowledge:

- Visited systems
- Discovered species
- Expedition history
- Personal preferences
- Long-term statistics

CommanderBriefing should represent the present.

Knowledge should represent memory.

---

# Phase 5 — Decision Layer

Goal:

Determine what deserves attention.

Not every reconstructed event should be shown or spoken.

The Decision Layer determines:

- Ignore
- Display
- Speak
- Record
- Recommend

This prevents unnecessary information overload.

---

# Phase 6 — Presentation

Presentation layers should remain independent.

Mission Control

Purpose:

Development and diagnostics.

Overlay

Purpose:

Minimal in-flight information.

Speech

Purpose:

Natural spoken interaction.

Future presentation methods should require no changes to the ARGUS Brain.

---

# Phase 7 — Personality

Goal:

Make ARGUS feel like a companion rather than a notification system.

Examples:

Instead of:

> FSD complete.

ARGUS may say:

> Welcome, Commander.

Instead of:

> Scan complete.

ARGUS may say:

> One sample down. Two to go.

The personality layer should never interfere with accuracy.

---

# Phase 8 — Maintenance Flights

Feature development should periodically pause for engineering maintenance.

Typical maintenance includes:

- Remove dead code
- Simplify architecture
- Remove duplication
- Improve naming
- Increase test coverage
- Improve documentation
- Review responsibilities
- Reduce technical debt

A healthy codebase is a feature.

---

# Development Principles

Every new feature should answer:

Does this improve the Brain?

If not:

Should it belong in the presentation layer instead?

Every bug fix should be followed by:

- A regression test whenever practical.

Every architectural decision should favour:

- Simplicity
- Separation of responsibilities
- Testability
- Long-term maintainability

New Development Principle --- Intent Before Personality

ARGUS should never speak simply because an event occurred.

Instead, it should determine:

What happened?

What evidence exists?

What activity is occurring?

What is the commander's intent?

Is this worth communicating?

Only then should the personality layer decide how to communicate it.

Understanding always comes before presentation.

---

# Guiding Principle

Mission Control is not the product.

The Brain is the product.

Everything else is simply another way for the Brain to communicate.


Architectural Summary

The mental model for ARGUS should be:

State --- Where am I?

Evidence --- What has just happened?

Activity --- What am I currently doing?

Intent --- What larger goal am I pursuing?

This distinction allows ARGUS to behave like a knowledgeable crew memberrather than a journal event announcer. Presentation layers (MissionControl, Overlay, Speech, and future interfaces) should only communicatethe conclusions reached by the Brain---they should never infer gameplaylogic themselves.
