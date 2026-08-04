# Operation SCAVENGER — Research & Salvage Manifest

## Purpose

Operation SCAVENGER examined mature open-source Elite Dangerous projects for solved plumbing, deterministic mechanics, telemetry knowledge, datasets, and infrastructure that ARGUS should not waste time rediscovering.

Primary reference projects examined:

- EDDiscovery
- COVAS:NEXT

The purpose of this operation was not to copy another assistant.

It was to identify solved peripheral engineering that could let ARGUS spend more development effort on its defining capability: its own cognition.

The operation also served as limited ecosystem reconnaissance.

Part of the research question was:

> What have mature Elite Dangerous companion projects already demonstrated,
> and where might ARGUS bring something meaningfully different?

Part of it was equally pragmatic:

> What useful solved engineering or domain knowledge can ARGUS responsibly
> salvage rather than rediscover?

This market / ecosystem perspective does not turn SCAVENGER into a product
comparison or roadmap.

The projects remain reference mines, not definitions of what ARGUS should
become.

---

## Governing Salvage Rules

### ARGUS owns the mind.

Models are replaceable machinery available to ARGUS, not ARGUS himself.

ARGUS owns authoritative State, Context, Understanding, Judgement, objectives, memory semantics, and decisions about whether communication or action is appropriate.

A language model must not become the authoritative owner of those things.

### Scavenge solved plumbing, not foreign cognition.

Good salvage includes:

- sensors
- datasets
- parsers
- deterministic mappings
- telemetry acquisition
- audio plumbing
- device handling
- resilient readers
- developer tooling
- execution mechanics

Do not import another project's cognition merely because it already exists.

### Every future item must earn implementation.

Before implementing any tagged salvage, ask again:

> Is this what ARGUS would do?

Research findings are not architectural commitments.

Future items must be re-evaluated against current ARGUS doctrine before implementation.

---

# Source Findings

## EDDiscovery

EDDiscovery proved especially valuable as a mature reference for:

- exobiology value data
- organic sampling lifecycle semantics
- Status.json field knowledge
- selected hand-item mappings
- NavRoute.json
- Elite sidecar schemas

Its maturity makes it valuable when ARGUS needs authoritative knowledge of established Elite telemetry structures.

ARGUS does not need EDDiscovery's large UI, generic application architecture, exploration/history system, mining/geological systems, or cognition-equivalent decisions.

---

## COVAS:NEXT

COVAS:NEXT proved especially valuable as a reference for:

- Status.json delta observations
- selected weapon changes
- sidecar augmentation
- resilient real-time readers
- journal schema tooling
- deterministic telemetry projections
- locally observed system memory
- dynamic Elite keybindings
- voice infrastructure
- provider abstraction

Its Status handling is particularly close to the desired ARGUS Perception boundary:

    raw Status.json
        ↓
    changed factual evidence
        ↓
    discrete observations

Examples include concepts such as:

- WeaponSelected
- LowFuelWarning
- InDanger
- FuelScoopStarted
- FsdCharging
- LowHealthWarning
- HighGravityWarning

ARGUS should adapt the pattern when useful, not automatically adopt every interpretation.

COVAS:NEXT's assistant brain, prompting architecture, event-importance decisions, application-specific conversation memory, UI, quest framework, and generic tool architecture remain outside the salvage boundary.

---

# Extracted Salvage

## A1 — Exobiology Value Catalogue

**Original reference**

EDDiscovery:
`FrontierData/Enumerations/EstimatedValues.cs`

### ARGUS use

Adapt the proven Frontier species identifier → base value dataset into an ARGUS-owned read-only catalogue.

This provides deterministic exobiology valuation without requiring an external service.

Directly reused source material must retain the required provenance and license notices.

### Status

**EXTRACTED**

ARGUS now owns an exobiology value catalogue behind its own boundary.

---

## A2 — Organic Sampling Lifecycle Semantics

**Original references**

EDDiscovery:
`JournalStatus/Events/JournalDiscoveryScans.cs`

COVAS:NEXT also provided useful reference behavior around transient organic scanning state.

### Learned lifecycle

Relevant organic sampling semantics include:

    Log
        ↓
    Sample
        ↓
    Analyse

with explicit consideration for incomplete, abandoned, interrupted, or completed sequences.

### ARGUS lesson

Persistent unfinished exobiology knowledge and current Commander activity are not the same concept.

ARGUS may know:

> Two samples remain.

without concluding:

> The Commander is currently biologically sampling.

This distinction became important during Operation PERSISTENCE and subsequent live testing.

### Status

**EXTRACTED AND LIVE VERIFIED**

ARGUS can preserve/reconstruct unfinished exobiology progress while avoiding the previous assumption that unfinished progress necessarily proves current BiologicalSampling activity.

---

## A3 — Status.json Perception

**Original references**

EDDiscovery:
`JournalStatus/UIScan/StatusReader.cs`

COVAS:NEXT:
`src/lib/StatusParser.py`

### ARGUS use

Status.json provides authoritative live telemetry that complements the journal.

The COVAS:NEXT delta pattern aligned particularly well with ARGUS:

    Status.json snapshot
        ↓
    compare factual state
        ↓
    meaningful change
        ↓
    Observation
        ↓
    Understanding / Context

Raw Status telemetry must not make Judgement decisions.

### Extracted implementation

ARGUS now has an acquisition boundary for Status.json and Perception infrastructure capable of converting relevant Status changes into observations.

Status acquisition remains separate from Cognition.

### Status

**EXTRACTED, REGRESSION TESTED, AND LIVE VERIFIED**

---

## A4 — Selected Hand-Item / Genetic Sampler Evidence

**Original references**

EDDiscovery:

- `StatusReader.cs`
- `UISelectedWeapon.cs`
- `HandItems.cs`

COVAS:NEXT:

- `src/lib/StatusParser.py`

COVAS:NEXT additionally demonstrated the useful pattern of emitting a selected-weapon observation when the selected OnFoot item changes.

### Live Elite evidence

Live testing confirmed Elite exposes the Genetic Sampler through Status.json as:

    SelectedWeapon:
    "$humanoid_sampletool_name;"

    SelectedWeapon_Localised:
    "Genetic Sampler"

Live testing also confirmed Unarmed as:

    SelectedWeapon:
    "$humanoid_fists_name;"

    SelectedWeapon_Localised:
    "Unarmed"

### ARGUS interpretation

Genetic Sampler selected is legitimate fresh evidence for:

    CommanderActivity.BiologicalSampling

Unarmed does not independently prove another specialized activity.

### Live verification

Verified scenarios include:

    ARGUS running
    Unarmed → Genetic Sampler → Embark
        ↓
    ReturnedToShip | Activity=BiologicalSampling

and:

    ARGUS starts while already OnFoot
    Genetic Sampler already selected
        ↓
    ReturnedToShip | Activity=BiologicalSampling

and:

    OnFoot + Unarmed → Embark
        ↓
    ReturnedToShip | Activity=Idle

This provides a substantially cleaner activity signal than inferring current activity from persistent unfinished ScanOrganic history.

### Status

**EXTRACTED, REGRESSION TESTED, AND LIVE VERIFIED**

---

# Tagged Salvage — Available When Earned

## A5 — NavRoute Parsing / Model Knowledge

**Reference**

EDDiscovery:
`JournalStatus/Events/JournalNavRoute.cs`

COVAS:NEXT also contains simpler route-state handling.

### Potential ARGUS use

When route awareness becomes necessary, adapt the proven NavRoute.json schema rather than rediscovering it.

Potential resulting facts include:

- current destination
- plotted route
- remaining systems
- star classes
- journey progression

These facts belong in ARGUS Perception/Understanding.

They must not directly decide dialogue.

### Status

**TAGGED — NOT IMPLEMENTED**

---

## A6 — Additional Elite Sidecars

Potential sources include:

- Cargo
- Backpack
- ShipLocker
- Modules
- Market
- ModuleInfo
- other authoritative Elite sidecars

### Rule

Do not build a giant generic Elite telemetry subsystem merely because these files exist.

When an accepted ARGUS capability requires one, reuse/adapt mature schema knowledge instead of implementing it blind.

### Status

**TAGGED — IMPLEMENT ONLY WHEN EARNED**

---

# Additional COVAS:NEXT Salvage

## Sidecar Event Augmentation

COVAS:NEXT demonstrates a useful deterministic rule:

    authoritative journal event announces sidecar change
        ↓
    read corresponding sidecar
        ↓
    validate appropriate freshness/timestamp relationship
        ↓
    combine the evidence

This is preferable to blindly polling every Elite sidecar continuously.

**TAGGED FOR FUTURE USE**

---

## Real-Time Reader Resilience

COVAS:NEXT demonstrated retry/recovery behaviour around partial JSON writes and
ingestion failures.

ARGUS adopted the governing principle:

> Frontier writing malformed, incomplete or temporarily inaccessible live
> telemetry must not kill ARGUS.

### ARGUS implementation evidence

During live low-fuel validation, Elite was actively rewriting `Status.json`
while ARGUS attempted to read it.

This reproduced a real:

`System.IO.IOException`

caused by temporary file sharing/access conflict.

`EliteStatusReader` now performs bounded acquisition retries and treats
transient failures as a missed polling snapshot rather than a fatal
application error.

Current handled transient conditions include:

- temporary `IOException`;
- empty intermediate content;
- incomplete / temporarily invalid JSON.

Dedicated regression coverage verifies locked-file and incomplete-JSON
behaviour.

Subsequent live Elite validation completed without recurrence of the crash.

### Status

**IMPLEMENTED, REGRESSION TESTED AND LIVE VERIFIED**


---

## Deterministic Peripheral Projections

COVAS:NEXT maintains bounded specialist projections for concerns such as:

- location
- cargo
- current status
- docking
- missions

ARGUS should not copy that architecture wholesale.

The useful principle is:

> One bounded telemetry concern may own a deterministic projection of the evidence relevant to that concern.

Such projections remain subordinate to ARGUS State, Context and Judgement.

**TAGGED FOR FUTURE USE**

---

## Dynamic Elite Keybinding Discovery

**Reference**

COVAS:NEXT:
`src/lib/EDKeys.py`

The project discovers the player's active `.binds` file, parses primary/secondary mappings, detects changes, and reloads mappings.

### ARGUS relevance

If ARGUS eventually performs Commander-authorized controls, hardcoded keyboard bindings are unacceptable.

ARGUS should understand the Commander's actual Elite bindings.

**TAGGED FOR OPERATION EXECUTION**

---

# Developer Tooling Salvage

## Journal Schema Auditing

**Reference**

COVAS:NEXT:
`src/BuildEventModels.py`

The project can inspect real journal corpora and derive event model shapes from observed data.

This is valuable as development/audit tooling rather than runtime Cognition.

A future ARGUS-native schema auditor could detect evidence such as:

    Body observed as string
    Body observed as number

or other field/type variations before parser assumptions reach production.

This directly addresses the class of telemetry failure encountered during development where real Elite journal data violated an assumed field type.

**DOCUMENT / EXPERIMENT**

---

# Voice and Model Architecture Salvage

Voice plumbing is considered high-value future salvage because it can save substantial peripheral engineering without surrendering ARGUS cognition.

## Governing Boundary

Target architecture:

    Microphone
        ↓
    ISpeechToText
        ↓
    Commander utterance
        ↓
    ARGUS Understanding
        ↓
    State / Context / Judgement
        ↓
    ARGUS Communication
        ↓
    ITextToSpeech
        ↓
    Speakers

Language-model assistance, where used, sits behind an ARGUS-owned replaceable boundary.

Conceptually:

    ARGUS
      ↓
    ILanguageModel
      ↓
    local or optional provider adapter

Possible implementations may eventually include:

- llama.cpp
- Ollama
- LM Studio
- Llama-family models
- Mistral-family models
- other future local models
- optional hosted providers

ARGUS must not depend on provider-specific cognition features.

---

## Provider-Neutral Language Model Boundary

ARGUS should expose an implementation-neutral model contract.

Changing model/provider should require replacing an adapter/configuration rather than rewriting Cognition.

Avoid making core ARGUS architecture depend upon:

- proprietary function calling
- provider-specific tool schemas
- provider-owned memory
- provider-specific conversation state
- paid API availability

The model may assist interpretation or natural-language realization where appropriate.

It does not become authoritative State or Judgement.

**TAKE WHEN LANGUAGE-MODEL INTEGRATION BEGINS**

---

## Provider-Neutral Speech-to-Text Boundary

Speech recognition should sit behind an ARGUS-owned boundary such as:

    ISpeechToText

The implementation may therefore change without rewriting Understanding.

**TAKE DURING OPERATION VOICE**

---

## Provider-Neutral Text-to-Speech Boundary

Speech rendering should sit behind an ARGUS-owned boundary such as:

    ITextToSpeech

Communication determines what ARGUS means to say.

TTS determines how the resulting speech is rendered.

**TAKE DURING OPERATION VOICE**

---

## Asynchronous Speech Queue

COVAS:NEXT demonstrates queued speech playback on a dedicated execution path.

ARGUS speech must not block:

- UI
- telemetry ingestion
- Cognition
- Commander input

**TAKE DURING OPERATION VOICE**

---

## Interruptible Speech / Barge-In

Desired behavior:

    ARGUS speaking
        +
    Commander begins speaking
        ↓
    stop/interrupt ARGUS speech
        ↓
    listen to Commander

This is strongly aligned with ARGUS behaving like a crew member rather than a prerecorded announcement system.

**TAKE / ADAPT**

---

## Speech Lifecycle

Useful speech lifecycle:

    Queued
        ↓
    Speaking
        ↓
    Completed

This can eventually drive actual ARGUS presentation state, including Eye behavior:

    Ready
        ↓
    Speaking
        ↓
    Ready

The visual state should follow real playback state rather than merely the existence of generated text.

**TAKE / ADAPT**

---

## Voice Activity Detection

COVAS:NEXT uses VAD to detect speech onset and pauses marking utterance completion.

ARGUS will likely need this for natural hands-free interaction.

**TAKE / ADAPT**

---

## Microphone Modes

Useful supported interaction patterns include:

- push-to-talk
- push-to-mute
- toggle listening
- automatic voice activation

ARGUS should support the modes justified by eventual UX testing rather than forcing a single interaction style.

**TAKE / ADAPT**

---

## Audio Device Selection and Recovery

ARGUS should eventually support explicit input/output device handling.

Audio failures must remain bounded to the audio subsystem and recover where possible rather than killing ARGUS.

**TAKE / ADAPT**

---

## Elite-Aware Speech Recognition Context

Generic speech recognition may struggle with Elite-specific terminology.

Future STT context may include facts ARGUS already knows, such as:

- current system
- current body
- destination
- nearby locations
- known species
- equipment
- ship names

Example:

    Current system:
    Wregoe QH-G c25-8

Providing contextual vocabulary may improve transcription without allowing the speech recognizer to invent authoritative game state.

**TAKE / EXPERIMENT**

---

## Contextual Comms Audio Treatment

COVAS:NEXT supports environmental TTS processing.

Potential ARGUS application:

- ship speakers
- helmet communications
- SRV radio

Any treatment must be subtle.

ARGUS's identity should remain consistent. The effect should communicate that the transmission medium changed, not that ARGUS became a different character.

**DOCUMENT / EXPERIMENT**

---

# Future ARGUS Applications

The following capabilities were discovered during SCAVENGER but have not earned implementation.

They are breadcrumbs, not commitments.

## B1 — Body Exobiology Knowledge

Combine:

- biological signal count
- detected genera
- analysed organics

Potential question:

> What's left to find on this body?

---

## B2 — Unsold Exobiology Manifest

Potential evidence model:

    ScanOrganic:Analyse
        ↓
    add analysed biological evidence

    SellOrganicData
        ↓
    reconcile sold records

Verified future death/loss semantics must determine when vulnerable records are invalidated.

Potential question:

> What exobiology are we carrying?

---

## B3 — Exobiology Objective Continuity

Current sampling activity may stop while a broader exobiology objective survives transitions such as:

    walking
        ↓
    SRV
        ↓
    ship
        ↓
    relocation
        ↓
    landing

This may eventually require an Objective concept distinct from CommanderActivity.

---

## B4 — Exobiology Risk Judgement

Potential evidence:

- unsold exobiology value
- hull condition
- health
- danger
- distance from safety
- other relevant operational facts

ARGUS Judgement could eventually independently determine that selling valuable data is worth suggesting.

The telemetry does not make that decision.

ARGUS does.

---

## B5 — Career / Lifetime Awareness

Potential facts include:

- jumps
- light-years travelled
- systems visited
- walking distance
- exobiology statistics
- other long-term milestones

This may contribute to long-term crew awareness.

---

## B6 — Financial Journey Ledger

Reconstruct expedition income/expenditure to support questions such as:

> What did we make this expedition?

and eventual profitability awareness.

---

## B7 — Destination / Route Understanding

Combine destination and NavRoute evidence for:

- journey awareness
- remaining jumps
- star classes
- destination progression
- contextual travel behavior

---
## B8 — Danger / Condition Understanding

### Status

**PARTIALLY EXTRACTED — MULTIPLE LIVE-PROVEN SLICES**

Potential evidence includes:

- danger;
- interdiction;
- overheating;
- fuel;
- shields;
- oxygen;
- health;
- hull condition;
- module condition;
- other operational-risk evidence.

These are evidence available to ARGUS Understanding, Context and Judgement.

They do not independently decide whether ARGUS should interrupt, communicate,
act or remain silent.

---

### Extracted capability — Low Fuel

Operation COGNITION earned the first B8 extraction through an accepted safety
judgement need.

Current proven path:

    Status.json Low Fuel flag
        ↓
    StatusPerception
        ↓
    LowFuelWarning Observation
        ↓
    AutonomousAttentionResolver
        ↓
    Safety
        ↓
    Judgement
        ↓
    Interrupt / Guardian

This path is regression tested and live verified.

Live validation confirmed:

- initial low-fuel detection;
- no repeated warning while the condition remained active;
- successful re-arm after fuel recovery;
- successful later Guardian judgement when low fuel returned.

---

### Extracted capability — Bounded Deteriorating Condition

Live journal evidence established `HeatDamage` as a real operational event.

ARGUS subsequently earned one deliberately narrow deterioration rule:

    low fuel already active
        +
    first new HeatDamage
        ↓
    worsening operational situation
        ↓
    Safety
        ↓
    Interrupt / Guardian

Current proven boundaries:

- `HeatDamage` alone is not automatically promoted to Safety;
- the first new `HeatDamage` during an unresolved low-fuel episode may renew
  Safety significance;
- repeated `HeatDamage` during that same episode does not repeatedly interrupt;
- clearing low fuel resets the bounded deterioration episode;
- a later valid episode may re-arm.

This is not a general danger-combination engine.

It is one scenario-driven relationship earned by Cognition.

---

### Extracted capability — Overheating Onset

Live Elite evidence confirmed that Status provides a factual OverHeating flag.

ARGUS now preserves that factual condition as:

`EliteStatus.OverHeatingActive`

and normalises the beginning of an episode into:

`OverHeatingStarted`

Journal `HeatWarning` also provides thermal evidence.

Current Cognition may interpret valid current overheating evidence as:

`AttentionTarget.ShipCondition`

which currently produces:

    Communicate
    Behaviour=Crewmate
    Immediate=False

rather than Guardian interruption.

The intended meaning is:

> This ship condition is worth noticing.

not:

> This is automatically an emergency.

Repeated evidence during the same already-recognised episode does not
continuously claim attention.

Cooling resets the episode and allows later overheating to re-arm.

---

### Extracted capability — Sustained Thermal Context

Live experimentation showed that repeated `HeatWarning` events are not a
reliable clock.

Their spacing can vary.

ARGUS therefore does not infer elapsed overheating time from journal-event
count.

Operation COGNITION introduced explicit temporal Context for an active
overheating episode.

Current path:

    factual OverHeating active
        ↓
    ThermalConditionContext
        ↓
    elapsed time supplied by orchestration
        ↓
    current ARGUS sustained threshold reached
        ↓
    newly significant sustained ShipCondition
        ↓
    one renewed Crewmate communication judgement

Current contextual threshold:

**10 seconds**

This is an ARGUS contextual threshold.

It is not an Elite Dangerous danger threshold.

It must not be documented or expressed as:

> ten seconds above 100% means emergency.

Live validation confirmed:

- one ShipCondition judgement at overheating onset;
- one renewed ShipCondition judgement approximately 10 seconds later while
  overheating remained active;
- no continued autonomous spam while the same sustained condition remained
  unresolved;
- cooling reset the temporal episode;
- a later overheating episode re-armed both onset and sustained recognition.

Observed live example:

    23:45:44  initial ShipCondition
    23:45:54  sustained ShipCondition

    cooling / reset

    23:47:59  new initial ShipCondition
    23:48:09  new sustained ShipCondition

This is evidence of temporal Context, not event-frequency counting.

---

### Thermal Action Boundary

Overheating does not automatically authorize countermeasure use.

A future ARGUS recommendation or delegated heatsink procedure must separately
establish facts such as:

- whether a heatsink launcher is fitted;
- whether it is functional;
- whether ammunition remains;
- current operational circumstances;
- whether deploying one is actually desirable;
- whether the Commander has granted the required authority.

A Commander may intentionally tolerate high heat during operations such as fuel
scooping.

Capability does not grant authority.

---

### Additional Live Research Evidence

Live B8 investigation has also produced real journal evidence including:

- `HeatWarning`;
- `HeatDamage`;
- `HullDamage` with `Health`;
- repeated `ReservoirReplenished` fuel values;
- `FuelScoop`;
- `FSDTarget`;
- `StartJump`;
- `FSDJump`;
- `ModuleInfo`;
- `RebootRepair`;
- docking, repair and refuel lifecycle evidence.

Observed `HullDamage` values included approximately:

- `0.795176`;
- `0.594539`.

The journal showed rapid fuel depletion through repeated
`ReservoirReplenished` events and later explicit `FuelScoop` recovery.

`ModuleInfo` was observed, but the journal event alone did not establish all
desired module-failure semantics.

`RebootRepair` represents an attempted recovery procedure.

It must not be treated as proof that the affected capability became
operational again.

Future recovery cognition should distinguish:

    recovery attempted

from:

    recovery reported successful

and ultimately:

    required function operational again

Do not infer success merely because an action was attempted.

---

### Current Cognitive Implication

Several simultaneous warnings may represent one deteriorating operational
situation.

ARGUS should judge the meaningful situation rather than narrating each
telemetry warning independently.

Temporal persistence may also change the significance of an unresolved
condition without automatically changing it into an emergency.

B8 therefore remains deliberately partial.

ARGUS does not yet possess a general ship-danger or severity model.

Future extraction remains scenario-driven.

Research evidence is not an implementation command.

---

## B9 — Artemis Readiness Clue

An Artemis suit may provide evidence of exobiology readiness or intention.

It must never automatically mean:

    CommanderActivity.BiologicalSampling

Readiness is not activity.

---

## B10 — Smartwatch-Style Milestones

Lifetime counters could support occasional earned observations such as:

- distance walked
- jumps completed
- exploration milestones
- other meaningful career thresholds

These should remain restrained and context-sensitive.

---

## B11 — Elite Sidecar Expansion

Status.json, NavRoute.json, Cargo, Backpack, ShipLocker, Modules and related sidecars form a possible broader ARGUS sensory system.

Add individual senses only when an accepted capability requires them.

---

## B12 — Contextual Audio Presentation

ARGUS may eventually alter subtle audio presentation according to communication medium or environment.

Possible examples:

- ship
- helmet
- SRV

This must remain presentation, not personality replacement.

---

# Execution Patterns Worth Revisiting

## Action Preconditions

Before performing an authorized action, Execution should validate authoritative current state.

Examples:

- do not attempt inappropriate flight controls while docked
- do not assume an action is valid merely because the Commander requested it

Judgement authorizes.

Execution validates whether the authorized action can currently be performed.

---

## Wait for State Confirmation

Sending an input is not proof that the intended action succeeded.

Future pattern:

    Judgement authorizes action
        ↓
    Execution sends control
        ↓
    Perception observes result
        ↓
    authoritative state confirms success/failure

Example:

> Pressed docking request binding

does not equal:

> Docking request succeeded.

---

## Route Plotting / Control Infrastructure

COVAS:NEXT contains solved mechanics around galaxy/system map interaction, route state, destination matching, and confirmation.

Potentially valuable if ARGUS eventually receives authority to plot routes.

**BACK BURNER UNTIL EXECUTION EXISTS**

---

# Observed-World Memory

COVAS:NEXT contains a locally observed system/body database built from game evidence rather than requiring an online universal database.

This suggests a particularly ARGUS-compatible future concept:

> What ARGUS personally knows about the galaxy.

Potential questions:

- Have we been here before?
- What did we find on this body last time?
- Did we already analyse this genus?

This is conceptually different from querying an external universal knowledge service.

It represents shared experience between ARGUS and the Commander.

**PROMINENT FUTURE BREADCRUMB — NOT IMPLEMENTED**

---

# Explicitly Left in the Mine

Operation SCAVENGER intentionally rejected wholesale adoption of:

- EDDiscovery UI
- EDDiscovery's giant exploration/history architecture
- mining/geological functionality unrelated to ARGUS
- generic application architecture
- COVAS:NEXT assistant cognition
- foreign event-importance logic
- foreign prompting architecture as ARGUS reasoning
- application-specific conversation/memory architecture
- giant generic tool layers
- quest systems
- provider-specific intelligence assumptions
- paid-API dependency
- model-owned authoritative State
- model-owned authoritative memory
- model-owned Judgement

ARGUS is not an EDDiscovery fork.

ARGUS is not a COVAS:NEXT fork.

They are mines from which solved engineering knowledge may be responsibly salvaged.

---

# Final Salvage Doctrine

Operation SCAVENGER established the following long-term rule:

> Scavenge sensors, datasets, deterministic mechanics, resilient infrastructure, and solved peripheral plumbing when doing so saves effort and fits ARGUS.

But:

> ARGUS owns the mind.

Perception provides evidence.

State preserves authoritative knowledge.

Understanding proposes meaning.

Context establishes circumstance.

Judgement decides significance and response.

Communication expresses ARGUS's conclusion.

Replaceable models and external infrastructure may assist those systems.

They do not become ARGUS.

Before any tagged item in this document is implemented:

> Re-evaluate against current ARGUS doctrine.

And ask:

> Is this what ARGUS would do?