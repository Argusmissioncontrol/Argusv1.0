# ARGUS Architecture

---

## Document Purpose

This document defines the current architectural responsibility model of ARGUS.

It answers:

> How does ARGUS transform reality into coherent understanding, judgement,
> communication and behaviour?

This document describes responsibilities.

It does not prescribe one class, folder, namespace, framework or language for
every architectural concept.

Implementation changes.

Responsibilities evolve more slowly.

Architecture may still change when live Elite Dangerous evidence, working
behaviour, tests or clearer semantic ownership prove that a better model exists.

The Vision in `ARGUS.md` remains above this document.

---

## Audience

Anyone designing or changing ARGUS Core, Cognition, telemetry, memory,
communication or provider integrations.

---

## Read Order

Read after:

- `README.md`
- `ARGUS.md`

Read before:

- `Roadmap.md`
- `SESSION_STATE.md`

When working deeply inside a specialist responsibility, also consult:

- `ARGUS_JUDGEMENT.md`
- `ARGUS_DESIGN.md`
- `ARGUS_FLIGHT_MANUAL.md`

---

# Architectural Objective

ARGUS should behave like one coherent crew member even though many independent
systems contribute to that behaviour.

The architecture exists to prevent those systems from confusing their
responsibilities.

Telemetry should not decide dialogue.

Presentation should not invent game truth.

A language model should not become persistent memory.

Memory should not silently redefine current activity.

Expression should not override Judgement.

Mission Control should not become the hidden owner of Cognition.

The architecture protects coherence by making ownership explicit.

---

# Reality Comes First

ARGUS begins with reality.

Reality may reach ARGUS through sources such as:

- Elite Dangerous journal events;
- `Status.json`;
- future authoritative Elite sidecars;
- Commander speech;
- Commander text;
- confirmed settings or preferences;
- verified external knowledge;
- internal timers or system signals.

Not every source has been implemented.

Architecture distinguishes the responsibility from the currently available
sensor.

New sources should be added only when an accepted capability earns them.

Do not build a universal telemetry system merely because more data exists.

---

# Truth, Inference and Behaviour

ARGUS must distinguish three fundamentally different things:

## Truth

What authoritative evidence supports.

## Inference

What ARGUS concludes from truth, sequence, context, memory and uncertainty.

## Behaviour

What ARGUS decides to do about that understanding.

These must remain separable.

A failure in truth acquisition is different from a failure in interpretation.

A failure in interpretation is different from a poor judgement.

A poor judgement is different from bad phrasing.

This separation is essential for debugging, trust and future model replacement.

---

# The Cognitive Responsibility Model

CORTEX defines five primary cognitive responsibilities:

1. Perception
2. Understanding
3. Judgement
4. Expression
5. Presentation

These are often called the Five Rooms.

They are conceptual responsibilities.

They do not require five classes, five folders, five services or a rigid linear
pipeline.

A feature may legitimately span several rooms.

What matters is that each responsibility has a clear owner.

---

# Room I â€” Perception

Question:

> What happened?

Perception receives external reality and converts it into factual observations.

Examples include:

- a journal event occurred;
- a `Status.json` value changed;
- the Commander spoke;
- the Commander typed a request;
- a known external source returned verified data.

Perception preserves what was observed.

It does not decide why the observation matters.

It does not determine Commander intent.

It does not decide whether ARGUS should communicate.

It does not mutate presentation directly.

---

## Observation

An `Observation` records that something occurred.

Current journal Perception preserves:

- event name;
- timestamp;
- raw evidence.

Observations are occurrences.

Examples:

- `Embark`;
- `ScanOrganic`;
- `FSDJump`;
- selected hand-item change.

An Observation is not automatically a Situation, Activity, Intent or
Recommendation.

For example:

`Embark`

is an Observation.

`ReturnedToShip`

is contextual meaning derived from the Observation and authoritative State.

---

# Authoritative State

State answers:

> What is true now?

`CommanderState` represents authoritative semantic Commander/game state.

Cognition consumes semantic State.

Presentation strings do not become cognitive truth.

Mission Control must not maintain a parallel authoritative Commander State.

State may be reconstructed from historical evidence or changed through current
evidence.

Examples of State include concepts such as:

- Commander status;
- current location where supported;
- ship condition where supported;
- current exobiology progress;
- other established semantic facts.

State contains truth.

It should not contain speculative judgement merely because storing a conclusion
would be convenient.

---

# Reconstruction

Historical journal reconstruction exists because ARGUS may start after Elite
Dangerous has already generated relevant evidence.

`CommanderStateReconstructor` owns reconstruction of semantic Commander State
from journal history.

Reconstruction is not presentation.

Reconstruction is not Judgement.

Reconstruction answers:

> Given available historical evidence, what authoritative semantic state can
> ARGUS recover?

Journal replay policy, event interpretation and reconstruction completion
belong to this responsibility rather than Mission Control UI.

---

# Persistent Knowledge

Persistent knowledge and current State are related but not identical.

Some information must survive an individual reconstruction pass because it
represents meaningful longer-lived knowledge.

Current proven example:

- exobiology species and sample progress.

`CommanderKnowledge` currently preserves selected longer-lived semantic
knowledge.

Persistent knowledge must not automatically define current Activity.

For example:

> Two biological samples remain.

may still be true after the Commander stops sampling.

That does not mean:

> The Commander is currently BiologicalSampling.

This distinction is architecturally important.

Persistent knowledge answers:

> What meaningful information should ARGUS continue to know?

Current Activity answers a different question.

---

# The Gain Test

Before information becomes persistent knowledge, ask:

> What does ARGUS gain by remembering this?

Retain information when it can improve:

- future understanding;
- continuity;
- judgement;
- prioritisation;
- communication;
- useful shared history.

Do not persist data simply because storage is technically possible.

A useful idea does not automatically deserve a database, model, service or new
architectural layer.

Complexity must earn its place.

---

# Context

Context answers:

> What circumstances are relevant now?

Context is derived.

It is not a second authoritative State store.

Context may consider:

- previous authoritative State;
- current authoritative State;
- recent Observations;
- event sequence;
- relevant persistent knowledge;
- current Activity;
- time;
- surrounding conditions.

A Context result may exist only when a meaningful circumstance has actually
been established.

No Situation is required to exist at all times.

`null` Situation and `Unknown` are not automatically the same meaning.

Current live-proven contextual example:

    previous State: OnFoot
    +
    Observation: Embark
    +
    current State: InShip
    â†“
    Situation: ReturnedToShip

Context establishes circumstance.

It does not decide whether ARGUS should react.

That belongs to Judgement.

---

# Status and Activity

ARGUS distinguishes:

## Status

> What condition or configuration is the Commander currently in?

Examples may include:

- OnFoot;
- InShip;
- SRV;
- other established status values.

## Activity

> What is the Commander doing?

Activity may require interpretation from fresh evidence.

A current proven example uses Elite `Status.json`.

When Elite reports:

    SelectedWeapon = "$humanoid_sampletool_name;"

ARGUS may interpret that live evidence as:

    CommanderActivity.BiologicalSampling

When the Commander is unarmed, ARGUS does not invent a specialised activity from
that fact.

This distinction prevents persistent unfinished exobiology knowledge from being
mistaken for current BiologicalSampling activity.

---

# Room II â€” Understanding

Question:

> What does this mean?

Understanding interprets Perception and semantic facts.

It may determine:

- likely Commander request meaning;
- Activity;
- relationships between observations;
- relevant information subject;
- contextual meaning;
- other derived interpretations.

Understanding may be deterministic.

It may use bounded specialised model-assisted techniques where a specific
responsibility has earned them and ARGUS retains semantic ownership.

The personality-bearing generative language model is not the owner of
Understanding.

Its primary role belongs downstream in Expression after ARGUS has already
established the semantic answer and Judgement.

Understanding proposes meaning.

It does not gain authority merely because the implementation is intelligent.

Where evidence is insufficient, Understanding may remain Unknown or ambiguous.

---

# Natural Language Interpretation

The Commander should be able to speak naturally.

ARGUS must not require the Commander to memorize a hidden command grammar in
order to access capabilities that ARGUS already understands.

Exact phrases used by:

- automated tests;
- Flight Manual scenarios;
- live acceptance harnesses;
- current deterministic interpreters;
- development diagnostics;

are semantic fixtures unless a specific scenario explicitly exists to test
literal wording.

They prove that a semantic path works.

They do not automatically define the permanent product language contract.

A future natural-language interpretation layer may use deterministic parsing,
bounded specialised model assistance or another suitable technique to map varied
Commander wording onto ARGUS-owned semantic concepts.

Its responsibility is approximately:

    Commander language
        ->
    bounded semantic candidate or candidates

It may help answer:

> What does the Commander probably mean?

It must not independently answer:

> What facts are true?

> Which factual referent is authoritative?

> What action is permitted?

> What consequence should occur?

Those remain owned by the appropriate ARGUS responsibilities.

Language flexibility may broaden the ways a Commander can express the same
meaning.

It must never broaden the set of systems, bodies, targets, facts, permissions
or consequences ARGUS treats as real.

The governing distinction is:

    flexible language
        !=
    flexible truth

After language interpretation, authoritative ARGUS cognition must resolve and
validate the semantic meaning and any required referent.

If one bounded meaning and referent are sufficiently established, ARGUS may
continue normally.

If ARGUS understands the general request but a consequential detail or referent
remains ambiguous, clarification is the correct cognitive result.

For example:

    "save that"
        +
    more than one legitimate contextual referent
        ->
    Clarify

not:

    choose one because a language model found it plausible

A competent clarification is successful cognition.

It demonstrates that ARGUS understands enough of the request to recognise what
remains unresolved.

Where meaning genuinely cannot be established, ARGUS should preserve Unknown or
ask naturally for more information rather than forcing the utterance through a
hidden command grammar.

Conversational follow-up may eventually use ARGUS-owned dialogue Context.

For example:

    ARGUS:
        "Do you mean the closest one or the highest-value prospect?"

    Commander:
        "Closest."

The short reply may resolve the pending bounded question because ARGUS already
owns what is being clarified.

The language layer may interpret the word.

It does not invent the pending semantic question or its candidate referents.

This boundary applies across ARGUS capabilities, including capabilities that
predate this section.

Brain first.

Model last.

---

# Intent

Intent is an interpretation of what the Commander appears to want or pursue.

Intent is not required for every understood situation.

ARGUS may understand:

> The Commander is biologically sampling.

without yet knowing:

> The Commander intends to complete every biological species on this body.

Likewise:

Activity:

    Combat

Possible Intent:

    Escape

Activity and Intent must not be collapsed merely because they often correlate.

Explicit Commander language may establish intent more strongly than inferred
gameplay patterns.

Intent remains subject to uncertainty.

---

# Room III â€” Judgement

Question:

> What deserves attention, action or communication?

Judgement receives established meaning and decides what ARGUS should do with it.

Possible outcomes include concepts such as:

- Ignore;
- Observe;
- Remember;
- Prepare;
- Advise;
- Clarify;
- Act;
- Communicate;
- Interrupt;
- Defer.

Judgement owns significance.

Understanding does not decide that something should be said.

Perception does not decide that an event is important.

Expression does not invent a behavioural decision.

Presentation does not decide urgency.

Detailed Judgement discipline belongs to:

`ARGUS_JUDGEMENT.md`

---

# Authority

Technical capability does not grant behavioural authority.

ARGUS may eventually be able to perform many actions.

Execution must still respect:

- Commander authority;
- target clarity;
- safety;
- reversibility;
- context;
- explicit or established delegation;
- preservation of meaningful gameplay.

The Commander owns strategic purpose.

ARGUS may own subordinate responsibilities necessary to support that purpose.

ARGUS may form concerns, prepare information and make recommendations without
waiting for a request.

Operational authority remains bounded.

---

# Execution

Execution is distinct from Judgement.

Judgement may authorize an action.

Execution performs the approved procedure.

A future execution subsystem should validate authoritative operational reality
before acting.

Sending an input is not proof that the intended action succeeded.

Where possible:

    Judgement authorizes
        â†“
    Execution performs
        â†“
    Perception observes
        â†“
    State confirms success or failure

ARGUS should observe the result rather than assume that pressing a control
completed the intended action.

Execution has not earned broad implementation yet.

Do not create a large action framework prematurely.

---

# Room IV â€” Expression

Question:

> How should ARGUS express the established judgement?

Expression transforms meaning into natural communication.

Expression may determine:

- wording;
- brevity;
- tone;
- conversational variation;
- relationship-aware phrasing;
- appropriate technical precision.

Expression may use:

- deterministic text;
- templates;
- local language models;
- hosted models;
- future language systems.

Expression receives established meaning and behavioural constraints.

It must not silently replace the underlying judgement.

A fluent model response is not evidence that the decision was correct.

---

# Communication

Communication is the semantic result ARGUS intends the Commander to receive.

Communication and delivery are distinct.

The same meaning may be delivered through:

- voice;
- subtitle;
- conversation text;
- Mission Control;
- another future surface.

Communication should remain valid regardless of the delivery technology.

Natural language is a representation of ARGUS's conclusion.

It is not authoritative game State.

---

# Room V â€” Presentation

Question:

> How does the Commander receive ARGUS?

Presentation includes interfaces and delivery channels such as:

- the Eye / Sensor;
- Mission Control;
- subtitles;
- conversation UI;
- synthesized voice;
- future overlay surfaces.

Presentation consumes established truth, meaning and communication.

It does not own them.

A presentation layer may display authoritative State directly where that is
appropriate.

That does not transfer ownership of the State to presentation.

Detailed presentation doctrine belongs to:

`ARGUS_DESIGN.md`

---

# Memory

Memory supports continuity across time.

Memory is broader than current State.

Potential future memory may include:

- shared expedition history;
- meaningful discoveries;
- Commander preferences;
- relationship history;
- previous decisions;
- recurring patterns;
- long-term milestones.

Memory should improve future behaviour.

It should not exist merely to prove that ARGUS can remember.

Memory must retain provenance where practical.

A remembered fact, an inference and verified external knowledge should not
silently become indistinguishable.

Broad long-term Memory architecture remains an evolving capability.

Do not confuse current exobiology persistence with the final Memory system.

---

# Knowledge

Knowledge is information ARGUS may use that is not necessarily personal memory.

Examples may include:

- game mechanics;
- exobiology value data;
- engineering information;
- astronomical facts;
- verified external data.

Knowledge should retain provenance where practical.

A read-only catalogue and a remembered shared experience are different semantic
things even if both can answer a question.

---

# Models Are Replaceable Machinery

## Brain First. Model Last.

This is a non-negotiable architectural boundary.

ARGUS cognition establishes truth, understanding, judgement, authority and the
semantic meaning of a response before the personality-bearing generative
language model is invoked.

The generative model is primarily an Expression mechanism.

It may turn an ARGUS-owned conclusion into natural language.

It may not independently determine ARGUS's:

- authoritative State;
- persistent Memory or Knowledge;
- Judgement;
- behavioural authority;
- intended action;
- identity;
- semantic answer.

Commander input must not be routed directly to a general-purpose generative
model and returned as though the model's answer were ARGUS's answer.

The governing relationship is:

    ARGUS cognition
        â†“
    established meaning and Judgement
        â†“
    generative Expression
        â†“
    Presentation

A specialised model may assist another bounded responsibility when deliberately
designed for that purpose.

That does not change the core rule:

> **ARGUS thinks. The model expresses.**

> **Brain first. Model last.**

---

ARGUS owns the mind.

Models provide replaceable capability.

Future model boundaries may include concepts such as:

- language model;
- speech-to-text;
- text-to-speech.

Exact interfaces should be introduced only when their operation earns
implementation.

Architecture must not depend on one provider's proprietary assumptions.

Do not design Cognition around requirements such as:

- provider-owned memory;
- proprietary conversation state;
- mandatory vendor-specific function calling;
- paid API availability;
- one model family remaining best forever.

A future local Llama-family model, Mistral-family model, Ollama adapter,
llama.cpp adapter, hosted provider or another system should be replaceable
without rewriting ARGUS's identity or authoritative State.

This is an architectural direction.

It does not claim that all provider interfaces already exist in code.

---

# Voice Boundaries

Voice is a future communication/input capability.

Its architectural direction is:

    Microphone
        â†“
    Speech recognition
        â†“
    Commander utterance
        â†“
    ARGUS Understanding
        â†“
    Judgement
        â†“
    Expression / Communication
        â†“
    Speech synthesis
        â†“
    Speakers

Speech recognition does not own Commander intent.

Text-to-speech does not own Communication.

Audio-device failure must not redefine Cognition.

Barge-in, VAD, asynchronous playback and provider selection are useful future
implementation concerns, not reasons to collapse Voice into ARGUS's brain.

---

# Telemetry Sources

The journal is an established evidence source.

`Status.json` is now also an established live evidence source.

Current Status work has proven:

- Status acquisition;
- parsing;
- selected hand-item evidence;
- Genetic Sampler recognition;
- activity interpretation;
- runtime use in Context.

Future sidecars such as:

- NavRoute;
- Cargo;
- Backpack;
- ShipLocker;
- Modules;
- other Elite sidecars

remain available architectural possibilities.

They are not automatically required.

Add individual sensors only when a capability has earned them.

---

# Resilient Boundaries

External inputs are not guaranteed to behave perfectly.

Elite may write files partially.

Audio devices may fail.

Models may become unavailable.

External providers may time out.

ARGUS should contain failure at the boundary where it occurs whenever practical.

A telemetry-read failure should not corrupt authoritative Cognition.

An audio failure should not erase State.

A model failure should not invent authoritative truth.

A presentation failure should not change Judgement.

Failure containment is part of competence.

---

# Mission Control

Mission Control is a presentation and development/orchestration surface.

It currently participates in:

- Eye presentation;
- Commander text input;
- conversation history;
- cognition integration;
- journal/status polling orchestration;
- briefing/state presentation;
- diagnostic development surfaces.

Mission Control must not become the owner of:

- authoritative Commander truth;
- Understanding;
- Judgement;
- persistent cognitive memory.

`MainWindow.xaml.cs` should be treated carefully because orchestration can easily
accumulate responsibilities.

Extraction should occur only when an earned ownership boundary exists.

Do not refactor merely because a file is large.

---

# Briefing Architecture

`CommanderBriefing` is presentation-facing information.

It is not authoritative cognitive truth.

`CommanderBriefingProjector` owns transformation from semantic Commander State
into presentation-facing briefing values.

`CommanderBriefingService` coordinates reconstructed State, projection and
longer-lived knowledge.

The service should remain a coordinator rather than slowly reacquiring event
interpretation or cognitive judgement.

The established ordering around reconstruction, projection and knowledge
restoration must not be casually rearranged without reconsidering the behaviour
that existing regression tests protect.

---

# Historical Recovery

ARGUS reconstructs relevant journal history across restarts.

The current persistence rule does not depend on an arbitrary fixed number of
recent journals.

For exobiology recovery, history discovery searches backward until the newest
journal containing relevant `ScanOrganic` evidence has been included, then
returns selected history in chronological order for reconstruction.

This is a current implementation rule because it expresses the actual recovery
requirement:

> Recover relevant persistent knowledge, not an arbitrary number of files.

Future persistent domains may require different bounded recovery rules.

Do not generalise the current exobiology rule blindly.

---

# No Architecture by Vocabulary

A noun appearing in doctrine does not automatically require an implementation
type.

Examples:

- Evidence;
- Intent;
- Context;
- Memory;
- Objective;
- Attention.

These may be valid concepts without immediately deserving:

- a class;
- an interface;
- a service;
- a folder;
- a namespace;
- a persistent store.

Architecture follows earned responsibility.

Do not create placeholder architecture simply to make the filesystem resemble
a diagram.

When intentional placeholder types do exist, leave clear breadcrumb comments
describing why they exist and what future capability may earn them.

---

# No Cognitive Shortcuts

A behavioural decision must not bypass responsibilities necessary to establish
its meaning.

For example:

    raw telemetry
        â†“
    "Speak immediately"

is invalid when no semantic interpretation or Judgement established that
communication was warranted.

Likewise:

    language model output
        â†“
    authoritative State mutation

is invalid merely because the generated result sounds plausible.

However, not every observation must travel through every room.

Some observations may:

- update State;
- remain diagnostic evidence;
- be discarded after use;
- produce no further cognition.

Silence and no further processing are valid outcomes.

Architecture defines responsibility.

It does not require pointless pipeline traversal.

---

# Clear Ownership Over Perfect Symmetry

The architecture does not need to look mathematically elegant.

It needs to make responsibility understandable.

Avoid creating abstractions merely to make every conceptual layer symmetrical.

Prefer a slightly uneven but truthful architecture over a perfectly shaped
diagram that does not match working behaviour.

The filesystem is implementation.

The architecture is responsibility.

---

# Testing Boundaries

Tests should protect behaviour and semantic boundaries rather than merely
implementation shape.

When a defect is fixed, ask whether the failed behaviour can become a regression
test.

When an architectural boundary is introduced, test what the boundary promises.

Automated tests establish behaviour against known expectations.

Live Elite Dangerous validation establishes whether assumptions about real game
telemetry are actually true.

Both matter.

A green test suite cannot prove that Elite emits evidence we never verified.

Live testing cannot replace regression coverage where behaviour can reasonably
be automated.

---

# The Current Proven Chain

ARGUS currently contains working pieces of the following broader loop:

    Elite Dangerous reality
        â†“
    Journal / Status acquisition
        â†“
    Perception / Observation
        â†“
    authoritative State and persistent Knowledge
        â†“
    Context / Understanding
        â†“
    Judgement where applicable
        â†“
    Communication
        â†“
    Mission Control presentation

This diagram describes current capability at a high level.

It is not a mandate that every event follow the complete chain.

It is not a claim that every future responsibility already has a final
implementation boundary.

The active implementation checkpoint belongs in `SESSION_STATE.md`.

---

# Architectural Growth Rule

When adding capability:

1. Establish the gameplay/product need.
2. Inspect authoritative evidence.
3. Determine semantic ownership.
4. Reuse an existing responsibility where appropriate.
5. Introduce a new abstraction only when the old ownership model becomes
   insufficient.
6. Add regression coverage.
7. Live-validate assumptions that depend on Elite itself.
8. Update architecture only if architectural truth actually changed.

Do not expand architecture simply because another project contains more
systems.

Scavenge solved plumbing.

Preserve ARGUS's brain.

---

# Architectural Compass

When responsibility is unclear, ask:

> What question is this component actually answering?

Perception:

> What happened?

State:

> What is true?

Context:

> What circumstances matter now?

Understanding:

> What does this mean?

Judgement:

> What should ARGUS do about it?

Expression:

> How should ARGUS express that decision?

Presentation:

> How does the Commander receive it?

Memory:

> What should remain useful across time?

If one implementation component begins answering unrelated questions, examine
the boundary.

If two components answer the same question without a clear reason, examine the
duplication.

If the architecture disagrees with proven reality, examine the architecture.

ARGUS exists to become one coherent crew member.

The architecture exists to make that possible.

<!-- NEW_EYES_CONTENT_ISLAND_ARCHITECTURE -->

---

# Composition Eye Presentation Boundary

Operation NEW EYES established a concrete Presentation architecture.

Mission Control remains the primary presentation/orchestration process for:

- conversation;
- diagnostics;
- settings/controls;
- Commander interaction;
- semantic visual orchestration;
- lifecycle ownership.

The active Eye renderer now lives in the external `Argus.EyePrototype`
presentation sidecar.

Current responsibility path:

    ARGUS-established semantic meaning
        ↓
    VisualRequest / retained process state
        ↓
    Mission Control
        ↓
    CompositionEyeBridge
        ↓
    presentation-only IPC
        ↓
    native ContentIsland host
        ↓
    Microsoft.UI.Composition Eye renderer

The Eye sidecar owns:

- rendering;
- compositor animations;
- transparent native hosting;
- renderer-local visual choreography.

It does not own:

- Elite telemetry;
- authoritative Commander State;
- persistent Knowledge;
- Understanding;
- Context;
- Judgement;
- semantic Expression.

Mission Control provides screen-space bounds and visibility.

The sidecar does not derive gameplay meaning from those values.

The legacy WPF Eye remains source/reference during the renderer transition but
is not the active Mission Control Eye.

This implementation proves the architectural principle that Presentation is
replaceable without moving ARGUS cognition into the replacement technology.
