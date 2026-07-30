ARGUS Architecture

Status: Active architecture referenceLast reviewed: 29 July 2026Current milestone: Operation Continuity complete; Operation Jump next

1. Purpose

ARGUS — Autonomous Reconnaissance Guidance Utility System — is a companion application for Elite Dangerous.

Its current responsibility is to:

locate and read the active Elite journal;

reconstruct the Commander's latest known situation from journal evidence;

preserve confirmed briefing information across Elite journal-session boundaries while ARGUS remains running;

present that briefing through the Mission Control overlay;

provide a stable base for future voice, activity, notification and specialist-module features.

ARGUS should behave like a copilot with evidence-based awareness. It must not invent state, and it must not treat missing information as proof that previously confirmed information is no longer true.

2. Current system overview

Elite Dangerous
Journal.*.log
        │
        ▼
JournalLocator
Find the newest journal file
        │
        ▼
JournalReader
Read a safe snapshot while Elite may still be writing
        │
        ▼
CommanderBriefingService.Build()
Reconstruct state from journal evidence
        │
        ▼
CommanderBriefing
Independent current-journal snapshot
        │
        ▼
MainWindow / Mission Control
Merge with last-known briefing and orchestrate the UI
        │
        ▼
CommanderBriefingControl
Render the Commander briefing

The pipeline is currently polled every two seconds by a WPF DispatcherTimer.

3. Solution structure

argus/
├── src/
│   ├── Argus.Core/
│   │   ├── Journal/
│   │   │   ├── IJournalReader.cs
│   │   │   └── JournalReader.cs
│   │   ├── CommanderBriefing.cs
│   │   ├── CommanderBriefingService.cs
│   │   ├── CommanderState.cs
│   │   ├── CommanderStatus.cs
│   │   ├── Situation.cs
│   │   └── SituationType.cs
│   │
│   ├── Argus.MissionControl/
│   │   ├── Controls/
│   │   │   ├── ArgusCoreControl.xaml
│   │   │   └── CommanderBriefingControl.xaml
│   │   ├── Models/
│   │   │   └── ArgusState.cs
│   │   ├── Services/
│   │   │   └── JournalLocator.cs
│   │   ├── App.xaml
│   │   ├── MainWindow.xaml
│   │   └── MainWindow.xaml.cs
│   │
│   ├── Argus.Elite/
│   ├── Argus.Data/
│   └── Argus.Modules.Exobiology/
│
├── tests/
│   └── Argus.Core.Tests/
│       └── CommanderBriefingServiceTests.cs
│
└── docs/
    ├── ARCHITECTURE.md
    ├── ARGUS_CONTEXT.md
    ├── SESSION_STATE.md
    ├── Roadmap.md
    └── archive/

Active projects

Argus.Core — briefing reconstruction, Commander state models and journal reading abstraction.

Argus.MissionControl — Windows/WPF application, orchestration, overlay behaviour and presentation.

Argus.Core.Tests — automated tests for briefing reconstruction rules.

Reserved or placeholder areas

Argus.Elite — reserved for Elite-specific integration code if and when that boundary becomes necessary.

Argus.Data — reserved for persistence and historical storage.

Argus.Modules.Exobiology — reserved for the dedicated exobiology module; currently contains design/reference material rather than an active compiled project.

Placeholder folders are not active architectural layers until they contain working code and project references.

4. Component responsibilities

4.1 JournalLocator

Location: Argus.MissionControl/Services/JournalLocator.cs

Responsibility

Resolve the default Elite Dangerous journal directory.

Confirm whether that directory exists.

Find the newest Journal.*.log file by last-write time.

Must not

Read journal contents.

Interpret journal events.

Build Commander state.

Update UI controls directly.

JournalLocator currently lives in Mission Control because the default path is host-environment and application-orchestration knowledge.

4.2 IJournalReader and JournalReader

Location: Argus.Core/Journal/

Responsibility

Read journal lines from a supplied path.

Open the file with FileShare.ReadWrite so ARGUS can safely read while Elite continues writing.

Return raw journal lines without interpreting them.

Must not

Decide which journal file to read.

Parse JSON events.

Hold Commander state.

Apply continuity rules.

IJournalReader provides a replaceable boundary for tests or future incremental readers.

4.3 CommanderBriefingService

Location: Argus.Core/CommanderBriefingService.cs

Responsibility

Reconstruct a fresh Commander briefing from the journal lines supplied to Build().

Parse journal JSON defensively.

Traverse events from newest to oldest.

Dispatch recognized events to focused processing methods.

Resolve status, location, system, activity, species and progress from explicit journal evidence.

Return an independent snapshot for every call.

Reconstruction rule

Every call to Build() begins from a clean internal state:

new CommanderBriefing
new CommanderState
activity unresolved

This is deliberate.

CommanderBriefingService does not remember a previous build. It answers only this question:

“What can be established from the journal evidence supplied to this call?”

Must not

Preserve state between calls.

Read files directly.

Locate journals.

Know about WPF controls.

Apply overlay behaviour.

Persist data to disk.

This stateless build contract is a Bedrock architecture decision and should remain protected by tests.

4.4 CommanderState

Location: Argus.Core/CommanderState.cs

Responsibility

Represent typed internal Commander state during reconstruction.

Hold values such as status, current system and activity.

Record when typed state was most recently updated.

CommanderState is an internal reconstruction model. It is not the UI model and is not currently a long-lived application session.

4.5 CommanderBriefing

Location: Argus.Core/CommanderBriefing.cs

Responsibility

Carry the display-ready Commander briefing between Core and Mission Control.

Provide a single snapshot containing:

typed State;

Status;

Location;

System;

Activity;

Species;

Progress.

Unknown value

CommanderBriefing.Unknown is the canonical unresolved display value.

An Unknown field means:

“The supplied evidence did not establish this value.”

It does not automatically mean:

“A previously known value is now false.”

That distinction is the foundation of Operation Continuity.

4.6 MainWindow / Mission Control

Location: Argus.MissionControl/MainWindow.xaml.cs

Responsibility

Mission Control is the application orchestrator. It currently:

starts and stops the two-second journal polling timer;

asks JournalLocator for the newest journal;

asks JournalReader for raw lines;

asks CommanderBriefingService for a fresh reconstruction;

merges that reconstruction with the last-known in-memory briefing;

sends the merged briefing to the presentation control;

owns the global overlay hotkey;

applies Windows click-through styles;

manages basic application status messages.

Must not

Parse individual Elite journal events.

Duplicate event semantics already owned by CommanderBriefingService.

Contain detailed briefing presentation layout.

Become permanent storage for historical Commander information.

Mission Control may coordinate services, but domain interpretation belongs outside the UI layer.

4.7 CommanderBriefingControl

Location: Argus.MissionControl/Controls/CommanderBriefingControl.*

Responsibility

Render a supplied CommanderBriefing.

Expose the briefing through a WPF dependency property.

Keep briefing layout and visual hierarchy separate from window orchestration.

Must not

Read journals.

Reconstruct state.

Merge continuity.

Own application timers.

The control should remain presentation-focused.

4.8 ArgusCoreControl

Location: Argus.MissionControl/Controls/ArgusCoreControl.*

Responsibility

Render the central ARGUS visual identity/core element.

It is a visual component and should not acquire journal or Commander-state responsibilities.

5. Runtime data flow

On application startup:

MainWindow constructed
        │
        ├── Configure two-second DispatcherTimer
        ├── Run an immediate journal check
        └── Start timer

On every journal check:

1. Confirm journal directory exists
2. Find newest Journal.*.log
3. Read all available lines using shared read access
4. Build a fresh briefing from that journal
5. Merge fresh briefing with the previous in-memory briefing
6. Save merged briefing as the new last-known briefing
7. Assign merged briefing to CommanderBriefingControl

In code terms:

JournalLocator.FindNewestJournal()
        ↓
JournalReader.ReadAllLines(path)
        ↓
CommanderBriefingService.Build(lines)
        ↓
MainWindow.MergeBriefings(previous, current)
        ↓
CommanderBriefingPanel.Briefing = merged

6. Operation Continuity

Operation Continuity preserves confirmed briefing fields when Elite creates a new journal that does not yet contain enough evidence to reconstruct them.

Continuity rule

For each briefing field:

If current value is known:
    use current value

If current value is Unknown:
    retain previous known value

Typed state follows the same principle:

If current State is not CommanderStatus.Unknown:
    use current State

Otherwise:
    retain previous State

Architectural placement

Continuity is implemented in Mission Control, not in CommanderBriefingService.

This preserves two separate responsibilities:

CommanderBriefingService
“What does this journal establish?”

Mission Control
“What should ARGUS continue to remember during this running session?”

Scope

Current continuity survives:

polling cycles;

changes to the newest Elite journal file;

Elite journal-session boundaries;

incomplete startup journals;

Current continuity does not survive:

closing ARGUS;

restarting ARGUS;

machine restarts.

True persistence belongs in a future data/persistence layer, most likely under Argus.Data.

7. Evidence and state rules

ARGUS follows these rules when interpreting state.

7.1 Explicit evidence wins

A recognized newer journal event may replace an older value.

Examples:

Disembark        → On foot
LaunchSRV        → SRV
Touchdown        → Landed
Liftoff          → Flying
SupercruiseEntry → In supercruise

7.2 Missing evidence is not contradictory evidence

A new journal containing no organic scan does not prove that previously known exobiology context should be erased.

7.3 Newest relevant event wins

The briefing service scans from newest to oldest so the latest relevant evidence resolves each field first.

7.4 Builds must remain independent

One call to Build() must not leak internal state into the next call.

7.5 Invalid lines must not stop reconstruction

Malformed JSON lines are skipped. A single incomplete or invalid line must not prevent the remaining journal from being processed.

7.6 ARGUS must not invent state

Where no evidence exists and no previous in-memory value is available, the result remains Unknown.

8. Status and activity model

Status

Commander status is represented internally by CommanderStatus and formatted for the briefing.

Current status handling includes states such as:

Unknown

Docked

Flying

Supercruise

Landed

On foot

SRV

The enum remains the typed source of truth; display strings are presentation values.

Activity

Commander activity is represented internally by CommanderActivity.

Current implemented activities include:

Unknown

Biological sampling

Material prospecting

The next planned activity is:

Jumping

Activity expansion should occur one explicit journal transition at a time, with tests and live validation for each addition.

9. Overlay and Windows integration

Mission Control is a borderless, topmost WPF window.

Current native Windows integration includes:

global hotkey registration for Ctrl + Shift + O;

a window-message hook for WM_HOTKEY;

toggling WS_EX_TRANSPARENT and WS_EX_NOACTIVATE;

refreshing extended window styles with SetWindowPos.

This code is platform-specific and belongs in the Windows host layer, not in Argus.Core.

The click-through toggle remains a known usability area requiring further live validation and possible correction.

10. Dependency direction

Current project dependency direction:

Argus.MissionControl
        │
        └── references Argus.Core

Argus.Core
        └── references no ARGUS project

Argus.Core.Tests
        └── references Argus.Core

Dependency rule

Dependencies should point inward toward domain/state logic:

UI / platform host → Core
Tests              → Core

Argus.Core must never reference:

WPF;

Argus.MissionControl;

Windows UI handles or native overlay APIs;

concrete UI controls.

Elite-specific boundary clarification

The current Core project interprets Elite journal event names and fields inside CommanderBriefingService. That is the present, working architecture.

The reserved Argus.Elite area may later become the integration boundary if Elite-specific parsing grows enough to justify extraction. Such a move should be driven by real complexity, not by folder names or premature abstraction.

Until then:

do not duplicate journal interpretation across projects;

keep one authoritative event-processing path;

preserve the current readable flow.

11. Testing strategy

Automated tests currently protect high-value reconstruction behaviour in Argus.Core.Tests.

Existing coverage includes:

newest relevant activity is used;

disembarking on a surface is not incorrectly overwritten by older flying evidence;

selling organic data prevents old biological-sampling activity from resuming;

every build returns an independent briefing object;

state does not leak between Build() calls.

Required test pattern for new journal behaviour

Every new event or activity should include tests for:

the direct event result;

interaction with older contradictory events;

interaction with newer overriding events;

absence of state leakage across builds;

expected Unknown behaviour when evidence is insufficient.

Continuity behaviour should eventually receive focused Mission Control-level tests after orchestration is moved behind a testable service or model. It should not be extracted solely to satisfy testing aesthetics; extraction should coincide with meaningful growth.

12. Extension rules

Adding a new status or activity

Preferred sequence:

1. Add or confirm the typed enum value
2. Add formatting for the display value
3. Add a focused Process<Event>() method
4. Register the event in DispatchEvent()
5. Add automated tests
6. Build
7. Live validate in Elite Dangerous
8. Update SESSION_STATE.md and Roadmap.md

Adding a new UI presentation

Keep state interpretation out of XAML code-behind.

Prefer reusable controls for coherent UI sections.

Bind or assign models rather than copying field logic into the view.

Preserve the current rapid-scanning visual hierarchy.

Adding persistence

Persistence must not be hidden inside CommanderBriefingService.

A future persistence flow should resemble:

Fresh reconstructed briefing
        ↓
Continuity/session coordinator
        ↓
Persistence abstraction
        ↓
Argus.Data implementation

Disk state must be versioned, recoverable and distinguishable from fresh journal evidence.

Adding voice

Voice output should consume meaningful state transitions rather than poll raw UI text.

Preferred future direction:

Previous effective state
        +
Current effective state
        ↓
Meaningful transition/event
        ↓
Speech policy
        ↓
Text-to-speech output

This prevents ARGUS from repeating the same line every polling cycle.

13. Current architectural strengths

The current codebase has several important strengths:

one readable journal-to-briefing pipeline;

clear separation between reconstruction and presentation;

stateless briefing builds;

small state and briefing models;

safe journal reads while Elite is writing;

reusable briefing presentation control;

continuity placed outside the reconstruction service;

tests around high-value regressions;

no unnecessary dependency-injection framework or excessive interface hierarchy;

a clean build and a stable rollback point before activity expansion.

These strengths should be preserved.

14. Known pressure points

These are not current blockers, but they should be watched as ARGUS grows.

14.1 CommanderBriefingService growth

The service is currently understandable, but every new Elite activity adds dispatch and processing logic. Consider splitting event interpretation only when the file becomes materially difficult to navigate or test.

Do not pre-emptively create one class per event.

14.2 Full journal reread every two seconds

The current approach is simple and acceptable at this stage. A future incremental reader may track file position and process only appended lines when performance or event-driven voice output makes that worthwhile.

14.3 Mission Control responsibilities

MainWindow currently owns:

polling;

orchestration;

continuity;

hotkeys;

native window styles;

UI messages.

This is acceptable at the current size. Extract responsibilities when one of these areas begins growing independently, especially continuity/persistence or overlay control.

14.4 String display values

Several briefing fields are display strings. This keeps the UI simple, but future localization, richer semantics or voice phrasing may justify typed values plus dedicated formatters.

Do not replace strings merely for theoretical purity.

14.5 Explicit clearing semantics

The current continuity rule retains previous values whenever the new value is Unknown. Future events may need to distinguish:

Unknown because evidence is absent

from:

Explicitly cleared because the activity ended

When that distinction becomes necessary, introduce an explicit result/state semantic rather than overloading Unknown.

15. Things not to do

To protect the project's current clarity:

Do not introduce abstractions without an actual second implementation or clear testing need.

Do not create a separate service for every tiny method.

Do not parse Elite journal events inside the UI.

Do not make CommanderBriefingService stateful across builds.

Do not persist session continuity by silently serializing UI objects.

Do not optimize journal polling before measurement or feature need justifies it.

Do not move code into placeholder projects merely to make the folder structure look complete.

Do not allow documentation to describe planned architecture as though it already exists.

Readable, working code is preferred over speculative enterprise architecture.

16. Current health assessment

Architecture:       GREEN
Build status:       GREEN
Live continuity:    VALIDATED
Automated tests:    PRESENT, EXPAND GRADUALLY
Immediate blocker:  NONE
Next feature:       OPERATION JUMP

ARGUS is ready to continue feature development without a broad refactor.

17. Next architectural milestone — Operation Jump

Operation Jump will add explicit recognition of the start of an interstellar jump.

Expected transition:

StartJump
    ↓
Activity = Jumping

On arrival:

FSDJump
    ↓
Status = Flying
System = newly arrived system
Activity = Unknown or a later-defined travel state

Operation Jump will validate that:

a new journal event can replace a retained activity;

continuity yields to explicit newer evidence;

the UI updates immediately;

the existing architecture supports incremental activity expansion without structural changes.

18. Architectural decisions on record

Decision A — Reconstruction is stateless

CommanderBriefingService.Build() starts from a clean state on every call.

Reason: deterministic, independent snapshots and no hidden cross-call state.

Decision B — Continuity belongs to orchestration

Mission Control merges a new reconstruction with the previous effective briefing.

Reason: journal reconstruction and running-session memory are different responsibilities.

Decision C — Unknown does not erase known state by itself

A lack of evidence in a new journal does not invalidate confirmed information.

Reason: Elite journal-session boundaries are not Commander-state transitions.

Decision D — Functionality before further visual polish

The first Commander Briefing visual refresh is sufficient for the current phase.

Reason: engineering priority returns to event coverage, Commander intelligence and reliable behaviour.

Decision E — Refactor only under demonstrated pressure

The current pipeline remains intentionally direct.

Reason: preserving traceability and avoiding speculative complexity is more valuable than maximizing abstraction count.

19. Canonical mental model

When changing ARGUS, use this model:

The journal provides evidence.

Core reconstructs what that evidence establishes.

Mission Control decides what the running ARGUS session retains.

The UI displays the resulting effective briefing.

Future voice systems react to meaningful changes in that effective briefing.

That is the current architectural center of gravity for ARGUS.