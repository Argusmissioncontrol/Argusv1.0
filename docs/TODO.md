# ARGUS Engineering Backlog

This document tracks accepted actionable engineering work.

Repository truth belongs in `docs/Doctrine/SESSION_STATE.md`.

Completed historical work belongs in Git history and specialist records rather
than remaining forever in the active backlog.

Deferred work must preserve why it is deferred and what would justify
reconsideration.

---

# PRIORITY 0 - RETURN TO UNDERSTANDING / JUDGEMENT

Goal:

Resume the strategic cognition arc now that the foundational CODEX/exobiology
chapter is closed.

First action:

Review:

`src/Argus.Core/Cognition/Judgement/AutonomousJudgementContext.cs`

Then review:

- `AutonomousJudgementContextBuilder.cs`;
- Commander availability Context;
- current autonomous-attention inputs;
- `JudgementEngine.cs`;
- relevant cognition tests.

Determine whether the current Judgement input contract contains the right
understood circumstances after the availability-model introduction.

Do not begin by adding a new event notification.

Do not automatically make RANGE communicate.

Context may know:

> genetic separation is cleared

without Judgement deciding that ARGUS should speak.

Target:

deeper situational Judgement, not a larger notification system.

---

# RANGE AUTONOMOUS COMMUNICATION - DEFERRED PENDING JUDGEMENT REVIEW

Status:

**CONTEXT IMPLEMENTED / COMMUNICATION NOT IMPLEMENTED**

RANGE can establish deterministic sample-separation Context.

That capability does not automatically earn speech.

Reconsider when the autonomous Judgement review establishes:

- what biological situation currently owns attention;
- Commander communication availability;
- significance/relevance;
- suppression/re-arm behaviour;
- whether silence is preferable.

Do not put communication policy in the RANGE resolver.

---

# COMPOSITION EYE CLICK-THROUGH - DEFERRED / UNRESOLVED

Status:

**REAL TEMPORARY SUCCESS OBSERVED / NO REPRODUCIBLE PRODUCTION FIX**

Reason for deferral:

A dedicated investigation produced one or more successful live runtime states,
but attempts to promote the behaviour into a clean production implementation
were not reproducible.

Important retained evidence:

- visible `DesktopChildSiteBridge` participated in hit testing;
- mouse capture was not the cause;
- `RootVisual.IsHitTestVisible = false` did not solve it;
- `WM_SETCURSOR` did not solve it;
- `DesktopAttachedSiteBridge` caused the Eye to disappear;
- runtime mutation of an already-alive Eye produced genuine click-through;
- a later state where `_siteBridge.Disable()` executed before a failing native
  style mutation also produced a live session with:
    - visible animated Eye;
    - working Elite click-through;
    - hidden Elite cursor preserved;
    - Chat / Eye working;
    - Dev Console working;
- `SetWindowLongPtr` later failed with Win32 error 87;
- a clean `_siteBridge.Disable()`-only candidate did not reproduce the success;
- restoring the previous experimental source also did not reliably reproduce it.

Current production source is back on the accepted Eye-host baseline.

Reconsider when:

a dedicated presentation-host investigation can reproduce the issue and record
the exact HWND/style/input transition one variable at a time.

Do not reopen opportunistically during cognition work.

---

# BIOLOGICAL PRESENTATION RESPONSIVENESS - DEFERRED / UNPROVEN

Observation:

The Commander felt that ScanOrganic process-ring updates and final biological
resolution may be slower than previously.

Evidence:

- `CompositionEyeRenderer.cs` was unchanged from checkpoint `4227643`;
- existing process pulse is approximately 1430 ms;
- existing biological resolution choreography is approximately 2100 ms;
- no request-delivery regression has been demonstrated.

Reason for deferral:

No proven defect.

Reconsider when:

a natural presentation/performance pass occurs.

First instrument:

journal observation
    ->
VisualRequest send
    ->
Eye pipe receive
    ->
renderer Apply

before changing animation timings.

---
# PRIORITY 1 - CODEX OCCURRENCE / ENVIRONMENT KNOWLEDGE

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