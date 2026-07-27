# ARGUS Architecture

```
ARGUS

├── Argus.Core
│   Shared models and business logic
│
├── Argus.Data
│   SQLite access and persistence
│
├── Argus.Elite
│   Elite Dangerous journal integration
│
├── Argus.Modules.Exobiology
│   Exobiology features
│
└── Argus.MissionControl
    Desktop application
```

## Rule

Elite-specific code must never exist inside `Argus.Core`.
