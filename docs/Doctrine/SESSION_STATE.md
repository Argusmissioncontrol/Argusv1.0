# ARGUS Current Session State

This document owns the volatile current engineering checkpoint.

It records what is implemented, what has been verified, what remains unresolved,
and the exact continuation point.

For enduring identity and doctrine read `ARGUS.md`.

For whole-system ownership boundaries read `Architecture.md`.

For accepted work read `TODO.md`.

---

# Repository

Repository root:

`C:\Users\any4t\argus`

Branch:

`feature/argus-core`

Base committed checkpoint entering this closeout:

`4227643af2d9655de8dab89600a1f78c6e42ef45`

`4227643 - feat: add exobiology separation context`

At the CODEX VII checkpoint:

- local HEAD matched `origin/feature/argus-core`;
- the Core regression suite passed 246 / 246;
- `git diff --check` passed;
- the only intentional untracked file was
  `ARGUS_SOURCE_BUNDLE_CURRENT.txt`.

Closeout work performed on top of that checkpoint:

- corrected RANGE terminology from `TravelledDistanceMeters` to
  `SeparationDistanceMeters`;
- fixed normal Composition Eye pipe shutdown so peer closure does not crash
  Mission Control;
- reconciled continuity and evidence documentation.

The final handover condition must be verified again after commit/push.

Repository evidence outranks this document if development has continued.

---
# Current Strategic Position

The foundational CODEX / exobiology chapter has reached closeout.

The completed progression is:

CODEX I
    preserve raw Frontier biological identifiers

CODEX II
    resolve confirmed genus semantics from Frontier identifiers

CODEX III
    establish body-level biological survey Knowledge

CODEX IV
    reconstruct biological survey Knowledge from journal history

CODEX V
    preserve realized `SellOrganicData` sale truth separately from estimates

CODEX VI
    establish the verified colony-separation catalogue and Radicoida identity

CODEX VII / RANGE
    derive current genetic-sample separation from:
        fresh ScanOrganic anchor
        +
        Status surface position
        +
        planetary radius
        +
        verified genus separation requirement

Relevant milestone commits include:

- `d2a5367` - preserve Frontier biological identifiers;
- `0f60953` - resolve exobiology genus from Frontier identifiers;
- `41dad07` - add biological survey world knowledge;
- `61b1c7f` - recover biological survey knowledge from journals;
- `ac5f9bd` - preserve realized exobiology sale truth;
- `1e55b0f13658c19b5ac68bcf9437f9fb76f56c6b` -
  resolve verified Radicoida genus identity;
- `4227643af2d9655de8dab89600a1f78c6e42ef45` -
  add exobiology separation context.

The important result is not merely more exobiology data.

ARGUS now preserves several evidence levels without collapsing them:

    biological possibility / specialist knowledge
        !=
    body survey evidence
        !=
    confirmed ScanOrganic identity
        !=
    current sample progress
        !=
    cleared genetic separation
        !=
    realized sale
        !=
    shared Memory

The exobiology foundation is therefore deep enough to stop expanding it merely
because more biological mechanics exist.

The strategic focus now returns to the project Roadmap:

    Understanding / Context
        ->
    Judgement
        ->
    Expression

The documented cognition continuation point is to review:

`src/Argus.Core/Cognition/Judgement/AutonomousJudgementContext.cs`

after the Commander-availability model introduction, then inspect the associated
builder and Judgement path before extending autonomous cognition.

Do not automatically make RANGE speak merely because Context can now establish
that genetic separation has been cleared.

Context knows circumstances.

Judgement decides behavioural significance.

Silence remains valid.

---
# CODEX VII / RANGE

## Implemented

ARGUS now has a bounded Context capability for live genetic-sampler separation.

Perception retains the Status.json surface facts required by the capability:

- Latitude;
- Longitude;
- PlanetRadius;
- BodyName;
- raw Flags;
- the documented HasLatLong flag.

These are factual telemetry only.

They do not decide behaviour.

Core now contains:

- `PlanetarySurfaceDistance`;
- `ExobiologySeparationContext`;
- `ExobiologySeparationResolver`;
- `ExobiologyColonySeparationCatalogue`.

The resolver uses a process-local volatile sample anchor.

A coordinate anchor is created only from a fresh live accepted `ScanOrganic`
sample when usable surface-position evidence exists.

Historical reconstructed sample progress does not fabricate a coordinate anchor.

The active body must remain compatible with the anchor.

Missing or unusable current Status position produces Unknown rather than invented
distance.

A newer accepted sample replaces the previous sample anchor.

`Analyse` clears the active separation context.

The deterministic distance calculation is great-circle surface separation.

This is separation from the last accepted sample position.

It is not an odometer and does not know the path physically travelled.

Mission Control currently exposes development diagnostics only.

Context does not directly own Judgement or speech.

---

# Colony Separation Knowledge

Current implemented classic Odyssey genus distances are:

- Fumerola: 100 m
- Aleoida: 150 m
- Clypeus: 150 m
- Concha: 150 m
- Frutexa: 150 m
- Recepta: 150 m
- Tussock: 200 m
- Cactoida: 300 m
- Fungoida: 300 m
- Bacterium: 500 m
- Fonticulua: 500 m
- Stratum: 500 m
- Osseus: 800 m
- Tubus: 800 m
- Electricae: 1000 m

Radicoida remains Unknown.

No Radicoida distance has been invented.

Legacy and xeno biology remain separate specialist territory.

---

# CODEX VII Automated Validation

The committed `4227643` CODEX VII checkpoint passed:

- authoritative solution build;
- Core regression suite: 246 / 246;
- `git diff --check`.

The RANGE terminology cleanup was then applied:

`TravelledDistanceMeters`
    ->
`SeparationDistanceMeters`

This was a semantic rename only.

It did not change:

- the great-circle calculation;
- sample-anchor ownership;
- colony-separation thresholds;
- Context behaviour.

The rename build passed.

The Core regression suite passed.

The separate `CompositionEyeBridge.Dispose()` shutdown reliability fix also:

- built successfully;
- passed the Core regression suite;
- preserved normal Eye startup and Chat / Eye behaviour.

Final whole-repository build/test/diff verification must still be performed
immediately before the closeout commit.

---
# CODEX VII Live Validation

RANGE has live Elite Dangerous evidence across several real organisms.

## Bacterium

Live sampling demonstrated that ARGUS could:

- preserve a fresh ScanOrganic position anchor;
- compute current surface separation;
- compare against the 500 m Bacterium requirement;
- update RANGE while the Commander moved;
- preserve the distinction between current fresh position evidence and
  remembered historical sampling progress.

## Fonticulua

A later live Fonticulua cycle provided additional evidence that the same RANGE
mechanism survives a different 500 m genus and a dedicated biological glyph.

The Eye remained alive through the biological resolution/reset sequence.

## Cactoida

A complete live Cactoida sampling cycle demonstrated:

- 1 / 3 sample established;
- Cactoida requirement = 300 m;
- observed separation reached approximately 318 / 300 m;
- 2 / 3 sample established;
- next observed separation reached approximately 305 / 300 m;
- 3 / 3 completed;
- Mission Control reached `BIOLOGICAL RESOLUTION`;
- Composition selected `BiologicalCactoida`;
- Eye remained alive through resolution.

This is strong end-to-end RANGE evidence because both required movement legs
were observed around the known 300 m threshold.

## Tussock

The same field session also demonstrated:

- remembered Tussock 2 / 3 progress presented as quiet retained rings;
- fresh Tussock sample evidence resumed transient process behaviour;
- Tussock requirement = 200 m;
- final 3 / 3 completed;
- biological resolution completed using the deliberate generic
  `BiologicalTussock` presentation fallback.

This reinforced the established FIELD GUIDE rule:

    remembered unfinished progress
        !=
    fresh active sampling

and:

    RINGS = PROCESS
    EMITTER = MEANING

## RANGE semantic meaning

RANGE computes great-circle surface separation between:

- the fresh process-local ScanOrganic anchor;
- the current Status latitude / longitude;
- the current planetary radius.

It does NOT compute:

- travelled path length;
- odometer distance;
- historical coordinates reconstructed from old sample progress.

Therefore the final public field name is:

`SeparationDistanceMeters`

not:

`TravelledDistanceMeters`.

## Composition Eye shutdown live acceptance

The separate shutdown reliability change received a clean live lifecycle pass:

- Eye booted normally;
- Chat / Eye transition remained normal;
- Mission Control closed normally;
- Eye sidecar exited;
- no ARGUS process remained;
- no crash dialog or shutdown error appeared.

This closes the previously confirmed normal-shutdown broken-pipe defect.

---
# FIELD GUIDE / RANGE Presentation Acceptance

During RANGE acceptance a real presentation defect was discovered.

The FIELD GUIDE proof-glyph initializer was calling the wrong proof-building
path.

That defect was corrected before checkpoint `4227643`.

Post-fix live testing demonstrated that:

- Fonticulua resolution survives its dedicated glyph;
- Bacterium resolution survives its dedicated glyph;
- Cactoida completes the full RANGE + biological resolution path;
- Tussock completes using the deliberate generic fallback;
- retained progress clears correctly after completed sampling;
- the Eye survives the reset lifecycle.

The accepted dedicated Composition biological glyph set currently includes:

- Bacterium;
- Aleoida;
- Cactoida;
- Clypeus;
- Electricae;
- Fonticulua.

Other genera may deliberately use the generic biological fallback.

Do not expand the glyph catalogue merely because semantic genus identities
exist.

Clypeus remains specifically accepted as an asymmetric organic half-shell /
open-cavity form, not a shield.

Bacterium remains the least convincing accepted/questionable dedicated glyph
and may receive future visual review if a real presentation pass earns it.

No broad glyph batch is currently justified.

---
# CODEX V Live Sale Calibration

The same field session produced unusually strong live evidence for organic-sale
Knowledge.

A naive post-sale-history reconstruction found:

13 Analyse records
44,847,200 Cr base value

There were two `Died` events after the previous sale.

Applying the most recent death as a current-holdings reconstruction boundary
reduced the candidate carried data to:

6 Analyse records
6 mapped
0 unmapped
21,247,400 Cr predicted base value

Vista Genomics then displayed exactly those six records and exactly:

21,247,400 Cr base value

The subsequent authoritative Frontier journal event was:

Timestamp:
`2026-08-09T04:15:35Z`

Event:
`SellOrganicData`

MarketID:
`4373741059`

Rows:

- Tussock Ignis - Lime: Value 1,849,000; Bonus 0
- Frutexa Acus - Emerald: Value 7,774,700; Bonus 31,098,800
- Bacterium Aurasus - Emerald: Value 1,000,000; Bonus 4,000,000
- Tussock Ignis - Lime: Value 1,849,000; Bonus 0
- Frutexa Acus - Emerald: Value 7,774,700; Bonus 0
- Bacterium Aurasus - Emerald: Value 1,000,000; Bonus 0

Authoritative totals from the records:

Base:
21,247,400 Cr

Bonus:
35,098,800 Cr

Realized:
56,346,200 Cr

The pre-sale ARGUS catalogue base prediction therefore matched Frontier with a
difference of exactly 0 Cr.

The observed First Logged rows had a bonus component equal to four times base,
making those observed realized rows five times base.

Do not generalize a body association from `SellOrganicData` alone.

The sale rows do not carry BodyID.

The live Vista/Codex UI supplied additional body-specific attribution during the
field session.

---

# Environmental Field Evidence

The current expedition also supplied direct Commander journal evidence for:

`Wregoe QH-G c25-8 1 c`

Body facts from journal `Scan` evidence:

- Rocky body
- thin carbon dioxide atmosphere
- SurfaceTemperature 165.052689 K
- SurfaceGravity 1.332191 m/s^2
- approximately 0.136 g
- no reported volcanism in the extracted record

Tussock Ignis was directly sampled on this body.

The live HUD displayed approximately 210 K while the journal body
`SurfaceTemperature` was approximately 165 K.

Therefore ARGUS must not silently treat HUD temperature and journal body
`SurfaceTemperature` as interchangeable occurrence facts.

The journal value is the body-level fact used by current specialist occurrence
research.

---

# Existing Cognition Regression

Existing autonomous operational cognition remained alive during the session.

Live overheating produced established Judgement / Expression / Voice flow:

- overheating onset;
- sustained overheating follow-up;
- development Windows TTS output.

The temporary development voice remains presentation/output machinery.

It does not own ARGUS cognition.

---

# Closeout Results and Deferred Presentation Issues

## 1. RANGE terminology - COMPLETE

The misleading field:

`TravelledDistanceMeters`

was renamed to:

`SeparationDistanceMeters`.

Reason:

RANGE measures deterministic great-circle separation from the current fresh
sample anchor.

It does not measure the Commander's travelled path.

Build and tests passed after the rename.

## 2. CompositionEyeBridge shutdown broken pipe - COMPLETE / LIVE PASS

Windows Application evidence had shown:

`System.IO.IOException: Pipe is broken`

during `CompositionEyeBridge.Dispose()`.

Cause:

Mission Control sends the coordinated Shutdown message.

The Eye legitimately closes its end of the pipe.

`StreamWriter.Dispose()` then performs a final flush and could throw after the
peer was already gone.

Normal peer closure during coordinated presentation shutdown is not an ARGUS
application failure.

The final writer/pipe cleanup is now tolerant of normal peer closure.

Automated build/tests passed.

Live shutdown acceptance passed:

- normal Eye boot;
- normal Chat / Eye behaviour;
- normal Mission Control close;
- no remaining ARGUS processes;
- no crash/error.

## 3. Composition Eye click-through - UNRESOLVED / DEFERRED

This investigation produced useful evidence but did NOT produce a reproducible
production fix.

Do not document click-through as solved.

### Original symptom

The visible Composition Eye interfered with the intended Elite overlay mouse
experience.

During Elite use, the Windows arrow could appear when the pointer crossed the
Eye region even though Elite itself normally hides that cursor.

A separate approximately 150 x 60 invisible OverlayControls landing area is
intentional.

It exists so the Commander can find the maintenance buttons.

Do not confuse that intentional control region with the Composition Eye input
problem.

### Native architecture observed

The accepted Eye still uses:

    native ARGUS host HWND
        ->
    Microsoft.UI.Content.DesktopChildSiteBridge
        ->
    Composition content

The native parent already carried input-related extended styles including
`WS_EX_TRANSPARENT`.

That alone did not establish reliable pointer transparency because the visible
Composition child HWND could still participate in hit testing.

A live hit-test investigation observed:

native parent:
    class `ARGUS.NativeEyeHost`

visible child:
    class `Microsoft.UI.Content.DesktopChildSiteBridge`

hidden supporting child:
    class `InputSiteWindowClass`

The visible DesktopChildSiteBridge was directly returned by hit testing in the
normal presenting state.

Mouse-capture investigation while Elite was foreground showed no active mouse
capture.

Therefore persistent mouse capture was rejected as the explanation.

### Experiments that did NOT solve it

1. `RootVisual.IsHitTestVisible = false`

   Built successfully.

   Did not change the observed problem.

   Rejected.

2. `DesktopAttachedSiteBridge`

   API availability was successfully proven against the installed Windows App
   SDK.

   A production conversion built, but the Eye disappeared completely.

   Rejected.

   The accepted architecture remains `DesktopChildSiteBridge`.

3. `WM_SETCURSOR` / `SetCursor(NULL)`

   Did not change the symptom.

   Rejected.

4. Startup native layered-window conversion

   Attempted to remove `WS_EX_NOREDIRECTIONBITMAP`, add layered/transparency
   behaviour and establish alpha presentation during construction.

   Eye disappeared.

   Rejected.

5. Delayed post-boot layered-window conversion

   Eye initially booted.

   At the transition to the ready/idle presentation state the Eye disappeared.

   Investigation showed the sidecar process was terminating.

### The important states that DID work temporarily

A runtime-only experiment was applied to an ALREADY ALIVE Eye.

The experiment:

- disabled the visible `DesktopChildSiteBridge` HWND;
- removed `WS_EX_NOREDIRECTIONBITMAP` from the native parent;
- added layered / transparent native presentation state;
- applied full alpha;
- refreshed the native frame.

During that runtime experiment the Commander reported:

- Eye remained visible;
- Eye remained animated;
- click-through behaved as intended.

This was a genuine successful field observation.

It was not yet a production-safe startup mechanism.

A later post-boot implementation attempted to reproduce that runtime state.

Diagnostic logging exposed:

`System.InvalidOperationException`

with:

`SetWindowLongPtr failed while enabling Eye pointer pass-through. Win32 error: 87`

Critically:

`_siteBridge.Disable()`

had already executed BEFORE the failing native style mutation.

When the diagnostic experiment was changed so that this exception no longer
shut down the sidecar, another live Elite session produced the best observed
behaviour of the entire investigation.

The Commander reported:

- Eye visible;
- Eye animated;
- Elite click-through working as intended;
- Windows arrow no longer appearing across the visible Eye;
- Chat -> Eye and Eye -> Chat working;
- Dev Console working.

This strongly suggested that disabling the bridge after the Eye was already
alive/presenting might have been the important ingredient in that runtime
state.

However:

a cleaned production candidate retaining only the post-boot bridge-disable
mechanism did NOT reproduce the behaviour.

Restoring the pre-cleanup experimental source also did NOT reliably restore the
previous live result.

Therefore:

the successful state was real,
but the exact necessary runtime conditions were not isolated.

### Current click-through conclusion

Status:

**UNRESOLVED / DEFERRED**

Current source has been returned to the accepted `4227643` Eye host baseline.

Do NOT claim:

- generic Windows desktop click-through is solved;
- Composition child input ownership is fully understood;
- `_siteBridge.Disable()` alone is a proven fix.

Reconsider only during a dedicated Eye-host investigation.

When reconsidered:

- start from the accepted Eye baseline;
- reproduce the symptom first;
- record the exact HWND tree and styles before mutation;
- mutate one runtime property at a time;
- record the exact state immediately after the first successful click-through;
- distinguish Elite overlay behaviour from generic desktop behaviour;
- do not mix the investigation with cognition/exobiology capability work.

This rabbit hole is deliberately NOT a blocker for the next ARGUS cognition
chapter.

## 4. Biological presentation responsiveness - OBSERVED / UNPROVEN / DEFERRED

During live sampling the Commander felt that biological process-ring updates and
especially final biological resolution may have become slower.

No renderer regression was established.

Repository comparison showed:

`CompositionEyeRenderer.cs`

was unchanged from checkpoint `4227643` during the click-through work.

Existing programmed choreography includes approximately:

- 1430 ms biological process pulse;
- 2100 ms biological resolution choreography.

The temporary 250 ms click-through scheduling delay existed only around Eye
presentation readiness.

It was not on every `ScanOrganic` / VisualRequest path.

Therefore no animation timing should be changed speculatively.

Reconsider when a natural Eye/presentation performance pass occurs.

First instrument elapsed time across:

    Frontier ScanOrganic observation
        ->
    Mission Control VisualRequest creation/send
        ->
    Eye pipe receive
        ->
    CompositionEyeRenderer.Apply()

Only after measuring those boundaries should animation choreography be tuned.

---
# Deferred / Not Automatically Implemented

Do not implement NavRoute merely because research exists.

Do not begin broad Voice expansion.

Do not expand the entire biological glyph catalogue merely because FIELD GUIDE
exists.

Do not invent Radicoida colony separation.

Do not collapse environmental eligibility into confirmed biological presence.

Do not turn Mission Control into authoritative biological Knowledge.

---

# Exact Immediate Next Action

After this CODEX closeout is committed and pushed, the next Mission Control
begins by returning to the strategic Understanding / Judgement arc.

First inspect:

`src/Argus.Core/Cognition/Judgement/AutonomousJudgementContext.cs`

Then inspect its immediate neighbours:

- `AutonomousJudgementContextBuilder.cs`;
- the current Commander availability model/resolver;
- `JudgementEngine.cs`;
- current autonomous-attention inputs and tests.

The purpose is NOT to immediately add RANGE speech.

The purpose is to understand the current autonomous Judgement contract after the
availability-model introduction and decide the smallest next cognition gain.

Questions for the next chapter include:

- Is `AutonomousJudgementContext` carrying the right understood circumstances
  into Judgement?
- Is Commander availability represented at the correct responsibility boundary?
- What additional Context would materially improve autonomous Judgement?
- Which established facts deserve behavioural significance?
- Which established facts should remain silent?
- Does the next capability strengthen Understanding/Judgement, or merely add
  another notification?

RANGE now supplies Context that genetic sample separation has been cleared.

That fact may later support Judgement.

It does not automatically earn dialogue.

CODEX occurrence/environment research remains available in SCAVENGER.

Do not automatically implement more exobiology simply because the research
exists.

Do not begin broad Voice expansion.

Do not implement NavRoute merely because mature plumbing exists.

Do not reopen Eye click-through while beginning the cognition chapter.

The Eye issue is preserved as an explicit deferred investigation with the known
successful and failed experimental states recorded above.

---
# Handover Rule

A future Mission Control should not need this chat transcript.

This file, TODO, SCAVENGER research and Git history must be sufficient to
determine:

where ARGUS is
    ->
what is proven
    ->
what is not yet proven
    ->
what happens next
    ->
why