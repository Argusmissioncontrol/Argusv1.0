# ARGUS Engineering Backlog

This document tracks accepted actionable engineering work.

Completed historical work belongs in Git history, Session State and specialist
records rather than remaining forever in the active backlog.

Deferred work must preserve:

- why it is deferred;
- what would cause reconsideration.

Repository truth belongs in `SESSION_STATE.md`.

---

# PRIORITY 0 — OPERATION CODEX / BIO AUDIT

Goal:

Turn exobiology specialist research and Frontier evidence into provenance-backed
ARGUS Knowledge without inventing certainty.

FIELD GUIDE remains an implemented foundation.

It is not the complete exobiology chapter.

## Completed CODEX foundations

### CODEX I — Frontier biological identifiers

**IMPLEMENTED / CHECKPOINTED**

ARGUS preserves:

- `GenusId`;
- `SpeciesId`;
- `VariantId`.

### CODEX II — locale-independent semantic genus

**IMPLEMENTED / CHECKPOINTED**

Known raw Odyssey genus identifiers drive `ExobiologyGenus`.

Localized genus labels are fallback evidence.

Legacy/xeno biology remains outside the Odyssey genus enum.

Newest specimen identity owns the reconstructed sampling snapshot.

### CODEX III — body biological survey Knowledge

**IMPLEMENTED / CHECKPOINTED**

ARGUS now owns accumulated body-level biological survey Knowledge separately
from Commander sample State.

Body key:

`SystemAddress + BodyID`

`FSSBodySignals` may establish:

- biological signal count.

`SAASignalsFound` may establish:

- biological signal count;
- raw surveyed genus identifiers;
- localized genus labels;
- semantic Odyssey genus where CODEX II knows the mapping.

Fact-level timestamps prevent stale replay from downgrading newer survey truth.

World survey Knowledge is not invalidated by Commander death.

Durable recovery across process restart remains unresolved.

## Remaining Priority 0 work

Continue the provenance-backed biological dossier.

Research / reconcile:

- restart/lifetime recovery for body survey Knowledge;
- Radicoida raw Frontier identity;
- legacy sample hierarchy;
- xeno / Thargoid sampler semantics;
- body/environment occurrence constraints;
- colony separation;
- species/variant conditions;
- current valuation;
- `SellOrganicData` transaction reconciliation;
- source provenance;
- freshness;
- confidence;
- discrepancies.

FSS/DSS certainty must remain explicit:

- FSS signal count is biological interest;
- DSS genus evidence is survey confirmation;
- environmental compatibility is prediction;
- `ScanOrganic` is specimen confirmation.

Current valuation data is not sufficiently reconciled for confident autonomous
financial Judgement.

Biological glyph expansion remains downstream of morphology and identity
reconciliation.

Do not silently reconcile conflicting sources.

---

# PRIORITY 1 — EXOBIOLOGY EXPEDITION UNDERSTANDING
After the CODEX audit establishes trustworthy knowledge, select the smallest
useful vertical slice.

Unimplemented expedition layers include:

- FSS biological-interest evidence;
- DSS / `SAASignalsFound`;
- body-level biological Knowledge;
- predicted candidate biology;
- confirmed versus predicted identity;
- unsold completed organics;
- `SellOrganicData` transaction reconciliation;
- expedition biological Memory;
- useful biological Judgement;
- restrained contextual Expression.

Do not duplicate Elite's heatmap.

Do not create a universal exploration subsystem merely because events exist.

---

# BIOLOGICAL GLYPH CATALOGUE â€” DEFERRED PENDING CODEX

Reason:

Current external taxonomy/category claims are not yet sufficiently reconciled to
justify blindly expanding ARGUS's semantic genus vocabulary.

Reconsider when:

CODEX has established the sampler taxonomy and provenance.

Until then:

- keep confirmed known mappings;
- use generic biological fallback for unknown/unvalidated identities;
- do not manufacture glyphs for questionable categories.

Accepted visual examples include:

- Bacterium;
- Aleoida;
- Cactoida;
- Clypeus;
- Electricae;
- Fonticulua;
- generic fallback.

Possible later polish:

increase biological resolution peak dwell to roughly 0.8â€“1.2 seconds if live
experience still benefits.

Not current priority.

---

# SCAVENGER â€” PERMANENT DEVELOPMENT METHOD

Before rebuilding commodity Elite engineering:

> **SEARCH THE WAREHOUSE.**

Winning formula:

1. ARGUS determines the capability it needs.
2. Inspect legitimate Elite evidence.
3. Search mature implementations and specialist data for solved plumbing.
4. Verify behaviour, freshness, licence and provenance.
5. Adapt only the useful mechanism behind an ARGUS-owned boundary.
6. Keep foreign cognition out.
7. Regression test.
8. Live validate assumptions that depend on Elite.

Good salvage:

- telemetry readers;
- schemas;
- sidecars;
- parsers;
- deterministic mechanics;
- stable datasets;
- specialist Elite domain knowledge;
- audio/device plumbing;
- keybindings;
- execution mechanics;
- developer tooling.

Do not reinvent known plumbing merely to make it "ours."

ARGUS ownership comes from semantic responsibility and boundaries, not from
rewriting every solved algorithm from scratch.

---

# SCAVENGER A8 â€” EXOBIOLOGY OCCURRENCE CONDITIONS

Status:

**RESEARCH NEXT / NOT IMPLEMENTED**

Purpose:

Establish environmental eligibility and occurrence knowledge suitable for CODEX.

Investigate:

- atmosphere requirements;
- body classes;
- gravity limits;
- temperature bands;
- volcanism;
- stellar / nebular / regional requirements;
- genetic separation;
- species and variant narrowing;
- value data;
- terrain-search heuristics.

Important rule:

    environment matches
        â‰ 
    organism confirmed present

Preserve source provenance and certainty.

---

# BODY-LEVEL BIOLOGICAL MEMORY â€” FUTURE

Potential questions:

- Have we visited this body before?
- What biological signals did we observe?
- What did we confirm?
- What remains unresolved?
- Did we sell those findings?
- Did ARGUS and the Commander discover this together?

Reconsider when CODEX and expedition Knowledge provide a stable semantic model.

---

# COMMANDER / SHARED MEMORY â€” FUTURE

Keep separate:

    Commander lifetime
        â‰ 
    current expedition
        â‰ 
    ARGUS shared history

Potential source:

Elite `Statistics`.

Do not turn Memory into a vocal spreadsheet.

Reconsider when retained history improves Context, Judgement or companionship.

---

# ELITE DANGEROUS OPERATIONS â€” RESEARCH PIN

Status:

**NOT IMPLEMENTED**

First action must be an observability survey of a real Operation.

Questions include:

- acceptance evidence;
- Runner / instance lifecycle;
- stage/objective changes;
- deployment;
- death/redeployment;
- success/failure;
- reward evidence;
- interaction with existing death/reconstruction assumptions.

Target:

contextual operational awareness.

Do not build an objective walkthrough bot.

---

# RHINO / SURFACE MINING â€” RESEARCH PIN

Status:

**NOT IMPLEMENTED**

Await testable gameplay evidence.

Capture legitimate telemetry before designing architecture.

Do not infer a mining model from assumptions.

---

# NAVROUTE â€” DEFERRED

Status:

**RESEARCH EXISTS / NOT IMPLEMENTED**

Reason:

Availability of plumbing does not itself create an ARGUS capability need.

Reconsider when:

route awareness provides a concrete gain to Understanding, Judgement, Memory or
Commander experience.

When earned, adapt mature NavRoute schema handling rather than rediscovering the
format.

---

# BROAD VOICE â€” DEFERRED

Development speech output is already proven.

Deferred:

- STT;
- VAD;
- wake word;
- addressedness;
- natural final TTS;
- interruption;
- barge-in;
- broader conversation;
- generative natural Expression.

Reason:

deeper Understanding and Judgement remain the strategic priority.

Voice must not become a parallel generic assistant.

---

# NEW EYES FOLLOW-ONS â€” DEFERRED

Current Composition sidecar is accepted.

Do not immediately build:

- two-way acknowledgement protocol;
- renderer service abstraction;
- elaborate packaging launcher;
- global topmost behaviour;
- another rendering framework;
- Mission Control rewrite.

Reconsider only when distribution, reliability or new presentation capability
provides a concrete Gain Test result.

The legacy WPF Eye may remain as reference/rollback source during the transition.

Remove it only when that reference no longer provides practical value.

---

# ARCHITECTURAL DISCIPLINE

For every proposed capability ask:

1. What does the Commander gain?
2. What evidence exists?
3. Who owns the truth?
4. Is this State, Knowledge, Context, Understanding, Judgement, Expression or
   Presentation?
5. Has somebody already solved the plumbing?
6. Does a new abstraction actually earn its complexity?

Truth outranks fluency.

Unknown outranks invention.

Capability never automatically grants authority.

The Commander remains the protagonist.