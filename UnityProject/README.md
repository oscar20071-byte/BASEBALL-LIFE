# BASEBALL LIFE 3D — Unity prototype

This folder contains the first playable Unity prototype. It is separate from the existing browser version in the repository root.

## Requirements
- Unity Hub and Unity 6.3 LTS (or a compatible Unity 6 release).
- A desktop computer capable of running the Unity Editor. Start with the built-in 3D Core template.

## Open the prototype
1. Install Unity Hub from the official Unity website and install Unity 6.3 LTS with the Windows Build Support module if you want a Windows build.
2. In Unity Hub, create a new **3D Core** project named `BaseballLife3D`.
3. Copy the contents of this `UnityProject/Assets` folder into the new project's `Assets` folder.
4. Open the project and wait for scripts to compile.
5. In Unity, select **Tools → Baseball Life → Create Demo Stadium**.
6. Open the generated scene at `Assets/Scenes/BaseballLifeDemo.unity` and press Play.

## Prototype controls
- **P**: throw the next pitch.
- **Space**: swing.
- **R**: reset the current pitch.
- **F**: toggle the ABS strike-zone overlay.

The prototype includes a generated 3D field, a pitch trajectory, swing timing, basic hit outcomes, balls/strikes/outs/count, and an ABS call based on where the pitch crosses the plate.

## Important scope
This is an original prototype inspired by baseball simulation games, not a copy of MLB The Show. It does not include MLB-owned assets, teams, logos, player likenesses, or copyrighted audio. The current build is a foundation, not a finished commercial-scale game. We will add fielding, baserunning, innings, rosters, career modes, animations, and higher-quality assets in later stages.

## GitHub
The existing browser game remains in the repository root. Unity source is kept under `UnityProject/` so it does not overwrite that version. Unity scene generation is done inside the Unity Editor because GitHub Pages cannot run a native Unity project as a 3D PC game.
