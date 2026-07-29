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

2026-07-29

Mission Control classified as a development and transparency interface, not the final ARGUS experience.

Reason:

The long-term product is intended to communicate primarily through voice and contextual interaction.

Mission Control remains valuable for debugging, validation and showing what ARGUS currently believes.

Result:

Future development should avoid coupling ARGUS reasoning directly to the visual interface.
2026-07-29

ARGUS architecture divided into state, reasoning and domain expertise.

Reason:

CommanderState should represent facts about the commander and current game world.

The ARGUS Brain should interpret those facts, decide what matters and determine whether anything should be communicated.

Domain modules such as Exobiology should provide specialist knowledge rather than placing all domain logic inside the Brain.

Result:

Core stores state.

Modules provide expertise.

The Brain orchestrates and reasons.

Mission Control, voice and overlays present the result.

CommanderActivity Semantics

Decision:
CommanderActivity represents the commander's current ongoing activity,
not the last journal event observed.

Consequences:
- OrganicDataSold removed from CommanderActivity.
- SellOrganicData ends BiologicalSampling.
- Future activities (Mining, Trading, Combat, etc.) should follow the same lifecycle.

29/07/2026

Build() traverses journal history in reverse
(newest → oldest).

Therefore:

Status == Unknown guards are intentional reconstruction logic.

Do not remove these guards without changing the reconstruction strategy.