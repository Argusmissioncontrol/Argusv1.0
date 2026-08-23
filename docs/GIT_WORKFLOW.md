
# ARGUS Development Workflow

<!-- ARGUS_WORKFLOW_ENVIRONMENT_2026_08_11 -->

## Commander Development Environment Split

The Commander currently has two practical development environments:

- Work machine:
  - restricted;
  - Codespaces only;
  - suitable for Core cognition, tests, repository work, plumbing, and Mission Control cross-builds;
  - not suitable for natural Elite Dangerous runtime acceptance or authoritative Windows Eye validation.

- Home machine:
  - unrestricted Windows/Visual Studio environment;
  - suitable for full solution builds, Mission Control runtime work, Elite Dangerous live acceptance, and Windows-specific Eye validation.

For large Codespaces edits, prefer writing the patch/script into `/tmp`, saving it, syntax-checking it, and then executing it rather than pasting very large multiline scripts directly into the terminal.


This document defines the standard development workflow...


Starting a Development Session

Before editing code, establish repository state.

1. Confirm branch and working tree
git status
git branch --show-current

If unexpected local changes exist:

Stop.

Determine whether they belong to unfinished work before pulling or editing.

2. Synchronize with the remote

When the working tree is clean:

git pull

If the branch or remote state is unexpected, resolve that before development
continues.

Do not begin new work on an uncertain repository state.

3. Refresh repository structure awareness

After synchronization, inspect the current repository structure from Git before
proposing or creating new files.

From the repository root in PowerShell:

    git ls-files --cached --others --exclude-standard |
        Sort-Object

This is a read-only structure check.

Mission Control must use the current repository map to establish:

- which responsibility folders already exist;
- where related production files currently live;
- where corresponding tests currently live;
- whether a proposed new file already has an established structural home;
- whether current repository structure differs from continuity-document
  assumptions.

Do not infer file placement solely from chat history, remembered repository
shape or an older handoff.

Repository evidence wins.

If a new file has no obvious established home, decide its responsibility before
creating it rather than defaulting to the project root.

The full repository map does not need to be copied into `SESSION_STATE.md` or
other continuity documents.

Refresh it from Git at session start so repository truth remains current.

4. Verify the environment

ARGUS has both cross-platform Core code and Windows-only presentation projects.

Use the validation appropriate to the environment.

### Windows development machine

Authoritative full solution build:

    dotnet build ./src/Argus.slnx

Core regression suite:

    dotnet test ./tests/Argus.Core.Tests/Argus.Core.Tests.csproj

Windows is the authoritative environment for:

- `Argus.EyePrototype`;
- Windows App SDK / WinUI XAML compilation;
- native Floating Eye behaviour;
- click-through / foreground interaction;
- full Mission Control + Eye integration;
- live Elite Dangerous acceptance.

### Linux Codespaces

Codespaces is appropriate for:

- Core implementation;
- deterministic cognition work;
- regression tests;
- telemetry / Knowledge / Understanding plumbing;
- Mission Control Windows-targeted cross-build verification.

Core regression suite:

    dotnet test ./tests/Argus.Core.Tests/Argus.Core.Tests.csproj

Mission Control cross-build:

    dotnet build ./src/Argus.MissionControl/Argus.MissionControl.csproj

A full solution attempt may be made with:

    dotnet build ./src/Argus.slnx -p:EnableWindowsTargeting=true

However, `Argus.EyePrototype` uses the Windows App SDK XAML compiler.

That compiler may fail under Linux Codespaces even when:

- Core is green;
- Core tests are green;
- Mission Control successfully cross-builds.

An EyePrototype XAML compiler failure in Linux is therefore not by itself
evidence of a product regression.

Do not modify Eye architecture merely to make its Windows-only XAML toolchain
happy in Codespaces.

Authoritative Eye validation remains Windows-only.

Both the relevant build for the current environment and the Core regression
suite should be green before unrelated new work begins.
5. Read the continuity package

At minimum, review:

docs/Doctrine/README.md
docs/Doctrine/Roadmap.md
docs/Doctrine/SESSION_STATE.md
docs/TODO.md

Use additional Doctrine documents when the current operation touches their
architectural responsibility.

SESSION_STATE.md tells Mission Control where ARGUS is now.

TODO.md defines active and intentionally deferred engineering work.

The Roadmap describes capability direction.

Doctrine documents define the principles and architecture that implementation
must preserve.

During Development

Use the normal ARGUS development rhythm:

EDIT
→ SAVE
→ CHECK IDE DIAGNOSTICS
→ BUILD
→ TEST
→ GIG

For small intermediate edits, IDE diagnostics may provide quick feedback.

Before accepting a checkpoint, use the authoritative solution build and Core
regression suite.

Regression Discipline

Whenever a defect is fixed, ask:

Can the behaviour that failed become a regression test?

If yes, add the test.

Whenever a new architectural boundary is introduced, test the behaviour at that
boundary rather than merely testing implementation details.

A red test may be intentional during test-first development.

An intentional red test is not a completed checkpoint.

Live Elite Dangerous Validation

Automated tests prove the implementation against known expectations.

Elite Dangerous validates the assumptions behind those expectations.

Use live validation when behaviour depends on real journal sequences,
game-state transitions or Commander interaction.

Typical checks include:

launch Elite Dangerous;
launch ARGUS;
verify journal/state reconstruction;
verify cognition against real Commander state;
verify Mission Control presentation where relevant;
reproduce the accepted scenario;
record unexpected behaviour before changing code.

Do not use live testing as a substitute for regression coverage where the
behaviour can reasonably be automated.

Documentation Ownership

ARGUS documentation has distinct responsibilities.

Maintained canonical core:

ARGUS.md
    → Why ARGUS exists, who ARGUS is and the enduring principles that must remain true.

Architecture.md
    → Current whole-system architectural responsibilities and ownership boundaries.

Roadmap.md
    → Where ARGUS is in its development path and where accepted capability development is going.

TODO.md
    → Accepted engineering work that exists now or is intentionally deferred.

SESSION_STATE.md
    → Exact current implementation checkpoint, repository condition and next step.

README.md
    → Front door to the continuity package and authoritative reading/navigation order.

Living specialist doctrine and records:

ARGUS_EXPRESSION_GUIDANCE.md
    → Model-neutral generative Expression guidance, validated context baselines and provisional specialist context-pack ownership.

CORTEX_ARCHITECTURE.md
    → Cognitive responsibility architecture.

CORTEX_PROGRESS.md
    → Proven cognitive achievements and specialist CORTEX progress.

ARGUS_JUDGEMENT.md
    → Judgement rules, authority boundaries and behavioural decision doctrine.

ARGUS_FLIGHT_MANUAL.md
    → Human-readable behavioural acceptance scenarios.

ARGUS_DESIGN.md
    → Visual, presentation and experience doctrine.

SCAVENGER_RESEARCH.md
    → Proven SCAVENGER-derived research, reusable findings and implementation evidence.

Operational doctrine:

GIT_WORKFLOW.md
    → Repository safety, session protocol and continuity-maintenance procedure.

Frozen historical evidence:

CARTOGRAPHER.md
CARTOGRAPHER_RESEARCH.md
COMMANDER_LOG.md
    → Historical conclusions, research provenance and development history.

Frozen documents are evidence of how ARGUS reached its current architecture.
They are not maintained as descriptions of current implementation state.

Git history
    → What literally changed.

Do not append current implementation status to stable doctrine simply because a
document is already open.

Do not rewrite frozen historical material to make it appear current.

Current implementation truth belongs in SESSION_STATE.md.

Accepted current and deferred engineering obligations belong in TODO.md.

When documents disagree about present architecture, Architecture.md owns the
whole-system responsibility model. Specialist doctrine owns its narrower domain
only within that model.

Continuity Maintenance

Documentation maintenance is part of engineering work.

Every development session should leave ARGUS and its continuity package at least
as trustworthy as they were when the session began.

The goal is not to update every document after every code change.

The goal is to update the document that owns the truth that changed.

During development:

- update specialist documentation when its owned responsibility materially changes;
- update stable doctrine only when the underlying doctrine or architecture genuinely changes;
- record newly accepted engineering obligations in TODO.md rather than allowing them to survive only in conversation;
- keep implementation-state claims out of stable doctrine;
- never rewrite frozen historical evidence to make it appear current.

Before handover:

1. Reconcile SESSION_STATE.md with the actual repository state.
2. Confirm TODO.md represents accepted active and deferred engineering obligations.
3. Confirm Roadmap.md still makes the current position and intended direction understandable.
4. Update specialist doctrine if the session changed a responsibility it owns.
5. Check that new architectural decisions do not contradict ARGUS.md or Architecture.md.
6. Check for stale navigation, renamed documents or references to retired files.
7. Preserve research provenance when implementation adopts or adapts findings from a research document.
8. Ensure the continuity package tells one consistent story:

       where ARGUS is
           ↓
       what comes next
           ↓
       why
           ↓
       where deeper evidence lives

9. Check that newly created files follow established repository ownership and
   have not introduced avoidable project-root or folder-placement drift.

Do not manufacture documentation work merely to satisfy this checklist.

If nothing owned by a document changed, that document does not need an edit.

The standard is trustworthy continuity, not documentation churn.

> **Every session leaves the project clearer.**

---

Before Ending a Development Session
1. Build
dotnet build ./src/Argus.slnx

Must be green.

2. Test
dotnet test ./tests/Argus.Core.Tests/Argus.Core.Tests.csproj

Must be green unless the session is deliberately being handed over with a known
failing state, which must be explicitly documented.

3. Update Session State

Update:

docs/Doctrine/SESSION_STATE.md

Record:

current branch;
completed work;
architectural decisions;
known defects;
exact next step;
build status;
test status;
Git status.

Do not create another "Current Session State" beneath the previous one.

Rewrite the document so there is only one current reality.

4. Review repository changes
git status
git diff --stat
git diff --check

git diff --check should normally produce no output.

Review every changed, added and deleted file.

Do not stage files merely because they happen to be present.

5. Stage deliberately
git add .
git status

Review the staged set before committing.

6. Commit descriptively

Prefer messages that make future archaeology easy.

Example:

fix: restore exobiology persistence across ARGUS restarts

A useful commit answers:

What changed?

and, where useful, the commit body explains:

Why?

Avoid historical treasures such as:

stuff
update
we doing it
too many things to tell honestly

Moses is not permitted to author commit messages.

7. Push
git push

Then verify:

git status
git log --oneline --decorate -5

The desired final state is:

working tree clean;
local branch synchronized;
pushed checkpoint visible at HEAD and the tracked remote branch.
Switching Between Machines
Machine being left

Finish the normal end-of-session protocol:

git status
dotnet build ./src/Argus.slnx
dotnet test ./tests/Argus.Core.Tests/Argus.Core.Tests.csproj
git add .
git commit
git push
Machine being entered

From the repository:

git status
git branch --show-current
git pull
dotnet build ./src/Argus.slnx
dotnet test ./tests/Argus.Core.Tests/Argus.Core.Tests.csproj

In GitHub Codespaces, prefer terminal-based build/test commands and do not
assume local Windows filesystem paths.

Development begins only after branch, synchronization, build and test state are
understood.

Creating an ARGUS Audit Archive

From the repository root in PowerShell:

Compress-Archive `
  -Path (Get-ChildItem -Force |
    Where-Object {
      $_.Name -notin @('.git', 'bin', 'obj')
    }) `
  -DestinationPath ..\argus-audit.zip `
  -Force

This is the currently proven ARGUS audit archive command.

It excludes root-level .git, bin and obj.

Nested generated directories may still appear in the archive. They may be
ignored during source audits.

Do not "improve" the command casually.

It works.

Engineering Philosophy

Build confidence before building intelligence.

Confidence comes from:

clear architectural responsibility;
authoritative state;
regression coverage;
live validation where necessary;
trustworthy documentation;
descriptive Git history;
reproducible development procedure.

Mission Control is a development and presentation surface.

It does not own ARGUS's truth, understanding or judgement.

Every session should leave ARGUS easier for the next Mission Control to
understand and continue.

Quick Session Checklist
Start
 git status
 Verify branch
 git pull
 Refresh repository file map
 Solution build passes
 Core tests pass
 Read current Session State
 Confirm today's objective
Finish
 Solution build passes
 Core tests pass
 Live validation completed where applicable
 Session State updated
 Relevant documentation updated
 git diff --check clean
 git status reviewed
 Changes staged deliberately
 Descriptive commit created
 Commit pushed
 Local/remote state verified
---

# Repository Structure Discipline

Repository structure is part of engineering continuity.

Files must not accumulate in project roots merely because an earlier file was
placed there.

Before creating a new production, test, documentation or support file:

1. identify the responsibility the file owns;
2. inspect the existing repository structure for the established home of that
   responsibility;
3. place the file with related ownership where a truthful structure already
   exists;
4. do not create a new folder merely for aesthetic symmetry or because a noun
   exists in the architecture;
5. if no clear home exists, stop and decide the ownership boundary deliberately
   rather than defaulting to the project root.

Tests should mirror production responsibility where practical so that the code
and its behavioural protection remain easy to locate together.

During repository review and handover, check for structural drift:

- new files placed at project roots without a deliberate reason;
- related responsibility families split across unrelated folders;
- tests that no longer mirror the production responsibility they protect;
- obsolete or placeholder files whose original ownership may no longer be
  current;
- folders whose names imply ownership they do not actually hold.

Do not perform opportunistic mass restructuring during unrelated capability
work.

When structural debt is discovered:

    map the repository
        ->
    establish intended ownership
        ->
    protect the current checkpoint
        ->
    move one coherent responsibility family at a time
        ->
    build and regression test
        ->
    continue only while behaviour remains unchanged

Folder structure must serve architectural clarity.

Architecture must not be distorted merely to make the folder tree symmetrical.
