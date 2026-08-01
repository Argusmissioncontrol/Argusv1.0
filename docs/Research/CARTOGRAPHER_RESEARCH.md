# Operation CARTOGRAPHER — Research Record

> **Document status — Historical research archive**
>
> This document preserves the working investigation that produced
> `docs/Doctrine/CARTOGRAPHER.md`.
>
> It intentionally contains intermediate hypotheses, superseded classifications,
> implementation observations, conversational reasoning, and capability
> priorities from the time of the investigation.
>
> Do not update this document to reflect the current ARGUS implementation.
>
> The distilled architectural conclusions belong in
> `docs/Doctrine/CARTOGRAPHER.md`.
>
> Current engineering state and priorities belong in
> `docs/Doctrine/SESSION_STATE.md` and `docs/TODO.md`.

---

Version 1.0

Design Principle

ARGUS should remember only information that can improve future understanding, reasoning, or communication.

ARGUS only acquires knowledge that improves its understanding, reasoning, or ability to assist the Commander.

ARGUS first establishes what it knows with certainty. Only then does it reason about what those facts probably mean.

Facts and Inferences

ARGUS deals with two fundamentally different kinds of knowledge.

Facts

Authoritative.

Obtained directly.

Examples:

Current systemHull %CargoBodyCredits

Facts don't require confidence.

They're simply known.

Inferences

Derived.

Examples:

TravellingExploringProspectingReturning homeLooking for Exobiology

Inferences should always tolerate uncertainty.

🚨 Operation CARTOGRAPHER — Phase I: Current-State Audit

Objective

Audit ARGUS's current understanding.

Tasks

List every handled journal event.

Identify where each event is processed.

Record what understanding each event produces.

Record which World Model fields change.

Identify duplicate logic.

Identify missing understanding.

Produce an event inventory.

Deliverable

A complete inventory of ARGUS's current observational capabilities.

Operation CARTOGRAPHER — Phase II: Coverage

Travel

Inventory all official travel events.

Compare against current ARGUS coverage.

Identify required missing events.

Identify deliberately deferred events.

Record the understanding each event provides.

Required future coverage

FSDTarget

LeaveBody

DockingGranted

DockingDenied

DockingTimeout

NavRoute

NavRouteClear

Deferred

DockingRequested

DockingCancelled



Operation CARTOGRAPHER — Phase III: Classification

Categorize events by architectural responsibility.

Assign ownership across Observation, Evidence, World Model and Understanding.

Identify events that should be ignored deliberately.

Architecture Compliance

Verify CommanderBriefingService only performs understanding.

Identify decision-making or presentation logic that does not belong there.



Findings phase I

Duplicate or repeated logic discovered

No duplicate event handlers are present, but several structural repetitions are visible:

Repeated reverse-replay guards

Many handlers repeat combinations of:

_briefing.Status == CommanderBriefing.Unknown_briefing.Location == CommanderBriefing.Unknown_briefing.System == CommanderBriefing.Unknown!_activityResolved

This is not necessarily wrong, but it means event dispatch currently owns both:

Event recognition.

Reconstruction-completion policy.

That is worth recording for later architectural review.

Activity resolution repeated after handlers

Several branches use this pattern:

ProcessEvent(root);

if (!_activityResolved){SetActivity(...);_activityResolved = true;}

It appears in:

EmbarkDockSRVTouchdownDockedSupercruiseEntry

State and presentation updated together

SetStatus, SetActivity, and SetSystemIfUnknown update both the typed state and its formatted briefing representation immediately.

For example:

CommanderStatus.Supercruise↓CommanderState.Status+CommanderBriefing.Status = "Supercruise"

Findings from phase II

Required travel understanding

These missing events earn a place in ARGUS:

FSDTargetLeaveBodyDockingGrantedDockingDeniedDockingTimeoutNavRouteNavRouteClear

They collectively provide four currently missing concepts:

Current destinationRemaining journeyBody-context departureDocking outcomeUseful, but not foundational yetDockingRequestedDockingCancelled

These describe interaction steps, but neither proves a lasting world-state change. They may later support natural acknowledgements or docking-sequence tracking, so I would mark them deferred, not ignored.

Important discovery

DockingGranted, DockingDenied, and DockingTimeout should not directly redefine the Commander’s physical status:

Docking granted ≠ DockedDocking denied ≠ FlyingDocking timeout ≠ Travel completed

They are procedure-state evidence, not physical-state evidence.

Likewise:

FSDTarget ≠ Current systemNavRoute ≠ Current locationApproachBody ≠ Surface arrivalLeaveBody ≠ Supercruise exit

Phase II — Stage 2

Commander Presence & Occupancy

This category answers one fundamental question:

Where is the Commander, and what are they physically inhabiting?

Notice I didn't ask:

What is the ship doing?

The Commander is the centre of the model.

Everything else revolves around them.

Candidate events

We'll audit events such as:

EmbarkDisembarkLaunchSRVDockSRVShutdownDiedResurrectLoadGameContinuedCarrier jump recovery (if applicable)

Some of these you already support.

Some you don't.

Some may not belong.

That's exactly what we'll determine.

Questions we'll ask

For every event:



Does this improve ARGUS's understanding?



What new knowledge does ARGUS gain?



Is it:

physical stateprocedural statetemporary statepresentation only

This last question is new, and I think it's going to be incredibly useful.

A new classification is emerging

Travel gave us our first glimpse of it.

I think every event naturally belongs to one of these:

Type	DescriptionWorld State	Persistent facts about the Commander or galaxy.Procedural State	Temporary processes (docking granted, countdowns, requests).Observations	One-off facts that enrich understanding without changing long-term state.Presentation	Events useful only for UI or speech timing.

Example:

Docked

→ World State

DockingGranted

→ Procedural State

FSDTarget

→ Observation

Music

(if we ever examine it)

→ Presentation

I have a strong feeling this classification will become one of the biggest outcomes of CARTOGRAPHER.

Success criteria for this stage

By the end we should know:

Which occupancy events exist.Which ARGUS already handles.Which are missing.Which are unnecessary.Which knowledge belongs in the World Model.Which events merely describe transitions.Mission Control's objective

We're no longer just asking "Does ARGUS know enough?"

We're asking something more profound:

What kinds of knowledge exist in Elite Dangerous?

If we answer that well, the implementation will almost become mechanical.

Phase II stage 2 findings

1. Occupancy is bigger than Status

This is the first major finding.

Today ARGUS mostly infers occupancy from Status.

But these are different concepts.

For example:

Commander Status: LandedCommander Occupancy: In SRV

Perfectly valid.

Likewise:

Commander Status: DockedCommander Occupancy: On Foot

Also valid.

So occupancy is its own dimension of understanding, not just another status.

2. Embark/Disembark contain far more knowledge than we're using

The journal doesn't simply say "Embark."

It tells us:

SRV?Taxi?Multicrew?Planet?Station?Body?System?

That means these events are context-rich, not simple transitions.

3. LoadGame is foundational

This may be the most important missing event we've found so far.

Why?

Because ARGUS currently reconstructs its understanding from historical journals.

LoadGame provides an authoritative snapshot of the Commander's session when the game starts, including ship and game context. That makes it an ideal anchor for rebuilding state before replaying more specific events.

4. Death is a world event

Died is not just another combat event.

It represents a fundamental break in the Commander's story.

After Resurrect, ARGUS shouldn't simply continue as though nothing happened.

It should recognise that a new chapter has begun. Resurrect records the rebuy outcome and restart after death.

Decisions

Required future coverageLoadGameDiedResurrect

These three clearly earn their place in ARGUS.

DeferredShutdownContinued

Useful operationally.

Not important for understanding the galaxy.

Stage 2 Summary

✅ Existing coverage reviewed.✅ Official occupancy events classified.✅ Missing foundational events identified.✅ Rich contextual data in Embark/Disembark recognised.✅ LoadGame identified as a key reconstruction event.✅ Died/Resurrect recognised as lifecycle transitions.✅ New finding recorded: occupancy is emerging as its own category of understanding.

Phase II Stage 3: Exploration & System Knowledge

1. Exploration is observational, not procedural

Travel changes where the Commander is.

Exploration changes what ARGUS knows.

That's a completely different class of event.

2. Scan is far richer than it first appears

Scan doesn't just tell us that a body was scanned.

It can provide information such as:

body typeterraformabilitygravityatmospherevolcanismringsdiscovery statusmapped status

In other words:

A single Scan event can teach ARGUS almost everything about a celestial body.

3. SAASignalsFound bridges exploration and exobiology

This one immediately stood out.

It reports:

Biological signalsGeological signalsMining signals

That means it doesn't belong exclusively to exploration.

It is the bridge between:

ExplorationExobiologyMining

That's exactly the sort of cross-category event CARTOGRAPHER is meant to uncover.

4. Exploration introduces persistent world knowledge

Unlike docking permission or supercruise transitions, exploration can create knowledge that remains useful for the rest of the journey.

Examples:

Current body classificationWas this body already mapped?Are biological signals present?Is this system fully surveyed?

That's a different class of understanding from almost everything we've examined so far.

Decisions

Required future coverageDiscoveryScanFSSDiscoveryScanFSSSignalDiscoveredFSSAllBodiesFoundScanSAAScanCompleteSAASignalsFoundCodexEntrySellExplorationDataMultiSellExplorationData

Deferred

NavBeaconScanBuyExplorationData

Ignored (for now)

ScanBaryCentre

Stage 3 Summary

✅ Exploration events inventoried.✅ High-value events identified.✅ Cross-category links to Exobiology and Mining discovered.✅ Scan recognised as a major source of world knowledge.✅ SAASignalsFound identified as a bridge between multiple gameplay loops.✅ New finding recorded: ARGUS needs to distinguish Commander State from World Knowledge.

Phase II Stage 4: Exobiology

Findings

1. Event coverage is complete...

...but understanding coverage is not.

This is the first category where those two measurements diverge.

ARGUS receives both journal events.

Yet each event contains significantly more information than ARGUS currently uses.

2. ScanOrganic contains more than progress

Today ARGUS primarily extracts:

SpeciesProgress (1/3, 2/3, 3/3)

The journal also provides:

GenusVariantSystemAddressBodyScanType (Log / Sample / Analyse)

Those are not noise.

They are additional understanding available to ARGUS.

3. The sampling lifecycle is explicit

The journal isn't simply counting scans.

It explicitly defines the biological workflow:

Log↓Sample↓Analyse

That means ARGUS never has to infer what stage the Commander is in.

The journal tells it directly.

4. Exobiology depends on Exploration

This is probably the biggest architectural finding.

A complete exobiology expedition is actually built from multiple categories:

DiscoveryScan↓Scan↓SAAScanComplete↓SAASignalsFound↓ApproachBody↓Touchdown↓Disembark↓ScanOrganic↓SellOrganicData

Only two of those are exobiology events.

Everything else is context.

That reinforces something we've been seeing throughout CARTOGRAPHER:

No gameplay loop exists in isolation.

5. SellOrganicData closes the story

This isn't just a transaction.

It's the successful completion of an exploration cycle.

That makes it both:

a gameplay eventa narrative event

ARGUS should eventually recognise that distinction.

Stage 4 Summary

✅ Journal event coverage is complete.✅ Understanding coverage is partial.✅ ScanOrganic recognised as a rich knowledge source.✅ Exobiology confirmed to depend heavily on Exploration and Travel.✅ Hybrid events identified.✅ New finding recorded: Event coverage and understanding coverage are separate measurements.

"Completeness is not measured by the number of events handled, but by the amount of understanding extracted from those events."

Phase II Stage 5: Mining & Resource Gathering

First Finding

Mining isn't actually about ore.

It's about resource acquisition.

That means the category naturally splits.

Raw Materials

Engineering materials.

Examples:

MaterialCollectedCommodities

Cargo.

Examples:

CollectCargoMiningRefinedAsteroid Knowledge

Understanding the world.

Examples:

ProspectedAsteroidAsteroidCracked

Notice...

Those are three completely different kinds of knowledge.

Finding #1

MaterialCollected is broader than mining.

We've already seen it used to infer prospecting.

But...

Materials can come from:

SRVShipSurfaceCombatMissionsSignal sources

So the event tells us:

A material was collected.

It does not tell us:

The Commander is mining.

That's an important distinction.

Mining must emerge from context, not a single event.

Finding #2

ProspectedAsteroid is rich world knowledge.

It tells ARGUS things like:

asteroid typereservesparent bodymining potential

That's knowledge about the galaxy.

Not the Commander.

Exactly like Scan.

Finding #3

Mining is another cross-category loop.

A complete mining expedition looks something like:

Travel↓ProspectedAsteroid↓Mining↓CollectCargo↓MiningRefined↓Docked↓Market

Again...

Only part of that belongs to Mining.

The rest comes from Travel, Cargo, and Stations.

We're seeing the same pattern as Exobiology.

Decisions

Required future coverageProspectedAsteroidAsteroidCrackedMiningRefinedCollectCargo

These all add meaningful understanding.

Deferred

EjectCargoCargoTransferCargoDepot

Stage 5 Summary

✅ Mining is a resource-acquisition loop, not a single activity.✅ MaterialCollected cannot identify mining by itself.✅ ProspectedAsteroid is exploration-style world knowledge.✅ Mining emerges from event sequences, not individual journal entries.✅ Another cross-category gameplay loop identified.

Phase II Stage 6: Combat

Findings

1. Combat begins before the first shot

This might be the biggest discovery of this stage.

Consider:

Interdicted

No damage.

No weapons.

No combat bond.

Yet...

Every Commander immediately understands:

"Something dangerous is about to happen."

ARGUS should too.

Threat detection begins with intent, not damage.

2. Damage is evidence, not activity

Imagine receiving:

HullDamage

By itself...

Was it:

Combat?Overheating?Collision?Planetary impact?

The event tells us damage occurred.

It does not tell us why.

Exactly like MaterialCollected didn't prove mining.

Meaning comes from surrounding evidence.

3. Combat is another activity loop

We've seen this before.

Travel↓Interdicted↓UnderAttack↓ShieldState↓HullDamage↓Bounty↓Docked

Again...

No single event defines combat.

The sequence does.

4. Combat introduces "Threat"

This is genuinely new.

Travel introduced movement.

Exploration introduced world knowledge.

Occupancy introduced presence.

Combat introduces:

Threat Assessment

That's a different kind of understanding altogether.

Decisions

Required future coverageUnderAttackShieldStateHullDamageInterdictedEscapeInterdictionInterdictionBountyFactionKillBondPVPKill

These all meaningfully improve ARGUS's understanding.

Deferred

HeatDamageFighterDestroyedCapShipBond

Working Hypothesis

Every major Elite Dangerous activity is an evidence-based loop composed of multiple journal categories. No single event should define a Commander's intent in isolation.

We've now seen that hold true for:

✅ Travel✅ Exploration✅ Exobiology✅ Mining✅ Combat

Five independent categories all point to the same conclusion.

That's the kind of pattern worth recording prominently in CARTOGRAPHER.

Stage 6 Summary

✅ Combat events inventoried.✅ Threat identified as a new form of knowledge.✅ Damage recognised as evidence rather than proof of combat.✅ Combat confirmed as another multi-stage gameplay loop.✅ Core hypothesis strengthened: intent emerges from accumulated evidence, not isolated events.

Phase II Stage 7: Trading & Economy

Findings

1. Trading is not just commerce

A cargo hold tells ARGUS something.

Not simply:

"The Commander owns 96 units of Gold."

It tells ARGUS:

The Commander is probably hauling cargo.

That's evidence toward an activity.

Again...

Not proof.

Evidence.

2. Maintenance is understanding

Consider:

Repair

That's more than paying credits.

It tells ARGUS:

previous damage has endedthe ship is combat-capable againmaintenance has occurred

Likewise:

RefuelAll

isn't just fuel.

It's the end of one operational constraint.

3. Cargo is persistent knowledge

Unlike:

MarketBuy

which is instantaneous...

Cargo

describes an ongoing state.

That's valuable.

It remains true until something changes.

Working Hypothesis Update

We now have enough evidence to refine our earlier hypothesis.

Instead of:

Activities emerge from sequences.

We can say:

Activities emerge from accumulating persistent conditions created by transitions.

That's a stronger statement.

For example:

MarketBuy↓Cargo updated↓Travel↓Docked↓MarketSell

The buy didn't make the Commander a trader.

The persistent cargo state did.

Decisions

Required future coverageCargoMarketBuyMarketSellRepairRefuelAllRefuelPartial

Deferred

BuyTradeDataBuyAmmoRestockVehicleCollectItems

Stage 7 Summary

✅ Trading analysed as a gameplay loop.✅ Cargo recognised as persistent world knowledge.✅ Maintenance recognised as operational understanding.✅ Transition vs Condition distinction discovered.✅ Activity hypothesis refined.

Phase II Stage 8: Missions & Intent

Findings

1. Missions introduce explicit intent

Everything we've analysed so far has required inference.

For example:

ProspectedAsteroid+CollectCargo+MiningRefined

We infer:

The Commander is mining.

A mission is different.

The game explicitly says:

The Commander has accepted this objective.

That's not inferred intent.

That's declared intent.

2. Missions and activities are independent

Imagine this situation:

Mission:Deliver Medicines

The Commander decides to scan biological life on the way.

Current activity:

Biological Sampling

Mission objective:

Medicine Delivery

Both are simultaneously true.

That means:

Activity ≠ Mission

Another separation emerges.

3. Completion changes context

MissionCompleted doesn't merely award credits.

It changes the Commander's purpose.

Immediately afterwards, ARGUS should recognise:

Current mission complete.

That's a world change.

Decisions

Required future coverageMissionAcceptedMissionCompletedMissionFailedMissionAbandonedMissionRedirected

Deferred

MissionProgressMissionRedirectedCargo

Stage 8 Summary

✅ Mission lifecycle analysed.✅ Missions recognised as explicit objectives rather than inferred behaviour.✅ Activity and Mission shown to be independent concepts.✅ Intent identified as a higher-order construct emerging from multiple knowledge domains.✅ Another layer of ARGUS's reasoning model revealed.

Before phase III the current major breakthroughs

Discovery 1

Observations are facts.

Examples:

FSDJumpHullDamageScanOrganicMaterialCollected

These are direct journal records.

They are not interpreted.

Discovery 2

One observation rarely explains anything.

Example:

MaterialCollected

Could mean:

MiningSRV ProspectingMission RewardCombat Loot

Meaning requires context.

Discovery 3

Understanding emerges from accumulated evidence.

Not one event.

Many.

We've now seen this repeatedly.

Discovery 4

Some knowledge persists.

Examples:

Current SystemCurrent BodyCargoMissionOccupancy

These remain true until replaced.

Discovery 5

Activities are inferred.

The journal never says:

Commander is mining.

ARGUS concludes it.

Discovery 6

Intent is inferred even later.

Examples:

Returning home.

Searching for biology.

Travelling to objective.

Escaping danger.

Intent isn't observed.

It's reasoned.

Discovery 7

Presentation is the final step.

CommanderBriefing

Voice

Overlay

These don't create truth.

They communicate it.

Commander...

If we stop there...

something beautiful appears.

First DraftJournal│▼Observation│▼Evidence│▼Knowledge│▼Understanding│▼Intent│▼Communication

Don't accept it.

Challenge it.

Phase III Stage 1: The Nature of Knowledge

1. Observations

These are raw facts.

They happen.

ARGUS doesn't choose them.

Examples:

FSDJump occurred.HullDamage occurred.MaterialCollected occurred.ScanOrganic occurred.

These are immutable historical facts.

They happened exactly once.

Question:

Can an observation ever become false?

No.

Once it happened...

It happened forever.

That's an important property.

2. State (Persistent Knowledge)

Some knowledge represents reality right now.

Examples:

Current System

Current Body

Current Vehicle

Current Mission

Current Occupancy

Current Cargo

Unlike observations...

These change.

Example:

Observation:FSDJump

↓

State:Current System = Colonia

The jump happened once.

The current system remains true until another jump.

3. Context

Commander...

This one didn't exist in my head until today.

Examples:

The Commander is on a biological world.Docking permission is active.Hostile ships nearby.This body contains biological signals.The station is under attack.

Notice something.

These aren't permanent.

They're also not instantaneous.

They're situational truths.

They exist for a while.

Then disappear.

That feels different from persistent state.

4. Understanding

This is where ARGUS begins to think.

Examples:

The Commander is exploring.

The Commander is mining.

The Commander is in combat.

The Commander is returning to sell exobiology.

None of those exist in the journal.

They're conclusions.

5. Intent

Even deeper.

Examples:

The Commander intends to reach a destination.

The Commander intends to finish a mission.

The Commander intends to escape.

The Commander intends to search this planet.

Intent predicts.

Understanding explains.

That's a very important distinction.

6. Communication

Finally...

ARGUS speaks.

Examples:

"Commander, we've entered supercruise."

"One sample remaining."

"Docking permission granted."

This layer creates no truth.

It merely expresses it.

Phase III Stage 2: Testing the Knowledge Domains

Test 1 — FSD Jump

Journal:

FSDJumpObservation

The Commander jumped.

State ChangesCurrent SystemCurrent StarCurrent AllegianceEconomySecurityPopulationCoordinatesContextIs this the destination?Is this unexplored?Is this mission related?Is there an active route?

Notice something...

Context isn't created by FSDJump.

It's created by comparing the new state with everything ARGUS already knows.

Understanding

"I've arrived in a populated high-security system."

or

"I'm still travelling."

Intent

Likely still heading toward destination.

Or...

Destination reached.

Communication

"Welcome to Shinrarta Dezhra, Commander."

Everything fits.

Test 2 — ScanOrganic

Observation:

Organic scanned.

State:

Species discovered.Progress becomes 1/3, 2/3 or 3/3.

Context:

Commander is on foot.Biological expedition active.Remaining samples?

Understanding:

Commander is conducting exobiology.

Intent:

Complete sampling.

Communication:

"One sample remaining."

Again...

Nothing feels forced.

Test 3 — Docking Granted

Observation:

Permission granted.

State?

Interesting...

Maybe none.

Unless we explicitly track:

DockingPermission = Active

Do we need to?

The Gain Test.

What does ARGUS gain?

If knowing permission expires changes behaviour...

then yes.

Otherwise...

Observation alone may be enough.

That's still an open question.

Test 4 — No Biology

Observation:

SAASignalsFound

State:

Biological Signals = 0

Context:

Current body has nothing worth sampling.

Understanding:

Don't waste time landing.

Intent:

Continue journey.

Communication:

None.

Or perhaps:

"Nothing of biological interest here."

Again...

Everything fits.

Test 5 — Silence

This is the difficult one.

Nothing happens.

Literally nothing.

Observation?

No.

State?

Unchanged.

Context?

Maybe.

Understanding?

Maybe.

Example:

Twenty-five minutes.

Still no destination.

Still no combat.

Still no docking.

ARGUS may conclude:

"The Commander appears to be cruising."

Notice...

The model still works.

It simply reasons from unchanged state.

Stage 2 Knowledge Validation

Concept 1 — Occupancy

Examples:

In ShipIn SRVOn FootApex TaxiMulticrewWhat creates it?EmbarkDisembarkLaunchSRVDockSRVLoadGameWhere does it live?

State

Occupancy is true until another event changes it.

What does ARGUS gain?

A huge amount.

Occupancy determines:

Available actionsAvailable speechAvailable gameplay loops

For example:

In Ship

means:

No exobiology sampling.

On Foot

means:

Exobiology becomes possible.

When does it change?

Only when another occupancy event occurs.

Verdict:

✅ Fits perfectly.

Concept 2 — Current Body

Created byFSDJumpLocationApproachBodyTouchdownLoadGameLives in

State

ARGUS gains

Everything becomes location-aware.

Species.

Gravity.

Signals.

Settlements.

Landing.

Mission context.

Changes when

Another body becomes current.

Verdict

✅ State.

Concept 3 — Threat

Here's where it gets interesting.

Created by

Not one event.

Evidence.

Examples:

UnderAttackInterdictedHullDamageShieldStateLives in

Not State.

Not Observation.

I'd argue:

Context.

Threat exists while the situation exists.

ARGUS gains

Should speech become urgent?

Should casual chatter stop?

Should priorities change?

Absolutely.

Changes when

Threat disappears.

Verdict

✅ Context.

Concept 4 — Biological Signals

Created by

SAASignalsFound

Lives in

Initially...

State

The body has biological signals.

That's a fact.

Context

If the Commander is currently orbiting that body...

it becomes relevant.

ARGUS gains

Whether landing is worthwhile.

Changes when

Current body changes.

Verdict

State → contributes to Context.

Excellent.

Concept 5 — Mission

Created by

MissionAccepted

Lives in

State

Mission exists.

Context

Mission becomes relevant depending on:

locationdestinationcargoactivityARGUS gains

Purpose.

Changes when

Completed.

Failed.

Abandoned.

Redirected.

phase III Stage 2 Findings

Finding 1 — State exists to preserve future value.

Not every journal event deserves memory.

ARGUS should retain only information that improves future understanding, reasoning, or communication.

Examples include:

Current SystemCurrent BodyOccupancyCurrent MissionExobiology Progress

Conversely, events that have no lasting impact may remain observations without becoming persistent state.

Finding 2 — Context is derived, not stored.

Context is not an independent body of knowledge.

It is produced from:

Current StateRecent Observations

Context answers a different question than State.

State asks:

What is currently true?

Context asks:

What currently matters?

The same piece of State may or may not contribute to Context depending on the Commander's situation.

Finding 3 — The Gain Test

Every new piece of knowledge must answer one question before it becomes part of ARGUS.

What does ARGUS gain by knowing this?

If retaining that information cannot improve future understanding, reasoning, or communication, it should not become persistent state.

This principle provides a consistent filter against unnecessary complexity and feature creep.

Commander...

Read those three findings.

Notice something?

There isn't a single mention of:

C#CommanderBriefingServiceElite Dangerous journal eventsClassesProperties

They're completely implementation-independent.

That's exactly what we were hoping to achieve.

Where I think we're heading next

I don't think we need to invent more domains yet.

Instead, we should challenge the ones we already have with the hardest concepts we've encountered.

I'd pick these next because they're the least obvious:

Destination (Current destination vs intended destination)Activity (Mining, Combat, Exploration, etc.)Intent (The highest-level reasoning we've discussed)

Those three are interesting because they aren't directly written into the journal. They emerge from everything below them.

If they fit cleanly into the model we've built, then I think we'll know the architecture is holding together.

Phase III — Stage 3 Understanding vs Intent

Test Case 1

Commander is collecting exobiology samples.

Understanding

The Commander is performing Exobiology.

Intent

The Commander intends to complete the biological survey.

Different?

I think so.

One describes the present.

One predicts the future.

Test Case 2

Commander is travelling.

Understanding:

Travelling.

Intent:

Reach Colonia.

Again...

Those aren't the same.

Test Case 3

Commander is in combat.

Understanding:

Combat.

Intent:

Could be:

EscapeDestroy targetProtect ally

The journal doesn't tell us.

ARGUS has to infer it.

Why this matters

If we separate these correctly...

ARGUS gains something very powerful.

It stops merely narrating.

It starts anticipating.

Not by guessing wildly, but by making the most reasonable prediction from everything it knows.

That's a crew member's job.

Today's checkpoint

We've now earned these architectural principles:

✅ The Gain Test✅ State preserves future value.✅ Context is derived, not stored.✅ State answers "What is true?"✅ Context answers "What matters right now?"

Phase III — Classification Stage 1: Final Knowledge Model

Earlier investigation proposed four event classifications:

World StateProcedural StateObservationPresentation

Further analysis showed that this mixed together two different concerns:

What kind of information an event provides.What ARGUS eventually does with that information.

The classification has therefore been refined.

ARGUS's final conceptual knowledge flow is:

Observation↓State↓Context↓Understanding↓Intent↓Communication

A journal event always begins as an Observation.

It may then:

change persistent State;contribute temporary evidence to Context;support an Understanding;strengthen or weaken an inferred Intent;result in Communication;or produce no further value and be discarded.Observation

An Observation is an authoritative report that something occurred.

Journal events enter ARGUS as observations.

Examples include:

a jump completed;cargo was collected;hull damage occurred;an organic sample was scanned;docking permission was granted.

An observation describes an occurrence.

It does not automatically explain its meaning.

For example:

HullDamage

proves that damage occurred.

It does not prove:

Combat

The cause must be determined from surrounding evidence.

State

State is retained knowledge describing what is currently true.

State persists until another observation changes, replaces, clears, or invalidates it.

Examples include:

current system;current body;Commander occupancy;cargo contents;active missions;biological sampling progress;ship condition.

Not every observation should become State.

Information should only be retained when it provides future value to ARGUS's understanding, reasoning, or communication.

This is the Gain Test:

What does ARGUS gain by remembering this?

If retaining the information provides no future value, the observation does not need to become persistent State.

Context

Context is the currently relevant subset of State, recent observations, and surrounding conditions.

State answers:

What is true?

Context answers:

What matters right now?

Context is derived rather than independently stored as authoritative truth.

For example:

Cargo remains part of State while the Commander is under attack.

However, during the immediate threat, that cargo may not be part of the most relevant Context.

Context may change even when State does not.

Time, silence, event order, and the absence of expected observations may all affect what currently matters.

Understanding

Understanding is ARGUS's interpretation of what the available evidence means.

Examples include:

the Commander is travelling;the Commander is conducting biological sampling;the ship is currently threatened;this body has no biological landing value;a mining expedition has ended.

Understanding is not a direct copy of an event name.

It emerges from observations interpreted against State and Context.

Where evidence is insufficient, Understanding must remain unknown or incomplete.

Intent

Intent describes the larger objective the Commander appears to be pursuing.

Intent may be:

declared explicitly, such as through an accepted mission;inferred from accumulated evidence;temporarily uncertain;replaced as the Commander's behaviour changes.

Activity and Intent are not the same.

For example:

Activity: Biological SamplingIntent: Complete a biological survey

Or:

Activity: CombatIntent: Escape

The same activity may support several possible intents.

ARGUS must preserve uncertainty rather than invent certainty.

Communication

Communication is the presentation of selected understanding through:

voice;overlay;Mission Control;future presentation surfaces.

Communication is not automatic.

An observation may change State and improve Understanding without producing anything visible or spoken.

The decision to communicate depends on factors such as:

relevance;urgency;confidence;novelty;interruption cost;duplication;Commander preference.

Presentation communicates ARGUS's conclusions.

It must never create gameplay understanding independently.

Relationship to Earlier Classifications

The earlier concepts remain useful, but they now fit inside the refined model.

World State

Becomes part of:

StateProcedural State

May become temporary State when later reasoning benefits from remembering it.

Examples might include active docking permission or an FSD countdown.

If no future value exists, it remains only an Observation.

Presentation

Becomes:

Communication

Presentation is an output responsibility, not a category of journal knowledge.

Observation

Remains the authoritative starting point of the model.

Stage 1 Decision

The authoritative CARTOGRAPHER knowledge model is:

Observation↓State↓Context↓Understanding↓Intent↓Communication

Events are not permanently assigned to only one stage.

Each event begins as an Observation and may influence several later stages depending on the information it contains and the value ARGUS gains from retaining or interpreting it.

Phase III — Stage 2

Event Trace Validation

Instead of asking:

"Where does this event belong?"

We ask:

"How does this event move through the model?"

Think of it as tracing a drop of water through a pipe.

Validation 1 — FSDJumpJournal Event─────────────FSDJump

↓

Observation

ARGUS observes:

A hyperspace jump completed.

↓

State

Updates:

Current SystemStarCoordinatesEconomyGovernmentSecurityPopulationAllegiance

↓

Context

Derived questions:

Destination reached?Route complete?Mission destination?Exploration continues?Still travelling?

↓

Understanding

Examples:

Commander has arrived.Commander is travelling.Commander has entered inhabited space.Commander remains on expedition.

↓

Intent

Possible:

Continue travelling.Begin exploration.Dock.Complete mission.

↓

Communication

Examples:

"Welcome to Shinrarta Dezhra."

or

"Destination reached."

Notice something.

The jump itself never says:

"Travelling."

That was inferred.

Validation 2 — ScanOrganic

Observation

↓

Organic sample scanned.

↓

State

Updates:

SpeciesSample progress

↓

Context

Commander is on foot.Biological survey underway.Samples remaining.

↓

Understanding

Commander is conducting exobiology.

↓

Intent

Complete the survey.

↓

Communication

"Second sample collected."

or

"One sample remaining."

Again...

Nothing in the journal literally says:

Biological Survey.

That is understanding.

Validation 3 — MissionAccepted

Observation

↓

Mission accepted.

↓

State

Stores:

MissionDestinationRewardObjectives

↓

Context

Mission now influences:

NavigationCargoFuture activity

↓

Understanding

Commander has a contractual objective.

↓

Intent

Complete mission.

↓

Communication

"Mission accepted."

Validation 4 — HullDamage

This one's interesting.

Observation

↓

Hull damage occurred.

↓

State

Updates:

Hull integrity

↓

Context

Questions:

Was this:

Combat?Crash?Heat?Neutron star?

↓

Understanding

If supported by surrounding evidence:

Commander is under attack.

Otherwise:

Commander suffered damage.

↓

Intent

May become:

EscapeRepairContinue combat

↓

Communication

Urgent warnings.

Commander...

Look at these four.

They're completely different journal events.

Yet they all follow exactly the same pipeline.

That's what we wanted.

Not because we forced them to...

Because the model naturally accommodates them.

New Rule (I think this deserves to be written down)

Events are not classified into a single category.

They flow through the knowledge model.

An event begins as an Observation and may contribute to State, Context, Understanding, Intent, and Communication depending on the information it carries.

Stage 3 — Separating Understanding from Intent

Let's define them by asking different questions.

Understanding asks:

"What best explains the Commander's current situation?"

Examples:

TravellingMiningBiological SamplingDockingExploringFighting

Understanding is always about now.

Intent asks:

"What is the Commander trying to achieve?"

Examples:

Reach ColoniaFinish the surveyEscape combatSell cargoComplete a missionGather engineering materials

Intent is about direction.

Already they feel different.

Let's prove it.

Example 1

Commander is flying in supercruise.

Understanding:

Travelling.

Intent?

Impossible to know.

Could be:

StationPlanetFleet CarrierMissionEngineer

So...

Understanding exists.

Intent is Unknown.

That's perfectly acceptable.

Example 2

Commander scans a second biological sample.

Understanding:

Biological Sampling.

Intent:

Complete survey.

Confidence?

Very high.

Example 3

Commander jumps systems.

Understanding:

Travelling.

Intent?

Still unknown.

Unless...

Current route ends.

Mission target reached.

Known destination.

Then confidence rises.

Example 4

Commander is taking hull damage.

Understanding:

Ship is under threat.

Intent?

Maybe:

Escape.

Fight.

Protect someone.

No evidence yet.

Remain unknown.

Commander...

I think we've just found something very important.

Intent should NEVER be mandatory.

Understanding should.

Intent shouldn't.

ARGUS is allowed to say:

"I understand what's happening."

without saying:

"I know why."

That makes it humble.

It avoids fake intelligence.

I think this is the last "big" architectural insight I'd want in CARTOGRAPHER.

Not because "confidence scores" are trendy—they're not.

Because they answer a question we've been dancing around since day one:

What should ARGUS do when the evidence isn't conclusive?

The answer isn't "guess."

The answer is:

Represent uncertainty.

That single principle will keep ARGUS honest, believable, and surprisingly human.

CARTOGRAPHER Version 1.0

This document establishes the conceptual architecture by which ARGUS interprets Elite Dangerous journal information.

It defines the principles governing observation, memory, reasoning, and communication.

Future revisions should be driven by implementation experience rather than speculation.

Changes should clarify the model rather than increase its complexity.

Version 1.0 is considered complete when the architecture can consistently explain existing journal events and support future gameplay systems without requiring structural redesign.