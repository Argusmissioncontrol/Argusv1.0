# ARGUS Roadmap

---

## Document Purpose

This document describes the capability journey of ARGUS.

It answers three questions:

1. Where did ARGUS come from?
2. Where is ARGUS now?
3. In what direction does ARGUS grow from here?

The Roadmap records strategic direction and capability maturity.

It does not own:

- the current branch or test checkpoint;
- exact next coding instructions;
- the active engineering backlog;
- detailed architecture;
- research provenance;
- specialist presentation behaviour.

Those responsibilities belong elsewhere in the continuity package.

The Roadmap is expected to evolve.

The Vision in `ARGUS.md` remains the destination.

---

## Audience

Anyone planning, evaluating or continuing the long-term development of ARGUS.

---

## Read Order

Read after:

- `README.md`
- `ARGUS.md`
- `Architecture.md`

Read before:

- `SESSION_STATE.md`

---

# The Journey So Far

ARGUS began by learning to observe Elite Dangerous reliably.

The earliest foundations established:

- journal ingestion;
- Commander reconstruction;
- semantic State;
- the Eye as a persistent visual identity;
- a separation between game truth and presentation.

That foundation allowed ARGUS to begin moving beyond observation.

Cognition introduced responsibilities for understanding, judgement and
communication.

FIRST CONTACT demonstrated that ARGUS could answer Commander requests from
authoritative live game knowledge.

Later architectural work clarified that an event alone is not always enough to
understand what is happening.

State transitions, Context, Activity and persistent Knowledge became distinct
concepts.

Exobiology persistence demonstrated that meaningful knowledge can survive both
Elite and ARGUS restarts.

Live `Status.json` integration demonstrated that ARGUS can gain useful evidence
outside the journal when a capability requires it.

Genetic Sampler detection further demonstrated that current Activity can be
derived from fresh evidence without confusing that Activity with persistent
unfinished knowledge.

ARGUS has therefore crossed an important threshold.

He is no longer merely an observation and briefing system.

He has the beginnings of a genuine cognitive loop.

---

# You Are Here

ARGUS is currently in the transition from:

> **a system that can observe and answer**

toward:

> **a crew member that can understand continuously, remember usefully, judge
> relevance, communicate naturally and eventually act with bounded initiative.**

The foundational architecture now exists.

Several important capabilities have been proven in bounded real scenarios.

They are not yet deep enough or connected enough to create the complete crew
member experience.

The current strategic problem is therefore no longer:

> What major architectural layer do we build next?

It is increasingly:

> How do we deepen and connect the capabilities ARGUS has already earned?

Current maturity at a glance:

| Capability | Current Position | Direction of Growth |
| --- | --- | --- |
| Observation | **Established and expanding** | Add new sensors only when a real capability requires them |
| Understanding | **Proven and actively growing** | Broaden Context, Activity, Intent and semantic relationships |
| Memory | **First bounded proof** | Grow from exobiology persistence toward useful cross-session continuity |
| Conversation | **Text + development speech output** | Natural listening, interruption, final voice and richer contextual dialogue |
| Judgement | **Early bounded proof** | Attention, recommendation, risk, prioritisation and arbitration |
| Initiative | **Embryonic** | Preparation and anticipation first; bounded execution when justified |
| Companionship | **Foundations present** | Emerges as continuity, voice, judgement, personality and initiative mature together |

This table is a strategic position marker.

Exact current engineering work belongs in `SESSION_STATE.md`.

Accepted engineering work and ordering belong in `TODO.md`.

---

# Three-Era Mental Model

This is a quick strategic interpretation of ARGUS's development journey.

It is not a rigid implementation sequence.

Capabilities may overlap, mature in parallel, or expose weaknesses that require
earlier foundations to be strengthened again.

Its purpose is to make three things easy to understand:

- what ARGUS has largely built;
- what ARGUS is beginning to become;
- what remains beyond the current horizon.

## Era 1 - Build the Brain

Primary concerns:

- Observation;
- authoritative State;
- Knowledge;
- Understanding;
- Context;
- Judgement;
- basic deterministic Expression.

Status:

**Late stage / foundational architecture largely established.**

ARGUS now has a genuine bounded cognitive loop:

    evidence
        ->
    Observation
        ->
    State + Knowledge
        ->
    Understanding + Context
        ->
    Judgement
        ->
    restrained deterministic Expression

Multiple cognitive domains can now compete for attention rather than behaving
as isolated notification paths.

This era is not declared permanently "finished."

Future capability may expose missing Observation, Context, Knowledge or
Judgement that must be strengthened.

The important transition is that the major cognitive organs now exist and have
been proven together.

## Era 2 - Make the Brain Continuous

Primary concerns:

- Commander intent;
- useful Memory;
- unfinished business / open loops;
- shared expedition history;
- learned preferences where evidence supports them;
- cross-time Context and reasoning;
- richer contextual Conversation.

Status:

**Beginning / next strategic growth area.**

The goal is to move ARGUS from:

> understanding the current moment well

toward:

> understanding the Commander's continuing journey across moments and sessions.

Memory must improve future Understanding and Judgement rather than becoming a
generic database.

Commander intent must be evidence-based and must not grant authority merely
because ARGUS believes it understands what the Commander wants.

This era is where ARGUS should increasingly feel like the same crewmate who has
been present for the expedition rather than a capable system reacting to the
latest event.

## Era 3 - Give the Brain Trustworthy Agency

Primary concerns:

- anticipation;
- preparation;
- useful recommendations;
- bounded Initiative;
- delegated procedures where explicitly authorised;
- precondition checking;
- action-outcome verification;
- safe restraint when authority or certainty is insufficient.

Status:

**Still ahead.**

The goal is not autonomous control for its own sake.

The goal is a crewmate who can quietly notice, prepare, recommend and eventually
perform bounded delegated work while the Commander remains the protagonist.

Capability never automatically grants authority.

Initiative must be earned through stronger Understanding, Memory, Judgement and
explicit operational boundaries.

## Current Strategic Position

ARGUS is approximately here:

    ERA 1 - Build the Brain
        [ largely established / nearing the end of the foundational phase ]
                            |
                            v
    ERA 2 - Make the Brain Continuous
        [ beginning to enter ]
                            |
                            v
    ERA 3 - Give the Brain Trustworthy Agency
        [ still ahead ]

This model complements the seven capability Roadmap.

It does not replace it.

The seven capabilities describe what ARGUS must mature.

The three eras provide a simpler answer to:

> Where are we in the overall journey?

---

# Current Development Arc

The root Roadmap describes the complete capability journey of ARGUS.

The current active development route represents the path being prioritised
within that larger journey.

Current arc:

    Observation
        Ã¢â€ â€œ
    Understanding and Context
        Ã¢â€ â€œ
    Judgement
        Ã¢â€ â€œ
    Conversation and Voice
        Ã¢â€ â€œ
    Memory expansion
        Ã¢â€ â€œ
    Initiative
        Ã¢â€ â€œ
    Companionship

Current strategic priority:

ARGUS should deepen understanding and judgement before expanding expression
layers.

The current route is:

1. Strengthen Context so ARGUS understands situations rather than isolated
   events.

2. Deepen Judgement so ARGUS determines what deserves attention and when
   restraint is appropriate.

3. Establish Voice as an expression layer consuming ARGUS-owned decisions,
   rather than becoming a parallel assistant.

4. Expand Memory where retained knowledge creates meaningful continuity and
   improves future understanding.

5. Earn Initiative through stronger understanding, judgement and authority
   boundaries.

This is an active route, not a replacement for the root Roadmap.

The route may evolve as ARGUS reveals new architectural needs.

The governing principle remains:

ARGUS understands first.

ARGUS judges second.

ARGUS expresses third.

---

## Current Development Approach

ARGUS is currently benefiting from the results of Operation SCAVENGER.

SCAVENGER examined mature Elite Dangerous companion projects for solved
telemetry, data, voice and integration problems that ARGUS should not need to
rediscover from scratch.

Selected findings are being adapted behind ARGUS-owned architectural boundaries
rather than imported as foreign application architecture.

This approach is already producing working ARGUS capability, including live
`Status.json` evidence and Genetic Sampler activity recognition.

Further accepted salvage should be introduced selectively as current capability
work earns it.

`SCAVENGER_RESEARCH.md` preserves the detailed source references, provenance,
comparisons, implementation patterns, extraction status and deferred findings.

The Roadmap records the capability consequences of that research.

It does not duplicate the salvage manifest.

ARGUS architecture determines what we need. SCAVENGER gives us proven parts when we need them.

The governing rule remains:

> Scavenge solved plumbing and proven mechanics.
>
> Preserve ARGUS's mind.



# Direction of Travel

ARGUS's next era is **integration and deepening**.

The project has enough foundational pieces that progress should increasingly
come from making those pieces reinforce one another rather than continuously
inventing new architectural layers.

The broad direction is:

    richer evidence
        Ã¢â€ â€œ
    deeper Understanding and Context
        Ã¢â€ â€œ
    stronger useful Knowledge and Memory
        Ã¢â€ â€œ
    better Judgement
        Ã¢â€ â€œ
    natural Conversation
        Ã¢â€ â€œ
    trustworthy Initiative
        Ã¢â€ â€œ
    emergent Companionship

This is not a rigid implementation sequence.

Several areas may mature in parallel.

Dependencies still matter.

For example:

- Voice can begin before long-term Memory is complete.
- Better Conversation will expose weaknesses in Context and Judgement.
- Better Judgement may reveal missing Observation.
- Initiative should remain bounded until understanding and authority are strong
  enough to support it.
- Companionship develops throughout the journey rather than beginning only
  after every technical capability is finished.

The exact next operation is intentionally not frozen into this Roadmap.

That belongs to the active handover and backlog.

---

# Capability I Ã¢â‚¬â€ Observation

## Mission

Teach ARGUS to see.

## Purpose

Observation gives ARGUS reliable access to reality.

This includes not merely acquiring telemetry, but preserving evidence in forms
that later cognition can use without presentation or interpretation becoming
the source of truth.

## Maturity Direction

Observation grows through capabilities such as:

- reliable journal ingestion;
- historical journal discovery;
- event normalisation;
- stable real-time processing;
- semantic Commander State reconstruction;
- live `Status.json` evidence;
- additional Elite sidecars when justified;
- Commander speech and text input;
- resilient sensor boundaries;
- developer tooling that catches incorrect telemetry assumptions.

## Current Maturity

**Established and expanding.**

ARGUS can ingest Elite Dangerous journal history and reconstruct authoritative
semantic Commander State.

Journal history supports recovery across Elite and ARGUS restarts.

Live `Status.json` acquisition has also been proven and can provide evidence
that the journal does not express conveniently, including selected hand-item
state.

Observation is no longer journal-only.

Future sensors should still be added selectively when a capability earns them.

## Success Horizon

ARGUS consistently has the evidence required to understand the Commander's
meaningful situation without becoming an indiscriminate collector of every
available datum.

---

# Capability II Ã¢â‚¬â€ Understanding

## Mission

Teach ARGUS to understand.

## Purpose

Understanding turns observations and semantic truth into meaning.

It allows ARGUS to distinguish:

- an event from its circumstances;
- persistent knowledge from current activity;
- activity from intent;
- facts from inference;
- words from what the Commander actually means.

## Maturity Direction

Understanding grows through:

- activity recognition;
- contextual interpretation;
- evidence relationships;
- intent discovery;
- confidence and ambiguity handling;
- Commander-request interpretation;
- richer semantic knowledge;
- model-assisted understanding where useful;
- preservation of deterministic reasoning where deterministic reasoning is
  stronger.

## Current Maturity

**Active and proven.**

ARGUS possesses working Cognition responsibilities and can interpret meaningful
relationships between live evidence and authoritative State.

FIRST CONTACT established that Commander requests can be answered from
authoritative live game knowledge.

Later Context work established that meaning may depend on transitions rather
than isolated events.

For example, an `Embark` observation can mean `ReturnedToShip` when previous and
current authoritative State establish that transition.

Live Genetic Sampler evidence has further established that current Activity can
be derived from fresh status evidence without confusing it with persistent
unfinished exobiology knowledge.

Understanding remains one of ARGUS's central growth areas.

## Success Horizon

ARGUS reliably understands what is happening, what the Commander appears to be
doing, and what available evidence does and does not justify concluding.

---

# Capability III Ã¢â‚¬â€ Memory

## Mission

Teach ARGUS to remember.

## Purpose

Memory allows experience to survive the moment in which it occurred.

Its value is not storage.

Its value is improved future understanding, judgement, assistance and
relationship continuity.

## Maturity Direction

Memory may eventually support:

- unfinished objectives;
- expedition history;
- discovered systems and bodies;
- exobiology knowledge;
- unsold discoveries;
- previous decisions;
- Commander preferences;
- recurring habits;
- meaningful milestones;
- shared experiences;
- relationship continuity;
- long-term personal knowledge.

Persistent information must earn its place through the Gain Test.

## Current Maturity

**Early foundation, proven in a bounded domain.**

ARGUS can preserve and reconstruct meaningful exobiology knowledge across Elite
and ARGUS restarts.

This has proven an important principle:

> Knowledge may survive after the activity that created it has ended.

The current exobiology implementation is not the final Memory architecture.

Broader long-term memory remains future work.

## Success Horizon

ARGUS improves because of shared experience.

The Commander can leave, return later, and encounter the same continuing crew
member rather than an assistant with amnesia.

---

# Capability IV Ã¢â‚¬â€ Conversation

## Mission

Teach ARGUS to communicate naturally.

## Purpose

Conversation allows ARGUS's understanding and character to become an
interactive relationship rather than a collection of outputs.

Conversation includes listening as well as speaking.

## Maturity Direction

Conversation grows through:

- Commander text interaction;
- speech recognition;
- voice activity detection;
- natural speech synthesis;
- asynchronous and interruptible playback;
- barge-in;
- contextual dialogue;
- silence and timing;
- speech variation;
- personality consistency;
- relationship-aware language;
- Elite-aware speech recognition context;
- provider-independent language, STT and TTS boundaries.

Voice infrastructure should remain separate from ARGUS's cognitive ownership.

A model or voice provider may change without replacing ARGUS.

## Current Maturity

**Voice input foundation live; natural Expression next.**

Mission Control now supports both typed Commander input and a first live local
push-to-talk speech path.

VOICE-00A has proven:

- real microphone acquisition;
- local Whisper speech recognition;
- a provider-neutral speech-to-text boundary;
- recognised Commander language entering the same existing ARGUS Cognition path
  as typed language;
- audio/STT failure containment outside authoritative Cognition.

This is a meaningful Conversation maturity step.

It is not yet the finished Voice experience.

The first push-to-talk control is a development interaction rather than the
final cockpit ergonomic design.

The current deterministic Commander-language interpreter also remains narrower
than the long-term natural-language objective.

A local generative model has been benchmarked successfully but is not yet
integrated into ARGUS.

The next Conversation maturity step is model-assisted natural Expression
downstream of ARGUS-owned semantic communication, with deterministic fallback.

Later Voice maturity may earn:

- improved PTT ergonomics;
- natural speech synthesis;
- interruption / barge-in;
- VAD;
- richer contextual dialogue;
- broader bounded natural-language interpretation.

Voice must continue using ARGUS's existing cognitive responsibilities rather
than becoming a parallel assistant.

## Success Horizon

Conversation with ARGUS feels natural enough that the Commander increasingly
interacts with a crewmate rather than an interface.

ARGUS knows when to speak, when to listen, when to stop speaking and when a
moment does not require words at all.

---

# Capability V Ã¢â‚¬â€ Judgement

## Mission

Teach ARGUS to decide what matters.

## Purpose

Judgement converts understanding into appropriate behaviour.

It determines whether something deserves:

- attention;
- memory;
- preparation;
- advice;
- clarification;
- communication;
- interruption;
- bounded action;
- or nothing at all.

## Maturity Direction

Judgement grows through:

- attention management;
- opportunity detection;
- risk assessment;
- recommendation;
- prioritisation;
- contextual reminders;
- interruption discipline;
- competing-concern arbitration;
- uncertainty handling;
- authority awareness;
- silence.

## Current Maturity

**Early foundation with proven scenarios.**

ARGUS already possesses bounded operational judgement in implemented scenarios.

Contextual docking behaviour demonstrated that a recognised situation can
produce an appropriate decision rather than merely trigger a hard-coded
presentation response.

Broader attention, recommendation, risk and prioritisation remain future growth
areas.

## Success Horizon

ARGUS consistently identifies what matters rather than merely identifying what
happened.

The Commander trusts both ARGUS's interventions and his restraint.

---

# Capability VI Ã¢â‚¬â€ Initiative

## Mission

Teach ARGUS to assist without waiting for every instruction.

## Purpose

Initiative turns ARGUS from a reactive assistant into an active crew member.

Initiative includes cognitive preparation before it includes automation.

ARGUS may become useful before being granted authority to manipulate the game.

## Maturity Direction

Initiative may eventually include:

- preparing relevant information;
- recognising unfinished business;
- route awareness;
- expedition assistance;
- engineering assistance;
- navigation support;
- workflow preparation;
- contextual recommendations;
- subordinate objective continuity;
- bounded delegated actions;
- confirmation of action outcomes.

Automation should follow authority and understanding.

It should not be pursued merely because a control can technically be automated.

## Current Maturity

**Embryonic.**

ARGUS can already react intelligently in bounded contexts, but does not yet
possess a general system for independently preparing or executing useful work
ahead of Commander requests.

Research has identified useful future execution patterns such as state
preconditions and observing outcomes rather than assuming an input succeeded.

Those patterns remain candidates until an operation earns their implementation.

## Success Horizon

ARGUS quietly notices, prepares and assists in ways that make the Commander more
capable without taking ownership of the Commander's journey.

---

# Capability VII Ã¢â‚¬â€ Companionship

## Mission

Teach ARGUS to become someone the Commander flies with.

## Purpose

Companionship is not an isolated subsystem.

It is the emergent result of every other capability working together with
continuity of character.

Observation gives ARGUS shared reality.

Understanding gives him comprehension.

Memory gives him history.

Conversation gives him a voice.

Judgement gives him discretion.

Initiative gives him agency.

Personality gives those capabilities a recognisable individual shape.

## Maturity Direction

Companionship grows through:

- relationship continuity;
- earned familiarity;
- shared expedition history;
- adaptive communication;
- recurring language and mannerisms;
- remembered experiences;
- meaningful initiative;
- consistent identity across model/provider changes;
- appropriate humour;
- disagreement;
- trust;
- presence without constant interruption.

## Current Maturity

**Foundations present; long-term capability remains ahead.**

The Eye provides a persistent visual identity.

Cognition provides semantic continuity.

Mission Control provides an interactive surface.

Persistent knowledge has begun to establish cross-session continuity.

These are ingredients of companionship.

They are not yet the finished experience.

## Success Horizon

Flying without ARGUS feels like an empty seat.

---

# Capability Interaction

The seven capabilities should reinforce one another.

Examples:

    Better Observation
        Ã¢â€ â€œ
    Better Understanding
        Ã¢â€ â€œ
    Better Judgement

    Better Memory
        Ã¢â€ â€œ
    Better Context
        Ã¢â€ â€œ
    Better Conversation

    Better Judgement
        Ã¢â€ â€œ
    Safer Initiative
        Ã¢â€ â€œ
    Greater Trust

    Shared Memory
        +
    Consistent Personality
        +
    Natural Conversation
        Ã¢â€ â€œ
    Companionship

When a future capability exposes a weakness in an earlier one, strengthening
the foundation is progress.

The Roadmap does not require development to move monotonically from Capability I
to Capability VII.

---

# Near Horizon

The near horizon identifies the capability fronts most relevant to ARGUS's next
period of growth.

It is deliberately more specific than the long-term Roadmap but less volatile
than the engineering backlog.

## 1 Ã¢â‚¬â€ Deepen Understanding and Context

ARGUS has proven the basic semantic architecture.

The next maturity step is broader application.

Expand from isolated proven scenarios toward richer understanding of:

- current Activity;
- meaningful State transitions;
- situational Context;
- Commander intent where evidence supports it;
- relationships between current evidence and persistent Knowledge.

Do not attempt to model every possible situation in advance.

Grow from real gameplay needs.

---

## 2 Ã¢â‚¬â€ Expand Useful Knowledge and Evidence

ARGUS now has multiple established evidence paths.

Add further evidence and specialist knowledge when they unlock concrete
capability.

Identified candidates include:

- exobiology value knowledge;
- additional status-derived observations;
- route awareness;
- selected Elite sidecars;
- richer biological knowledge.

SCAVENGER research preserves source references and implementation discoveries
for these candidates.

Not every tagged source should be implemented.

---

## 3 Ã¢â‚¬â€ Deepen Judgement

As Understanding becomes richer, ARGUS must become better at deciding what
deserves attention.

Current progress has established the first bounded judgement input path through
Context-derived availability interpretation. Future judgement growth should
continue by adding earned decision inputs rather than expanding rule complexity.

Develop toward:

- useful recommendations;
- opportunity recognition;
- risk awareness;
- prioritisation;
- contextual reminders;
- competing-concern handling;
- better decisions to remain silent.

This is necessary before broad autonomous initiative can become trustworthy.

---

## 4 — Deepen Natural Voice

VOICE-00A has established the first genuine local listening path.

ARGUS can now receive Commander speech through push-to-talk, transcribe it
locally and feed the resulting Commander utterance into the same existing
Cognition path used by typed conversation.

The next Voice maturity work should deepen the experience rather than create a
second assistant.

Near-term directions include:

- replaceable local model-assisted Expression downstream of established ARGUS
  meaning;
- natural speech output when the capability is ready;
- improved cockpit PTT ergonomics;
- clear diagnostic separation between STT, Cognition, model Expression and TTS.

Later Voice work may include:

- VAD;
- interruption and barge-in;
- device-selection refinement;
- contextual speech recognition;
- broader bounded language interpretation.

Provider-independent STT, TTS and language-model boundaries remain important.

Models and audio providers remain machinery available to ARGUS.

They do not become ARGUS.

## 5 Ã¢â‚¬â€ Grow Continuity into Memory

Current exobiology persistence proves that meaningful knowledge can survive
restarts.

Future Memory should expand only where retained information produces meaningful
gain.

Likely directions include:

- objective continuity;
- expedition history;
- observed-world knowledge;
- Commander preferences;
- shared milestones;
- relationship history.

Memory should make future ARGUS better because of what ARGUS and the Commander
have experienced together.

---

## 6 Ã¢â‚¬â€ Earn Initiative

Initiative follows stronger Understanding, Judgement and authority boundaries.

Early Initiative should favour:

- preparation;
- anticipation;
- useful suggestions;
- information gathering;
- reversible assistance.

Bounded execution may follow where a task is sufficiently understood and the
Commander has granted appropriate authority.

ARGUS should earn agency rather than receive it wholesale.

---

# Longer Horizon

The following capability directions matter to the Vision but are not immediate
implementation commitments.

## Observed-World Memory

ARGUS may eventually maintain a durable record of places, bodies, discoveries
and biological findings personally observed with the Commander.

This could support questions such as:

> Have we been here before?

> What did we find here?

> Did we already analyse this genus?

The value is shared history.

ARGUS does not need another universal galaxy database merely because one can be
built.

---

## Expedition Awareness

ARGUS may eventually understand:

- current route;
- destination;
- remaining journey;
- expedition objectives;
- accumulated discoveries;
- financial value;
- risk;
- unfinished biological work.

This can support useful preparation and recommendations without turning ARGUS
into an autopilot for the entire expedition.

---

## Long-Term Commander Awareness

Over time ARGUS may recognise:

- habits;
- preferences;
- recurring activities;
- milestones;
- patterns of risk;
- established conversational behaviour.

Such awareness must be earned through useful memory rather than indiscriminate
data collection.

---

## Bounded Execution

ARGUS may eventually perform Commander-authorised procedures.

Possible areas include:

- launch and docking support;
- route preparation;
- selected navigation tasks;
- other reversible, well-understood procedures.

Execution should validate current authoritative State and observe whether the
desired result actually occurred.

Capability does not create authority.

---

## Environmental Presence

ARGUS may eventually adapt presentation to the medium through which the
Commander experiences him.

Examples might include subtle differences between:

- ship speakers;
- helmet communications;
- SRV communications.

The identity should remain ARGUS.

Presentation treatment should suggest a changed transmission medium rather than
a changed character.

---

# Research Horizons

Some important questions remain deliberately unanswered.

Examples include:

- How should confidence be represented?
- How should competing evidence be reconciled?
- How should trust influence behaviour and authority?
- How should long-term routines be recognised?
- How should memory evolve over years?
- How should forgotten or superseded information be handled?
- How should multiple Commanders be supported?
- How should local models be evaluated for ARGUS-specific understanding and
  expression?
- When does a useful concern deserve to become an Objective?
- How should multiple simultaneous concerns compete for attention?

Research is not unfinished implementation.

Research preserves uncertainty until evidence justifies commitment.

---

# Exploratory Ideas

Some ideas may eventually become valuable without yet deserving engineering
commitment.

Examples include:

- wing support;
- fleet coordination;
- planetary expedition planning;
- dynamic storytelling;
- richer cross-session learning;
- future interface concepts;
- deeper external knowledge integration.

Exploratory ideas should remain lightweight.

They should not generate placeholder architecture merely because they can be
imagined.

---

# Foundation Work

Some work benefits every capability without constituting a capability itself.

Examples include:

- documentation;
- regression testing;
- live validation;
- architecture refinement;
- performance;
- code quality;
- telemetry auditing;
- developer tooling;
- failure recovery;
- provenance and licensing discipline.

These are continuous engineering investments.

---

# Measuring Progress

Progress is measured through capability quality rather than feature count.

Useful questions include:

- Does ARGUS perceive reality more reliably?
- Does he understand more without inventing meaning?
- Does memory improve future behaviour?
- Does Judgement identify what actually matters?
- Is communication more natural and appropriately timed?
- Can Initiative expand without weakening Commander authority?
- Is ARGUS more consistent across time?
- Does the Commander trust him more?
- Does he feel more like the same individual from session to session?

If those improve, ARGUS improves.

---

# Living Roadmap

This Roadmap is expected to change.

New implementation may expose missing capability.

Research may invalidate an assumed route.

A better model may become available.

Elite Dangerous may expose new evidence.

The Commander may discover through use that something technically correct does
not feel like ARGUS.

Those are reasons to reconsider the route.

They are not reasons to casually abandon the destination.

---

# Roadmap Compass

ARGUS should become more capable without becoming needlessly complicated.

Observation should strengthen Understanding.

Understanding should strengthen Judgement.

Memory should strengthen continuity.

Conversation should strengthen relationship.

Judgement should make Initiative trustworthy.

Initiative should strengthen the Commander rather than replace them.

Every capability should ultimately strengthen Companionship.

The Roadmap should always make three things obvious:

> Where ARGUS came from.

> Where ARGUS stands.

> Which direction ARGUS is travelling.

The destination remains:

> There is someone competent sitting beside the Commander.

<!-- WAREHOUSE_FIRST_AND_CODEX_DIRECTION -->

---

# Established Development Method — Warehouse First

Operation SCAVENGER has proven a productive implementation strategy:

> **Do not reinvent solved peripheral engineering when mature, trustworthy
> Elite Dangerous projects already demonstrate it.**

ARGUS should actively mine mature projects for:

- telemetry plumbing;
- resilient acquisition patterns;
- deterministic mechanics;
- schemas;
- datasets;
- specialist domain knowledge;
- audio/device handling;
- execution infrastructure;
- developer tooling.

The useful material is adapted behind ARGUS-owned boundaries.

The foreign application's cognition is not adopted.

This distinction lets development effort concentrate on the thing that defines
ARGUS:

- Understanding;
- Context;
- Judgement;
- Memory;
- personality-bearing Expression;
- bounded Initiative;
- companionship.

The practical rule is:

> **Reuse solved plumbing. Spend invention on ARGUS.**

---

# Near Horizon — Operation CODEX

The next near-horizon work is deeper Exobiology Understanding through:

> **Operation CODEX / Exobiology Knowledge Audit**

FIELD GUIDE proved confirmed sample identity, persistence and semantic
presentation.

The next maturity step is environmental and expedition understanding while
preserving certainty.

CODEX should establish provenance-backed biological specialist knowledge before
additional taxonomy-dependent implementation proceeds.

This continues the current strategic route:

    deeper Knowledge
        +
    richer Context
        ↓
    better Understanding
        ↓
    better Judgement

It does not replace the broader strategic priority of deepening Understanding
and Judgement before broad Voice expansion.
