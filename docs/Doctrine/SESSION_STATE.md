# ARGUS Session State

---

## Document Purpose

This document records one current engineering reality.

It is deliberately volatile.

It should tell a new Mission Control:

- where the repository is;
- what has actually been implemented;
- what has actually been verified;
- what remains unfinished or deliberately deferred;
- what the exact immediate continuation point is.

Do not append another competing current state beneath this one.

Rewrite this document whenever the checkpoint materially changes.

Historical development belongs in Git history, frozen research records,
COMMANDER_LOG.md and the Roadmap.

---

# Current Repository Checkpoint

Branch:

`feature/argus-core`

Latest functional implementation checkpoint before this documentation
reconciliation:

`da78b19` â€” `feat: add canopy breach guardian cognition`

Immediately preceding major cognition checkpoint:

`4d74d8c` â€” `feat: deepen autonomous thermal cognition`

The source-bundle checkpoint used for this reconciliation showed local and
remote HEAD synchronized at `da78b19`.

At that point the only working-tree modification was the intentionally retained
`docs/TODO.md` update containing accepted research pins.

The documentation reconciliation commit itself is intentionally not embedded
here because doing so would create self-referential commit bookkeeping.

Verify exact current repository state with:

    git status
    git log -5 --oneline --decorate

Authoritative Core regression checkpoint:

**151 total**
**151 passed**
**0 failed**

The final documentation protocol must also rerun the authoritative solution
build and full Core suite before the reconciliation commit is accepted.

Desired handover repository condition:

**CLEAN / COMMITTED / PUSHED / SYNCHRONIZED**

---

# Current Engineering Position

ARGUS remains strategically focused on:

    Perception
        â†“
    authoritative State / Knowledge
        â†“
    Understanding / Context
        â†“
    Judgement
        â†“
    semantic Expression
        â†“
    replaceable presentation / Voice

Brain First / Model Last remains unchanged.

ARGUS owns factual meaning, contextual interpretation, behavioural significance
and the semantic answer.

A model or speech provider remains downstream machinery.

Mission Control remains presentation and development orchestration.

---

# Proven Autonomous Cognition

The current bounded autonomous path can preserve:

    factual evidence
        â†“
    understood condition
        â†“
    autonomous attention + semantic reason
        â†“
    Judgement
        â†“
    deterministic semantic Expression
        â†“
    developer diagnostics / future Voice

Current established reasons include:

- `LowFuel`;
- `WorseningLowFuelHeatDamage`;
- `OverHeatingStarted`;
- `SustainedOverHeating`;
- `PersistentOverHeating`;
- `OverHeatingCausingDamage`;
- `CanopyBreached`.

Safety remains a behavioural judgement.

A telemetry event does not become Guardian-level merely because it sounds
dangerous.

---

# Persistent Thermal Cognition

Status:

**IMPLEMENTED / REGRESSION TESTED / LIVE VERIFIED**

The temporal thermal lifecycle now distinguishes:

    overheating onset
        â†“
    OverHeatingStarted

    approximately 10 seconds continuously proven unresolved overheating
        â†“
    SustainedOverHeating

    approximately 30 seconds continuously proven unresolved overheating
        â†“
    PersistentOverHeating

    unchanged unresolved overheating
        â†“
    silence

    factual cooling
        â†“
    episode reset

    later overheating
        â†“
    new episode / re-arm

The 10-second and approximately 30-second values are ARGUS contextual
milestones.

They are not Elite Dangerous heat percentages, emergency thresholds or hidden
severity values.

Live validation demonstrated:

- onset significance;
- the approximately 10-second sustained milestone;
- the approximately 30-second persistent milestone;
- deterministic Expression for all three stages;
- continued silence after the persistent milestone when circumstances did not
  materially change;
- factual cooling reset;
- later overheating re-arming the sequence.

The thermal deterioration rule also recognises a new factual `HeatDamage`
observation while current Status independently confirms overheating remains
active.

That bounded case may claim Safety / Guardian / Immediate significance.

The rule is regression tested.

A new destructive live `HeatDamage` experiment was deliberately not performed
merely to repeat already-captured game evidence.

HeatDamage without current thermal evidence is not promoted by this thermal
rule.

The existing combined low-fuel + HeatDamage reason retains precedence where that
accepted scenario applies.

ARGUS still does not possess a general ship-danger or severity model.

---

# Canopy Breach Guardian Cognition

Status:

**IMPLEMENTED / REGRESSION TESTED / LIVE VALIDATION DEFERRED**

A newly observed authoritative journal `CockpitBreached` event now establishes:

    CockpitBreached
        â†“
    Safety attention
        â†“
    Interrupt
        â†“
    Guardian
        â†“
    immediate communication

Deterministic semantic Expression:

`Canopy breach.`

The first bounded slice intentionally does not invent:

- remaining emergency oxygen;
- a persistent canopy-state model;
- time-to-death;
- repair success;
- a recovery condition;
- `RebootRepair` as proof of canopy recovery.

A newly observed canopy breach has acute precedence over the currently bounded
low-fuel and thermal concerns when they occur in the same cognitive cycle.

Live canopy destruction was deliberately deferred because no new operational
proof justified risking Commander assets solely for a test.

Therefore canopy cognition is code/test proven but is not yet promoted into
CORTEX_PROGRESS as a live-demonstrated competency.

---

# SCAVENGER Development Method

SCAVENGER remains a mine, not an architecture.

Development should search mature Elite Dangerous projects for solved peripheral
engineering before rebuilding commodity plumbing.

Good salvage includes:

- telemetry schemas and semantics;
- readers and parsers;
- sidecar handling;
- deterministic datasets;
- device / audio plumbing;
- resilient infrastructure;
- execution mechanics;
- developer tooling.

Before adopting anything:

1. establish the ARGUS capability question;
2. verify the source behaviour;
3. verify licence / provenance obligations;
4. adapt behind an ARGUS-owned boundary;
5. keep foreign cognition out of the brain.

ARGUS owns the mind.

The Gain Test still applies.

---

# Current Deliberate Limits

ARGUS still does not possess:

- a general danger / severity model;
- complete continuous module-health or generic module-malfunction telemetry;
- an authoritative canopy oxygen countdown;
- a proven canopy recovery lifecycle;
- general autonomous physical execution authority;
- broad natural Voice;
- open-microphone conversational understanding;
- model-owned State, memory or Judgement.

Unknown remains unknown.

Last-known evidence is not automatically current truth.

Attempted action is not automatically successful action.

Capability does not automatically grant authority.

---

# Development Voice

Status:

**IMPLEMENTED / BUILD VERIFIED / LIVE AUDIO VERIFIED**

Development Voice now provides a permanent provider-neutral delivery boundary
with a deliberately temporary Windows speech provider.

The important architectural relationship is:

    ARGUS Cognition
        ↓
    Judgement
        ↓
    established Expression
        ↓
    Mission Control speech-output boundary
        ↓
    replaceable speech provider
        ↓
    audio device

The speech provider does not:

- inspect telemetry;
- infer meaning;
- decide whether to communicate;
- alter Expression;
- own personality;
- own State;
- own Judgement;
- grant authority.

A provider failure is a presentation failure.

It must not redefine ARGUS Cognition.

The existing developer console remains the forensic development instrument.

Speech is an additional experiential instrument.

Live operational validation was completed using a real thermal episode.

Observed sequence:

    OverHeatingStarted
        ↓
    AUTO Guardian / communicate / immediate
        ↓
    EXPR We're overheating.
        ↓
    VOICE Requested | We're overheating.
        ↓
    audible headset speech

Approximately 10 seconds later:

    SustainedOverHeating
        ↓
    AUTO Crewmate / communicate
        ↓
    EXPR We're still overheating.
        ↓
    VOICE Requested | We're still overheating.
        ↓
    audible headset speech

Both lines were heard through the Commander's actual headset.

The temporary Microsoft speech voice is explicitly not the final ARGUS vocal
identity.

This implementation proves the boundary and accelerates live cognition testing.

It does not promote broad Operation VOICE.

Still deferred:

- speech-to-text;
- wake-word handling;
- open-microphone addressedness;
- final vocal identity;
- generative phrasing;
- model-owned dialogue;
- broad provider orchestration.

# Accepted Engineering Continuation

The exact next engineering activity is:

**Exobiology Expedition Understanding — source survey**

Do not begin by creating models, services or telemetry readers.

First trace the implementation and research already present across:

    FSS / exploration discovery
        ↓
    biological body interest
        ↓
    DSS / SAASignalsFound
        ↓
    retained system / body Knowledge
        ↓
    exobiology catalogue knowledge
        ↓
    validated specialist mechanics
        ↓
    ScanOrganic sample lifecycle
        ↓
    Judgement
        ↓
    Expression
        ↓
    Eye presentation

The survey should explicitly distinguish:

- observed biological signal count;
- established genus;
- predicted candidate species;
- confirmed species;
- confirmed variant;
- current sample stage;
- completed versus unresolved biological work;
- factual value knowledge versus estimates;
- authoritative telemetry versus specialist derived knowledge.

Search SCAVENGER before implementing commodity plumbing.

Candidate warehouse mines include the already-researched EliteDangerousCore and
ObservatoryCore material.

`SAASignalsFound` remains a particularly important exploration-to-exobiology
bridge.

The first implementation should be chosen only after the survey identifies the
smallest coherent vertical slice with real Commander-facing gain.

A strong candidate remains:

    authoritative ScanOrganic progress
        ↓
    semantic 1 / 3, 2 / 3, 3 / 3 progress
        ↓
    Mission Control visual request
        ↓
    three primary Eye energy rings

Judgement remains independently responsible for whether completion or progress
deserves speech.

Do not duplicate Elite's heatmap.

Do not claim species-level certainty from genus-level evidence.

Do not build route/exploration plumbing merely because those concepts are
interesting.

ARGUS should add understanding, continuity, memory, judgement and expedition
competence.

# Research Pins

The following remain intentionally non-automatic:

**Elite Dangerous Operations**

Perform an observability experiment before architecture or implementation.

Question:

> What can ARGUS legitimately know while an Operation is in progress?

**Rhino / Surface Mining**

Await testable game evidence.

Capture and compare authoritative telemetry before designing capability.

**NavRoute**

Research exists.

It is not automatically next.

---

# Exact Immediate Next Action

Complete this documentation reconciliation and leave the repository clean,
committed, pushed and synchronized.

Then inspect the current Expression-to-Mission-Control path and the existing
SCAVENGER Voice findings.

Design the smallest permanent speech-output boundary that can consume established
ARGUS Expression without acquiring any cognitive authority.

Do not start by choosing a final voice.

Do not start by adding STT.

Do not start by connecting an LLM.

First establish the boundary.

---

# Handover Rule

A new Mission Control must be able to determine from this file:

    where ARGUS is
        â†“
    what has actually been implemented
        â†“
    what has actually been proven
        â†“
    what remains deliberately unproven or deferred
        â†“
    exactly what happens next
        â†“
    where deeper evidence lives

Do not make the Commander reconstruct the present from conversation history.