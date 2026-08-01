## Mission Control Continuity

This directory is the authoritative continuity package for ARGUS.

When beginning a new Mission Control session, these documents should provide
enough context to understand what ARGUS is, why its architecture exists, what
has already been established, where development currently stands, and what
should happen next.

Not every document in this directory has the same lifecycle.

Some describe stable doctrine and should change rarely.

Some describe architecture and evolve when ARGUS's understanding changes.

Some preserve completed investigations and architectural decisions.

`Roadmap.md` describes capability direction.

`SESSION_STATE.md` is deliberately volatile and records the current engineering
checkpoint.

Do not assume every document describes the current implementation merely
because it is part of this continuity package.

# ARGUS

ARGUS is an experimental voice-assisted copilot for Elite Dangerous.

The project is being built around a simple idea:

> ARGUS should understand the Commander's situation, not merely react to journal events.

The intended result is a persistent, context-aware crew member that observes the
game, maintains meaningful state, reasons about what is happening, communicates
naturally, and eventually listens and speaks alongside the Commander.

ARGUS is under active development.

---

## Current Capabilities

ARGUS currently includes:

- Live Elite Dangerous journal discovery and ingestion.
- Reconstruction of semantic Commander state from journal events.
- Persistent exobiology knowledge across Elite and ARGUS restarts.
- Exobiology species and sample-progress tracking.
- State-aware Commander requests such as contextual docking questions.
- A Cognition pipeline separating understanding, information resolution,
  judgement and communication.
- Mission Control as the development/debugging interface into ARGUS state.
- The ARGUS Eye with semantic visual states and startup choreography.
- An interactive conversation surface for Commander requests and ARGUS
  responses.
- Automated Core regression coverage.

ARGUS remains a work in progress. Current development is focused on
architectural cleanup and responsibility separation before journal coverage and
higher-level cognition expand further.

---

## Cognitive Direction

ARGUS is moving toward the following conceptual pipeline:

    Elite Dangerous Journal
              ↓
          Observation
              ↓
            State
              ↓
           Context
              ↓
        Understanding
              ↓
        Communication

Journal events are evidence.

They should update ARGUS's understanding of the world rather than directly
dictating presentation or speech.

`CommanderState` represents semantic current truth.

Cognition consumes that state and determines how ARGUS should understand and
respond to Commander requests.

Presentation layers such as Mission Control and the Eye are consumers of that
understanding, not owners of it.

---

## Repository Structure

Key areas include:

    src/
      Argus.Core/
        Cognition/
        Journal/
        Models/

      Argus.MissionControl/

    tests/
      Argus.Core.Tests/

    docs/

`Argus.Core` contains domain state, journal reconstruction and cognition.

`Argus.MissionControl` contains the WPF development/presentation application and
the ARGUS Eye.

`Argus.Core.Tests` contains automated regression coverage for Core behaviour.

Project doctrine, architecture notes, current session state and engineering
backlog live under `docs/`.

---

## Build

From the repository root:

```powershell
dotnet build ./src/Argus.slnx