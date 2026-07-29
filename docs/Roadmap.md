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

# Phase 2 — Commander Activities

Goal:

Teach ARGUS what the commander is actually doing.

Current activities:

- Biological Sampling
- Material Prospecting

Future activities:

- Mining
- Trading
- Surface Combat
- Settlement Operations
- Salvage
- Rescue
- Exploration
- Cargo Operations
- Additional activities as required

Every activity should include:

- Journal reconstruction
- Unit tests
- Live validation
- Mission Control display

---

# Phase 3 — Situation Awareness

Goal:

Move beyond reconstruction into reasoning.

Instead of reconstructing:

> Commander is On Foot.

ARGUS should understand:

> Commander is probably collecting raw materials.

Possible reasoning outputs:

- Situation
- Evidence
- Confidence
- Intent
- Recommendations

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

---

# Guiding Principle

Mission Control is not the product.

The Brain is the product.

Everything else is simply another way for the Brain to communicate.
