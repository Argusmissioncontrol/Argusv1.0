Operation CARTOGRAPHER — Version 1.0

Purpose

Operation CARTOGRAPHER defines how ARGUS interprets Elite Dangerous journal information.

It began as an event-coverage audit and concluded with a stable conceptual model for observation, memory, reasoning, intent, and communication.

This is the implementation-facing doctrine. The complete investigation and intermediate reasoning are preserved in CARTOGRAPHER_RESEARCH.md.

1. Core Principles

ARGUS remembers only information that can improve future understanding, reasoning, or communication.

ARGUS establishes facts before reasoning about what those facts probably mean.

A journal event is evidence, not automatically an explanation.

No single event defines activity or intent unless it explicitly declares it.

Context is derived from current knowledge and recent observations; it is not an independent source of truth.

Communication presents selected understanding. It never creates gameplay truth.

Uncertainty must be represented rather than hidden behind confident guesses.

The Gain Test

Before information becomes persistent State, ask:

What does ARGUS gain by remembering this?

Retain it only when it improves later understanding, reasoning, continuity, prioritisation, or communication. Otherwise, the event may remain an Observation and then be discarded.

2. Facts and Inferences

Facts

Facts are authoritative information obtained directly from the journal or another trusted source.

Examples:

current system and body;

occupancy;

hull integrity;

cargo;

credits;

active mission data;

organic scan stage.

Facts are known, unknown, or stale. They do not need confidence scores merely because they are facts.

Inferences

Inferences are conclusions derived from facts, event order, time, absence of expected events, and current context.

Examples:

travelling;

exploring;

prospecting;

under threat;

returning to sell data;

searching for biological signals.

Inferences must tolerate uncertainty.

This creates a useful debugging boundary:

Wrong facts indicate parsing, reconstruction, or State-management problems.

Correct facts with a wrong conclusion indicate a reasoning problem.

3. Authoritative Knowledge Model

Elite Dangerous Journal
           │
           ▼
     Observation
           │
           ▼
         State
           │
           ▼
        Context
           │
           ▼
     Understanding
           │
           ▼
         Intent
           │
           ▼
     Communication

These are not exclusive event categories.

Every journal event begins as an Observation. It may then update State, influence Context, support Understanding or Intent, produce Communication, or provide no further value.

Events flow through the model; they are not permanently assigned to one box.

4. Knowledge Domains

Observation

An Observation is an authoritative report that something occurred.

Examples include a completed jump, hull damage, collected cargo, an organic scan, or granted docking permission.

An Observation records occurrence, not meaning. HullDamage proves damage occurred; it does not prove combat.

State

State is retained knowledge describing what is currently true. It persists until another Observation changes, replaces, clears, or invalidates it.

Examples:

current system and body;

Commander occupancy;

ship condition;

cargo;

missions;

route;

sampling progress.

State answers:

What is true now?

The Gain Test determines whether an Observation deserves persistence.

Context

Context is the currently relevant subset of State, recent Observations, time, event sequence, and surrounding conditions.

Context answers:

What matters now?

It is derived rather than stored as independent authoritative truth.

Cargo remains State during combat but may be irrelevant to the immediate Context. Biological signals matter when evaluating the current body. A mission matters when its destination, cargo, or objective intersects the present situation.

Context may change without State changing.

Understanding

Understanding is ARGUS's best explanation of the current situation.

Examples:

travelling;

conducting biological sampling;

under threat;

the current body has no biological landing value;

a mining expedition has ended.

Understanding is inferred from Observations interpreted against State and Context.

It answers:

What best explains the current situation?

Where evidence is insufficient, Understanding remains unknown, incomplete, or qualified.

Intent

Intent describes the objective the Commander appears to be pursuing.

It may be explicitly declared, inferred from accumulated evidence, uncertain, or replaced when behaviour changes.

Intent answers:

What is the Commander trying to achieve?

Activity and Intent are different:

Activity: Biological Sampling
Intent: Complete the biological survey

Activity: Combat
Intent: Escape

Intent is optional. ARGUS may understand what is happening without knowing why.

Communication

Communication is selected presentation through voice, cockpit overlay, Mission Control, or future surfaces.

A State change may improve Understanding without producing spoken or visible output.

Communication may consider relevance, urgency, confidence, novelty, duplication, interruption cost, and Commander preference.

Presentation communicates conclusions. It does not create them.

5. Confidence and Uncertainty

Confidence belongs primarily to inference, not authoritative fact.

Examples:

Current System: authoritative fact.

Hull integrity: authoritative fact.

Travelling: inferred with confidence based on evidence.

Exploring: inferred with variable confidence.

Intended destination: inferred only when supported.

Communication should reflect confidence naturally:

High confidence: direct statement.

Medium confidence: qualified statement.

Low confidence: remain silent or state uncertainty.

ARGUS must prefer Unknown over invented certainty.

6. Activities Are Evidence-Based

Major activities usually emerge from combinations of recent Observations, persistent State, event sequence, current Context, declared objectives, elapsed time, and missing or expected follow-up events.

Exobiology

Travel → Discovery → Surface signals → Landing → Disembark
       → ScanOrganic → SellOrganicData

Mining

Travel → ProspectedAsteroid → Extraction → CollectCargo / MiningRefined
       → Docked → MarketSell

Combat

Interdicted or hostile evidence → UnderAttack → Shield / hull changes
                                → Outcome → Escape, repair, or continuation

Trading

MarketBuy → Cargo persists → Travel → Docked → MarketSell

Architectural principle:

Activities emerge from accumulated evidence and persistent conditions. A single event should not define Commander intent in isolation unless it explicitly declares that intent.

7. Domain Findings and Coverage

Travel

Travel must distinguish current location, destination, route, body transitions, and docking procedure.

Critical distinctions:

FSDTarget is not the current system.

NavRoute is not the current location.

ApproachBody is not surface arrival.

LeaveBody is not supercruise exit.

DockingGranted is not Docked.

Docking denial or timeout does not redefine physical status.

Required future coverage:

FSDTarget, LeaveBody, DockingGranted, DockingDenied, DockingTimeout, NavRoute, NavRouteClear.

Deferred: DockingRequested, DockingCancelled.

Commander Presence and Occupancy

Occupancy is independent of movement or vehicle Status.

Status: Landed    Occupancy: In SRV
Status: Docked    Occupancy: On Foot

High-value events include Embark, Disembark, LaunchSRV, DockSRV, LoadGame, Died, and Resurrect.

LoadGame is a foundational session anchor. Died and Resurrect are lifecycle transitions rather than ordinary combat events.

Deferred: Shutdown, Continued.

Exploration and World Knowledge

Travel changes where the Commander is. Exploration changes what ARGUS knows about the galaxy.

Scan can provide body type, terraformability, gravity, atmosphere, volcanism, rings, discovery status, and mapped status.

SAASignalsFound bridges exploration, exobiology, and mining.

Required future coverage:

DiscoveryScan, FSSDiscoveryScan, FSSSignalDiscovered, FSSAllBodiesFound, Scan, SAAScanComplete, SAASignalsFound, CodexEntry, SellExplorationData, MultiSellExplorationData.

Deferred: NavBeaconScan, BuyExplorationData.

Ignored for now: ScanBaryCentre.

Exobiology

Event coverage and understanding coverage are separate measurements.

ScanOrganic may provide genus, species, variant, system address, body, and explicit scan stage:

Log → Sample → Analyse

SellOrganicData closes the expedition lifecycle as both a transaction and a narrative completion event.

Completeness is measured by the understanding extracted from events, not merely by the number of handled event names.

Mining and Resource Gathering

Mining combines material collection, cargo, asteroid knowledge, and extraction progress.

MaterialCollected does not prove mining; materials may come from SRV activity, surface collection, combat, missions, or signal sources.

ProspectedAsteroid is persistent world knowledge similar to Scan.

Required future coverage:

ProspectedAsteroid, AsteroidCracked, MiningRefined, CollectCargo.

Deferred: EjectCargo, CargoTransfer, CargoDepot.

Combat and Threat

Threat may exist before damage occurs.

Useful evidence includes Interdicted, Interdiction, UnderAttack, ShieldState, HullDamage, and combat outcomes.

Damage is evidence, not proof of combat. Threat is derived Context and may alter urgency, speech priority, and casual-commentary suppression.

Required future coverage:

UnderAttack, ShieldState, HullDamage, Interdicted, EscapeInterdiction, Interdiction, Bounty, FactionKillBond, PVPKill.

Deferred: HeatDamage, FighterDestroyed, CapShipBond.

Trading, Cargo, and Maintenance

Cargo is persistent State. Transactions are instantaneous Observations that change cargo and economic State.

Maintenance also provides operational understanding:

Repair resolves prior damage.

RefuelAll and RefuelPartial change an operational constraint.

Required future coverage:

Cargo, MarketBuy, MarketSell, Repair, RefuelAll, RefuelPartial.

Deferred: BuyTradeData, BuyAmmo, RestockVehicle, CollectItems.

Missions and Declared Intent

Missions introduce explicit objectives. Mission objective and current activity remain independent.

Mission objective: Deliver medicines
Current activity: Biological sampling

Required future coverage:

MissionAccepted, MissionCompleted, MissionFailed, MissionAbandoned, MissionRedirected.

Deferred: MissionProgress, MissionRedirectedCargo.

8. Representative Event Traces

FSDJump

Observation: A hyperspace jump completed.

State: Update current system and authoritative system data.

Context: Compare against route, intended destination, missions, and exploration status.

Understanding: Arrived, still travelling, entered inhabited space, or continuing an expedition.

Intent: Optional; continue travelling, dock, explore, or complete a mission.

Communication: Arrival briefing, destination reached, or route continuation.

ScanOrganic

Observation: An organic sample was scanned.

State: Update genus, species, variant, body, stage, and progress.

Context: Commander is on foot; biological signals and sampling sequence are relevant.

Understanding: Biological sampling is underway.

Intent: Likely complete the survey, with confidence based on evidence.

Communication: Sample registered, one remaining, or analysis complete.

MissionAccepted

Observation: A mission was accepted.

State: Retain mission identifier, objective, destination, reward, expiry, and requirements.

Context: The mission matters when it intersects navigation, cargo, location, or activity.

Understanding: The Commander has a declared objective.

Intent: Complete the mission unless later evidence indicates otherwise.

Communication: Acknowledge it without treating it as the Commander's only purpose.

HullDamage

Observation: Hull damage occurred.

State: Update hull integrity.

Context: Evaluate hostile contact, interdiction, heat, collision, descent, or neutron activity.

Understanding: At minimum, the ship suffered damage; with evidence, the ship is under attack.

Intent: May remain unknown; possible escape, repair, or continued combat.

Communication: Urgency depends on severity, repetition, threat, and preference.

9. Current Implementation Findings

The audit found no duplicate event handlers, but three structural issues require later review.

Reverse-Replay Policy Inside Dispatch

Many handlers repeat guards involving unknown briefing values and unresolved activity. Event dispatch currently owns both event recognition and reconstruction-completion policy.

Repeated Activity Resolution

Several branches process an event and then resolve activity with the same guard pattern. Activity inference should eventually be centralised.

State and Presentation Coupling

Current setters update typed State and formatted briefing text together:

CommanderStatus.Supercruise
        ↓
CommanderState.Status
        +
CommanderBriefing.Status = "Supercruise"

This conflicts with the final model. State must be able to exist independently of Mission Control, overlay, or voice formatting.

10. Implementation Boundaries

Observation Layer

Read and parse journal entries, preserve order and timestamps, and expose authoritative event data without gameplay interpretation.

State Layer

Maintain current facts, apply replacement and invalidation rules, distinguish known, unknown, and stale values, and retain only information with future value.

Context Layer

Select relevant State, incorporate recent observations, sequence, time, and absence, and expose evidence without becoming a second authoritative State store.

Understanding Layer

Infer current activity and situation, combine evidence across categories, preserve uncertainty, and keep facts separate from interpretations.

Intent Layer

Recognise declared objectives, infer likely goals only when supported, allow Unknown, and replace intent as behaviour changes.

Communication Layer

Choose whether and how information is spoken or displayed based on urgency, novelty, confidence, duplication, interruption cost, and preference.

11. CommanderBriefingService Check

Before adding logic to CommanderBriefingService, ask:

Does this make CommanderBriefingService understand the world better, or is it making it decide what to do?

Understanding may remain there while it is the current Brain boundary.

Presentation formatting, communication timing, preference-based output, and broader decision-making belong in later components.

Required architectural review:

separate State mutation from briefing-string generation;

centralise activity inference;

move presentation decisions outward;

preserve the facts-versus-inferences boundary.

12. Open Questions

These do not block Version 1.0 and should be answered through implementation and live testing.

Should docking permission become temporary State or remain only an Observation?

How should State freshness and invalidation work after LoadGame, death, resurrection, or journal gaps?

Should confidence be qualitative, numeric, or implicit in evidence rules?

Should Intent remain a distinct implementation component or become a specialised form of Understanding?

Which Context values should be materialised temporarily for diagnostics?

How should silence and elapsed time contribute without producing excessive chatter?

What minimum evidence is required before each activity may be inferred confidently?

13. Version 1.0 Decision

Operation CARTOGRAPHER Version 1.0 is complete.

It establishes:

facts versus inferences;

the Gain Test;

State as current truth;

Context as current relevance;

Understanding as explanation;

Intent as optional direction;

Communication as selected presentation;

uncertainty as an explicit architectural requirement;

activity as an evidence-based conclusion rather than a direct event mapping.

The model explains the journal behaviour examined across travel, occupancy, exploration, exobiology, mining, combat, trading, maintenance, and missions.

Future revisions must be driven by implementation experience, live testing, or newly discovered evidence. Changes should clarify the model rather than expand it without demonstrated need.

Operation CARTOGRAPHER — Version 1.0

> **Document status — Frozen architectural study**
>
> CARTOGRAPHER v1.0 records the conclusions of the journal and third-party
> capability investigation that established ARGUS's foundational knowledge
> model.
>
> Its principles remain architectural guidance, but implementation findings,
> event-coverage priorities, and references to the "current" codebase describe
> the project at the time CARTOGRAPHER was completed.
>
> Do not update this document to track day-to-day implementation.
>
> Current engineering state and priorities belong in `SESSION_STATE.md` and
> `TODO.md`. Later implementation may supersede specific findings here without
> invalidating the underlying CARTOGRAPHER model.