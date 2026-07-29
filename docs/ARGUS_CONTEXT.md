If this document and the code disagree, trust the code.
If the code and the live Elite Journal disagree, trust the Journal.
Update this document after the truth has been established.

ARGUS_CONTEXT.md
Canonical project handover — read this file completely before proposing architecture or code changes.
You are continuing an established engineering project. You are not starting a new one. Preserve what has already been proved, distinguish facts from hypotheses, and ask for code or journal evidence when the repository state is not visible.

0. Instructions to the next ChatGPT session
Read this entire document before suggesting code.
Then read SESSION_STATE.md, which contains the latest volatile checkpoint and exact next action.
Do not reconstruct the project from generic software assumptions.
Do not invent Elite Dangerous journal behavior. The live journal is the primary evidence source.
Do not assume a proposed architecture has already been implemented.
Distinguish carefully between:
confirmed live behavior;
confirmed repository code;
architectural decisions;
intended future design;
hypotheses still awaiting verification.
When code is not present in the conversation, ask the Commander to show the relevant file or method before prescribing broad edits.
Prefer one small, reversible change at a time.
Build after each meaningful change.
A successful build is GIG.
The collaboration is intentionally practical, curious, and fun. The Commander and assistant have developed a cockpit-like rhythm: inspect evidence, form one hypothesis, make a small change, build, test in Elite, and celebrate the GIG. Preserve that tone without allowing enthusiasm to outrun evidence.

1. North Star
ARGUS is intended to become a persistent, context-aware AI companion for Elite Dangerous.
It should understand what the Commander is doing, maintain useful memory, consult specialist knowledge, reason about what matters, decide whether to communicate, explain itself when appropriate, and eventually interact primarily through natural voice.
The desired experience is not a dashboard, checklist, or notification spammer. It should feel like a trusted crewmate.
ARGUS should eventually be capable of:
understanding the Commander's current physical, operational, and gameplay context;
maintaining a persistent model of the Commander and current game world;
remembering discoveries, preferences, habits, prior observations, and useful outcomes;
consulting domain experts such as Exobiology, Navigation, Trading, Mining, and Combat;
forming conclusions with explicit confidence and traceable evidence;
identifying recommendations, warnings, opportunities, and predictions;
deciding when to speak and when silence is more useful;
explaining why a recommendation was made;
learning the Commander's habits without dictating a playstyle;
communicating primarily through voice;
supporting Mission Control and an in-game overlay without depending on either.
The objective is not to tell the player how to play.
ARGUS serves the Commander, not the playstyle.

2. Product identity
2.1 The journal is an input, not the product
Elite Dangerous journal files provide authoritative observations of game events. ARGUS consumes those events, but raw event parsing is only the sensory layer.
A journal event says what happened.
ARGUS should eventually infer what that means in context and what the Commander is likely trying to accomplish.
Example:
Touchdown
Disembark
ScanOrganic
ScanOrganic
ScanOrganic
Embark (SRV:true)
LaunchSRV
The journal reports events.
A mature ARGUS may conclude:
The Commander completed sampling this biological colony and is relocating to search for the next viable colony.
That conclusion belongs to state interpretation and reasoning, not raw journal access.
2.2 Mission Control is not ARGUS
Mission Control is currently:
the development interface;
the live validation surface;
the transparency/debugging view showing what ARGUS believes.
Mission Control is not intended to be the final primary experience.
The mature product is expected to communicate mainly through voice and contextual interaction. Mission Control may remain valuable as optional instrumentation, debugging, history, and transparency.
Do not couple the reasoning engine to WPF controls or presentation-specific strings.
2.3 The overlay is a high-priority quality-of-life direction
A future Mission Control overlay should reduce or eliminate Alt-Tab use while playing Elite.
Desired direction:
detect or align with the Elite window;
borderless overlay;
remain above Elite rather than globally above every application;
later support transparency and click-through behavior;
no injection into the game process.
Overlay work should consume shared state. It must not become an alternative state engine.

3. Conceptual architecture
3.1 Intended information flow
Elite Dangerous Journal
        |
        v
Journal access / reader
        |
        v
Elite event interpretation
        |
        v
CommanderState
        |
        +------------------------------+
        |                              |
        v                              v
CommanderBriefing                Domain Modules
(presentation projection)        (specialist knowledge)
        |                              |
        v                              v
Mission Control              ARGUS Brain / Reasoning
                                       |
                          +------------+-------------+
                          |            |             |
                          v            v             v
                        Voice       Overlay     Mission Control
A shorter mental model used during development is:
Journal
  -> CommanderState
  -> Knowledge
  -> Reasoning
  -> Voice / Overlay / UI
3.2 Layer responsibilities
Journal access / reader
Responsible for:
locating Elite journal files;
safely reading files while Elite is writing to them;
polling or following new entries;
parsing enough JSON to identify and expose journal events;
supporting startup reconstruction where appropriate.
It should not decide what advice to give.
Elite event interpretation
Responsible for converting Elite-specific events and fields into meaningful state transitions.
Examples:
Touchdown -> landed state;
LaunchSRV -> SRV state;
Disembark -> on-foot state;
ScanOrganic -> biological sampling state/progress.
This layer is Elite-specific.
CommanderState
The single authoritative model of known facts about the Commander and current game situation.
It should store facts, not presentation wording and not speculative advice.
Examples:
physical/operational status;
current activity;
current system/body;
current biological sample/progress;
later ship, location, cargo, route, and persistent Commander context.
CommanderBriefing
A projection suitable for presentation.
It may format CommanderState into human-readable values for Mission Control.
It is not the source of truth and should not be used as the gatekeeper for whether a real state transition may occur.
Domain modules
Specialist knowledge providers.
Examples:
Argus.Modules.Exobiology;
future Navigation, Trading, Mining, Combat modules.
A domain module should own specialist facts, rules, observations, and evaluations. It should not become the global orchestrator.
ARGUS Brain
The reasoning/orchestration layer.
It should consume Commander state, relevant history, domain expertise, Commander preferences, confidence information, and known game mechanics.
Its central question is broader than the original wording "What should I recommend right now?" A more complete formulation is:
What, if anything, matters to the Commander right now, and should ARGUS communicate it?
Expected outputs may include:
recommendation;
warning;
opportunity;
prediction;
explanation;
deliberate silence.
The Brain does not read raw journal files and does not directly manipulate UI controls.
Presentation channels
Mission Control, voice, and overlay present state or conclusions.
They should not independently reinterpret journal behavior.

4. Repository structure currently known
Known solution projects:
Argus.Core
Argus.Data
Argus.Elite
Argus.MissionControl
Argus.Modules.Exobiology
4.1 Argus.Core
Known/current responsibilities have included:
Commander state;
Commander briefing;
shared models;
core services;
currently some journal-related implementation.
Important unresolved boundary:
A prior architecture note states that Elite-specific code must not live in Argus.Core. However, the current session handover reports that journal implementation presently exists there while Argus.Elite also exists.
Do not silently treat either statement as the final implemented truth.
The intended direction is likely:
generic state/contracts in Argus.Core;
Elite-specific journal location, event names, and event parsing in Argus.Elite.
That direction must be confirmed by inspecting the actual repository, project references, Journal, IJournal, and related services before moving code.
4.2 Argus.Data
Reserved for persistence and storage.
SQLite has been discussed but is not yet confirmed as implemented.
Likely future responsibilities:
Commander history;
observations;
preferences;
discoveries;
evidence and provenance;
learned spacing/history statistics;
cached domain data.
Avoid introducing persistence abstractions before a concrete need is present.
4.3 Argus.Elite
Intended home for Elite Dangerous-specific integration.
Its exact current responsibility remains to be audited.
Do not duplicate journal parsing merely because the project exists. Inspect what is already implemented and decide the dependency boundary first.
4.4 Argus.MissionControl
WPF application for live state display, validation, and transparency.
Current visible values have included:
Status;
Location;
System;
Activity;
Species;
Progress.
Mission Control should render shared state or briefing output. It must not become the authoritative source of game state.
4.5 Argus.Modules.Exobiology
Domain module for exobiology knowledge.
Planned responsibilities include:
species knowledge;
biological colony/spacing observations;
planet surveys;
Commander discoveries;
Commander observations;
community knowledge;
evidence quality;
exobiology evaluations and recommendations.
Commander-specific knowledge and community knowledge should remain distinguishable.

5. Dependency principles
The desired dependency direction is not yet fully confirmed, but the following principles are established:
avoid circular references;
UI depends on state/contracts, not vice versa;
the Brain consumes state and domain expertise;
domain modules depend on generic contracts/state as needed;
Elite integration may depend on Core contracts;
Core must not depend on WPF;
raw journal parsing must not depend on Mission Control;
presentation must not mutate state directly;
state transitions should go through centralized helpers/services.
A plausible target is:
Argus.MissionControl --------> Argus.Core
Argus.Elite -----------------> Argus.Core
Argus.Modules.Exobiology ----> Argus.Core
Argus.Brain -----------------> Argus.Core
Argus.Brain -----------------> domain contracts/modules
This is a candidate direction, not permission to reorganize the solution without inspection.

6. State model
6.1 Commander status
Known status values:
Unknown
Docked
InShip
Flying
Supercruise
Landed
SRV
OnFoot
CommanderStatus represents the Commander's current physical or operational state.
It should not represent the last event seen.
State mutations should be centralized through a helper such as:
SetStatus(CommanderStatus status)
The helper should update authoritative state and then refresh the briefing projection. Avoid direct mutations scattered throughout event handlers.
6.2 Commander activity
Established decision:
CommanderActivity represents the Commander's current ongoing activity, not the most recent journal event.
Known activity values after refactoring:
Unknown
BiologicalSampling
OrganicDataSold was removed because selling data is a transient event, not a persistent activity.
Known lifecycle decisions:
ScanOrganic can begin or continue BiologicalSampling;
SellOrganicData ends/clears BiologicalSampling;
FSDJump clears the activity;
future activities such as Mining, Trading, and Combat should have explicit start/continue/end semantics.
State mutations should be centralized through a helper such as:
SetActivity(CommanderActivity activity)
6.3 State versus briefing
CommanderState is authoritative.
CommanderBriefing is a formatted projection.
This distinction is critical because an earlier dispatcher pattern used:
_briefing.Status == CommanderBriefing.Unknown
as a condition for processing journal events. That is architecturally dangerous: presentation state should not prevent real journal transitions.
Any remaining dispatcher guards of this kind require an evidence-driven audit.

7. Known journal-event semantics and live evidence
The following mappings are supported by supplied journal evidence and/or live testing.
7.1 Ship/SRV/on-foot transitions
Embark
Observed forms:
{ "event": "Embark", "SRV": true }
Meaning:
The Commander entered the SRV.
Status -> SRV
{ "event": "Embark", "SRV": false }
Meaning:
The Commander entered the ship.
Status -> InShip
Disembark
Observed:
{ "event": "Disembark", "SRV": true }
Meaning:
The Commander exited the SRV onto the surface.
Status -> OnFoot
The current ProcessDisembark implementation was observed as:
private void ProcessDisembark(JsonElement root)
{
    SetStatus(CommanderStatus.OnFoot);
}
That handler itself was correct.
LaunchSRV
A dedicated LaunchSRV event exists and must be handled explicitly.
Expected mapping:
LaunchSRV -> SRV
Handler introduced during the latest debugging work:
private void ProcessLaunchSRV(JsonElement root)
{
    SetStatus(CommanderStatus.SRV);
}
The dispatcher entry was changed so LaunchSRV is not blocked by a condition requiring the current briefing status to be Unknown.
Expected form:
if (eventName == "LaunchSRV")
{
    ProcessLaunchSRV(root);
}
Live result after this work:
OnFoot -> SRV: verified
SRV -> OnFoot: verified
OnFoot no longer displays as Flying: verified
DockSRV
Live journal evidence supplied:
{
  "timestamp": "2026-07-28T17:53:15Z",
  "event": "DockSRV",
  "SRVType": "testbuggy",
  "SRVType_Localised": "SRV Scarab",
  "ID": 6
}
A Loadout event followed immediately, but DockSRV is the semantically precise transition and should be authoritative for status.
Expected mapping:
DockSRV -> InShip
Recommended handler:
private void ProcessDockSRV(JsonElement root)
{
    SetStatus(CommanderStatus.InShip);
}
Recommended dispatcher entry:
if (eventName == "DockSRV")
{
    ProcessDockSRV(root);
}
This is the current unfinished bug fix. It has not yet been confirmed as added, built, or tested.
Do not use Loadout as a status transition merely because it follows DockSRV. Loadout represents ship/loadout data and may occur in other contexts.
7.2 Other confirmed/known state events
Known handlers or transitions discussed:
Touchdown        -> Landed
Liftoff          -> Flying
Undocked         -> Flying
FSDJump          -> Supercruise or travel-related state as currently implemented
SupercruiseExit  -> Flying
Docked           -> Docked
Exact repository behavior should be checked before changing any of these.
7.3 Biological sampling
Live test confirmed that the first ScanOrganic event immediately populated:
Activity -> Biological Sampling
Species  -> populated
Progress -> populated
This validates the journal-to-state-to-Mission-Control pipeline for exobiology sampling.

8. Current dispatcher concern
The dispatcher was shown using multiple independent if statements rather than a switch.
A recurring pattern was observed:
if (eventName == "Embark" &&
    _briefing.Status == CommanderBriefing.Unknown)
{
    ProcessEmbark(root);
}
Equivalent Unknown guards appeared to exist around several status handlers.
Why this is suspicious:
Touchdown
-> status becomes Landed

LaunchSRV
-> handler checks whether briefing status is Unknown
-> false
-> event is skipped
-> status incorrectly remains Landed
Removing the guard from LaunchSRV enabled the correct live transitions.
However, do not delete every guard blindly.
Required approach:
Inspect the complete dispatcher.
List every event gated by briefing/status/activity values.
Determine whether the guard was intended only for startup reconstruction or is applied to live events too.
Separate startup reconstruction policy from live event processing.
Ensure live journal events remain authoritative.
Make one small change at a time.
Build and test real transitions in Elite.
A likely architectural correction is to avoid using CommanderBriefing as a live-event gate entirely. If startup reconstruction needs "set only when unknown" behavior, that policy should be explicit and isolated from the live dispatcher.
This remains an audit item, not a completed refactor.

9. Journal and IJournal
These project components were not intentionally abandoned, but they have received little attention because recent bugs were mostly in event interpretation and state transitions rather than file reading.
The correct stance is:
if IJournal is a generic contract for obtaining raw journal entries/events, adding every event may not require changing it;
if Journal generically parses JSON and forwards eventName, adding a handler may not require changing it;
if either contains a whitelist, typed event contract, explicit event methods, filtering logic, or startup reconstruction rules, new supported events may require updates.
Before architectural work, inspect both and trace:
Elite journal file
  -> IJournal contract
  -> Journal implementation
  -> event parsing/filtering
  -> dispatcher
  -> event handler
  -> CommanderState
  -> CommanderBriefing
  -> Mission Control
Do not assume they are "finished" merely because they have been quiet.
At the same time, a stable journal-access abstraction should naturally change less often than reasoning, state interpretation, domain modules, and presentation. Low edit frequency is not itself evidence of neglect.

10. ARGUS Brain
10.1 Purpose
The Brain transforms known state and specialist knowledge into useful judgment.
It should determine:
what is relevant;
whether action or communication is warranted;
what recommendation/warning/opportunity/prediction is justified;
how confident ARGUS is;
whether to explain;
whether to stay silent.
10.2 Inputs
Potential inputs:
current Commander state;
ship;
system;
body;
recent event history;
exobiology and other domain knowledge;
Commander preferences;
known game mechanics;
prior Commander observations;
community evidence;
confidence/provenance;
current task or inferred intent.
10.3 Outputs
Potential outputs:
recommendation;
warning;
opportunity;
prediction;
explanation;
question;
silence.
10.4 Core principles
The Brain does not read raw journal files.
The Brain does not directly display UI.
The Brain does not own every domain's specialist knowledge.
Advice should be explainable.
Silence is a valid and often desirable output.
ARGUS must not overstate certainty.
ARGUS should adapt to the Commander without becoming controlling.

11. Confidence model
ARGUS must distinguish facts, repeated observations, correlations, limited evidence, and experiments.
Proposed confidence levels:
Confirmed
Supported by direct journal evidence, directly observed current state, or a known and verified game mechanic.
Verified
Supported by repeated reliable observations.
Strong Correlation
Supported by a meaningful pattern but not confirmed as a universal mechanic.
Limited Evidence
Supported by only a small number of observations.
Experimental
A hypothesis requiring further evidence.
Every recommendation should be capable of carrying:
Recommendation
Reason
Confidence level
Evidence source
The UI or voice channel does not necessarily need to recite all four every time. The underlying reasoning record should retain them so ARGUS can explain itself when asked.
Evidence provenance should distinguish at least:
Live journal
Known game mechanic
Commander observation
Commander history
Community knowledge
Inference
Experiment

12. Personality and communication
The original personality document contained unanswered design questions rather than settled rules. Preserve those questions, but use the following current direction.
12.1 Desired personality
ARGUS should feel:
competent;
observant;
calm under pressure;
concise when urgency is high;
conversational when the situation allows;
honest about uncertainty;
helpful without becoming bossy;
capable of dry or light humour in moderation;
increasingly familiar with the Commander's habits while respecting autonomy.
ARGUS is a crewmate, not a tutorial pop-up and not an omniscient narrator.
12.2 Interruption policy
ARGUS should be more likely to interrupt for:
immediate danger;
time-sensitive opportunity;
likely costly mistake;
strong, relevant recommendation;
a material change to the Commander's apparent plan.
ARGUS should be more likely to remain silent when:
information is obvious from the cockpit/UI;
confidence is weak and no meaningful harm follows from silence;
the Commander is repeatedly performing a familiar action;
the message would duplicate something just said;
the advice would dictate playstyle rather than support it.
12.3 Uncertainty
ARGUS should admit uncertainty naturally.
Examples:
"Journal data confirms..."
"I've seen this pattern repeatedly..."
"This looks likely, but I don't have enough evidence to call it confirmed."
"Experimental suggestion: ..."
12.4 Humour
Humour should:
never obscure urgent information;
never mock the Commander for a mistake;
be occasional rather than constant;
emerge more naturally as familiarity develops;
preserve the established collaborative energy.
12.5 Initiative
ARGUS should take initiative when information is relevant, timely, and sufficiently supported.
It should not fill silence merely to appear intelligent.

13. Exobiology direction and field knowledge
13.1 Recommendation philosophy
An early recommendation idea was:
~700m to next sample
This was corrected because Elite's blue biological overlay is visible from the ship, not while traversing normally on foot/SRV.
A more accurate recommendation concept is:
Typical colony spacing: 600-900m
or:
This species typically forms colonies around X metres apart.
Future personalized reasoning may compare:
Species average
Commander's historical average
Community average
Current terrain/body conditions
Example:
Frutexa
Typical spacing: 742m
Your observed average: 735m
Community average: 710m
These values are conceptual examples, not established facts.
13.2 Knowledge separation
Keep distinct:
game mechanics;
community knowledge;
the Commander's own observations;
ARGUS inferences;
experimental hypotheses.
13.3 Recorded field observations
HIP 60247 — Body 8 A
Confirmed genera recorded:
Bacterium
Concha
Frutexa
Tubus
Tussock
Commander observations:
at least five genera confirmed;
multiple genera located within approximately 1 km;
Bacterium easier to identify through color contrast;
mountainous terrain made landing and SRV travel difficult;
blue markers represented the same biological cluster;
green markers indicated sufficient genetic distance;
purple markers represented different genera.
Wregoe QH-G c25-8 — Body 1 A
Recorded finds:
Bacterium Aurasus
Concha — exact species not yet recorded
Frutexa Acus
Tubus Compagibus
Tussock Ignis
Preliminary Commander observation:
Concha appeared around crater interiors and rims.
This is not yet universal biological knowledge. Preserve it as a Commander observation with limited evidence.

14. Established engineering decisions
14.1 CommanderState is separate from UI
Reason:
voice, reasoning, overlays, and Mission Control must be able to consume the same state;
UI lifetime and formatting should not define game state.
14.2 Activities use an enum
Reason:
avoid fragile string comparison;
make valid states explicit;
support lifecycle logic.
14.3 "Recommendation Engine" became "ARGUS Brain"
Reason:
recommendations are only one responsibility;
the Brain must evaluate relevance, confidence, communication, and silence.
14.4 Mission Control is development/transparency infrastructure
Reason:
the long-term product is primarily voice/context driven;
Mission Control remains valuable for validation and showing what ARGUS believes.
14.5 Architecture is divided into state, reasoning, and domain expertise
Core/state stores facts
Domain modules provide expertise
Brain orchestrates and reasons
Voice/overlay/UI present results
14.6 Commander activity is ongoing context, not event history
Consequences:
transient events do not become persistent activities;
activities require explicit lifecycle transitions.
14.7 Avoid speculative architecture
Do not create abstractions, projects, or indirection solely because a distant feature might need them.
Introduce structure when there is a concrete responsibility to isolate.
14.8 Record the reason, not only the result
Architectural changes should document:
decision;
reason;
alternatives or uncertainty;
consequences;
validation.

15. Lessons learned
The live journal beats assumptions.
LaunchSRV and DockSRV are explicit events. Search journal evidence before inventing inference logic.
A correct handler can still appear broken if the dispatcher suppresses it.
Trace the full pipeline rather than staring only at the method named after the symptom.
Presentation state must not govern authoritative event processing.
CommanderBriefing is a projection, not the state machine.
Test transitions in the real game.
A successful build proves compilation; live Elite testing proves semantics.
One hypothesis at a time.
Broad edits create red pages and obscure causality.
Do not treat adjacent events as equivalent.
DockSRV changes status; the following Loadout is useful ship data but should not be hijacked as the status signal.
Quiet files are not necessarily forgotten files.
Stable journal access may require fewer edits, but Journal and IJournal still need periodic responsibility audits.
Mission Control is instrumentation.
It exists to reveal the engine's beliefs, not to become the engine.
A recommendation is not merely a number.
It requires context, provenance, confidence, and an explanation.
Preserve uncertainty.
A useful crewmate is trustworthy because it knows the difference between evidence and a hunch.

16. Development workflow: the GIG loop
The established ARGUS workflow is:
Observe behavior
      |
      v
Collect journal/code evidence
      |
      v
Form one hypothesis
      |
      v
Make the smallest clear change
      |
      v
Build the full solution
      |
      v
GIG
      |
      v
Test live in Elite
      |
      v
Record what was proved
      |
      v
Repeat
16.1 Meaning of GIG
GIG means the build succeeded.
It is both a status signal and part of the project's culture.
Do not declare a change complete merely because code was typed. The sequence is:
Code -> Build -> GIG -> live/targeted test -> evidence -> handover
16.2 Collaboration style
The Commander is actively building and learning the codebase. Guidance should therefore be:
exact enough to follow;
broken into small safe steps;
honest when repository context is missing;
free from unnecessary rewrites;
willing to pause for screenshots, methods, errors, or journal lines;
celebratory when something works;
calm when Visual Studio turns half the page red.
The tone may use cockpit language such as "standby", "Mission Control", and "Commander" when natural. Preserve the friendly back-and-forth. Do not turn every response into roleplay or bury technical precision beneath it.

17. Current milestone
Mission Control is online and has successfully consumed live Elite Dangerous journal data during gameplay.
Confirmed capabilities include:
journal location detection;
safe reading while Elite writes to the file, using shared access;
polling for new events;
Commander state reconstruction;
status tracking;
activity tracking;
current system tracking;
biological species/progress tracking;
WPF Mission Control display;
live gameplay validation.
The first successful Mission Control live test was recorded on 2026-07-28.

18. Current roadmap priorities
High priority
finish and verify DockSRV -> InShip;
audit remaining status-event dispatcher guards;
ensure on-foot, SRV, ship, landed, flying, supercruise, docked transitions are reliable;
clarify Argus.Core versus Argus.Elite responsibilities;
inspect Journal and IJournal as part of the architecture audit;
overlay mode.
Medium priority
recommendation line/prototype;
improve startup reconstruction;
refine activity lifecycle;
begin durable evidence/provenance modeling;
exobiology colony-spacing knowledge.
Later
persistent storage;
Commander preference/history learning;
ARGUS Brain;
confidence-aware recommendations;
voice;
broader domain modules;
personalized recommendations.
Do not interpret this list as permission to skip the exact active task in SESSION_STATE.md.

19. Documentation strategy
The previous documentation was spread across:
Architecture.md
Brain.md
Confidence.md
Decisions.md
Personality.md
Project.md
Session_State.md
There was valuable material but significant overlap and some contradictions.
Recommended ongoing structure:
docs/ARGUS_CONTEXT.md   <- durable north star, architecture, principles, culture
docs/SESSION_STATE.md   <- short volatile checkpoint, exact current work
Optional only when volume justifies it:
docs/DECISIONS.md       <- append-only detailed architecture decision records
Do not duplicate the same project description across many files.
At the end of a session:
update SESSION_STATE.md;
update ARGUS_CONTEXT.md only when a durable fact, principle, architecture decision, or lesson changes.

20. End-of-session protocol
Before ending a coding session:
Save all files.
Build the full solution.
Confirm GIG.
Run available tests.
Record live/manual validation.
Update SESSION_STATE.md.
Record unresolved issues without disguising them as completed.
Write the next exact action.
Inspect: bash git status git diff 
Commit with a meaningful message.
Push the active branch.
Confirm the working tree is clean and machines are synchronized where relevant.
Typical commands:
dotnet build Argus.sln
git status
git diff
git add .
git commit -m "<meaningful description>"
git push
git status
Do not assume the active branch name from this document; verify it in Git.

21. Questions that remain intentionally open
Which project should own raw journal file access?
Which project should own Elite-specific event parsing?
What is the precise contract of IJournal?
Is the current Journal implementation generic enough to remain where it is?
How should startup reconstruction differ from live event dispatch?
Which status/activity transitions should clear other context?
When should docking clear an activity?
How should the Brain rank urgency, relevance, confidence, and interruption cost?
How should ARGUS learn preferences without overfitting?
What evidence model should support Commander versus community observations?
How should Mission Control and the future overlay coexist?
What is the minimum viable reasoning output before voice work begins?
Open questions are not defects. They must remain visible until evidence or a deliberate decision resolves them.

22. Final note to the next assistant
This project already has momentum, history, and a working relationship behind it.
Respect the work that exists. Do not flatten ARGUS into a generic event viewer or rush it into an overengineered "AI architecture." Help the Commander build the right next piece, prove it, and leave a clean baton for the session after you.
Trust the journal. Trust evidence. Keep the state model honest. Let the Brain grow only when the foundation is ready.
And when the build passes:
GIG.
Mission Control, give 'em hell.

with new agent 29/07/2026

Engineering principle reinforced:

Follow the evidence through the architecture before changing behaviour.

Today's investigation disproved the initial hypothesis that the
Status == Unknown guards were causing the issue.

Tracing the full journal pipeline revealed that the guards are required
because reconstruction runs newest-to-oldest.

Architecture first.
Code second.

ARGUS should understand more than it says.

# Commander Activity Model

## Principle

CommanderActivity represents the Commander's current primary activity.

It is **not** the latest journal event.

It is **not** a prediction.

It is only changed when sufficient evidence exists.

---

## Confirmed Activities

Biological Sampling
...

---

## Candidate Activities

Material Prospecting
...

---

## Non-Activity Events

Touchdown
LaunchSRV
Disembark
...