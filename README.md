# X-Footy Tactics MVP

Minimum Viable Product for a turn-based 7v7 football tactics game built in Unity for iPhone. The project focuses on the
core match loop, action economy, stamina & morale systems, and a quick four-team cup mode with lightweight AI opponents.
All visuals are generated procedurally using Unity primitives so only free assets are required.

## Features

- Procedural 2.5D hex pitch with selectable tiles and auto-generated materials.
- Full 7v7 turn structure with stamina drain, morale swings, passing, tackling, shooting and resting actions.
- Basic heuristic AI for CPU-controlled teams that presses the ball carrier and shoots when in range.
- Quick Cup mode featuring four themed squads, semi-finals, a final, and background simulation for non-player ties.
- On-screen IMGUI HUD for selecting players, issuing actions, viewing the log, and tracking the tournament bracket.
- Bootstrapper automatically spawns the entire scene, camera and lighting at runtime, keeping the project asset-light.

## Getting Started

1. Install **Unity 2022.3 LTS** (or newer). The project was authored against `2022.3.10f1`.
2. Clone or download this repository and open it in Unity.
3. Enter Play mode. The bootstrapper will generate the scene, the Quick Cup overlay, and begin in team selection.
4. Choose a team, start the semi-final, and issue actions from the left HUD panel during your turns.

### Controls & Tips

- Use the player list to select the active footballer during your turn.
- `Move`/`Shoot` buttons prompt for a target hex tap, `Pass` asks for a teammate, `Tackle` highlights adjacent foes, and
  `Rest` regains stamina without consuming a turn.
- The right-hand panel controls the cup flow; matches without your team resolve instantly via simulation.

## Building for iOS

Refer to [`Builds/iOS/README.md`](Builds/iOS/README.md) for platform export steps. The project uses only free Unity
packages so no external assets or plugins are required.

## Free Assets & Libraries

- **Unity Built-in Primitives & Materials** – used for the pitch tiles, player capsules, and ball.
- **Procedural Mesh Generation** – the `HexMeshBuilder` creates the hex tiles at runtime so no model downloads are needed.
- **Unity IMGUI** – the HUD relies on built-in IMGUI; no additional UI packages besides `com.unity.ugui` are required.

## Project Structure

```
Assets/
  Scripts/
    Core/            Bootstrap and hex helpers
    Field/           Pitch generation and tile views
    Teams/           Player, team and cup definitions
    Match/           Match loop, actions, controllers and AI hooks
    UI/              IMGUI-driven human input controller
    AI/              Basic heuristic AI agent
Documentation/       Dev log and supporting docs
Builds/iOS/          Instructions for exporting to Xcode
Packages/            Unity package manifest
ProjectSettings/     Minimal version pinning for Unity
```

## Development Log

A short retrospective covering design decisions and simplifications is available in
[`Documentation/DevLog.md`](Documentation/DevLog.md).
