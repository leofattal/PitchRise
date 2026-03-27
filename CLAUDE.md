# Pitch Rise - Football Career Mode Game

## Project Overview
A single-player 2D football career simulation built in Unity 2022.3 LTS (C#).
Player controls one footballer through training, matches, and career decisions.

## Architecture
- **Engine:** Unity 2022.3.62f1
- **Language:** C#
- **Rendering:** 2D (top-down, procedurally generated pitch)
- **Data Storage:** JSON files (local save via `Application.persistentDataPath`)
- **UI:** Built programmatically at runtime via `UISetup.cs` (no prefabs needed)

## Project Structure
```
Assets/Scripts/
├── Models/          # Data classes (PlayerData, ClubData, MatchData, CareerData, StoryEventData)
├── Systems/         # Game logic (GameManager, SaveSystem, ProgressionSystem, etc.)
├── Match/           # Match engine (MatchManager, BallController, PlayerMatchController, AIPlayerController)
├── UI/              # All UI screens (built procedurally by UISetup.cs)
├── Training/        # (integrated into Systems/ProgressionSystem.cs)
├── Career/          # (integrated into Systems/GameManager.cs)
└── Events/          # (integrated into Systems/StoryEventSystem.cs)
```

## How to Run
1. Open Unity Hub
2. Add existing project → select the `PitchRise` folder
3. Open with Unity 2022.3.x
4. Open `Assets/Scenes/MainScene` (or create a scene with a single GameObject that has `GameBootstrap` component)
5. Press Play

## Key Entry Point
`GameBootstrap.cs` — attach to any GameObject in the scene. It creates everything:
- Camera, EventSystem, GameManager, UI, Pitch renderer

## Game State Flow
MainMenu → PlayerCreation → CareerDashboard → Training → PreMatch → Match → PostMatch → (StoryEvent/TransferOffer) → CareerDashboard (repeat)

## Key Design Decisions
- All UI is procedurally created (no Unity prefabs) for simplicity
- 5v5 simplified matches (not 11v11) to keep AI manageable
- Single scene architecture — all state managed by GameManager singleton
- Match uses physics-based movement with Rigidbody2D
