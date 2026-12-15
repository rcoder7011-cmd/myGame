# RcX Development Roadmap

## Phase 1: Project Foundation (Current)
- Unity 6 project configuration targeting Android (with iOS-portable abstractions)
- GitHub repository integration and Unity `.gitignore`
- Modular folder architecture and `.asmdef` assembly boundaries
- Core platform services (`ServiceRegistry`, `EventBus`, `SceneNavigator`, `AppBootstrapper`)
- Shared game catalog contract (`IGameModule`, `GameMetadata`, `GameCategory`)
- Initial scenes (`Bootstrap`, `MainMenu`, `GameSelection`) and documentation

## Phase 2: Core Platform Services & Shell UI
- Local storage implementation (`ILocalStorageService`) for offline persistence
- English & Hindi localization implementation (`ILocalizationService`)
- Connectivity monitoring (`IConnectivityService`)
- Audio & theme management
- MainMenu and GameSelection UI powered by `GameMetadata` ScriptableObjects

## Phase 3: Offline & Single-Player Games
- Tic Tac Toe (Local Pass-and-Play + AI opponent)
- Memory Challenge (Single-player progression)
- Quiz Battle (Offline question bank + English/Hindi support)
- Ludo (Local multiplayer + AI bots)
- SpeakUp (English speaking practice module)

## Phase 4: Player Progression & Economy
- Player Profile & local stats
- Virtual coins, rewards, and achievements
- Ad integration abstraction (`Ads/`)

## Phase 5: Online Multiplayer & Competitive Features
- Authentication (`Authentication/`)
- Online matchmaking & private friend rooms (`Multiplayer/`)
- Leaderboards & tournaments (`Leaderboards/`)
- Google Play Store release preparation (App Signing, Play Console testing, store listing)
