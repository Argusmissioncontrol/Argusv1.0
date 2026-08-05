# ARGUS Session State

---

## Document Purpose

This document records one current engineering reality.

It is deliberately volatile.

It should tell a new Mission Control:

- where the repository is;
- what has actually been implemented;
- what has been verified;
- what remains unfinished;
- what the exact immediate continuation point is.

Do not append another competing current state beneath this one.

Rewrite this document whenever the checkpoint materially changes.

Historical development belongs in Git history, frozen research records,
COMMANDER_LOG.md and the Roadmap.

---

# Current Repository Checkpoint

Branch:

feature/argus-core

Latest functional implementation / presentation checkpoint before the final
documentation reconciliation:

36c4c8d — chore: ignore temporary WPF projects

Important immediately preceding checkpoints:

- 4fde86a — feat: refine mission control presentation and diagnostics
- 3a73d74 — feat: express autonomous judgement meaning
- 6cebb12 — feat: preserve autonomous attention reasons
- 0d27ae3 — fix: preserve status uncertainty across polling gaps
- 50d69ca — docs: reconcile sustained thermal cognition checkpoint
- 43cf75f — feat: track sustained thermal conditions

The final session handover is a documentation-only reconciliation above the
functional checkpoint.

Its commit hash is intentionally not embedded in this document because doing so
would create self-referential commit bookkeeping.

Verify exact current HEAD with:

    git status
    git log -5 --oneline --decorate

End-session authoritative solution build:

**GREEN / GIG**

Core regression suite:

**128 total**
**128 passed**
**0 failed**
**0 skipped**

Desired handover repository condition after the end-session protocol completes:

**CLEAN / COMMITTED / PUSHED / SYNCHRONIZED**

---

# Current Engineering Position

ARGUS remains inside:

**Operation COGNITION**

The strategic route remains:

    Perception
        ↓
    Understanding / Context
        ↓
    Judgement
        ↓
    semantic Communication / Expression
        ↓
    broad Voice later

Brain First / Model Last remains unchanged.

ARGUS now possesses a bounded autonomous cognitive path that preserves:

- factual evidence;
- contextual condition meaning;
- autonomous attention;
- semantic reason;
- behavioural Judgement;
- deterministic semantic Expression.

Mission Control exposes this path for development.

Mission Control does not own it.

---

# Proven Current Cognition

Current proven bounded cognition includes:

- contextual Commander questions against authoritative State;
- persistent exobiology knowledge and progress reconstruction;
- bounded docking / procedure-delegation judgement;
- ReturnedToShip contextual understanding;
- Commander-availability interpretation;
- autonomous defer-vs-communicate judgement;
- autonomous Safety significance overriding ordinary availability;
- live low-fuel Guardian judgement;
- bounded worsening-condition recognition from low fuel plus first new
  HeatDamage;
- ordinary thermal ShipCondition recognition;
- temporal understanding of sustained overheating;
- one-shot significance when the 10-second contextual persistence threshold is
  crossed;
- silence during unchanged unresolved overheating;
- factual cooling reset and later re-arm;
- correct unknown semantics across transient missing Status snapshots;
- semantic autonomous attention reasons;
- deterministic autonomous Expression from established ARGUS meaning.

ARGUS still does not possess a general ship-danger or severity model.

---

# Transient Status Truth Semantics

This boundary is now implemented and regression tested.

A missing / unreadable Status snapshot means:

    current fact unavailable / unknown

It does not mean:

    low fuel cleared
    overheating cleared
    factual recovery occurred

Current behaviour preserves unresolved episode recognition across an unknown
polling gap without pretending that an uninterrupted duration has been proven.

For temporal thermal Context:

- factual false resets the episode;
- null does not establish recovery;
- null breaks proof of uninterrupted duration;
- a later true snapshot may restart duration measurement;
- an already-recognised sustained episode does not incorrectly become newly
  sustained again merely because a polling gap occurred.

This prevents sensor absence from becoming invented game truth.

---

# Autonomous Semantic Reasons

ARGUS now preserves why an autonomous concern became significant.

Current reasons include:

- LowFuel;
- WorseningLowFuelHeatDamage;
- OverHeatingStarted;
- SustainedOverHeating.

The reason is carried through ARGUS-owned cognition rather than reconstructed by
Expression or Mission Control.

Current precedence remains bounded:

- Safety wins over ordinary ShipCondition significance;
- HeatDamage by itself is not yet a general Safety rule;
- the low-fuel deterioration scenario remains explicitly bounded.

---

# Deterministic Autonomous Expression

ARGUS now owns deterministic semantic Expression for the proven autonomous
reasons.

Current examples:

    LowFuel
        → Fuel is low.

    WorseningLowFuelHeatDamage
        → Fuel is low, and we're taking heat damage.

    OverHeatingStarted
        → We're overheating.

    SustainedOverHeating
        → We're still overheating.

Expression executes only when Judgement says communication is warranted.

Expression does not:

- inspect telemetry;
- infer the attention reason;
- decide whether to communicate;
- alter Judgement;
- grant authority;
- perform TTS.

Natural Voice remains downstream.

---

# Live Thermal Verification

The autonomous semantic reason + Expression path has been verified against live
Elite telemetry.

Observed live sequence included:

    overheating onset
        ↓
    Reason=OverHeatingStarted
        ↓
    EXPR We're overheating.

    approximately 10 seconds continuous overheating
        ↓
    Reason=SustainedOverHeating
        ↓
    EXPR We're still overheating.

Continued unchanged overheating did not spam.

Cooling reset the episode.

A later overheating episode re-armed both onset and sustained significance.

The 10-second threshold remains an ARGUS contextual threshold.

It is not an Elite Dangerous emergency threshold.

---

# Extended Thermal Research

A deliberate 2026-08-05 live experiment produced:

    HeatWarning at 21:57:44Z
        ↓
    HeatDamage at 21:59:29Z

Elapsed journal time:

**105 seconds**

The Commander independently measured approximately 1 minute 46 seconds to the
later severe visual heat region in that specific experiment.

Visible module degradation / malfunction warnings occurred before the later
HeatDamage event.

SCAVENGER research across EliteDangerousCore, COVAS:NEXT and ObservatoryCore did
not identify a generic public live module-malfunction telemetry event/flag.

The current evidence therefore contains a real observability gap:

    factual overheating known
        ↓
    module deterioration may occur internally
        ↓
    no generic public malfunction signal identified
        ↓
    later HeatDamage may provide new factual deterioration evidence

Do not universalise the observed visual heat percentages or the 105-second
interval.

They describe one ship/build/heating experiment.

---

# SCAVENGER Position

SCAVENGER remains a research / salvage mine.

Current primary reference mines include:

- EDDiscovery;
- EliteDangerousCore;
- COVAS:NEXT;
- ObservatoryCore.

The consolidated research now records:

- Loadout versus ModuleInfo capability evidence;
- module-malfunction observability limits;
- sidecar temporal-coherence rules;
- reader-resilience patterns;
- forward-compatible journal-ingestion patterns;
- deterministic projection / evidence-freshness guidance;
- execution confirmation mechanics;
- exobiology colony-distance / surface-distance research;
- voice and provider plumbing;
- observed-world memory concepts.

Research does not automatically become TODO work.

ARGUS creates the capability question.

SCAVENGER searches for solved peripheral answers.

ARGUS owns the mind.

---

# Voice Position

Broad Voice remains deferred.

The accepted future target is:

- provider-neutral STT, language-model and TTS boundaries;
- local/free-capable implementations first where adequate;
- no required paid or proprietary cognitive provider;
- one stable ARGUS vocal identity;
- highly natural conversational speech as the quality target;
- subtle ship / SRV / helmet post-processing as presentation;
- multi-hour listening comfort;
- deterministic semantic fallback when generative infrastructure fails;
- open-microphone speech treated as evidence, not automatic permission to
  respond;
- addressedness / conversational opportunity interpreted before generative
  participation;
- greater generative freedom for invited low-consequence conversation while
  ARGUS identity and truth boundaries remain intact.

Voice must consume ARGUS cognition.

It must not create a parallel assistant.

---

# Current Deliberate Limits

ARGUS still does not possess:

- a general ship-danger / severity model;
- generic arbitration across every possible simultaneous concern;
- continuous public module-health / malfunction telemetry;
- verified current heatsink capability state from Loadout alone;
- general autonomous physical execution authority;
- broad spoken Voice;
- a model-owned brain.

Capability does not grant authority.

Last-known evidence does not automatically equal current truth.

Attempted action does not automatically equal successful outcome.

---

# Immediate Next Engineering Action

Remain inside:

**Operation COGNITION**

The next accepted bounded slice is:

**persistent overheating significance + factual thermal deterioration**

Start by reviewing the current thermal Context / autonomous attention code and
tests at the actual repository checkpoint.

Then implement one coherent slice that establishes:

1. A further persistent-overheating milestone at approximately 30 seconds of
   continuously proven unresolved overheating.

2. That milestone as an ARGUS behavioural/contextual threshold only — never as
   an invented Elite heat percentage or universal danger threshold.

3. One-shot semantic significance for the persistent condition.

4. A thermal-specific interpretation of actual HeatDamage only where current
   thermal evidence justifies it.

5. Correct precedence with the existing low-fuel + HeatDamage Safety scenario
   so one observation does not create contradictory duplicate behaviour.

6. Deterministic Expression for any newly accepted autonomous semantic reasons.

7. Regression coverage for:
   - timing;
   - no spam;
   - cooling reset / re-arm;
   - transient Status gaps;
   - precedence;
   - expression silence when Judgement says not to communicate.

8. Authoritative solution build and full Core regression suite.

9. Non-destructive live proof of the persistent-duration path.

Do not deliberately damage the ship again merely to reproduce HeatDamage.

The 2026-08-05 experiment already provides live evidence that the event exists
and that the public telemetry has a meaningful deterioration gap.

Do not begin NavRoute, broad Voice, a generic capability ledger or another
telemetry source before this slice is complete unless repository evidence
invalidates the accepted scenario.

---

# Handover Rule

A new Mission Control should be able to determine from this file:

    where ARGUS is
        ↓
    what was completed
        ↓
    what was actually proven
        ↓
    what remains deliberately unresolved
        ↓
    exactly what happens next
        ↓
    where deeper evidence lives

Do not make the Commander reconstruct the present from chat history.