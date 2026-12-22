# Cyber Detective: The Last Witness — Stage 1

A Unity 3D foundation for an original, story-driven detective game set in New Mumbai in 2095. Stage 1 uses Unity's built-in render pipeline and Standard materials for a lightweight, dependency-minimal foundation; the architecture can move to URP later. The opening apartment and its props are generated from Unity primitives and project-owned materials; no third-party art, credentials, or API keys are required.

## Open and play

1. Install **Unity 6.0 LTS** through Unity Hub. The project targets `6000.0.32f1`; a different Unity 6 patch may upgrade it on first open.
2. In Unity Hub, choose **Add > Add project from disk** and select this project folder.
3. Wait for the initial import and UGUI package resolution. `OpeningSceneBuilder` creates `Assets/Scenes/OpeningScene.unity` the first time the editor loads the project. If needed, use **Cyber Detective > Build or Reset Opening Scene** from the Unity menu.
4. Open `Assets/Scenes/OpeningScene.unity` if it is not already open, then press **Play**.

## Controls

- **W / A / S / D** or arrow keys — move
- **Shift** — run
- **Mouse** — orbit the third-person camera
- **E** — investigate a targeted object
- **Esc** — pause / resume; pause menu includes Settings and Return to Title

## Stage 1 systems

- Modular third-person `CharacterController` and collision-aware smooth follow camera.
- Reusable `IInteractable` interface, player raycast interactor, and evidence objects.
- Objective HUD, interaction prompt, evidence readout, pause/settings/title panels.
- Procedural New Mumbai apartment blockout, a witness recorder, offline apartment terminal, realtime lights, fog, and generated Standard materials.
- Unity UI (UGUI) package and a first-run editor scene generator. Generated scene is added to Build Settings.
- Unity `.gitignore` excludes generated caches/builds such as `Library`, `Temp`, `Obj`, `Build`, `Logs`, and `UserSettings`.

## Project structure

```text
Assets/
  Editor/       Opening scene generator and reset menu
  Generated/    Materials created by the editor scene generator
  Scenes/       OpeningScene.unity (created on first Unity Editor import)
  Scripts/
    Camera/     Third-person camera
    Gameplay/   Game state and pause flow
    Interaction/Reusable clue/object interaction
    Player/     Detective movement controller
    UI/         HUD and menus
Packages/       UGUI dependency manifest
ProjectSettings/Unity editor version pin
```

## Validation note

The source project and generator are prepared, but this environment does not have the Unity Editor installed. Therefore the Unity import, C# compilation, and Play-mode scene could not be executed here. Open it in Unity 6 to let the editor generate the scene and verify the project on your machine. The environment uses built-in placeholder geometry; character animation, final assets, dialogue/cutscenes, branching choices, NPC AI, audio, and polished settings are intentionally deferred.

## Stage 2 suggestion

Replace the detective placeholder with a rigged original character and locomotion animation; upgrade the apartment with authored materials/lighting and a proper cinematic camera package; then add a dialogue/investigation journal flow that records evidence and supports player choices.
