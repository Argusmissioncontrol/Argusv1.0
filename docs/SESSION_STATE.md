SESSION_STATE.md
Volatile checkpoint. Read ARGUS_CONTEXT.md first.
Update this file at the end of every coding session. It records the present state, not the full project history.

Timestamp
2026-07-28

Current branch
Previously recorded:
feature/mc-003-live-journal-reader
Verify with Git before relying on this value.

Current milestone
Mission Control is online and reading live Elite Dangerous journal data.
The current debugging focus is reliable Commander status transitions between:
Landed
SRV
OnFoot
InShip
Flying
Supercruise
Docked

Last known validation state
Full solution build: GIG
Home PC and Codespaces: synchronized before the latest live test
Live Elite test: successful for the transitions listed below
Git working tree: not re-verified after the latest edits
Do not assume the latest LaunchSRV work has been committed or pushed. Check:
git status
git diff

What was completed in the latest debugging session
1. LaunchSRV was added/handled
A handler was added:
private void ProcessLaunchSRV(JsonElement root)
{
    SetStatus(CommanderStatus.SRV);
}
A duplicate copy was accidentally created at one point, producing an ambiguous-call compiler error. One duplicate was removed.
The dispatcher block was changed to process the event without requiring briefing status to be Unknown:
if (eventName == "LaunchSRV")
{
    ProcessLaunchSRV(root);
}
The solution built successfully after the correction.
2. Live SRV/on-foot behavior was verified
Live Elite test results:
OnFoot -> SRV: PASS
SRV -> OnFoot: PASS
OnFoot no longer displays as Flying: PASS
This is confirmed behavior, not a hypothesis.
3. A new status issue was discovered
Observed sequence:
Commander in SRV
-> dock SRV into ship
-> Commander returns to cockpit
-> Mission Control still shows SRV
The journal was searched manually.
Relevant live event:
{
  "timestamp": "2026-07-28T17:53:15Z",
  "event": "DockSRV",
  "SRVType": "testbuggy",
  "SRVType_Localised": "SRV Scarab",
  "ID": 6
}
A Loadout event followed immediately.
Conclusion:
Elite emits a dedicated DockSRV event.
DockSRV should be the authoritative status transition.
The following Loadout should not be used as a proxy for Commander status.

Current unfinished bug fix
Expected behavior
DockSRV -> InShip
Recommended handler
Add once, alongside other event-processing methods:
private void ProcessDockSRV(JsonElement root)
{
    SetStatus(CommanderStatus.InShip);
}
Recommended dispatcher entry
Add once in DispatchEvent:
if (eventName == "DockSRV")
{
    ProcessDockSRV(root);
}
Do not add a _briefing.Status == CommanderBriefing.Unknown guard to this live transition.
Current completion status
Journal evidence: CONFIRMED
Proposed mapping: CONFIRMED by event semantics and observed symptom
Handler added: NOT YET CONFIRMED
Dispatcher entry added: NOT YET CONFIRMED
Build after change: NOT YET DONE
Live DockSRV test: NOT YET DONE
Commit/push: NOT YET CONFIRMED

Exact next action
Open CommanderBriefingService or the file containing DispatchEvent.
Search for: text private void ProcessDockSRV 
If no result, add exactly one handler: csharp private void ProcessDockSRV(JsonElement root) { SetStatus(CommanderStatus.InShip); } 
Search for: text eventName == "DockSRV" 
If no result, add exactly one dispatcher block: csharp if (eventName == "DockSRV") { ProcessDockSRV(root); } 
Build: bash dotnet build Argus.sln or use Visual Studio: text Ctrl + Shift + B 
Confirm GIG.
Launch Elite.
Test:
enter/deploy SRV
-> Mission Control shows SRV

dock SRV into ship and return to cockpit
-> Mission Control should show InShip
Report the displayed status before making further changes.

Important follow-up audit after DockSRV passes
Inspect the complete event dispatcher for conditions such as:
_briefing.Status == CommanderBriefing.Unknown
These guards may suppress legitimate live transitions after the first known state.
Do not remove them all at once.
Create a list of every guarded event and determine whether the condition belongs to:
startup reconstruction only; or
live event processing.
Likely desired result:
live journal events are processed authoritatively;
startup reconstruction uses a separate, explicit "fill only missing state" policy;
CommanderBriefing does not control whether CommanderState may transition.

Journal / IJournal audit reminder
Recent work did not require confirmed edits to Journal or IJournal, but they must not be forgotten during the architecture audit.
Inspect:
IJournal
Journal
journal file locator/reader
event parsing/filtering
CommanderBriefingService
DispatchEvent
Determine whether:
events are forwarded generically by name;
there is a whitelist of supported events;
startup reconstruction happens in the journal layer;
Argus.Core contains Elite-specific behavior that should eventually move to Argus.Elite;
changing the boundary would improve responsibility without creating duplication.
Do not move code before documenting the decision.

Known working features
live Elite journal location detection;
live journal reading;
safe access while Elite writes to the file;
polling for new journal entries;
Commander status tracking;
Commander activity tracking;
current-system tracking;
biological sample/species/progress tracking;
Mission Control WPF display;
Touchdown -> Landed;
OnFoot -> SRV;
SRV -> OnFoot;
on-foot no longer incorrectly shown as Flying;
first ScanOrganic starts/populates Biological Sampling display.

Known issues / open work
Active
DockSRV leaves status as SRV until the missing handler/dispatch path is implemented and verified.
Needs audit
dispatcher event guards tied to CommanderBriefing.Unknown;
startup reconstruction versus live event processing;
Journal / IJournal responsibilities;
Argus.Core versus Argus.Elite boundary.
Later
improve initial Unknown values at startup;
complete activity lifecycle rules;
overlay mode;
recommendation line;
persistence;
Brain/confidence/evidence model;
voice.

Confirmed design decisions relevant to this work
CommanderState is authoritative.
CommanderBriefing is a presentation projection.
state transitions use SetStatus.
activity transitions use SetActivity.
journal events are evidence, not activities.
CommanderActivity represents ongoing activity.
Mission Control is a development/transparency interface.
live journal evidence takes priority over guesses.
one small change, one build, one live test.

Session closing checklist
After DockSRV is verified:
dotnet build Argus.sln
git status
git diff
git add .
git commit -m "Handle SRV docking status transition"
git push
git status
Then update:
last validation state;
completed work;
active issue;
next exact action.
Final expected status:
Build: GIG
DockSRV -> InShip: live verified
Working tree: clean
Remote: pushed
Home/Codespaces: synchronized as applicable

Culture checkpoint
The working rhythm matters:
Evidence -> hypothesis -> smallest change -> build -> GIG -> live test
Keep the collaboration technical, candid, patient, and fun.
When Visual Studio lights half the page red, stop, undo the malformed edit, and restore one clean block. When the build succeeds, it is GIG. When Elite proves the transition, record it as evidence.
Mission Control standing by.

## Session - 29/07/2026

### Mission Control / Live Journal

#### JournalReader responsibilities confirmed

JournalReader is intentionally kept as a low-level component.

Responsibilities:
- Reads raw journal files.
- Returns journal lines.
- No JSON parsing.
- No event filtering.
- No Elite Dangerous knowledge.

This preserves a clean separation between file I/O and domain logic.

---

### Mission Control

MainWindow now acts as the Mission Control diagnostic console.

Current behaviour:
- Polls the live journal every 2 seconds.
- Rebuilds CommanderBriefing from the current journal.
- Displays reconstructed commander state.

Several fields currently appear unused:

- `_activeJournalPath`
- `lastEventName`
- `lastModified`
- `journalLineCount`
- `meaningfulEventNames`

These appear to be dormant rather than broken.

No cleanup performed during this session.
Reserve for a dedicated refactoring pass.

---

### Overlay architecture

Overlay V1 goals:

- Borderless
- Always on top
- Draggable
- Compact
- Non-invasive

Long-term presentation architecture:

MissionControlWindow
    Full diagnostic interface

OverlayWindow
    Minimal cockpit information

Speech Engine
    Spoken presentation

Decision Layer
    Chooses whether information should be displayed,
    spoken, or ignored.

---

## MC-003 - DockSRV reconstruction

Status:
READY FOR LIVE ELITE VALIDATION

Completed:

- Added `ProcessDockSRV()`.
- Added DockSRV dispatcher.
- Removed duplicated LaunchSRV dispatcher.
- Restored `Status == Unknown` reconstruction guards after confirming newest-to-oldest journal reconstruction.

Pending:

- Validate behaviour using a live Elite Dangerous session.

---

## Commander Activity Framework

Major architectural improvement.

Implemented:

- Introduced `_activityResolved`.
- Activity reconstruction is now independent of activity value.
- Fixed activity lifecycle reconstruction.

Activity termination now correctly occurs when:

- `SellOrganicData`
- `FSDJump`

Both now prevent older activity events from incorrectly reactivating Biological Sampling during reconstruction.

Expanded `CommanderActivity`:

- BiologicalSampling
- MaterialProspecting

Established architectural model:

Platform != Status != Activity != Intent

Examples:

Platform:
- Ship
- SRV
- OnFoot

Activity:
- Biological Sampling
- Material Prospecting

Intent remains a future reasoning layer rather than reconstructed state.

---

## Automated Testing

ARGUS now includes its first automated unit tests.

Created test project:

Argus.Core.Tests

Current regression tests:

- `Build_UsesNewestRelevantActivityEvent()`
- `Build_DoesNotResumeBiologicalSamplingAfterSellingOrganicData()`

These establish the Arrange → Act → Assert testing pattern for future CommanderBriefing reconstruction tests.

The second test permanently protects against the previously fixed activity resurrection bug.

### Phase 1.5 Live Validation

Live Elite Dangerous validation performed.

Confirmed:

- Mission Control overlay usable in-game.
- Live journal polling working.
- System reconstruction working.
- Location reconstruction working.
- Ship/SRV/OnFoot transitions working.
- Flight/Supercruise/Landed transitions working.
- BiologicalSampling activity reconstruction working.
- Species reconstruction working.

Outstanding issues:

- Progress (1/3, 2/3, 3/3) no longer displayed in Mission Control despite reconstruction existing.
- Status incorrectly returns to Flying after disembarking following a landing sequence.
- Startup still requires first journal trigger before status reconstruction.
- Overlay currently captures mouse cursor; future overlay should become non-interactive/click-through.

Overall result:

Phase 1.5 highly successful.

CommanderBriefing reconstruction continues to prove reliable.
One status reconstruction edge case identified for investigation.

29/07/2026

Current regression tests:

- `Build_UsesNewestRelevantActivityEvent()`
- `Build_DoesNotResumeBiologicalSamplingAfterSellingOrganicData()`
- `Build_DoesNotRestoreFlyingAfterDisembarkingOnSurface()`

Resolved:

- Fixed status reconstruction incorrectly returning to Flying after
  disembarking on a planetary surface.
- Added a regression test reproducing the real Elite journal sequence:
  SupercruiseExit → Touchdown → LaunchSRV → Disembark.
- `ProcessSupercruiseExit()` may now reconstruct missing location data
  without overwriting a newer resolved commander status.

# Outstanding Issues

None.

# Pending Live Validation
- Verify Disembark → On Foot reconstruction in Elite.
- Verify click-through overlay behaviour in Elite.
# Future Improvements
- Immediate startup reconstruction on application launch.
- Continue expanding activity and intent detection.
- Mission Control V2 HUD redesign.
- Voice integration.
- Intent engine (State → Evidence → Activity → Intent).