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

`da78b19` — `feat: add canopy breach guardian cognition`

Immediately preceding major cognition checkpoint:

`4d74d8c` — `feat: deepen autonomous thermal cognition`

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
        ↓
    authoritative State / Knowledge
        ↓
    Understanding / Context
        ↓
    Judgement
        ↓
    semantic Expression
        ↓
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
        ↓
    understood condition
        ↓
    autonomous attention + semantic reason
        ↓
    Judgement
        ↓
    deterministic semantic Expression
        ↓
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
        ↓
    OverHeatingStarted

    approximately 10 seconds continuously proven unresolved overheating
        ↓
    SustainedOverHeating

    approximately 30 seconds continuously proven unresolved overheating
        ↓
    PersistentOverHeating

    unchanged unresolved overheating
        ↓
    silence

    factual cooling
        ↓
    episode reset

    later overheating
        ↓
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
        ↓
    Safety attention
        ↓
    Interrupt
        ↓
    Guardian
        ↓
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

# Accepted Engineering Continuation

The next supporting slice is:

**Development Voice**

This is not broad Operation VOICE.

It is a testing multiplier that allows accepted ARGUS Expression to be heard
during live cognition experiments.

Principle:

> Temporary voice provider, permanent voice boundary.

The first slice should establish only:

- one provider-neutral speech-output boundary;
- one simple local / Windows-capable development speech provider;
- enable / disable control;
- non-blocking playback;
- serialized or queued speech so overlapping messages do not create a chorus;
- non-fatal provider failure;
- developer diagnostics showing requested speech;
- a hard rule that only already-established ARGUS Expression may enter speech.

Do not add yet:

- STT;
- wake words;
- open-microphone behaviour;
- LLM rewriting;
- a second cognition path;
- personality-through-provider tricks;
- final production voice-selection machinery.

The Gigachad developer console remains a permanent forensic instrument.

Voice and the developer console solve different testing problems.

---

# Next Cognition Direction

After the minimal Development Voice boundary is established, deepen:

**Exobiology Expedition Understanding**

Start with a repository / SCAVENGER survey before inventing new abstractions.

Trace the legitimate evidence and existing implementation across:

    FSS discovery
        ↓
    body biological interest
        ↓
    DSS / SAASignalsFound evidence
        ↓
    retained system / body Knowledge
        ↓
    existing exobiology catalogue knowledge
        ↓
    validated colony-spacing / value knowledge where appropriate
        ↓
    ScanOrganic lifecycle
        ↓
    1 / 3
    2 / 3
    3 / 3
        ↓
    Judgement
        ↓
    semantic Expression where warranted
        ↓
    Eye presentation

Do not claim species/genus/variant certainty unless the available evidence
actually establishes it.

Do not duplicate the game's surface heatmap.

ARGUS should add retained understanding, specialist knowledge, judgement and
continuity.

A strong first presentation proof remains progressive Eye-ring completion for
the three biological samples, with speech independently controlled by
Judgement.

---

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
        ↓
    what has actually been implemented
        ↓
    what has actually been proven
        ↓
    what remains deliberately unproven or deferred
        ↓
    exactly what happens next
        ↓
    where deeper evidence lives

Do not make the Commander reconstruct the present from conversation history.