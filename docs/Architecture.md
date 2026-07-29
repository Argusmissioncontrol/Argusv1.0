# ARGUS Architecture

```

ARGUS

Elite Journal

        │

        ▼

Journal Reader

        │

        ▼

CommanderState

        │

        ▼

CommanderBriefing

        │

        ▼

Mission Control UI

## Rule

Elite-specific code must never exist inside `Argus.Core`.

29/07/2026

Journal pipeline verified:

Elite Journal
    ↓
JournalReader
    ↓
MainWindow (poll every 2 seconds)
    ↓
CommanderBriefingService.Build()
    ↓
DispatchEvent()
    ↓
CommanderBriefing
    ↓
Mission Control UI