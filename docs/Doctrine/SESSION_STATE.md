# ARGUS Session State

---

## Document Purpose

This document records one current engineering reality.

It is deliberately volatile.

It should allow a new Mission Control to determine:

- where the repository is;
- what has actually been implemented;
- what has actually been verified;
- what remains incomplete;
- what the exact continuation point is;
- where deeper evidence lives.

Do not append another competing current state beneath this one.

Repository evidence, tests and live validation outrank stale session prose.

---

# Repository Checkpoint

Branch:

`feature/argus-core`

Base checkpoint:

`9597478` - `feat: adopt Composition as the ARGUS Eye renderer`

Current working tree:

**MODIFIED - CODEX I IMPLEMENTED AND HARDENED, NOT YET COMMITTED**

Operation NEW EYES remains safely closed at the base checkpoint.

CODEX I now preserves Frontier's locale-independent biological identifiers
through authoritative State and existing unfinished exobiology Knowledge.

Implemented raw identifiers:

- `GenusId`;
- `SpeciesId`;
- `VariantId`.

They are acquired from authoritative `ScanOrganic` journal evidence.

They remain distinct from:

- localized biological labels;
- ARGUS-owned semantic genus interpretation;
- external specialist taxonomy;
- prediction;
- presentation.

LONG MEMORY preserves the raw identifiers with valid unfinished biological
sampling Knowledge.

SECOND CHANCE invalidates those volatile Commander-held identifiers with the
existing unfinished sampling state after death.

Regression coverage now protects:

- raw identifier acquisition from `ScanOrganic`;
- LONG MEMORY restoration;
- SECOND CHANCE invalidation;
- newest-over-older raw identifier precedence during reverse reconstruction.

Presentation and the Composition Eye were not changed.

The intentional untracked audit artifact remains:

`ARGUS_SOURCE_BUNDLE_CURRENT.txt`

It is not product source and is not part of the CODEX I checkpoint.

Current journal polling configuration:

**2 seconds**

---

# Authoritative Validation

Current CODEX I validation:

**2026-08-09**

Solution build:

**PASS / GIG**

Core regression suite:

**173 total**
**173 passed**
**0 failed**
**0 skipped**

`git diff --check`:

**PASS**

CODEX I validation covers:

- preservation of Frontier `GenusId` / `SpeciesId` / `VariantId`;
- LONG MEMORY restoration;
- SECOND CHANCE invalidation;
- newest-over-older raw identifier reconstruction precedence;
- the existing Core regression suite.

No Presentation or renderer implementation was changed by CODEX I.

---

# Current Engineering Position

ARGUS remains governed by:

> **Brain first. Model last.**

The authoritative responsibility chain remains:

    Elite reality
        â†“
    Perception / Observation
        â†“
    authoritative State and persistent Knowledge
        â†“
    Understanding / Context
        â†“
    Judgement
        â†“
    semantic Expression
        â†“
    replaceable Presentation / Voice

ARGUS owns the mind.

The model is downstream expression machinery.

Mission Control remains presentation and orchestration.

The Eye remains Presentation.

Voice remains downstream delivery machinery.

None of those layers may invent game truth or quietly become the owner of
Understanding or Judgement.

---

# Established Development Method â€” WAREHOUSE FIRST

Operation SCAVENGER has now established a practical winning development method.

When an accepted ARGUS capability requires commodity engineering that mature
Elite Dangerous projects have already solved, Mission Control should search the
warehouse before reinventing it.

Good salvage includes:

- telemetry schemas;
- resilient readers;
- sidecar handling;
- deterministic mechanics;
- stable datasets;
- mature specialist Elite knowledge;
- audio and device plumbing;
- execution mechanics;
- dynamic keybindings;
- action-confirmation patterns;
- developer tooling.

The preferred route is:

    identify ARGUS capability
        â†“
    inspect authoritative evidence
        â†“
    search mature implementations / datasets
        â†“
    verify behaviour, freshness, provenance and licence
        â†“
    adapt the useful plumbing behind an ARGUS-owned boundary
        â†“
    regression test
        â†“
    live validate where Elite behaviour matters

This is not permission to become a fork of another assistant.

Do not import:

- foreign cognition;
- foreign Judgement;
- foreign event-importance policy;
- model-owned State or Memory;
- prompting architecture as ARGUS reasoning;
- giant generic application architecture simply because another project has it.

The governing rule is:

> **Reuse solved plumbing. Preserve ARGUS's mind.**

---

# Proven Cognition

ARGUS already possesses bounded autonomous cognition for established operational
situations including:

- low fuel;
- bounded low-fuel plus HeatDamage deterioration;
- overheating onset;
- sustained overheating;
- persistent overheating;
- overheating with deterioration where evidence supports it;
- canopy breach;
- silence while unchanged unresolved conditions remain active;
- factual reset and re-arm behaviour.

Context may identify circumstances without deciding to speak.

Judgement owns behavioural significance.

Silence remains valid.

---

# Development Voice

Development Voice is implemented and live proven.

Established semantic Expression can pass through the provider-neutral speech
boundary to the temporary Windows development TTS provider.

The temporary Windows voice is not ARGUS's final vocal identity.

Broad Voice remains deferred.

Still not implemented as a finished Voice system:

- speech-to-text;
- VAD;
- wake word;
- addressedness;
- open-microphone conversation;
- final natural TTS;
- interruption / barge-in;
- complete asynchronous speech lifecycle;
- generative phrasing;
- broad provider orchestration.

Voice must remain downstream of ARGUS-owned cognition.

---

# Operation FIELD GUIDE

Status:

**IMPLEMENTED FOUNDATION / EXOBIOLOGY CHAPTER NOT COMPLETE**

FIELD GUIDE established authoritative and semantic exobiology identity from
`ScanOrganic`.

Current Core knowledge preserves:

- genus;
- ARGUS-owned semantic genus identity;
- species;
- variant;
- authoritative three-stage sample progress.

Current known genus vocabulary contains:

- Aleoida;
- Bacterium;
- Cactoida;
- Clypeus;
- Concha;
- Electricae;
- Fonticulua;
- Frutexa;
- Fumerola;
- Fungoida;
- Osseus;
- Recepta;
- Stratum;
- Tubus;
- Tussock;
- Radicoida.

Unknown identity remains Unknown.

Presentation may select a biological glyph only from established semantic
identity.

Presentation does not predict the organism.

---

# Operation LONG MEMORY

Valid unfinished biological sample progress may survive ARGUS restart and
reconstruction.

Remembered unfinished progress does not mean the Commander is currently
sampling.

Established visual rule:

    remembered progress
        â†“
    quiet retained process rings

while:

    fresh ScanOrganic
        â†“
    transient process animation

Persistent Knowledge and current Activity remain separate responsibilities.

---

# Operation SECOND CHANCE

Death is an invalidation boundary for volatile Commander-held unfinished
sampling state.

Reverse reconstruction must not resurrect a pre-death unfinished sampling cycle.

A newer valid post-resurrection `ScanOrganic` event wins over the older death
boundary.

This rule applies to Commander-held operational sampling state.

Future world/body biological knowledge is a different responsibility and may
remain true after Commander death.

---

# Operation NEW EYES

Status:

**IMPLEMENTED / LIVE ACCEPTED / CHECKPOINTED**

The old active WPF Eye has been replaced in Mission Control by the Composition
renderer.

Current presentation arrangement:

    ARGUS semantic VisualRequest
        â†“
    Mission Control presentation/orchestration
        â†“
    CompositionEyeBridge
        â†“
    one-way semantic named-pipe messages
        â†“
    Argus.EyePrototype sidecar
        â†“
    native transparent Win32 host
        â†“
    ContentIsland / DesktopChildSiteBridge
        â†“
    Microsoft.UI.Composition renderer

The Eye sidecar does not read Elite telemetry.

It does not own authoritative State.

It does not perform Understanding.

It does not perform Judgement.

It renders established presentation meaning.

Mission Control still owns:

- lifecycle/orchestration;
- chat mode;
- semantic presentation requests;
- Eye bounds and visibility;
- sidecar ownership.

The legacy WPF Eye implementation remains in source as reference/rollback
evidence but is not instantiated by Mission Control.

---

# NEW EYES Live Acceptance

The accepted renderer preserves:

- canonical ARGUS Eye identity;
- E2 emitter identity;
- mechanical ring structure;
- semantic visual requests;
- biological process rings;
- genus-aware resolution capability;
- one-shot boot choreography;
- smooth Composition animation.

The current production shell is transparent.

The previous opaque WinUI shell problem is resolved.

Mission Control can:

- launch the Eye sidecar;
- position it over the Eye anchor;
- move it with Mission Control;
- hide it when entering Chat;
- restore it at the correct position when returning to Eye mode;
- close without intentionally leaving a sidecar process behind.

Development startup was reduced from approximately nine seconds to approximately
two seconds by launching the already-built Eye executable directly instead of
invoking a redundant `dotnet run` build path.

The Commander accepted approximately two seconds as satisfactory for the current
development workflow.

---

# NEW EYES Final Visual Acceptance

Final polish corrected the perceived weakness of the Composition cyan structure
when viewed against light backgrounds.

The visual hierarchy now intentionally preserves:

- stronger but still restrained outer structural readability;
- slightly quieter middle ghost structure;
- cyan mechanical presence;
- semantic green dominance;
- E2 identity.

The final orphaned hairline guide left behind when the secondary mechanism moved
inward was returned to its matching innermost assembly.

Final accepted relationship:

    secondary mechanism radius 47
    companion hairline radius 44

The Commander explicitly accepted the final result as clean.

Do not reopen renderer tuning casually.

Future visual change must be justified by a concrete presentation problem.

---

# FIELD GUIDE Visual Law

The current biological presentation law remains:

> **Rings = process.**
>
> **Emitter = meaning.**

Biological process uses semantic green distinct from cyan machinery.

Process progression resolves inward:

    1 / 3
        outer

    2 / 3
        outer + middle

    3 / 3
        all three
        then resolution inward

The current mechanical assembly is shared:

> **RIDING SHOTGUN**

Semantic green rides the same mechanical ring system rather than creating a
second unrelated instrument.

---

# Exobiology Expedition Understanding

This chapter is **NOT FINISHED**.

FIELD GUIDE established confirmed sample identity and visual semantics.

The larger expedition intelligence still requires work spanning:

    FSS / exploration evidence
        â†“
    biological body interest
        â†“
    DSS / SAASignalsFound
        â†“
    environmental eligibility / prediction
        â†“
    explicit biological certainty
        â†“
    ScanOrganic confirmation
        â†“
    unsold biological findings
        â†“
    SellOrganicData reconciliation
        â†“
    expedition Memory
        â†“
    Judgement
        â†“
    useful Expression

Important certainty ladder:

    possible
        â†“
    predicted
        â†“
    genus confirmed
        â†“
    species confirmed
        â†“
    variant confirmed
        â†“
    sample complete
        â†“
    sold
        â†“
    shared history

Environmental conditions do not prove presence.

ARGUS may eventually say:

> Conditions match Electricae.

That does not mean ARGUS may say:

> Electricae is here.

Prediction and confirmation must remain separate.

---

# Operation CODEX / BIO AUDIT — ACTIVE

Status:

**PHASE 1 RESEARCH COMPLETE ENOUGH TO SUPPORT THE FIRST BOUNDED IMPLEMENTATION**

CODEX remains Priority 0.

It is not complete.

Phase 1 established that ARGUS's current `ExobiologyGenus` vocabulary is not a
universal taxonomy for everything compatible with biological sampling.

The wider research catalogue includes:

- established Odyssey genera;
- legacy sampleable biological identities that do not all fit the same
  genus -> species -> variant hierarchy;
- newer biology such as Radicoida;
- separate xeno / Thargoid biological material requiring its own evidence
  boundary.

Do not expand `ExobiologyGenus` merely to force all sampleable biology into one
enum.

Frontier's raw biological identifiers are valuable authoritative evidence and
must survive localization.

That finding earned CODEX I.

CODEX I preserves:

    raw Frontier identity
        +
    localized biological labels
        +
    ARGUS semantic interpretation

without collapsing those responsibilities.

## Current provenance findings

ObservatoryCore is especially useful for real journal identifier handling and
deterministic colony-separation mechanics.

EliteDangerousCore / EDDiscovery remain mature telemetry and historical
specialist-data mines, but some exobiology valuation data appears stale at the
newest edge of the game.

Newer specialist/community datasets are useful freshness checks but their
application-specific normalization must not automatically become ARGUS
taxonomy.

The Elite community wiki remains a high-value research source for morphology,
environmental claims, imagery and newer discoveries.

It remains external specialist/community knowledge rather than authoritative
live game truth.

## Remaining CODEX work

Continue the provenance-backed biological ledger before broad environmental
prediction.

Establish, per biological fact where practical:

- authoritative / raw identity;
- classification;
- morphology;
- atmosphere and body restrictions;
- gravity / temperature limits;
- volcanism;
- stellar / nebular / regional constraints;
- colony separation;
- current valuation;
- variant rules;
- provenance;
- freshness;
- confidence;
- discrepancy notes.

Current value data must not yet drive autonomous financial Judgement as though
it were guaranteed current truth.

Future `SellOrganicData` evidence can provide authoritative transaction
reconciliation.

Environmental eligibility is prediction evidence.

It is not confirmed biological presence.

Preserve:

    possible
        ↓
    predicted
        ↓
    genus confirmed
        ↓
    species confirmed
        ↓
    variant confirmed
        ↓
    sample complete
        ↓
    sold
        ↓
    shared history

---

# Biological Glyph Direction

Do not continue the full genus glyph catalogue before CODEX resolves taxonomy.

Current reviewed/accepted visual work includes examples such as:

- Bacterium;
- Aleoida;
- Cactoida;
- Clypeus;
- Electricae;
- Fonticulua;
- generic biological fallback.

Unknown or unvalidated biological identity should continue to use the generic
fallback.

A future glyph-development harness may use a stable carousel:

- genus name visible;
- approximately 2 to 2.5 seconds per glyph;
- no need to replay the full 1/3 â†’ 2/3 â†’ 3/3 process movie for every glyph.

A possible future polish is slightly longer biological resolution dwell.

That is not the next priority.

---

# SCAVENGER Direction

SCAVENGER remains an active engineering method.

It is a warehouse, not an architecture.

Search it before rebuilding solved Elite engineering.

Current relevant research directions include:

- exobiology occurrence conditions;
- environmental eligibility;
- BioInsights / specialist biological narrowing;
- colony separation;
- terrain search knowledge;
- value data;
- body-level biological memory;
- Elite sidecars when earned;
- Voice plumbing when Voice returns;
- execution mechanics when delegated procedures earn them.

Preserve:

    authoritative live evidence
        â‰ 
    trusted specialist knowledge
        â‰ 
    inference
        â‰ 
    Judgement

---

# Memory Direction

Future Memory should distinguish:

    Commander lifetime history
        â‰ 
    current expedition
        â‰ 
    ARGUS shared history

Elite `Statistics` may provide authoritative lifetime snapshots.

ARGUS must not pretend that events predating ARGUS were shared experiences.

Shared Memory should eventually support continuity such as:

- places visited together;
- biological discoveries;
- expedition milestones;
- meaningful sales/profits;
- close calls;
- repeated destinations;
- repeated activities.

The goal is lived continuity, not a statistics dashboard.

---

# Research Pins â€” NOT AUTOMATIC IMPLEMENTATION

## Elite Dangerous Operations

Perform an observability survey before architecture.

Determine what legitimate telemetry exposes around:

- acceptance;
- Runner / instance lifecycle;
- stages;
- objectives;
- deployment;
- death / redeployment;
- completion / failure;
- rewards.

Also establish whether Operations death/redeployment affects current
`Died` / `Resurrect` assumptions.

Target:

contextual operational awareness and Judgement.

Do not build a walkthrough narrator.

## Rhino / Surface Mining

Await reproducible game evidence.

Capture legitimate journal / Status / sidecar telemetry before designing the
capability.

## NavRoute

Research and mature plumbing exist.

Do not implement NavRoute merely because it is available.

Reconsider only when an accepted ARGUS capability genuinely needs route
awareness.

## Broad Voice

Development output is proven.

Broad Voice expansion remains deferred until deeper Understanding and Judgement
justify it.

## Renderer Packaging / Protocol Expansion

Current direct development executable launch is acceptable.

Do not add packaging abstractions, acknowledgements, two-way IPC or a universal
renderer service unless reliability or distribution needs earn the complexity.

---

# Exact Immediate Next Action

Complete the CODEX I repository checkpoint.

Before new capability work:

1. review the complete CODEX I implementation and continuity diff;
2. deliberately stage the five CODEX I source/test files and the three
   continuity files;
3. do not stage `ARGUS_SOURCE_BUNDLE_CURRENT.txt`;
4. commit descriptively;
5. push;
6. verify clean/synchronized repository state.

After CODEX I is safely checkpointed:

> **Continue Operation CODEX / BIO AUDIT.**

The next research focus is the provenance-backed biological dossier:

- finish taxonomy/classification reconciliation;
- verify unresolved raw identities, especially newer biology;
- continue morphology validation for future glyph work;
- reconcile colony separation and occurrence constraints;
- audit current exobiology valuation freshness;
- preserve genuine disagreements instead of manufacturing certainty.

Do not begin the broad glyph batch yet.

Do not begin broad Voice.

Do not implement NavRoute.

Do not build an occurrence database until CODEX earns the smallest useful
implementation shape.

---

# Handover Rule

A new Mission Control must be able to determine from this file:

    what ARGUS is
        â†“
    what is implemented
        â†“
    what is verified
        â†“
    what was discussed but not implemented
        â†“
    what happens next
        â†“
    why
        â†“
    where evidence lives

Do not make the Commander reconstruct current reality from chat history.