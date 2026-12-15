# RcX Project Structure

This document defines the modular folder layout and assembly boundary design for **RcX**.

## Top-Level Unity Directories

- `Assets/` — All project assets, scripts, scenes, and documentation.
- `Packages/` — Unity Package Manager manifest (`manifest.json`).
- `ProjectSettings/` — Version-controlled Unity project configuration (`ProjectVersion.txt`, `EditorBuildSettings.asset`, and Editor-generated settings).

## `Assets/RcX/` Hierarchy

```text
Assets/RcX/
├── Core/                  # Platform-level foundation (RcX.Core.asmdef)
│   ├── Constants/         # SceneNames, AppConstants
│   ├── Editor/            # Editor setup & validation utilities (RcX.Core.Editor.asmdef)
│   ├── Events/            # Typed struct events for EventBus
│   ├── Interfaces/        # Service contracts (IService, IEventBus, ISceneNavigator, etc.)
│   ├── Managers/          # AppBootstrapper (composition root)
│   ├── Services/          # ServiceRegistry, AppServices, EventBus, SceneNavigator
│   └── Utilities/         # RcXLogger
├── UI/                    # Shared UI navigation & presentation (RcX.UI.asmdef)
│   ├── Components/
│   ├── Navigation/        # SceneNavigationBridge
│   ├── Screens/
│   └── Themes/
├── Games/                 # Independent game modules
│   ├── Shared/            # IGameModule, GameMetadata, GameCategory (RcX.Games.Shared.asmdef)
│   ├── TicTacToe/
│   ├── QuizBattle/
│   ├── Ludo/
│   └── MemoryChallenge/
├── SpeakUp/               # English speaking practice module
├── Multiplayer/           # Future online rooms & matchmaking services
├── Authentication/        # Future sign-in & account services
├── PlayerProfile/         # Future player identity & stats
├── Economy/               # Future virtual coins & wallet abstractions
├── Rewards/               # Future daily & milestone rewards
├── Achievements/          # Future achievement definitions & tracking
├── Leaderboards/          # Future local & global rankings
├── Ads/                   # Future ad mediation abstraction
├── Localization/          # Future English & Hindi string tables
├── Audio/                 # Shared sound effects & music assets
├── Animations/            # Shared UI & gameplay animations
├── Art/                   # Shared sprites, icons, and materials
├── Prefabs/               # Shared reusable prefabs
├── ScriptableObjects/     # GameMetadata assets & configuration data
├── Scenes/                # Bootstrap.unity, MainMenu.unity, GameSelection.unity
└── Documentation/         # Architecture, roadmap, and coding standards
```

## Assembly Dependency Rules

1. `RcX.Core` has **zero dependencies** on UI, games, or platform feature modules.
2. `RcX.Games.Shared` depends only on `RcX.Core`.
3. `RcX.UI` depends on `RcX.Core` and `RcX.Games.Shared`.
4. Individual game modules (`TicTacToe`, `QuizBattle`, `Ludo`, `MemoryChallenge`, `SpeakUp`) must depend on `RcX.Core` and `RcX.Games.Shared` — **never on each other**.
5. `RcX.Core.Editor` is restricted to the `Editor` platform so Editor APIs never enter Android/iOS runtime builds.
