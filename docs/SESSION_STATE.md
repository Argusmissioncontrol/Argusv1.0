# ARGUS Session State

## Purpose

This document is the current handover checkpoint for ARGUS.

It should allow a new coding session, computer, developer, or ChatGPT conversation to quickly understand:

- What currently works
- What is being worked on
- What decisions have already been made
- What should happen next

This is a snapshot, not a full development history.

---

## Current Milestone

Mission Control is online and successfully reading live Elite Dangerous journal data.

The current implementation has been tested during live gameplay.

---

## Current Branch

`feature/mc-003-live-journal-reader`

---

## Current Solution Structure

```text
Argus.Core
Argus.Data
Argus.Elite
Argus.MissionControl
Argus.Modules.Exobiology

## Responsibilities

## Argus.Core

Contains the foundational application model:

Journal reading
Commander state
Commander briefing
Core services
Shared models

## Argus.Core is not the ARGUS Brain.

It represents facts and application state.

## Argus.Data

Reserved for persistence and storage concerns.

SQLite is planned but not yet implemented.

## Argus.Elite

Reserved for Elite Dangerous-specific integration.

Its final responsibilities still need clarification as the journal implementation currently exists in Argus.Core.

Avoid duplicating journal parsing here without an architectural decision.

## Argus.MissionControl

WPF application used to display and verify ARGUS state.

Mission Control is currently both:

- The development interface
- A transparency and debugging interface for the future Brain

It may become optional once voice and overlays exist, but it remains useful for seeing what ARGUS believes.

Argus.Modules.Exobiology

Domain module for exobiology knowledge and logic.

Planned responsibilities:

Species knowledge
Planet surveys
Commander discoveries
Commander observations
Community knowledge
Exobiology recommendations

The Brain should consult this module rather than own exobiology knowledge directly.

Current Architecture
Elite Dangerous Journal
        ↓
JournalReader
        ↓
CommanderBriefingService
        ↓
CommanderState
        ↓
CommanderBriefing
        ↓
Mission Control

Planned architecture:

Elite Dangerous Journal
        ↓
Core
        ↓
CommanderState
        ↓
ARGUS Brain
        ├── Mission Control
        ├── Voice
        ├── Overlay
        └── Domain Modules
Key Principle

CommanderState stores facts.

The future Brain interprets those facts.

Domain modules provide specialist knowledge.

Mission Control, voice and overlays communicate conclusions.

Completed
Solution and initial project structure
Live journal location detection
Live journal reading
Safe journal access using FileShare.ReadWrite
Two-second journal polling
Commander state reconstruction
Commander status tracking
Commander activity tracking
Current-system tracking
Biological sample tracking
Species progress tracking
Mission Control WPF display
Live gameplay integration test
Initial project documentation
Initial personality documentation
Initial exobiology field notes
Confirmed Live State Transitions

The following transitions were observed successfully:

On Foot
→ In Ship
→ Flying
→ Supercruise
→ Planet approach
→ Orbit
→ On Foot
→ SRV
→ On Foot
Current Commander Status Model

Known statuses include:

Unknown
Docked
Flying
Supercruise
Landed
OnFoot
SRV
InShip

Status represents the Commander's physical or operational state.

Current Commander Activity Model

Known activities currently include:

Unknown
BiologicalSampling
OrganicDataSold

Current behaviour:

Activity often represents the last meaningful activity rather than the Commander's ongoing objective.

This needs refinement.

Known Issues
SRV State Transition

Leaving the ship directly into the SRV can temporarily or incorrectly report:

Landed

Likely cause:

Relevant SRV launch or deployment journal events are not yet handled explicitly.

Potential issue:

MC-014 Improve SRV state transitions

Activity Persistence

BiologicalSampling can remain active while flying, travelling or orbiting.

This showed that activity currently behaves like “last meaningful event”.

Potential issue:

MC-015 Activity State Machine

Startup Reconstruction

Some values can initially display as Unknown until a relevant event arrives.

Live updates work correctly after startup.

Potential issue:

MC-016 Improve startup state reconstruction

Project Responsibility Review

Argus.Core currently contains journal logic while Argus.Elite also exists.

Before adding more Elite integration code, decide the intended boundary to prevent duplicate responsibilities.

Exobiology Field Knowledge
HIP 60247 — Body 8 A

Confirmed genera:

Bacterium
Concha
Frutexa
Tubus
Tussock

Commander observations:

At least five genera were confirmed
Multiple genera were located within approximately 1 km
Bacterium was easier to identify through colour contrast
Mountainous terrain made landing and SRV travel difficult
Blue markers represented the same biological cluster
Green markers indicated sufficient genetic distance
Purple markers represented different genera
Wregoe QH-G c25-8 — Body 1 A

Recorded finds:

Bacterium Aurasus
Concha — exact species not yet recorded
Frutexa Acus
Tubus Compagibus
Tussock Ignis

Commander observation:

Concha appeared around crater interiors and rims
This remains a preliminary personal observation
It should not yet be treated as universal biological knowledge
Design Decisions
The journal is an input, not the product
CommanderState is application memory
CommanderBriefing is a presentation projection
Mission Control is not the ARGUS Brain
The Brain should interpret state, not parse raw journal text
Modules should behave as domain experts
The Brain should orchestrate modules
Exobiology knowledge belongs in Argus.Modules.Exobiology
Community knowledge and Commander knowledge should remain distinguishable
ARGUS should serve the Commander, not enforce a playstyle
ARGUS should eventually feel like a trusted, conversational crewmate
Avoid creating architecture merely because a future feature might require it
Current Proposed Work

Before adding Argus.Brain, inspect existing responsibilities and clarify boundaries.

Recommended immediate task:

Architecture Responsibility Audit

Review:

Argus.Core
Argus.Elite
Argus.Modules.Exobiology
Argus.MissionControl

Determine:

Which project owns raw journal access
Which project owns Elite-specific journal parsing
Which project owns generic CommanderState
Whether Argus.Elite is currently intentionally empty
Whether any planned work would duplicate an existing service

Do not move code simply to make the folders appear cleaner.

Record the decision first.

Next Exact Step

Open and inspect:

Argus.Elite.csproj
Argus.Core.csproj
Argus.MissionControl.csproj
Argus.Modules.Exobiology.csproj

Then inspect the solution project references.

Document the intended dependency direction before implementing the next feature.

Potential desired dependency direction:

Argus.MissionControl
        ↓
Argus.Core

Argus.Elite
        ↓
Argus.Core

Argus.Modules.Exobiology
        ↓
Argus.Core

This is not yet confirmed.

Avoid circular references.

Current Validation Status

Last known status:

Build: GIG
Git working tree: Clean
Home PC and Codespaces: Synchronized
Live Elite test: Successful
End-of-Session Handover Checklist

Before ending every coding session:

Save all files
Build the full solution
Confirm GIG
Run available tests
Update this document
Record what changed
Record unresolved issues
Write the next exact action
Run:
git status
git diff
Commit with a meaningful message
Push the active branch
Confirm the working tree is clean

Then save, build and commit it:

```bash
dotnet build Argus.sln
git add docs/SESSION_STATE.md
git commit -m "Add ARGUS session handover checkpoint"
git push
git status

At the end of every future coding session, we will update at least these sections:

Current Branch
Completed
Known Issues
Current Proposed Work
Next Exact Step
Current Validation Status

## End Goal

ARGUS is being built as a persistent, context-aware Elite Dangerous crewmate.

The intended final experience is primarily conversational and voice-driven.

Mission Control is currently used to validate state and make ARGUS reasoning visible during development.


Session Summary
---------------
Completed:
- Introduced SetActivity() helper to centralize activity state transitions.
- Introduced SetStatus() helper to centralize status state transitions.
- Refactored all CommanderBriefingService status updates to use SetStatus().
- Refactored all CommanderBriefingService activity updates to use SetActivity().
- Removed OrganicDataSold from CommanderActivity.
- CommanderActivity now represents persistent commander activity rather than transient journal events.
- FSDJump now clears CommanderActivity.
- SellOrganicData now clears CommanderActivity.
- Verified no direct status/activity mutations remain in CommanderBriefingService.
- Full solution builds successfully.

Architecture Decisions:
- Journal events are not commander activities.
- CommanderStatus and CommanderActivity now have dedicated transition helpers.
- CommanderState remains the single authoritative state model.

Next Exact Step:
- Review CommanderActivity lifecycle for remaining transitions.
- Decide whether docking should preserve or clear activity.
- Continue reducing duplication only where it improves clarity.

Validation:
- dotnet build: PASS
- Working functionality preserved

See `PROJECT.md` for the full project objective.