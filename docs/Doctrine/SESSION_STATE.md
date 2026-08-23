# ARGUS Session State

---

## Document Purpose

This document records one current engineering reality.

It is deliberately volatile and owns the exact handover checkpoint.

---

# Current Repository State

Branch:

`feature/voice-00-live-conversation-harness`

Latest sealed implementation checkpoint:

`73dce0aafcd295e928f6fe3dcc2dd9ffe75d9bd2`

`feat: preserve approved expression envelope`

Relevant sealed checkpoints immediately before it:

`81dc261e123969c47295020558f3aed9b6008912`
`feat: add bounded conversational value precision`

`f31e17aea12d453955957e264634ed056be9fb18`
`feat: preserve resolved information for expression`

VOICE-00C5 unsold Exobiology base-value language was completed and sealed earlier at:

`2d1262fedb6812676b5338538ee11e4104326e1c`

---

# Protected Working Tree

Four production files are intentionally modified and NOT sealed:

- `src/Argus.MissionControl/LanguageModel/INaturalExpressionProvider.cs`
- `src/Argus.MissionControl/LanguageModel/OllamaNaturalExpressionProvider.cs`
- `src/Argus.MissionControl/Views/MainWindow.NaturalExpression.cs`
- `src/Argus.MissionControl/Views/MainWindow.xaml.cs`

These files represent the current experimental shadow-provider handoff.

Do NOT reset or discard them.

Do NOT seal them merely because the current research succeeded.

The research now points toward a richer structured Expression context rather than the current full-approved-sentence provider contract.

External recovery patch:

`C:\Users\any4t\ARGUS_EXPRESSION_WIP_73dce.patch`

Known intentional untracked Commander evidence remains exactly:

- `ARGUS_SOURCE_BUNDLE.txt`
- `argus-live-console.txt`
- `cartography-manifest.csv`
- `cartography-mine.jsonl`

Never use `git add .`.

---

# Verification at This Checkpoint

Before documentation mutation:

- complete Windows solution build: GREEN
- complete Core test project: GREEN
- `git diff --check`: CLEAN
- staged files: NONE
- repository HEAD unchanged
- production WIP backed up externally

The Expression prompt probes were read-only and did not mutate production code.

---

# Expression Research Result

Generic post-hoc rewriting of finished authoritative prose remains rejected.

A different architecture has now earned strong research evidence:

    ARGUS Identity
        +
    World / authority contract
        +
    relevant specialist context
        +
    authoritative current semantic state
        +
    epistemic status
        +
    BehaviourMode
        +
    Judgement-owned conversational authority
        +
    response scope
        ->
    generative Expression

Exobiology V14 is the first locked research baseline for this structure.

V14 produced 15 / 15 unique useful answers with no observed recurrence of the previously systemic First Logged ownership inversion or invented travel direction.

Human review remains authoritative.

The durable specialist record is:

`docs/Doctrine/ARGUS_EXPRESSION_GUIDANCE.md`

That document also preserves provisional domain packs for Combat, Ship Architecture / Engineering, Flight / Station Operations, Commerce / Smuggling, Mining, Exploration and Anti-Xeno.

Those packs are research placeholders. They are not automatically production Knowledge or accepted capability.

---

# BehaviourMode Finding

Current Qwen probes did not explicitly receive Core `BehaviourMode`.

The successful Exobiology personality therefore represents the de facto Crewmate baseline rather than a proven mode-aware Expression implementation.

Existing ARGUS doctrine and tests already establish that BehaviourMode describes different operating expressions of the same identity.

The model must not choose the mode.

The next transfer test must supply the mode explicitly.

---

# Exact Next Action

Do NOT tune Exobiology again.

Run a read-only cross-domain Expression probe against the existing thermal cognition meaning:

`AutonomousAttentionReason.PersistentOverHeating`

Existing deterministic Communication:

`Overheating is persisting.`

Existing behavioural evidence:

`BehaviourMode.Crewmate`

The probe must:

- reuse the locked V14 Identity block unchanged;
- reuse the World / Authority block unchanged;
- replace Exobiology with the provisional Ship Architecture / Engineering context;
- explicitly supply `BehaviourMode = Crewmate`;
- preserve persistent overheating as distinct from merely starting to overheat and from actual heat damage;
- not invent the heat cause;
- not invent damaged modules;
- not invent a temperature percentage unless Brain supplies one;
- not invent Commander intention;
- not start an unauthorised planning conversation;
- preserve spoken-only output.

If the same personality spine transfers cleanly, this becomes proof case two for a reusable structured Expression context.

Only after that evidence should production design reconsider the current provider contract.

Guardian must be tested separately using a scenario where ARGUS Judgement genuinely selects Guardian or critical safety behaviour.

---

# Continuity Canaries

    Knowledge available
        !=
    Knowledge relevant to this response

    relevant topic
        !=
    conversational initiative

    personality
        !=
    BehaviourMode

    BehaviourMode
        !=
    separate personality

    model wording
        !=
    semantic answer

    aboard ship / moving
        !=
    destination or travel intent

    overheating
        !=
    heat damage

    model fluency
        !=
    truth

Brain first.

Model last.

---

# Resume Protocol

Read:

1. `docs/Doctrine/README.md`
2. `docs/Doctrine/ARGUS.md`
3. `docs/Doctrine/Architecture.md`
4. `docs/Doctrine/Roadmap.md`
5. `docs/Doctrine/SESSION_STATE.md`
6. `docs/TODO.md`
7. `docs/GIT_WORKFLOW.md`
8. `docs/Doctrine/ARGUS_EXPRESSION_GUIDANCE.md` when continuing Expression work

Then inspect repository truth before mutation.

The immediate continuation point is the thermal cross-domain Expression probe described above.
