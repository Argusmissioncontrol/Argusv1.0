# Phase 1 — Make the Brain match the Doctrine ⭐⭐⭐⭐⭐

This is the highest priority.

Right now CommanderBriefingService still mixes several responsibilities. CARTOGRAPHER has given us a clean target.

The immediate goal isn't "support more journal events."

It's to make the internal pipeline look like the model.

Journal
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

That means:

Create or formalize a proper World/Commander State model.
Separate state updates from understanding.
Move interpretation into the reasoning layer.
Leave UI and speech as consumers, not participants.

This is the foundation every later feature will stand on.

# Phase 2 — Complete foundational journal coverage ⭐⭐⭐⭐☆

CARTOGRAPHER already identified the important gaps.

I'd implement the foundational events first:

LoadGame
FSDTarget
ApproachBody / LeaveBody refinements
Scan
SAASignalsFound
MissionAccepted
Cargo
UnderAttack
ShieldState
HullDamage

Not because you need "100% coverage," but because these unlock far richer understanding.

# Phase 3 — Build the reasoning engine ⭐⭐⭐⭐⭐

This is where ARGUS starts feeling like a crew member.

Instead of code like:

if (event == ScanOrganic)
    Activity = Exobiology;

you'll have reasoning such as:

Current state...
Recent observations...
Context...
Therefore...

Understanding becomes:

"Commander is conducting exobiology."

instead of

"ScanOrganic happened."

That's the leap from event handling to reasoning.

# Phase 4 — Bring ARGUS to life ⭐⭐⭐⭐⭐

This is the fun part.

Everything you've wanted from the beginning starts to emerge naturally.

For example:

Overlay

Status
Location
Activity
Threat
Mission
Progress

Voice

Instead of fixed announcements:

"FSD Jump."

You get:

"Welcome to Colonia."

or

"One sample remaining."

or

"Looks like this body isn't worth landing on."

Mission Control also becomes a true window into the brain rather than a collection of raw values.


Operation CONSTRUCTION

Make CommanderState the owner of truth.
Separate knowledge from presentation.
Shrink the Brain until its responsibilities are obvious.

Operation CONTEXT

Wake up Situation.
Teach ARGUS what's happening, not just what happened.

Operation VOICE

Connect the speech engine to understanding.
First meaningful greetings.
First contextual travel chatter.
First "One of three" exobiology callouts.

Operation OVERLAY

Build the cockpit companion.
Clean, calm, glanceable.
Information first, decoration second.

Operation PERSONALITY

Dry humour.
Timing.
Silence.
Presence.

### Future capability — ARGUS session launcher

ARGUS should be the natural entry point into an Elite Dangerous session.

After Operation ARISE reaches Ready, when Elite Dangerous is not already running, the Eye may expose a contextual launch control beneath it (working text: "EXPLORE THE STARS").

Selecting it should delegate to an ARGUS-owned launch service rather than launching Elite directly from Mission Control presentation code.

The implementation should support configurable launch methods/targets rather than assuming one machine-specific executable path.

When Elite is detected as active, the launch control should disappear and ARGUS should transition into normal session operation.

Do not introduce button-text randomization in the first implementation.