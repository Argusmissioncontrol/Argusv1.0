
# ARGUS Development Workflow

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

3. Verify the environment

Build:

dotnet build ./src/Argus.slnx

Test:

dotnet test ./tests/Argus.Core.Tests/Argus.Core.Tests.csproj

Both should be green before unrelated new work begins.

4. Read the continuity package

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

ARGUS_CONTEXT / Principles
    → Why ARGUS exists and what must remain true.

Architecture / CARTOGRAPHER / CORTEX
    → Architectural responsibility and knowledge models.

Roadmap
    → Where ARGUS capabilities are going.

TODO
    → What engineering work exists now or is intentionally deferred.

SESSION_STATE
    → Exact current checkpoint and next step.

COMMANDER_LOG
    → Historical development record.

Research
    → How important conclusions were reached.

Git history
    → What literally changed.

Do not append current implementation status to stable doctrine simply because a
document is already open.

Historical entries do not need to be rewritten to match the present.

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


    Compress-Archive `
  -Path (Get-ChildItem -Force |
    Where-Object {
      $_.Name -notin @('.git', 'bin', 'obj')
    }) `
  -DestinationPath ..\argus-audit.zip `
  -Force