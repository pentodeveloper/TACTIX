# TACTIX — Unity 6

TACTIX is a native 3D first-person training-range prototype built for **Unity 6**. It is a real Unity project, not a browser game.

## Open in Unity Hub

1. Download this repository with **Code → Download ZIP**, then extract it.
2. Open Unity Hub and choose **Add → Add project from disk**.
3. Select the extracted `TACTIX` folder (the folder containing `Assets`, `Packages`, and `ProjectSettings`).
4. Open the project with Unity 6. Unity will import the assets on first launch.
5. Open `Assets/Scenes/Main.unity` and press Play.

The runtime prototype builds its training range from Unity primitives when the scene starts, so no external assets are required.

## Controls

- WASD — move
- Mouse — look around
- Space — jump
- Shift — run
- Left mouse — hit floating training drones
- Esc — release the mouse cursor

## Build a Windows EXE

In Unity: **File → Build Profiles → Windows → Switch Platform → Build**. Choose an output folder and build. The result is a standalone Windows executable with a companion data folder.

## Project layout

- `Assets/Scenes/Main.unity` — entry scene
- `Assets/Scripts/TACTIXBootstrap.cs` — creates the game world and HUD
- `Assets/Scripts/TACTIXPlayer.cs` — first-person movement and aiming
- `Assets/Scripts/TACTIXDrone.cs` — moving training targets
- `ProjectSettings/` — Unity project and build settings
