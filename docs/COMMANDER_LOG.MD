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