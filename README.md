# RcX

**RcX** is a modular, multi-game mobile platform built with **Unity 6** and **C#**, targeting Android users in India and globally (with future iOS compatibility through platform-independent architecture).

## Vision

RcX unifies multiple independent casual, board, language, and party experiences inside one cohesive application, supporting offline play, AI opponents, online multiplayer, localization (English and Hindi), and progression systems.

### Planned Games & Experiences

1. **Tic Tac Toe**
2. **Quiz Battle**
3. **Ludo**
4. **Memory Challenge**
5. **SpeakUp** – English Speaking Practice

Future expansion categories include Brain & Puzzle, Word & Language, Board & Classic, Party & Social, Racing & Adventure, and Reaction & Skill games.

## Technology Stack

- **Engine:** Unity 6 (`6000.0.23f1` baseline) with Universal Render Pipeline (URP)
- **Language:** C# with Assembly Definitions (`.asmdef`) for strict module isolation
- **Primary Target:** Android (IL2CPP, ARM64, Android 7.0 / API 24+ minimum)
- **Future Target:** iOS
- **Version Control:** Git / GitHub (`https://github.com/rcoder7011-cmd/myGame.git`)

## Setup Instructions

1. Install **Unity Hub** and **Unity 6 (`6000.0.x`)** with the **Android Build Support** module (including Android SDK & NDK Tools and OpenJDK).
2. Clone or open this repository folder (`RcX`) in Unity Hub.
3. Let Unity import packages and generate local `Library/` and `ProjectSettings/` metadata.
4. In the Unity Editor top menu, run:
   - `RcX -> Setup -> Configure Android & Project Settings`
   - `RcX -> Validate -> Verify Part 1 Setup`
5. Open `Assets/RcX/Scenes/Bootstrap.unity` and enter Play Mode to verify transition to `MainMenu`.

## Documentation

- [Project Structure](Assets/RcX/Documentation/PROJECT_STRUCTURE.md)
- [Development Roadmap](Assets/RcX/Documentation/DEVELOPMENT_ROADMAP.md)
- [Coding Standards](Assets/RcX/Documentation/CODING_STANDARDS.md)
