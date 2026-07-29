# The ARGUS Design Manifesto

ARGUS is not a dashboard.

ARGUS is not a HUD.

ARGUS is not an animated assistant.

ARGUS is a calm, intelligent presence.

ARGUS is a crew member expressed through software.

Everything the user sees should reinforce the same philosophy that guides the Brain:

Observe.

Understand.

Reason.

Assist.

ARGUS never rushes.

ARGUS never guesses.

ARGUS never competes for attention.

It waits.

It watches.

It understands.

Only then does it speak.

# ARGUS Design

Mission statement: ARGUS is not a UI. ARGUS is an intelligentcopilot. Every visual element should communicate the behaviour of theBrain.

# Core Philosophy

ARGUS should observe before acting.

The user should immediately understand that ARGUS is:

Awake

Patient

Listening

Gathering evidence

Reasoning before speaking

The UI must reinforce the same philosophy as the architecture:

State → Evidence → Activity → Intent → Decision → Presentation

The interface never guesses.

# Visual Identity

ARGUS has no humanoid avatar.

Its identity is an abstract animated emblem built from:

Concentric segmented rings

Glowing central core

Orbiting particles

Ambient drifting particles

Soft radial pulses

It should become instantly recognizable as ARGUS.

# The Boot Experience

The startup experience is not a loading screen.

It represents presence.

Suggested wording:

ARGUS ONLINE

Listening...

Awaiting first telemetry...

Remain in this state until the first real journal event (not theinitial reset).

Animation Principles

Motion should be:

Calm

Continuous

Non-intrusive

Elegant

Never frantic

Suggested behaviours:

Outer ring: slow rotation (≈25--30 s)

Inner ring: opposite rotation (≈12--18 s)

Core: gentle breathing pulse (≈5--6 s)

Orbit particles: independent speeds

Ambient particles: slow drift and fade

First signal: single radar sweep and brighter pulse

Avoid:

Progress bars

Busy spinners

Abrupt loops

Flashing effects

# State Model

Listening
SignalDetected
Initializing
Online
Speaking
Alert

Each state changes animation rather than replacing the control.

# Transition Philosophy

The boot interface should evolve naturally:

Listening → Signal detected → Reconstructing commander → Mission Control

No hard cuts.

Reusable Component

Create a reusable WPF UserControl:

ArgusCoreControl

Responsibilities:

Draw emblem

Own animations

Expose state property

Do not couple it to Mission Control.

Future Uses

The same emblem should appear in:

Boot screen

Mission Control

Overlay

Speaking indicator

Notifications

Settings/About

Future interfaces

This is ARGUS's visual identity.

# Implementation Roadmap

Build static vector emblem.

Add storyboard animations.

Create ArgusState enum.

Drive animations from state.

Build BootView around ArgusCoreControl.

Connect first journal trigger.

Smooth transition into Mission Control.

Reuse emblem throughout the application.

# Colour System

Primary Glow

#00E6FF

Secondary Glow

#3DA9FF

Core White

#E6F7FF

Background

#05070A

Panel

#0B1117

Muted

#6F8295

Warning

Amber

Alert

Soft Red

# Typography

Titles

Exo 2 SemiBold

Body

Exo 2 Regular

Numbers

JetBrains Mono

Spacing

2px letter spacing


# Geometry

Corner radius

12px

Stroke width

2px

Panel padding

16px

Ring thickness

4px

Core radius

18px

Outer radius

140px

Gap between rings

8px

# Motion Bible

Outer Ring

30 sec / revolution

Inner Ring

18 sec

Pulse

5 sec

Radar Sweep

0.8 sec

Fade

400ms

Ease

SineEase

# Component Library

ArgusCoreControl

MissionPanel

StatusCard

HeaderBar

TelemetryCard

VoiceBubble

NotificationToast

# Sound Design

No beeps.

No arcade sounds.

No Windows notifications.

Everything should sound

soft

glass

space

precise.

# Voice Design

Never panic.

Never lecture.

Never over-explain.

Never interrupt.

Never speak for trivial events.

Always wait until enough evidence exists.

# UI State Diagrams

Boot

↓

Listening

↓

Signal

↓

Reconstruct

↓

Mission Control

↓

Overlay

↓

Speech

# Visual Hierarchy

# Negative Space Philosophy

# Motion Priority

# Animation Rule

No animation exists solely because it looks cool. Every animation communicates state.

# Accessibility

Accessibility

No information should rely solely on colour.

Motion should be reducible.

Text should always remain readable.

Animations must never obscure information.

# Icon Language

Rounded

Thin strokes

Geometric

Consistent stroke width

Never skeuomorphic

Never glossy

# Layout Philosophy

Every screen should answer, in order:

Where am I?

What am I doing?

Why does it matter?

What should I do next?

# Speaking Indicator

Speaking

Core pulse increases.

Orbit particles brighten slightly.

No waveform.

No microphone icon.

No bouncing bars.

Speech is represented by life, not audio equipment.

# Important

ARGUS will never:

Guess.

Shout.

Flash.

Use unnecessary motion.

Compete with Elite's UI.

Replace Elite's HUD.

Overwhelm the commander.

Pretend certainty where none exists.

Become a chatbot floating on the screen.

Become a robot face.

Become a loading spinner.

Use motion without meaning.

# Design Principles

Brain first.

Presentation reflects reasoning.

Presence over spectacle.

Calm over busy.

Consistency over novelty.

Guiding Motto

ARGUS does not rush.

ARGUS observes.

ARGUS understands.

Then ARGUS assists.

Brain
    │
Decision
    │
Presentation
    │
Overlay