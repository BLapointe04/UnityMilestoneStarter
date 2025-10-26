# TeamName – Unity Game (Milestone: Setup & Git Workflow)

A small Unity project used to verify our team’s end‑to‑end workflow: clone ➜ open in Unity ➜ build & run ➜ branch ➜ commit ➜ PR/merge ➜ resolve conflicts. The project currently contains a basic scene, a `PlayerController` script for movement, and a TextMeshPro HUD. Functionality is intentionally minimal for this milestone.

## External Requirements (Mac)
- **Unity Hub (LTS)** – Unity 2022 LTS (recommended: 2022.3.x).
- **Unity Editor** matching `ProjectSettings/ProjectVersion.txt`.
- **Git** (install via `xcode-select --install` if needed).
- **VS Code** (optional).

## Setup
1. Clone this repo, open in Unity Hub.
2. Open `Assets/Scenes/Main.unity` (create it if it doesn't exist).
3. Import TMP Essentials on prompt, press Play.

## Running
- **Play** in Editor.
- **Build** via *File → Build Settings*.

## Branching
- Use short-lived branches: `feature/<initials>/<topic>`.

## Merge-conflict drill
Change the `title` string in `Assets/Scripts/HudText.cs` differently on two branches, then pull/rebase to produce a conflict and resolve it.

## Authors
- <Your Name>
