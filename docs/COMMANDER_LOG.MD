# ARGUS Commander Log

> **Document status — Historical development record**
>
> This document preserves ARGUS development milestones, experiments,
> discoveries, abandoned directions and Commander/Mission Control notes.
>
> Entries describe the project as it existed when they were written.
> Later entries may supersede earlier conclusions.
>
> This document is not current doctrine and should not be used as the
> authoritative source for present architecture, implementation state or
> engineering priorities.
>
> For current truth, consult the Doctrine package and `SESSION_STATE.md`.
> For active work, consult `TODO.md`.
>
> Do not rewrite old entries to match the present. Their purpose is to
> preserve how ARGUS evolved.


Operation CARTOGRAPHER

Status:
In Progress

Goal:
Map ARGUS's understanding of Elite Dangerous journal events.

Success Criteria:
Every currently handled event is catalogued, understood, and assigned a clear architectural responsibility before any new functionality is added.

End result: A SHIT TON OF THINGS WERE TALKED ABOUT HOLY FUCKING SHIT OMFG 


## ARGUS Design Philosophy (Locked In)

ARGUS's long-term goal is not to become another HUD overlay, but to become a subtle, living presence within the Elite Dangerous cockpit.

The end-state UI should be intentionally minimal:
- A small animated eye in the corner of the screen.
- No permanent panels or intrusive interface.
- Menus appear only when explicitly requested by the Commander and disappear when closed.
- The eye remains as the only persistent visual element, giving the impression that ARGUS is quietly observing, listening and assisting.

### The Eye

The eye is not a static image. It is an animation system driven by ARGUS's internal state.

Rather than predefined animations, the eye reacts through behaviours:
- Idle
- Listening
- Thinking
- Speaking
- Scanning
- Alert
- Warning
- Critical
- Mission Complete
- Sleeping (future)

Animation exists only to communicate state. Every movement must have purpose. Visual effects that do not convey information or personality should be avoided.

### Communication Architecture

ARGUS's brain decides **what** should be communicated.

Separate communication channels decide **how** it is communicated.

Possible output channels include:
- Eye (visual expression)
- Voice
- Subtitles
- Future outputs (Stream Deck, LEDs, etc.)

The brain must never depend on a specific output method.

### Subtitle Philosophy

Subtitles are an information channel, not a transcript.

Voice may be conversational.

Subtitles should remain concise and easy to read.

### Design Principles

- ARGUS should never demand attention; it should earn it.
- Avoid persistent modes that the Commander must remember.
- Prefer behaviour over decoration.
- Prefer subtlety over spectacle.
- Every animation should communicate something meaningful.
- The Commander should eventually stop thinking of ARGUS as software and instead feel that another crew member is quietly sharing the cockpit.

Operation GHOST: Mission Control complete

- Introduced attached maintenance controls
- Permanent click-through overlay
- Refined window interaction and positioning
- Reorganized Mission Control architecture
- Prepared infrastructure for Operation AWAKENING

The ghost has become part of the ship.


Service Record

ArgusCoreControl
Commissioned: Early ARGUS architecture
Primary duty: Hosted the first visual representation of ARGUS.

Accomplishments:

Carried the original Eye implementation.
Served as the presentation root while the architecture was still forming.
Provided the foundation from which EyeControl was born.
Completed its mission with zero remaining dependencies.

Final Status:

No references found.
Retired with full honors.

ARGUS Development Log

Operation AWAKENING

Status: SUCCESS

✓ Eye extracted into EyeControl
✓ EyeState established
✓ First autonomous startup sequence operational
✓ ArgusCoreControl retired
✓ Build successful
✓ Runtime verified

Operation AWAKENING
Status: SUCCESS

ARGUS now exhibits natural blink cadence and recovery.
Presence increased.
Mechanical appearance reduced.

Next frontier:
Teach the Sensor Core how to breathe.

Operation VITAL SIGNS — Milestone 1 Complete

Today ARGUS ceased to be represented by a temporary eye scaffold and began its transition into the Sensor Core. The visual system now possesses hierarchy, named architectural layers, and the beginnings of an instrumentation language. Future work shifts from placeholder geometry to purpose-driven visual components and stateful animation.

Operation AIRLOCK
STATUS: COMPLETE

Operation HIERARCHY
STATUS: COMPLETE

Operation CONSTELLATION
STATUS: COMPLETE

Operation PARALLAX
STATUS: COMPLETE

Current Build
STATUS: G.I.G.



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

---

# 2026-07-31 — Visual Identity Breakthrough

The previous Core experiments established what ARGUS should not be.

Rejected directions included permanent emitters, lenses, plasma spheres, beads, fluid bodies, filaments and decorative centre objects.

The canonical direction is now:

- the centre remains empty during Idle;
- mechanical structures align during initialization;
- independent energy layers communicate runtime state;
- the centre bloom appears only during meaningful activity;
- the Eye itself encodes semantic information.

Operation ARISE has evolved into Operation AWAKENING.

The canonical startup sequence now prioritises large, deliberate mechanical ring alignment before energy convergence.

Operation CURRENT remains a useful prototype and source of energy-region infrastructure, but its sequential Idle pulse is not the final resting behaviour.

Operation LIFEBLOOD is currently responsible for completing independent energy layers across the three dominant structural rings.

The first semantic gameplay proof will be biological sampling:

- Sample One retains Ring One.
- Sample Two retains Ring Two.
- Sample Three retains Ring Three.
- Completion produces a temporary centre bloom.

Permanent rule:

Movement belongs to machinery.

Light belongs to energy.

The Eye does not animate to entertain.

The Eye animates to communicate.

✅ Operation LIFEBLOOD
Independent outer energy layer.
Independent secondary energy layer.
Three semantic rings now possess energy systems.
Centre bloom infrastructure established.
Boot containment bloom implemented.
Power-down animation accidentally discovered and preserved for Operation DORMANCY.