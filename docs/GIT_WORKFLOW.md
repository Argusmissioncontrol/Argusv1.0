# ARGUS Development Workflow

This document describes the standard workflow for working on ARGUS across multiple machines (Codespaces, desktop PC, laptop, etc.).

The goal is to always know:

- Where the latest code is.
- Whether local changes exist.
- How to safely start and finish a development session.

---

# Starting a Development Session

Before writing any code, always check the repository state.

## Step 1

Check repository status.

```bash
git status
```

Expected result:

```text
On branch feature/...
nothing to commit, working tree clean
```

If there are unexpected local changes:

Stop.

Determine whether they should be committed before continuing.

---

## Step 2

Download the latest changes.

```bash
git pull
```

This ensures the current machine has the latest version from GitHub.

---

## Step 3

Verify the project builds.

```bash
dotnet build
```

or, preferably:

```bash
dotnet test tests/Argus.Core.Tests/Argus.Core.Tests.csproj
```

If the tests pass, the local environment matches the latest repository state.

---

Now development can begin.

---

# During Development

Work normally.

Whenever a bug is fixed:

Ask:

> Can this become a regression test?

If yes:

Add the test before finishing the session.

This prevents the bug from returning in the future.

---

# Before Ending the Session

## Step 1

Update documentation.

Review whether any of these need updating:

- SESSION_STATE.md
- ARGUS_CONTEXT.md
- ROADMAP.md
- README.md

Architecture decisions are just as important as code.

---

## Step 2

Review changed files.

```bash
git status
```

Read the output.

Confirm every modified file was intentionally changed.

---

## Step 3

Stage the changes.

```bash
git add .
```

---

## Step 4

Create a meaningful commit.

Example:

```bash
git commit -m "Implement activity reconstruction and add regression tests"
```

Good commit messages explain:

"What changed?"

rather than:

"When?"

Avoid commit messages like:

- Stuff
- Update
- Today was a good day

Future-you will appreciate descriptive history.

---

## Step 5

Push the changes.

```bash
git push
```

This publishes the work to GitHub.

At this point the repository becomes the source of truth.

---

# Switching Between Machines

Whenever changing computers:

Old machine:

```bash
git status
git add .
git commit -m "Meaningful description"
git push
```

New machine:

```bash
dotnet build .\src\Argus.slnx            or CTRL+SHIFT+B
git status
git pull
dotnet test tests/Argus.Core.Tests/Argus.Core.Tests.csproj
```

If the tests pass:

Development can continue.

---

# Live Elite Validation

Before introducing additional features, validate completed work inside Elite Dangerous.

Typical checklist:

- Launch Elite Dangerous
- Launch ARGUS
- Verify Mission Control updates correctly
- Confirm new reconstruction behaviour
- Look for unexpected transitions
- Record observations
- Update SESSION_STATE if required

Remember:

Unit tests prove the code.

Elite Dangerous proves the assumptions.

Both are important.

---

# Philosophy

ARGUS follows a simple engineering principle:

> Build confidence before building intelligence.

Confidence comes from:

- Clear architecture
- Live validation
- Automated testing
- Good documentation

Once CommanderBriefing is trusted, the ARGUS Brain can safely reason about the Commander's situation.

Mission Control is not the product.

The Brain is the product.

Everything else is simply another way for the Brain to communicate.

# ARGUS Session Checklist

Before starting:

- [ ] git status
- [ ] git pull
- [ ] dotnet test
- [ ] Read SESSION_STATE.md
- [ ] Read ROADMAP.md
- [ ] Decide today's objective

Before finishing:

- [ ] Build succeeds
- [ ] Tests pass
- [ ] Live validation performed (if applicable)
- [ ] SESSION_STATE updated
- [ ] Documentation updated
- [ ] git status
- [ ] git add .
- [ ] git commit
- [ ] git push


zip -r ARGUS_Audit.zip . \

    -x ".git/*" \

    -x "bin/*" \

    -x "obj/*" \

    -x ".vs/*" \

    -x ".vscode/*"