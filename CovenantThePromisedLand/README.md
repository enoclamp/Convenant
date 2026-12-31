# Covenant: The Promised Land

A Unity 6 prototype for the first playable slice of *A People Without a Home*, Campaign I. It uses a small, procedurally assembled Sinai encampment, primitive-built characters and props, and a graphic-novel palette with ink-dark silhouettes and generated halftone textures. The look is an original interpretation of comic-book animation, not a reproduction of any film assets.

## Open and play

1. Open the `CovenantThePromisedLand` folder in Unity Hub using Unity `6000.7.0f1` or a compatible Unity 6 editor.
2. Open `Assets/Scenes/SinaiCamp.unity`. If it is missing, select **Covenant > Build Playable Sinai Scene** from the editor menu.
3. Press Play. Click in the Game view to capture the mouse. Press Escape to release it.

The Unity project folder is `CovenantThePromisedLand/` in this workspace.

## Controls

- `WASD` or arrow keys: move
- Mouse: orbit the camera after clicking in the Game view
- `E`: speak, help, or gather when near a character or herb
- `Shift`: run
- `Space`: jump
- `Escape`: release or recapture the mouse
- During Joshua's choice, use left/right arrows and Enter

## First playable journey

Speak with Joshua, collect three sprigs of hyssop near the camp, bring them to Neria, find the lost child east of the trail markers, return to Joshua, choose a response, and walk past all three markers on the eastern boundary.

Caleb, Malachi, and Joram have optional conversations. The generated scene includes a tent encampment, ridge silhouettes, campfires, water jars, scattered rocks, a follow camera, objective HUD, and interaction prompts. Everything is built from Unity primitives and runtime-created materials; no asset downloads are required.

## Scope

This is a prototype rather than the full three-campaign open-world RPG. The Unity scene and scripts provide a testable starting point for movement, interactions, a short quest chain, and a visual direction. Large battles, authored animation, audio, save data, mobile input, and the later campaigns remain future development work.

## Low-poly action camp

Open `Assets/Scenes/SinaiLowPolyCamp.unity` or choose **Covenant > Build Low-Poly Action Camp** in Unity.

The upgraded vertical slice uses articulated low-poly action figures, a third-person CharacterController, and procedurally assembled acacia trees, canvas tents, campfires, water jars, baskets, rocks, weapons, shields, herbs, and combat dummies. No external paid asset download is required.

Unity Cinemachine 3 is included for a future smooth follow-camera upgrade. The current in-project camera is optimized for this lightweight desktop prototype.

### Controls

- `WASD`: walk
- `Shift`: run
- `Space`: jump
- Mouse: look
- Left mouse: sword strike
- Right mouse: shield block
- `Escape`: release or recapture mouse

## Kenney CC0 3D assets

Kenney packages are extracted under `Assets/Kenney`. The new scene builder imports real FBX models for:

- Animated protagonist characters and animation clips
- Desert rocks, cliffs, bushes, grass, flowers, logs, and campfires
- Tables and chairs
- Barrels, crates, food, and camp supplies
- Retained procedural tents and low-poly action-camp systems

Choose **Covenant > Build Kenney Sinai Camp** in Unity to create `Assets/Scenes/KenneySinaiCamp.unity`. This adds Kenney models to the existing movement, jump, combat, and CharacterController prototype.

See `Assets/Kenney/ATTRIBUTION.md` for credits and CC0 licensing. The package license files remain inside each extracted folder.

## Direct Kenney scene

The scene now exists at `Assets/Scenes/KenneySinaiCamp.unity`. Open it directly and press Play. It loads selected Kenney character, nature, furniture, food, barrel, and crate models from `Assets/Resources/Kenney` at runtime.

## Original art direction

The camp is built from original low-poly geometry and a bold ink-and-color palette. It is not a reproduction of any film, game, or third-party character model.

## Modeled camp shelters

The Kenney Nature Kit tent meshes replace the procedural tent placeholders: detailed open/closed tents and small open/closed family tents are placed around the Sinai camp.

## Completed Sinai layout

The Kenney scene now includes modeled tents, family tents, central fire, supply barrels and crates, table and chair, boundary fences, a training clearing, eastern and southern camp zones, procedural desert rocks and vegetation, animated characters, and sunset-fog atmosphere.

Refresh Unity, open `Assets/Scenes/KenneySinaiCamp.unity`, and press Play.

## Project notes

The existing `SinaiCamp.unity` remains the classic quest prototype. The low-poly scene is intended as a stronger art and action test before external Kenney CC0 or Quaternius assets are imported.