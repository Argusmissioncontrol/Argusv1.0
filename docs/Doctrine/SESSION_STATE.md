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

`41dad07` - `feat: add biological survey world knowledge`

Current checkpoint:

**OPERATION CODEX IV — JOURNAL-BACKED BIOLOGICAL SURVEY RECOVERY**

Tracked repository state represented by this document:

**CLEAN AFTER CODEX IV CHECKPOINT COMMIT**

The exact commit hash is obtained from Git:

`git log -1 --oneline --decorate`

CODEX IV adds bounded restart recovery for CODEX III biological survey
World Knowledge.

The available Frontier journal corpus remains the durable evidence source.

ARGUS does not introduce a biological survey database, generic persistence
framework, or duplicate authority.

At Mission Control startup:

1. available Elite journal files are aggregated chronologically once;
2. historical `FSSBodySignals` and `SAASignalsFound` evidence is replayed into
   `BiologicalSurveyKnowledge`;
3. this replay does not reconstruct or mutate `CommanderState`;
4. normal 2-second journal polling then continues using the existing bounded
   operational history path.

The full-history recovery replay occurs once per ARGUS process.

CODEX III fact-level freshness makes subsequent overlapping journal evidence
safe.

Measured local corpus at design time:

- 71 journal files;
- 14.96 MB;
- 227 `FSSBodySignals` events;
- 100 `SAASignalsFound` events;
- 71 genus-bearing `SAASignalsFound` events;
- 200 unique body keys;
- 10 unique raw genus identifiers;
- 235 ms measured one-time scan;
- zero malformed relevant lines.

This measurement justified journal-backed recovery over a new persisted cache or
database.

Recovery truth is bounded by the Frontier journal files actually available on
disk.

ARGUS does not claim knowledge for deleted, unavailable, or pre-journal
Commander history.

The intentional untracked audit artifact remains:

`ARGUS_SOURCE_BUNDLE_CURRENT.txt`

It is not part of the Git checkpoint.

Current journal polling configuration:

**2 seconds**

---

# Authoritative Validation

Current CODEX IV checkpoint validation:

**2026-08-09**

Solution build:

**PASS / GIG**

Core regression suite:

**210 total**
**210 passed**
**0 failed**
**0 skipped**

`git diff --check`:

**PASS**

Validated CODEX IV behaviour includes:

- chronological all-journal aggregation;
- one-time historical survey recovery entry point;
- historical recovery without CommanderState mutation;
- recovered World Knowledge surviving subsequent bounded Build calls;
- candidate-line filtering before JSON parsing;
- continued CODEX III freshness semantics;
- normal bounded operational polling remaining separate.

Measured recovery design evidence:

- 71 journal files;
- 14.96 MB corpus;
- 235 ms one-time survey scan.

No biological persistence database or cache was added.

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

**CODEX I THROUGH CODEX IV IMPLEMENTED**

Operation CODEX remains Priority 0.

It is not complete.

## CODEX I — raw specimen identity

ARGUS preserves Frontier:

- `GenusId`;
- `SpeciesId`;
- `VariantId`.

## CODEX II — locale-independent semantic genus

Known Frontier raw Odyssey genus IDs drive semantic `ExobiologyGenus`.

Raw identity outranks conflicting localized presentation text.

Legacy and xeno identities remain outside the Odyssey genus vocabulary unless a
future model deliberately earns them.

## CODEX III — body biological survey Knowledge

ARGUS owns accumulated body-level FSS/DSS biological facts separately from
Commander sample State.

Bodies are keyed by:

`SystemAddress + BodyID`

Fact-level timestamps protect newer survey truth against stale replay.

## CODEX IV — journal-backed restart recovery

At startup, Mission Control performs one chronological replay of the available
Elite journal corpus into biological survey World Knowledge.

Historical recovery:

- does not mutate `CommanderState`;
- does not run every 2-second polling cycle;
- does not create a duplicate biological database;
- treats Frontier journals as evidence authority;
- naturally inherits CODEX III freshness rules.

The normal bounded operational journal path remains unchanged.

The design was justified by measurement of the current corpus:

- 14.96 MB;
- 71 journals;
- 235 ms full survey scan.

Therefore a database or persisted biological cache does not currently pass the
Gain Test.

Recovery completeness is limited to journal evidence actually available on
disk.

## Remaining CODEX work

Continue research and reconciliation around:

- Radicoida raw Frontier identity;
- legacy sampleable biological hierarchy;
- xeno / Thargoid `ScanOrganic` semantics;
- environmental occurrence rules;
- genetic colony separation;
- valuation authority and freshness;
- actual `SellOrganicData` transaction reconciliation;
- morphology validation before broad glyph expansion.

Do not invent unresolved biological truth.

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

CODEX I through IV are checkpointed foundations.

Restart recovery for body biological survey Knowledge is now solved cheaply from
available journal evidence.

Do not add a database unless future measured scale or capability requires it.

Immediate priorities:

1. verify the exact Frontier Radicoida raw identity from primary journal
   evidence;
2. obtain real legacy sampleable biology `ScanOrganic` evidence;
3. obtain real xeno / Thargoid `ScanOrganic` evidence;
4. reconcile colony-separation data and confidence;
5. reconcile current exobiology valuation;
6. use future `SellOrganicData` journal evidence to distinguish estimated
   Knowledge from realized transaction truth;
7. continue morphology validation before implementing the remaining glyph set.

Keep evidence roles distinct:

- FSS = biological interest;
- DSS / `SAASignalsFound` = body survey confirmation;
- CODEX environmental rules = prediction;
- `ScanOrganic` = specimen/sample confirmation;
- `SellOrganicData` = realized transaction truth.

Do not expand `ExobiologyGenus` merely because something is sampleable.

Do not implement NavRoute.

Do not broaden Voice.

Do not reopen NEW EYES without a concrete defect.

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