2026-07-28

CommanderState introduced.

Reason:

Separate application state from UI.

Result:

Voice engine, reasoning engine and overlays can all consume the same state.

Activity became an enum.

Reason:

Prevent string comparisons throughout the application.

2026-07-29

MC-009 renamed from "Recommendation Engine" to "ARGUS Brain".

Reason:

Recommendations are only one responsibility.

The Brain is responsible for evaluating the commander's situation and deciding what information, if any, should be presented.

Result:

Architecture now aligns with BRAIN.md and separates reasoning from presentation.