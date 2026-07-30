ARGUS_CONTEXT.md
# ARGUS_CONTEXT.md

> Canonical project context.
>
> Read this file first.
>
> It explains what ARGUS is, how it is built, and how engineering decisions should be made.

---

# BRIDGE BRIEFING

If you read nothing else before opening the code, understand these points.

## What ARGUS is

ARGUS is intended to become a persistent, context-aware AI copilot for Elite Dangerous.

Its primary interface will eventually be voice.

Mission Control and the overlay exist to expose and validate ARGUS's reasoning—not replace it.

---

## Current architecture

Elite Journal
    ↓
JournalReader
    ↓
CommanderBriefingService
    ↓
CommanderBriefing
    ↓
Mission Control
    ↓
CommanderBriefingControl

Mission Control owns orchestration.

CommanderBriefingService owns journal interpretation and state reconstruction.

CommanderBriefing is a presentation projection.

The UI never interprets journal semantics.

---

## Current engineering philosophy

Prefer:

- evidence over assumptions;
- small reversible changes;
- live Elite validation;
- green builds before new features.

Unknown is always preferable to an incorrect conclusion.

---

## Current development priorities

The authoritative task list is maintained in:

ROADMAP.md

The current checkpoint is maintained in:

SESSION_STATE.md

Architecture decisions belong in:

ARCHITECTURE.md

---

## Before proposing changes

Distinguish carefully between:

- confirmed implementation;
- confirmed live behaviour;
- architecture decisions;
- intended future direction;
- hypotheses.

Do not refactor solely for elegance.

Do not introduce abstractions before they solve a demonstrated problem.

When uncertain, inspect the repository before proposing architectural changes.

---

Continue reading for the complete philosophy and long-term design.



Do not reconstruct the project from generic assumptions.

Distinguish clearly between:

confirmed live behaviour;

confirmed repository implementation;

durable architecture decisions;

intended future direction;

hypotheses awaiting evidence.

When repository code is not visible, ask for the relevant file, method, build output, journal lines, or Git status before prescribing broad changes.

Prefer:

evidence;

one hypothesis;

the smallest reversible change;

build;

targeted test;

live Elite validation where relevant;

documentation;

commit and push.

A successful full-solution build is GIG.

1. North Star

ARGUS is intended to become a persistent, context-aware AI copilot for Elite Dangerous.

It should feel like a trusted crewmate rather than:

a dashboard;

a checklist;

a tutorial;

a notification spammer;

a floating chatbot;

an omniscient narrator.

ARGUS should eventually be capable of:

understanding the Commander's physical, operational, and gameplay context;

maintaining useful current and persistent state;

identifying evidence from journal events and event sequences;

inferring activity and intent without guessing;

consulting specialist domain knowledge;

forming conclusions with explicit confidence and traceable evidence;

identifying recommendations, warnings, opportunities, and predictions;

deciding whether to speak, display, defer, or remain silent;

explaining why a conclusion was reached;

learning Commander preferences and habits without dictating playstyle;

communicating primarily through natural voice;

supporting Mission Control and an in-game overlay without depending on either.

ARGUS serves the Commander, not the playstyle.

2. Core product philosophy

2.1 The journal is sensory input, not the product

Elite Dangerous journal files provide authoritative observations.

A journal event tells ARGUS what happened.

A mature ARGUS should determine:

what that event means in context;

whether it contributes evidence;

whether an activity is occurring;

whether intent can be inferred;

whether anything matters enough to communicate.

Example:

Touchdown
Disembark
ScanOrganic
ScanOrganic
ScanOrganic
Embark (SRV:true)
LaunchSRV

The journal reports events.

ARGUS may eventually conclude:

The Commander completed sampling this biological colony and is relocating to search for the next viable colony.

That conclusion belongs to interpretation and reasoning, not raw journal access.

2.2 State is not activity

Physical or operational state must never determine activity by itself.

Examples:

Landed does not imply exobiology.

SRV does not imply material prospecting.

OnFoot does not imply biological sampling.

Flying does not imply exploration.

2.3 Activity is not intent

Activity is inferred from evidence.

Intent is a higher-level interpretation of what the Commander appears to be trying to achieve.

The durable reasoning model is:

Journal Events
        ↓
Commander State
        ↓
Evidence
        ↓
Activity
        ↓
Intent
        ↓
Priority / Decision
        ↓
Presentation

The shorter mental model is:

State → Evidence → Activity → Intent

2.4 Unknown is better than a guess

If evidence is insufficient:

Activity: Unknown
Intent: Unknown

ARGUS must not invent certainty.

2.5 Intent before personality

ARGUS should determine:

What happened?

What evidence exists?

What activity is occurring?

What is the likely intent?

Is it worth communicating?

Only then should the personality layer decide how to communicate.

3. Product identity

3.1 Mission Control is not ARGUS

Mission Control is currently:

the development interface;

the live validation surface;

the transparency view showing what ARGUS believes;

the host for the current overlay experiment.

Mission Control is not intended to remain the primary long-term experience.

The mature product is expected to communicate mainly through voice and contextual presentation.

Mission Control may remain useful as:

instrumentation;

debugging;

history;

transparency;

configuration;

optional deep inspection.

Reasoning must not be coupled to WPF controls or presentation strings.

3.2 Overlay direction

The overlay is a high-priority quality-of-life feature.

Current goals include:

borderless;

compact;

always above Elite rather than globally intrusive;

draggable when appropriate;

click-through during normal play;

no injection into the game process;

shared state with Mission Control;

no alternative state engine.

Current click-through implementation exists and is pending live Elite validation.

3.3 Voice is the end-state interaction model

The long-term objective is a copilot that both listens and speaks.

ARGUS should eventually:

announce meaningful state changes naturally;

use randomized, human-like contextual lines during travel;

track exobiology sample progress verbally;

retain relevant progress in state/briefing;

avoid speaking when silence is better;

explain itself when asked.

4. Visual identity and design breakthrough

ARGUS_DESIGN.md is the dedicated design specification and design philosophy document.

It should be treated as a core repository document alongside the roadmap and handover files.

The central design breakthrough is that ARGUS has a persistent visual identity:

no humanoid avatar;

no robot face;

no generic assistant character;

an abstract animated emblem;

concentric segmented rings;

a glowing central core;

orbiting and ambient particles;

calm, restrained motion;

a reusable visual language across boot, Mission Control, overlay, speaking, alerts, settings, and future interfaces.

The boot experience is not a loading screen.

ARGUS is not loading.

ARGUS is:

awake;

listening;

waiting;

present.

Suggested startup states:

Listening
SignalDetected
Initializing
Online
Speaking
Alert

The startup transition should be:

Listening
    ↓
Signal detected
    ↓
Reconstructing commander
    ↓
Mission Control

No hard scene cut.

The emblem should transform naturally into the live interface.

The planned reusable WPF component is:

ArgusCoreControl

The planned initial host is:

BootView

The emblem is not disposable startup artwork.

It is ARGUS's heartbeat and long-term visual identity.

The governing design test is:

What would ARGUS do?

Every animation, sound, notification, panel, and voice line should pass that test.

5. Conceptual architecture

5.1 Intended information flow

Elite Dangerous Journal
        |
        v
Journal Access / Reader
        |
        v
Elite Event Interpretation
        |
        v
CommanderState
        |
        +------------------------------+
        |                              |
        v                              v
CommanderBriefing                Evidence / Domain Modules
Presentation Projection          Specialist Knowledge
        |                              |
        v                              v
Mission Control              ARGUS Brain / Reasoning
                                       |
                          +------------+-------------+
                          |            |             |
                          v            v             v
                        Voice       Overlay     Mission Control

A fuller future reasoning path is:

Journal Events
    → State
    → Evidence
    → Activity
    → Intent
    → Priority Resolver
    → Decision Layer
    → Presentation

5.2 Layer responsibilities

Journal access / reader

Responsible for:

locating Elite journal files;

reading files safely while Elite writes to them;

returning raw journal lines or generic event data;

polling or following new entries;

supporting reconstruction input.

It should not:

infer activities;

infer intent;

choose advice;

own presentation behaviour.

Current durable decision:

JournalReader is intentionally low-level.

It should have:

no Elite gameplay knowledge;

no activity inference;

no recommendation logic;

no UI knowledge.

Elite event interpretation

Responsible for:

parsing Elite-specific event fields;

mapping events to authoritative state transitions;

identifying evidence;

reconstructing state from journal history;

processing live events authoritatively.

Examples:

Touchdown → Landed

LaunchSRV → SRV

DockSRV → InShip

Disembark → OnFoot

ScanOrganic → biological sampling evidence and progress

CommanderState

The authoritative model of known facts.

It should store:

status;

current activity;

system/body/location;

biological species and progress;

later ship, cargo, route, and persistent Commander context.

It should not store:

UI strings;

speculative advice;

presentation-only formatting.

CommanderBriefing

A presentation projection of CommanderState.

It may format values for Mission Control.

It is not the source of truth.

Important nuance established during reconstruction work:

reconstruction currently runs newest-to-oldest;

“resolve only once” guards can therefore be valid reconstruction mechanics;

do not remove such guards without tracing the complete reconstruction algorithm;

live event processing and startup reconstruction must remain conceptually distinct.

Evidence

Evidence is the bridge between raw state/events and inferred activity.

Examples:

ScanOrganic → biological sampling evidence;

material collection sequence → prospecting evidence;

wreck targeting and collection → salvage evidence;

combat events → combat evidence.

Evidence should eventually carry:

source;

timestamp;

relevance;

confidence;

provenance.

CommanderActivity

Represents the current primary ongoing activity.

It is not:

the last event;

a platform;

a status;

a prediction.

Current known activities include:

BiologicalSampling

MaterialProspecting

Activities require explicit lifecycle rules.

Intent

A future reasoning layer.

Potential examples:

exploration expedition;

exobiology survey;

material gathering;

salvage;

trading run;

rescue;

combat engagement.

Intent must be inferred from evidence and activity, never from physical state alone.

Domain modules

Specialist knowledge providers.

Examples:

Exobiology;

Navigation;

Trading;

Mining;

Combat.

A domain module owns specialist facts, observations, rules, and evaluations.

It should not become the global orchestrator.

ARGUS Brain

The future reasoning and orchestration layer.

Its central question is:

What, if anything, matters to the Commander right now, and should ARGUS communicate it?

Possible outputs:

recommendation;

warning;

opportunity;

prediction;

explanation;

question;

deliberate silence.

The Brain:

does not read raw journal files;

does not directly manipulate UI;

does not own all specialist knowledge;

should preserve confidence and evidence;

should treat silence as a valid output.

Presentation channels

Mission Control, overlay, and voice present state or conclusions.

They must not independently reinterpret journal semantics.

6. Repository structure currently known

Known solution projects:

Argus.Core

Argus.Data

Argus.Elite

Argus.MissionControl

Argus.Modules.Exobiology

Argus.Core.Tests

Verify the actual solution before relying on this list.

6.1 Argus.Core

Known/current responsibilities include:

Commander state;

Commander briefing;

shared models;

core services;

reconstruction logic currently proven by tests.

Some Elite-specific behaviour may still exist here.

Do not move code merely to satisfy a theoretical boundary.

First inspect:

actual project references;

Journal;

IJournal;

CommanderBriefingService;

dispatcher/reconstruction logic;

existing tests.

6.2 Argus.Data

Reserved for persistence and storage.

SQLite and persistence have been discussed but are not confirmed as implemented.

Potential future responsibilities:

Commander history;

preferences;

discoveries;

observations;

evidence and provenance;

learned statistics;

cached domain data.

Avoid premature persistence abstractions.

6.3 Argus.Elite

Intended home for Elite-specific integration.

Its precise current responsibility must be verified from the repository.

Do not duplicate parsing simply because the project exists.

6.4 Argus.MissionControl

WPF application for:

live state display;

validation;

transparency;

overlay experimentation;

future visual identity work.

MainWindow currently acts as a diagnostic console.

Known behaviour:

polls the live journal;

rebuilds CommanderBriefing;

displays reconstructed Commander state.

Some fields were identified as apparently dormant rather than broken:

_activeJournalPath

lastEventName

lastModified

journalLineCount

meaningfulEventNames

No cleanup was performed.

Reserve this for a dedicated refactoring pass.

6.5 Argus.Modules.Exobiology

Domain module for exobiology knowledge.

Planned responsibilities include:

species knowledge;

biological colony observations;

planet surveys;

Commander discoveries;

Commander observations;

community knowledge;

evidence quality;

exobiology evaluations and recommendations.

Commander-specific and community knowledge must remain distinguishable.

6.6 Argus.Core.Tests

The first regression test project exists.

Known tests include:

Build_UsesNewestRelevantActivityEvent()

Build_DoesNotResumeBiologicalSamplingAfterSellingOrganicData()

Build_DoesNotRestoreFlyingAfterDisembarkingOnSurface()

These tests protect reconstruction behaviour and establish the Arrange → Act → Assert pattern.

7. Dependency principles

Established principles:

avoid circular references;

UI depends on state/contracts, not vice versa;

Core must not depend on WPF;

raw journal access must not depend on Mission Control;

presentation must not mutate authoritative state directly;

live journal evidence is authoritative;

state transitions should use centralized helpers;

domain modules provide expertise;

the Brain orchestrates;

Mission Control, overlay, and voice consume shared state or decisions;

no speculative abstraction without a concrete responsibility.

A plausible target direction remains:

Argus.MissionControl --------> Argus.Core
Argus.Elite -----------------> Argus.Core
Argus.Modules.Exobiology ----> Argus.Core
Argus.Brain -----------------> Argus.Core
Argus.Brain -----------------> domain contracts/modules

This is a direction, not permission for an uninspected reorganization.

8. State model

8.1 Commander status

Known values:

Unknown

Docked

InShip

Flying

Supercruise

Landed

SRV

OnFoot

CommanderStatus represents current physical or operational state.

State changes should go through a centralized helper such as:

SetStatus(CommanderStatus status);

8.2 Commander activity

Known values include:

Unknown

BiologicalSampling

MaterialProspecting

CommanderActivity represents the current ongoing primary activity.

Known lifecycle decisions:

ScanOrganic can begin or continue Biological Sampling;

SellOrganicData ends Biological Sampling;

FSDJump ends Biological Sampling;

reconstruction must not allow older activity events to resurrect an activity after a newer terminator;

_activityResolved separates “activity has been resolved” from the actual activity value.

Activity changes should go through a centralized helper such as:

SetActivity(CommanderActivity activity);

8.3 State versus briefing

CommanderState is authoritative.

CommanderBriefing is a formatted projection.

Do not let presentation concerns control authoritative state changes.

At the same time, preserve proven newest-to-oldest reconstruction logic and its resolution guards until the algorithm is deliberately redesigned and covered by tests.

9. Confirmed journal and reconstruction behaviour

The following have been implemented and/or validated during the current milestone.

9.1 Ship, SRV, and on-foot transitions

Known mappings:

LaunchSRV  → SRV
DockSRV    → InShip
Disembark  → OnFoot
Embark     → SRV or InShip depending on event fields
Touchdown  → Landed

Live validation has confirmed:

OnFoot → SRV;

SRV → OnFoot;

ship/SRV/on-foot reconstruction generally working; # RESOLVED #

on-foot no longer incorrectly displaying as Flying;

live system and location reconstruction;

flight/supercruise/landed transitions during Phase 1.5.

A regression test reproduces the real sequence:

SupercruiseExit → Touchdown → LaunchSRV → Disembark

ProcessSupercruiseExit() may reconstruct missing location data without overwriting a newer resolved status.

9.2 DockSRV

DockSRV is the authoritative event for returning from SRV to ship.

Do not use a following Loadout event as a proxy for status.

The handler and dispatcher were added.

At the current handover point, live validation status must be checked in SESSION_STATE.md.

9.3 Biological sampling

Confirmed:

first ScanOrganic populates Biological Sampling activity;

species reconstruction works;

Live validation confirms complete ship ↔ SRV ↔ on-foot transitions;

The previous "Flying after SRV disembark" reconstruction defect has been resolved.Flight;

landing, and supercruise transitions verified in live gameplay;

progress reconstruction exists;

activity lifecycle reconstruction no longer resurrects Biological Sampling after SellOrganicData or FSDJump.

The Mission Control progress display issue was subsequently resolved.

10. Reconstruction and live processing

A major lesson from recent debugging:

Do not assume a guard is wrong because it contains Unknown.

Reconstruction currently works newest-to-oldest.

Therefore “resolve only if unresolved” behaviour may be correct during reconstruction.

The proper rule is:

Follow the evidence through the architecture before changing behaviour.

Required distinctions:

startup reconstruction;

repeated polling/rebuild behaviour;

live incremental processing;

presentation refresh.

Do not remove guards globally.

Trace:

Journal file
    → reader
    → parsing/filtering
    → reconstruction/dispatcher
    → event handler
    → CommanderState
    → CommanderBriefing
    → Mission Control

Architecture first.

Code second.

11. Brain and reasoning direction

11.1 Brain purpose

The Brain transforms known state, evidence, history, preferences, and specialist knowledge into useful judgment.

It should determine:

what is relevant;

whether communication is warranted;

what conclusion is justified;

how confident ARGUS is;

whether explanation is needed;

whether silence is better.

11.2 Confidence model

Proposed confidence levels:

Confirmed

Verified

Strong Correlation

Limited Evidence

Experimental

Every reasoning output should be capable of retaining:

conclusion or recommendation;

reason;

confidence;

evidence source;

provenance.

Potential provenance categories:

live journal;

known game mechanic;

Commander observation;

Commander history;

community knowledge;

inference;

experiment.

11.3 Priority resolver

A future priority resolver should evaluate:

urgency;

relevance;

confidence;

interruption cost;

duplication;

Commander familiarity;

whether the information is already obvious from Elite's UI.

12. Personality and communication

ARGUS should feel:

competent;

observant;

calm;

concise under pressure;

conversational when appropriate;

honest about uncertainty;

helpful without being bossy;

capable of dry or light humour in moderation;

increasingly familiar without becoming intrusive.

ARGUS should be more likely to interrupt for:

immediate danger;

time-sensitive opportunity;

likely costly mistake;

strong and relevant recommendation;

material change to the Commander's apparent plan.

ARGUS should be more likely to remain silent when:

the information is obvious;

confidence is weak;

the message duplicates something recent;

the Commander is performing a familiar repeated action;

the advice would dictate playstyle;

communication adds no value.

The long-term voice experience should use natural, varied phrasing.

Examples include:

contextual travel lines;

concise sample progress;

meaningful arrival/state announcements;

restrained humour;

silence when appropriate.

13. Design principles carried into implementation

The visual and behavioural rules are defined in ARGUS_DESIGN.md.

Durable implementation principles include:

brain first;

presentation reflects reasoning;

presence over spectacle;

calm over busy;

consistency over novelty;

no animation solely because it looks cool;

no information should rely only on colour;

motion should be reducible;

empty space is information;

ARGUS must not compete with Elite's UI;

speaking should be represented through the ARGUS core, not generic microphone or waveform clichés.

ARGUS should never become:

frantic;

noisy;

visually overloaded;

a robot face;

an arcade HUD;

a generic chatbot;

a loading spinner;

a system that pretends certainty.

14. Exobiology direction

The exobiology system should distinguish:

game mechanics;

community knowledge;

Commander observations;

ARGUS inferences;

experimental hypotheses.

Recommendations must preserve context, provenance, and confidence.

Recorded field observations remain useful but must not be promoted to universal rules without evidence.

Examples already captured include observations from:

HIP 60247 — Body 8 A

Wregoe QH-G c25-8 — Body 1 A

These should remain Commander observations unless later verified.

15. Established engineering decisions

CommanderState is separate from UI.

CommanderBriefing is a presentation projection.

Activities use explicit values and lifecycle rules.

Activity is not the latest journal event.

Physical state does not determine activity or intent.

The Brain is broader than a recommendation engine.

Mission Control is development and transparency infrastructure.

Overlay and voice consume shared state or decisions.

Journal evidence beats assumptions.

Reconstruction logic must be understood before removing guards.

One small change, one build, one targeted test.

Record the reason, not only the result.

Do not introduce speculative architecture.

Intent comes before personality.

ARGUS should understand more than it says.

The visual identity is a reusable product component, not decoration.

16. Current development phase

The foundation milestone is substantially complete.

Confirmed foundation work includes:

live journal location detection;

safe file reading while Elite writes;

polling;

Commander state reconstruction;

status tracking;

activity tracking;

system/location tracking;

species/progress reconstruction;

WPF Mission Control display;

automated regression tests;

click-through overlay implementation;

clean separation of low-level JournalReader responsibility;

documented activity/intent architecture;

dedicated ARGUS design specification.

The next major chapter is:

ARGUS Visual Identity

The planned first implementation target is deliberately small:

ArgusState
ArgusCoreControl
Static vector emblem

Then:

Animation
BootView
First telemetry transition
Mission Control transformation

Do not begin broad Mission Control redesign before the core emblem exists, renders correctly, and feels unmistakably like ARGUS.

17. Current roadmap direction

Immediate:

commit and push the documentation milestone;

verify repository/Git state;

create the visual identity feature branch;

build the static ArgusCoreControl;

keep the component reusable and independent from BootView;

build and verify before adding motion.

Pending live validation:

Disembark → OnFoot reconstruction;

overlay click-through in Elite.

Future:

startup reconstruction immediately on application launch;

broader activity detection;

Intent Engine;

Mission Control V2;

decision/priority layer;

voice integration;

persistence;

confidence/evidence model;

broader domain modules.

Always defer to SESSION_STATE.md for the exact next action.

18. Documentation strategy

Core documents:

ARGUS_CONTEXT.md
SESSION_STATE.md
ARGUS_DESIGN.md
Roadmap

Responsibilities:

ARGUS_CONTEXT.md — durable architecture, principles, proven decisions, project identity, development culture;

SESSION_STATE.md — volatile checkpoint, current branch, current validation state, known issues, next exact step;

ARGUS_DESIGN.md — visual identity, interaction philosophy, motion, colour, geometry, component language, sound and voice design;

Roadmap — sequence of milestones and future direction.

Avoid duplicating entire sections across files.

At the end of every coding session:

update SESSION_STATE.md;

update ARGUS_CONTEXT.md only when durable truth changes;

update ARGUS_DESIGN.md when a design rule or specification changes;

update the roadmap when milestone status or sequence changes.

19. Development workflow: the GIG loop

Observe
    ↓
Collect evidence
    ↓
Form one hypothesis
    ↓
Make the smallest clear change
    ↓
Build the full solution
    ↓
GIG
    ↓
Run targeted tests
    ↓
Validate live in Elite where relevant
    ↓
Record what was proved
    ↓
Commit and push

GIG means the full solution builds successfully.

Do not declare a change complete merely because code was typed.

The sequence is:

Code → Build → GIG → Test → Evidence → Handover

20. End-of-session handover protocol

Before ending a coding session, record:

active branch;

completed work;

current architecture decisions;

known issues;

pending live validation;

next exact action;

full build status;

test status;

Git status;

push/synchronization status.

Typical commands:

dotnet build Argus.sln
git status
git diff
git add .
git commit -m "<meaningful description>"
git push
git status

Do not assume the active branch from documentation.

Verify it in Git.

### Presentation Components

Reusable presentation controls should remain independent of gameplay
logic.

ArgusCoreControl represents the visual state of ARGUS itself.

It should consume presentation state only (e.g. ArgusState) and must
not directly understand Elite Dangerous journal events,
CommanderStatus, CommanderActivity, or CommanderBriefing.

Mission Control is responsible for translating application state into
presentation state.

21. Open questions

The following remain intentionally open:

Which project should own raw journal file access?

Which project should own Elite-specific event parsing?

What is the final contract of IJournal?

How should startup reconstruction differ from live incremental processing?

Which transitions clear which activities?

How should activities combine or compete?

How should evidence be represented?

How should intent confidence decay over time?

How should the Brain rank urgency, relevance, confidence, and interruption cost?

How should Commander and community observations coexist?

How should Mission Control V2 and the overlay share components?

How should the ARGUS emblem scale across boot, overlay, speech, alerts, and settings?

What is the minimum useful reasoning milestone before voice integration?

Open questions are not defects.

Keep them visible until evidence or a deliberate decision resolves them.

22. Culture checkpoint

The working rhythm matters:

Evidence → Hypothesis → Smallest Change → Build → GIG → Test

Keep the collaboration:

technical;

candid;

patient;

curious;

precise;

fun.

When Visual Studio turns half the page red:

stop;

undo the malformed edit;

restore one clean block;

build again.

When the build succeeds:

GIG.

When Elite proves a transition:

record it as evidence.

When a design decision is uncertain:

What would ARGUS do?

Mission Control standing by.