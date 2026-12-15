# RcX C# Coding Standards

## General Principles
- Follow **SOLID** principles and prefer composition over deep inheritance.
- Keep classes focused and single-purpose; avoid monolithic "God Manager" classes.
- Program against interfaces (`IEventBus`, `ISceneNavigator`, `ILocalStorageService`, `ILocalizationService`) rather than concrete implementations.
- Keep game-specific logic inside each game's module folder and never leak it into `RcX.Core`.
- Keep all runtime code platform-agnostic where possible; isolate Android-specific or iOS-specific APIs behind interfaces or `#if UNITY_ANDROID` / `#if UNITY_IOS` boundaries inside platform service modules.

## Naming Conventions
- **Namespaces:** Match folder structure (`RcX.Core.Services`, `RcX.Games.Shared`, `RcX.UI.Navigation`).
- **Types, Methods, Properties, Constants:** `PascalCase` (`AppBootstrapper`, `LoadSceneAsync`).
- **Interfaces:** Prefix with `I` (`IServiceRegistry`, `IGameModule`).
- **Private / Serialized Instance Fields:** `_camelCase` (`_autoLoadMainMenu`, `_registry`).
- **Local Variables & Parameters:** `camelCase` (`sceneName`, `eventBus`).
- **Event Structs:** Suffix with `Event` (`BootstrapCompletedEvent`, `SceneTransitionStartedEvent`).

## Unity & Performance Rules
- Never store scene names as raw string literals outside `SceneNames`.
- Use `RcXLogger` instead of raw `Debug.Log` in runtime code.
- Always clean up event subscriptions (`Unsubscribe`) in `OnDestroy` / `Shutdown`.
- Support fast Play Mode (domain reload disabled) by resetting static state with `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]`.
- Avoid unnecessary third-party packages; verify dependencies before adding to `Packages/manifest.json`.
