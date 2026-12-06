# AxoFootball — Godot edition

This is the new engine-independent-from-Unity starter project. The previous Unity project remains untouched in the repository.

## Current prototype
- Procedurally generated football pitch and simple 3D player/ball visuals
- AXO BLUE FC vs AXO PURPLE FC identity
- Match start, clock, touch buttons for movement, pass, shot and sprint
- Keyboard movement for desktop testing

## Build
Open this folder with Godot 4.3. For Android, install the matching Android export templates and Android SDK/JDK, then export the Android preset. GitHub Actions workflow is provided separately.

This is an early playable prototype, not a finished eFootball-scale game. Player AI, real passing target selection, goals/score detection, animations, team formations and polished menus still need development.

## Continuous integration
The repository workflow builds a debug Android APK with Godot 4.3 and uploads it as the `AxoFootball-Android-APK` artifact.

Android CI setup is maintained in `.github/workflows/godot-android.yml`.

CI license acceptance handling updated.
