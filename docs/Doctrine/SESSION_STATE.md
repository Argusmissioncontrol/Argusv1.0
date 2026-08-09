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

Previous checkpoint:

`0f60953` - `feat: resolve exobiology genus from Frontier identifiers`

Current checkpoint:

**OPERATION CODEX III — BODY BIOLOGICAL SURVEY KNOWLEDGE**

Tracked repository state represented by this document:

**CLEAN AFTER CODEX III CHECKPOINT COMMIT**

The exact commit hash is obtained from Git:

`git log -1 --oneline --decorate`

CODEX III adds ARGUS-owned body-level biological World Knowledge.

The authoritative body correlation key is:

`SystemAddress + BodyID`

Body names remain human-facing labels rather than the primary key.

Supported journal evidence:

### `FSSBodySignals`

When Frontier explicitly reports a biological signal entry, ARGUS records:

- body identity;
- body name when supplied;
- biological signal count;
- observation timestamp when supplied.

This establishes:

**authoritative biological interest**

It does not establish genus identity.

### `SAASignalsFound`

ARGUS records:

- body identity;
- biological signal count when supplied;
- raw Frontier genus identifiers;
- localized genus labels;
- known semantic `ExobiologyGenus` through CODEX II;
- observation timestamp.

This establishes:

**survey-confirmed genus presence**

It does not mean ARGUS inferred the biology from environment.

It also does not by itself mean the Commander completed a DSS action at that
moment.

`SAAScanComplete` remains an action/event fact distinct from the world facts in
`SAASignalsFound`.

CODEX III World Knowledge remains separate from:

- `CommanderState`;
- current Genetic Sampler progress;
- current Commander Activity;
- environmental prediction;
- Presentation.

Commander death does not erase observed planetary biological survey facts.

Fact freshness is tracked independently.

Newer FSS signal evidence may replace older FSS signal evidence.

Newer DSS genus evidence may replace older DSS genus evidence.

Older replay cannot downgrade newer timestamped knowledge.

Untimestamped evidence may establish a missing fact but cannot overwrite newer
timestamped truth.

Durable recovery of all body survey Knowledge after ARGUS process restart is
**not yet implemented**.

The current CODEX III owner accumulates Knowledge within the running service.

Restart/lifetime recovery remains a separate earned persistence problem.

The intentional untracked audit artifact remains:

`ARGUS_SOURCE_BUNDLE_CURRENT.txt`

It is not part of the Git checkpoint.

Current journal polling configuration:

**2 seconds**

---

# Authoritative Validation

Current CODEX III checkpoint validation:

**2026-08-09**

Solution build:

**PASS / GIG**

Core regression suite:

**207 total**
**207 passed**
**0 failed**
**0 skipped**

`git diff --check`:

**PASS**

Validated CODEX III behaviour includes:

- FSS biological signal count acquisition;
- DSS survey-confirmed genus acquisition;
- `SystemAddress + BodyID` body correlation;
- raw genus identity preservation;
- CODEX II semantic genus resolution;
- legacy identity preservation without Odyssey coercion;
- repeated survey replay idempotence;
- World Knowledge / CommanderState separation;
- survival of body survey Knowledge across Commander death;
- independent fact-level freshness;
- stale FSS replay rejection;
- stale DSS replay rejection;
- newer authoritative survey replacement;
- untimestamped evidence restraint.

CODEX III does not yet claim durable body-survey recovery across ARGUS process
restart.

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

**CODEX I, CODEX II AND CODEX III IMPLEMENTED**

Operation CODEX remains Priority 0.

It is not complete.

## CODEX I — raw specimen identity

ARGUS preserves Frontier:

- `GenusId`;
- `SpeciesId`;
- `VariantId`.

LONG MEMORY carries valid unfinished Commander-held biological sampling state.

SECOND CHANCE invalidates that volatile state after death.

## CODEX II — locale-independent semantic genus

Known Frontier raw Odyssey genus IDs drive semantic `ExobiologyGenus`.

Localized names remain narrow compatibility fallback / display evidence.

Raw identity outranks conflicting localized text.

Legacy and xeno biology are not coerced into the Odyssey genus vocabulary.

The newest valid `ScanOrganic` owns its biological snapshot.

Older scans cannot donate mismatched missing fields.

## CODEX III — body biological survey Knowledge

ARGUS now owns accumulated body-level biological survey facts separately from
Commander sample State.

`FSSBodySignals` can establish:

- biological signal count.

`SAASignalsFound` can establish:

- biological signal count;
- raw surveyed genus identities;
- localized genus names;
- known semantic genus identities.

Bodies are keyed by:

`SystemAddress + BodyID`

World Knowledge survives Commander death.

Fact-level timestamps protect Knowledge against stale journal replay.

The current service does not yet claim durable cross-process persistence.

## Evidence ladder

The working biological certainty model is now:

    biological interest
        ↓
    candidate predicted
        ↓
    genus survey-confirmed
        ↓
    specimen confirmed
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

Environmental CODEX rules may later create candidate predictions.

They must not overwrite or compete with stronger Frontier survey evidence.

## Remaining CODEX work

Continue research and reconciliation around:

- verified Radicoida raw Frontier identity;
- legacy sampleable biological hierarchy;
- xeno / Thargoid `ScanOrganic` semantics;
- full body/environment occurrence rules;
- genetic colony separation;
- current valuation;
- actual `SellOrganicData` reconciliation;
- fact-level provenance and freshness;
- durable cross-restart survey Knowledge;
- morphology validation before the broad glyph batch.

Current value data must not yet drive confident autonomous financial Judgement
as though it were guaranteed transaction truth.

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

Continue:

> **Operation CODEX / BIO AUDIT — PHASE 2**

CODEX I through III are checkpointed foundations.

The next work should deepen biological Knowledge without prematurely building a
universal database.

Immediate research / design priorities:

1. determine the smallest correct recovery path for body biological survey
   Knowledge across an ARGUS restart;
2. verify Radicoida's exact raw Frontier journal identity;
3. obtain real legacy and xeno biological sampling journal evidence;
4. continue colony-separation and environmental occurrence reconciliation;
5. reconcile exobiology valuation against maintained sources;
6. use the Commander's eventual `SellOrganicData` event as live transaction
   calibration;
7. continue morphology validation before the remaining glyph batch.

Keep FSS/DSS evidence distinct:

- `FSSBodySignals` = body biological interest;
- `SAASignalsFound` = body survey facts;
- `SAAScanComplete` = mapping action;
- `ScanOrganic` = specimen/sample confirmation;
- `SellOrganicData` = transaction truth.

Do not expand `ExobiologyGenus` merely because something is sampleable.

Do not invent unresolved raw identifiers.

Do not begin broad Voice.

Do not implement NavRoute.

Do not reopen NEW EYES without a concrete presentation defect.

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