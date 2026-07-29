SESSION_STATE.md

Volatile checkpoint. Read ARGUS_CONTEXT.md first.

Update this file at the end of every coding session.

This file records the present state, not the full project history.

Timestamp

2026-07-29

Current branch

Not verified in this handover.

Previously used development branches include Mission Control feature branches.

Before making changes, run:

git branch --show-current
git status

Do not rely on a branch name from memory.

Current milestone

Documentation and design-definition milestone completed.

ARGUS now has:

an updated roadmap;

a dedicated ARGUS_DESIGN.md;

a refined activity/intent architecture;

a defined visual identity;

a planned reusable ArgusCoreControl;

a planned boot/listening experience;

a clear transition from foundation work into ARGUS Visual Identity.

The next coding milestone is:

ARGUS Visual Identity — Sprint 1

Initial target:

ArgusState
ArgusCoreControl
Static vector emblem

No animation, boot replacement, or journal integration until the static emblem compiles and renders correctly.

Documentation work completed

ARGUS_DESIGN.md

Created and expanded into a dedicated living design specification.

It now defines or begins to define:

the ARGUS Design Manifesto;

product identity;

visual identity;

boot philosophy;

colour system;

typography;

geometry;

motion principles;

component direction;

sound design;

voice design;

UI state flow;

design principles;

the “What would ARGUS do?” test.

The document is intentionally separate from ARGUS_CONTEXT.md.

Its role is:

Define what ARGUS should look like, feel like, sound like, and how it should express intelligence.

Roadmap

Updated to reflect the architectural model:

State → Evidence → Activity → Intent

The roadmap now treats Intent as a future reasoning layer rather than inferred physical state.

## Visual Identity Foundation

Created the initial Mission Control structure for reusable visual
components.

Added:

Argus.MissionControl/
    Controls/
        ArgusCoreControl.xaml
        ArgusCoreControl.xaml.cs

    Models/
        ArgusState.cs

Architectural intent:

- Controls contains reusable visual components that are independent of
  Mission Control screens.

- ArgusCoreControl will become ARGUS's reusable visual identity and
  should not contain Elite Dangerous gameplay logic.

- Models contains UI-specific models.

- ArgusState represents the presentation state of the ARGUS core
  (Listening, Online, Speaking, Alert, etc.) and is intentionally
  separate from CommanderState.

No functionality has been implemented yet.

This commit establishes the project structure before visual
implementation begins.

ARGUS_CONTEXT.md

Rebuilt to preserve durable truths while removing stale milestone assumptions.

It now includes:

the refined state/evidence/activity/intent architecture;

the visual identity breakthrough;

the current transition into visual identity implementation;

corrected reconstruction guidance;

existing tests;

overlay status;

documentation responsibilities;

the mandatory handover protocol.

Confirmed implementation state

Journal and reconstruction

Known working:

Elite journal location detection;

safe reading while Elite writes;

journal polling;

Commander state reconstruction;

status tracking;

activity tracking;

current-system tracking;

location tracking;

species reconstruction;

biological sample progress reconstruction;

Mission Control WPF display.

Status transitions

Known working or previously validated:

Touchdown → Landed;

LaunchSRV → SRV;

SRV → OnFoot;

OnFoot → SRV;

DockSRV handling added;

ship/SRV/on-foot reconstruction;

flying/supercruise/landed reconstruction;

on-foot no longer incorrectly restored as Flying.

Pending live validation remains listed below.

Activity lifecycle

Implemented:

_activityResolved;

activity reconstruction independent of the activity value;

BiologicalSampling;

MaterialProspecting;

SellOrganicData terminates Biological Sampling;

FSDJump terminates Biological Sampling;

older events no longer resurrect a terminated activity.

Automated tests

Known regression tests:

Build_UsesNewestRelevantActivityEvent()
Build_DoesNotResumeBiologicalSamplingAfterSellingOrganicData()
Build_DoesNotRestoreFlyingAfterDisembarkingOnSurface()

Overlay

Implemented:

overlay architecture;

click-through behaviour in code.

Pending:

live Elite validation of click-through behaviour.

Progress display

Previously missing from Mission Control.

Now resolved.

Architecture decisions confirmed

CommanderState is authoritative.

CommanderBriefing is a presentation projection.

Journal events are evidence, not activities.

Physical state does not imply activity.

Activity does not automatically imply intent.

Intent must be inferred from sufficient evidence.

Unknown is preferable to guessing.

Reconstruction currently runs newest-to-oldest.

Resolution guards must not be removed without tracing the reconstruction algorithm.

JournalReader remains a low-level component.

Mission Control is development/transparency infrastructure.

The future primary interface is voice plus contextual presentation.

The ARGUS emblem is a reusable identity component, not a disposable splash screen.

Intent comes before personality.

Every visual, motion, sound, or voice decision should pass:

What would ARGUS do?

Current UI breakthrough

ARGUS now has a defined visual identity.

The core concept:

abstract;

non-humanoid;

concentric segmented rings;

glowing centre;

orbiting particles;

calm breathing motion;

restrained sci-fi presence;

no loading spinner;

no generic waveform;

no robot face;

no arcade HUD.

The boot experience represents:

ARGUS is awake.
ARGUS is listening.
ARGUS is waiting for telemetry.

Planned UI state model:

public enum ArgusState
{
    Listening,
    SignalDetected,
    Initializing,
    Online,
    Speaking,
    Alert
}

Planned reusable WPF control:

ArgusCoreControl

Planned boot host:

BootView

Planned transition:

Listening
    ↓
Signal detected
    ↓
Reconstructing commander
    ↓
Mission Control

No hard scene cut.

The emblem should transform naturally into the live UI.

Current Git objective

Before beginning implementation:

verify current branch;

verify working tree;

inspect documentation changes;

commit the documentation milestone separately;

push;

confirm clean status;

create the new feature branch.

Suggested documentation commit message:

docs: establish ARGUS design system and update project handover

Suggested feature branch:

feature/argus-core

Do not create the feature branch until the documentation commit is safely pushed.

Exact next action

From the repository root:

git branch --show-current
git status
git diff

Confirm that the current changes are only the intended documentation updates.

Then:

git add .
git commit -m "docs: establish ARGUS design system and update project handover"
git push
git status

Expected result:

Working tree clean
Documentation milestone pushed

Then create the new branch:

git switch -c feature/argus-core
git branch --show-current
git status

Expected branch:

feature/argus-core

After that, provide the next session with:

ARGUS_CONTEXT.md

SESSION_STATE.md

The first coding task will be to inspect the existing WPF structure and identify the correct location for:

ArgusState
ArgusCoreControl

Do not replace startup behaviour yet.

Do not add animation yet.

Do not add journal integration yet.

First goal:

A static, scalable, vector-based ARGUS emblem that compiles and renders correctly.

Pending live validation

Verify Disembark → OnFoot reconstruction in Elite.

Verify overlay click-through behaviour in Elite.

Verify DockSRV → InShip live behaviour if it has not yet been explicitly recorded as passed.

Do not block the documentation commit on these checks.

They belong to the next appropriate Elite validation session.

Known issues

No confirmed active software defect is currently recorded.

Items requiring verification rather than assumed defects:

immediate startup reconstruction still waits for the first journal trigger;

pending live validation items above;

exact ownership boundary between Argus.Core and Argus.Elite;

dormant Mission Control fields identified during review.

Future improvements

Near-term:

static ArgusCoreControl;

core animation;

BootView;

first telemetry acknowledgement;

smooth transition into Mission Control;

Mission Control V2 visual redesign.

Architecture:

evidence model;

broader activity inference;

Intent Engine;

priority resolver;

decision layer;

confidence and provenance;

clearer live-processing versus reconstruction boundary.

Product:

voice integration;

natural travel commentary;

spoken exobiology progress;

persistence;

Commander history and preferences;

broader domain modules.

Session closing checklist

At the end of the next coding session, update this file with:

branch;

files changed;

completed work;

architecture decisions;

build result;

test result;

visual/manual validation result;

pending issues;

next exact action;

Git status;

push status.

Mandatory commands:

dotnet build Argus.sln
git status
git diff

Then:

git add .
git commit -m "<meaningful message>"
git push
git status

Final expected handover format:

Branch:
Completed:
Architecture:
Known issues:
Next exact step:
Build:
Tests:
Manual/live validation:
Git status:
Push status:

Culture checkpoint

The working rhythm remains:

Evidence → Hypothesis → Smallest Change → Build → GIG → Test

For the visual identity milestone, add one more test:

Does it feel unmistakably like ARGUS?

Do not settle for:

It works.

Stop when the reaction is:

There it is. That's ARGUS.

Mission Control standing by.

end current session of 29/07/2026 17:08pm

results: 


## ARGUS Visual Identity Foundation

A new visual identity milestone has begun.

Completed:

- Created dedicated `Controls` folder.
- Created dedicated `Models` folder.
- Added reusable `ArgusCoreControl`.
- Added presentation-only `ArgusState`.
- Successfully built the solution (GIG) on the new
  `feature/argus-core` branch.

Architectural intent:

`ArgusCoreControl` will become the reusable visual
representation of ARGUS.

It is intentionally independent from:

- CommanderState
- CommanderActivity
- CommanderBriefing
- Elite Dangerous journal events

Mission Control will translate application state into
presentation state.

`ArgusCoreControl` should consume only `ArgusState`
and future presentation properties (speaking, alert,
pulse strength, etc.).

This separation allows the same visual identity to be
reused by:

- BootView
- Mission Control
- Overlay
- Voice activity
- Alerts
- Future UI surfaces

Current implementation status:

Scaffolding complete.

Visual implementation has intentionally not begun.

The first implementation target remains:

Static vector emblem.

Visual validation will be performed on the Home PC.

Operation Bedrock Complete
Completed
Refactored CommanderBriefingService reconstruction lifetime.
Build() now creates a fresh CommanderBriefing and CommanderState on every invocation.
Eliminated shared reconstruction state between successive builds.
CommanderBriefing now initializes all public properties to Unknown, removing dependence on manual initialization.
Added regression tests verifying:
independent CommanderBriefing snapshots
no state leakage between consecutive Build() calls
Resolved nullable reference warnings introduced during the refactor.
Test project successfully executed and all tests passing.

CommanderBriefingService is intentionally reusable.

The journal is the source of truth.

Each Build() reconstructs commander state from scratch and returns a new immutable snapshot for consumers.

No reconstruction state is retained between Build() calls.

Build: PASS
Tests: PASS
Architecture: Bedrock complete

Resume ARGUS visual identity work.

Redesign MainWindow composition before implementing emblem geometry, animations, or visual effects.

Discovered that Argus.Core.Tests was not included in Argus.slnx. Added the test project to the solution so solution-wide test execution now validates the Core automatically.