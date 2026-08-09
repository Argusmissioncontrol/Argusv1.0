# ARGUS Engineering Backlog

This document tracks accepted actionable engineering work.

Repository truth belongs in `docs/Doctrine/SESSION_STATE.md`.

Completed historical work belongs in Git history and specialist records rather
than remaining forever in the active backlog.

Deferred work must preserve why it is deferred and what would justify
reconsideration.

---

# PRIORITY 0 - CLOSE CODEX VII / RANGE

Status:

**IMPLEMENTED / AUTOMATED GREEN / PARTIALLY LIVE ACCEPTED**

RANGE already has live proof for:

- fresh sample anchor creation;
- 500 m Bacterium rule;
- one-shot threshold transition at 503 m;
- sample-2 anchor replacement;
- second one-shot threshold transition at 510 m;
- no fabricated coordinate anchor from reconstructed historical 2/3 progress.

Remaining acceptance:

Perform one fresh post-fix biological 3/3 completion.

Required result:

Mission Control reaches biological resolution, the Composition Eye selects the
genus glyph, remains alive, completes the animation, and clears retained
progress.

Do not claim the FIELD GUIDE resolution defect closed before this live check.

---

# PRIORITY 0A - RANGE TERMINOLOGY CLEANUP

Accepted change:

Rename the misleading internal:

`TravelledDistanceMeters`

to:

`SeparationDistanceMeters`

ARGUS currently measures deterministic surface separation from the last accepted
sample anchor.

It does not measure the physical route travelled by the Commander.

Do this after the post-fix 3/3 acceptance so the current checkpoint remains easy
to diagnose.

---

# PRIORITY 0B - COMPOSITION EYE SHUTDOWN RELIABILITY

Confirmed defect:

`CompositionEyeBridge.Dispose()` can throw:

`System.IO.IOException: Pipe is broken`

when disposing the writer after the Eye has already closed its end of the named
pipe during normal shutdown.

Required behaviour:

normal peer closure during shutdown must not crash ARGUS.

Keep this fix separate from RANGE cognition and separate from FIELD GUIDE glyph
initialization.

Add regression coverage where practical.

---

# PRIORITY 1 - RANGE JUDGEMENT, ONLY AFTER CONTEXT ACCEPTANCE

After RANGE is fully live accepted, review:

`src/Argus.Core/Cognition/Judgement/AutonomousJudgementContext.cs`

before adding autonomous communication.

Potential understood fact:

genetic separation requirement has been cleared

This does not automatically authorize speech.

Required architectural boundary:

Context identifies circumstance.

Judgement decides significance.

Expression communicates only an ARGUS-owned decision.

Silence remains valid.

Do not wire RANGE diagnostics directly into Voice.

---

# PRIORITY 2 - CODEX OCCURRENCE / ENVIRONMENT KNOWLEDGE

Continue provenance-backed biological specialist research when it provides a
concrete Commander capability.

Research topics include:

- atmosphere requirements;
- body class;
- gravity;
- body SurfaceTemperature;
- volcanism;
- stellar / nebular / regional restrictions;
- species narrowing;
- variant narrowing;
- colony separation discrepancies;
- values;
- terrain-search heuristics;
- provenance;
- confidence;
- disagreement notes.

Required rule:

environment matches
    !=
organism confirmed present

Fresh field evidence shows HUD temperature and journal body
`SurfaceTemperature` must not be treated as interchangeable without evidence.

Radicoida colony separation remains Unknown.

Do not invent a value.

---

# BIOLOGICAL GLYPH CATALOGUE - DEFERRED

FIELD GUIDE foundation exists.

Accepted dedicated Composition glyphs include:

- Bacterium;
- Aleoida;
- Cactoida;
- Clypeus;
- Electricae;
- Fonticulua.

Generic fallback remains deliberate for unimplemented or unvalidated glyph
identity.

Do not begin a broad glyph batch merely because taxonomy exists.

Reconsider when a concrete presentation gain and reliable biological
architecture earn the work.

---

# EXOBIOLOGY EXPEDITION MEMORY - FUTURE

Potential future capability:

- what bodies have been surveyed;
- what biological genera were confirmed;
- what was completed;
- what was sold;
- what remains unresolved;
- what ARGUS and the Commander actually discovered together.

Keep separate:

Commander lifetime history
    !=
current expedition
    !=
ARGUS shared history

Do not create generic Memory merely because historical journals exist.

Reconsider when retained history improves Context, Judgement or companionship.

---

# CAPABILITY-AWARE SHIP GUIDANCE - FUTURE BREADCRUMB

The current field session exposed a useful future Commander-facing capability:

ARGUS may eventually compare the Commander's actual activity style, ship,
loadout, credits and known constraints and judge whether an upgrade provides a
real capability gain.

Example distinction:

long-range transit explorer
    !=
dense local survey / exobiology explorer

Potential evidence includes legitimate `Loadout` snapshots and other
authoritative Commander State.

Do not implement this as a generic ship-tier chatbot.

Reconsider when ARGUS has a bounded trustworthy ship-capability projection and
Judgement can explain why a recommendation fits the Commander's actual activity.

---

# COMMANDER / SHARED MEMORY - FUTURE

Elite `Statistics` remains a potential authoritative lifetime snapshot source.

ARGUS must not pretend that events before ARGUS existed were shared experiences.

Reconsider when Memory improves lived continuity rather than creating a vocal
spreadsheet.

---

# ELITE DANGEROUS OPERATIONS - RESEARCH PIN

Status:

**NOT IMPLEMENTED**

First action remains an observability survey of a real Operation.

Determine legitimate evidence for:

- acceptance;
- Runner / instance lifecycle;
- stages;
- objectives;
- deployment;
- death / redeployment;
- completion / failure;
- rewards.

Also determine whether Operation death / redeployment changes assumptions around
existing `Died` / `Resurrect` handling.

Target contextual operational awareness and Judgement.

Do not build a walkthrough narrator.

---

# RHINO / SURFACE MINING - RESEARCH PIN

Status:

**NOT IMPLEMENTED**

Await reproducible gameplay evidence.

Capture legitimate journal / Status / sidecar telemetry before designing the
capability.

Do not infer a mining architecture from assumptions.

---

# NAVROUTE - DEFERRED

Status:

**RESEARCH EXISTS / NOT IMPLEMENTED**

Reason:

Availability of mature plumbing does not itself create an ARGUS capability.

Reconsider when route awareness produces a concrete gain to Understanding,
Judgement, Memory or Commander experience.

When earned, adapt mature NavRoute schema knowledge instead of rediscovering it.

---

# BROAD VOICE - DEFERRED

Development speech output is live proven.

Still deferred:

- STT;
- VAD;
- wake word;
- addressedness;
- final natural TTS;
- interruption;
- barge-in;
- broad conversation;
- generative natural Expression.

Reason:

deeper Understanding and Judgement remain the strategic priority.

Voice must stay downstream of ARGUS-owned cognition.

---

# NEW EYES FOLLOW-ONS - DEFERRED

The Composition sidecar remains the accepted presentation renderer.

Do not add without an earned need:

- universal renderer abstraction;
- two-way acknowledgement protocol;
- elaborate packaging;
- global topmost behaviour;
- another rendering framework;
- Mission Control cognition ownership.

The confirmed broken-pipe shutdown defect is not speculative architecture.

It is an earned bounded reliability fix and is therefore Priority 0B.

---

# ARCHITECTURAL DISCIPLINE

For every proposed capability ask:

1. What does the Commander gain?
2. What evidence exists?
3. Who owns the truth?
4. Is this State, Knowledge, Context, Understanding, Judgement, Expression or
   Presentation?
5. Has somebody already solved the plumbing?
6. Does new complexity pass the Gain Test?

Truth outranks fluency.

Unknown outranks invention.

Capability never automatically grants authority.

The Commander remains the protagonist.