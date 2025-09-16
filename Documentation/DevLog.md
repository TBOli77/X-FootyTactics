# Development Log

The MVP relies on fully procedural content so that the entire pitch, player avatars, and UI can be built from code
without bundling non-free assets. The match loop follows the design doc's stamina and morale beats but compresses turn
lengths for mobile pacing. Hex navigation, stamina costs, and action odds are parameterised inside `FieldConfig` so that
future balancing can be handled through a ScriptableObject rather than touching code. Quick Cup flow is orchestrated via
`QuickCupController`, letting the player only interact with matches involving their team while simulating the others to
maintain a fast loop.

Some simplifications were made to keep scope achievable in the offline environment. The camera and scene are spawned at
runtime and a lightweight IMGUI HUD replaces a bespoke Unity UI layout. Tactics such as player-specific formations and
set plays were abstracted into a single 2-3-2 shape, and the AI uses heuristics centred around the ball rather than a
full behaviour tree. These trade-offs prioritise functionality and clarity for iteration on real devices later on.
