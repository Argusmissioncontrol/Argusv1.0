# ARGUS Current Session State

This document owns the volatile current engineering checkpoint.

It records what is implemented, what has been verified, what remains unresolved,
and the exact continuation point.

For enduring identity and doctrine read `ARGUS.md`.

For whole-system ownership boundaries read `Architecture.md`.

For accepted work read `TODO.md`.

---

# Repository

Branch:

`feature/argus-core`

Pre-wrap base checkpoint:

`1e55b0f13658c19b5ac68bcf9437f9fb76f56c6b`

Checkpoint subject created by this session wrap:

`feat: add exobiology separation context`

The wrap script pushes the resulting checkpoint and verifies local HEAD against
`origin/feature/argus-core`.

`ARGUS_SOURCE_BUNDLE_CURRENT.txt` remains intentionally untracked.

It is an audit/context bundle, not unfinished engineering work.

---

# Current Strategic Position

The active strategic direction remains:

Understanding / Context
    ->
Judgement
    ->
Memory and Initiative as earned

Broad Voice remains downstream.

Brain first. Model last.

Operation CODEX has materially advanced exobiology Knowledge and Context.

The current unfinished slice is:

**CODEX VII / RANGE - live genetic-separation understanding**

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

Build:

**PASS**

Core tests:

**Passed=246, Failed=0, Skipped=0, Total=246**

---

# CODEX VII Live Validation

Live testing on Bacterium established the following real sequence.

Fresh Bacterium sample 1:

`sample 1/3 | separation tracking started | required=500 m`

ARGUS crossed the first threshold at:

`503 m / 500 m`

The threshold transition fired once.

Continuing to move did not repeatedly retrigger it.

Fresh Bacterium sample 2:

`sample 2/3 | separation tracking started | required=500 m`

This proved the sample anchor was replaced.

ARGUS crossed the second independent threshold at:

`510 m / 500 m`

The second threshold transition also fired once.

A prior ARGUS restart while the Commander held reconstructed 2/3 Tussock
progress produced quiet retained rings but no RANGE anchor.

This is a live PASS for the rule:

historical progress must not fabricate surface coordinates.

---

# Biological Resolution Defect Found During RANGE Acceptance

Two live 3/3 completions reached Mission Control biological resolution and then
the Composition Eye sidecar disappeared.

The reproduced genera were:

- Tussock;
- Bacterium.

Source inspection established a concrete FIELD GUIDE initialization defect.

`BuildFieldGuideProofGlyphs()` existed but had no invocation.

1/3 and 2/3 rendering did not require genus-glyph selection.

3/3 resolution entered `SelectBiologicalGlyph()`, which touches the FIELD GUIDE
glyph visuals.

The constructor has now been repaired to call:

`BuildFieldGuideProofGlyphs();`

after `BuildBiologicalGlyph()` and before the optical upgrade.

Static verification now finds exactly:

- one invocation;
- one definition.

Automated build and tests are green.

**Important: the repaired 3/3 path has NOT YET received a post-fix live
biological completion.**

Do not claim the presentation defect closed until that live acceptance occurs.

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

# Known Accepted Defects / Cleanup

## 1. Post-fix 3/3 FIELD GUIDE acceptance

Still required.

One fresh biological completion must prove:

fresh Analyse
    ->
Mission Control biological resolution
    ->
Composition genus glyph selection
    ->
Eye remains alive
    ->
resolution completes
    ->
retained progress clears

This is the exact immediate next action.

## 2. Separation terminology

The current internal name `TravelledDistanceMeters` is semantically misleading.

ARGUS measures displacement / surface separation from the sample anchor.

It does not measure physical path length.

Rename to:

`SeparationDistanceMeters`

after the live 3/3 acceptance, unless repository evidence shows a better
boundary.

## 3. CompositionEyeBridge shutdown broken pipe

A separate confirmed shutdown defect remains.

Windows Application evidence showed:

`System.IO.IOException: Pipe is broken`

during `CompositionEyeBridge.Dispose()` when `StreamWriter.Dispose()` attempted a
final flush after the Eye had already closed its end of the pipe.

This is a normal lifecycle condition that must not terminate ARGUS.

Fix it as a separate reliability change.

Do not conflate it with the biological-resolution defect.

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

The next development session begins with:

> **LIVE 3/3 BIOLOGICAL RESOLUTION ACCEPTANCE**

Use the next convenient fresh biological organism.

The Commander is now using a Mandalay configured for local exploration and
exobiology, so a new biological system is the natural field-test environment.

Acceptance requires:

1. a fresh 1/3 -> 2/3 -> 3/3 sequence as necessary;
2. Mission Control reaches `BIOLOGICAL RESOLUTION`;
3. the Composition Eye remains alive after genus-glyph selection;
4. the resolution animation completes;
5. retained sampling progress clears.

Do not redo the full Bacterium RANGE proof merely for repetition.

RANGE threshold and anchor replacement already have live evidence.

After the 3/3 presentation acceptance:

- rename `TravelledDistanceMeters` to `SeparationDistanceMeters`;
- fix the separate shutdown broken-pipe defect;
- build;
- test;
- review current Judgement architecture before allowing RANGE Context to cause
  autonomous communication.

Context may know that genetic separation has been cleared.

Judgement must decide whether that deserves speech.

Silence remains valid.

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