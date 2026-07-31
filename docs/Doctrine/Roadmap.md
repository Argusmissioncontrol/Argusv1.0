# Roadmap

---

## Document Purpose

Defines how ARGUS evolves.

This document describes the long-term growth of ARGUS from an observation system into a trusted crew member.

Unlike architecture, this document is expected to evolve.

Unlike philosophy, this document is expected to change.

It records direction rather than destination.

---

## Audience

Anyone planning future development.

---

## Read Order

Read After

- ARGUS_DESIGN.md

Read Before

- SESSION_STATE.md

---

# Introduction

ARGUS does not evolve by collecting features.

It evolves by developing capabilities.

Every stage should deepen understanding before introducing additional complexity.

The objective is not to build more software.

The objective is to build a more capable crew member.

---

# Guiding Principle

Growth should increase capability.

Growth should not increase complexity.

Every new subsystem should strengthen existing foundations before introducing entirely new concepts.

Depth is preferred over breadth.

---



# Capability I — Observation

Mission

Teach ARGUS to see.

Objectives

- Reliable journal ingestion.
- Observation pipeline.
- Event normalisation.
- Stable event processing.
- Initial World Model.
- Basic Commander reconstruction.

Success

ARGUS consistently knows what happened.

---

# Capability II — Understanding

Mission

Teach ARGUS to understand.

Objectives

- Evidence system.
- Activity recognition.
- Context recognition.
- World Model expansion.
- Intent discovery.
- Relationship building between observations.

Success

ARGUS consistently understands what is happening.

---

# Capability III — Memory

Mission

Teach ARGUS to remember.

Objectives

- Persistent Commander history.
- Expedition history.
- Personal preferences.
- Discovery records.
- Habit recognition.
- Long-term memory architecture.

Success

ARGUS improves because of shared experience.

Not because of additional programming.

---

# Capability IV — Conversation

Mission

Teach ARGUS to communicate.

Objectives

- Conversation planner.
- Natural speech.
- Silence system.
- Context-aware dialogue.
- Speech variation.
- Personality consistency.

Success

ARGUS speaks only when communication improves the Commander's experience.

---

# Capability V — Judgement

Mission

Teach ARGUS to decide.

Objectives

- Attention Engine.
- Recommendation Engine.
- Opportunity detection.
- Risk assessment.
- Contextual reminders.
- Decision prioritisation.

Success

ARGUS consistently identifies what matters.

Not merely what happened.

---

# Capability VI — Initiative

Mission

Teach ARGUS to assist.

Objectives

- Route preparation.
- Engineering assistance.
- Expedition planning.
- Navigation support.
- Workflow optimisation.
- Intelligent suggestions.

Success

ARGUS quietly prepares before the Commander asks.

---

# Capability VII — Companionship

Mission

Teach ARGUS to become a crew member.

Objectives

- Relationship continuity.
- Long-term familiarity.
- Shared expedition history.
- Adaptive communication.
- Meaningful initiative.
- Consistent behaviour.

Success

Flying without ARGUS feels like an empty seat.


Current Position

✓ CARTOGRAPHER Complete

ARGUS is currently transitioning from
Observation
to
Understanding.

Current focus:
Implement the doctrine established by CARTOGRAPHER.

---

# Current Presentation Programme.

---

# Current Presentation Programme

ARGUS is currently developing its semantic visual language.

This work does not replace the primary Roadmap capabilities.

It strengthens the Presentation layer through which future understanding, communication and judgement will be expressed.

---

## Operation SEMANTICS

Status

Foundation Complete

Mission

Separate visual meaning from visual implementation.

Completed

- VisualIntent semantic vocabulary.
- VisualImportance classification.
- VisualRequest input contract.
- VisualResponse and VisualResponseKind transient-response contracts.
- VisualResolution combined output contract.
- VisualStateResolver translation layer.
- EyeControl.ApplyVisualRequest presentation boundary.
- MainWindow startup migrated from direct EyeState assignment to semantic VisualRequest routing.

Current pipeline

VisualRequest

↓

VisualStateResolver

↓

VisualResolution

↓

Persistent EyeState plus optional transient VisualResponse

↓

EyeControl

Result

External systems can describe what ARGUS intends to communicate without knowing how the Eye renders it.

No additional presentation abstractions should be introduced unless a demonstrated behaviour requires them.

---

## Operation AWAKENING

Status

Canonical Mechanical Choreography Established

Mission

Give ARGUS a recognizable startup ritual.

Completed

- Semantic Boot request connected to startup.
- Smooth initial presence and scale transition.
- Large mechanical ring rotations.
- Alternating alignment directions.
- Staggered structural indexing.
- Calibration acknowledgement.
- Transition into quiet Ready state.
- Startup duration extended to allow the mechanical sequence to complete.

Confirmed design result

The Eye reads as a powerful precision instrument setting itself up and locking into operational alignment.

Protected decision

The canonical mechanical startup choreography must not be casually redesigned.

Future work may refine timing, easing and visual continuity without removing its identity.

Remaining

- Complete inward energy propagation.
- Add the final temporary centre activation bloom.
- Confirm clean handoff from boot energy to Idle energy.
- Review all boot paths so structure and associated energy remain aligned.

---

## Operation LIFEBLOOD

Status

In Progress

Mission

Create independent emitted-energy layers for the three dominant structural rings.

Required architecture

Each dominant ring must possess:

- a structural layer;
- an independent energy layer.

Structural layers move during Operation AWAKENING.

Energy layers communicate runtime state.

Required rings

- outer fragmented structural ring;
- primary fragmented structural ring;
- secondary fragmented structural ring.

Objectives

1. Audit and remove obsolete experimental glow and pulse infrastructure.
2. Define one reusable energy-layer construction path.
3. Build independent energy collections for all three dominant rings.
4. Preserve sharp structural strokes above their emitted light.
5. Keep energy geometry aligned with structure during startup.
6. Establish the quiet Idle energy state.
7. Add transient energy responses for attention, progress, completion and alerts.
8. Add centre bloom behaviour for Listening, Thinking, Speaking and completion.

Idle requirements

- no permanent centre light;
- no synchronized global pulse;
- no continuous mechanical movement;
- low and uneven light intensity;
- independently timed, subtle energy variation;
- readable against Elite Dangerous backgrounds.

---

## First Semantic Proof

After LIFEBLOOD establishes stable energy layers, implement biological sampling as the first complete semantic visual behaviour.

Three samples map to the three dominant energy rings.

Each sample retains one additional energized ring.

The third sample produces a completion response and temporary centre bloom.

Success condition

The Commander can understand biological sampling progress from the Eye without reading a separate progress indicator.

---

# Foundation Work

Some work benefits every chapter.

Examples include:

Documentation.

Testing.

Architecture refinement.

Performance improvements.

Code quality.

Developer tooling.

These are continuous investments rather than individual milestones.

---

# Research

Some questions intentionally remain unanswered.

Current areas of exploration include:

How should confidence be represented?

How should trust influence behaviour?

Can ARGUS recognise long-term routines?

How should memory evolve over years?

How should forgotten information be handled?

How should multiple Commanders be supported?

Research is not unfinished work.

Research is deliberate uncertainty.

---

# Exploratory Ideas

These ideas may eventually become valuable.

They are not commitments.

Examples include:

Wing support.

Fleet coordination.

Planetary expedition planning.

Dynamic storytelling.

Cross-session learning.

Advanced reasoning models.

Future interface concepts.

Ideas remain here until sufficient evidence justifies development.

---

# Technical Debt

Technical debt should always be intentional.

Deferred work should include:

Reason.

Impact.

Conditions for reconsideration.

Future developers should understand why something was postponed.

Not simply that it was.

---

# Measuring Progress

Progress is measured through capability rather than feature count.

Examples.

Observation quality.

Reasoning quality.

Memory usefulness.

Communication quality.

Consistency.

Trust.

Companionship.

If these improve...

ARGUS improves.

---

# Living Roadmap

The roadmap is never finished.

Every completed chapter creates new questions.

Every improvement reveals new opportunities.

ARGUS has no final version.

Only increasing maturity.

---

# Horizon

The long-term vision remains unchanged.

Create the most believable AI crew member possible.

Every future decision should move ARGUS closer to that goal.

The destination may never be fully reached.

That is acceptable.

The journey itself is the project.

---

# Roadmap Compass

ARGUS should become more capable without becoming more complicated.

Every chapter should strengthen understanding.

Every capability should strengthen companionship.

Every improvement should reinforce one simple illusion:

There is someone competent sitting beside the Commander.


## Current Milestone 30/07/2026 ##

☑ Freeze CARTOGRAPHER v1.0.
☐ Refactor the brain architecture.
☐ Align CommanderBriefingService with the doctrine.
☐ Add the missing foundational journal events.
☐ Test live in Elite Dangerous.
☐ Introduce richer context and understanding.
☐ Build the compact Overlay.
☐ Expand voice and personality.
☐ Polish Mission Control.


ARGUS Eye Visual Roadmap
✅ Operation AIRLOCK (Complete)

Goal: Establish visual breathing room and remove the feeling of a cramped HUD.

Completed
Increased spacing between rings.
Improved negative space.
Established a cleaner visual silhouette.
✅ Operation HIERARCHY (Complete)

Goal: Give every ring a permanent visual responsibility.

Completed
Defined primary, secondary and ghost ring hierarchy.
Established permanent opacity levels.
Prevented all rings from competing equally for attention.

Result

The Eye reads as a layered instrument rather than concentric circles.

✅ Operation CONSTELLATION (Complete)

Goal: Add instrumentation detail without introducing additional rings.

Completed
Calibration dots.
Bead clusters.
Curated asymmetry.
Larger anchor beads.

Design rule

Never add another complete ring if sparse instrumentation can achieve the same visual richness.

✅ Operation PARALLAX (Complete)

Goal: Break perfect geometry.

Completed
Relief cuts.
Uneven segmentation.
Engineering joints.
Non-uniform gap placement.

Result

The Eye now resembles manufactured hardware rather than perfect geometry.

✅ Operation LUMINANCE (Complete)

Goal: Give structural rings depth through light.

Completed
Multi-layer illuminated ring rendering.
Uneven glow profiles.
Permanent structural glow independent from animation.
Core stroke separated from luminance layer.
✅ Operation CURRENT (Prototype Complete)

Goal

Discover how ARGUS should express idle electrical energy.

Findings

Attempted:

global pulse
opacity animation
blur animation
dedicated pulse halo
energy migration
physical arc animation
grouped energy regions
Conclusion

Current architecture is valid.

Current animation is not the final behaviour.

Most important lesson:

Animation should operate on visual energy regions, not physical geometry.

This operation produced the required infrastructure for future state animations.

🔜 Operation EQUILIBRIUM

Highest Priority

Goal

Define ARGUS' natural resting appearance.

This is not an animation task.

This is a visual identity task.

The Eye should appear electrically alive even while completely static.

Objectives
Every ring has its own luminance identity.
Uneven glow across every structural ring.
Permanent powered appearance.
No perfectly uniform illumination.
A frozen screenshot should already feel like a functioning ship subsystem.
Design Principle

Identity first.

Behaviour second.

🔜 Operation ARISE

Boot Sequence

Executed only once during initialization.

Sequence
Offline

↓

Center emitter ignites

↓

Inner ring comes online

↓

Primary ring initializes in structural segments

↓

Companion rings activate

↓

Calibration details appear

↓

Single synchronization pulse

↓

Brief stillness

↓

Ready
Design Rules
Not a light show.
Not decorative.
Represents hardware initialization.
Every visual event communicates system state.
Startup ends by reaching the EQUILIBRIUM state.
Future Behaviour States

These operate after EQUILIBRIUM has been established.

Ready

Very subtle energy drift.

Not a breathing animation.

Almost imperceptible.

Simply prevents the Eye from feeling frozen.

Listening

The Eye focuses.

Possible behaviour:

outer rings soften
inner structures sharpen
emitter becomes more intense

Feels like sensor focus rather than excitement.

Speaking

Energy expands outward.

Emitter remains bright.

Structural rings become slightly more energized.

Feels like information leaving ARGUS.

Alert

High-energy state.

Possible behaviour:

sharper glow
stronger contrast
one or two decisive synchronization pulses
optional alternate alert hue (to be evaluated later)

Must remain readable within Elite Dangerous' visual language.

Design Philosophy

The Eye is not decorative.

Every animation must communicate one of three things:

State
Intent
Energy

If an animation exists only because it "looks cool", it should be rejected.

The objective is for ARGUS to feel like a subsystem that Frontier Developments forgot to ship with Elite Dangerous—not like an overlay or a sci-fi screensaver.


I'd add this as a permanent design rule:

When designing a new visual effect, first ask:

"If I pause the animation on a single frame, does it still look like ARGUS?"

If the answer is no, improve the static composition before adding more animation.


31/07/2026

current design roadmap:

ARGUS Visual Roadmap v1
Phase 0 — Foundation ✅

Goal: Establish the visual language.

Completed:

✔ Eye silhouette
✔ Engineering language
✔ Recursive philosophy
✔ Identity vs Behaviour
✔ State-driven design
✔ Center philosophy
✔ Non-negotiable design manifesto

At this point, ARGUS has an identity.

Phase 1 — Structural Foundation
Goal

Finish the Eye as a physical instrument.

No fancy behaviours yet.

Deliverables
Final ring geometry
Ring spacing
Segment layout
Companion rings
Outer detailing
Center aperture
Glow tuning
Final proportions

Questions to answer:

If everything was turned off...

Would someone still recognize ARGUS?

If yes...

The structure is complete.

Phase 2 — State Engine

This is the biggest milestone.

Instead of animations...

We create states.

For example:

Offline

↓

Boot

↓

Idle

↓

Listening

↓

Thinking

↓

Speaking

↓

MinorEvent

↓

MajorEvent

↓

CriticalEvent

Every animation afterwards becomes:

State -> Visual Response

instead of

PlayAnimation42()

This keeps the project scalable.

Phase 3 — Visual Vocabulary

Now we define what each state is allowed to manipulate.

Not code.

Concepts.

For example:

Rotation

Can vary

speed
direction
Glow

Can vary

intensity
radius
Bloom

Can vary

existence
size
opacity
Hue

Can vary

neutral
warning
danger
Ring emphasis

Can vary

outer
middle
inner
Segment activation

Can vary

sequential
retained
ripple
simultaneous

These become the "words" ARGUS speaks.

Phase 4 — Semantic Behaviours

This is the exciting one.

Now the Eye starts representing Elite Dangerous itself.

Examples:

Exobiology

Three rings.

Three samples.

Persistent progress.

FSD

Charging sequence.

Jump.

Reset.

Discovery

System-wide acknowledgement.

Fuel Scoop

Outer ring intake.

Docking

Stable synchronization.

Guardian

Progressive activation.

Route plotting

Calculation language.

Voice

Speaking.

Listening.

Thinking.

Nothing decorative.

Everything meaningful.

Phase 5 — Behaviour Polish

Only now do we start asking:

"What makes this feel premium?"

Examples:

easing
inertia
tiny delays
bloom decay
overshoot
shader work
motion smoothing

Notice something?

These never define behaviour.

They only improve it.

Phase 6 — Personality Layer

This is something we haven't really talked about yet.

Not humour.

Not voice lines.

Visual personality.

Examples:

When ARGUS succeeds...

Its pulse feels confident.

When searching...

It feels curious.

When waiting...

It feels patient.

When warning...

It feels focused.

Not through faces.

Not through emojis.

Through timing.

That's incredibly subtle.

Phase 7 — Adaptive Intelligence

Long-term dream.

ARGUS begins combining behaviours.

Imagine:

Listening

Exobiology

Danger nearby

The Eye becomes a composition of states instead of a single animation.

That's where it starts feeling alive.

Underneath all of this...

I think there's one architectural piece we should add.

Visual Event Pipeline

Instead of every subsystem touching the UI directly...

Everything should emit visual events.

Something like:

Game Event

↓

Visual Intent

↓

State Resolver

↓

Animation Engine

↓

Eye

Example:

Bio Sample Collected

↓

Progress +1

↓

Semantic Mapper

↓

Ring 2 retained

↓

Pulse

↓

Done

The Eye never needs to know what "Exobiology" is.

It only understands concepts like:

progress
completion
attention
urgency
speaking
listening
focus
alert

That's a clean separation of responsibilities.

Milestone 1: Complete the Instrument (structure).

Milestone 2: Teach it to Communicate (state engine).

Milestone 3: Teach it Meaning (semantic behaviours).

Milestone 4: Refine the Experience (polish and personality).


IMPORTANT

Each primary structural ring consists of two independent layers:

- Structural layer
- Energy layer

Structural layers define the instrument itself.
They only move during Operation AWAKENING.

Energy layers communicate ARGUS's operational state.
They illuminate, pulse, propagate and retain progress,
but never replace or distort the underlying structure.

Movement belongs to machinery.

Light belongs to energy.

